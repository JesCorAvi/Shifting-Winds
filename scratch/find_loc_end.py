with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

lines = text.splitlines()
for i, l in enumerate(lines[-30:]):
    clean = l.encode('ascii', errors='replace').decode('ascii')
    print(f"{len(lines)-30+i+1}: {clean[:100]}")
