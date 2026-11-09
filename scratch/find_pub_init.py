with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('public void Initialize(')
print(text[pos:pos+700])
