with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('.char-editor-text-input')
print(text[pos:pos+600])
