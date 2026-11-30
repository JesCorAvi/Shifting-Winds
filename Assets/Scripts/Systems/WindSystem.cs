using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema de Corrientes de Viento y Navegación.
    /// Maneja los patrones de viento, los giros climáticos (congelados en vuelo),
    /// el anuncio épico y el cálculo de duración de viaje según distancia,
    /// favorabilidad del viento y la habilidad del timonel.
    /// </summary>
    public static class WindSystem
    {
        private const float DistancePerTurn = 130f;

        public static WindPatternDefinition GetActivePattern(GameState state)
        {
            if (state == null)
                return null;

            List<WindPatternDefinition> patterns = GetPatterns(state);
            if (patterns == null || patterns.Count == 0)
                return null;

            int index = state.Map != null ? state.Map.WindPatternIndex : 0;
            int safeIndex = ((index % patterns.Count) + patterns.Count) % patterns.Count;
            return patterns[safeIndex];
        }

        public static List<WindPatternDefinition> GetPatterns(GameState state)
        {
            if (state != null && state.Database != null && state.Database.windPatterns != null && state.Database.windPatterns.Count > 0)
                return state.Database.windPatterns;

            return MapLibrary.CreateDefaultWindPatterns(state?.MapNodes?.Count ?? 19);
        }

        public static int GetCycleIndex(GameState state)
        {
            return state?.Map != null ? state.Map.WindPatternIndex : 0;
        }

        public static int GetTurnsUntilShift(GameState state)
        {
            return state?.Map != null ? state.Map.TurnsUntilWindShift : 3;
        }

        public static float GetHoursUntilShift(GameState state)
        {
            if (state == null) return 12f;
            return Mathf.Max(0f, state.HoursUntilWindShift - state.WindShiftTimerHours);
        }

        /// <summary>
        /// Hace avanzar de forma inmediata el patrón de vientos meteorológicos al siguiente disponible.
        /// </summary>
        public static void AdvanceWindPattern(GameState state, List<string> log)
        {
            if (state == null || state.Map == null)
                return;

            List<WindPatternDefinition> patterns = GetPatterns(state);
            int count = Mathf.Max(1, patterns.Count);

            state.Map.WindPatternIndex = (state.Map.WindPatternIndex + 1) % count;
            state.Map.TurnsUntilWindShift = Random.Range(3, 6);
            state.Map.WindShiftOccurredThisTurn = true;

            // Restablecer temporizadores asíncronos
            state.WindShiftTimerHours = 0f;
            float minHours = state.Config != null ? state.Config.minWindShiftHours : 8f;
            float maxHours = state.Config != null ? state.Config.maxWindShiftHours : 16f;
            state.HoursUntilWindShift = Random.Range(minHours, maxHours);
            state.WindShiftWarningEmitted = false;

            WindPatternDefinition newPattern = GetActivePattern(state);
            if (newPattern != null)
            {
                string localizedName = Localization.WindPatternName(newPattern);
                state.Map.LastShiftPatternName = localizedName;
                state.Map.LastShiftSubtitle = Localization.WindPatternSubtitle(newPattern);
                log?.Add(Localization.T("log.wind_shift", localizedName));
            }

            // Al cambiar los vientos, se desbloquean los nuevos nodos alcanzables directamente desde la posición actual
            MapSystem.UpdateNodeDiscovery(state);
        }

        /// <summary>
        /// Comprueba y avanza el ciclo de vientos por turno (compatibilidad legado).
        /// REGLA: Si la nave está viajando, el viento NO cambia (se congela el temporizador).
        /// </summary>
        public static void ResolveTurn(GameState state, List<string> log)
        {
            if (state == null || state.Map == null)
                return;

            state.Map.WindShiftOccurredThisTurn = false;

            // Congelado durante el viaje
            if (state.Map.IsTraveling)
                return;

            state.Map.TurnsUntilWindShift--;

            if (state.Map.TurnsUntilWindShift <= 0)
            {
                AdvanceWindPattern(state, log);
            }
        }

        /// <summary>
        /// Obtiene todas las rutas activas generadas por las corrientes del patrón actual.
        /// </summary>
        public static List<WindRoute> GetActiveRoutes(GameState state)
        {
            List<WindRoute> routes = new List<WindRoute>();
            if (state == null || state.MapNodes == null || state.MapNodes.Count < 2)
                return routes;

            WindPatternDefinition activePattern = GetActivePattern(state);
            if (activePattern != null && activePattern.connections != null)
            {
                foreach (WindConnection conn in activePattern.connections)
                {
                    if (conn.fromNodeIndex >= 0 && conn.fromNodeIndex < state.MapNodes.Count &&
                        conn.toNodeIndex >= 0 && conn.toNodeIndex < state.MapNodes.Count)
                    {
                        int turns = CalculateTravelTurns(state, conn.fromNodeIndex, conn.toNodeIndex, out bool favorable);
                        routes.Add(new WindRoute(conn.fromNodeIndex, conn.toNodeIndex, turns, favorable));
                    }
                }
            }

            // Fallback si no hay conexiones definidas para que ningún nodo quede aislado
            if (routes.Count == 0)
            {
                int count = state.MapNodes.Count;
                for (int i = 0; i < count; i++)
                {
                    int next = (i + 1) % count;
                    int turns = CalculateTravelTurns(state, i, next, out bool favorable);
                    routes.Add(new WindRoute(i, next, turns, favorable));
                }
            }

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
            if (state == null || fromNode < 0 || toNode < 0)
                return null;

            foreach (WindRoute route in GetActiveRoutes(state))
            {
                if (route.fromNode == fromNode && route.toNode == toNode)
                    return route;
            }

            // Navegación estrictamente restringida a las corrientes de viento activas en esa dirección
            return null;
        }

        public static bool HasRoute(GameState state, int fromNode, int toNode)
        {
            return GetRoute(state, fromNode, toNode) != null;
        }

        /// <summary>
        /// Cálculo de duración de viaje:
        /// Distancia base + Modificador de viento favorable/desfavorable - Bono del timonel.
        /// </summary>
        public static int CalculateTravelTurns(GameState state, int fromIndex, int toIndex, out bool isFavorable)
        {
            isFavorable = false;
            if (state == null || state.MapNodes == null || fromIndex < 0 || toIndex < 0 ||
                fromIndex >= state.MapNodes.Count || toIndex >= state.MapNodes.Count)
            {
                return 2;
            }

            MapNodeDefinition from = state.MapNodes[fromIndex];
            MapNodeDefinition to = state.MapNodes[toIndex];
            if (from == null || to == null)
                return 2;

            float distance = Vector2.Distance(from.mapPosition, to.mapPosition);
            int baseTurns = Mathf.Clamp(Mathf.RoundToInt(distance / DistancePerTurn), 1, 3);

            // 1. Viento Favorable vs Desfavorable
            int windMod = 0;
            WindPatternDefinition pattern = GetActivePattern(state);
            if (pattern != null && pattern.HasConnection(fromIndex, toIndex, out bool favorable, out int customMod))
            {
                isFavorable = favorable;
                windMod = favorable ? -1 + customMod : 1 + customMod;
            }
            else
            {
                // Viento cruzado / en contra si no hay flecha directa
                windMod = 1;
                isFavorable = false;
            }

            // 2. Habilidad del Timonel y Operación del Mástil
            int helmsmanBonus = CalculateHelmsmanBonus(state);
            int mastBonus = CalculateMastBonus(state);

            // Resultado final: mínimo 1 turno
            int finalTurns = Mathf.Max(1, baseTurns + windMod - helmsmanBonus - mastBonus);
            return finalTurns;
        }

        /// <summary>
        /// Evalúa la tripulación en el Mástil.
        /// Hasta 2 tripulantes pueden maniobrar el velamen; si están activos agilizan el viaje (-1 turno).
        /// </summary>
        public static int CalculateMastBonus(GameState state)
        {
            if (state == null)
                return 0;

            RoomState mast = state.GetFirstBuiltRoom(RoomType.Mast);
            if (mast == null || mast.Workers == null || mast.Workers.Count == 0)
                return 0;

            int activeSailors = mast.Workers.Count(w => w != null && w.IsAlive && !w.IsOnExpedition);
            if (activeSailors >= 2)
                return 1;

            if (activeSailors >= 1 && mast.Workers.Any(w => w != null && w.IsAlive && w.Strength >= 4 && w.Efficiency(state.Config) >= 0.5f))
                return 1;

            return 0;
        }

        /// <summary>
        /// Evalúa la habilidad del tripulante en la estación de Timón (exterior o interior).
        /// Considera Inteligencia, Eficiencia y rasgos de pilotaje.
        /// </summary>
        public static int CalculateHelmsmanBonus(GameState state)
        {
            if (state == null)
                return 0;

            RoomState helmRoom = state.ExteriorHelm ?? state.GetFirstBuiltRoom(RoomType.ExteriorHelm);

            if (helmRoom == null || helmRoom.Workers == null || helmRoom.Workers.Count == 0)
                return 0;

            CrewMember pilot = helmRoom.Workers[0];
            if (pilot == null || !pilot.IsAlive || pilot.IsOnExpedition)
                return 0;

            float efficiency = pilot.Efficiency(state.Config);
            int intelligence = pilot.Intelligence;

            // Si el piloto tiene buena inteligencia y eficiencia, otorga 1 turno de reducción
            if (intelligence >= 3 && efficiency >= 0.5f)
                return 1;

            if (pilot.HasTrait(TraitId.Manitas) && efficiency >= 0.7f)
                return 1;

            return 0;
        }

        public static MapNodeDefinition GetNodeDefinition(GameState state, int index)
        {
            if (state == null || state.MapNodes == null || index < 0 || index >= state.MapNodes.Count)
                return null;

            return state.MapNodes[index];
        }
    }
}
