import os

# Replacements mapping (old, new)
replacements = [
    # UI and Localization
    ("ROSTRO Y ACCESORIOS (KENSHI)", "ROSTRO Y ACCESORIOS"),
    ("FACE & ACCESSORIES (KENSHI)", "FACE & ACCESSORIES"),
    ("apariencia al estilo Kenshi?", "su nombre y apariencia?"),
    ("apariencia al estilo Kenshi", "su nombre y apariencia"),
    ("¿Deseas personalizar su nombre y apariencia al estilo Kenshi?", "¿Deseas personalizar su nombre y apariencia?"),
    ("Se ha unido a la nave. ¿Deseas personalizar su nombre y apariencia al estilo Kenshi?", "Se ha unido a la nave. ¿Deseas personalizar su nombre y apariencia?"),
    ("Se ha unido a la nave. ?Deseas personalizar su nombre y apariencia al estilo Kenshi?", "Se ha unido a la nave. ¿Deseas personalizar su nombre y apariencia?"),
    ("¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia al estilo Kenshi?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?"),
    ("?{0} se ha unido a la nave! ?Deseas personalizar su nombre y apariencia al estilo Kenshi?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?"),
    ("Would you like to customize their appearance, name, and style?", "Would you like to customize their appearance, name, and style?"),
    ("(Estilo Kenshi)", ""),
    ("(estilo Kenshi)", ""),
    ("(Kenshi style)", ""),
    ("(Kenshi)", ""),
    ("(ESTILO KENSHI)", ""),
    ("(ESTILO KENSHI / ARTISTAS)", ""),
    ("estilo Kenshi post-apocalíptico", "temática post-apocalíptica"),
    ("estilo Kenshi post-apocal?ptico", "temática post-apocalíptica"),
    ("al estilo Kenshi / RPG", "modular"),
    ("al estilo Kenshi", "modular"),
    ("estilo Kenshi", "modular"),
    ("Kenshi", ""),
    ("Fallout Shelter", "gestión y supervivencia"),
    ("Fallout", "gestión y supervivencia"),
    ("RimWorld", "gestión y supervivencia"),
    ("Rimworld", "gestión y supervivencia"),
    ("60 Seconds", "aventura de supervivencia")
]

files_to_check = [
    "Assets/Data/Localization.asset",
    "Assets/Editor/MapVisualEditorWindow.cs",
    "Assets/Scripts/CameraController.cs",
    "Assets/Scripts/Data/CharacterCustomizationLibrary.cs",
    "Assets/Scripts/Data/CrewAppearance.cs",
    "Assets/Scripts/Data/CrewDefinition.cs",
    "Assets/Scripts/Data/GameDatabase.cs",
    "Assets/Scripts/Localization/Localization.cs",
    "Assets/Scripts/UI/Phase1UIController.cs",
    "Assets/UI/Phase1.uss",
    "Assets/UI/Phase1.uxml",
    "CLAUDE.md"
]

total_replaced = 0
for file_path in files_to_check:
    if not os.path.exists(file_path):
        continue
    with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
        content = f.read()

    modified = content
    for old, new in replacements:
        if old in modified:
            count = modified.count(old)
            modified = modified.replace(old, new)
            total_replaced += count
            print(f"Replaced '{old}' -> '{new}' ({count} times) in {file_path}")

    if modified != content:
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(modified)
        print(f"Saved changes to {file_path}")

print(f"\nFinished cleaning references. Total replacements: {total_replaced}")
