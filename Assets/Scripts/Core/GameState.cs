using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Estado completo de la partida del prototipo. Es una clase plana para que
    /// la simulación sea fácil de testear y de guardar en el futuro.
    /// </summary>
    public partial class GameState
    {
        public const int RoomSlotCount = 8;
        private static readonly int[] StartingSlots = { 0, 1, 2 };

        public GameConfig Config;
        public GameDatabase Database;

        public int Turn = 1;
        public int Food;
        public int Materials;
        public float Integrity;

        public readonly List<CrewMember> Crew = new List<CrewMember>();
        public readonly List<RoomState> Rooms = new List<RoomState>();
        public const int ExteriorStationCount = 3;
        public readonly List<RoomState> ExteriorStations = new List<RoomState>();

        public RoomState ExteriorHelm => ExteriorStations.Count > 0 ? ExteriorStations[0] : null;
        public RoomState MastStation => ExteriorStations.Count > 1 ? ExteriorStations[1] : null;
        public RoomState CrowNestStation => ExteriorStations.Count > 2 ? ExteriorStations[2] : null;

        public IEnumerable<RoomState> AllStations => Rooms.Concat(ExteriorStations);
        public readonly List<CrewRelationship> Relationships = new List<CrewRelationship>();
        public float RelationshipInteractionTimer = 0f;
        public int LastSurvivorEncounterLootRun = -999;
        public readonly List<MapNodeDefinition> MapNodes = new List<MapNodeDefinition>();
        public MapState Map;
        public RunStats Stats = new RunStats();
        public readonly Queue<CrewMember> PendingCustomizationCrew = new Queue<CrewMember>();
        public event System.Action<CrewMember> OnCrewRecruited;
        private readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();
        private readonly Dictionary<string, int> lastEventTurnByEventId = new Dictionary<string, int>();

        public int LastEventTurn = -999;
        public bool IsGameOver;
        public string GameOverReason = string.Empty;
        public string ShipName = "Céfiro Errante";
        public bool IsInitialEmbarkationPending = true;

        // ==================== RELOJ CIRCADIANO (24H) Y SISTEMAS ASÍNCRONOS ====================
        /// <summary>
        /// Progreso normalizado del día actual (0.0f a 1.0f).
        /// 0.0f = 00:00 (Medianoche), 0.25f = 06:00 (Amanecer / Inicio del Día 1), 0.5f = 12:00 (Mediodía), 0.75f = 18:00 (Ocaso).
        /// </summary>
        public float DayTimeNormalized = 0.25f;
        public float EventDirectorTimer = 60f;
        public float WindShiftTimerHours = 0f;
        public float HoursUntilWindShift = 12f;
        public bool WindShiftWarningEmitted = false;

        public float InGameHour => (DayTimeNormalized * 24f) % 24f;
        public int CurrentHour => Mathf.FloorToInt(InGameHour) % 24;
        public int CurrentMinute => Mathf.FloorToInt((InGameHour * 60f) % 60f);
        public string FormattedTime => $"{CurrentHour:D2}:{CurrentMinute:D2}";

        public SolarPhase SolarPhase
        {
            get
            {
                float h = InGameHour;
                if (h >= 5f && h < 8f) return SolarPhase.Dawn;
                if (h >= 8f && h < 18f) return SolarPhase.Day;
                if (h >= 18f && h < 22f) return SolarPhase.Dusk;
                return SolarPhase.Night;
            }
        }

        public bool IsNight => SolarPhase == SolarPhase.Night;

        public string SolarPhaseSymbol
        {
            get
            {
                switch (SolarPhase)
                {
                    case SolarPhase.Dawn: return "Dawn";
                    case SolarPhase.Day: return "Day";
                    case SolarPhase.Dusk: return "Dusk";
                    case SolarPhase.Night: return "Night";
                    default: return "Day";
                }
            }
        }

        public bool IsWindShiftImminent => (HoursUntilWindShift - WindShiftTimerHours) <= (Config != null ? Config.windShiftWarningHours : 2f);

        public static GameState Create(GameDatabase database)
        {
            if (database != null && database.characterLibrary != null)
                CharacterSpriteGenerator.DefaultLibrary = database.characterLibrary;

            GameState state = new GameState
            {
                Database = database,
                Config = database.config,
                Food = database.config.startingFood,
                Materials = database.config.startingMaterials,
                Integrity = database.config.startingIntegrity,
                Turn = 1
            };

            for (int i = 0; i < RoomSlotCount; i++)
                state.Rooms.Add(new RoomState(i));

            for (int i = 0; i < StartingSlots.Length; i++)
            {
                RoomDefinition definition = database.GetStartingRoomAt(i);
                if (definition == null)
                    continue;

                RoomState room = state.Rooms[StartingSlots[i]];
                room.InstanceNumber = state.NextInstanceNumber(definition.type);
                room.Definition = definition;
            }

            state.InitExteriorStations();

            int crewToCreate = database.config != null ? database.config.startingCrew : 3;
            for (int i = 0; i < crewToCreate; i++)
                state.AddRandomCrew(enqueueForPrompt: false);

            state.InitializeMap(database);
            return state;
        }

        private void InitializeMap(GameDatabase database)
        {
            if (database.mapNodes != null)
            {
                foreach (MapNodeDefinition node in database.mapNodes)
                {
                    if (node != null)
                        MapNodes.Add(node);
                }
            }

            // El prototipo funciona sin setup: usa los 19 nodos integrados.
            if (MapNodes.Count == 0)
                MapNodes.AddRange(MapLibrary.CreateDefaultNodes());

            // En cada inicio de partida, aleatorizar lo que es cada nodo si está activo en la config
            bool shouldRandomize = database != null && database.config != null
                ? database.config.randomizeNodesOnNewRun
                : true;

            if (shouldRandomize)
            {
                MapSystem.RandomizeMapNodes(this, database);
            }

            MapSystem.InitializeMap(this);
        }

        public int BedCapacity => BuiltRooms(RoomType.Beds).Sum(r => r.Capacity);
        public int CrewCapacity => Mathf.Min(BedCapacity, Config.maxCrew);
        public int LivingCrewCount => Crew.Count(c => c.IsAlive);
        public bool HasRecruitAvailable => LivingCrewCount < CrewCapacity;

        public float AverageMorale
        {
            get
            {
                List<CrewMember> living = Crew.Where(c => c.IsAlive).ToList();
                return living.Count == 0 ? 0f : living.Average(c => c.Morale);
            }
        }

        public IEnumerable<RoomState> BuiltRooms(RoomType type)
        {
            return AllStations.Where(r => r != null && r.IsBuilt && r.Definition.type == type);
        }

        public RoomState GetFirstBuiltRoom(RoomType type)
        {
            return AllStations.FirstOrDefault(r => r != null && r.IsBuilt && r.Definition.type == type);
        }

        public RoomState GetFirstBedsWithSpace()
        {
            return Rooms.FirstOrDefault(r => r != null && r.IsBuilt && r.Definition.type == RoomType.Beds && GetSleepingOccupants(r) < r.Capacity);
        }

        public int GetSleepingOccupants(RoomState beds)
        {
            if (beds == null || Crew == null) return 0;
            return Crew.Count(c => c != null && c.IsAlive && 
                (((c.ActivityState == CrewActivityState.Sleeping || c.ActivityState == CrewActivityState.WalkingToCabin) && c.TargetRoom == beds) 
                 || (beds.Workers != null && beds.Workers.Contains(c))));
        }

        public RoomState GetFirstRoomWithSpace(RoomType type)
        {
            return AllStations.FirstOrDefault(r => r != null && r.IsBuilt && r.Definition.type == type && !r.IsFull);
        }

        public bool HasBuiltRoom(RoomType type)
        {
            return AllStations.Any(r => r != null && r.IsBuilt && r.Definition.type == type);
        }

        public int CountBuiltRooms(RoomType type)
        {
            return AllStations.Count(r => r != null && r.IsBuilt && r.Definition.type == type);
        }

        public void InitExteriorStations()
        {
            ExteriorStations.Clear();

            // 0: Timón exterior en cubierta (Capacidad: 1 tripulante)
            RoomDefinition helmDef = ScriptableObject.CreateInstance<RoomDefinition>();
            helmDef.name = "ExteriorHelm";
            helmDef.type = RoomType.ExteriorHelm;
            helmDef.displayName = "Timón";
            helmDef.shortLabel = "T";
            helmDef.workSlots = 1;
            helmDef.buildable = false;
            RoomState exteriorHelm = new RoomState(100)
            {
                Definition = helmDef,
                InstanceNumber = 1
            };
            ExteriorStations.Add(exteriorHelm);

            // 1: Mástil en cubierta (Capacidad: hasta 2 tripulantes)
            RoomDefinition mastDef = ScriptableObject.CreateInstance<RoomDefinition>();
            mastDef.name = "Mast";
            mastDef.type = RoomType.Mast;
            mastDef.displayName = "Mástil";
            mastDef.shortLabel = "M";
            mastDef.workSlots = 2;
            mastDef.buildable = false;
            RoomState mast = new RoomState(101)
            {
                Definition = mastDef,
                InstanceNumber = 1
            };
            ExteriorStations.Add(mast);

            // 2: Puesto de vigía en lo alto del mástil (Capacidad: 1 tripulante)
            RoomDefinition crowDef = ScriptableObject.CreateInstance<RoomDefinition>();
            crowDef.name = "CrowNest";
            crowDef.type = RoomType.CrowNest;
            crowDef.displayName = "Vigía";
            crowDef.shortLabel = "V";
            crowDef.workSlots = 1;
            crowDef.buildable = false;
            RoomState crowNest = new RoomState(102)
            {
                Definition = crowDef,
                InstanceNumber = 1
            };
            ExteriorStations.Add(crowNest);
        }

        public bool IsRoomFull(RoomState room)
        {
            return room == null || !room.IsBuilt || room.Workers.Count >= room.Capacity;
        }

        public bool TryAssign(CrewMember crew, RoomState room, out string message)
        {
            message = string.Empty;

            if (crew == null || !crew.IsAlive)
            {
                message = Localization.T("log.select_alive");
                return false;
            }

            if (room == null || !room.IsBuilt)
            {
                message = Localization.T("log.empty_slot_to_build");
                return false;
            }

            if (crew.IsImprisoned)
            {
                message = Localization.T("brig.cannot_assign_imprisoned", crew.FirstName);
                return false;
            }

            if (room.IsBroken)
            {
                message = Localization.T("breakdown.cannot_assign_broken", room.DisplayName);
                return false;
            }

            if (room.Type == RoomType.Brig)
            {
                return TryImprisonCrew(crew, out message);
            }

            if (room.Workers.Contains(crew))
            {
                message = Localization.T("log.already_in", crew.FirstName, room.DisplayName);
                return false;
            }

            if (room.Workers.Count >= room.Capacity)
            {
                message = Localization.T("log.room_full", room.DisplayName);
                return false;
            }

            if (crew.AssignedRoom != null)
            {
                RoomState previous = crew.AssignedRoom;
                previous.Unassign(crew);
                message = Localization.T("log.move", crew.FirstName, previous.DisplayName, room.DisplayName);
            }
            else
            {
                message = Localization.T("log.assign", crew.FirstName, room.DisplayName);
            }

            room.Assign(crew);

            // Sincronizar destino, oficio y estado de desplazamiento
            crew.TargetRoom = room;
            CrewJobType? job = CrewJobExtensions.FromRoomType(room.Type);
            if (job.HasValue)
            {
                crew.CurrentJob = job.Value;
            }

            if (room.Type == RoomType.Beds)
            {
                crew.ActivityState = CrewActivityState.WalkingToCabin;
                crew.ActivityTimer = 1.0f;
            }
            else
            {
                crew.ActivityState = CrewActivityState.WalkingToStation;
                crew.ActivityTimer = 1.0f;
            }

            return true;
        }

        public bool TryUnassign(CrewMember crew, out string message)
        {
            message = string.Empty;
            if (crew == null)
            {
                message = Localization.T("log.no_selection");
                return false;
            }

            if (crew.IsImprisoned)
            {
                message = Localization.T("brig.cannot_assign_imprisoned", crew.FirstName);
                return false;
            }

            if (crew.AssignedRoom == null)
            {
                message = Localization.T("log.already_deck", crew.FirstName);
                return false;
            }

            RoomState room = crew.AssignedRoom;
            room.Unassign(crew);
            crew.TargetRoom = null;
            crew.CurrentJob = null;
            crew.ActivityState = CrewActivityState.Idle;
            message = Localization.T("log.unassign", crew.FirstName);
            return true;
        }

        public bool TryBuildRoom(int slotIndex, RoomDefinition definition, out string message)
        {
            message = string.Empty;

            if (definition == null)
            {
                message = Localization.T("log.build_invalid");
                return false;
            }

            if (slotIndex < 0 || slotIndex >= Rooms.Count)
            {
                message = Localization.T("log.build_invalid");
                return false;
            }

            RoomState room = Rooms[slotIndex];
            if (room.IsBuilt)
            {
                message = Localization.T("log.build_occupied");
                return false;
            }

            if (!definition.buildable)
            {
                message = Localization.T("log.build_not_buildable");
                return false;
            }

            if (definition.unique && HasBuiltRoom(definition.type))
            {
                message = Localization.T("log.build_unique");
                return false;
            }

            if (Materials < definition.buildCost)
            {
                message = Localization.T("log.build_no_material", definition.buildCost, Materials);
                return false;
            }

            Materials -= definition.buildCost;
            room.InstanceNumber = NextInstanceNumber(definition.type);
            room.Definition = definition;
            message = Localization.T("log.build", room.DisplayName, definition.buildCost);
            return true;
        }

        public bool TryRepairHull(int materialCost, float amount, out string message)
        {
            message = string.Empty;

            if (Integrity >= Config.maxIntegrity)
            {
                message = Localization.T("log.repair_max");
                return false;
            }

            if (Materials < materialCost)
            {
                message = Localization.T("log.no_material", materialCost, Materials);
                return false;
            }

            Materials -= materialCost;
            Integrity = Mathf.Clamp(Integrity + amount, 0f, Config.maxIntegrity);
            message = Localization.T("log.repair", amount.ToString("0"), materialCost);
            return true;
        }

        public bool TryRecruitNext(out string message)
        {
            return TryRecruitNext(out message, out _);
        }

        public bool TryRecruitNext(out string message, out CrewMember recruited)
        {
            recruited = null;
            message = string.Empty;

            if (LivingCrewCount >= CrewCapacity)
            {
                message = Localization.T("log.recruit_full", LivingCrewCount, CrewCapacity);
                return false;
            }

            CrewDefinition next = Database != null && Database.crew != null
                ? Database.crew.FirstOrDefault(d => d != null && !usedCrewDefinitions.Contains(d))
                : null;

            if (next != null)
                recruited = AddCrew(next);
            else
                recruited = AddRandomCrew();

            if (Stats != null)
                Stats.CrewRecruited++;
            message = Localization.T("log.recruit", recruited.FullName);
            return true;
        }

        public CrewMember AddRandomCrew(bool enqueueForPrompt = true)
        {
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = CrewMember.CreateRandomCrew(Config, lib, Database != null ? Database.traits : null);
            Crew.Add(member);
            if (enqueueForPrompt)
            {
                PendingCustomizationCrew.Enqueue(member);
                OnCrewRecruited?.Invoke(member);
            }
            return member;
        }

        public CrewMember AddCrew(CrewDefinition definition, bool enqueueForPrompt = true)
        {
            if (definition == null)
                return null;

            usedCrewDefinitions.Add(definition);
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = new CrewMember(definition, Config, lib);
            Crew.Add(member);
            if (enqueueForPrompt)
            {
                PendingCustomizationCrew.Enqueue(member);
                OnCrewRecruited?.Invoke(member);
            }
            return member;
        }

        public void CleanupDeadCrew(List<string> log)
        {
            for (int i = Crew.Count - 1; i >= 0; i--)
            {
                CrewMember crew = Crew[i];
                if (crew.IsAlive)
                    continue;

                // Procesar duelo y trauma en supervivientes antes de podar relaciones
                CrewMentalHealthSystem.ProcessCrewBereavement(this, crew, Config, null);

                // Anular peleas activas
                StopFightInvolving(crew);

                // Retirar de expediciones activas si muriera mientras estaba registrada
                crew.IsOnExpedition = false;
                crew.ExpeditionTurnsRemaining = 0;
                if (Map != null && Map.Expedition != null && Map.Expedition.Looters != null)
                {
                    Map.Expedition.Looters.Remove(crew);
                    if (Map.Expedition.Looters.Count == 0)
                    {
                        Map.Expedition.RemainingSeconds = 0f;
                        Map.Expedition.TurnsRemaining = 0;
                    }
                }

                if (crew.AssignedRoom != null)
                    crew.AssignedRoom.Unassign(crew);

                Relationships.RemoveAll(relationship => relationship == null || relationship.Involves(crew));
                if (Stats != null)
                    Stats.CrewLost++;
                log?.Add(Localization.T("log.dead", crew.FullName));
                Crew.RemoveAt(i);
            }

            RelationshipSystem.Prune(this);
        }

        public int GetLastEventTurn(string eventId)
        {
            if (string.IsNullOrEmpty(eventId))
                return -999;

            return lastEventTurnByEventId.TryGetValue(eventId, out int turn) ? turn : -999;
        }

        public void MarkEventTriggered(string eventId, int turn)
        {
            if (string.IsNullOrEmpty(eventId))
                return;

            lastEventTurnByEventId[eventId] = turn;
        }

        public bool CheckGameOver()
        {
            if (IsGameOver)
                return true;

            if (Crew.Count == 0)
            {
                IsGameOver = true;
                GameOverReason = Localization.T("ui.gameover.crew_dead");
                return true;
            }

            if (Integrity <= 0.01f)
            {
                Integrity = 0f;
                IsGameOver = true;
                GameOverReason = Localization.T("ui.gameover.hull_broken");
                return true;
            }

            return false;
        }

        public void DamageIntegrity(float amount)
        {
            Integrity = Mathf.Clamp(Integrity - Mathf.Abs(amount), 0f, Config.maxIntegrity);
        }

        public void HealAll()
        {
            foreach (CrewMember crew in Crew)
            {
                crew.Health = crew.MaxHealth;
                crew.Hunger = 100f;
                crew.Energy = 100f;
                crew.Morale = 100f;
                crew.Trauma = 0f;
                crew.ClampValues();
            }
        }

        public void KillCrew(CrewMember crew)
        {
            if (crew == null)
                return;

            crew.Health = 0f;
            if (crew.AssignedRoom != null)
                crew.AssignedRoom.Unassign(crew);
        }

        private int NextInstanceNumber(RoomType type)
        {
            return CountBuiltRooms(type) + 1;
        }
    }
}
