with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

for i in range(235, 270):
    print(f"{i+1}: {lines[i].strip()[:100]}")
