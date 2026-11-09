with open("scratch/head_editor.cs", "r", encoding="utf-16") as f:
    text = f.read()

print("Length of HEAD:", len(text))
for line in text.splitlines():
    if "DrawCharacter" in line or "Tab" in line:
        print(line)
