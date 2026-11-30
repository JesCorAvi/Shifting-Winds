with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

lines = text.splitlines()
for i in range(len(lines)-30, len(lines)):
    clean = lines[i].encode('ascii', errors='replace').decode('ascii')
    print(f"{i+1}: {clean[:100]}")
