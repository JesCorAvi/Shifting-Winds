path = 'CLAUDE.md'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

target = '- Cada nodo muestra una chapa/badge en la esquina inferior derecha con las cargas de botín restantes.'
replacement = '- Cada nodo destino muestra una chapa/badge circular (20x20px) en la esquina inferior derecha con el número de **turnos que tarda en llegar** desde la posición actual (`travelTurns`), perfectamente centrado geométrica y tipográficamente (`-unity-text-align: middle-center`, márgenes y paddings a cero). Si el viento es favorable, el badge se resalta en tono dorado/azul cálido (`is-favorable`). En vuelo activo, el nodo de destino muestra la cuenta atrás de turnos restantes.'

if target in text:
    text = text.replace(target, replacement, 1)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(text)
    print("CLAUDE.md updated!")
else:
    print("Target not found in CLAUDE.md")
