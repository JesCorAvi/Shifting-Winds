# Update Phase1.uss
uss_path = 'Assets/UI/Phase1.uss'
with open(uss_path, 'r', encoding='utf-8') as f:
    uss_text = f.read()

target_uss = '''.map-route-line.is-from-current {
    height: 4px;
    background-color: var(--selection);
}'''

new_uss = '''.map-route-line.is-from-current {
    height: 4px;
    background-color: var(--selection);
}

.map-route-line.is-traveling-route {
    height: 5px;
    background-color: rgb(255, 215, 60);
}

.map-route-arrow {
    position: absolute;
    left: 50%;
    top: -7px;
    font-size: 11px;
    color: rgba(111, 163, 201, 0.75);
    -unity-text-align: middle-center;
}

.map-route-line.is-from-current .map-route-arrow {
    color: var(--selection);
    font-size: 12px;
}

.map-route-line.is-traveling-route .map-route-arrow {
    color: rgb(255, 215, 60);
    font-size: 13px;
}'''

if target_uss in uss_text:
    uss_text = uss_text.replace(target_uss, new_uss, 1)
    with open(uss_path, 'w', encoding='utf-8') as f:
        f.write(uss_text)
    print("Phase1.uss updated successfully!")
else:
    print("Warning: target_uss not found in Phase1.uss!")

# Update Phase1UIController.cs
ui_path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(ui_path, 'r', encoding='utf-8') as f:
    ui_text = f.read()

# 1. Update AddMapRouteLine
old_add_route = '''        private void AddMapRouteLine(GameState state, WindRoute route)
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
            if (route.fromNode == state.Map.CurrentNodeIndex)
                line.AddToClassList("is-from-current");
            line.pickingMode = PickingMode.Ignore;
            line.style.left = middle.x - distance * 0.5f;
            line.style.top = middle.y - 2f;
            line.style.width = distance;
            line.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));
            mapCanvas.Add(line);
        }'''

new_add_route = '''        private void AddMapRouteLine(GameState state, WindRoute route)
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

            // Flecha direccional (▶) indicando el sentido del viento
            Label arrow = new Label("\\u25B6");
            arrow.AddToClassList("map-route-arrow");
            arrow.pickingMode = PickingMode.Ignore;
            line.Add(arrow);

            mapCanvas.Add(line);
        }'''

if old_add_route in ui_text:
    ui_text = ui_text.replace(old_add_route, new_add_route, 1)
    print("AddMapRouteLine updated!")
else:
    print("Warning: old_add_route not found in Phase1UIController.cs!")

# 2. In RefreshMap, draw active flight line if not in active wind routes
old_refresh_routes = '''            List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
            foreach (WindRoute route in routes)
                AddMapRouteLine(state, route);'''

new_refresh_routes = '''            List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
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
            }'''

if old_refresh_routes in ui_text:
    ui_text = ui_text.replace(old_refresh_routes, new_refresh_routes, 1)
    print("RefreshMap updated!")
else:
    print("Warning: old_refresh_routes not found!")

# 3. In AddMapNode, also mark destination node if traveling
old_node_selected = '''            bool current = index == state.Map.CurrentNodeIndex;
            bool selected = index == selectedMapNode;'''

new_node_selected = '''            bool current = index == state.Map.CurrentNodeIndex;
            bool isTravelDestination = state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex;
            bool selected = index == selectedMapNode || isTravelDestination;'''

if old_node_selected in ui_text:
    ui_text = ui_text.replace(old_node_selected, new_node_selected, 1)
    print("AddMapNode travel destination updated!")
else:
    print("Warning: old_node_selected not found!")

with open(ui_path, 'w', encoding='utf-8') as f:
    f.write(ui_text)

print("Phase1UIController.cs updated successfully!")
