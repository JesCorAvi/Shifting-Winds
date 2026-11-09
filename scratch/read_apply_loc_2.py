with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('private void ApplyLocalization()')
print(text[pos+1000:pos+2500])
