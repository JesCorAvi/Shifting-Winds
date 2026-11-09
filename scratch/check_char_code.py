with open("Assets/Editor/MapVisualEditorWindow.cs", "r", encoding="utf-8") as f:
    text = f.read()

print("Contains DrawCharacterCustomizationTab:", "DrawCharacterCustomizationTab" in text)
print("Count of DrawCharacterCustomizationTab:", text.count("DrawCharacterCustomizationTab"))
