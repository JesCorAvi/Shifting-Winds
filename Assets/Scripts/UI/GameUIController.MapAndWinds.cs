using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private int selectedMapNode = -1;
        private int lastMapExpeditionCountdownSec = -1;
        private int lastMapTravelCountdownSec = -1;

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

            MemoryTrace.Mark("OpenMap start");
            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideLoot();
            HideHelp();
            Show(mapModal);
            MemoryTrace.Mark("OpenMap after Show");
            NotifyTutorialMapOpened();

            selectedMapNode = controller.State.Map != null && controller.State.Map.Travel != null
                ? controller.State.Map.Travel.ToNodeIndex
                : controller.State.Map != null ? controller.State.Map.CurrentNodeIndex : -1;

            if (selectedMapNode >= 0 && (controller.State.MapNodes == null || selectedMapNode >= controller.State.MapNodes.Count))
            {
                selectedMapNode = controller.State.Map != null ? controller.State.Map.CurrentNodeIndex : -1;
            }

            RefreshMap();
            MemoryTrace.Mark("OpenMap after RefreshMap");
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

            MemoryTrace.Mark("RefreshMap start");
            if (mapCanvas.style.backgroundImage.value == null || mapCanvas.style.backgroundImage.value.sprite == null)
            {
                mapCanvas.style.backgroundImage = new StyleBackground(ParchmentTextureUtility.GetOrCreateParchmentSprite());
            }
            MemoryTrace.Mark("RefreshMap after parchment");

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
                mapSubtitle.text = $"{baseSubtitle} | {Localization.T("ui.map.cartographer_prediction", Localization.WindPatternName(nextPattern))}";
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
                MapExpedition exp = state.Map.Expedition;
                float remSec = Mathf.Max(0f, exp.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";
                mapStatus.text = Localization.T("ui.map.status.expedition", MapSystem.GetCurrentNodeName(state), timeStr);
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

            // Actualizar la niebla de guerra: descubrir nodo actual y nodos alcanzables directamente
            MapSystem.UpdateNodeDiscovery(state);

            // 1. Líneas de ruta: Todas las rutas de las corrientes activas se ven desde el inicio de la partida
            List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
            foreach (WindRoute route in routes)
            {
                AddMapRouteLine(state, route);
            }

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

            // 2. Nodos del mapa: Todos los nodos son visibles, con "?" donde no se ha estado aún
            for (int i = 0; i < state.MapNodes.Count; i++)
            {
                AddMapNode(state, i);
            }

            if (mapTooltip != null)
                mapTooltip.BringToFront();

            MemoryTrace.Mark("RefreshMap after nodes");
            RefreshMapSide(state);
            MemoryTrace.Mark("RefreshMap after side");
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

            bool isTravelRoute = false;
            if (state.Map.Travel != null)
            {
                int travelFrom = state.Map.Travel.FromNodeIndex;
                int travelTo = state.Map.Travel.ToNodeIndex;
                isTravelRoute = (route.fromNode == travelFrom && route.toNode == travelTo)
                             || (route.fromNode == travelTo && route.toNode == travelFrom);
            }
            bool isFromCurrent = state.Map.Travel == null && route.fromNode == state.Map.CurrentNodeIndex;

            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1f)
                return;

            // 1. Detectar si la ruta salta por encima de un nodo intermedio (para trazar un arco exterior limpio)
            int interceptingNode = -1;
            for (int k = 0; k < state.MapNodes.Count; k++)
            {
                if (k == route.fromNode || k == route.toNode)
                    continue;

                Vector2 pk = MapNodeUiPosition(state.MapNodes[k]);
                float t = Vector2.Dot(pk - from, delta) / (distance * distance);
                if (t > 0.15f && t < 0.85f)
                {
                    float perpDist = Mathf.Abs((pk.x - from.x) * delta.y - (pk.y - from.y) * delta.x) / distance;
                    if (perpDist < 30f)
                    {
                        interceptingNode = k;
                        break;
                    }
                }
            }

            if (interceptingNode >= 0)
            {
                // Trazar arco exterior en 2 tramos bordeando holgadamente el nodo intermedio
                Vector2 middle = (from + to) * 0.5f;
                Vector2 normal = new Vector2(-delta.y, delta.x).normalized;
                Vector2 outward = middle - new Vector2(MapCanvasWidth * 0.5f, MapCanvasHeight * 0.5f);
                if (Vector2.Dot(normal, outward) < 0f)
                    normal = -normal;

                Vector2 waypoint = middle + normal * 56f;
                CreateRouteSegmentVisual(from, waypoint, isTravelRoute, isFromCurrent);
                CreateRouteSegmentVisual(waypoint, to, isTravelRoute, isFromCurrent);
                return;
            }

            // 2. Si es una conexión bidireccional entre los mismos nodos, separar lateralmente en carriles distintos
            if (WindSystem.GetRoute(state, route.toNode, route.fromNode) != null)
            {
                Vector2 rightNormal = new Vector2(delta.y, -delta.x).normalized;
                Vector2 laneOffset = rightNormal * 7f;
                from += laneOffset;
                to += laneOffset;
            }

            CreateRouteSegmentVisual(from, to, isTravelRoute, isFromCurrent);
        }

        private void CreateRouteSegmentVisual(Vector2 from, Vector2 to, bool isTravelRoute, bool isFromCurrent)
        {
            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1f)
                return;

            Vector2 middle = (from + to) * 0.5f;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            VisualElement line = new VisualElement();
            line.AddToClassList("map-route-line");
            if (isTravelRoute)
                line.AddToClassList("is-traveling-route");
            else if (isFromCurrent)
                line.AddToClassList("is-from-current");

            line.pickingMode = PickingMode.Ignore;
            line.style.left = middle.x - distance * 0.5f;
            line.style.top = middle.y - 1.25f;
            line.style.width = distance;
            line.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));

            // Flechas/galones destacados a lo largo de este tramo
            int chevronCount = distance > 140f ? 2 : 1;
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

        public static bool IsNodeRevealed(GameState state, int index)
        {
            if (state == null || state.Map == null || state.MapNodes == null)
                return false;
            if (index < 0 || index >= state.MapNodes.Count)
                return false;

            // Nodo actual, visitado anteriormente o destino en vuelo
            if (index == state.Map.CurrentNodeIndex || state.Map.IsNodeVisited(index))
                return true;
            if (state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex)
                return true;

            // Nodos a los que se puede iniciar el viaje directamente según el viento
            if (WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index) != null)
                return true;

            // Nodos descubiertos progresivamente
            return state.Map.IsNodeDiscovered(index);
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
            bool visited = state.Map.IsNodeVisited(index);
            bool isRevealed = IsNodeRevealed(state, index);
            int charges = MapSystem.GetLootCharges(state, index);
            bool depleted = isRevealed && definition.EffectiveLootCharges > 0 && charges <= 0;

            VisualElement node = new VisualElement();
            node.AddToClassList("map-node");
            const float safePadding = 20f;
            node.style.left = Mathf.Clamp(
                center.x - MapNodeWidth * 0.5f,
                safePadding,
                MapCanvasWidth - MapNodeWidth - safePadding);
            node.style.top = Mathf.Clamp(
                center.y - MapNodeHeight * 0.5f,
                safePadding,
                MapCanvasHeight - MapNodeHeight - safePadding);

            if (current)
                node.AddToClassList("is-current");
            else if (selected)
                node.AddToClassList("is-selected");
            else if (reachable)
                node.AddToClassList("is-reachable");
            else if (isRevealed)
            {
                node.style.borderTopColor = definition.EffectiveColor;
                node.style.borderRightColor = definition.EffectiveColor;
                node.style.borderBottomColor = definition.EffectiveColor;
                node.style.borderLeftColor = definition.EffectiveColor;
            }
            else
            {
                node.AddToClassList("is-unvisited");
            }

            if (depleted)
                node.AddToClassList("is-depleted");

            if (isRevealed)
            {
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
            }
            else
            {
                Label question = new Label("?");
                question.AddToClassList("map-node-question");
                question.pickingMode = PickingMode.Ignore;
                node.Add(question);
            }

            // Badge con los turnos que tarda en llegar a este nodo (solo si hay corriente directa)
            if (!current)
            {
                int travelTurns = 0;
                bool isFavorable = false;
                bool hasDirectRoute = false;

                if (state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex)
                {
                    travelTurns = state.Map.Travel.TurnsRemaining;
                    hasDirectRoute = true;
                }
                else
                {
                    WindRoute directRoute = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (directRoute != null)
                    {
                        travelTurns = directRoute.travelTurns;
                        isFavorable = directRoute.isFavorable;
                        hasDirectRoute = true;
                    }
                }

                if (hasDirectRoute)
                {
                    VisualElement badge = new VisualElement();
                    badge.AddToClassList("map-node-badge");
                    if (isFavorable)
                        badge.AddToClassList("is-favorable");
                    badge.pickingMode = PickingMode.Ignore;

                    Label badgeText = new Label(travelTurns.ToString());
                    badgeText.AddToClassList("map-node-badge-text");
                    badgeText.pickingMode = PickingMode.Ignore;

                    badge.Add(badgeText);
                    node.Add(badge);
                }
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

            bool isRevealed = IsNodeRevealed(state, index);

            if (mapTooltipIcon != null)
                mapTooltipIcon.text = string.Empty;

            if (mapTooltipSprite != null)
            {
                if (isRevealed)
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
                else
                {
                    mapTooltipSprite.style.display = DisplayStyle.None;
                }
            }

            if (mapTooltipName != null)
                mapTooltipName.text = isRevealed ? Localization.MapNodeName(definition) : Localization.T("ui.map.unexplored_title");

            if (mapTooltipBiome != null)
            {
                string biomeName = isRevealed && definition.biome != null ? Localization.BiomeName(definition.biome) : Localization.T("ui.unknown");
                mapTooltipBiome.text = biomeName.ToUpperInvariant();
            }

            if (mapTooltipDesc != null)
                mapTooltipDesc.text = isRevealed ? Localization.MapNodeDescription(definition) : Localization.T("ui.map.unexplored_desc");

            if (mapTooltipLoot != null)
            {
                if (isRevealed)
                {
                    int charges = MapSystem.GetLootCharges(state, index);
                    int maxCharges = definition.EffectiveLootCharges;
                    int turnsExpedition = definition.EffectiveExpeditionTurns;
                    float expSecsPerTurn = state.Config != null ? state.Config.EffectiveExpeditionSecondsPerTurn : 25f;
                    int estExpSeconds = Mathf.RoundToInt(Mathf.Max(5f, turnsExpedition * expSecsPerTurn));
                    if (maxCharges > 0)
                    {
                        mapTooltipLoot.text = Localization.T("ui.map.tooltip.loot", charges, maxCharges, definition.EffectiveFood, definition.EffectiveMaterials, estExpSeconds);
                    }
                    else
                    {
                        mapTooltipLoot.text = Localization.T("ui.map.tooltip.no_loot");
                    }
                }
                else
                {
                    mapTooltipLoot.text = Localization.T("ui.map.tooltip.unknown_loot");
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
            bool isRevealed = IsNodeRevealed(state, displayIndex);

            mapNodeName.text = isRevealed ? Localization.MapNodeName(definition) : Localization.T("ui.map.unexplored_title");
            mapNodeDesc.text = isRevealed ? Localization.MapNodeDescription(definition) : Localization.T("ui.map.unexplored_desc");

            int charges = MapSystem.GetLootCharges(state, displayIndex);
            int maxCharges = definition.EffectiveLootCharges;
            string info;
            if (isRevealed)
            {
                info = maxCharges > 0
                    ? Localization.T("ui.map.node_info", charges, maxCharges, definition.EffectiveFood, definition.EffectiveMaterials)
                    : Localization.T("ui.map.no_salvage");
            }
            else
            {
                info = Localization.T("ui.map.tooltip.unknown_loot");
            }

            if (state.Map.Travel != null)
            {
                info += "\n" + Localization.T("ui.map.traveling_hint");
            }
            else if (state.Map.IsExpeditionActive)
            {
                string remStr;
                if (state.Map.Expedition != null && state.Map.Expedition.RemainingSeconds > 0f)
                {
                    float remSec = state.Map.Expedition.RemainingSeconds;
                    int minutes = Mathf.FloorToInt(remSec / 60f);
                    int seconds = Mathf.FloorToInt(remSec % 60f);
                    remStr = $"{minutes:00}:{seconds:00}";
                }
                else
                {
                    remStr = state.Map.Expedition != null ? state.Map.Expedition.TurnsRemaining.ToString() : "1";
                }
                info += "\n" + Localization.T("ui.map.expedition_active", remStr);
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
                string remStr;
                if (state.Map.Expedition != null && state.Map.Expedition.RemainingSeconds > 0f)
                {
                    float remSec = state.Map.Expedition.RemainingSeconds;
                    int minutes = Mathf.FloorToInt(remSec / 60f);
                    int seconds = Mathf.FloorToInt(remSec % 60f);
                    remStr = $"{minutes:00}:{seconds:00}";
                }
                else
                {
                    remStr = state.Map.Expedition != null ? state.Map.Expedition.TurnsRemaining.ToString() : "1";
                }
                AddMapRoutesHint(Localization.T("ui.map.expedition_active", remStr));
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
                        string destName = IsNodeRevealed(state, destination)
                            ? MapSystem.GetNodeName(state, destination)
                            : Localization.T("ui.map.unexplored_title");
                        routeButton.text = $"{destName} ({route.travelTurns} · {timeEst})";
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
                    mapSail.text = $"{Localization.T("ui.map.sail")} ({sm:00}:{ss:00})";
                }
                else
                {
                    mapSail.text = Localization.T("ui.map.sail");
                }
            }

            if (landed)
            {
                bool expeditionBusy = state.Map.IsExpeditionActive || MapSystem.HasCrewOnExpedition(state) || ropePhase != ExpeditionRopePhase.None;
                mapLoot.SetEnabled(MapSystem.CanLoot(state) && ropePhase == ExpeditionRopePhase.None);
                mapTakeoff.SetEnabled(!expeditionBusy);
                mapTakeoff.tooltip = expeditionBusy ? Localization.T("ui.map.cannot_takeoff_tooltip") : string.Empty;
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
            if (controller != null && controller.TakeOff())
            {
                HideMap();
                SuppressTooltipsAfterModalReturn();
                BeginTakeoffTransition();
            }
        }

        private static Vector2 MapNodeUiPosition(MapNodeDefinition node)
        {
            Vector2 position = node != null ? node.mapPosition : Vector2.zero;
            // Escala controlada para contener todos los nodos y flechas con holgura dentro del pergamino
            const float scaleX = 0.88f;
            const float scaleY = 0.72f;
            return new Vector2(
                MapCanvasWidth * 0.5f + position.x * scaleX,
                MapCanvasHeight * 0.5f - position.y * scaleY);
        }
    }
}
