path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Update deck map button text
old_deck_btn = 'mapButton.text = $"EXPEDITION · {state.Map.Expedition.TurnsRemaining}";'
new_deck_btn = 'mapButton.text = Localization.T("ui.button.expedition", state.Map.Expedition.TurnsRemaining);'
if old_deck_btn in text:
    text = text.replace(old_deck_btn, new_deck_btn, 1)
    print("Deck button updated!")

# 2. Update RefreshMap subtitle and expedition status
old_map_status = 'mapStatus.text = $"{MapSystem.GetCurrentNodeName(state)} · EXPEDITION ({state.Map.Expedition.TurnsRemaining} turns left)";'
new_map_status = 'mapStatus.text = Localization.T("ui.map.status.expedition", MapSystem.GetCurrentNodeName(state), state.Map.Expedition.TurnsRemaining);'
if old_map_status in text:
    text = text.replace(old_map_status, new_map_status, 1)
    print("Map status updated!")

old_map_sub = 'mapSubtitle.text = currentPattern != null\n                ? $"{currentPattern.patternName} · {currentPattern.dramaticSubtitle}"'
new_map_sub = 'mapSubtitle.text = currentPattern != null\n                ? $"{Localization.WindPatternName(currentPattern)} · {Localization.WindPatternSubtitle(currentPattern)}"'
if old_map_sub in text:
    text = text.replace(old_map_sub, new_map_sub, 1)
    print("Map subtitle updated!")

# 3. Update ShowMapTooltip
old_tooltip = '''            if (mapTooltipBiome != null)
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
                        string favText = route.isFavorable ? "Viento favorable" : "Viento desfavorable";
                        mapTooltipTravel.text = $"✈ Rumbo accesible: {route.travelTurns} {(route.travelTurns == 1 ? "turno" : "turnos")} ({favText})";
                    }
                    else
                    {
                        mapTooltipTravel.text = "✖ Sin corriente directa (espera cambio de vientos)";
                    }
                }
            }'''

new_tooltip = '''            if (mapTooltipBiome != null)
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
                    mapTooltipTravel.text = Localization.T("ui.map.tooltip.in_flight", MapSystem.GetTravelDestinationName(state), state.Map.Travel.TurnsRemaining);
                }
                else
                {
                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        string favText = route.isFavorable ? Localization.T("wind.favorable") : Localization.T("wind.unfavorable");
                        string turnWord = route.travelTurns == 1 ? Localization.T("ui.map.turn") : Localization.T("ui.map.turns");
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.route", route.travelTurns, turnWord, favText);
                    }
                    else
                    {
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.no_current");
                    }
                }
            }'''

if old_tooltip in text:
    text = text.replace(old_tooltip, new_tooltip, 1)
    print("Tooltip updated!")
else:
    print("Warning: old_tooltip not found!")

# 4. Update RefreshMapSide expedition strings
old_side_info = 'info += "\\n" + $"Expedición en curso ({state.Map.Expedition.TurnsRemaining} turnos restantes).";'
new_side_info = 'info += "\\n" + Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining);'
if old_side_info in text:
    text = text.replace(old_side_info, new_side_info, 1)
    print("Side info updated!")

old_routes_hint = 'AddMapRoutesHint($"Expedición en curso ({state.Map.Expedition.TurnsRemaining} turnos restantes).");'
new_routes_hint = 'AddMapRoutesHint(Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining));'
if old_routes_hint in text:
    text = text.replace(old_routes_hint, new_routes_hint, 1)
    print("Routes hint updated!")

# 5. Update ShowWindShiftBanner to use localized pattern name & desc
old_banner_name = 'windShiftName.text = pattern.patternName;'
new_banner_name = 'windShiftName.text = Localization.WindPatternName(pattern);'
if old_banner_name in text:
    text = text.replace(old_banner_name, new_banner_name, 1)
    print("Banner name updated!")

old_banner_desc = 'windShiftDesc.text = pattern.dramaticSubtitle;'
new_banner_desc = 'windShiftDesc.text = Localization.WindPatternSubtitle(pattern);'
if old_banner_desc in text:
    text = text.replace(old_banner_desc, new_banner_desc, 1)
    print("Banner desc updated!")

# 6. In OnLanguageChanged, also refresh map if open
old_lang_changed = '''        private void OnLanguageChanged()
        {
            ApplyLocalization();
            Refresh();
        }'''

new_lang_changed = '''        private void OnLanguageChanged()
        {
            ApplyLocalization();
            if (IsOpen(mapModal))
                RefreshMap();
            Refresh();
        }'''

if old_lang_changed in text:
    text = text.replace(old_lang_changed, new_lang_changed, 1)
    print("OnLanguageChanged updated!")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print("Phase1UIController.cs updated successfully!")
