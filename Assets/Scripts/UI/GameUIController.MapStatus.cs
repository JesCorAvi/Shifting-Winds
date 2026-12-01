using UnityEngine;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        /// <summary>
        /// Evita reconstruir todos los nodos y rutas del mapa cuando el único
        /// cambio de estado no afecta a su estructura visual.
        /// </summary>
        private void RefreshMapIfStructureChanged(GameState state)
        {
            if (state == null || state.Map == null)
                return;

            int signature = ComputeMapStructureSignature(state);
            if (signature != lastMapStructureSignature)
                RefreshMap();
            else
                RefreshMapStatusOnly(state);
        }

        private int ComputeMapStructureSignature(GameState state)
        {
            if (state == null || state.Map == null)
                return 0;

            unchecked
            {
                int hash = 17;
                hash = hash * 31 + state.Map.CurrentNodeIndex;
                hash = hash * 31 + selectedMapNode;
                hash = hash * 31 + state.Map.WindPatternIndex;
                hash = hash * 31 + (state.Map.IsLanded ? 1 : 0);
                hash = hash * 31 + (state.Map.IsExpeditionActive ? 1 : 0);

                if (state.Map.Travel != null)
                {
                    hash = hash * 31 + state.Map.Travel.FromNodeIndex;
                    hash = hash * 31 + state.Map.Travel.ToNodeIndex;
                    // TurnsRemaining/RemainingSeconds cambian cada turno y no alteran
                    // la estructura visual del mapa: RefreshMapStatusOnly actualiza el
                    // texto sin reconstruir nodos y rutas.
                }

                if (state.Map.Nodes != null)
                {
                    for (int i = 0; i < state.Map.Nodes.Count; i++)
                    {
                        MapNodeState node = state.Map.Nodes[i];
                        hash = hash * 31 + (node != null ? node.LootCharges : -1);
                        hash = hash * 31 + (node != null && node.IsDiscovered ? 1 : 0);
                        hash = hash * 31 + (node != null && node.IsVisited ? 2 : 0);
                    }
                }

                return hash;
            }
        }

        /// <summary>
        /// Actualiza solo los textos de estado del mapa. Se usa en los cambios de
        /// segundo del viaje/expedición para no reconstruir todos los nodos y
        /// rutas de la pantalla cada segundo.
        /// </summary>
        private void RefreshMapStatusOnly(GameState state)
        {
            if (state == null || state.Map == null || mapStatus == null)
                return;

            WindPatternDefinition currentPattern = WindSystem.GetActivePattern(state);
            string baseSubtitle = currentPattern != null
                ? $"{Localization.WindPatternName(currentPattern)} · {Localization.WindPatternSubtitle(currentPattern)}"
                : Localization.T("ui.map.subtitle", WindSystem.GetTurnsUntilShift(state));

            if (mapSubtitle != null)
            {
                if (MapSystem.CanPredictNextWind(state, out WindPatternDefinition nextPattern))
                    mapSubtitle.text = $"{baseSubtitle} | {Localization.T("ui.map.cartographer_prediction", Localization.WindPatternName(nextPattern))}";
                else
                    mapSubtitle.text = baseSubtitle;
            }

            if (state.Map.Travel != null)
            {
                MapTravel travel = state.Map.Travel;
                float remSec = Mathf.Max(0f, travel.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                mapStatus.text = Localization.T(
                    "ui.map.status.traveling_time",
                    MapSystem.GetTravelDestinationName(state),
                    $"{minutes:00}:{seconds:00}",
                    travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                MapExpedition expedition = state.Map.Expedition;
                float remSec = Mathf.Max(0f, expedition != null ? expedition.RemainingSeconds : 0f);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                mapStatus.text = Localization.T(
                    "ui.map.status.expedition",
                    MapSystem.GetCurrentNodeName(state),
                    $"{minutes:00}:{seconds:00}");
            }
            else if (state.Map.IsLanded)
            {
                mapStatus.text = Localization.T("ui.map.status.landed", MapSystem.GetCurrentNodeName(state));
            }
            else
            {
                mapStatus.text = Localization.T(
                    "ui.map.status.anchored_hours",
                    MapSystem.GetCurrentNodeName(state),
                    WindSystem.GetHoursUntilShift(state));
            }
        }
    }
}
