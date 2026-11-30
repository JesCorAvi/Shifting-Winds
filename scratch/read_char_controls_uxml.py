with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('char-editor-controls-col')
clean = text[pos:pos+2200].encode('ascii', errors='replace').decode('ascii')
print(clean)
