with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

lines = text.splitlines()
for i, l in enumerate(lines):
    if 'carnet-unassign' in l or 'carnetUnassignButton' in l or 'buildModal' in l:
        print(f"{i+1}: {l.strip()[:100]}")
