using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Corrientes de viento. Cada ciclo de 3 turnos se activan dos recorridos
    /// cerrados por los 6 nodos, de modo que cada nodo siempre tiene dos salidas.
    /// La duración de cada tramo depende de la distancia entre los nodos.
    /// </summary>
    public static class WindSystem
    {
        private static readonly int[][] CycleVariants =
        {
            new[] { 0, 1, 2, 3, 4, 5 },
            new[] { 0, 2, 4, 1, 3, 5 },
            new[] { 0, 3, 1, 4, 2, 5 },
            new[] { 0, 5, 3, 1, 4, 2 }
        };

        private const float DistancePerTurn = 110f;

        public static int GetCycleIndex(GameState state)
        {
            if (state == null)
                return 0;

            int cycleTurns = Mathf.Max(1, state.Config.windCycleTurns);
            int index = Mathf.Max(0, state.Turn - 1) / cycleTurns;
            int count = CycleVariants.Length;
            return ((index % count) + count) % count;
        }

        public static int GetTurnsUntilShift(GameState state)
        {
            if (state == null)
                return 1;

            int cycleTurns = Mathf.Max(1, state.Config.windCycleTurns);
            return cycleTurns - ((Mathf.Max(0, state.Turn - 1)) % cycleTurns);
        }

        public static List<WindRoute> GetActiveRoutes(GameState state)
        {
            List<WindRoute> routes = new List<WindRoute>();
            if (state == null || state.MapNodes == null || state.MapNodes.Count < 2)
                return routes;

            int count = state.MapNodes.Count;

            // El prototipo tiene 6 nodos. Si se añaden más, se usa un anillo
            // con atajo para no quedarse sin salidas.
            if (count != 6)
            {
                for (int i = 0; i < count; i++)
                {
                    AddRoute(state, routes, i, (i + 1) % count);
                    if (count > 2)
                        AddRoute(state, routes, i, (i + 2) % count);
                }

                return routes;
            }

            int baseIndex = GetCycleIndex(state);
            AddCycle(state, routes, CycleVariants[baseIndex]);
            AddCycle(state, routes, CycleVariants[(baseIndex + 1) % CycleVariants.Length]);
            EnsureTwoDepartures(state, routes);
            return routes;
        }

        public static List<WindRoute> GetRoutesFrom(GameState state, int nodeIndex)
        {
            List<WindRoute> result = new List<WindRoute>();
            foreach (WindRoute route in GetActiveRoutes(state))
            {
                if (route.fromNode == nodeIndex)
                    result.Add(route);
            }

            return result;
        }

        public static WindRoute GetRoute(GameState state, int fromNode, int toNode)
        {
            foreach (WindRoute route in GetActiveRoutes(state))
            {
                if (route.fromNode == fromNode && route.toNode == toNode)
                    return route;
            }

            return null;
        }

        public static MapNodeDefinition GetNodeDefinition(GameState state, int index)
        {
            if (state == null || state.MapNodes == null || index < 0 || index >= state.MapNodes.Count)
                return null;

            return state.MapNodes[index];
        }

        private static void AddCycle(GameState state, List<WindRoute> routes, int[] cycle)
        {
            for (int i = 0; i < cycle.Length; i++)
            {
                int from = cycle[i];
                int to = cycle[(i + 1) % cycle.Length];
                AddRoute(state, routes, from, to);
            }
        }

        private static void EnsureTwoDepartures(GameState state, List<WindRoute> routes)
        {
            int count = state.MapNodes.Count;
            int[] offsets = { 2, 3, 1, 4, 5 };

            for (int from = 0; from < count; from++)
            {
                int departures = 0;
                foreach (WindRoute route in routes)
                {
                    if (route.fromNode == from)
                        departures++;
                }

                if (departures >= 2)
                    continue;

                foreach (int offset in offsets)
                {
                    int to = (from + offset) % count;
                    if (to == from)
                        continue;

                    bool exists = false;
                    foreach (WindRoute route in routes)
                    {
                        if (route.fromNode == from && route.toNode == to)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                        continue;

                    AddRoute(state, routes, from, to);
                    break;
                }
            }
        }

        private static void AddRoute(GameState state, List<WindRoute> routes, int from, int to)
        {
            foreach (WindRoute existing in routes)
            {
                if (existing.fromNode == from && existing.toNode == to)
                    return;
            }

            int turns = GetTravelTurns(
                GetNodeDefinition(state, from),
                GetNodeDefinition(state, to));

            routes.Add(new WindRoute(from, to, turns));
        }

        private static int GetTravelTurns(MapNodeDefinition from, MapNodeDefinition to)
        {
            if (from == null || to == null)
                return 2;

            float distance = Vector2.Distance(from.mapPosition, to.mapPosition);
            return Mathf.Clamp(Mathf.RoundToInt(distance / DistancePerTurn), 2, 4);
        }
    }
}
