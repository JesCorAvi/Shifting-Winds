path = 'Assets/Editor/MapVisualEditorWindow.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

text = text.replace('        private Vector2 canvasScroll;\n', '')
text = text.replace('        private float zoom = 1f;\n', '')

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print("Warnings cleaned!")
