with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

pos = text.find('CheckPendingCustomization')
print("Found CheckPendingCustomization at pos:", pos)
if pos != -1:
    print(text[pos-200:pos+200])
else:
    print("NOT FOUND!")
