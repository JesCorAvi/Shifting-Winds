path = 'CLAUDE.md'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# Update Section 4.3 Localization
old_loc = '''### 4.3 Localización

- Inglés por defecto, español como segundo idioma.
- Tabla centralizada en `LocalizationDatabase` (`Assets/Data/Localization.asset`), con claves `ui.*`, `room.*`, `stat.*`, `trait.*`, `event.*`, `log.*`.
- Cambio de idioma en caliente desde la barra superior (`debug-language`); actualiza todos los textos estáticos e instancias dinámicas vía `Localization.LanguageChanged`.'''

new_loc = '''### 4.3 Localización (Bilingüe Completo EN / ES)

- **100% Bilingüe**: Todo el juego cuenta con soporte simultáneo en inglés y español.
- **Biomas, Nodos y Vientos Traducidos**:
  - Los 10 biomas + Hub (`biome.*.name`, `biome.*.desc`).
  - Los 19 nodos del mapa (`map.node.*.name`, `map.node.*.desc`).
  - Los 4 patrones de viento con sus nombres y subtítulos épicos (`wind.pattern.*.name`, `wind.pattern.*.subtitle`).
  - Todos los textos de navegación, tooltips, estados de fondeo, aterrizaje, vuelo y expedición.
- **Cambio de idioma en caliente**: Con el botón de idioma en la cabecera (F1 / debug-language), el juego alterna al instante entre inglés y español y re-renderiza toda la interfaz, mapa y tooltips sin necesidad de reiniciar.'''

if old_loc in text:
    text = text.replace(old_loc, new_loc, 1)
    print("Localization section updated in CLAUDE.md!")

# Update Section 7 Editor
old_editor = '''### Editor

- `Assets/Editor/CrewSpriteImportSettings.cs`: Scripted Importer o procesador automático para configurar sprites de tripulantes con pixel art limpio, pivote centrado y resolución adecuada.
- `Assets/Editor/GameViewScaleFixer.cs`: Corrige el texto borroso forzando la escala de la ventana Game a 1x en Play Mode.
- `Assets/Editor/LogicSmokeTests.cs`: Pruebas de integración de lógica sin UI (11 pruebas automatizadas).
- `Assets/Editor/Phase1Setup.cs`: Script de configuración que crea todos los assets de datos (Biomas, Nodos, Vientos, Layout, DB) y prepara la escena.'''

new_editor = '''### Editor

- `Assets/Editor/MapVisualEditorWindow.cs`: **Suite Visual Interactiva (Flagship)** accesible vía `Shifting Winds → Editor Visual de Nodos y Vientos` (Ctrl+Shift+W):
  - **Canvas 2D Interactivo**: Muestra la cuadrícula táctica de 820×500 con los 19 nodos y sus corrientes de viento en tiempo real. Permite **hacer clic y arrastrar (Drag & Drop)** cualquier nodo para cambiar su distribución visualmente.
  - **Inspector Lateral de Nodo**: Edición inmediata de nombre, bioma, posición X/Y (con sliders y campos numéricos), botín extra, cargas, turnos de expedición y slots de arte de artistas.
  - **Diseñador de Vientos**: Creación y edición visual de patrones de viento, ángulo de brisa con brújula y gestión de conexiones direccionales (`[A] ──> [B]`) con favorabilidad e inversión de sentido.
  - **Paleta de Biomas**: Configuración de los 10 biomas + Hub con slots de drag-and-drop para arte (`backgroundSky`, `groundLandscape`, `mapPinIcon`), colores ambientales y peligrosidad.
  - **Balance y Economía**: Sliders visuales para recursos iniciales, tasas de consumo, desgaste de casco y dificultad progresiva.
  - **Traducciones en Vivo**: Tabla con buscador para ver y editar textos en inglés y español en tiempo real con guardado directo en `Localization.asset`.
- `Assets/Editor/Phase1Setup.cs`: Script de configuración consolidado bajo `Shifting Winds → Resetear o Regenerar Prototipo` (se eliminaron los 3 menús duplicados anteriores).
- `Assets/Editor/LogicSmokeTests.cs`: Pruebas de integración de lógica sin UI ejecutables vía `Shifting Winds → Validar lógica (smoke tests)`.
- `Assets/Editor/GameViewScaleFixer.cs`: Corrige el texto borroso forzando la escala de la ventana Game a 1x en Play Mode.
- `Assets/Editor/CrewSpriteImportSettings.cs`: Procesador automático de importación de sprites de tripulantes.'''

if old_editor in text:
    text = text.replace(old_editor, new_editor, 1)
    print("Editor section updated in CLAUDE.md!")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print("CLAUDE.md updated!")
