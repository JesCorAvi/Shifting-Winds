using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema de Guardado y Carga de Partida para Shifting Winds con 4 Ranuras independientes.
    /// Serializa el estado de la partida a JSON en persistentDataPath.
    /// </summary>
    public static partial class SaveSystem
    {
        public const int SlotCount = 4;
        private const string LegacySaveFileName = "shifting_winds_save.json";
        private const string SlotFilePrefix = "shifting_winds_slot_";

        public static event Action<int, int> OnGameSaved; // slotIndex, turn

        public static int ActiveSlotIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("SW_ActiveSaveSlot", 0), 0, SlotCount - 1);
            set => PlayerPrefs.SetInt("SW_ActiveSaveSlot", Mathf.Clamp(value, 0, SlotCount - 1));
        }

        public static string GetSaveFilePath(int slotIndex)
        {
            int index = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            return Path.Combine(Application.persistentDataPath, $"{SlotFilePrefix}{index + 1}.json");
        }

        public static string SaveFilePath => GetSaveFilePath(ActiveSlotIndex);

        public static void CheckMigration()
        {
            try
            {
                string legacyPath = Path.Combine(Application.persistentDataPath, LegacySaveFileName);
                string slot1Path = GetSaveFilePath(0);
                if (File.Exists(legacyPath) && !File.Exists(slot1Path))
                {
                    File.Copy(legacyPath, slot1Path);
                    Debug.Log("[SaveSystem] Migrado guardado previo a la Ranura 1.");
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Error en migración: {ex.Message}");
            }
        }

        public static bool HasSave(int slotIndex = -1)
        {
            CheckMigration();
            if (slotIndex < 0)
                slotIndex = ActiveSlotIndex;

            return File.Exists(GetSaveFilePath(slotIndex));
        }

        public static bool HasAnySave()
        {
            CheckMigration();
            for (int i = 0; i < SlotCount; i++)
            {
                if (File.Exists(GetSaveFilePath(i)))
                    return true;
            }
            return false;
        }

        public static int GetMostRecentSlotIndex()
        {
            CheckMigration();
            int bestSlot = 0;
            DateTime newest = DateTime.MinValue;
            for (int i = 0; i < SlotCount; i++)
            {
                string path = GetSaveFilePath(i);
                if (File.Exists(path))
                {
                    DateTime lastWrite = File.GetLastWriteTime(path);
                    if (lastWrite > newest)
                    {
                        newest = lastWrite;
                        bestSlot = i;
                    }
                }
            }
            return bestSlot;
        }

        public static SaveHeaderInfo GetSaveHeader(int slotIndex = -1)
        {
            CheckMigration();
            if (slotIndex < 0)
                slotIndex = ActiveSlotIndex;

            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);

            SaveHeaderInfo info = new SaveHeaderInfo
            {
                SlotIndex = slotIndex,
                HasSave = false,
                ShipName = "Céfiro Errante",
                Turn = 1,
                CrewCount = 0,
                IntegrityPercent = 100,
                Food = 0,
                Materials = 0,
                SaveDate = "",
                FormattedSummary = ""
            };

            string path = GetSaveFilePath(slotIndex);
            if (!File.Exists(path))
                return info;

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrEmpty(json))
                    return info;

                SaveGameData data = JsonUtility.FromJson<SaveGameData>(json);
                if (data != null)
                {
                    info.HasSave = true;
                    info.ShipName = !string.IsNullOrEmpty(data.shipName) ? data.shipName : "Céfiro Errante";
                    info.Turn = data.turn;
                    info.CrewCount = data.crew != null ? data.crew.Count : 0;
                    info.IntegrityPercent = Mathf.RoundToInt(data.integrity);
                    info.Food = data.food;
                    info.Materials = data.materials;
                    info.SaveDate = !string.IsNullOrEmpty(data.timestamp) ? data.timestamp : "";
                    info.FormattedSummary = $"{info.ShipName} • {Localization.T("ui.turn", info.Turn)} • {info.CrewCount} {Localization.T("ui.people")}";
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Error leyendo cabecera del slot {slotIndex + 1}: {ex.Message}");
            }

            return info;
        }

        public static List<SaveHeaderInfo> GetAllSlotHeaders()
        {
            List<SaveHeaderInfo> list = new List<SaveHeaderInfo>();
            for (int i = 0; i < SlotCount; i++)
            {
                list.Add(GetSaveHeader(i));
            }
            return list;
        }

        public static bool Save(GameState state, int slotIndex = -1)
        {
            if (state == null)
            {
                Debug.LogError("[SaveSystem] Intento de guardar un GameState nulo.");
                return false;
            }

            if (slotIndex < 0)
                slotIndex = ActiveSlotIndex;

            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            ActiveSlotIndex = slotIndex;

            try
            {
                SaveGameData data = new SaveGameData
                {
                    saveVersion = 1,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    shipName = state.ShipName,
                    turn = state.Turn,
                    food = state.Food,
                    materials = state.Materials,
                    integrity = state.Integrity,
                    isGameOver = state.IsGameOver,
                    gameOverReason = state.GameOverReason,
                    isInitialEmbarkationPending = state.IsInitialEmbarkationPending,
                    lastEventTurn = state.LastEventTurn,
                    timeOfDayNormalized = state.DayTimeNormalized,
                    eventDirectorTimer = state.EventDirectorTimer,
                    windShiftTimerHours = state.WindShiftTimerHours,
                    hoursUntilWindShift = state.HoursUntilWindShift,
                    windShiftWarningEmitted = state.WindShiftWarningEmitted,
                    tutorialCompleted = state.TutorialCompleted,
                    currentTutorialStep = (int)state.CurrentTutorialStep,
                    tutorialObjectiveCompleted = state.TutorialObjectiveCompleted,
                    tutorialLootObjectiveSeen = state.TutorialLootObjectiveSeen,
                    lastSurvivorEncounterLootRun = state.LastSurvivorEncounterLootRun
                };

                // Guardar salas interiores
                if (state.Rooms != null)
                {
                    for (int i = 0; i < state.Rooms.Count; i++)
                    {
                        RoomState r = state.Rooms[i];
                        data.rooms.Add(new SavedRoomData
                        {
                            slotIndex = r.SlotIndex,
                            isBuilt = r.IsBuilt,
                            roomType = r.Definition != null ? r.Definition.type.ToString() : "",
                            instanceNumber = r.InstanceNumber,
                            bonusBeds = r.BonusBeds,
                            isBroken = r.IsBroken,
                            repairProgress = r.RepairProgress
                        });
                    }
                }

                // Guardar estaciones exteriores
                if (state.ExteriorStations != null)
                {
                    for (int i = 0; i < state.ExteriorStations.Count; i++)
                    {
                        RoomState s = state.ExteriorStations[i];
                        data.exteriorStations.Add(new SavedRoomData
                        {
                            slotIndex = s.SlotIndex,
                            isBuilt = s.IsBuilt,
                            roomType = s.Definition != null ? s.Definition.type.ToString() : "",
                            instanceNumber = s.InstanceNumber,
                            isBroken = s.IsBroken,
                            repairProgress = s.RepairProgress
                        });
                    }
                }

                // Guardar tripulación
                if (state.Crew != null)
                {
                    for (int i = 0; i < state.Crew.Count; i++)
                    {
                        CrewMember c = state.Crew[i];
                        int assignedIndex = -1;
                        if (c.AssignedRoom != null)
                        {
                            assignedIndex = c.AssignedRoom.SlotIndex;
                        }

                        SavedCrewData sc = new SavedCrewData
                        {
                            firstName = c.CustomFirstName,
                            surname = c.CustomSurname,
                            health = c.Health,
                            hunger = c.Hunger,
                            energy = c.Energy,
                            morale = c.Morale,
                            trauma = c.Trauma,
                            faith = c.Faith,
                            baseStrength = c.BaseStrength,
                            baseIntelligence = c.BaseIntelligence,
                            baseFaith = c.BaseFaith,
                            baseMaxHealth = c.BaseMaxHealth,
                            isOnExpedition = c.IsOnExpedition,
                            expeditionTurnsRemaining = c.ExpeditionTurnsRemaining,
                            assignedSlotIndex = assignedIndex,
                            appearance = c.Appearance != null ? c.Appearance.Clone() : null,
                            definitionId = c.Definition != null ? c.Definition.name : "",
                            isImprisoned = c.IsImprisoned,
                            studyProgress = c.StudyProgress,
                            trainProgress = c.TrainProgress,
                            isFighting = c.IsFighting
                        };

                        if (c.CustomTraits != null)
                        {
                            foreach (TraitDefinition td in c.CustomTraits)
                            {
                                if (td != null)
                                    sc.customTraitIds.Add(td.id.ToString());
                            }
                        }

                        if (c.JobPriorities != null)
                        {
                            foreach (CrewJobType j in c.JobPriorities)
                                sc.jobPriorities.Add(j.ToString());
                        }
                        foreach (var kv in c.JobMastery)
                        {
                            if (kv.Value > 0f)
                                sc.jobMastery.Add(new SavedJobMasteryData { jobType = kv.Key.ToString(), bonus = kv.Value });
                        }
                        sc.activityState = c.ActivityState.ToString();

                        data.crew.Add(sc);
                    }
                }

                // Guardar relaciones
                if (state.Relationships != null)
                {
                    for (int i = 0; i < state.Relationships.Count; i++)
                    {
                        CrewRelationship rel = state.Relationships[i];
                        int idxA = state.Crew.IndexOf(rel.A);
                        int idxB = state.Crew.IndexOf(rel.B);
                        if (idxA >= 0 && idxB >= 0)
                        {
                            data.relationships.Add(new SavedRelationshipData
                            {
                                crewAIndex = idxA,
                                crewBIndex = idxB,
                                affinity = rel.Affinity
                            });
                        }
                    }
                }

                // Guardar Mapa
                if (state.Map != null)
                {
                    data.map.currentNodeIndex = state.Map.CurrentNodeIndex;
                    data.map.isLanded = state.Map.IsLanded;
                    data.map.windPatternIndex = state.Map.WindPatternIndex;
                    data.map.turnsUntilWindShift = state.Map.TurnsUntilWindShift;

                    if (state.Map.Travel != null)
                    {
                        data.map.hasTravel = true;
                        data.map.travelFromNode = state.Map.Travel.FromNodeIndex;
                        data.map.travelToNode = state.Map.Travel.ToNodeIndex;
                        data.map.travelTotalTurns = state.Map.Travel.TotalTurns;
                        data.map.travelTurnsRemaining = state.Map.Travel.TurnsRemaining;
                        data.map.travelTotalDurationSeconds = state.Map.Travel.TotalDurationSeconds;
                        data.map.travelRemainingSeconds = state.Map.Travel.RemainingSeconds;
                    }

                    if (state.Map.Nodes != null)
                    {
                        for (int i = 0; i < state.Map.Nodes.Count; i++)
                        {
                            MapNodeState ns = state.Map.Nodes[i];
                            data.map.nodeStates.Add(new SavedNodeStateData
                            {
                                lootCharges = ns != null ? ns.LootCharges : 0,
                                lastLootTurn = ns != null ? ns.LastLootTurn : -999,
                                isDiscovered = ns != null && ns.IsDiscovered,
                                isVisited = ns != null && ns.IsVisited
                            });
                        }
                    }

                    if (state.Map.Expedition != null)
                    {
                        data.map.hasExpedition = true;
                        data.map.expeditionNodeIndex = state.Map.Expedition.NodeIndex;
                        data.map.expeditionTotalTurns = state.Map.Expedition.TotalTurns;
                        data.map.expeditionTurnsRemaining = state.Map.Expedition.TurnsRemaining;
                        data.map.expeditionTotalDurationSeconds = state.Map.Expedition.TotalDurationSeconds;
                        data.map.expeditionRemainingSeconds = state.Map.Expedition.RemainingSeconds;
                        for (int i = 0; i < state.Map.Expedition.Looters.Count; i++)
                        {
                            int cIdx = state.Crew.IndexOf(state.Map.Expedition.Looters[i]);
                            if (cIdx >= 0)
                                data.map.expeditionCrewIndices.Add(cIdx);
                        }
                    }
                }

                // Guardar Estadísticas
                if (state.Stats != null)
                {
                    data.stats.eventsResolved = state.Stats.EventsResolved;
                    data.stats.lootRuns = state.Stats.LootRuns;
                    data.stats.nodesVisited = state.Stats.NodesVisited;
                    data.stats.crewRecruited = state.Stats.CrewRecruited;
                    data.stats.crewLost = state.Stats.CrewLost;
                    data.stats.foodLooted = state.Stats.FoodLooted;
                    data.stats.materialsLooted = state.Stats.MaterialsLooted;
                    data.stats.travelTurns = state.Stats.TravelTurns;
                    data.stats.maxThreatTier = state.Stats.MaxThreatTier;
                }

                SaveExtraFacilitiesData(state, data);

                string savePath = GetSaveFilePath(slotIndex);
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(savePath, json);
                Debug.Log($"[SaveSystem] Partida guardada con éxito en Ranura {slotIndex + 1} ({savePath})");
                OnGameSaved?.Invoke(slotIndex, data.turn);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Error guardando partida en Ranura {slotIndex + 1}: {ex}");
                return false;
            }
        }

        public static bool Load(GameState state, GameDatabase database, int slotIndex = -1)
        {
            if (state == null || database == null)
            {
                Debug.LogError("[SaveSystem] GameState o GameDatabase nulos al intentar cargar.");
                return false;
            }

            CheckMigration();
            if (slotIndex < 0)
                slotIndex = ActiveSlotIndex;

            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            string savePath = GetSaveFilePath(slotIndex);

            if (!File.Exists(savePath))
            {
                Debug.LogWarning($"[SaveSystem] No existe archivo de partida en la Ranura {slotIndex + 1}.");
                return false;
            }

            ActiveSlotIndex = slotIndex;

            try
            {
                string json = File.ReadAllText(savePath);
                SaveGameData data = JsonUtility.FromJson<SaveGameData>(json);
                if (data == null)
                {
                    Debug.LogError("[SaveSystem] No se pudo deserializar el archivo de guardado.");
                    return false;
                }

                // Restaurar escalares principales
                state.ShipName = !string.IsNullOrEmpty(data.shipName) ? data.shipName : "Céfiro Errante";
                state.Turn = Mathf.Max(1, data.turn);
                state.Food = data.food;
                state.Materials = data.materials;
                state.Integrity = data.integrity;
                state.IsGameOver = data.isGameOver;
                state.GameOverReason = data.gameOverReason;
                state.IsInitialEmbarkationPending = data.isInitialEmbarkationPending;
                state.LastEventTurn = data.lastEventTurn;
                state.DayTimeNormalized = data.timeOfDayNormalized > 0f ? data.timeOfDayNormalized : 0.25f;
                state.EventDirectorTimer = data.eventDirectorTimer > 0f ? data.eventDirectorTimer : 60f;
                state.WindShiftTimerHours = data.windShiftTimerHours;
                state.HoursUntilWindShift = data.hoursUntilWindShift > 0f ? data.hoursUntilWindShift : 12f;
                state.WindShiftWarningEmitted = data.windShiftWarningEmitted;
                state.TutorialCompleted = data.tutorialCompleted || (data.turn > 1 && !data.isInitialEmbarkationPending);
                state.CurrentTutorialStep = (TutorialStepId)data.currentTutorialStep;
                state.TutorialObjectiveCompleted = data.tutorialObjectiveCompleted;
                state.TutorialLootObjectiveSeen = data.tutorialLootObjectiveSeen;
                state.LastSurvivorEncounterLootRun = data.lastSurvivorEncounterLootRun;

                // Restaurar Salas Interiores
                for (int i = 0; i < state.Rooms.Count; i++)
                {
                    RoomState room = state.Rooms[i];
                    room.Workers.Clear();
                    room.Definition = null;

                    if (data.rooms != null && i < data.rooms.Count)
                    {
                        SavedRoomData srd = data.rooms[i];
                        if (srd.isBuilt && !string.IsNullOrEmpty(srd.roomType))
                        {
                            // Migración: Retirada de Timón interior
                            if (srd.roomType == "Helm" || srd.roomType == "ExteriorHelm")
                            {
                                room.Definition = null;
                                room.InstanceNumber = 1;
                                room.IsBroken = false;
                            }
                            else
                            {
                                string lookupType = srd.roomType == "Camarotes" ? "Beds" : srd.roomType;
                                RoomDefinition def = FindRoomDefinition(database, lookupType);
                                if (def != null)
                                {
                                    room.Definition = def;
                                    room.InstanceNumber = srd.instanceNumber;
                                    room.BonusBeds = Mathf.Max(0, srd.bonusBeds);
                                    room.IsBroken = srd.isBroken;
                                    room.RepairProgress = srd.repairProgress;

                                    // Migración: el Taller ya no puede averiarse (es la única
                                    // estación capaz de reparar las demás salas).
                                    if (def.type == RoomType.Workshop && room.IsBroken)
                                    {
                                        room.IsBroken = false;
                                        room.RepairProgress = 0f;
                                        room.IsBeingRepaired = false;
                                        room.RepairWorker = null;
                                    }
                                }
                            }
                        }
                    }
                }

                // Asegurar que las estaciones exteriores existen y están limpias
                state.InitExteriorStations();
                if (data.exteriorStations != null)
                {
                    for (int i = 0; i < data.exteriorStations.Count && i < state.ExteriorStations.Count; i++)
                    {
                        state.ExteriorStations[i].IsBroken = data.exteriorStations[i].isBroken;
                        state.ExteriorStations[i].RepairProgress = data.exteriorStations[i].repairProgress;
                    }
                }

                // Restaurar Tripulantes
                state.Crew.Clear();
                state.PendingCustomizationCrew.Clear();

                CharacterCustomizationLibrary library = database.characterLibrary;

                for (int i = 0; i < data.crew.Count; i++)
                {
                    SavedCrewData sc = data.crew[i];
                    CrewDefinition def = FindCrewDefinition(database, sc.definitionId);
                    CrewMember c = new CrewMember(def, database.config, library)
                    {
                        CustomFirstName = sc.firstName,
                        CustomSurname = sc.surname,
                        Health = sc.health,
                        Hunger = sc.hunger,
                        Energy = sc.energy,
                        Morale = sc.morale,
                        Trauma = sc.trauma,
                        Faith = sc.faith > 0.01f ? sc.faith : (database.config != null ? database.config.startingFaith : 80f),
                        BaseStrength = Mathf.Clamp(sc.baseStrength, 1, CrewMember.MaxBaseStat),
                        BaseIntelligence = Mathf.Clamp(sc.baseIntelligence, 1, CrewMember.MaxBaseStat),
                        BaseFaith = sc.baseFaith,
                        BaseMaxHealth = sc.baseMaxHealth,
                        IsOnExpedition = sc.isOnExpedition,
                        ExpeditionTurnsRemaining = sc.expeditionTurnsRemaining,
                        IsImprisoned = sc.isImprisoned,
                        StudyProgress = sc.studyProgress,
                        TrainProgress = sc.trainProgress,
                        IsFighting = sc.isFighting
                    };

                    if (sc.appearance != null)
                    {
                        c.Appearance = sc.appearance.Clone();
                        c.Appearance.EnsureValidParts(library);
                    }

                    c.CustomTraits.Clear();
                    if (sc.customTraitIds != null && database.traits != null)
                    {
                        foreach (string tid in sc.customTraitIds)
                        {
                            if (System.Enum.TryParse<TraitId>(tid, out TraitId parsedId))
                            {
                                TraitDefinition td = database.traits.Find(t => t != null && t.id == parsedId);
                                if (td != null)
                                    c.CustomTraits.Add(td);
                            }
                        }
                    }

                    c.JobPriorities.Clear();
                    if (sc.jobPriorities != null && sc.jobPriorities.Count > 0)
                    {
                        foreach (string jStr in sc.jobPriorities)
                        {
                            if (System.Enum.TryParse<CrewJobType>(jStr, out CrewJobType parsedJob))
                                c.JobPriorities.Add(parsedJob);
                        }
                    }
                    c.JobMastery.Clear();
                    if (sc.jobMastery != null)
                    {
                        foreach (SavedJobMasteryData jm in sc.jobMastery)
                        {
                            if (jm != null && !string.IsNullOrEmpty(jm.jobType) && System.Enum.TryParse<CrewJobType>(jm.jobType, out CrewJobType parsedMasteryJob))
                                c.JobMastery[parsedMasteryJob] = Mathf.Clamp(jm.bonus, 0f, CrewMember.MaxJobMasteryBonus);
                        }
                    }
                    if (!string.IsNullOrEmpty(sc.activityState) && System.Enum.TryParse<CrewActivityState>(sc.activityState, out CrewActivityState parsedAct))
                    {
                        c.ActivityState = parsedAct;
                    }

                    // Invalida la caché de sprites para que se generen en alta resolución con filtrado bilineal
                    c.InvalidateSpriteCache(library);

                    state.Crew.Add(c);
                }

                // Asignar tripulantes a sus salas correspondientes
                for (int i = 0; i < data.crew.Count; i++)
                {
                    SavedCrewData sc = data.crew[i];
                    if (sc.assignedSlotIndex >= 0 && i < state.Crew.Count)
                    {
                        CrewMember c = state.Crew[i];
                        if (sc.assignedSlotIndex >= 100)
                        {
                            // Estaciones exteriores (100: Helm, 101: Mast, 102: Vigía)
                            RoomState station = state.ExteriorStations.Find(s => s.SlotIndex == sc.assignedSlotIndex);
                            if (station != null)
                            {
                                station.Assign(c);
                            }
                        }
                        else if (sc.assignedSlotIndex < state.Rooms.Count)
                        {
                            RoomState room = state.Rooms[sc.assignedSlotIndex];
                            if (room != null && room.IsBuilt)
                            {
                                room.Assign(c);
                            }
                        }
                    }
                }

                // Restaurar Relaciones
                state.Relationships.Clear();
                if (data.relationships != null)
                {
                    for (int i = 0; i < data.relationships.Count; i++)
                    {
                        SavedRelationshipData srd = data.relationships[i];
                        if (srd.crewAIndex >= 0 && srd.crewAIndex < state.Crew.Count &&
                            srd.crewBIndex >= 0 && srd.crewBIndex < state.Crew.Count)
                        {
                            CrewRelationship rel = new CrewRelationship(state.Crew[srd.crewAIndex], state.Crew[srd.crewBIndex])
                            {
                                Affinity = srd.affinity
                            };
                            state.Relationships.Add(rel);
                        }
                    }
                }

                // Restaurar Mapa
                if (state.Map == null)
                    state.Map = new MapState();

                if (data.map != null)
                {
                    state.Map.CurrentNodeIndex = data.map.currentNodeIndex;
                    state.Map.IsLanded = data.map.isLanded;
                    state.Map.WindPatternIndex = data.map.windPatternIndex;
                    state.Map.TurnsUntilWindShift = data.map.turnsUntilWindShift;

                    if (data.map.hasTravel)
                    {
                        float cycleSecs = (state.Config != null) ? state.Config.secondsPerCycle : 60f;
                        float totalSecs = data.map.travelTotalDurationSeconds > 0f ? data.map.travelTotalDurationSeconds : data.map.travelTotalTurns * cycleSecs;
                        float remSecs = data.map.travelRemainingSeconds > 0f ? data.map.travelRemainingSeconds : data.map.travelTurnsRemaining * cycleSecs;

                        state.Map.Travel = new MapTravel
                        {
                            FromNodeIndex = data.map.travelFromNode,
                            ToNodeIndex = data.map.travelToNode,
                            TotalTurns = data.map.travelTotalTurns,
                            TurnsRemaining = data.map.travelTurnsRemaining,
                            TotalDurationSeconds = totalSecs,
                            RemainingSeconds = remSecs
                        };
                    }
                    else
                    {
                        state.Map.Travel = null;
                    }

                    if (data.map.nodeStates != null && data.map.nodeStates.Count > 0)
                    {
                        state.Map.Nodes.Clear();
                        for (int i = 0; i < data.map.nodeStates.Count; i++)
                        {
                            SavedNodeStateData sns = data.map.nodeStates[i];
                            int maxNodeCharges = i < state.MapNodes.Count && state.MapNodes[i] != null
                                ? state.MapNodes[i].EffectiveLootCharges
                                : 1;
                            state.Map.Nodes.Add(new MapNodeState
                            {
                                LootCharges = Mathf.Clamp(sns.lootCharges, 0, maxNodeCharges),
                                LastLootTurn = sns.lastLootTurn,
                                IsDiscovered = sns.isDiscovered,
                                IsVisited = sns.isVisited || (i == state.Map.CurrentNodeIndex)
                            });
                        }
                    }

                    MapSystem.UpdateNodeDiscovery(state);

                    if (data.map.hasExpedition)
                    {
                        float expCycleSecs = state.Config != null ? state.Config.EffectiveExpeditionSecondsPerTurn : 25f;
                        float totalSecs = data.map.expeditionTotalDurationSeconds > 0f ? data.map.expeditionTotalDurationSeconds : Mathf.Max(5f, data.map.expeditionTotalTurns * expCycleSecs);
                        float remSecs = data.map.expeditionRemainingSeconds > 0f ? data.map.expeditionRemainingSeconds : Mathf.Max(5f, data.map.expeditionTurnsRemaining * expCycleSecs);

                        state.Map.Expedition = new MapExpedition
                        {
                            NodeIndex = data.map.expeditionNodeIndex,
                            TotalTurns = data.map.expeditionTotalTurns,
                            TurnsRemaining = data.map.expeditionTurnsRemaining,
                            TotalDurationSeconds = totalSecs,
                            RemainingSeconds = remSecs
                        };
                        state.Map.Expedition.Looters.Clear();
                        if (data.map.expeditionCrewIndices != null)
                        {
                            foreach (int cIdx in data.map.expeditionCrewIndices)
                            {
                                if (cIdx >= 0 && cIdx < state.Crew.Count)
                                    state.Map.Expedition.Looters.Add(state.Crew[cIdx]);
                            }
                        }

                        if (state.Map.Expedition.Looters.Count == 0)
                            state.Map.Expedition = null;
                    }
                    else
                    {
                        state.Map.Expedition = null;
                    }

                    // Reconciliar bandera IsOnExpedition para evitar tripulantes atascados de guardados corruptos
                    foreach (CrewMember crewMember in state.Crew)
                    {
                        if (crewMember == null) continue;
                        bool inExp = state.Map.Expedition != null && state.Map.Expedition.Looters.Contains(crewMember);
                        crewMember.IsOnExpedition = inExp;
                        crewMember.ExpeditionTurnsRemaining = inExp ? state.Map.Expedition.TurnsRemaining : 0;
                    }
                }

                // Restaurar Estadísticas
                if (state.Stats == null)
                    state.Stats = new RunStats();

                if (data.stats != null)
                {
                    state.Stats.EventsResolved = data.stats.eventsResolved;
                    state.Stats.LootRuns = data.stats.lootRuns;
                    state.Stats.NodesVisited = data.stats.nodesVisited;
                    state.Stats.CrewRecruited = data.stats.crewRecruited;
                    state.Stats.CrewLost = data.stats.crewLost;
                    state.Stats.FoodLooted = data.stats.foodLooted;
                    state.Stats.MaterialsLooted = data.stats.materialsLooted;
                    state.Stats.TravelTurns = data.stats.travelTurns;
                    state.Stats.MaxThreatTier = data.stats.maxThreatTier;
                }

                RestoreExtraFacilitiesData(state, data);

                Debug.Log($"[SaveSystem] Partida '{state.ShipName}' (Turno {state.Turn}, {state.Crew.Count} tripulantes) cargada correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Error cargando partida: {ex}");
                return false;
            }
        }

        public static bool DeleteSave(int slotIndex = -1)
        {
            if (slotIndex < 0)
                slotIndex = ActiveSlotIndex;

            slotIndex = Mathf.Clamp(slotIndex, 0, SlotCount - 1);
            string savePath = GetSaveFilePath(slotIndex);
            try
            {
                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                    Debug.Log($"[SaveSystem] Partida en Ranura {slotIndex + 1} eliminada.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] No se pudo borrar archivo de Ranura {slotIndex + 1}: {ex.Message}");
            }
            return false;
        }

        private static RoomDefinition FindRoomDefinition(GameDatabase database, string roomTypeName)
        {
            if (string.IsNullOrEmpty(roomTypeName))
                return null;

            if (database.startingRooms != null)
            {
                foreach (RoomDefinition r in database.startingRooms)
                {
                    if (r != null && r.type.ToString() == roomTypeName)
                        return r;
                }
            }

            if (database.buildableRooms != null)
            {
                foreach (RoomDefinition r in database.buildableRooms)
                {
                    if (r != null && r.type.ToString() == roomTypeName)
                        return r;
                }
            }

            return null;
        }

        private static CrewDefinition FindCrewDefinition(GameDatabase database, string definitionName)
        {
            if (string.IsNullOrEmpty(definitionName) || database.crew == null)
                return null;

            foreach (CrewDefinition c in database.crew)
            {
                if (c != null && c.name == definitionName)
                    return c;
            }

            return null;
        }
    }
}
