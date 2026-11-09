with open('CLAUDE.md', 'r', encoding='utf-8') as f:
    text = f.read()

target = "## 3. Decisiones de diseño cerradas"

new_section = """## 2.1 Editor de Personajes (Estilo Kenshi / Arte Modular)

Implementado en Noviembre 2026:
- **Flujo al estilo Kenshi**:
  - Al iniciar una nueva partida o al unirse/reclutar un nuevo tripulante, el juego abre una ventana modal preguntando: *"¿Deseas personalizar a este tripulante, su nombre y apariencia?"*.
  - Opciones: `[ 🎨 Personalizar ]` (abre el editor completo) o `[ ⏩ Mantener Aspecto ]` (conserva el aspecto generado).
  - Los tripulantes iniciales se encolan automáticamente para que el jugador pueda personalizar a toda su tripulación uno a uno al comenzar.
  - Además, en el **Carnet del tripulante** existe siempre un botón `[ 🎨 Personalizar ]` para modificar a cualquier superviviente en cualquier momento.
- **Capas modulares de personalización**:
  - **Identidad**: Nombre y apellido editables en tiempo real con botón de generación aleatoria (🎲).
  - **Fisionomía**: Tipo de cuerpo (Estándar, Delgado, Atlético, Robusto) y paleta de tonos de piel seleccionables.
  - **Cabello y Barba**: 10 estilos de peinado, paleta de colores de tinte, y 6 estilos de barba / vello facial.
  - **Detalles Faciales (Kenshi)**: Cicatrices en ojo/cruz, parches de cuero, gafas de aviador en la frente, pintura de guerra y máscaras de polvo.
  - **Atuendos y Vestimenta**: Túnica de piloto, mono de mecánico, ropas nómadas, capote de marinero, armadura de chatarra; con selectores de color primario y secundario.
- **Preparado para Arte Real (Artistas 2D)**:
  - Sistema centralizado en `CharacterCustomizationLibrary` (`Assets/Data/CharacterCustomizationLibrary.asset`).
  - Cada elemento tiene slots de Unity para `portraitSprite` (128x128) y `fullBodySprite` (48x64).
  - Si un slot está vacío, el motor genera gráficos procedurales vectoriales/pixel-art estilizados en tiempo real. En cuanto el artista arrastra un sprite dibujado a mano, el sistema lo sustituye y mezcla automáticamente.
  - En la suite visual del editor (`Shifting Winds → Editor Visual de Nodos y Vientos` o `Ctrl+Shift+W`), la **Pestaña 6: 👤 Personajes y Arte Modular** permite a los artistas añadir estilos, cambiar sprites y probar la aleatorización con previsualización en vivo sin programar.

""" + target

if "## 2.1 Editor de Personajes" not in text:
    text = text.replace(target, new_section, 1)

with open('CLAUDE.md', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated CLAUDE.md")
