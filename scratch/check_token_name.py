with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('.token-name')
print(repr(text[pos:pos+250]))
