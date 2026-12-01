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
        public int startingFood = 15;
        public int startingMaterials = 20;
        public int startingCrew = 3;
        public int maxCrew = 10;
        public float startingIntegrity = 100f;
        public float maxIntegrity = 100f;

        [Header("Estado inicial de la tripulación")]
        [Range(0f, 100f)] public float startingHunger = 80f;
        [Range(0f, 100f)] public float startingEnergy = 80f;
        [Range(0f, 100f)] public float startingMorale = 70f;
        [Range(0f, 100f)] public float startingHealth = 100f;
        [Range(0f, 100f)] public float startingTrauma = 0f;
        [Range(0f, 100f)] public float startingFaith = 80f;

        [Header("Consumo y necesidades por turno")]
        public int foodPerCrewPerTurn = 1;
        public float hungerRecoverPerMeal = 20f;
        public float hungerDecayPerTurn = 5f;
        public float energyWorkCost = 15f;
        public float energyRestGain = 30f;
        public float energyIdleGain = 5f;
        public float moraleBaseDecay = 4.8f;
        public float moraleLowNeedPenalty = 7.5f;
        public float lowNeedThreshold = 30f;
        public float restingMoraleGain = 2f;
        public float recreationMoraleGain = 14f;
        public float traumaRecoveryRest = 1f;
        public float traumaRecoveryRecreation = 2.5f;
        public float healthLossNoFood = 9f;
        public float healthLossNoEnergy = 6f;
        public float healthRecovery = 1.5f;
        public float healthRecoveryThreshold = 60f;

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
        [Min(1f)] public float eatingDuration = 8f;
        [Tooltip("Hambre recuperada al comer una ración en la cocina.")]
        [Min(5f)] public float eatingHungerRestore = 80f;
        [Tooltip("Tasa de recuperación progresiva de hambre por segundo al comer en la cocina.")]
        [Min(0.5f)] public float hungerRecoveryPerSecond = 10f;
        [Tooltip("Tasa de recuperación progresiva de energía por segundo al dormir en camarotes.")]
        [Min(0.5f)] public float sleepEnergyRecoveryPerSecond = 3.2f;
        [Tooltip("Tasa de cambio de afinidad continua por segundo entre tripulantes que comparten sala.")]
        [Min(0.001f)] public float affinityRatePerSecond = 0.03f;
        [Tooltip("Intervalo en segundos entre interacciones sociales de convivencia (tiradas positivas o negativas según rasgos).")]
        [Min(5f)] public float relationshipInteractionIntervalSeconds = 20f;
        [Tooltip("Consumo de energía por segundo mientras se trabaja en un puesto.")]
        [Min(0f)] public float workEnergyCostPerSecond = 0.70f;
        [Tooltip("Recuperación pasiva de energía por segundo cuando el tripulante está inactivo en cubierta.")]
        [Min(0f)] public float idleEnergyRecoveryPerSecond = 0.10f;
        [Tooltip("Decaimiento de hambre por segundo en tiempo real.")]
        [Min(0f)] public float hungerDecayPerSecond = 0.85f;
        [Tooltip("Intervalo en segundos para reevaluar la cola de prioridades autónomas.")]
        [Min(0.5f)] public float aiPriorityEvaluationInterval = 1.5f;

        [Header("Director Narrativo y Meteorología Asíncrona")]
        [Tooltip("Tiempo mínimo en segundos de simulación entre comprobaciones aleatorias de eventos narrativos.")]
        [Min(10f)] public float minEventIntervalSeconds = 45f;
        [Tooltip("Tiempo máximo en segundos de simulación entre comprobaciones aleatorias de eventos narrativos.")]
        [Min(20f)] public float maxEventIntervalSeconds = 95f;
        [Tooltip("Horas de juego mínimas entre giros meteorológicos en las corrientes de viento.")]
        [Min(2f)] public float minWindShiftHours = 8f;
        [Tooltip("Horas de juego máximas entre giros meteorológicos en las corrientes de viento.")]
        [Min(4f)] public float maxWindShiftHours = 16f;
        [Tooltip("Horas de juego de antelación para emitir una alerta de cambio inminente de corrientes.")]
        [Min(0.5f)] public float windShiftWarningHours = 2f;

        [Header("Producción")]
        public float foodBasePerWorker = 2.4f;
        public float foodPerStrength = 0.36f;
        public float repairBasePerWorker = 1.35f;
        public float repairPerStrength = 0.15f;
        public float manitasRepairMultiplier = 1.5f;
        public float gymratWorkMultiplier = 1.2f;
        public float optimistMoraleBonus = 3f;
        public float pessimistMoralePenalty = 3f;

        [Header("Caza Aérea con Arpón")]
        [Tooltip("Gravedad aplicada al vuelo balístico del arpón (px/s^2 en espacio de pantalla).")]
        public float harpoonGravity = 720f;
        [Tooltip("Velocidad inicial de salida del proyectil (px/s).")]
        public float harpoonLaunchSpeed = 820f;
        [Tooltip("Influencia del viento en el desvío horizontal del arpón (px/s^2).")]
        public float harpoonWindInfluence = 60f;
        [Tooltip("Radio de tolerancia de colisión geométrica del objetivo (px).")]
        public float harpoonHitboxRadius = 54f;
        [Tooltip("Imprecisión base de apuntado angular (grados).")]
        public float harpoonBaseAngleNoise = 8.0f;
        [Tooltip("Reducción de ruido angular por cada punto de Fuerza del cazador.")]
        public float harpoonSkillNoiseReduction = 0.9f;
        [Tooltip("Número máximo de intentos/lanzamientos por sesión de caza.")]
        public int harpoonMaxAttempts = 3;
        [Tooltip("Duración de la fase de apuntado (s).")]
        public float harpoonAimDuration = 1.3f;
        [Tooltip("Duración de la anticipación / wind-up antes de soltar el arpón (s).")]
        public float harpoonWindUpDuration = 0.32f;
        [Tooltip("Duración del hit-stop en impacto exitoso (s).")]
        public float harpoonHitStopDuration = 0.08f;
        [Tooltip("Comida otorgada por cada acierto exitoso de caza (compensa el esfuerzo y la espera de la caza).")]
        public int harpoonFoodReward = 2;

        [Header("Integridad del casco")]
        public float integrityWearPerTurn = 2.8f;
        public float pilotWearMultiplier = 0.55f;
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
        [Tooltip("Duración en segundos reales por cada turno de expedición en tierra a velocidad normal (1x).")]
        [Min(5f)] public float expeditionSecondsPerTurn = 25f;
        [Min(1)] public int lootMaxParty = 3;
        [Range(0f, 1f)] public float landedDangerChance = 0.45f;
        [Tooltip("Factor base del botín según el tamaño de la partida.")]
        public float lootPartyBaseFactor = 0.55f;
        public float lootPartyFactorPerCrew = 0.25f;

        public float EffectiveExpeditionSecondsPerTurn =>
            expeditionSecondsPerTurn > 0f ? expeditionSecondsPerTurn : Mathf.Max(5f, secondsPerCycle * 0.45f);

        [Header("Generación Procedural y Rejugabilidad")]
        [Tooltip("Si es true, en cada inicio de partida los biomas y tipos de cada nodo exterior se asignan de forma aleatoria.")]
        public bool randomizeNodesOnNewRun = true;
        [Tooltip("Si es true, el patrón de viento con el que arranca la partida se elige al azar entre los disponibles.")]
        public bool randomizeStartingWind = true;

        [Header("Reposición del Mapa")]
        [Tooltip("Días de juego que tarda un nodo ya saqueado en recuperar 1 carga de botín (0 = sin reposición).")]
        [Min(0)] public int nodeLootReplenishTurns = 4;

        [Header("Dificultad infinita (Fase 4)")]
        [Tooltip("Turnos que hay que sobrevivir para subir un nivel de presión.")]
        [Min(1)] public int difficultyTierTurns = 4;
        [Min(0)] public int difficultyMaxTier = 4;
        public float difficultyHullWearPerTier = 0.75f;
        [Range(0f, 0.2f)] public float difficultyEventChancePerTier = 0.06f;
        [Range(0f, 0.2f)] public float difficultyLandedDangerPerTier = 0.05f;

        [Header("Almacenamiento y Capacidad de Recursos")]
        [Tooltip("Capacidad base inicial de Comida del dirigible.")]
        public int baseMaxFood = 50;
        [Tooltip("Capacidad base inicial de Materiales del dirigible.")]
        public int baseMaxMaterials = 60;
        [Tooltip("Capacidad adicional de Comida otorgada por cada sala de Almacenamiento construida.")]
        public int storageFoodBonus = 30;
        [Tooltip("Capacidad adicional de Materiales otorgada por cada sala de Almacenamiento construida.")]
        public int storageMaterialsBonus = 30;

        [Header("Camas y Supervivientes")]
        [Tooltip("Coste en Materiales para añadir 1 cama a la sala de Camas existente.")]
        [Min(0)] public int bedsUpgradeCost = 15;
        [Tooltip("Probabilidad de que aparezca un superviviente al final de una expedición, si la nave no está llena.")]
        [Range(0f, 1f)] public float survivorEncounterChance = 0.5f;
        [Tooltip("Expediciones de espera mínima entre dos encuentros de supervivientes.")]
        [Min(0)] public int survivorEncounterCooldownExpeditions = 3;

        [Header("Entrenamiento SHIFT (Biblioteca y Gimnasio)")]
        [Tooltip("Segundos de estudio continuo requeridos en la Biblioteca para aumentar permanentemente +1 de Inteligencia.")]
        [Min(5f)] public float libraryStudySecondsPerPoint = 120f;
        [Tooltip("Segundos de entrenamiento continuo requeridos en el Gimnasio para aumentar permanentemente +1 de Fuerza.")]
        [Min(5f)] public float gymTrainSecondsPerPoint = 120f;

        [Header("Cartógrafo y Predicción de Viento")]
        [Tooltip("Bonificación porcentual de reducción de tiempo de viaje por cada punto de Inteligencia del cartógrafo asignado.")]
        [Range(0.01f, 0.15f)] public float cartographerTravelSpeedBonusPerInt = 0.04f;
        [Tooltip("Inteligencia mínima requerida en el Cartógrafo para poder predecir y visualizar la dirección del próximo viento.")]
        public int cartographerWindPredictionThreshold = 3;

        [Header("Estados Psicológicos (Fe y Trauma)")]
        [Tooltip("Umbral de Fe moderada (< 40%). Probabilidad de desobedecer órdenes de prioridad.")]
        [Range(10f, 60f)] public float faithModerateThreshold = 40f;
        [Tooltip("Umbral de Fe crítica (< 15%). Ignora el 100% de prioridades y trabaja solo en lo que quiere.")]
        [Range(5f, 30f)] public float faithCriticalThreshold = 15f;
        [Tooltip("Probabilidad de que un tripulante en Fe moderada desobedezca la cola de prioridades.")]
        [Range(0f, 1f)] public float faithDisobeyChance = 0.45f;
        [Tooltip("Margen de histéresis de Fe para evitar oscilaciones rápidas entre estados.")]
        public float faithHysteresisMargin = 3f;

        [Tooltip("Umbral de Trauma moderado (> 50%). Se cansa más rápido al trabajar.")]
        [Range(30f, 80f)] public float traumaModerateThreshold = 50f;
        [Tooltip("Umbral de Trauma severo (> 85%). Se encierra en Camas y no sale hasta ser tratado.")]
        [Range(60f, 95f)] public float traumaSevereThreshold = 85f;
        [Tooltip("Multiplicador de gasto de energía para tripulantes con trauma moderado.")]
        public float traumaEnergyDrainMultiplier = 1.5f;
        [Tooltip("Margen de histéresis de Trauma para evitar oscilaciones rápidas.")]
        public float traumaHysteresisMargin = 3f;

        [Header("Tasas de Recuperación Psicológica y Orientador")]
        [Tooltip("Tasa de recuperación natural muy lenta por segundo en estado crítico de Fe.")]
        public float faithCriticalRecoveryRate = 0.03f;
        [Tooltip("Tasa de recuperación natural muy lenta por segundo en estado severo de Trauma.")]
        public float traumaSevereRecoveryRate = 0.03f;
        [Tooltip("Tasa de recuperación asistida por un Orientador activo para Fe crítica (hasta moderada).")]
        public float counselorFaithRecoveryRate = 0.60f;
        [Tooltip("Tasa de recuperación asistida por un Orientador activo para Trauma severo (hasta moderado).")]
        public float counselorTraumaRecoveryRate = 0.60f;
        [Tooltip("Tasa de recuperación pasiva normal de Fe en estado moderado.")]
        public float faithPassiveRecoveryRate = 0.12f;
        [Tooltip("Tasa de recuperación pasiva normal de Trauma en estado moderado.")]
        public float traumaPassiveRecoveryRate = 0.10f;

        [Header("Duelo por Muerte de un Allegado")]
        [Tooltip("Aumento de Trauma base por la muerte de un tripulante.")]
        public float bereavementBaseTrauma = 25f;
        [Tooltip("Multiplicador de trauma si el fallecido era Pareja/Amor.")]
        public float bereavementPartnerMultiplier = 2.0f;
        [Tooltip("Multiplicador de trauma si el fallecido era Amigo.")]
        public float bereavementFriendMultiplier = 1.0f;
        [Tooltip("Multiplicador de trauma si el fallecido era Neutral.")]
        public float bereavementNeutralMultiplier = 0.1f;
        [Tooltip("Multiplicador de trauma si el fallecido era Rival.")]
        public float bereavementRivalMultiplier = 0f;
        [Tooltip("Tope máximo de trauma que se puede ganar de una sola muerte.")]
        public float bereavementMaxTrauma = 50f;

        [Header("Decaimiento de Fe por Hambre y Mal Estado del Barco")]
        [Tooltip("Umbral de escasez de comida por debajo del cual desciende la Fe.")]
        public int foodShortageThreshold = 5;
        [Tooltip("Umbral de integridad del casco por debajo del cual desciende la Fe.")]
        public float integrityDamageThreshold = 55f;
        [Tooltip("Tasa de caída de Fe por segundo cuando hay escasez severa de comida.")]
        public float faithDecayRateHunger = 0.48f;
        [Tooltip("Tasa de caída de Fe por segundo cuando el casco está por debajo del umbral de integridad.")]
        public float faithDecayRateShipDamage = 0.35f;
        [Tooltip("Tasa adicional de caída de Fe por segundo por cada sala con avería localizada activa.")]
        public float faithDecayRatePerBrokenRoom = 0.20f;
        [Tooltip("Tope máximo de caída de Fe combinada por tick/segundo.")]
        public float faithDecayMaxPerTick = 0.90f;

        [Header("Sinergias de Amigos y Peleas de Rivales")]
        [Tooltip("Bonificación de eficiencia de trabajo al compartir sala con un Amigo (+20%).")]
        public float friendSynergyBonus = 0.20f;
        [Tooltip("Penalización de eficiencia de trabajo al compartir sala con un Rival (-20%).")]
        public float rivalEfficiencyPenalty = 0.20f;
        [Tooltip("Tasa de recuperación suave de Moral por segundo al compartir sala con un Amigo.")]
        public float friendSynergyMoraleRecovery = 0.05f;
        [Tooltip("Recuperación de Moral por ciclo para todos los tripulantes mientras haya un recreador activo.")]
        public float recreationTeamMoraleGain = 2.5f;
        [Tooltip("Intervalo en segundos entre chequeos de pelea para rivales en la misma sala.")]
        public float rivalFightInterval = 20f;
        [Tooltip("Probabilidad de disparar una pelea en cada chequeo entre rivales.")]
        public float rivalFightChance = 0.42f;
        [Tooltip("Duración en segundos de una pelea entre rivales.")]
        public float rivalFightDuration = 8f;
        [Tooltip("Daño de Salud por segundo que sufren ambos participantes durante una pelea.")]
        public float rivalFightDamagePerSecond = 3.5f;

        [Header("Averías Localizadas y Reparación del Taller")]
        [Tooltip("Probabilidad por ciclo de que ocurra una avería localizada en una sala aleatoria.")]
        public float roomBreakdownChancePerCycle = 0.22f;
        [Tooltip("Drenaje continuo extra de Integridad de casco por segundo por cada sala averiada.")]
        public float roomBreakdownIntegrityDrainPerSecond = 0.25f;
        [Tooltip("Tiempo en segundos que un operario del Taller debe trabajar para reparar una avería.")]
        public float roomBreakdownRepairDuration = 10f;
        [Tooltip("Coste en Materiales consumidos al reparar una avería localizada.")]
        public int roomBreakdownMaterialCost = 4;

        [Header("Ciclo Solar y Tintes Atmosféricos (4 Capas)")]
        [Tooltip("Capa 1: Tinte de Cielo en Amanecer (Rosa / Melocotón).")]
        public Color skyTintDawn = new Color(1.0f, 0.68f, 0.55f, 1f);
        [Tooltip("Capa 1: Tinte de Cielo en Día (Azul cielo original).")]
        public Color skyTintDay = new Color(0.48f, 0.72f, 0.96f, 1f);
        [Tooltip("Capa 1: Tinte de Cielo en Atardecer (Naranja intenso / Ámbar rojizo).")]
        public Color skyTintDusk = new Color(0.98f, 0.44f, 0.20f, 1f);
        [Tooltip("Capa 1: Tinte de Cielo en Noche (Azul marino muy oscuro).")]
        public Color skyTintNight = new Color(0.08f, 0.11f, 0.20f, 1f);

        [Tooltip("Capa 2: Tinte de Nubes en Amanecer (Rosado / Coral cálido).")]
        public Color cloudsTintDawn = new Color(1.0f, 0.82f, 0.76f, 1f);
        [Tooltip("Capa 2: Tinte de Nubes en Día (Blanco puro).")]
        public Color cloudsTintDay = Color.white;
        [Tooltip("Capa 2: Tinte de Nubes en Atardecer (Naranja / Dorado rojizo).")]
        public Color cloudsTintDusk = new Color(1.0f, 0.65f, 0.45f, 1f);
        [Tooltip("Capa 2: Tinte de Nubes en Noche (Azul grisáceo oscuro).")]
        public Color cloudsTintNight = new Color(0.28f, 0.32f, 0.44f, 1f);

        [Tooltip("Capa 3: Tinte de Montañas/Fondo en Amanecer (Cálido rosado / violáceo suave).")]
        public Color mountainsTintDawn = new Color(0.90f, 0.75f, 0.78f, 1f);
        [Tooltip("Capa 3: Tinte de Montañas/Fondo en Día (Blanco puro, verde natural).")]
        public Color mountainsTintDay = Color.white;
        [Tooltip("Capa 3: Tinte de Montañas/Fondo en Atardecer (Ámbar / Púrpura contraluz).")]
        public Color mountainsTintDusk = new Color(0.70f, 0.45f, 0.42f, 1f);
        [Tooltip("Capa 3: Tinte de Montañas/Fondo en Noche (Azul marino / Púrpura profundo).")]
        public Color mountainsTintNight = new Color(0.16f, 0.18f, 0.28f, 1f);

        [Tooltip("Capa 4: Tinte del Casco Exterior/Globo en Amanecer.")]
        public Color shipHullTintDawn = new Color(1.0f, 0.94f, 0.88f, 1f);
        [Tooltip("Capa 4: Tinte del Casco Exterior/Globo en Día.")]
        public Color shipHullTintDay = Color.white;
        [Tooltip("Capa 4: Tinte del Casco Exterior/Globo en Atardecer.")]
        public Color shipHullTintDusk = new Color(0.96f, 0.80f, 0.70f, 1f);
        [Tooltip("Capa 4: Tinte del Casco Exterior/Globo en Noche.")]
        public Color shipHullTintNight = new Color(0.50f, 0.55f, 0.68f, 1f);

        [Tooltip("Iluminación cálida interior para salas construidas durante la noche.")]
        public Color builtRoomNightTint = new Color(1.0f, 0.98f, 0.92f, 1f);
        [Tooltip("Oscurecimiento nocturno para bahías vacías sin construir.")]
        public Color unbuiltRoomNightTint = new Color(0.55f, 0.60f, 0.72f, 1f);

        [Header("Astros en Órbita y Degradados Atmosféricos Ricos")]
        [Tooltip("Escala relativa del Sol en pantalla.")]
        [Range(0.5f, 2.5f)] public float sunScale = 1.0f;
        [Tooltip("Escala relativa de la Luna en pantalla.")]
        [Range(0.5f, 2.5f)] public float moonScale = 1.0f;
        [Tooltip("Altura Y en pantalla del cenit de la órbita (punto más alto a mediodía).")]
        public float orbitZenithY = 120f;
        [Tooltip("Altura Y en pantalla donde los astros tocan el horizonte tras las montañas.")]
        public float orbitHorizonY = 560f;
        [Tooltip("Intensidad del volumen de luz y borde encendido (Rim Lighting) en nubes y montañas.")]
        [Range(0f, 2f)] public float rimLightIntensity = 1.0f;
        [Tooltip("Intensidad del haz de rayos de sol (God-Rays) al amanecer y atardecer.")]
        [Range(0f, 1f)] public float godRaysIntensity = 0.35f;

        [Header("Degradado de Cielo de 3 Paradas: Amanecer (Dawn)")]
        public Color skyDawnTop = new Color(0.18f, 0.11f, 0.32f, 1f);
        public Color skyDawnMid = new Color(0.85f, 0.30f, 0.52f, 1f);
        public Color skyDawnHorizon = new Color(1.0f, 0.72f, 0.35f, 1f);

        [Header("Degradado de Cielo de 3 Paradas: Mediodía (Day)")]
        public Color skyDayTop = new Color(0.12f, 0.42f, 0.74f, 1f);
        public Color skyDayMid = new Color(0.32f, 0.65f, 0.90f, 1f);
        public Color skyDayHorizon = new Color(0.68f, 0.86f, 0.99f, 1f);

        [Header("Degradado de Cielo de 3 Paradas: Atardecer (Dusk - image_1.png)")]
        public Color skyDuskTop = new Color(0.13f, 0.11f, 0.30f, 1f);
        public Color skyDuskMid = new Color(0.72f, 0.14f, 0.40f, 1f);
        public Color skyDuskHorizon = new Color(1.0f, 0.44f, 0.08f, 1f);

        [Header("Degradado de Cielo de 3 Paradas: Noche (Night)")]
        public Color skyNightTop = new Color(0.03f, 0.04f, 0.09f, 1f);
        public Color skyNightMid = new Color(0.07f, 0.09f, 0.18f, 1f);
        public Color skyNightHorizon = new Color(0.12f, 0.15f, 0.28f, 1f);
    }
}
