using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Resumen de los datos de la partida guardada para mostrar en la interfaz de inicio y carga.
    /// </summary>
    public struct SaveHeaderInfo
    {
        public int SlotIndex;
        public bool HasSave;
        public string ShipName;
        public int Turn;
        public int CrewCount;
        public int IntegrityPercent;
        public int Food;
        public int Materials;
        public string SaveDate;
        public string FormattedSummary;

        public bool Exists => HasSave;
        public string AirshipName => !string.IsNullOrEmpty(ShipName) ? ShipName : "Céfiro Errante";
        public int TurnNumber => Turn;
        public int HullIntegrity => IntegrityPercent;
        public string SavedAt => SaveDate;
    }

    /// <summary>
    /// DTO Serializable que almacena el estado completo de una partida para persistencia en JSON.
    /// Garantiza compatibilidad 100% con JsonUtility de Unity.
    /// </summary>
    [Serializable]
    public class SaveGameData
    {
        public int saveVersion = 1;
        public string timestamp;
        public string shipName = "Céfiro Errante";
        public int turn = 1;
        public int food = 10;
        public int materials = 30;
        public float integrity = 100f;
        public bool isGameOver = false;
        public string gameOverReason = "";
        public bool isInitialEmbarkationPending = false;
        public int lastEventTurn = -999;

        public List<SavedCrewData> crew = new List<SavedCrewData>();
        public List<SavedRoomData> rooms = new List<SavedRoomData>();
        public List<SavedRoomData> exteriorStations = new List<SavedRoomData>();
        public List<SavedRelationshipData> relationships = new List<SavedRelationshipData>();
        public SavedMapData map = new SavedMapData();
        public SavedStatsData stats = new SavedStatsData();
    }

    [Serializable]
    public class SavedCrewData
    {
        public string firstName;
        public string surname;
        public float health;
        public float hunger;
        public float energy;
        public float morale;
        public float trauma;

        public int baseStrength = 3;
        public int baseIntelligence = 3;
        public int baseFaith = 3;
        public float baseMaxHealth = 100f;

        public bool isOnExpedition;
        public int expeditionTurnsRemaining;
        public int assignedSlotIndex = -1; // 0..7 salas interiores, 100 timón, 101 mástil, 102 vigía, -1 desasignado

        public CrewAppearance appearance;
        public List<string> customTraitIds = new List<string>();
        public string definitionId;
    }

    [Serializable]
    public class SavedRoomData
    {
        public int slotIndex;
        public bool isBuilt;
        public string roomType;
        public int instanceNumber = 1;
    }

    [Serializable]
    public class SavedRelationshipData
    {
        public int crewAIndex;
        public int crewBIndex;
        public float affinity;
    }

    [Serializable]
    public class SavedNodeStateData
    {
        public int lootCharges;
        public int lastLootTurn = -999;
    }

    [Serializable]
    public class SavedMapData
    {
        public int currentNodeIndex;
        public bool isLanded;
        public int windPatternIndex;
        public int turnsUntilWindShift = 4;
        public bool hasTravel;
        public int travelFromNode;
        public int travelToNode;
        public int travelTotalTurns;
        public int travelTurnsRemaining;

        public List<SavedNodeStateData> nodeStates = new List<SavedNodeStateData>();

        public bool hasExpedition;
        public int expeditionNodeIndex;
        public int expeditionTotalTurns;
        public int expeditionTurnsRemaining;
        public List<int> expeditionCrewIndices = new List<int>();
    }

    [Serializable]
    public class SavedStatsData
    {
        public int eventsResolved;
        public int lootRuns;
        public int nodesVisited;
        public int crewRecruited;
        public int crewLost;
        public int foodLooted;
        public int materialsLooted;
        public int travelTurns;
        public int maxThreatTier;
    }

    /// <summary>
    /// Sistema de Guardado y Carga de Partida para Shifting Winds con 4 Ranuras independientes.
    /// Serializa el estado de la partida a JSON en persistentDataPath.
    /// </summary>
    public static class SaveSystem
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
                    lastEventTurn = state.LastEventTurn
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
                            instanceNumber = r.InstanceNumber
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
                            instanceNumber = s.InstanceNumber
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
                            baseStrength = c.BaseStrength,
                            baseIntelligence = c.BaseIntelligence,
                            baseFaith = c.BaseFaith,
                            baseMaxHealth = c.BaseMaxHealth,
                            isOnExpedition = c.IsOnExpedition,
                            expeditionTurnsRemaining = c.ExpeditionTurnsRemaining,
                            assignedSlotIndex = assignedIndex,
                            appearance = c.Appearance != null ? c.Appearance.Clone() : null,
                            definitionId = c.Definition != null ? c.Definition.name : ""
                        };

                        if (c.CustomTraits != null)
                        {
                            foreach (TraitDefinition td in c.CustomTraits)
                            {
                                if (td != null)
                                    sc.customTraitIds.Add(td.id.ToString());
                            }
                        }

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
                    }

                    if (state.Map.Nodes != null)
                    {
                        for (int i = 0; i < state.Map.Nodes.Count; i++)
                        {
                            MapNodeState ns = state.Map.Nodes[i];
                            data.map.nodeStates.Add(new SavedNodeStateData
                            {
                                lootCharges = ns != null ? ns.LootCharges : 0,
                                lastLootTurn = ns != null ? ns.LastLootTurn : -999
                            });
                        }
                    }

                    if (state.Map.Expedition != null)
                    {
                        data.map.hasExpedition = true;
                        data.map.expeditionNodeIndex = state.Map.Expedition.NodeIndex;
                        data.map.expeditionTotalTurns = state.Map.Expedition.TotalTurns;
                        data.map.expeditionTurnsRemaining = state.Map.Expedition.TurnsRemaining;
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
                            RoomDefinition def = FindRoomDefinition(database, srd.roomType);
                            if (def != null)
                            {
                                room.Definition = def;
                                room.InstanceNumber = srd.instanceNumber;
                            }
                        }
                    }
                }

                // Asegurar que las estaciones exteriores existen y están limpias
                state.InitExteriorStations();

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
                        BaseStrength = sc.baseStrength,
                        BaseIntelligence = sc.baseIntelligence,
                        BaseFaith = sc.baseFaith,
                        BaseMaxHealth = sc.baseMaxHealth,
                        IsOnExpedition = sc.isOnExpedition,
                        ExpeditionTurnsRemaining = sc.expeditionTurnsRemaining
                    };

                    if (sc.appearance != null)
                    {
                        c.Appearance = sc.appearance.Clone();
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
                        state.Map.Travel = new MapTravel
                        {
                            FromNodeIndex = data.map.travelFromNode,
                            ToNodeIndex = data.map.travelToNode,
                            TotalTurns = data.map.travelTotalTurns,
                            TurnsRemaining = data.map.travelTurnsRemaining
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
                            state.Map.Nodes.Add(new MapNodeState
                            {
                                LootCharges = sns.lootCharges,
                                LastLootTurn = sns.lastLootTurn
                            });
                        }
                    }

                    if (data.map.hasExpedition)
                    {
                        state.Map.Expedition = new MapExpedition
                        {
                            NodeIndex = data.map.expeditionNodeIndex,
                            TotalTurns = data.map.expeditionTotalTurns,
                            TurnsRemaining = data.map.expeditionTurnsRemaining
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
                    }
                    else
                    {
                        state.Map.Expedition = null;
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
