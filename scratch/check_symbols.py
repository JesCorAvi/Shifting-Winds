with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
non_ascii = set(re.findall(r'[^\x00-\x7F]', text))
# print special symbols that are not regular accented spanish letters
symbols = [c for c in non_ascii if ord(c) > 255]
print("Symbols in Phase1UIController:", symbols)
