import os

# Let's read MapVisualEditorWindow.cs and extract parts that shouldn't change
with open("Assets/Editor/MapVisualEditorWindow.cs", "r", encoding="utf-8") as f:
    text = f.read()

# Canvas tab runs from DrawMapCanvasTab() down to DrawWindPatternsTab()
# Let's find index of DrawMapCanvasTab and DrawWindPatternsTab
idx_map_canvas = text.find("private void DrawMapCanvasTab()")
idx_wind_patterns = text.find("private void DrawWindPatternsTab()")
idx_biomes = text.find("private void DrawBiomesTab()")
idx_economy = text.find("private void DrawEconomyTab()")
idx_loc = text.find("private void DrawLocalizationTab()")
idx_char = text.find("private void DrawCharacterCustomizationTab()")
idx_save_all = text.find("private void SaveAll()")

print(f"Indices: MapCanvas={idx_map_canvas}, Wind={idx_wind_patterns}, Biomes={idx_biomes}, Economy={idx_economy}, Loc={idx_loc}, SaveAll={idx_save_all}, Char={idx_char}")

# Extract canvas code from DrawMapCanvasTab up to DrawWindPatternsTab
canvas_code = text[idx_map_canvas:idx_wind_patterns]

# Extract wind pattern code from DrawWindPatternsTab up to DrawBiomesTab
wind_code = text[idx_wind_patterns:idx_biomes]

# Extract economy code from DrawEconomyTab up to DrawLocalizationTab
economy_code = text[idx_economy:idx_loc]

# Extract localization code from DrawLocalizationTab up to helper methods or SaveAll
idx_create_node = text.find("private void CreateNewNode(Vector2 spawnMapPos)")
loc_code = text[idx_loc:idx_create_node]

# Extract node helpers up to SaveAll
helpers_code = text[idx_create_node:idx_save_all]

# Extract char customization code from DrawCharacterCustomizationTab to end of class
idx_last_brace = text.rfind("}")
char_code = text[idx_char:idx_last_brace]

print("Extracted all preserved sections cleanly!")
