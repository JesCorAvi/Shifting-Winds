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
    public static class LogicSmokeTests
    {
        private static int failures;

        [MenuItem("Shifting Winds/Validar lógica (smoke tests)")]
        public static void RunAll()
        {
            failures = 0;

            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            GameDatabase database = ScriptableObject.CreateInstance<GameDatabase>();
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

                RoomDefinition helm = MakeRoom(RoomType.Helm, "Helm", 0, 2, false);
                RoomDefinition beds = MakeRoom(RoomType.Beds, "Beds", 3, 2, false);
                RoomDefinition kitchen = MakeRoom(RoomType.Kitchen, "Kitchen", 0, 2, false);
                RoomDefinition workshop = MakeRoom(RoomType.Workshop, "Workshop", 0, 2, false);
                rooms.AddRange(new[] { helm, beds, kitchen, workshop });

                CrewDefinition first = MakeCrew("Elena", "Nav");
                CrewDefinition second = MakeCrew("Marco", "Eng");
                crewDefinitions.AddRange(new[] { first, second });

                database.config = config;
                database.startingRooms = new List<RoomDefinition> { helm, beds, kitchen, workshop };
                database.buildableRooms = new List<RoomDefinition>();
                database.crew = new List<CrewDefinition> { first, second };
                database.traits = new List<TraitDefinition>();
                database.biomes = biomes;
                database.mapNodes = mapNodes;
                database.windPatterns = windPatterns;
                database.events = new List<EventDefinition>();

                GameState state = GameState.Create(database);

                Check(state.Crew.Count == 2, "starting crew");
                Check(state.Rooms[1].IsBuilt && state.Rooms[1].Definition.type == RoomType.Beds, "starting beds");
                Check(state.CrewCapacity == 3, "crew capacity from beds");
                Check(state.MapNodes.Count == 19, "19 map nodes generated");
                Check(database.biomes.Count >= 10, "10+ biomes registered");

                // Timonel y bono de navegación
                state.Crew[0].BaseIntelligence = 5;
                Check(state.TryAssign(state.Crew[0], state.Rooms[0], out string assignMessage), "assign crew to helm");
                int helmsmanBonus = WindSystem.CalculateHelmsmanBonus(state);
                Check(helmsmanBonus >= 1, "helmsman bonus active for skilled pilot");

                // Cocina y producción
                Check(state.TryAssign(state.Crew[1], state.Rooms[2], out assignMessage), "assign second crew to kitchen");
                float food = RoomSystem.EstimateFoodProduction(state.Rooms[2], state);
                Check(food > 0f, "kitchen production");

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
                state.Turn = 1;
                Check(DifficultySystem.GetTier(state) == 0, "calm difficulty at turn 1");
                state.Turn = 9;
                Check(DifficultySystem.GetTier(state) == 1, "difficulty tier 1 at turn 9");
                state.Turn = 17;
                Check(DifficultySystem.GetTier(state) == 2, "difficulty tier 2 at turn 17");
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

        private static void Check(bool condition, string label)
        {
            if (condition)
                return;

            failures++;
            Debug.LogError("[ShiftingWinds][SmokeTest] FAIL: " + label);
        }
    }
}
