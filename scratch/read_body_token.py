with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('DrawFullBodyToken')
pos2 = text.find('private static void DrawFullBodyToken')
clean = text[pos2:pos2+3000].encode('ascii', errors='replace').decode('ascii')
print(clean)
