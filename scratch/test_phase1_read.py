with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

print("File size:", len(text))
print("Contains carnetPortrait:", "carnetPortrait" in text)
print("Contains SetCrew:", "void SetCrew" in text)
