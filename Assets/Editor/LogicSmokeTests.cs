using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Pruebas de humo sin dependencias de NUnit. Construyen un estado en
    /// memoria y comprueban los sistemas principales desde el menú del editor.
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
            List<MapNodeDefinition> mapNodes = MapLibrary.CreateDefaultNodes();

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

                CrewDefinition first = MakeCrew("A", "One");
                CrewDefinition second = MakeCrew("B", "Two");
                crewDefinitions.AddRange(new[] { first, second });

                database.config = config;
                database.startingRooms = new List<RoomDefinition> { helm, beds, kitchen, workshop };
                database.buildableRooms = new List<RoomDefinition>();
                database.crew = new List<CrewDefinition> { first, second };
                database.traits = new List<TraitDefinition>();
                database.mapNodes = mapNodes;
                database.events = new List<EventDefinition>();

                GameState state = GameState.Create(database);

                Check(state.Crew.Count == 2, "starting crew");
                Check(state.Rooms[1].IsBuilt && state.Rooms[1].Definition.type == RoomType.Beds, "starting beds");
                Check(state.CrewCapacity == 3, "crew capacity from beds");

                Check(state.TryAssign(state.Crew[0], state.Rooms[2], out string assignMessage), "assign first crew to kitchen");
                Check(state.TryAssign(state.Crew[1], state.Rooms[2], out assignMessage), "assign second crew to kitchen");
                Check(state.Rooms[2].Workers.Count == 2, "kitchen has two workers");

                float food = RoomSystem.EstimateFoodProduction(state.Rooms[2], state);
                Check(food > 0f, "kitchen production");

                float affinityBefore = RelationshipSystem.GetAffinity(state, state.Crew[0], state.Crew[1]);
                RelationshipSystem.ResolveTurn(state, new List<string>());
                float affinityAfter = RelationshipSystem.GetAffinity(state, state.Crew[0], state.Crew[1]);
                Check(affinityAfter > affinityBefore, "affinity grows when sharing a room");

                List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
                Check(routes.Count > 0, "active wind routes");

                for (int node = 0; node < state.MapNodes.Count; node++)
                {
                    int departures = 0;
                    foreach (WindRoute route in routes)
                    {
                        if (route.fromNode == node)
                            departures++;
                    }

                    Check(departures >= 2, $"node {node} has two departures");
                }

                List<WindRoute> fromNest = WindSystem.GetRoutesFrom(state, 0);
                Check(fromNest.Count >= 2, "two routes from the starting node");

                WindRoute chosenRoute = fromNest[0];
                Check(MapSystem.TryStartTravel(state, chosenRoute.toNode, out string travelMessage), "set sail");
                Check(state.Map.Travel != null, "travel state committed");

                for (int i = 0; i < chosenRoute.travelTurns; i++)
                {
                    MapSystem.ResolveTurn(state, new List<string>());
                    state.Turn++;
                }

                Check(state.Map.CurrentNodeIndex == chosenRoute.toNode, "arrival at destination");
                Check(state.Map.IsLanded, "ship landed on arrival");
                Check(state.Stats.NodesVisited == 1, "node visit tracked");
                Check(state.Stats.TravelTurns == chosenRoute.travelTurns, "travel turns tracked");

                int chargesBefore = MapSystem.GetLootCharges(state, state.Map.CurrentNodeIndex);
                Check(chargesBefore > 0, "destination has salvage");
                Check(MapSystem.CanLoot(state), "loot available while landed");
                Check(MapSystem.ConsumeLootCharge(state, out string lootMessage), "consume loot charge");
                Check(MapSystem.GetLootCharges(state, state.Map.CurrentNodeIndex) == chargesBefore - 1, "loot charge decrements");

                MapNodeDefinition destinationNode = state.MapNodes[state.Map.CurrentNodeIndex];
                LootSystem.EstimateBaseLoot(destinationNode, 2, config, out int lootFood, out int lootMaterials);
                Check(lootFood + lootMaterials > 0, "base loot estimate");

                state.Turn = 1;
                Check(DifficultySystem.GetTier(state) == 0, "calm difficulty at turn 1");
                state.Turn = 9;
                Check(DifficultySystem.GetTier(state) == 1, "difficulty tier 1 at turn 9");
                state.Turn = 17;
                Check(DifficultySystem.GetTier(state) == 2, "difficulty tier 2 at turn 17");
                state.Turn = 999;
                Check(DifficultySystem.GetTier(state) == config.difficultyMaxTier, "difficulty caps");
                Check(DifficultySystem.GetExtraHullWear(state) > 0f, "difficulty increases hull wear");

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
