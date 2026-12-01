using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Punto de entrada de las acciones del jugador. Contiene el estado y
    /// notifica a la UI; las reglas concretas viven en los sistemas.
    /// </summary>
    public partial class GameController : MonoBehaviour
    {
        public static GameController Instance { get; private set; }

        public GameDatabase Database { get; private set; }
        public GameState State { get; private set; }
        public CrewMember SelectedCrew { get; private set; }
        public EventDefinition PendingEvent { get; private set; }
        public EventSystem.EventResolution LastEventResolution { get; private set; }
        public CrewMember ActiveEventPairA { get; private set; }
        public CrewMember ActiveEventPairB { get; private set; }
        public bool HasPendingEvent => PendingEvent != null;
        public bool HasLootResult { get; private set; }
        public int LootFoodGained { get; private set; }
        public int LootMaterialsGained { get; private set; }
        public bool LootWasLost { get; private set; }
        public IReadOnlyList<CrewMember> PendingLooters => pendingLooters;
        public RunStats Stats => State != null ? State.Stats : null;
        public int RunScore => State != null && State.Stats != null ? State.Stats.Score(State.Turn) : 0;
        public int BestScore { get; private set; }
        public int BestTurns { get; private set; }
        public bool IsNewBest { get; private set; }

        public event Action StateChanged;

        private readonly List<string> logEntries = new List<string>();
        private readonly List<EventDefinition> eventPool = new List<EventDefinition>();
        private readonly List<CrewMember> pendingLooters = new List<CrewMember>();
        private const int MaxLogEntries = 80;
        private int debugEventCursor;
        private int pendingLootNodeIndex = -1;
        private bool runRecordSubmitted;

        public IReadOnlyList<string> LogLines => logEntries;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Initialize(GameDatabase database)
        {
            Database = database;
            State = GameState.Create(database);
            SelectedCrew = null;
            PendingEvent = null;
            LastEventResolution = null;
            ResetLootResult();
            SimulationTime?.SetPausedByModal(false);
            pendingLooters.Clear();
            pendingLootNodeIndex = -1;
            debugEventCursor = 0;
            runRecordSubmitted = false;
            IsNewBest = false;
            BestScore = RunRecord.BestScore;
            BestTurns = RunRecord.BestTurns;
            BuildEventPool(database);
            logEntries.Clear();
            AddLog(Localization.T("log.welcome"));
            AddLog(Localization.T("log.hint"));
            NotifyStateChanged();
        }

        public void SelectCrew(CrewMember crew)
        {
            if (crew != null && (!crew.IsAlive || !State.Crew.Contains(crew)))
                crew = null;

            SelectedCrew = crew;
            if (crew != null)
                AudioManager.PlayCrewSelect();
            NotifyStateChanged();
        }

        public bool AssignSelectedCrew(RoomState room)
        {
            if (SelectedCrew == null)
            {
                AddLog(Localization.T("log.select_first"));
                AudioManager.PlayErrorBlocked();
                NotifyStateChanged();
                return false;
            }

            if (State.TryAssign(SelectedCrew, room, out string message))
            {
                AddLog(message);
                AudioManager.PlayCrewAssign();
            }
            else
            {
                AddLog(message);
                AudioManager.PlayErrorBlocked();
            }

            NotifyStateChanged();
            return true;
        }

        public bool UnassignSelectedCrew()
        {
            if (SelectedCrew == null)
            {
                AddLog(Localization.T("log.no_selection"));
                NotifyStateChanged();
                return false;
            }

            if (State.TryUnassign(SelectedCrew, out string message))
                AddLog(message);

            NotifyStateChanged();
            return true;
        }

        public bool RestSelectedCrew()
        {
            if (SelectedCrew == null)
            {
                AddLog(Localization.T("log.no_selection"));
                NotifyStateChanged();
                return false;
            }

            RoomState beds = State.GetFirstBedsWithSpace();
            if (beds == null)
            {
                AddLog(Localization.T("log.no_beds"));
                NotifyStateChanged();
                return false;
            }

            if (State.TryAssign(SelectedCrew, beds, out string message))
                AddLog(message);

            NotifyStateChanged();
            return true;
        }

        public bool BuildRoom(int slotIndex, RoomDefinition definition)
        {
            bool success = State.TryBuildRoom(slotIndex, definition, out string message);
            AddLog(message);
            if (success) AudioManager.PlayRoomBuild();
            else AudioManager.PlayErrorBlocked();
            NotifyStateChanged();
            return success;
        }

        public bool RepairHull()
        {
            bool success = State.TryRepairHull(State.Config.repairMaterialCost, State.Config.repairAmount, out string message);
            AddLog(message);
            if (success) AudioManager.PlayRepairHit();
            else AudioManager.PlayErrorBlocked();
            NotifyStateChanged();
            return success;
        }

        public void AdvanceTurn()
        {
            if (State.IsGameOver)
            {
                AddLog(Localization.T("log.game_over"));
                NotifyStateChanged();
                return;
            }

            if (PendingEvent != null)
            {
                AddLog(Localization.T("log.event_pending"));
                NotifyStateChanged();
                return;
            }

            List<string> turnLog = TurnResolver.Resolve(State);
            logEntries.AddRange(turnLog);
            TrimLog();

            if (State.IsGameOver)
            {
                AddLog(Localization.T("ui.gameover.ended"));
            }
            else
            {
                CheckExpeditionReturn();
                if (PendingEvent == null)
                    TryTriggerEvent();
            }

            NotifyStateChanged();

            // Auto-guardado tras cada ronda en la ranura activa
            if (!State.IsInitialEmbarkationPending && !State.IsGameOver)
            {
                SaveSystem.Save(State, SaveSystem.ActiveSlotIndex);
            }
        }

        public bool ChooseEventOption(int optionIndex)
        {
            if (PendingEvent == null || LastEventResolution != null)
                return false;

            AudioManager.PlayEventResolve();

            if (PendingEvent.options == null
                || optionIndex < 0
                || optionIndex >= PendingEvent.options.Count)
            {
                return false;
            }

            bool isLootExpedition = PendingEvent.category == EventCategory.Loot
                && pendingLooters != null
                && pendingLooters.Count > 0;
            IReadOnlyList<CrewMember> party = isLootExpedition ? pendingLooters : null;

            EventOption option = PendingEvent.options[optionIndex];
            if (!EventSystem.CanChooseOption(State, option, party))
            {
                if (option.requiresTraitPresent && option.requiredTrait != TraitId.None)
                    AddLog(Localization.T("ui.event.trait_missing", Localization.TraitName(option.requiredTrait)));
                else
                    AddLog(Localization.T("log.event_no_bed"));
                NotifyStateChanged();
                return false;
            }

            List<string> eventLog = new List<string>();
            EventSystem.EventResolution resolution = EventSystem.Resolve(
                State,
                PendingEvent,
                optionIndex,
                eventLog,
                party,
                party,
                ActiveEventPairA,
                ActiveEventPairB);

            if (resolution == null)
                return false;

            LastEventResolution = resolution;
            ResetLootResult();

            if (State.Stats != null)
                State.Stats.EventsResolved++;

            if (isLootExpedition)
            {
                LootSystem.ApplyBaseLoot(
                    State,
                    pendingLootNodeIndex,
                    pendingLooters,
                    out int food,
                    out int materials,
                    out bool lost,
                    eventLog);

                HasLootResult = true;
                LootFoodGained = food;
                LootMaterialsGained = materials;
                LootWasLost = lost;
            }

            pendingLooters.Clear();
            pendingLootNodeIndex = -1;
            logEntries.AddRange(eventLog);
            TrimLog();
            NotifyStateChanged();
            return true;
        }

        public void DismissEvent()
        {
            if (PendingEvent == null)
                return;

            EventDefinition dismissed = PendingEvent;
            bool wasLoot = LastEventResolution != null
                           && dismissed.category == EventCategory.Loot;

            PendingEvent = null;
            LastEventResolution = null;
            ResetLootResult();
            SimulationTime?.SetPausedByModal(false);

            if (wasLoot && !State.IsGameOver && State.Map != null && State.Map.IsLanded)
                TryTriggerLootDanger();

            NotifyStateChanged();

            // Auto-guardado tras resolver evento de la ronda
            if (!State.IsInitialEmbarkationPending && !State.IsGameOver)
            {
                SaveSystem.Save(State, SaveSystem.ActiveSlotIndex);
            }
        }

        public bool StartLoot(IReadOnlyList<CrewMember> looters)
        {
            if (State == null || State.IsGameOver || PendingEvent != null || !MapSystem.CanLoot(State))
                return false;

            if (looters == null || looters.Count == 0)
                return false;

            int maxParty = Mathf.Max(1, State.Config.lootMaxParty);
            List<CrewMember> party = new List<CrewMember>();

            foreach (CrewMember looter in looters)
            {
                if (looter == null || !looter.IsAlive || looter.IsImprisoned || looter.IsOnExpedition || !State.Crew.Contains(looter) || party.Contains(looter))
                    continue;

                party.Add(looter);
                if (party.Count >= maxParty)
                    break;
            }

            if (party.Count == 0)
                return false;

            if (!MapSystem.ConsumeLootCharge(State, out string message))
            {
                AddLog(message);
                NotifyStateChanged();
                return false;
            }

            int nodeIndex = State.Map.CurrentNodeIndex;
            MapNodeDefinition node = State.MapNodes[nodeIndex];
            int expeditionTurns = node != null ? node.EffectiveExpeditionTurns : 1;
            float expCycleSecs = State.Config != null ? State.Config.EffectiveExpeditionSecondsPerTurn : 25f;
            float totalSecs = Mathf.Max(5f, expeditionTurns * expCycleSecs);

            // Desasignar de salas y marcar que están fuera de la nave
            foreach (CrewMember looter in party)
            {
                if (looter.AssignedRoom != null)
                    looter.AssignedRoom.Unassign(looter);

                looter.IsOnExpedition = true;
                looter.ExpeditionTurnsRemaining = expeditionTurns;
            }

            State.Map.Expedition = new MapExpedition
            {
                NodeIndex = nodeIndex,
                TotalTurns = expeditionTurns,
                TurnsRemaining = expeditionTurns,
                TotalDurationSeconds = totalSecs,
                RemainingSeconds = totalSecs
            };
            State.Map.Expedition.Looters.AddRange(party);

            if (State.Stats != null)
                State.Stats.LootRuns++;

            string nodeName = MapSystem.GetNodeName(State, nodeIndex);
            AddLog(Localization.T("log.loot_dispatched", nodeName, party.Count, Mathf.RoundToInt(totalSecs)));

            MapNodeState nodeState = State.Map.CurrentNodeState;
            if (nodeState != null && nodeState.LootCharges <= 0)
                AddLog(Localization.T("log.node_depleted", nodeName));

            NotifyStateChanged();
            return true;
        }

        public void CheckExpeditionReturn()
        {
            if (State == null || State.Map == null || State.Map.Expedition == null)
                return;

            if (State.Map.Expedition.TurnsRemaining > 0)
                return;

            MapExpedition expedition = State.Map.Expedition;
            pendingLooters.Clear();
            pendingLooters.AddRange(expedition.Looters);
            pendingLootNodeIndex = expedition.NodeIndex;
            ResetLootResult();

            // Restaurar presencia en el barco
            foreach (CrewMember looter in expedition.Looters)
            {
                if (looter != null)
                {
                    looter.IsOnExpedition = false;
                    looter.ExpeditionTurnsRemaining = 0;
                    if (looter.IsAlive) looter.ActivityState = CrewActivityState.Idle;
                }
            }

            State.Map.Expedition = null;

            bool tutorialFirstLoot = TutorialSystem.IsLearningProtectionActive(State);
            EventDefinition lootEvent = tutorialFirstLoot
                ? EventSystem.SelectEventExcluding(State, eventPool, EventCategory.Loot, "bunker_buried_hatch")
                : EventSystem.SelectEvent(State, eventPool, EventCategory.Loot);
            if (lootEvent == null && tutorialFirstLoot)
                lootEvent = EventSystem.SelectEventExcluding(State, eventPool, EventCategory.Loot, "bunker_buried_hatch", true);
            if (lootEvent == null)
                lootEvent = EventSystem.SelectEvent(State, eventPool, EventCategory.Loot, true);

            if (lootEvent != null)
            {
                BeginEvent(lootEvent);
            }
            else
            {
                List<string> lootLog = new List<string>();
                LootSystem.ApplyBaseLoot(
                    State,
                    pendingLootNodeIndex,
                    pendingLooters,
                    out int food,
                    out int materials,
                    out bool lost,
                    lootLog);

                HasLootResult = true;
                LootFoodGained = food;
                LootMaterialsGained = materials;
                LootWasLost = lost;
                pendingLooters.Clear();
                pendingLootNodeIndex = -1;
                logEntries.AddRange(lootLog);
                TrimLog();
                NotifyStateChanged();
            }
        }

        public bool SetSail(int destinationIndex)
        {
            if (State == null || State.IsGameOver || PendingEvent != null)
                return false;

            bool success = MapSystem.TryStartTravel(State, destinationIndex, out string message);
            AddLog(message);
            if (success) AudioManager.PlayShipSetSail();
            else AudioManager.PlayErrorBlocked();
            NotifyStateChanged();
            return success;
        }

        public bool TakeOff()
        {
            if (State == null || State.IsGameOver || PendingEvent != null)
                return false;

            bool success = MapSystem.TryTakeOff(State, out string message);
            AddLog(message);
            if (success) AudioManager.PlayShipSetSail();
            else AudioManager.PlayErrorBlocked();
            NotifyStateChanged();
            return success;
        }

        public void TriggerEventDebug()
        {
            if (State == null || State.IsGameOver || PendingEvent != null || eventPool.Count == 0)
                return;

            bool isLanded = State.Map != null && State.Map.IsLanded;

            for (int i = 0; i < eventPool.Count; i++)
            {
                EventDefinition candidate = eventPool[debugEventCursor % eventPool.Count];
                debugEventCursor++;

                if (candidate == null
                    || candidate.options == null
                    || candidate.options.Count == 0
                    || !EventSystem.IsEligible(State, candidate, true))
                {
                    continue;
                }

                bool matchesPhase = isLanded
                    ? (candidate.category == EventCategory.Loot || candidate.category == EventCategory.Danger)
                    : (candidate.category == EventCategory.Ship || candidate.category == EventCategory.Relationship);

                if (!matchesPhase)
                    continue;

                if (candidate is RelationshipEventDefinition relEvt)
                {
                    relEvt.TryFindEligiblePair(State, out CrewMember pA, out CrewMember pB);
                    BeginEvent(candidate, pA, pB);
                }
                else
                {
                    BeginEvent(candidate);
                }
                NotifyStateChanged();
                return;
            }
        }

        public void RecruitDebug()
        {
            if (State.TryRecruitNext(out string message))
                AddLog(message);

            NotifyStateChanged();
        }

        public void AddFoodDebug(int amount)
        {
            State.Food = Mathf.Max(0, State.Food + amount);
            AddLog(Localization.T("log.debug_food", amount.ToString("+0;-0"), State.Food));
            NotifyStateChanged();
        }

        public void AddMaterialsDebug(int amount)
        {
            State.Materials = Mathf.Max(0, State.Materials + amount);
            AddLog(Localization.T("log.debug_material", amount.ToString("+0;-0"), State.Materials));
            NotifyStateChanged();
        }

        public void DamageHullDebug(float amount)
        {
            State.DamageIntegrity(amount);
            AddLog(Localization.T("log.debug_damage", amount.ToString("0"), State.Integrity.ToString("0")));
            State.CheckGameOver();
            NotifyStateChanged();
        }

        public void RepairHullDebug(float amount)
        {
            State.Integrity = Mathf.Clamp(State.Integrity + amount, 0f, State.Config.maxIntegrity);
            AddLog(Localization.T("log.debug_repair", amount.ToString("0"), State.Integrity.ToString("0")));
            NotifyStateChanged();
        }

        public void HealAllDebug()
        {
            State.HealAll();
            AddLog(Localization.T("log.debug_heal"));
            NotifyStateChanged();
        }

        public void KillSelectedDebug()
        {
            if (SelectedCrew == null)
            {
                AddLog(Localization.T("log.no_selection"));
                NotifyStateChanged();
                return;
            }

            string name = SelectedCrew.FullName;
            State.KillCrew(SelectedCrew);
            List<string> cleanupLog = new List<string>();
            State.CleanupDeadCrew(cleanupLog);
            AddLog(Localization.T("log.debug_kill", name));
            foreach (string line in cleanupLog)
                AddLog(line);

            State.CheckGameOver();
            SelectedCrew = null;
            NotifyStateChanged();
        }

        public void ForceDefeatDebug()
        {
            State.Integrity = 0f;
            State.CheckGameOver();
            AddLog(Localization.T("log.debug_defeat"));
            NotifyStateChanged();
        }

        public void Restart()
        {
            State = GameState.Create(Database);
            SelectedCrew = null;
            PendingEvent = null;
            LastEventResolution = null;
            ResetLootResult();
            SimulationTime?.SetPausedByModal(false);
            pendingLooters.Clear();
            pendingLootNodeIndex = -1;
            debugEventCursor = 0;
            runRecordSubmitted = false;
            IsNewBest = false;
            BestScore = RunRecord.BestScore;
            BestTurns = RunRecord.BestTurns;
            logEntries.Clear();
            AddLog(Localization.T("log.new_run"));
            AddLog(Localization.T("log.new_run_hint"));
            NotifyStateChanged();
        }

        private void BuildEventPool(GameDatabase database)
        {
            eventPool.Clear();

            if (database != null && database.events != null)
            {
                foreach (EventDefinition evt in database.events)
                {
                    if (evt != null)
                        eventPool.Add(evt);
                }
            }

            bool hasShip = false;
            bool hasLoot = false;
            bool hasDanger = false;
            foreach (EventDefinition evt in eventPool)
            {
                if (evt.category == EventCategory.Loot)
                    hasLoot = true;
                else if (evt.category == EventCategory.Danger)
                    hasDanger = true;
                else if (evt.category == EventCategory.Ship)
                    hasShip = true;
            }

            // Completa con definiciones integradas si falta cualquier pool clave (nave, botín o peligro en tierra).
            if (eventPool.Count == 0 || !hasShip || !hasLoot || !hasDanger)
            {
                foreach (EventDefinition evt in EventLibrary.CreateDefaults())
                {
                    if (evt == null)
                        continue;

                    bool exists = false;
                    foreach (EventDefinition current in eventPool)
                    {
                        if (current != null && current.eventId == evt.eventId)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                        eventPool.Add(evt);
                }
            }
        }

        public void CheckTurnEvent()
        {
            TryTriggerEvent();
        }

        public void CheckNarrativeEvent()
        {
            TryTriggerEvent();
        }

        private void TryTriggerEvent()
        {
            if (EventSystem.TryTriggerTurnEvent(State, eventPool, out EventDefinition evt, out CrewMember pA, out CrewMember pB))
                BeginEvent(evt, pA, pB);
        }

        private void TryTriggerLootDanger()
        {
            if (State == null || State.Config == null)
                return;

            // La primera expedición del tutorial es una lección segura: no se encadenan
            // eventos de peligro hasta que el jugador termine el entrenamiento.
            if (TutorialSystem.IsLearningProtectionActive(State))
                return;

            MapNodeDefinition landedNode = State.Map != null ? MapSystem.GetNodeDefinition(State, State.Map.CurrentNodeIndex) : null;
            float baseDanger = landedNode != null && landedNode.biome != null ? landedNode.biome.dangerChance : State.Config.landedDangerChance;
            float dangerChance = Mathf.Clamp01(baseDanger + DifficultySystem.GetLandedDangerBonus(State));

            if (dangerChance <= 0f || UnityEngine.Random.value > dangerChance)
                return;

            EventDefinition danger = EventSystem.SelectGroundEvent(State, eventPool, EventCategory.Danger);
            if (danger == null)
                danger = EventSystem.SelectGroundEvent(State, eventPool, EventCategory.Danger, true);

            if (danger == null)
                return;

            AddLog(Localization.T("log.landed_danger"));
            BeginEvent(danger);
        }

        public void BeginEvent(EventDefinition evt, CrewMember pairA = null, CrewMember pairB = null)
        {
            if (evt == null)
                return;

            ActiveEventPairA = pairA;
            ActiveEventPairB = pairB;
            PendingEvent = evt;
            LastEventResolution = null;
            ResetLootResult();
            SimulationTime?.SetPausedByModal(true);

            string title;
            if (pairA != null && pairB != null)
                title = string.Format(Localization.T(evt.titleKey), pairA.FirstName, pairB.FirstName);
            else
                title = Localization.T(evt.titleKey);

            AddLog(Localization.T("log.event", title));
            NotifyStateChanged();
        }

        /// <summary>
        /// Fuerza el disparo inmediato de un evento en tiempo real (para depuración en Play Mode desde el Editor).
        /// </summary>
        public bool TriggerEventForced(EventDefinition evt, CrewMember pairA = null, CrewMember pairB = null)
        {
            if (State == null || evt == null)
                return false;

            if (evt is RelationshipEventDefinition relEvt && (pairA == null || pairB == null))
            {
                relEvt.TryFindEligiblePair(State, out pairA, out pairB);
            }

            BeginEvent(evt, pairA, pairB);
            NotifyStateChanged();
            return true;
        }

        /// <summary>
        /// Aplica una opción concreta del evento directamente sobre los tripulantes indicados sin pasar por modal.
        /// </summary>
        public bool ApplyEventOptionDirectly(EventDefinition evt, int optionIndex, CrewMember pairA = null, CrewMember pairB = null)
        {
            if (State == null || evt == null || evt.options == null || optionIndex < 0 || optionIndex >= evt.options.Count)
                return false;

            if (evt is RelationshipEventDefinition relEvt && (pairA == null || pairB == null))
            {
                relEvt.TryFindEligiblePair(State, out pairA, out pairB);
            }

            List<string> eventLog = new List<string>();
            EventSystem.EventResolution res = EventSystem.Resolve(
                State, evt, optionIndex, eventLog, null, null, pairA, pairB);

            if (res != null)
            {
                foreach (string entry in eventLog)
                    AddLog(entry);
                NotifyStateChanged();
                return true;
            }

            return false;
        }

        private void ResetLootResult()
        {
            HasLootResult = false;
            LootFoodGained = 0;
            LootMaterialsGained = 0;
            LootWasLost = false;
        }

        public void AddLog(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return;

            logEntries.Add(line);
            TrimLog();
        }

        private void TrimLog()
        {
            if (logEntries.Count > MaxLogEntries)
                logEntries.RemoveRange(0, logEntries.Count - MaxLogEntries);
        }

        public void NotifyStateChanged()
        {
            if (SelectedCrew != null && (!State.Crew.Contains(SelectedCrew) || !SelectedCrew.IsAlive))
                SelectedCrew = null;

            SubmitRunRecordIfNeeded();
            StateChanged?.Invoke();
        }

        private void SubmitRunRecordIfNeeded()
        {
            if (runRecordSubmitted || State == null || !State.IsGameOver)
                return;

            runRecordSubmitted = true;
            DifficultySystem.UpdateMaxTier(State);
            int turns = Mathf.Max(0, State.Turn - 1);
            IsNewBest = RunRecord.Submit(
                RunScore,
                turns,
                out int bestScore,
                out int bestTurns);

            BestScore = bestScore;
            BestTurns = bestTurns;
        }
    }
}
