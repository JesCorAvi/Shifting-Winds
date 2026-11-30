with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
matches = re.findall(r'E\("custom\.[^\"]+"[^\)]+\)', text)
for m in matches:
    clean = m.encode('ascii', errors='replace').decode('ascii')
    print(clean)
