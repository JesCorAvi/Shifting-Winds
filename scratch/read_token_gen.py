with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('GenerateCharacterToken')
clean = text[pos:pos+3000].encode('ascii', errors='replace').decode('ascii')
print(clean)
