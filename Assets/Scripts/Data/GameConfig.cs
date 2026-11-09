using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Valores de arranque y constantes de balance del prototipo.
    /// Todos los números viven aquí para poder iterar sin tocar los sistemas.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Recursos iniciales")]
        public int startingFood = 12;
        public int startingMaterials = 35;
        public int startingCrew = 3;
        public int maxCrew = 5;
        public float startingIntegrity = 100f;
        public float maxIntegrity = 100f;

        [Header("Estado inicial de la tripulación")]
        [Range(0f, 100f)] public float startingHunger = 80f;
        [Range(0f, 100f)] public float startingEnergy = 80f;
        [Range(0f, 100f)] public float startingMorale = 70f;
        [Range(0f, 100f)] public float startingHealth = 100f;
        [Range(0f, 100f)] public float startingTrauma = 0f;

        [Header("Consumo y necesidades por turno")]
        public int foodPerCrewPerTurn = 1;
        public float hungerRecoverPerMeal = 20f;
        public float hungerDecayPerTurn = 5f;
        public float energyWorkCost = 15f;
        public float energyRestGain = 30f;
        public float energyIdleGain = 5f;
        public float moraleBaseDecay = 3f;
        public float moraleLowNeedPenalty = 5f;
        public float lowNeedThreshold = 30f;
        public float restingMoraleGain = 2f;
        public float recreationMoraleGain = 12f;
        public float traumaRecoveryRest = 1f;
        public float traumaRecoveryRecreation = 2f;
        public float healthLossNoFood = 5f;
        public float healthLossNoEnergy = 3f;
        public float healthRecovery = 2f;
        public float healthRecoveryThreshold = 50f;

        [Header("Producción")]
        public float foodBasePerWorker = 2.2f;
        public float foodPerStrength = 0.25f;
        public float repairBasePerWorker = 1.4f;
        public float repairPerStrength = 0.15f;
        public float manitasRepairMultiplier = 1.5f;
        public float gymratWorkMultiplier = 1.2f;
        public float optimistMoraleBonus = 3f;
        public float pessimistMoralePenalty = 3f;

        [Header("Integridad del casco")]
        public float integrityWearPerTurn = 1f;
        public float pilotWearMultiplier = 0.5f;
        public int repairMaterialCost = 5;
        public float repairAmount = 10f;

        [Header("Eficiencia de trabajo")]
        [Range(0f, 1f)] public float efficiencyBase = 0.2f;
        [Range(0f, 1f)] public float efficiencyFromMorale = 0.4f;
        [Range(0f, 1f)] public float efficiencyFromEnergy = 0.4f;
        [Range(0f, 1f)] public float lowMoraleEfficiencyMultiplier = 0.6f;
        [Range(0f, 1f)] public float lowEnergyEfficiencyMultiplier = 0.5f;
        [Range(0f, 100f)] public float lowMoraleThreshold = 20f;
        [Range(0f, 100f)] public float lowEnergyThreshold = 20f;

        [Header("Eventos (Fase 2)")]
        [Range(0f, 1f)] public float eventChance = 0.55f;
        [Min(1)] public int firstEventTurn = 2;
        [Min(0)] public int eventMinGapTurns = 2;

        [Header("Afinidad (Fase 2)")]
        [Tooltip("Afinidad base por turno al compartir sala.")]
        public float affinityShareGain = 3f;
        public float affinityExtrovertBonus = 2f;
        public float affinityIntrovertPenalty = 1f;
        public float affinityOptimistBonus = 1f;
        public float affinityPessimistPenalty = 1f;
        [Range(0f, 100f)] public float friendThreshold = 25f;
        [Range(-100f, 0f)] public float rivalThreshold = -25f;
        public float friendMoraleBonus = 2f;
        public float rivalMoralePenalty = 2f;
        [Tooltip("Cuánto modula la afinidad media con los compañeros de sala la producción (0.15 = ±15%).")]
        [Range(0f, 1f)] public float affinityWorkBonus = 0.15f;

        [Header("Vientos, viajes y saqueo (Fase 3)")]
        [Min(1)] public int windCycleTurns = 3;
        [Min(1)] public int lootMaxParty = 3;
        [Range(0f, 1f)] public float landedDangerChance = 0.65f;
        [Tooltip("Factor base del botín según el tamaño de la partida.")]
        public float lootPartyBaseFactor = 0.75f;
        public float lootPartyFactorPerCrew = 0.15f;

        [Header("Generación Procedural y Rejugabilidad")]
        [Tooltip("Si es true, en cada inicio de partida los biomas y tipos de cada nodo exterior se asignan de forma aleatoria.")]
        public bool randomizeNodesOnNewRun = true;
        [Tooltip("Si es true, el patrón de viento con el que arranca la partida se elige al azar entre los disponibles.")]
        public bool randomizeStartingWind = true;

        [Header("Dificultad infinita (Fase 4)")]
        [Tooltip("Turnos que hay que sobrevivir para subir un nivel de presión.")]
        [Min(1)] public int difficultyTierTurns = 8;
        [Min(0)] public int difficultyMaxTier = 4;
        public float difficultyHullWearPerTier = 0.35f;
        [Range(0f, 0.2f)] public float difficultyEventChancePerTier = 0.04f;
        [Range(0f, 0.2f)] public float difficultyLandedDangerPerTier = 0.02f;
    }
}
