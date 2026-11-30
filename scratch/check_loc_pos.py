with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

target = 'new LocalizationEntry("ui.button.expedition"'
pos = text.find(target)
print("Found position:", pos)
if pos != -1:
    print(text[pos:pos+500])
