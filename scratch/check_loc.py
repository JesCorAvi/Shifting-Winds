import re

with open('Assets/Scripts/UI/GameUIController.MapAndWinds.cs', 'r', encoding='utf-8') as f:
    text = f.read()

matches = re.findall(r'Localization\.T\(\s*"([^"]+)"', text)
for m in sorted(set(matches)):
    print(m)
