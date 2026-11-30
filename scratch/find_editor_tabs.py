with open('Assets/Editor/MapVisualEditorWindow.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

for i in range(25, 45):
    clean = lines[i].encode('ascii', errors='replace').decode('ascii')
    print(f"{i+1}: {clean.strip()[:100]}")
