path = 'CLAUDE.md'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

target = '- Cada nodo muestra una chapa/badge en la esquina inferior derecha con las cargas de botín restantes.'
replacement = '''- Cada nodo muestra una chapa/badge en la esquina inferior derecha con las cargas de botín restantes.
  - **Líneas de corriente con galones direccionales visibles (`>--->--->`)**: Cada línea de conexión entre nodos incluye de 1 a 3 galones vectoriales de 12px con trazo de 3.5px distribuidos a lo largo del trayecto apuntando en el sentido del viento, exactamente como en el boceto a mano. En las corrientes estándar son de color cian traslúcido, en las corrientes con viento a favor saliendo del nodo actual son doradas/naranjas (`is-from-current`), y durante el vuelo activo se iluminan en oro continuo (`is-traveling-route`).'''

if target in text:
    text = text.replace(target, replacement, 1)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(text)
    print("CLAUDE.md updated!")
else:
    print("Target not found in CLAUDE.md")
