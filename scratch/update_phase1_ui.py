import re

path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# 1. Add tooltip fields after mapCloseBottom;
tooltip_fields = '''        private Button mapCloseBottom;

        private VisualElement mapTooltip;
        private Label mapTooltipIcon;
        private Label mapTooltipName;
        private Label mapTooltipBiome;
        private Label mapTooltipDesc;
        private Label mapTooltipLoot;
        private Label mapTooltipTravel;'''

content = content.replace('        private Button mapCloseBottom;', tooltip_fields, 1)

# 2. Update MapNodeWidth & MapNodeHeight to 48f
content = content.replace('private const float MapNodeWidth = 150f;', 'private const float MapNodeWidth = 48f;')
content = content.replace('private const float MapNodeHeight = 62f;', 'private const float MapNodeHeight = 48f;')

# 3. In CacheStaticElements(), query map-tooltip and children
old_bind_map = '''            mapClose = root.Q<Button>("map-close");
            mapCloseBottom = root.Q<Button>("map-close-bottom");'''

new_bind_map = '''            mapClose = root.Q<Button>("map-close");
            mapCloseBottom = root.Q<Button>("map-close-bottom");

            mapTooltip = root.Q<VisualElement>("map-tooltip");
            mapTooltipIcon = root.Q<Label>("map-tooltip-icon");
            mapTooltipName = root.Q<Label>("map-tooltip-name");
            mapTooltipBiome = root.Q<Label>("map-tooltip-biome");
            mapTooltipDesc = root.Q<Label>("map-tooltip-desc");
            mapTooltipLoot = root.Q<Label>("map-tooltip-loot");
            mapTooltipTravel = root.Q<Label>("map-tooltip-travel");
            if (mapTooltip != null)
                mapTooltip.pickingMode = PickingMode.Ignore;'''

content = content.replace(old_bind_map, new_bind_map, 1)

# 4. Update HideMap to hide tooltip
old_hide_map = '''        private void HideMap()
        {
            Hide(mapModal);
            selectedMapNode = -1;
        }'''

new_hide_map = '''        private void HideMap()
        {
            Hide(mapModal);
            HideMapTooltip();
            selectedMapNode = -1;
        }'''

content = content.replace(old_hide_map, new_hide_map, 1)

# 5. Update RefreshMap to keep tooltip and BringToFront
old_refresh_map_top = '''        private void RefreshMap()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || mapCanvas == null)
                return;

            mapCanvas.Clear();
            mapRoutes.Clear();'''

new_refresh_map_top = '''        private void RefreshMap()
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

            mapRoutes.Clear();'''

content = content.replace(old_refresh_map_top, new_refresh_map_top, 1)

old_refresh_map_bottom = '''            for (int i = 0; i < state.MapNodes.Count; i++)
                AddMapNode(state, i);

            RefreshMapSide(state);
        }'''

new_refresh_map_bottom = '''            for (int i = 0; i < state.MapNodes.Count; i++)
                AddMapNode(state, i);

            if (mapTooltip != null)
                mapTooltip.BringToFront();

            RefreshMapSide(state);
        }'''

content = content.replace(old_refresh_map_bottom, new_refresh_map_bottom, 1)

# 6. Replace AddMapNode with compact symbol badges and hover events
old_add_map_node = '''        private void AddMapNode(GameState state, int index)
        {
            if (index < 0 || index >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[index];
            if (definition == null)
                return;

            Vector2 center = MapNodeUiPosition(definition);
            bool current = index == state.Map.CurrentNodeIndex;
            bool selected = index == selectedMapNode;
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
            node.style.borderLeftColor = definition.EffectiveColor;
            node.style.borderLeftWidth = 5f;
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

            Label name = new Label(Localization.MapNodeName(definition));
            name.AddToClassList("map-node-name");
            name.pickingMode = PickingMode.Ignore;

            int maxCharges = definition.EffectiveLootCharges;
            string chargesText = maxCharges > 0
                ? Localization.T("ui.map.charges", charges, maxCharges)
                : Localization.T("ui.map.no_salvage");
            Label chargesLabel = new Label(chargesText);
            chargesLabel.AddToClassList("map-node-charges");
            chargesLabel.pickingMode = PickingMode.Ignore;

            Button hit = new Button(() => SelectMapNode(index));
            hit.AddToClassList("map-node-hit");
            hit.focusable = false;

            node.Add(name);
            node.Add(chargesLabel);
            node.Add(hit);
            mapCanvas.Add(node);
        }'''

new_add_map_node = '''        public static string GetBiomeSymbol(BiomeDefinition biome)
        {
            if (biome == null)
                return "\\u25CF";

            switch (biome.category)
            {
                case BiomeCategory.CentralHub:
                    return "\\u2693"; // ⚓ Anchor
                case BiomeCategory.Forest:
                    return "\\U0001F332"; // 🌲 Evergreen
                case BiomeCategory.DenseForest:
                    return "\\U0001F33F"; // 🌿 Herb
                case BiomeCategory.RuinedCity:
                    return "\\U0001F3D9"; // 🏙 Cityscape
                case BiomeCategory.SmallTown:
                    return "\\U0001F3D8"; // 🏘 Houses
                case BiomeCategory.NomadSettlement:
                    return "\\u26FA"; // ⛺ Tent
                case BiomeCategory.Desert:
                    return "\\U0001F3DC"; // 🏜 Desert
                case BiomeCategory.Ocean:
                    return "\\U0001F30A"; // 🌊 Water wave
                case BiomeCategory.Farm:
                    return "\\U0001F33E"; // 🌾 Grain
                case BiomeCategory.ThemePark:
                    return "\\U0001F3A1"; // 🎡 Ferris wheel
                case BiomeCategory.AbandonedChurch:
                    return "\\u26EA"; // ⛪ Church
                default:
                    return "\\u25CF";
            }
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
            bool selected = index == selectedMapNode;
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

            if (definition.EffectiveLootCharges > 0)
            {
                VisualElement badge = new VisualElement();
                badge.AddToClassList("map-node-badge");
                badge.pickingMode = PickingMode.Ignore;
                Label badgeText = new Label(charges.ToString());
                badgeText.AddToClassList("map-node-badge-text");
                badgeText.pickingMode = PickingMode.Ignore;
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
                mapTooltipIcon.text = GetBiomeSymbol(definition.biome);

            if (mapTooltipName != null)
                mapTooltipName.text = Localization.MapNodeName(definition);

            if (mapTooltipBiome != null)
            {
                string biomeName = definition.biome != null ? definition.biome.displayName : "Desconocido";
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
                    mapTooltipLoot.text = $"Botín: {charges}/{maxCharges} cargas (+{definition.EffectiveFood} com., +{definition.EffectiveMaterials} mat.) · {turnsExpedition}t de expedición";
                }
                else
                {
                    mapTooltipLoot.text = "Zona de Refugio · Sin botín de saqueo";
                }
            }

            if (mapTooltipTravel != null)
            {
                if (index == state.Map.CurrentNodeIndex)
                {
                    mapTooltipTravel.text = state.Map.IsLanded
                        ? "📍 Tu nave está aquí (Aterrizada)"
                        : "📍 Tu nave está aquí (Anclada)";
                }
                else if (state.Map.Travel != null)
                {
                    mapTooltipTravel.text = $"✈ En vuelo hacia {MapSystem.GetTravelDestinationName(state)} ({state.Map.Travel.TurnsRemaining}t)";
                }
                else
                {
                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        int turns = WindSystem.CalculateTravelTurns(state, state.Map.CurrentNodeIndex, index);
                        string favText = route.favorability switch
                        {
                            WindFavorability.Tailwind => "Viento a favor (Rápido)",
                            WindFavorability.Headwind => "Viento en contra (Lento)",
                            _ => "Viento cruzado (Normal)"
                        };
                        mapTooltipTravel.text = $"✈ Rumbo accesible: {turns} {(turns == 1 ? "turno" : "turnos")} ({favText})";
                    }
                    else
                    {
                        mapTooltipTravel.text = "✖ Corrientes no conducen a este punto (espera cambio de vientos)";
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
        }'''

if old_add_map_node in content:
    content = content.replace(old_add_map_node, new_add_map_node, 1)
    print("AddMapNode replaced successfully!")
else:
    print("Warning: old_add_map_node not found exactly!")

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Phase1UIController.cs updated!")
