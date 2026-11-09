with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos1 = text.find('private static void DrawPortraitOutfit')
pos2 = text.find('private static void DrawPortraitHeadAndNeck')
print("DrawPortraitOutfit definition:")
clean = text[pos1:pos2].encode('ascii', errors='replace').decode('ascii')
print(clean)
