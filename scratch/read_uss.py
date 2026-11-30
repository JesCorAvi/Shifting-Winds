with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

start = text.find('.modal-panel')
print(text[start:start+1000])
