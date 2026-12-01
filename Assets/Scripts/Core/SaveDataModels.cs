using System;
using System.Collections.Generic;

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
        public float cycleTimer = 0f;
        public int simulationSpeed = 1;
        public float timeOfDayNormalized = 0.25f;
        public float eventDirectorTimer = 60f;
        public float windShiftTimerHours = 0f;
        public float hoursUntilWindShift = 12f;
        public bool windShiftWarningEmitted = false;
        public bool tutorialCompleted = false;
        public int currentTutorialStep = 0;
        public bool tutorialObjectiveCompleted = false;
        public bool tutorialLootObjectiveSeen = false;
        public int lastSurvivorEncounterLootRun = -999;

        public List<SavedCrewData> crew = new List<SavedCrewData>();
        public List<SavedRoomData> rooms = new List<SavedRoomData>();
        public List<SavedRoomData> exteriorStations = new List<SavedRoomData>();
        public List<SavedRelationshipData> relationships = new List<SavedRelationshipData>();
        public SavedMapData map = new SavedMapData();
        public SavedStatsData stats = new SavedStatsData();
        public List<SavedStorageItemData> storedItems = new List<SavedStorageItemData>();
        public List<SavedFightData> activeFights = new List<SavedFightData>();
        public List<string> processedBereavementDeaths = new List<string>();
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
        public float faith = 80f;

        public int baseStrength = 3;
        public int baseIntelligence = 3;
        public int baseFaith = 3;
        public float baseMaxHealth = 100f;

        public bool isOnExpedition;
        public int expeditionTurnsRemaining;
        public int assignedSlotIndex = -1; // 0..7 salas interiores, 100 timón, 101 mástil, 102 vigía, -1 desasignado

        public bool isImprisoned;
        public float studyProgress;
        public float trainProgress;
        public bool isFighting;

        public CrewAppearance appearance;
        public List<string> customTraitIds = new List<string>();
        public string definitionId;
        public List<string> jobPriorities = new List<string>();
        public List<SavedJobMasteryData> jobMastery = new List<SavedJobMasteryData>();
        public string activityState = "Idle";
    }

    [Serializable]
    public class SavedJobMasteryData
    {
        public string jobType;
        public float bonus;
    }

    [Serializable]
    public class SavedRoomData
    {
        public int slotIndex;
        public bool isBuilt;
        public string roomType;
        public int instanceNumber = 1;
        public int bonusBeds = 0;
        public bool isBroken;
        public float repairProgress;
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
        public bool isDiscovered;
        public bool isVisited;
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
        public float travelTotalDurationSeconds;
        public float travelRemainingSeconds;

        public List<SavedNodeStateData> nodeStates = new List<SavedNodeStateData>();

        public bool hasExpedition;
        public int expeditionNodeIndex;
        public int expeditionTotalTurns;
        public int expeditionTurnsRemaining;
        public float expeditionTotalDurationSeconds;
        public float expeditionRemainingSeconds;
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
}
