using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Gestión de la navegación, estado de aterrizaje, despegue, reposición de nodos
    /// y resolución de expediciones de saqueo en tierra.
    /// </summary>
    public static class MapSystem
    {
        public static void InitializeMap(GameState state)
        {
            if (state == null)
                return;

            int startingPattern = 0;
            if (state.Database != null && state.Database.config != null && state.Database.config.randomizeStartingWind)
            {
                int totalPatterns = state.Database.windPatterns != null && state.Database.windPatterns.Count > 0
                    ? state.Database.windPatterns.Count
                    : 4;
                startingPattern = Random.Range(0, totalPatterns);
            }

            state.Map = new MapState
            {
                CurrentNodeIndex = 0,
                IsLanded = false,
                Travel = null,
                WindPatternIndex = startingPattern,
                TurnsUntilWindShift = Random.Range(3, 6),
                Expedition = null
            };

            foreach (MapNodeDefinition definition in state.MapNodes)
            {
                state.Map.Nodes.Add(new MapNodeState
                {
                    LootCharges = definition != null ? Mathf.Max(0, definition.EffectiveLootCharges) : 0,
                    LastLootTurn = -999,
                    IsDiscovered = false
                });
            }

            // Descubrimiento inicial: nodo de partida y nodos alcanzables directamente
            state.Map.VisitNode(state.Map.CurrentNodeIndex);
            UpdateNodeDiscovery(state);
        }

        public static void ResolveTurn(GameState state, List<string> log)
        {
            if (state == null || state.Map == null)
                return;

            ReplenishNodes(state, log);
            WindSystem.ResolveTurn(state, log);

            // 1. Avance del viaje en vuelo
            MapTravel travel = state.Map.Travel;
            if (travel != null)
            {
                travel.TurnsRemaining--;
                string destination = GetNodeName(state, travel.ToNodeIndex);
                if (travel.TurnsRemaining > 0)
                {
                    log?.Add(Localization.T("log.travel_progress", destination, travel.TurnsRemaining));
                }
                else
                {
                    state.Map.CurrentNodeIndex = travel.ToNodeIndex;
                    state.Map.Travel = null;
                    state.Map.IsLanded = true;
                    state.Map.VisitNode(state.Map.CurrentNodeIndex);

                    if (state.Stats != null)
                    {
                        state.Stats.NodesVisited++;
                        state.Stats.TravelTurns += travel.TotalTurns;
                    }

                    UpdateNodeDiscovery(state);
                    log?.Add(Localization.T("log.arrived", destination));
                }
            }

            // 2. Avance de la expedición en tierra
            MapExpedition expedition = state.Map.Expedition;
            if (expedition != null && expedition.TurnsRemaining > 0)
            {
                expedition.TurnsRemaining--;
                float expCycleSecs = state.Config != null ? state.Config.EffectiveExpeditionSecondsPerTurn : 25f;
                expedition.RemainingSeconds = Mathf.Max(0f, expedition.TurnsRemaining * expCycleSecs);
                for (int i = 0; i < expedition.Looters.Count; i++)
                {
                    if (expedition.Looters[i] != null)
                        expedition.Looters[i].ExpeditionTurnsRemaining = expedition.TurnsRemaining;
                }
                string nodeName = GetNodeName(state, expedition.NodeIndex);

                if (expedition.TurnsRemaining > 0)
                {
                    log?.Add(Localization.T("log.expedition_progress", nodeName, expedition.TurnsRemaining));
                }
                else
                {
                    log?.Add(Localization.T("log.expedition_returned", nodeName));
                }
            }
        }

        public static bool TryStartTravel(GameState state, int destinationIndex, out string message)
        {
            message = string.Empty;

            if (state == null || state.Map == null)
            {
                message = Localization.T("log.travel_invalid");
                return false;
            }

            if (state.IsGameOver)
            {
                message = Localization.T("log.game_over");
                return false;
            }

            if (state.Map.Travel != null)
            {
                message = Localization.T("log.already_sailing");
                return false;
            }

            if (state.Map.IsExpeditionActive || HasCrewOnExpedition(state))
            {
                message = Localization.T("log.cannot_leave_expedition");
                return false;
            }

            if (state.Map.IsLanded)
            {
                message = Localization.T("log.takeoff_first");
                return false;
            }

            if (destinationIndex < 0 || destinationIndex >= state.MapNodes.Count
                || destinationIndex == state.Map.CurrentNodeIndex)
            {
                message = Localization.T("log.travel_invalid");
                return false;
            }

            // Solo se puede viajar si el nodo de destino ha sido descubierto
            if (!state.Map.IsNodeDiscovered(destinationIndex))
            {
                message = Localization.T("log.travel_invalid");
                return false;
            }

            // Solo se puede viajar si existe una corriente de viento directa en esa dirección
            WindRoute directRoute = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, destinationIndex);
            if (directRoute == null)
            {
                message = Localization.T("log.no_wind_route");
                return false;
            }

            int travelTurns = directRoute.travelTurns;
            bool isFavorable = directRoute.isFavorable;

            float cycleSecs = (state.Config != null) ? state.Config.secondsPerCycle : 60f;
            float totalSecs = travelTurns * cycleSecs;

            // Reducción de tiempo de viaje por Inteligencia del Cartógrafo
            float speedBonus = GetCartographerSpeedBonus(state);
            if (speedBonus > 0f)
            {
                totalSecs = Mathf.Max(5f, totalSecs / (1f + speedBonus));
            }

            state.Map.Travel = new MapTravel
            {
                FromNodeIndex = state.Map.CurrentNodeIndex,
                ToNodeIndex = destinationIndex,
                TotalTurns = travelTurns,
                TurnsRemaining = travelTurns,
                TotalDurationSeconds = totalSecs,
                RemainingSeconds = totalSecs
            };

            string destName = GetNodeName(state, destinationIndex);
            string windNotice = isFavorable ? Localization.T("log.wind_favorable") : Localization.T("log.wind_unfavorable");
            message = Localization.T("log.travel_start_detail", destName, travelTurns, windNotice);
            return true;
        }

        public static bool TryTakeOff(GameState state, out string message)
        {
            message = string.Empty;

            if (state == null || state.Map == null || !state.Map.IsLanded)
            {
                message = Localization.T("log.not_landed");
                return false;
            }

            if (state.Map.IsExpeditionActive || HasCrewOnExpedition(state))
            {
                string remLabel = state.Map.Expedition != null
                    ? (state.Map.Expedition.RemainingSeconds > 0f
                        ? $"{Mathf.CeilToInt(state.Map.Expedition.RemainingSeconds)}s"
                        : $"{Mathf.Max(1, state.Map.Expedition.TurnsRemaining)}")
                    : "1";
                message = Localization.T("log.cannot_takeoff_expedition", remLabel);
                return false;
            }

            string nodeName = GetNodeName(state, state.Map.CurrentNodeIndex);
            state.Map.IsLanded = false;
            message = Localization.T("log.takeoff", nodeName);
            return true;
        }

        public static bool HasCrewOnExpedition(GameState state)
        {
            if (state == null || state.Crew == null)
                return false;

            for (int i = 0; i < state.Crew.Count; i++)
            {
                CrewMember c = state.Crew[i];
                if (c != null && c.IsAlive && c.IsOnExpedition)
                    return true;
            }
            return false;
        }

        public static bool CanLoot(GameState state)
        {
            if (state == null || state.Map == null || state.IsGameOver)
                return false;

            if (!state.Map.IsLanded || state.Map.Travel != null)
                return false;

            // No se puede iniciar otra expedición si ya hay una en curso o queda gente fuera
            if (state.Map.IsExpeditionActive || HasCrewOnExpedition(state))
                return false;

            bool hasAvailableCrew = state.Crew != null && state.Crew.Exists(
                c => c != null && c.IsAlive && !c.IsImprisoned && !c.IsOnExpedition);
            if (!hasAvailableCrew)
                return false;

            MapNodeState nodeState = state.Map.CurrentNodeState;
            return nodeState != null && nodeState.LootCharges > 0;
        }

        public static bool ConsumeLootCharge(GameState state, out string message)
        {
            message = string.Empty;

            if (!CanLoot(state))
            {
                message = Localization.T("log.loot_unavailable");
                return false;
            }

            MapNodeState nodeState = state.Map.CurrentNodeState;
            nodeState.LootCharges--;
            nodeState.LastLootTurn = state.Turn;
            return true;
        }

        public static int GetLootCharges(GameState state, int nodeIndex)
        {
            MapNodeState nodeState = state != null && state.Map != null ? state.Map.GetNodeState(nodeIndex) : null;
            return nodeState != null ? nodeState.LootCharges : 0;
        }

        public static MapNodeDefinition GetNodeDefinition(GameState state, int index)
        {
            return WindSystem.GetNodeDefinition(state, index);
        }

        public static string GetNodeName(GameState state, int index)
        {
            MapNodeDefinition definition = GetNodeDefinition(state, index);
            return definition != null ? Localization.MapNodeName(definition) : string.Empty;
        }

        public static string GetCurrentNodeName(GameState state)
        {
            return state != null && state.Map != null
                ? GetNodeName(state, state.Map.CurrentNodeIndex)
                : string.Empty;
        }

        public static string GetTravelDestinationName(GameState state)
        {
            return state != null && state.Map != null && state.Map.Travel != null
                ? GetNodeName(state, state.Map.Travel.ToNodeIndex)
                : string.Empty;
        }

        public static void ReplenishNodes(GameState state, List<string> log)
        {
            if (state == null || state.Config == null || state.Map == null)
                return;

            int replenishTurns = state.Config.nodeLootReplenishTurns;
            if (replenishTurns <= 0)
                return;

            for (int i = 0; i < state.MapNodes.Count; i++)
            {
                MapNodeDefinition node = state.MapNodes[i];
                MapNodeState nodeState = state.Map.GetNodeState(i);
                if (node == null || nodeState == null)
                    continue;

                int maxCharges = node.EffectiveLootCharges;
                if (maxCharges <= 0 || nodeState.LootCharges >= maxCharges || nodeState.LastLootTurn <= -900)
                    continue;

                if (state.Turn - nodeState.LastLootTurn < replenishTurns)
                    continue;

                nodeState.LootCharges = maxCharges;
                log?.Add(Localization.T("log.node_replenished", GetNodeName(state, i)));
            }
        }

        /// <summary>
        /// Generación procedural de cada inicio de partida:
        /// Conserva la posición del canvas de cada nodo (la red geográfica y las rutas de viento),
        /// pero aleatoriza el bioma, botín, nombre e identidad de todos los nodos exteriores (1..N).
        /// El nodo 0 permanece siempre como el Hub central de inicio (Pueblo Central).
        /// </summary>
        public static void RandomizeMapNodes(GameState state, GameDatabase database)
        {
            if (state == null || state.MapNodes == null || state.MapNodes.Count <= 1)
                return;

            // 1. Instanciar copias en memoria para no mutar los assets en disco
            for (int i = 0; i < state.MapNodes.Count; i++)
            {
                if (state.MapNodes[i] != null)
                    state.MapNodes[i] = Object.Instantiate(state.MapNodes[i]);
            }

            List<BiomeDefinition> biomes = new List<BiomeDefinition>();
            if (database != null && database.biomes != null && database.biomes.Count > 0)
            {
                foreach (BiomeDefinition b in database.biomes)
                {
                    if (b != null && b.category != BiomeCategory.CentralHub)
                        biomes.Add(b);
                }
            }

            if (biomes.Count == 0)
            {
                foreach (BiomeDefinition b in MapLibrary.CreateDefaultBiomes())
                {
                    if (b != null && b.category != BiomeCategory.CentralHub)
                        biomes.Add(b);
                }
            }

            if (biomes.Count == 0)
                return;

            // 2. Barajamos las 18 identidades temáticas por defecto para variedad y balance
            List<MapNodeDefinition> templates = MapLibrary.CreateDefaultNodes(biomes);
            List<MapNodeDefinition> outerTemplates = new List<MapNodeDefinition>();
            for (int i = 1; i < templates.Count; i++)
            {
                if (templates[i] != null)
                    outerTemplates.Add(templates[i]);
            }

            // Barajar templates
            for (int i = outerTemplates.Count - 1; i > 0; i--)
            {
                int r = Random.Range(0, i + 1);
                MapNodeDefinition tmp = outerTemplates[i];
                outerTemplates[i] = outerTemplates[r];
                outerTemplates[r] = tmp;
            }

            // 3. Asignar a cada nodo exterior (1..N) conservando su mapPosition original
            for (int i = 1; i < state.MapNodes.Count; i++)
            {
                MapNodeDefinition node = state.MapNodes[i];
                if (node == null) continue;

                Vector2 originalPos = node.mapPosition;

                if (i - 1 < outerTemplates.Count)
                {
                    MapNodeDefinition template = outerTemplates[i - 1];
                    node.nodeId = template.nodeId;
                    node.displayName = template.displayName;
                    node.description = template.description;
                    node.biome = template.biome;
                    node.lootFood = template.lootFood;
                    node.lootMaterials = template.lootMaterials;
                    node.maxLootCharges = template.EffectiveLootCharges;
                    node.replenishTurns = 0;
                    node.customExpeditionTurns = template.customExpeditionTurns;
                    node.icon = template.icon;
                    node.uniqueArtworkOverride = template.uniqueArtworkOverride;
                    node.placeholderColor = template.placeholderColor;
                }
                else
                {
                    BiomeDefinition rolledBiome = biomes[Random.Range(0, biomes.Count)];
                    node.biome = rolledBiome;
                    node.nodeId = $"node_{i}_{rolledBiome.biomeId}";
                    node.displayName = Localization.BiomeName(rolledBiome);
                    node.description = Localization.BiomeDescription(rolledBiome);
                    node.lootFood = 0;
                    node.lootMaterials = 0;
                    node.maxLootCharges = rolledBiome.defaultLootCharges > 0 ? 1 : 0;
                    node.replenishTurns = 0;
                    node.customExpeditionTurns = rolledBiome.defaultExpeditionTurns;
                    node.placeholderColor = rolledBiome.ambientColor;
                    node.icon = rolledBiome.mapPinIcon;
                }

                node.mapPosition = originalPos;
            }
        }

        /// <summary>
        /// Obtiene el multiplicador de bonificación de velocidad de viaje otorgado por el Cartógrafo según su Inteligencia.
        /// </summary>
        public static float GetCartographerSpeedBonus(GameState state)
        {
            if (state == null) return 0f;

            RoomState cartographerRoom = state.GetFirstBuiltRoom(RoomType.Cartographer);
            if (cartographerRoom == null || cartographerRoom.IsBroken)
                return 0f;

            CrewMember cartographer = cartographerRoom.Workers.Find(w =>
                w != null && w.IsAlive && !w.IsImprisoned && !w.IsFighting &&
                w.ActivityState == CrewActivityState.Working);

            if (cartographer == null)
                return 0f;

            float bonusPerInt = state.Config != null ? state.Config.cartographerTravelSpeedBonusPerInt : 0.04f;
            return cartographer.Intelligence * bonusPerInt;
        }

        /// <summary>
        /// Comprueba si hay un Cartógrafo asignado y capacitado para predecir el próximo giro meteorológico.
        /// </summary>
        public static bool CanPredictNextWind(GameState state, out WindPatternDefinition nextPattern)
        {
            nextPattern = null;
            if (state == null || state.Database == null || state.Database.windPatterns == null || state.Database.windPatterns.Count == 0)
                return false;

            RoomState cartographerRoom = state.GetFirstBuiltRoom(RoomType.Cartographer);
            if (cartographerRoom == null || cartographerRoom.IsBroken)
                return false;

            CrewMember cartographer = cartographerRoom.Workers.Find(w =>
                w != null && w.IsAlive && !w.IsImprisoned && !w.IsFighting &&
                w.ActivityState == CrewActivityState.Working);

            if (cartographer == null)
                return false;

            int requiredInt = state.Config != null ? state.Config.cartographerWindPredictionThreshold : 3;
            if (cartographer.Intelligence < requiredInt)
                return false;

            int currentPatternIdx = state.Map != null ? state.Map.WindPatternIndex : 0;
            int nextIdx = (currentPatternIdx + 1) % state.Database.windPatterns.Count;
            nextPattern = state.Database.windPatterns[nextIdx];
            return true;
        }

        /// <summary>
        /// Actualiza la niebla de guerra y el descubrimiento progresivo de nodos:
        /// El nodo actual siempre permanece visible, al igual que todos los nodos visitados anteriormente.
        /// Se desbloquea la visión de los nodos a los que se puede ir directamente desde la posición actual
        /// según las corrientes de viento activas.
        /// </summary>
        public static void UpdateNodeDiscovery(GameState state)
        {
            if (state == null || state.Map == null || state.MapNodes == null)
                return;

            // El nodo actual siempre está visitado y descubierto
            state.Map.VisitNode(state.Map.CurrentNodeIndex);

            // Si se encuentra en vuelo, el destino también está descubierto
            if (state.Map.Travel != null)
            {
                state.Map.DiscoverNode(state.Map.Travel.ToNodeIndex);
            }

            // Desbloquear los nuevos nodos a los que se puede ir directamente desde la posición actual
            List<WindRoute> routes = WindSystem.GetRoutesFrom(state, state.Map.CurrentNodeIndex);
            if (routes != null)
            {
                for (int i = 0; i < routes.Count; i++)
                {
                    if (routes[i] != null && routes[i].toNode >= 0 && routes[i].toNode < state.MapNodes.Count)
                    {
                        state.Map.DiscoverNode(routes[i].toNode);
                    }
                }
            }
        }
    }
}
