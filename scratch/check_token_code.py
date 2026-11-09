with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

print("--- Token sprite lines ---")
for i in range(2920, min(2950, len(lines))):
    print(f"{i+1}: {lines[i].strip()}")
