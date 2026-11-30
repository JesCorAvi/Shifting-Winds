with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos1 = text.find('DrawPortraitOutfit')
pos2 = text.find('DrawPortraitHeadAndNeck')
print("DrawPortraitOutfit lines:")
print(text[pos1:pos2])
