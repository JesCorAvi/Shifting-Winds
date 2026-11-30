with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

target = "        private static string BuildTraits(CrewMember crew)"
print("target in text:", target in text)
pos = text.find("BuildTraits")
print("BuildTraits pos:", pos)
if pos != -1:
    print(repr(text[pos-40:pos+40]))
