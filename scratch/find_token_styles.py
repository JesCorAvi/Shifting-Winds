with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

pos1 = text.find('.char-editor-token {')
pos2 = text.find('.token-character {')
print(".char-editor-token pos:", pos1)
print(".token-character pos:", pos2)
if pos1 != -1:
    print(text[pos1:pos1+250])
if pos2 != -1:
    print(text[pos2:pos2+250])
