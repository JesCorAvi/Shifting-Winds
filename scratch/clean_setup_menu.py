path = 'Assets/Editor/Phase1Setup.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

old_items = '''        [MenuItem("Shifting Winds/Setup del prototipo")]
        [MenuItem("Shifting Winds/Setup de Nodos y Vientos")]
        [MenuItem("Shifting Winds/Setup Fase 1")]'''

new_items = '''        [MenuItem("Shifting Winds/Resetear o Regenerar Prototipo", priority = 100)]'''

if old_items in text:
    text = text.replace(old_items, new_items, 1)
    print("Phase1Setup.cs menu items consolidated!")
else:
    print("Warning: old_items not found in Phase1Setup.cs")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)
