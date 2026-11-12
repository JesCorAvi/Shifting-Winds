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

        [Header("Simulación en Tiempo Real (Reloj Circadiano de 24 Horas)")]
        [Tooltip("Duración en segundos reales de 1 día completo (24h) de simulación a velocidad normal (1x).")]
        [Min(10f)] public float secondsPerDay = 180f;
        [Tooltip("Duración en segundos reales de 1 ciclo estándar de viaje o producción (por defecto 1/3 de día).")]
        [Min(5f)] public float secondsPerCycle = 60f;
        [Tooltip("Umbral de hambre crítica (< 25%) que activa la interrupción de supervivencia para ir a comer.")]
        [Range(5f, 50f)] public float criticalHungerThreshold = 25f;
        [Tooltip("Umbral de energía crítica (< 20%) que activa la interrupción de descanso para ir a dormir a camarotes.")]
        [Range(5f, 50f)] public float criticalEnergyThreshold = 20f;
        [Tooltip("Umbral de energía durante la noche (< 45%) para retirarse a dormir a los camarotes de forma autónoma.")]
        [Range(20f, 70f)] public float nightEnergyRestThreshold = 45f;
        [Tooltip("Tiempo en segundos que tarda un tripulante en comer en la cocina.")]
        [Min(1f)] public float eatingDuration = 10f;
        [Tooltip("Hambre recuperada al comer una ración en la cocina.")]
        [Min(5f)] public float eatingHungerRestore = 80f;
        [Tooltip("Tasa de recuperación progresiva de hambre por segundo al comer en la cocina.")]
        [Min(0.5f)] public float hungerRecoveryPerSecond = 8f;
        [Tooltip("Tasa de recuperación progresiva de energía por segundo al dormir en camarotes.")]
        [Min(0.5f)] public float sleepEnergyRecoveryPerSecond = 4f;
        [Tooltip("Tasa de cambio de afinidad continua por segundo entre tripulantes que comparten sala.")]
        [Min(0.005f)] public float affinityRatePerSecond = 0.08f;
        [Tooltip("Consumo de energía por segundo mientras se trabaja en un puesto.")]
        [Min(0f)] public float workEnergyCostPerSecond = 0.5f;
        [Tooltip("Recuperación pasiva de energía por segundo cuando el tripulante está inactivo en cubierta.")]
        [Min(0f)] public float idleEnergyRecoveryPerSecond = 0.2f;
        [Tooltip("Decaimiento de hambre por segundo en tiempo real.")]
        [Min(0f)] public float hungerDecayPerSecond = 0.35f;
        [Tooltip("Intervalo en segundos para reevaluar la cola de prioridades autónomas.")]
        [Min(0.5f)] public float aiPriorityEvaluationInterval = 1.5f;

        [Header("Director Narrativo y Meteorología Asíncrona")]
        [Tooltip("Tiempo mínimo en segundos de simulación entre comprobaciones aleatorias de eventos narrativos.")]
        [Min(10f)] public float minEventIntervalSeconds = 45f;
        [Tooltip("Tiempo máximo en segundos de simulación entre comprobaciones aleatorias de eventos narrativos.")]
        [Min(20f)] public float maxEventIntervalSeconds = 120f;
        [Tooltip("Horas de juego mínimas entre giros meteorológicos en las corrientes de viento.")]
        [Min(2f)] public float minWindShiftHours = 8f;
        [Tooltip("Horas de juego máximas entre giros meteorológicos en las corrientes de viento.")]
        [Min(4f)] public float maxWindShiftHours = 16f;
        [Tooltip("Horas de juego de antelación para emitir una alerta de cambio inminente de corrientes.")]
        [Min(0.5f)] public float windShiftWarningHours = 2f;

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

        [Header("Afinidad y Convivencia")]
        [Tooltip("Puntos requeridos para alcanzar Amor (muy bueno, derecha extrema).")]
        [Range(0f, 100f)] public float loveThreshold = 50f;
        [Tooltip("Puntos requeridos para alcanzar Amistad (bueno, derecha).")]
        [Range(0f, 100f)] public float friendThreshold = 15f;
        [Tooltip("Puntos para caer en Rivalidad (malo, izquierda).")]
        [Range(-100f, 0f)] public float rivalThreshold = -15f;
        [Tooltip("Puntos para caer en Enemigos (muy malo, izquierda extrema).")]
        [Range(-100f, 0f)] public float enemyThreshold = -50f;

        [Header("Buffs y Debuffs de Producción")]
        [Tooltip("Multiplicador positivo de producción al trabajar en Amor (+25%).")]
        [Range(0f, 1f)] public float loveWorkBonus = 0.25f;
        [Tooltip("Multiplicador positivo de producción al trabajar en Amistad (+15%).")]
        [Range(0f, 1f)] public float friendWorkBonus = 0.15f;
        [Tooltip("Penalización de producción al trabajar en Rivalidad (-15%).")]
        [Range(0f, 1f)] public float rivalWorkPenalty = 0.15f;
        [Tooltip("Penalización de producción al trabajar con Enemigos (-30%).")]
        [Range(0f, 1f)] public float enemyWorkPenalty = 0.30f;
        [Tooltip("Modulación general legado de afinidad media.")]
        [Range(0f, 1f)] public float affinityWorkBonus = 0.15f;

        [Header("Impacto en Moral")]
        public float loveMoraleBonus = 4f;
        public float friendMoraleBonus = 2f;
        public float rivalMoralePenalty = 2f;
        public float enemyMoralePenalty = 4f;

        [Header("Tiradas de Azar Ponderado y Convivencia")]
        [Tooltip("Probabilidad base de tirada positiva al compartir sala (0.5 = 50%).")]
        [Range(0f, 1f)] public float basePositiveInteractionChance = 0.50f;
        [Tooltip("Modificador porcentual por cada punto de compatibilidad de rasgos (0.10 = ±10%).")]
        public float traitSynergyWeight = 0.10f;
        [Tooltip("Ganancia mínima en tirada positiva.")]
        public float minInteractionGain = 2f;
        [Tooltip("Ganancia máxima en tirada positiva.")]
        public float maxInteractionGain = 6f;
        [Tooltip("Pérdida mínima en tirada negativa.")]
        public float minInteractionLoss = 2f;
        [Tooltip("Pérdida máxima en tirada negativa.")]
        public float maxInteractionLoss = 6f;

        [Header("Afinidad legado")]
        public float affinityShareGain = 3f;
        public float affinityExtrovertBonus = 2f;
        public float affinityIntrovertPenalty = 1f;
        public float affinityOptimistBonus = 1f;
        public float affinityPessimistPenalty = 1f;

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
