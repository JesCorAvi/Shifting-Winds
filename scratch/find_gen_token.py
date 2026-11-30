with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos1 = text.find('GenerateCharacterToken')
pos2 = text.find('DrawFullBodyToken')
pos3 = text.find('SetPixelSafe')
print("GenerateCharacterToken pos:", pos1)
print("DrawFullBodyToken pos:", pos2)
print("SetPixelSafe pos:", pos3)
