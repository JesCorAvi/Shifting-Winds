with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

start = text.find('name="carnet-modal"')
print(text[start:start+1200])
