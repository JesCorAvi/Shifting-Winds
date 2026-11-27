using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Pruebas de humo sin dependencias de NUnit. Construyen un estado en
    /// memoria y comprueban los sistemas principales desde el menú del editor.
    /// Valida biomas, 19 nodos, 4 patrones de viento, timonel y expediciones.
    /// </summary>
    public static partial class LogicSmokeTests
    {
        private static int failures;

        [MenuItem("Shifting Winds/Validar lógica (smoke tests)")]
        public static void RunAll()
        {
            failures = 0;

            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            GameDatabase database = ScriptableObject.CreateInstance<GameDatabase>();
            TraitCompatibilityMatrix traitMatrix = ScriptableObject.CreateInstance<TraitCompatibilityMatrix>();
            List<RoomDefinition> rooms = new List<RoomDefinition>();
            List<CrewDefinition> crewDefinitions = new List<CrewDefinition>();
            List<BiomeDefinition> biomes = MapLibrary.CreateDefaultBiomes();
            List<MapNodeDefinition> mapNodes = MapLibrary.CreateDefaultNodes(biomes);
            List<WindPatternDefinition> windPatterns = MapLibrary.CreateDefaultWindPatterns(mapNodes.Count);

            try
            {
                config.startingCrew = 2;
                config.startingFood = 12;
                config.startingMaterials = 30;
                config.startingIntegrity = 100f;
                config.maxIntegrity = 100f;
                config.maxCrew = 5;
                config.startingHunger = 80f;
                config.startingEnergy = 80f;
                config.startingMorale = 70f;
                config.startingHealth = 100f;
                config.randomizeStartingWind = false;
                config.randomizeNodesOnNewRun = false;

                RoomDefinition beds = MakeRoom(RoomType.Beds, "Beds", 3, 2, false);
                RoomDefinition kitchen = MakeRoom(RoomType.Kitchen, "Kitchen", 0, 2, false);
                RoomDefinition workshop = MakeRoom(RoomType.Workshop, "Workshop", 0, 2, false);
                RoomDefinition recreation = MakeRoom(RoomType.Recreation, "Recreation", 0, 2, true);
                RoomDefinition storage = MakeRoom(RoomType.Storage, "Storage", 0, 0, true);
                RoomDefinition library = MakeRoom(RoomType.Library, "Library", 0, 2, true);
                RoomDefinition gym = MakeRoom(RoomType.Gym, "Gym", 0, 2, true);
                RoomDefinition brig = MakeRoom(RoomType.Brig, "Brig", 0, 2, true);
                RoomDefinition cartographer = MakeRoom(RoomType.Cartographer, "Cartographer", 0, 2, true);
                RoomDefinition counselor = MakeRoom(RoomType.Counselor, "Counselor", 0, 2, true);

                rooms.AddRange(new[] { beds, kitchen, workshop, recreation, storage, library, gym, brig, cartographer, counselor });

                CrewDefinition first = MakeCrew("Elena", "Nav");
                CrewDefinition second = MakeCrew("Marco", "Eng");
                crewDefinitions.AddRange(new[] { first, second });

                traitMatrix.SetDefaultCompatibilities();
                database.traitCompatibility = traitMatrix;
                database.config = config;
                database.startingRooms = new List<RoomDefinition> { workshop, beds, kitchen };
                database.buildableRooms = new List<RoomDefinition> { recreation, storage, library, gym, brig, cartographer, counselor };
                database.crew = new List<CrewDefinition> { first, second };
                database.traits = new List<TraitDefinition>();
                database.biomes = biomes;
                database.mapNodes = mapNodes;
                database.windPatterns = windPatterns;
                database.events = new List<EventDefinition>();

                GameState state = GameState.Create(database);

                Check(state.Crew.Count == 2, "starting crew");
                Check(state.Rooms[0].IsBuilt && state.Rooms[0].Definition.type == RoomType.Workshop, "starting workshop at slot 0");
                Check(state.Rooms[1].IsBuilt && state.Rooms[1].Definition.type == RoomType.Beds, "starting beds at slot 1");
                Check(state.Rooms[2].IsBuilt && state.Rooms[2].Definition.type == RoomType.Kitchen, "starting kitchen at slot 2");
                Check(!state.Rooms[3].IsBuilt && !state.Rooms[4].IsBuilt, "slots 3 and 4 start empty");
                Check(state.CrewCapacity == 3, "crew capacity from beds");
                Check(state.MapNodes.Count == 19, "19 map nodes generated");
                Check(database.biomes.Count >= 10, "10+ biomes registered");

                // Estaciones exteriores en cubierta (Timón, Mástil, Vigía)
                Check(state.ExteriorStations.Count == 3, "3 exterior stations initialized");
                Check(state.ExteriorHelm != null && state.ExteriorHelm.Capacity == 1, "exterior helm capacity 1");
                Check(state.MastStation != null && state.MastStation.Capacity == 2, "mast station capacity 2");
                Check(state.CrowNestStation != null && state.CrowNestStation.Capacity == 1, "crow nest capacity 1");

                // Timonel y bono de navegación en Timón exterior
                state.Crew[0].BaseIntelligence = 5;
                Check(state.TryAssign(state.Crew[0], state.ExteriorHelm, out string assignMessage), "assign crew to exterior helm");
                int helmsmanBonus = WindSystem.CalculateHelmsmanBonus(state);
                Check(helmsmanBonus >= 1, "helmsman bonus active for skilled pilot at exterior helm");

                // Asignar al mástil
                Check(state.TryAssign(state.Crew[1], state.MastStation, out assignMessage), "assign sailor to mast");
                Check(state.MastStation.Workers.Count == 1, "mast has 1 worker");

                // Asignar al vigía
                CrewMember scout = state.Crew.Count > 2 ? state.Crew[2] : state.AddRandomCrew(false);
                Check(state.TryAssign(scout, state.CrowNestStation, out assignMessage), "assign scout to crow nest");
                Check(state.CrowNestStation.Workers.Count == 1, "crow nest has 1 worker");

                // Devolver tripulante a cocina para continuar test de producción
                Check(state.TryAssign(state.Crew[1], state.Rooms[2], out assignMessage), "reassign second crew to kitchen");
                float food = RoomSystem.EstimateFoodProduction(state.Rooms[2], state);
                Check(food > 0f, "kitchen production");

                // Sistema de relaciones: escala bipolar, 5 estados y buffs/debuffs
                CrewMember workerA = state.Crew[0];
                CrewMember workerB = state.Crew[1];
                Check(state.TryAssign(workerA, state.Rooms[2], out assignMessage), "assign workerA also to kitchen");
                CrewRelationship rel = RelationshipSystem.GetOrCreate(state, workerA, workerB);

                // Neutral (0f): multiplicador 1.0f exacto (sin alteración)
                rel.Affinity = 0f;
                Check(rel.GetTier(config) == RelationshipTier.Neutral, "tier neutral at 0");
                Check(Mathf.Approximately(RelationshipSystem.TeamworkMultiplier(state, workerA), 1f), "neutral teamwork multiplier 1.0");

                // Amistad y Amor: Buffs positivos
                rel.Affinity = 25f;
                Check(rel.GetTier(config) == RelationshipTier.Friendship, "tier friendship at 25");
                Check(RelationshipSystem.TeamworkMultiplier(state, workerA) > 1.0f, "friendship gives production buff");

                rel.Affinity = 60f;
                Check(rel.GetTier(config) == RelationshipTier.Love, "tier love at 60");
                Check(RelationshipSystem.TeamworkMultiplier(state, workerA) > 1.2f, "love gives strong production buff");

                // Rivalidad y Enemigos: Debuffs negativos
                rel.Affinity = -25f;
                Check(rel.GetTier(config) == RelationshipTier.Rivalry, "tier rivalry at -25");
                Check(RelationshipSystem.TeamworkMultiplier(state, workerA) < 1.0f, "rivalry gives production debuff");

                rel.Affinity = -60f;
                Check(rel.GetTier(config) == RelationshipTier.Enemies, "tier enemies at -60");
                Check(RelationshipSystem.TeamworkMultiplier(state, workerA) < 0.8f, "enemies gives severe production debuff");

                // Matriz de afinidad y sinergia oculta
                Check(traitMatrix.GetCompatibility(TraitId.Extrovertido, TraitId.Extrovertido) > 0f, "extrovert positive synergy");
                Check(traitMatrix.GetCompatibility(TraitId.Optimista, TraitId.Pesimista) < 0f, "optimist-pessimist negative clash");

                // Eventos drásticos de relación (giros dramáticos)
                RelationshipEventDefinition breakupEvt = EventLibrary.CreateBreakup();
                RelationshipEventDefinition hateToLoveEvt = EventLibrary.CreateHateToLove();

                rel.Affinity = 60f; // En Amor
                Check(breakupEvt.TryFindEligiblePair(state, out CrewMember pairA, out CrewMember pairB), "eligible pair in Love found for breakup");
                Check(pairA != null && pairB != null, "breakup targets valid crew");

                // Resolver opción por defecto: fuerza salto a Enemigos (-75)
                EventSystem.EventResolution breakupRes = EventSystem.Resolve(state, breakupEvt, 0, new List<string>(), null, null, pairA, pairB);
                Check(breakupRes != null, "breakup event resolved");
                Check(rel.GetTier(config) == RelationshipTier.Enemies, "breakup forced tier jump from Love to Enemies");
                Check(rel.Affinity <= -70f, "breakup forced negative affinity value");
                Check(!string.IsNullOrEmpty(breakupEvt.GetTitle(pairA.FirstName, pairB.FirstName)), "breakup bilingual title resolved");
                Check(!string.IsNullOrEmpty(breakupEvt.GetDescription(pairA.FirstName, pairB.FirstName)), "breakup bilingual desc resolved");
                Check(!string.IsNullOrEmpty(breakupEvt.options[0].GetLabel()), "breakup bilingual option label resolved");
                Check(!string.IsNullOrEmpty(breakupRes.Outcome.GetText(pairA.FirstName)), "breakup outcome text resolved");

                // Giro inverso: Del odio al amor (fuerza salto a Amor +75)
                Check(hateToLoveEvt.TryFindEligiblePair(state, out pairA, out pairB), "eligible pair in Enemies found for hate-to-love");
                EventSystem.EventResolution loveRes = EventSystem.Resolve(state, hateToLoveEvt, 0, new List<string>(), null, null, pairA, pairB);
                Check(loveRes != null, "hate-to-love event resolved");
                Check(rel.GetTier(config) == RelationshipTier.Love, "hate-to-love forced tier jump from Enemies to Love");
                Check(rel.Affinity >= 70f, "hate-to-love forced positive affinity value");

                Object.DestroyImmediate(breakupEvt);
                Object.DestroyImmediate(hateToLoveEvt);

                // --- Smoke Tests para las Nuevas Variables de Eventos ---
                EventDefinition varEvt = ScriptableObject.CreateInstance<EventDefinition>();
                varEvt.eventId = "test_var_evt";
                varEvt.minTurn = 1;
                varEvt.requireLowFood = true;
                varEvt.maxFoodThreshold = 3;

                EventOption varOpt = new EventOption
                {
                    labelEnglish = "Test Choice",
                    labelSpanish = "Elección Test",
                    requiredFood = 2,
                    requiredStat = CrewStatType.Strength,
                    minStatValue = 2,
                    defaultOutcome = new EventOutcome
                    {
                        textEnglish = "Success with variables",
                        textSpanish = "Éxito con variables",
                        groupHunger = -15f
                    }
                };
                varEvt.options.Add(varOpt);

                // Comprobación de umbrales de recursos
                int originalFood = state.Food;
                state.Food = 10;
                Check(!EventSystem.IsEligible(state, varEvt), "event blocked by high food threshold");
                state.Food = 3;
                Check(EventSystem.IsEligible(state, varEvt), "event eligible under low food threshold");

                // Comprobación de costes de opción
                state.Food = 1; // Menos de los 2 requeridos
                Check(!EventSystem.CanChooseOption(state, varOpt), "option blocked by insufficient food cost");
                state.Food = 5;
                Check(EventSystem.CanChooseOption(state, varOpt), "option allowed when food cost is satisfied");

                // Comprobación de stat check
                varOpt.minStatValue = 99; // Imposible
                Check(!EventSystem.CanChooseOption(state, varOpt), "option blocked by impossible strength stat check");
                varOpt.minStatValue = 2; // Tripulantes iniciales tienen >= 2
                Check(EventSystem.CanChooseOption(state, varOpt), "option allowed with valid strength stat check");

                // Resolución y aplicación de costes + hambre
                float hungerBefore = state.Crew[0].Hunger;
                EventSystem.EventResolution varRes = EventSystem.Resolve(state, varEvt, 0, new List<string>());
                Check(varRes != null, "variable test event resolved successfully");
                Check(state.Food == 3, "option food cost properly deducted (5 - 2 = 3)");
                Check(state.Crew[0].Hunger == hungerBefore - 15f, "outcome hunger modification properly applied");

                state.Food = originalFood;
                Object.DestroyImmediate(varEvt);

                // Vientos y patrones
                List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
                Check(routes.Count > 0, "active wind routes in current pattern");

                List<WindRoute> fromNest = WindSystem.GetRoutesFrom(state, 0);
                Check(fromNest.Count >= 2, "at least two routes out of the starting hub");

                // Navegación con vientos
                WindRoute chosenRoute = fromNest[0];
                Check(MapSystem.TryStartTravel(state, chosenRoute.toNode, out string travelMessage), "set sail to destination");
                Check(state.Map.Travel != null, "travel state committed");

                // Temporizador de viento CONGELADO durante el vuelo
                int shiftTurnsBefore = state.Map.TurnsUntilWindShift;
                MapSystem.ResolveTurn(state, new List<string>());
                Check(state.Map.TurnsUntilWindShift == shiftTurnsBefore, "wind shift frozen during flight");

                // Completar viaje
                for (int i = 1; i < chosenRoute.travelTurns; i++)
                {
                    MapSystem.ResolveTurn(state, new List<string>());
                    state.Turn++;
                }

                Check(state.Map.CurrentNodeIndex == chosenRoute.toNode, "arrival at destination");
                Check(state.Map.IsLanded, "ship landed on arrival");

                // Expedición en tierra: tripulantes desaparecen de salas
                CrewMember looter = state.Crew[1];
                looter.IsOnExpedition = true;
                looter.ExpeditionTurnsRemaining = 1;
                Check(!looter.IsWorking, "crew on expedition is not considered working in ship rooms");

                // Reset para dificultad
                looter.IsOnExpedition = false;
                int tierStep = Mathf.Max(1, config.difficultyTierTurns);
                state.Turn = 1;
                Check(DifficultySystem.GetTier(state) == 0, "calm difficulty at turn 1");
                state.Turn = 1 + tierStep;
                Check(DifficultySystem.GetTier(state) == 1, $"difficulty tier 1 at turn {1 + tierStep}");
                state.Turn = 1 + tierStep * 2;
                Check(DifficultySystem.GetTier(state) == 2, $"difficulty tier 2 at turn {1 + tierStep * 2}");
                state.Turn = 999;
                Check(DifficultySystem.GetTier(state) == config.difficultyMaxTier, "difficulty caps");

                RunStats stats = new RunStats
                {
                    EventsResolved = 2,
                    LootRuns = 1,
                    NodesVisited = 2,
                    CrewRecruited = 1,
                    CrewLost = 1,
                    FoodLooted = 5,
                    MaterialsLooted = 7,
                    TravelTurns = 4,
                    MaxThreatTier = 2
                };

                int score = stats.Score(20);
                Check(score > 0, "score is positive");
                Check(stats.Score(30) > score, "score grows with turns");

                // Verificación de plantillas del Asistente de Eventos
                var window = ScriptableObject.CreateInstance<EventManagerEditorWindow>();
                var presetEvt = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
                for (int p = 0; p <= 4; p++)
                {
                    window.ApplyPreset(presetEvt, p);
                    Check(!string.IsNullOrEmpty(presetEvt.titleSpanish), $"preset {p} sets spanish title");
                    Check(!string.IsNullOrEmpty(presetEvt.titleEnglish), $"preset {p} sets english title");
                    Check(presetEvt.options != null && presetEvt.options.Count > 0, $"preset {p} sets options");
                }
                Object.DestroyImmediate(presetEvt);
                Object.DestroyImmediate(window);

                // ==================== SMOKE TESTS: TIEMPO REAL, RELOJ CIRCADIANO Y PRIORIDADES AUTÓNOMAS ====================
                state.IsInitialEmbarkationPending = false;

                // 1. Fallback de prioridades autónomas
                CrewMember testWorker1 = state.Crew[0];
                CrewMember testWorker2 = state.Crew[1];

                if (testWorker1.AssignedRoom != null) testWorker1.AssignedRoom.Unassign(testWorker1);
                if (testWorker2.AssignedRoom != null) testWorker2.AssignedRoom.Unassign(testWorker2);
                Check(state.Crew[0].JobPriorities != null && state.Crew[0].JobPriorities.Count == 0, "crew starts with empty job queue by default");

                testWorker1.ActivityState = CrewActivityState.Idle;
                testWorker2.ActivityState = CrewActivityState.Idle;

                testWorker1.JobPriorities = new List<CrewJobType> { CrewJobType.Helm, CrewJobType.Repair };
                testWorker2.JobPriorities = new List<CrewJobType> { CrewJobType.Helm, CrewJobType.Repair };

                state.Integrity = 80f; // Forzar que Reparación requiera trabajo
                CrewAutonomousAISystem.EvaluateJobPriorities(testWorker1, state, config);
                CrewAutonomousAISystem.EvaluateJobPriorities(testWorker2, state, config);

                Check(testWorker1.AssignedRoom == state.ExteriorHelm && testWorker1.CurrentJob == CrewJobType.Helm, "Autonomous Priority 1: worker1 claimed ExteriorHelm");
                Check(testWorker2.AssignedRoom != null && testWorker2.AssignedRoom.Type == RoomType.Workshop && testWorker2.CurrentJob == CrewJobType.Repair, "Autonomous Priority 2 Fallback: worker2 fell back to Workshop because Helm was full");

                // 2. Interrupción por Supervivencia: Hambre y Sueño Progresivos
                // Prueba de Hambre crítica (< 25%)
                testWorker2.Hunger = 15f;
                state.Food = 5;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker2.ActivityState == CrewActivityState.WalkingToKitchen, "critical hunger interrupts work and routes worker to kitchen");
                Check(testWorker2.TargetRoom != null && testWorker2.TargetRoom.Type == RoomType.Kitchen, "target room set to kitchen");

                // Simular llegada a cocina y empezar a comer
                testWorker2.ActivityTimer = 0f;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker2.ActivityState == CrewActivityState.Eating, "worker entered eating state at kitchen");
                Check(state.Food == 4, "worker consumed 1 global food ration");

                // Comer progresivo: 1 segundo recupera ~8 puntos de hambre, sin llenar instantáneamente al 100%
                CrewAutonomousAISystem.Update(state, 1.0f);
                Check(testWorker2.Hunger > 15f && testWorker2.Hunger < 95f, "hunger recovered progressively (not instant 100%)");
                Check(testWorker2.ActivityState == CrewActivityState.Eating, "worker stays in eating state while recovering");

                // Finalizar comida al alcanzar umbral >= 95%
                testWorker2.Hunger = 96f;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker2.ActivityState != CrewActivityState.Eating, "worker finished eating upon reaching satisfied hunger");

                // Prueba de Energía crítica (< 20%)
                testWorker1.Energy = 10f;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker1.ActivityState == CrewActivityState.WalkingToCabin, "critical energy interrupts work and routes worker to beds");
                Check(testWorker1.TargetRoom != null && testWorker1.TargetRoom.Type == RoomType.Beds, "target room set to beds");

                testWorker1.ActivityTimer = 0f;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker1.ActivityState == CrewActivityState.Sleeping, "worker entered sleeping state in cabin");

                // Dormir progresivo: 1 segundo recupera ~4 puntos de energía
                CrewAutonomousAISystem.Update(state, 1.0f);
                Check(testWorker1.Energy > 10f && testWorker1.Energy < 50f, "energy recovered progressively (not instant 100%)");
                Check(testWorker1.ActivityState == CrewActivityState.Sleeping, "worker stays sleeping while recovering energy");

                // Simular descanso completo (100%)
                testWorker1.Energy = 99.8f;
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker1.Energy >= 100f, "energy fully restored to 100%");
                Check(testWorker1.ActivityState != CrewActivityState.Sleeping, "worker woke up and released bed");

                // 3. Reloj Circadiano de 24 Horas y Fases Solares
                state.DayTimeNormalized = 0.25f; // 06:00 AM
                Check(state.CurrentHour == 6 && state.CurrentMinute == 0, "circadian hour is 06:00 at normalized 0.25");
                Check(state.FormattedTime == "06:00", "formatted time is 06:00");
                Check(state.SolarPhase == SolarPhase.Dawn, "solar phase is Dawn at 06:00");
                Check(state.SolarPhaseSymbol == "Dawn", "solar symbol is dawn at 06:00");

                state.DayTimeNormalized = 0.50f; // 12:00 PM
                Check(state.CurrentHour == 12 && state.SolarPhase == SolarPhase.Day, "solar phase is Day at 12:00");
                Check(state.SolarPhaseSymbol == "Day", "solar symbol is day at 12:00");

                state.DayTimeNormalized = 0.80f; // 19:12
                Check(state.CurrentHour == 19 && state.SolarPhase == SolarPhase.Dusk, "solar phase is Dusk at 19:12");

                state.DayTimeNormalized = 0.95f; // 22:48
                Check(state.CurrentHour == 22 && state.SolarPhase == SolarPhase.Night, "solar phase is Night at 22:48");
                Check(state.IsNight, "IsNight is true during night hours");
                Check(state.SolarPhaseSymbol == "Night", "solar symbol is night at 22:48");

                // 4. Descanso Nocturno Permisivo (< 45% de energía)
                testWorker2.Energy = 40f; // No es crítica (< 20%), pero en noche (< 45%) debe ir a dormir
                CrewAutonomousAISystem.Update(state, 0.1f);
                Check(testWorker2.ActivityState == CrewActivityState.WalkingToCabin, "night permissive threshold sends tired worker to sleep");

                // 5. Transición Orgánica de Día al Amanecer (06:00 AM)
                int turnBeforeDawn = state.Turn;
                state.DayTimeNormalized = 0.2495f; // Justo antes de las 06:00 AM (0.2500)
                SimulationTimeSystem simTime = new SimulationTimeSystem();
                simTime.UpdateSimulation(state, 1.0f, null);
                Check(state.Turn == turnBeforeDawn + 1, "day advanced organically upon crossing 06:00 AM Dawn");

                // 6. Viaje en Tiempo Real y Cuenta Atrás en Segundos
                state.Map.IsLanded = false;
                List<WindRoute> validRoutes = WindSystem.GetRoutesFrom(state, state.Map.CurrentNodeIndex);
                if (validRoutes == null || validRoutes.Count == 0)
                {
                    state.Map.CurrentNodeIndex = 0;
                    MapSystem.UpdateNodeDiscovery(state);
                    validRoutes = WindSystem.GetRoutesFrom(state, 0);
                }
                int testDest = (validRoutes != null && validRoutes.Count > 0) ? validRoutes[0].toNode : 13;
                bool travelOk = MapSystem.TryStartTravel(state, testDest, out string travelMsg);
                Check(travelOk && state.Map.Travel != null, "travel started to valid reachable node");
                Check(state.Map.Travel.TotalDurationSeconds > 0f, "travel total duration initialized in seconds");
                Check(state.Map.Travel.RemainingSeconds == state.Map.Travel.TotalDurationSeconds, "travel remaining seconds initialized");

                float initialRemaining = state.Map.Travel.RemainingSeconds;
                float eventTimerBefore = state.EventDirectorTimer;
                simTime.UpdateSimulation(state, 2.0f, null);
                Check(state.Map.Travel.RemainingSeconds < initialRemaining, "travel remaining seconds counts down with continuous simulation update");
                Check(state.EventDirectorTimer < eventTimerBefore, "async event director timer counts down");

                // 6b. Expedición en Tiempo Real: Despacho, Bloqueo de Despegue, Retorno Automático y Balance
                GameObject tempExpGo = new GameObject("SmokeTestExpeditionCtrl");
                try
                {
                    GameController expCtrl = tempExpGo.AddComponent<GameController>();
                    expCtrl.Initialize(database);
                    GameState expState = expCtrl.State;
                    expState.IsInitialEmbarkationPending = false;
                    expState.Map.CurrentNodeIndex = 1; // Bosque con botín
                    expState.Map.IsLanded = true;
                    CrewMember expLooter = expState.Crew[0];
                    int foodBefore = expState.Food;
                    int matsBefore = expState.Materials;

                    bool dispatched = expCtrl.StartLoot(new[] { expLooter });
                    Check(dispatched && expState.Map.Expedition != null, "real expedition dispatched via GameController");
                    Check(expState.Map.IsExpeditionActive && expLooter.IsOnExpedition, "expedition active and looter flagged off-ship");
                    Check(Mathf.Approximately(expState.Map.Expedition.TotalDurationSeconds, config.EffectiveExpeditionSecondsPerTurn), "expedition uses balanced EffectiveExpeditionSecondsPerTurn");

                    // No debe permitir despegar ni iniciar viaje mientras hay expedición activa
                    Check(!expCtrl.TakeOff() && expState.Map.IsLanded, "takeoff blocked while expedition is active");
                    Check(!MapSystem.CanLoot(expState), "cannot start second expedition while one is active");

                    float expInitRem = expState.Map.Expedition.RemainingSeconds;
                    expCtrl.SimulationTime.UpdateSimulation(expState, 0.2f, expCtrl);
                    Check(expState.Map.Expedition.RemainingSeconds < expInitRem, "expedition remaining seconds counts down continuously");

                    // Completar el tiempo de expedición simulando ticks continuos reales (clamped 0.2s/frame)
                    int safetyTicks = 0;
                    while (expState.Map.Expedition != null && safetyTicks++ < 250)
                    {
                        expCtrl.SimulationTime.UpdateSimulation(expState, 0.2f, expCtrl);
                    }
                    Check(expState.Map.Expedition == null, "real-time expedition automatically completes and clears Map.Expedition");
                    Check(!expLooter.IsOnExpedition && expLooter.ExpeditionTurnsRemaining == 0, "looter automatically returned on ship when timer expires");

                    // Si abrió evento de saqueo (y opcionalmente un evento de peligro posterior), resolver opciones elegibles
                    int eventSafety = 0;
                    while (expCtrl.HasPendingEvent && eventSafety++ < 4)
                    {
                        EventDefinition pending = expCtrl.PendingEvent;
                        int chosenIdx = 0;
                        IReadOnlyList<CrewMember> party = pending.category == EventCategory.Loot ? expCtrl.PendingLooters : null;
                        for (int optIdx = 0; optIdx < pending.options.Count; optIdx++)
                        {
                            if (EventSystem.CanChooseOption(expState, pending.options[optIdx], party))
                            {
                                chosenIdx = optIdx;
                                break;
                            }
                        }
                        expCtrl.ChooseEventOption(chosenIdx);
                        expCtrl.DismissEvent();
                    }

                    Check(!expCtrl.HasPendingEvent, "all expedition return events resolved cleanly");
                    Check(expState.Stats.FoodLooted > 0 || expState.Stats.MaterialsLooted > 0 || expState.Food > foodBefore || expState.Materials > matsBefore,
                        "base loot applied automatically after expedition resolution");

                    // Ahora sí debe permitir despegar
                    Check(expCtrl.TakeOff() && !expState.Map.IsLanded, "takeoff allowed cleanly once expedition has returned");

                    // Salvaguarda adicional: si quedara un tripulante marcado IsOnExpedition sin Expedition activo, tampoco despega
                    expState.Map.IsLanded = true;
                    expLooter.IsOnExpedition = true;
                    Check(!MapSystem.TryTakeOff(expState, out _), "takeoff strictly blocked whenever any crew has IsOnExpedition");
                    expLooter.IsOnExpedition = false;

                    // Escalado por tamaño de grupo y respeto de topes de almacenamiento en LootSystem
                    LootSystem.EstimateBaseLoot(expState.MapNodes[1], 1, config, out int f1, out int m1);
                    LootSystem.EstimateBaseLoot(expState.MapNodes[1], 3, config, out int f3, out int m3);
                    Check(f3 > f1 && m3 > m1, "larger expedition party scales rewards cleanly");

                    expState.Food = expState.MaxFood - 1;
                    LootSystem.ApplyBaseLoot(expState, 1, new[] { expLooter }, out _, out _, out _, null);
                    Check(expState.Food <= expState.MaxFood, "LootSystem respects MaxFood storage cap");
                }
                finally
                {
                    Object.DestroyImmediate(tempExpGo);
                }

                // 7. Persistencia de Prioridades, Reloj Circadiano y Viaje
                testWorker1.JobPriorities = new List<CrewJobType> { CrewJobType.Cook, CrewJobType.Scout, CrewJobType.Sail };
                testWorker1.ActivityState = CrewActivityState.Working;
                testWorker1.CurrentJob = CrewJobType.Cook;
                state.DayTimeNormalized = 0.65f;
                state.HoursUntilWindShift = 10f;
                state.WindShiftTimerHours = 4.5f;

                SaveSystem.Save(state, 3);
                GameState loaded = GameState.Create(database);
                bool loadSuccess = SaveSystem.Load(loaded, database, 3);
                Check(loadSuccess, "game loaded from slot 3");
                Check(loaded.Crew.Count >= 2, "loaded crew count");
                Check(loaded.Crew[0].JobPriorities != null && loaded.Crew[0].JobPriorities.Count == 3, "loaded crew has 3 job priorities");
                Check(loaded.Crew[0].JobPriorities[0] == CrewJobType.Cook, "first job priority is Cook");
                Check(loaded.Crew[0].JobPriorities[1] == CrewJobType.Scout, "second job priority is Scout");
                Check(loaded.Crew[0].JobPriorities[2] == CrewJobType.Sail, "third job priority is Sail");
                Check(loaded.Crew[0].ActivityState == CrewActivityState.Working, "loaded crew preserved working activity state");
                Check(loaded.Map.Travel != null && loaded.Map.Travel.RemainingSeconds > 0f, "loaded map travel preserved continuous countdown");
                Check(Mathf.Abs(loaded.DayTimeNormalized - 0.65f) < 0.01f, "loaded circadian time preserved");
                Check(Mathf.Abs(loaded.WindShiftTimerHours - 4.5f) < 0.01f, "loaded wind shift timer preserved");

                // 8. Nuevas Instalaciones, Bahías, Psique, Duelo y Averías
                RunFacilitiesSmokeTests(state, database);

                // 8.1. Los 4 Layouts de Navegación, Restricción por Vientos y Niebla de Guerra
                RunMapAndFogOfWarSmokeTests(state, database);

                // 9. Ciclo Solar Atmosférico Multicapa (Amanecer, Día, Atardecer, Noche)
                RunAtmosphericLightingSmokeTests(config);

                // 10. Astros en Órbita (Sol y Luna) y Degradados Ricos del Cielo
                RunCelestialAndGradientSmokeTests(config);

                // 11. Tutorial Interactivo Paso a Paso, Localización y Persistencia
                RunTutorialSmokeTests(state, database);

                // 12. Fauna Aérea Ambiental (Hormigas Cortahojas Aladas, 4 Variaciones y Aleteo UI Toolkit)
                RunAmbientFaunaSmokeTests(config);

                // 13. Caza Aérea con Arpón (Física Balística, Colisión Continua, Reintentos y Sprites Procedimentales)
                RunHarpoonSmokeTests(state, config);

                // 14. Personalización Modular (Personajes en escala de grises, recortes y recoloreado normalizado)
                RunPersonajesCustomizationSmokeTests();

                // 15. Eventos del PDF, Biomas, Rasgos Gated, Fe, Fuerza y Reposición de Saqueo
                RunPdfEventsAndTraitsSmokeTests(state, config);

                // 16. Balanceo integral: Recreación en tiempo real, desgaste en vuelo, dificultad y pool Danger/Ship
                {
                    GameState balState = GameState.Create(database);
                    balState.IsInitialEmbarkationPending = false;
                    CrewMember recWorker = balState.Crew[0];
                    CrewMember bystander = balState.Crew[1];
                    recWorker.Hunger = 80f; recWorker.Energy = 80f; recWorker.Morale = 50f; recWorker.Trauma = 20f;
                    bystander.Hunger = 80f; bystander.Energy = 80f; bystander.Morale = 50f;

                    RoomState recBay = balState.Rooms.Find(r => !r.IsBuilt);
                    recBay.Definition = recreation;
                    recBay.Assign(recWorker);
                    recWorker.ActivityState = CrewActivityState.Working;
                    recWorker.CurrentJob = CrewJobType.Recreation;

                    CrewAutonomousAISystem.Update(balState, 2.0f);
                    Check(recWorker.Morale > 50f && recWorker.Trauma < 20f,
                        "Recreation room actively heals worker morale and light trauma in real-time");

                    // Desgaste estructural mayor en vuelo y mitigado por Timonel
                    SimulationTimeSystem wearSim = new SimulationTimeSystem();
                    balState.Map.IsLanded = false;
                    balState.Map.Travel = null;
                    balState.Integrity = 100f;
                    wearSim.UpdateSimulation(balState, 0.2f, null);
                    float anchoredLoss = 100f - balState.Integrity;

                    balState.Map.Travel = new MapTravel { FromNodeIndex = 0, ToNodeIndex = 1, TotalTurns = 2, TurnsRemaining = 2, TotalDurationSeconds = 120f, RemainingSeconds = 120f };
                    balState.Integrity = 100f;
                    wearSim.UpdateSimulation(balState, 0.2f, null);
                    float flyingLoss = 100f - balState.Integrity;
                    Check(flyingLoss > anchoredLoss * 1.2f, "Airship suffers stronger hull wear while flying through currents");

                    balState.ExteriorHelm.Assign(bystander);
                    bystander.ActivityState = CrewActivityState.Working;
                    balState.Integrity = 100f;
                    wearSim.UpdateSimulation(balState, 0.2f, null);
                    float pilotedFlyingLoss = 100f - balState.Integrity;
                    Check(pilotedFlyingLoss < flyingLoss, "Active helmsman significantly mitigates flying hull wear");

                    // Cobertura del pool Danger y Ship incluso si database solo contiene eventos Loot
                    List<EventDefinition> defaults = EventLibrary.CreateDefaults();
                    int dangerCount = defaults.FindAll(e => e != null && e.category == EventCategory.Danger).Count;
                    int shipCount = defaults.FindAll(e => e != null && e.category == EventCategory.Ship).Count;
                    Check(dangerCount >= 3 && shipCount >= 4, "EventLibrary provides Danger ambushes and Ship contingencies");

                    Check(config.hungerDecayPerSecond >= 0.80f && config.integrityWearPerTurn >= 2.5f && config.difficultyTierTurns <= 5,
                        "Balanced survival pressure values configured");

                    foreach (var dEvt in defaults)
                        if (dEvt != null) Object.DestroyImmediate(dEvt);
                }
            }
            finally
            {
                foreach (MapNodeDefinition node in mapNodes)
                    Object.DestroyImmediate(node);

                foreach (BiomeDefinition biome in biomes)
                    Object.DestroyImmediate(biome);

                foreach (WindPatternDefinition pattern in windPatterns)
                    Object.DestroyImmediate(pattern);

                foreach (RoomDefinition room in rooms)
                    Object.DestroyImmediate(room);

                foreach (CrewDefinition crew in crewDefinitions)
                    Object.DestroyImmediate(crew);

                Object.DestroyImmediate(config);
                Object.DestroyImmediate(database);
                Object.DestroyImmediate(traitMatrix);
            }

            if (failures == 0)
                Debug.Log("[ShiftingWinds] Smoke tests de lógica: OK.");
            else
                Debug.LogError($"[ShiftingWinds] Smoke tests de lógica: {failures} fallo(s). Revisa la consola.");
        }

        private static RoomDefinition MakeRoom(
            RoomType type,
            string displayName,
            int beds,
            int workSlots,
            bool buildable)
        {
            RoomDefinition room = ScriptableObject.CreateInstance<RoomDefinition>();
            room.type = type;
            room.displayName = displayName;
            room.description = displayName;
            room.bedCapacity = beds;
            room.workSlots = workSlots;
            room.buildable = buildable;
            room.unique = !buildable;
            return room;
        }

        private static CrewDefinition MakeCrew(string name, string surname)
        {
            CrewDefinition crew = ScriptableObject.CreateInstance<CrewDefinition>();
            crew.crewName = name;
            crew.surname = surname;
            crew.strength = 5;
            crew.intelligence = 5;
            crew.faith = 5;
            crew.maxHealth = 100;
            crew.traits = new List<TraitDefinition>();
            return crew;
        }

        private static void RunAtmosphericLightingSmokeTests(GameConfig config)
        {
            Check(config != null, "config is present for atmospheric smoke tests");
            if (config == null) return;

            // 1. Verificación de configuración inicial de colores
            Check(config.skyTintDawn.a >= 0.99f && config.skyTintDay.a >= 0.99f && config.skyTintDusk.a >= 0.99f && config.skyTintNight.a >= 0.99f, "all sky tints have full opacity");
            Check(config.skyTintDay.b > config.skyTintDay.r, "day sky is predominantly blue");
            Check(config.skyTintDawn.r > config.skyTintDawn.b, "dawn sky is warm pink/peach");
            Check(config.skyTintDusk.r > config.skyTintDusk.b, "dusk sky is warm orange/amber");
            Check(config.skyTintNight.r < 0.25f && config.skyTintNight.g < 0.25f, "night sky is deep dark navy");

            // 2. Evaluación en picos solares
            SolarLayerTints dawn = AtmosphericLightingSystem.EvaluateSolarTints(6.5f, config);
            Check(Mathf.Abs(dawn.skyTint.r - config.skyTintDawn.r) < 0.01f, "evaluated dawn matches peak dawn sky tint");

            SolarLayerTints day = AtmosphericLightingSystem.EvaluateSolarTints(12.0f, config);
            Check(Mathf.Abs(day.skyTint.r - config.skyTintDay.r) < 0.01f, "evaluated day matches midday sky tint");
            Check(day.cloudsTint == Color.white, "clouds are pure white at midday");
            Check(day.mountainsTint == Color.white, "mountains are natural green/white at midday");
            Check(day.builtRoomTint == Color.white && day.unbuiltRoomTint == Color.white, "rooms have full day lighting");

            SolarLayerTints dusk = AtmosphericLightingSystem.EvaluateSolarTints(19.5f, config);
            Check(Mathf.Abs(dusk.skyTint.r - config.skyTintDusk.r) < 0.01f, "evaluated dusk matches peak dusk sky tint");

            SolarLayerTints night = AtmosphericLightingSystem.EvaluateSolarTints(1.0f, config);
            Check(Mathf.Abs(night.skyTint.r - config.skyTintNight.r) < 0.01f, "evaluated night matches peak night sky tint");
            Check(night.builtRoomTint == config.builtRoomNightTint, "built rooms maintain warm interior lighting at night");
            Check(night.unbuiltRoomTint == config.unbuiltRoomNightTint, "unbuilt rooms are darkened at night");

            // 3. Contraste interior vs exterior en la noche
            Check(night.builtRoomTint.r > night.unbuiltRoomTint.r, "interior built rooms are brighter than unbuilt bays at night");

            // 4. Interpolación suave en transiciones
            SolarLayerTints transition = AtmosphericLightingSystem.EvaluateSolarTints(5.5f, config);
            Check(transition.skyTint.r > config.skyTintNight.r && transition.skyTint.r < config.skyTintDawn.r, "transition at 05:30 smoothly interpolates between night and dawn");

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Ciclo Solar Atmosférico completadas con éxito.");
        }

        private static void RunCelestialAndGradientSmokeTests(GameConfig config)
        {
            Check(config != null, "config is present for celestial smoke tests");
            if (config == null) return;

            // 1. Órbita del Sol: Cenit al mediodía (0.50), oculto de noche (0.0)
            CelestialOrbitSystem.CalculateSunOrbit(0.50f, 1920f, 580f, 90f, out Vector2 sunNoon, out float sunNoonVis);
            Check(Mathf.Abs(sunNoon.y - 90f) < 1f, "sun is at zenith altitude at midday");
            Check(sunNoonVis >= 0.95f, "sun has full visibility at midday");

            CelestialOrbitSystem.CalculateSunOrbit(0.0f, 1920f, 580f, 90f, out Vector2 sunNight, out float sunNightVis);
            Check(sunNightVis == 0f, "sun is completely hidden at midnight");

            // 2. Órbita de la Luna: Cenit a medianoche (0.0), oculta al mediodía (0.50)
            CelestialOrbitSystem.CalculateMoonOrbit(0.0f, 1920f, 580f, 90f, out Vector2 moonMid, out float moonMidVis);
            Check(moonMidVis >= 0.95f, "moon has full visibility at midnight");

            CelestialOrbitSystem.CalculateMoonOrbit(0.50f, 1920f, 580f, 90f, out Vector2 moonNoon, out float moonNoonVis);
            Check(moonNoonVis == 0f, "moon is completely hidden at midday");

            // 3. Fondo de Estrellas: visible de noche, oculto de día
            float starsNight = CelestialOrbitSystem.CalculateStarfieldVisibility(0.0f);
            Check(starsNight >= 0.85f, "starfield is visible during the night");

            float starsDay = CelestialOrbitSystem.CalculateStarfieldVisibility(0.50f);
            Check(starsDay == 0f, "starfield is hidden during the day");

            // 4. Generación procedimental de texturas en memoria sin assets externos
            CelestialOrbitSystem.ClearCache();
            Sprite sunSp = CelestialOrbitSystem.GetOrCreateSunSprite(null);
            Check(sunSp != null && sunSp.texture != null, "procedural sun sprite and texture are generated in memory");
            Check(sunSp.texture.wrapMode == TextureWrapMode.Clamp, "sun texture has wrapMode Clamp");
            Check(sunSp.texture.filterMode == FilterMode.Bilinear, "sun texture has filterMode Bilinear");
            Color sunCenter = sunSp.texture.GetPixel(sunSp.texture.width / 2, sunSp.texture.height / 2);
            Check(sunCenter.a >= 0.99f && sunCenter.r >= 0.99f && sunCenter.g >= 0.98f, "sun center has warm white color #FFFDF2");
            Color sunCorner = sunSp.texture.GetPixel(0, 0);
            Check(sunCorner.a == 0f, "sun texture edge is 100% transparent");

            Sprite moonSp = CelestialOrbitSystem.GetOrCreateMoonSprite(null);
            Check(moonSp != null && moonSp.texture != null, "procedural moon sprite is generated in memory");

            Sprite starSp = CelestialOrbitSystem.GetOrCreateStarfieldSprite(null);
            Check(starSp != null && starSp.texture != null, "procedural starfield sprite is generated in memory");

            Sprite godSp = CelestialOrbitSystem.GetOrCreateGodRaysSprite();
            Check(godSp != null && godSp.texture != null, "procedural god rays sprite is generated in memory");
            Check(godSp.texture.wrapMode == TextureWrapMode.Clamp, "god rays texture has wrapMode Clamp");
            Check(godSp.texture.filterMode == FilterMode.Bilinear, "god rays texture has filterMode Bilinear");
            Color raysCorner = godSp.texture.GetPixel(0, 0);
            Check(raysCorner.a == 0f, "god rays texture corner is 100% transparent");
            // Pixel a 0.90f de distancia radial debe tener alpha = 0.0f
            int r90x = (int)(godSp.texture.width * 0.5f + godSp.texture.width * 0.5f * 0.90f);
            Color raysAt90 = godSp.texture.GetPixel(r90x, godSp.texture.height / 2);
            Check(raysAt90.a == 0f, "god rays falloff reaches exact alpha = 0 before radius 0.88f");

            // 5. Degradado atmosférico rico no lineal
            SkyGradientColors duskGrad = AtmosphericGradientSystem.EvaluateSkyGradient(19.5f, config);
            Check(duskGrad.horizonColor.r > 0.85f, "dusk sky horizon has fiery warm orange/gold tone");
            Check(duskGrad.topColor.b > duskGrad.topColor.r, "dusk sky zenith is deep indigo/purple (image_1.png)");

            Sprite gradSp = AtmosphericGradientSystem.GetOrCreateSkyGradientSprite(19.5f, config);
            Check(gradSp != null && gradSp.texture != null, "procedural sky gradient texture is generated in memory");
            Check(gradSp.texture.height == 128, "sky gradient has 128 vertical steps for smooth non-linear interpolation");

            // 6. Volumen de luz (Rim Lighting) en atardecer
            RimLightingTints duskRim = AtmosphericGradientSystem.EvaluateRimLighting(19.5f, config);
            Check(duskRim.cloudsHighlightTint.r > duskRim.cloudsBaseTint.r, "clouds have warm golden highlight vs violet base during dusk");

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Astros en Órbita y Degradados Ricos completadas con éxito.");
        }

        private static void RunPersonajesCustomizationSmokeTests()
        {
            CharacterCustomizationLibrary realLib = AssetDatabase.LoadAssetAtPath<CharacterCustomizationLibrary>("Assets/Data/CharacterCustomizationLibrary.asset");
            if (realLib == null || !CharacterSpriteGenerator.HasLayeredCharacterArt(realLib, new CrewAppearance()))
            {
                Debug.Log("[ShiftingWinds][SmokeTest] Saltando test de sprites Personajes (aún no sincronizado).");
                return;
            }

            CharacterSpriteGenerator.ClearCache();
            CrewAppearance app = new CrewAppearance
            {
                skinColor = new Color(0.90f, 0.72f, 0.58f, 1f),
                hairStyleId = "pelo_01",
                hairStyleIndex = 1,
                hairColor = new Color(0.85f, 0.25f, 0.20f, 1f),
                eyesId = "ojos_04",
                eyesIndex = 3,
                eyebrowsId = "cejas_01",
                eyebrowsIndex = 0,
                topId = "ropaarriba_01",
                topIndex = 0,
                bottomId = "ropaabajo_01", // Sprite base oscuro (~41/255): probar recoloreado normalizado
                bottomIndex = 0,
                outfitPrimaryColor = new Color(0.20f, 0.55f, 0.90f, 1f),
                outfitSecondaryColor = new Color(0.92f, 0.22f, 0.22f, 1f)
            };

            Sprite portrait = CharacterSpriteGenerator.GeneratePortrait(app, realLib);
            Sprite token = CharacterSpriteGenerator.GenerateCharacterToken(app, realLib);

            Check(portrait != null && portrait.texture != null, "layered portrait sprite generated");
            Check(token != null && token.texture != null, "layered token sprite generated");
            Check(token.texture.width == CharacterSpriteGenerator.LayeredTokenWidth &&
                  token.texture.height == CharacterSpriteGenerator.LayeredTokenHeight, "layered token matches expected 148x256 dimensions");

            // Verificar que el pantalón oscuro (ropaabajo_01) recoloreado a rojo vivo tenga píxeles rojos brillantes y no casi negros
            Texture2D tex = token.texture;
            Color[] px = tex.GetPixels();
            bool foundBrightRedBottom = false;
            bool foundBrightBlueTop = false;
            int minYForBottom = 5;
            int maxYForBottom = Mathf.RoundToInt(tex.height * 0.24f);
            for (int y = minYForBottom; y < maxYForBottom; y++)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    Color c = px[y * tex.width + x];
                    if (c.a > 0.8f && c.r > 0.70f && c.g < 0.35f && c.b < 0.35f)
                        foundBrightRedBottom = true;
                }
            }

            int minYForTop = Mathf.RoundToInt(tex.height * 0.28f);
            int maxYForTop = Mathf.RoundToInt(tex.height * 0.45f);
            for (int y = minYForTop; y < maxYForTop; y++)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    Color c = px[y * tex.width + x];
                    if (c.a > 0.8f && c.b > 0.70f && c.r < 0.35f)
                        foundBrightBlueTop = true;
                }
            }

            Check(foundBrightRedBottom, "normalized grayscale recolor renders vivid red on dark ropaabajo_01");
            Check(foundBrightBlueTop, "normalized grayscale recolor renders vivid blue on ropaarriba_01");

            // Verificar que el pelo (pelo_01..09 con relleno 255/255) tome el color elegido sin lavarse a blanco
            Texture2D portTex = portrait.texture;
            Color[] portPx = portTex.GetPixels();
            int redHairPixels = 0;
            for (int y = Mathf.RoundToInt(portTex.height * 0.72f); y < portTex.height; y++)
            {
                for (int x = 0; x < portTex.width; x++)
                {
                    Color c = portPx[y * portTex.width + x];
                    if (c.a > 0.8f && c.r > 0.70f && c.g < 0.35f && c.b < 0.35f)
                        redHairPixels++;
                }
            }
            Check(redHairPixels > 100, $"hair recoloring renders vivid chosen color without washing to white (redHairPixels={redHairPixels})");

            // Verificar también cambio real de pelo oscuro (que no quede blanco al cambiar de color o peinado)
            app.hairStyleId = "pelo_04";
            app.hairStyleIndex = 4;
            app.hairColor = new Color(0.18f, 0.12f, 0.10f, 1f);
            Sprite darkHairPortrait = CharacterSpriteGenerator.GeneratePortrait(app, realLib);
            Color[] darkPx = darkHairPortrait.texture.GetPixels();
            int darkBrownHairPixels = 0;
            int washedWhiteHairPixels = 0;
            for (int y = Mathf.RoundToInt(darkHairPortrait.texture.height * 0.72f); y < darkHairPortrait.texture.height; y++)
            {
                for (int x = 0; x < darkHairPortrait.texture.width; x++)
                {
                    Color c = darkPx[y * darkHairPortrait.texture.width + x];
                    if (c.a > 0.8f)
                    {
                        if (c.r > 0.10f && c.r < 0.30f && c.g < 0.22f && c.b < 0.20f)
                            darkBrownHairPixels++;
                        else if (c.r > 0.75f && c.g > 0.75f && c.b > 0.75f)
                            washedWhiteHairPixels++;
                    }
                }
            }
            Check(darkBrownHairPixels > 200 && washedWhiteHairPixels == 0,
                $"dark hair stays dark without white washout (dark={darkBrownHairPixels}, white={washedWhiteHairPixels})");

            // Prueba de renderizado en vivo sin fugas de memoria
            Texture2D liveTex = null;
            Sprite liveSp = null;
            Sprite live1 = CharacterSpriteGenerator.RenderPortraitLive(ref liveTex, ref liveSp, app, realLib);
            app.outfitPrimaryColor = new Color(0.2f, 0.85f, 0.35f, 1f);
            Sprite live2 = CharacterSpriteGenerator.RenderPortraitLive(ref liveTex, ref liveSp, app, realLib);
            Check(live1 != null && live1 == live2, "live portrait preview reuses Texture2D/Sprite instance cleanly");
            if (liveSp != null) Object.DestroyImmediate(liveSp);
            if (liveTex != null) Object.DestroyImmediate(liveTex);

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Personajes Modulares completadas con éxito.");
        }

        private static void Check(bool condition, string label)
        {
            if (condition)
                return;

            failures++;
            Debug.LogError("[ShiftingWinds][SmokeTest] FAIL: " + label);
        }
    }
}
