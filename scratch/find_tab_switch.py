with open('Assets/Editor/MapVisualEditorWindow.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('switch (activeTab)')
print("Found switch:", pos)
if pos != -1:
    clean = text[pos:pos+500].encode('ascii', errors='replace').decode('ascii')
    print(clean)
