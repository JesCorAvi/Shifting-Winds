with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

print("--- Carnet portrait lines ---")
for i in range(2310, min(2335, len(lines))):
    print(f"{i+1}: {lines[i].strip()}")

print("--- Card portrait lines ---")
for i in range(2845, min(2870, len(lines))):
    print(f"{i+1}: {lines[i].strip()}")
