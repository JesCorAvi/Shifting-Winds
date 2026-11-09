with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

lines = text.splitlines()
for i in range(715, min(768, len(lines))):
    clean = lines[i].encode('ascii', errors='replace').decode('ascii')
    print(f"{i+1}: {clean[:100]}")
