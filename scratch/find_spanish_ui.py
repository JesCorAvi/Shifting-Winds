with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

spanish_words = ['expedici', 'bot', 'refugio', 'rumbo', 'corriente', 'tu nave', 'vuelo', 'sin corriente', 'viento', 'saqueo']

found = []
for i, l in enumerate(lines):
    for w in spanish_words:
        if w in l.lower() and not l.strip().startswith('//'):
            found.append((i+1, repr(l.strip())))
            break

print(f"Found {len(found)} occurrences:")
for num, line in found:
    print(f"{num}: {line}")
