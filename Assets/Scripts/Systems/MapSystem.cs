using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Viaje comprometido, aterrizaje, despegue y agotamiento/replenitud de
    /// los nodos. Las corrientes se consultan a WindSystem.
    /// </summary>
    public static class MapSystem
    {
        public static void InitializeMap(GameState state)
        {
            if (state == null)
                return;

            state.Map = new MapState
            {
                CurrentNodeIndex = 0,
                IsLanded = false,
                Travel = null
            };

            foreach (MapNodeDefinition definition in state.MapNodes)
            {
                state.Map.Nodes.Add(new MapNodeState
                {
                    LootCharges = definition != null ? Mathf.Max(0, definition.maxLootCharges) : 0,
                    LastLootTurn = -999
                });
            }
        }

        public static void ResolveTurn(GameState state, List<string> log)
        {
            if (state == null || state.Map == null)
                return;

            ReplenishNodes(state, log);

            MapTravel travel = state.Map.Travel;
            if (travel == null)
                return;

            travel.TurnsRemaining--;

            string destination = GetNodeName(state, travel.ToNodeIndex);
            if (travel.TurnsRemaining > 0)
            {
                log?.Add(Localization.T("log.travel_progress", destination, travel.TurnsRemaining));
                return;
            }

            state.Map.CurrentNodeIndex = travel.ToNodeIndex;
            state.Map.Travel = null;
            state.Map.IsLanded = true;

            if (state.Stats != null)
            {
                state.Stats.NodesVisited++;
                state.Stats.TravelTurns += travel.TotalTurns;
            }

            log?.Add(Localization.T("log.arrived", destination));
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

            WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, destinationIndex);
            if (route == null)
            {
                message = Localization.T("log.no_current", GetNodeName(state, destinationIndex));
                return false;
            }

            state.Map.Travel = new MapTravel
            {
                FromNodeIndex = state.Map.CurrentNodeIndex,
                ToNodeIndex = destinationIndex,
                TotalTurns = route.travelTurns,
                TurnsRemaining = route.travelTurns
            };

            message = Localization.T(
                "log.travel_start",
                GetNodeName(state, destinationIndex),
                route.travelTurns);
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

            string nodeName = GetNodeName(state, state.Map.CurrentNodeIndex);
            state.Map.IsLanded = false;
            message = Localization.T("log.takeoff", nodeName);
            return true;
        }

        public static bool CanLoot(GameState state)
        {
            if (state == null || state.Map == null || state.IsGameOver)
                return false;

            if (!state.Map.IsLanded || state.Map.Travel != null)
                return false;

            if (state.LivingCrewCount <= 0)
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

        private static void ReplenishNodes(GameState state, List<string> log)
        {
            for (int i = 0; i < state.Map.Nodes.Count && i < state.MapNodes.Count; i++)
            {
                MapNodeDefinition definition = state.MapNodes[i];
                MapNodeState nodeState = state.Map.Nodes[i];
                if (definition == null || nodeState == null)
                    continue;

                int maxCharges = Mathf.Max(0, definition.maxLootCharges);
                if (maxCharges <= 0 || nodeState.LootCharges >= maxCharges)
                    continue;

                if (definition.replenishTurns > 0
                    && state.Turn - nodeState.LastLootTurn < definition.replenishTurns)
                {
                    continue;
                }

                nodeState.LootCharges = maxCharges;
                log?.Add(Localization.T("log.node_replenished", Localization.MapNodeName(definition)));
            }
        }
    }
}
