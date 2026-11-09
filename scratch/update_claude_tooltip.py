path = 'CLAUDE.md'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

target = '''- **Setup y Herramientas**:
  - Menú: `Shifting Winds → Setup de Nodos y Vientos` crea automáticamente todos los biomas, nodos y patrones en `Assets/Data/`.'''

replacement = '''- **Rediseño Visual del Mapa (Iconos y Tooltip)**:
  - Los 19 nodos ya no son cajas de texto rectangulares amontonadas; ahora son pines circulares compactos de 48x48px con borde coloreado según el bioma y un símbolo/icono temático centrado (`⚓` Hub, `🌲` Bosque, `🌿` Bosque Denso, `🏙` Ciudad, `🏘` Pueblo, `⛺` Nómadas, `🏜` Desierto, `🌊` Océano, `🌾` Granja, `🎡` Parque, `⛪` Iglesia). Si los artistas asignan un sprite (`EffectiveIcon`), este sustituye automáticamente al símbolo.
  - Cada nodo muestra una chapa/badge en la esquina inferior derecha con las cargas de botín restantes.
  - Al posar el ratón sobre cualquier nodo (`PointerEnterEvent`), aparece un **tooltip flotante enriquecido** (`map-tooltip`) con icono, nombre del nodo, bioma en mayúsculas, descripción narrativa completa, botín disponible (+comida, +materiales y turnos de expedición) y estado de navegación (turnos estimados y favorabilidad del viento).
- **Setup y Herramientas**:
  - Menú: `Shifting Winds → Setup de Nodos y Vientos` crea automáticamente todos los biomas, nodos y patrones en `Assets/Data/`.'''

if target in text:
    text = text.replace(target, replacement, 1)
    print("CLAUDE.md updated!")
else:
    print("Target not found in CLAUDE.md")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)
