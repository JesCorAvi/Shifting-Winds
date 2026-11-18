using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private int selectedMapNode = -1;

        private VisualElement mapModal;
        private Label mapTitle;
        private Label mapSubtitle;
        private Label mapStatus;
        private VisualElement mapCanvas;
        private Label mapNodeName;
        private Label mapNodeDesc;
        private Label mapNodeInfo;
        private Label mapRoutesTitle;
        private VisualElement mapRoutes;
        private Button mapSail;
        private Button mapLoot;
        private Button mapTakeoff;
        private Button mapClose;
        private Button mapCloseBottom;

        private VisualElement mapTooltip;
        private Label mapTooltipIcon;
        private Image mapTooltipSprite;
        private Label mapTooltipName;
        private Label mapTooltipBiome;
        private Label mapTooltipDesc;
        private Label mapTooltipLoot;
        private Label mapTooltipTravel;

        private void ToggleMap()
        {
            if (IsOpen(mapModal))
            {
                HideMap();
                return;
            }

            OpenMap();
        }

        private void OpenMap()
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideLoot();
            HideHelp();
            Show(mapModal);
            NotifyTutorialMapOpened();

            selectedMapNode = controller.State.Map != null && controller.State.Map.Travel != null
                ? controller.State.Map.Travel.ToNodeIndex
                : controller.State.Map != null ? controller.State.Map.CurrentNodeIndex : -1;

            RefreshMap();
        }

        private void HideMap()
        {
            Hide(mapModal);
            HideMapTooltip();
            selectedMapNode = -1;
        }

        private void RefreshMap()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || mapCanvas == null)
                return;

            mapCanvas.Clear();
            if (mapTooltip != null)
            {
                mapCanvas.Add(mapTooltip);
                Hide(mapTooltip);
            }

            mapRoutes.Clear();
            WindPatternDefinition currentPattern = WindSystem.GetActivePattern(state);
            string baseSubtitle = currentPattern != null
                ? $"{Localization.WindPatternName(currentPattern)} · {Localization.WindPatternSubtitle(currentPattern)}"
                : Localization.T("ui.map.subtitle", WindSystem.GetTurnsUntilShift(state));

            // Predicción meteorológica anticipada del Cartógrafo
            if (MapSystem.CanPredictNextWind(state, out WindPatternDefinition nextPattern))
            {
                mapSubtitle.text = $"{baseSubtitle} | 🧭 {Localization.T("ui.map.cartographer_prediction", Localization.WindPatternName(nextPattern))}";
            }
            else
            {
                mapSubtitle.text = baseSubtitle;
            }

            if (state.Map.Travel != null)
            {
                MapTravel travel = state.Map.Travel;
                float remSec = Mathf.Max(0f, travel.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";

                mapStatus.text = Localization.T(
                    "ui.map.status.traveling_time",
                    MapSystem.GetTravelDestinationName(state),
                    timeStr,
                    travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                mapStatus.text = Localization.T("ui.map.status.expedition", MapSystem.GetCurrentNodeName(state), state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                mapStatus.text = Localization.T("ui.map.status.landed", MapSystem.GetCurrentNodeName(state));
            }
            else
            {
                mapStatus.text = Localization.T(
                    "ui.map.status.anchored",
                    MapSystem.GetCurrentNodeName(state),
                    WindSystem.GetTurnsUntilShift(state));
            }

            List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
            foreach (WindRoute route in routes)
                AddMapRouteLine(state, route);

            if (state.Map.Travel != null)
            {
                int travelFrom = state.Map.Travel.FromNodeIndex;
                int travelTo = state.Map.Travel.ToNodeIndex;
                bool routeExists = routes.Exists(r =>
                    (r.fromNode == travelFrom && r.toNode == travelTo) ||
                    (r.fromNode == travelTo && r.toNode == travelFrom));

                if (!routeExists && travelFrom >= 0 && travelFrom < state.MapNodes.Count && travelTo >= 0 && travelTo < state.MapNodes.Count)
                {
                    AddMapRouteLine(state, new WindRoute(travelFrom, travelTo, state.Map.Travel.TotalTurns, false));
                }
            }

            for (int i = 0; i < state.MapNodes.Count; i++)
                AddMapNode(state, i);

            if (mapTooltip != null)
                mapTooltip.BringToFront();

            RefreshMapSide(state);
        }

        private void AddMapRouteLine(GameState state, WindRoute route)
        {
            if (route == null
                || route.fromNode < 0 || route.fromNode >= state.MapNodes.Count
                || route.toNode < 0 || route.toNode >= state.MapNodes.Count)
            {
                return;
            }

            Vector2 from = MapNodeUiPosition(state.MapNodes[route.fromNode]);
            Vector2 to = MapNodeUiPosition(state.MapNodes[route.toNode]);
            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1f)
                return;

            Vector2 middle = (from + to) * 0.5f;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            VisualElement line = new VisualElement();
            line.AddToClassList("map-route-line");

            bool isTravelRoute = false;
            if (state.Map.Travel != null)
            {
                int travelFrom = state.Map.Travel.FromNodeIndex;
                int travelTo = state.Map.Travel.ToNodeIndex;
                isTravelRoute = (route.fromNode == travelFrom && route.toNode == travelTo)
                             || (route.fromNode == travelTo && route.toNode == travelFrom);
            }

            if (isTravelRoute)
            {
                line.AddToClassList("is-traveling-route");
            }
            else if (state.Map.Travel == null && route.fromNode == state.Map.CurrentNodeIndex)
            {
                line.AddToClassList("is-from-current");
            }

            line.pickingMode = PickingMode.Ignore;
            line.style.left = middle.x - distance * 0.5f;
            line.style.top = middle.y - 2f;
            line.style.width = distance;
            line.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));

            // Flechas/galones destacados a lo largo de la línea según distancia (estilo >--->--->)
            int chevronCount = distance > 170f ? 3 : (distance > 80f ? 2 : 1);
            for (int i = 1; i <= chevronCount; i++)
            {
                float t = (float)i / (chevronCount + 1);
                VisualElement chevron = new VisualElement();
                chevron.AddToClassList("map-route-chevron");
                chevron.pickingMode = PickingMode.Ignore;
                chevron.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
                chevron.style.left = distance * t - 6f;
                line.Add(chevron);
            }

            mapCanvas.Add(line);
        }

        public static string GetBiomeSymbol(BiomeDefinition biome)
        {
            return string.Empty;
        }

        private void AddMapNode(GameState state, int index)
        {
            if (index < 0 || index >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[index];
            if (definition == null)
                return;

            Vector2 center = MapNodeUiPosition(definition);
            bool current = index == state.Map.CurrentNodeIndex;
            bool isTravelDestination = state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex;
            bool selected = index == selectedMapNode || isTravelDestination;
            bool reachable = state.Map.Travel == null
                             && !state.Map.IsLanded
                             && WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index) != null;
            int charges = MapSystem.GetLootCharges(state, index);
            bool depleted = definition.maxLootCharges > 0 && charges <= 0;

            VisualElement node = new VisualElement();
            node.AddToClassList("map-node");
            node.style.left = Mathf.Clamp(
                center.x - MapNodeWidth * 0.5f,
                0f,
                MapCanvasWidth - MapNodeWidth);
            node.style.top = Mathf.Clamp(
                center.y - MapNodeHeight * 0.5f,
                0f,
                MapCanvasHeight - MapNodeHeight);

            node.style.borderTopColor = definition.EffectiveColor;
            node.style.borderRightColor = definition.EffectiveColor;
            node.style.borderBottomColor = definition.EffectiveColor;
            node.style.borderLeftColor = definition.EffectiveColor;

            if (current)
                node.AddToClassList("is-current");
            if (selected)
                node.AddToClassList("is-selected");
            if (reachable)
                node.AddToClassList("is-reachable");
            if (depleted)
                node.AddToClassList("is-depleted");

            Sprite pinIcon = definition.EffectiveIcon;
            if (pinIcon != null)
            {
                Image icon = new Image();
                icon.sprite = pinIcon;
                icon.scaleMode = ScaleMode.ScaleToFit;
                icon.AddToClassList("map-node-icon");
                icon.pickingMode = PickingMode.Ignore;
                node.Add(icon);
            }
            else
            {
                Label symbol = new Label(GetBiomeSymbol(definition.biome));
                symbol.AddToClassList("map-node-symbol");
                symbol.pickingMode = PickingMode.Ignore;
                node.Add(symbol);
            }

            // Badge con los turnos que tarda en llegar a este nodo (perfectamente centrado)
            if (!current)
            {
                int travelTurns;
                bool isFavorable = false;

                if (state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex)
                {
                    travelTurns = state.Map.Travel.TurnsRemaining;
                }
                else
                {
                    travelTurns = WindSystem.CalculateTravelTurns(state, state.Map.CurrentNodeIndex, index, out isFavorable);
                }

                VisualElement badge = new VisualElement();
                badge.AddToClassList("map-node-badge");
                if (isFavorable)
                    badge.AddToClassList("is-favorable");
                badge.pickingMode = PickingMode.Ignore;

                Label badgeText = new Label(travelTurns.ToString());
                badgeText.AddToClassList("map-node-badge-text");
                badgeText.pickingMode = PickingMode.Ignore;
                badgeText.style.unityTextAlign = TextAnchor.MiddleCenter;
                badgeText.style.marginLeft = 0;
                badgeText.style.marginRight = 0;
                badgeText.style.marginTop = 0;
                badgeText.style.marginBottom = 0;
                badgeText.style.paddingLeft = 0;
                badgeText.style.paddingRight = 0;
                badgeText.style.paddingTop = 0;
                badgeText.style.paddingBottom = 0;

                badge.Add(badgeText);
                node.Add(badge);
            }

            Button hit = new Button(() => SelectMapNode(index));
            hit.AddToClassList("map-node-hit");
            hit.focusable = false;
            hit.RegisterCallback<PointerEnterEvent>(evt => ShowMapTooltip(state, index));
            hit.RegisterCallback<PointerLeaveEvent>(evt => HideMapTooltip());

            node.Add(hit);
            mapCanvas.Add(node);
        }

        private void ShowMapTooltip(GameState state, int index)
        {
            if (mapTooltip == null || state == null || index < 0 || index >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[index];
            if (definition == null)
                return;

            if (mapTooltipIcon != null)
                mapTooltipIcon.text = string.Empty;

            if (mapTooltipSprite != null)
            {
                Sprite pinSprite = definition.EffectiveIcon;
                if (pinSprite != null)
                {
                    mapTooltipSprite.sprite = pinSprite;
                    mapTooltipSprite.style.display = DisplayStyle.Flex;
                }
                else
                {
                    mapTooltipSprite.style.display = DisplayStyle.None;
                }
            }

            if (mapTooltipName != null)
                mapTooltipName.text = Localization.MapNodeName(definition);

            if (mapTooltipBiome != null)
            {
                string biomeName = definition.biome != null ? Localization.BiomeName(definition.biome) : Localization.T("ui.unknown");
                mapTooltipBiome.text = biomeName.ToUpperInvariant();
            }

            if (mapTooltipDesc != null)
                mapTooltipDesc.text = Localization.MapNodeDescription(definition);

            if (mapTooltipLoot != null)
            {
                int charges = MapSystem.GetLootCharges(state, index);
                int maxCharges = definition.EffectiveLootCharges;
                int turnsExpedition = definition.EffectiveExpeditionTurns;
                if (maxCharges > 0)
                {
                    mapTooltipLoot.text = Localization.T("ui.map.tooltip.loot", charges, maxCharges, definition.EffectiveFood, definition.EffectiveMaterials, turnsExpedition);
                }
                else
                {
                    mapTooltipLoot.text = Localization.T("ui.map.tooltip.no_loot");
                }
            }

            if (mapTooltipTravel != null)
            {
                if (index == state.Map.CurrentNodeIndex)
                {
                    mapTooltipTravel.text = Localization.T(state.Map.IsLanded ? "ui.map.tooltip.here_landed" : "ui.map.tooltip.here_anchored");
                }
                else if (state.Map.Travel != null)
                {
                    MapTravel travel = state.Map.Travel;
                    float remSec = Mathf.Max(0f, travel.RemainingSeconds);
                    int minutes = Mathf.FloorToInt(remSec / 60f);
                    int seconds = Mathf.FloorToInt(remSec % 60f);
                    string timeStr = $"{minutes:00}:{seconds:00}";
                    mapTooltipTravel.text = Localization.T("ui.map.tooltip.in_flight_time", MapSystem.GetTravelDestinationName(state), timeStr, travel.TurnsRemaining);
                }
                else
                {
                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        string favText = route.isFavorable ? Localization.T("wind.favorable") : Localization.T("wind.unfavorable");
                        string turnWord = route.travelTurns == 1 ? Localization.T("ui.map.turn") : Localization.T("ui.map.turns");
                        float routeSecs = route.travelTurns * (state.Config != null ? state.Config.secondsPerCycle : 60f);
                        int rm = Mathf.FloorToInt(routeSecs / 60f);
                        int rs = Mathf.FloorToInt(routeSecs % 60f);
                        string timeEst = $"{rm:00}:{rs:00}";
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.route_time", route.travelTurns, turnWord, favText, timeEst);
                    }
                    else
                    {
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.no_current");
                    }
                }
            }

            Vector2 center = MapNodeUiPosition(definition);
            const float tooltipWidth = 270f;
            const float tooltipHeight = 150f;

            float x = center.x + MapNodeWidth * 0.5f + 10f;
            if (x + tooltipWidth > MapCanvasWidth - 10f)
                x = center.x - MapNodeWidth * 0.5f - tooltipWidth - 10f;

            float y = Mathf.Clamp(center.y - 45f, 10f, MapCanvasHeight - tooltipHeight - 10f);

            mapTooltip.style.left = x;
            mapTooltip.style.top = y;

            Show(mapTooltip);
            mapTooltip.BringToFront();
        }

        private void HideMapTooltip()
        {
            Hide(mapTooltip);
        }

        private void RefreshMapSide(GameState state)
        {
            int displayIndex = selectedMapNode >= 0 && selectedMapNode < state.MapNodes.Count
                ? selectedMapNode
                : state.Map.CurrentNodeIndex;

            MapNodeDefinition definition = state.MapNodes[displayIndex];
            mapNodeName.text = Localization.MapNodeName(definition);
            mapNodeDesc.text = Localization.MapNodeDescription(definition);

            int charges = MapSystem.GetLootCharges(state, displayIndex);
            string info = definition.maxLootCharges > 0
                ? Localization.T("ui.map.node_info", charges, definition.maxLootCharges, definition.lootFood, definition.lootMaterials)
                : Localization.T("ui.map.no_salvage");

            if (state.Map.Travel != null)
            {
                info += "\n" + Localization.T("ui.map.traveling_hint");
            }
            else if (state.Map.IsExpeditionActive)
            {
                info += "\n" + Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                info += "\n" + Localization.T("ui.map.landed_hint");
            }
            else if (displayIndex != state.Map.CurrentNodeIndex)
            {
                WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, displayIndex);
                info += "\n" + (route != null
                    ? Localization.T("ui.map.node_travel", route.travelTurns)
                    : Localization.T("ui.map.no_route"));
            }

            mapNodeInfo.text = info;
            mapRoutes.Clear();

            if (state.Map.Travel != null)
            {
                AddMapRoutesHint(Localization.T("ui.map.traveling_hint"));
            }
            else if (state.Map.IsExpeditionActive)
            {
                AddMapRoutesHint(Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining));
            }
            else if (state.Map.IsLanded)
            {
                AddMapRoutesHint(Localization.T("ui.map.landed_hint"));
            }
            else
            {
                List<WindRoute> routes = WindSystem.GetRoutesFrom(state, state.Map.CurrentNodeIndex);
                if (routes.Count == 0)
                {
                    AddMapRoutesHint(Localization.T("ui.map.no_route"));
                }
                else
                {
                    foreach (WindRoute route in routes)
                    {
                        int destination = route.toNode;
                        Button routeButton = new Button(() => SelectMapNode(destination));
                        routeButton.AddToClassList("btn");
                        routeButton.AddToClassList("secondary");
                        routeButton.AddToClassList("map-route");
                        if (destination == selectedMapNode)
                            routeButton.AddToClassList("selected");
                        float routeSecs = route.travelTurns * (state.Config != null ? state.Config.secondsPerCycle : 60f);
                        int rm = Mathf.FloorToInt(routeSecs / 60f);
                        int rs = Mathf.FloorToInt(routeSecs % 60f);
                        string timeEst = $"{rm:00}:{rs:00}";
                        routeButton.text = $"{MapSystem.GetNodeName(state, destination)} ({route.travelTurns} · {timeEst})";
                        mapRoutes.Add(routeButton);
                    }
                }
            }

            bool traveling = state.Map.Travel != null;
            bool landed = state.Map.IsLanded;

            mapSail.style.display = !traveling && !landed ? DisplayStyle.Flex : DisplayStyle.None;
            mapLoot.style.display = landed ? DisplayStyle.Flex : DisplayStyle.None;
            mapTakeoff.style.display = landed ? DisplayStyle.Flex : DisplayStyle.None;

            if (!traveling && !landed)
            {
                WindRoute selectedRoute = displayIndex != state.Map.CurrentNodeIndex
                    ? WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, displayIndex)
                    : null;
                mapSail.SetEnabled(selectedRoute != null);
                if (selectedRoute != null)
                {
                    float sailSecs = selectedRoute.travelTurns * (state.Config != null ? state.Config.secondsPerCycle : 60f);
                    int sm = Mathf.FloorToInt(sailSecs / 60f);
                    int ss = Mathf.FloorToInt(sailSecs % 60f);
                    mapSail.text = $"{Localization.T("ui.button.sail")} ({sm:00}:{ss:00})";
                }
                else
                {
                    mapSail.text = Localization.T("ui.button.sail");
                }
            }

            if (landed)
            {
                mapLoot.SetEnabled(MapSystem.CanLoot(state));
                mapTakeoff.SetEnabled(true);
            }
        }

        private void AddMapRoutesHint(string text)
        {
            Label hint = new Label(text);
            hint.AddToClassList("map-node-info");
            mapRoutes.Add(hint);
        }

        private void SelectMapNode(int index)
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (index < 0 || index >= controller.State.MapNodes.Count)
                return;

            selectedMapNode = index;
            RefreshMap();
        }

        private void OnSetSailClicked()
        {
            if (selectedMapNode >= 0)
                controller.SetSail(selectedMapNode);
        }

        private void OnTakeOffClicked()
        {
            controller.TakeOff();
        }

        private static Vector2 MapNodeUiPosition(MapNodeDefinition node)
        {
            Vector2 position = node != null ? node.mapPosition : Vector2.zero;
            return new Vector2(
                MapCanvasWidth * 0.5f + position.x,
                MapCanvasHeight * 0.5f - position.y);
        }
    }
}
