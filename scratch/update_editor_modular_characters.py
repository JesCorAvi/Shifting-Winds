import os

with open("Assets/Editor/MapVisualEditorWindow.cs", "r", encoding="utf-8") as f:
    text = f.read()

# 1. Update tabLabels to remove redundant 6th tab
old_tab_labels = """        private readonly string[] tabLabels = new string[]
        {
            "🗺 Canvas del Mapa (Drag & Drop)",
            "🍃 Vientos y Rutas",
            "🎨 Gestor Global de Assets",
            "👤 Personajes y Arte Modular",
            "⚖ Economía y Balance",
            "🌐 Traducciones (EN / ES)"
        };"""

new_tab_labels = """        private readonly string[] tabLabels = new string[]
        {
            "🗺 Canvas del Mapa (Drag & Drop)",
            "🍃 Vientos y Rutas",
            "🎨 Gestor Global de Assets",
            "⚖ Economía y Balance",
            "🌐 Traducciones (EN / ES)"
        };"""

text = text.replace(old_tab_labels, new_tab_labels)

# 2. Update OnGUI switch
old_switch = """            switch (activeTab)
            {
                case 0:
                    DrawMapCanvasTab();
                    break;
                case 1:
                    DrawWindPatternsTab();
                    break;
                case 2:
                    DrawGlobalAssetManagerTab();
                    break;
                case 3:
                    DrawCharacterCustomizationTab();
                    break;
                case 4:
                    DrawEconomyTab();
                    break;
                case 5:
                    DrawLocalizationTab();
                    break;
            }"""

new_switch = """            switch (activeTab)
            {
                case 0:
                    DrawMapCanvasTab();
                    break;
                case 1:
                    DrawWindPatternsTab();
                    break;
                case 2:
                    DrawGlobalAssetManagerTab();
                    break;
                case 3:
                    DrawEconomyTab();
                    break;
                case 4:
                    DrawLocalizationTab();
                    break;
            }"""

text = text.replace(old_switch, new_switch)

# 3. Update assetCategoryLabels: replace "👥 Tripulantes" with "👤 Partes de Personajes"
old_cat_labels = """"👥 Tripulantes","""
new_cat_labels = """"👤 Partes de Personajes","""
text = text.replace(old_cat_labels, new_cat_labels)

# 4. In DrawGlobalAssetManagerTab switch: replace DrawCrewAssets() with DrawCharacterCustomizationTab()
old_mgr_switch = """                case 1:
                    DrawCrewAssets();
                    break;"""

new_mgr_switch = """                case 1:
                    DrawCharacterCustomizationTab();
                    break;"""

text = text.replace(old_mgr_switch, new_mgr_switch)

with open("Assets/Editor/MapVisualEditorWindow.cs", "w", encoding="utf-8") as f:
    f.write(text)

print("Updated MapVisualEditorWindow.cs to use modular character parts directly in Gestor Global de Assets!")
