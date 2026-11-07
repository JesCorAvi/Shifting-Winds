using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Punto de entrada de las acciones del jugador. Contiene el estado y
    /// notifica a la UI; las reglas concretas viven en los sistemas.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        public GameDatabase Database { get; private set; }
        public GameState State { get; private set; }
        public CrewMember SelectedCrew { get; private set; }
        public EventDefinition PendingEvent { get; private set; }
        public EventSystem.EventResolution LastEventResolution { get; private set; }
        public bool HasPendingEvent => PendingEvent != null;

        public event Action StateChanged;

        private readonly List<string> logEntries = new List<string>();
        private readonly List<EventDefinition> eventPool = new List<EventDefinition>();
        private const int MaxLogEntries = 80;
        private int debugEventCursor;

        public IReadOnlyList<string> LogLines => logEntries;

        public void Initialize(GameDatabase database)
        {
            Database = database;
            State = GameState.Create(database);
            SelectedCrew = null;
            PendingEvent = null;
            LastEventResolution = null;
            debugEventCursor = 0;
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
            NotifyStateChanged();
        }

        public bool AssignSelectedCrew(RoomState room)
        {
            if (SelectedCrew == null)
            {
                AddLog(Localization.T("log.select_first"));
                NotifyStateChanged();
                return false;
            }

            if (State.TryAssign(SelectedCrew, room, out string message))
                AddLog(message);
            else
                AddLog(message);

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
            NotifyStateChanged();
            return success;
        }

        public bool RepairHull()
        {
            bool success = State.TryRepairHull(State.Config.repairMaterialCost, State.Config.repairAmount, out string message);
            AddLog(message);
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
                TryTriggerEvent();
            }

            NotifyStateChanged();
        }

        public bool ChooseEventOption(int optionIndex)
        {
            if (PendingEvent == null || LastEventResolution != null)
                return false;

            if (PendingEvent.options == null
                || optionIndex < 0
                || optionIndex >= PendingEvent.options.Count)
            {
                return false;
            }

            EventOption option = PendingEvent.options[optionIndex];
            if (!EventSystem.CanChooseOption(State, option))
            {
                AddLog(Localization.T("log.event_no_bed"));
                NotifyStateChanged();
                return false;
            }

            List<string> eventLog = new List<string>();
            EventSystem.EventResolution resolution = EventSystem.Resolve(State, PendingEvent, optionIndex, eventLog);
            if (resolution == null)
                return false;

            LastEventResolution = resolution;
            logEntries.AddRange(eventLog);
            TrimLog();
            NotifyStateChanged();
            return true;
        }

        public void DismissEvent()
        {
            if (PendingEvent == null)
                return;

            PendingEvent = null;
            LastEventResolution = null;
            NotifyStateChanged();
        }

        public void TriggerEventDebug()
        {
            if (State == null || State.IsGameOver || PendingEvent != null || eventPool.Count == 0)
                return;

            for (int i = 0; i < eventPool.Count; i++)
            {
                EventDefinition candidate = eventPool[debugEventCursor % eventPool.Count];
                debugEventCursor++;

                if (candidate == null || candidate.options == null || candidate.options.Count == 0)
                    continue;

                BeginEvent(candidate);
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
            debugEventCursor = 0;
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

            // El prototipo funciona aunque el setup todavía no haya creado los
            // assets de eventos: usa las definiciones integradas en memoria.
            if (eventPool.Count == 0)
                eventPool.AddRange(EventLibrary.CreateDefaults());
        }

        private void TryTriggerEvent()
        {
            if (EventSystem.TryTrigger(State, eventPool, out EventDefinition evt))
                BeginEvent(evt);
        }

        private void BeginEvent(EventDefinition evt)
        {
            if (evt == null)
                return;

            PendingEvent = evt;
            LastEventResolution = null;
            AddLog(Localization.T("log.event", Localization.T(evt.titleKey)));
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

        private void NotifyStateChanged()
        {
            if (SelectedCrew != null && (!State.Crew.Contains(SelectedCrew) || !SelectedCrew.IsAlive))
                SelectedCrew = null;

            StateChanged?.Invoke();
        }
    }
}
