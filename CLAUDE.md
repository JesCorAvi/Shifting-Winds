# Shifting Winds — Documentación del proyecto

> Documento de traspaso para futuras sesiones de Claude o para cualquier persona que retome el repositorio.
> Última actualización: **2026-11-07**.
> Proyecto: `C:\Users\jesus\Documents\GitHub\Prueba juego\BarcoJuego` (repositorio `BarcoJuego`).

## 1. Premisa

Juego 2D de gestión de tripulación a bordo de un dirigible en un mundo post-apocalíptico. La superficie es inhabitable, así que los supervivientes viven en la nave. Hay que gestionar necesidades, asignar tripulantes a salas, construir/reparar, viajar por corrientes de viento y bajar a saquear nodos.

Referencias de diseño:
- `concepto.md`
- `gdd.pdf` (tablero visual; contiene ficha SHIFT, mapa, salas, rasgos y eventos).
- Inspiraciones: RimWorld, Fallout Shelter y 60 Seconds.

## 2. Stack

- **Unity 6000.3.8f1** (Unity 6.3 LTS).
- **URP 2D** (`com.unity.render-pipelines.universal` 17.3.0).
- **Input System nuevo** (`com.unity.inputsystem` 1.18.0).
- **UI Toolkit runtime** para todas las interfaces: UXML + USS.
- La UI antigua uGUI/TMP se eliminó; `com.unity.ugui` sigue instalado porque `CameraController` usa `EventSystem`, pero no se usa para construir la interfaz.
- Escenas:
  - `Assets/Scenes/Prototype.unity` — escena principal actual.
  - `Assets/Scenes/SampleScene.unity` — escena original conservada.

## 3. Decisiones de diseño cerradas

- **Bucle completo**: barco → eventos → mapa de vientos → viaje → aterrizaje/saqueo → vuelta → construir/reparar.
- **Turnos manuales**: no tiempo real. Botón “AVANZAR TURNO”.
- **Alcance compacto**:
  - 5 fichas de tripulante; se empieza con 3 y se puede reclutar hasta 5.
  - 5 tipos de sala: Timón/Helm, Camarotes/Bunks, Cocina/Kitchen, Taller/Workshop, Recreación/Rec Room.
  - 2 recursos globales: Comida y Material. “Personas” = número de tripulantes; tope por camas.
  - 3 necesidades por personaje: Hambre, Energía y Ánimo. Salud y Trauma son stats.
  - 8 eventos para el prototipo (pendientes de implementar).
  - 6 nodos de mapa (pendientes de implementar).
- **Run infinita**: no hay nodo final por ahora. Se pierde si muere toda la tripulación o la integridad del casco llega a 0. La dificultad progresiva queda para la fase final.
- **Materiales**: se obtienen saqueando/eventos; no se producen a bordo. Se gastan en construir salas y reparar el casco.
- **Taller**: solo repara. Los tripulantes asignados reparan integridad por turno; también existe reparación instantánea gastando Materiales (5M → +10 integridad).
- **Construcción instantánea** al pagar Materiales.
- **Distribución inicial**: 4 salas construidas (Timón, Camarotes 3 camas, Cocina, Taller) + 4 huecos vacíos.
- **Viaje**: el jugador elige una ruta entre las corrientes activas; la ruta se compromete al salir. Duración prevista: 2–4 turnos. Las corrientes cambian cada 3 turnos.
- **Saqueo**: al llegar, la nave aterriza. Se eligen 1–3 tripulantes para bajar y el saqueo se resuelve con eventos en el mismo turno. Mientras saquean, el barco queda expuesto a eventos de peligro. Pueden aparecer reclutas.
- **Eventos**: el jugador elige una opción; el rasgo del implicado modifica/decide el desenlace. Si no hay rasgo aplicable, hay un desenlace por defecto.
- **Idioma**: el juego debe estar en **inglés**. El sistema ya soporta inglés y español; inglés es el idioma por defecto.
- **Estadísticas**: se muestran en columna vertical formando **SHIFT**:
  - **S**trength
  - **H**ealth
  - **I**ntelligence
  - **F**aith
  - **T**rauma
- **Trabajadores**: deben verse moviéndose por la nave con su sprite, no solo como tarjetas/carnets.
- **Arte**: todo placeholder y sustituible desde el Inspector; no debe haber texto horneado en los sprites. La UI de referencia debe ser UXML/USS.

## 4. Estado actual implementado

### 4.1 Núcleo de simulación (Fase 1)

- `GameState`: turno, comida, material, integridad, tripulación, 8 salas, fin de partida.
- `CrewMember`: salud, hambre, energía, ánimo, trauma, stats S/I/F, asignación, eficiencia.
- `RoomState`: sala construida/vacía, trabajadores, capacidad, numeración romana de duplicados.
- `GameConfig`: todos los valores de balance iniciales.
- `GameController`: selección, asignación, desasignación, descanso, construcción, reparación, avance de turno, reinicio y debug.
- Sistemas:
  - `TurnResolver`: orden de resolución del turno.
  - `RoomSystem`: producción de comida de la Cocina.
  - `NeedsSystem`: raciones, hambre, energía, ánimo, salud.
  - `IntegritySystem`: desgaste del casco, reparación pasiva del Taller y efecto del piloto del Timón.
- Datos y balance:
  - Empiezas con 3 tripulantes, 10 comida, 30 material, 100 integridad, 3 camas.
  - Raciones: 1 comida por tripulante/turno.
  - Cocina: produce comida según Fuerza y eficiencia.
  - Taller: repara integridad según Fuerza, eficiencia y rasgo Manitas.
  - Timón: un piloto reduce el desgaste del casco.
  - Camarotes: descanso y tope de camas.
  - Recreación: ánimo.
  - Rasgos con efecto ya en Fase 1: Manitas, Gymrat, Optimista, Pesimista. El resto está preparado para eventos/relaciones.
- Construcción: 4 salas construibles en el menú actual (Camarotes extra +2 camas, Cocina, Taller, Recreación). El menú de UI crea 4 filas; si se añaden más tipos de sala habrá que ampliar la UI.
- Fin de partida: tripulación muerta o integridad 0. Pantalla de fin y reinicio.

### 4.2 UI Toolkit

- `Assets/UI/Phase1.uxml`: HUD, barco, barra inferior y modales.
- `Assets/UI/RoomSlot.uxml`, `CrewCard.uxml`, `CrewToken.uxml`, `BuildRow.uxml`: plantillas.
- `Assets/UI/Phase1.uss`: paleta, layout y estilos.
- `Assets/UI/Phase1Theme.tss`: tema por defecto de UI Toolkit.
- `Assets/UI/Phase1PanelSettings.asset`: PanelSettings a 1920×1080 con escalado por pantalla.
- `Assets/Scripts/UI/Phase1UIController.cs`: enlaza el estado con la UI, crea los elementos dinámicos, gestiona clics, arrastre, modales, carnet, debug y cambio de idioma.
- `Assets/Scripts/UI/GameBootstrap.cs`: inicializa localización, GameController y UI; oculta el render del mundo (cámara/sky/hull de escena) porque el barco se dibuja en la UI.
- Escena: `UIRoot` (hijo de `GameRoot`) con `UIDocument` + `Phase1UIController`.
- La nave de la UI mide 1500×750; los paneles de sala 260×130; las fichas de trabajador 64×112. Las posiciones salen de `ShipLayout`.
- El barco usa la imagen limpia de `FlyingShip.png`; el cielo usa `SkyBackground.png` desde `GameDatabase`.

### 4.3 Localización

- `Assets/Scripts/Localization/Localization.cs`: tabla integrada inglés/español y API `Localization.T(key, args)`.
- `Assets/Scripts/Localization/LocalizationDatabase.cs`: asset opcional para editar traducciones desde el Inspector.
- `Localization.CurrentLanguage` empieza en **English**.
- El botón de debug `LANGUAGE: ENGLISH` alterna a español.
- Todos los textos visibles de UI, salas, rasgos, logs, construcción, debug y fin de partida pasan por claves de localización.
- La tabla integrada cubre todas las claves usadas actualmente. El asset `Assets/Data/Localization.asset` se crea/asigna ejecutando el setup.
- Si el asset no existe, el juego funciona igual con la tabla integrada en inglés por defecto.

### 4.4 Stats SHIFT

- Tarjetas inferiores y carnet muestran las stats en vertical:
  - `S` + valor
  - `H` + valor
  - `I` + valor
  - `F` + valor
  - `T` + valor
- El carnet muestra además el nombre completo (`trength`, `ealth`, `ntelligence`, `aith`, `rauma`), la letra grande y el número a la derecha, como en el GDD.
- La tarjeta compacta muestra la inicial y el valor; el carnet es la vista detallada.

### 4.5 Trabajadores con sprite y movimiento

- `CrewDefinition.characterSprite`: sprite de cuerpo completo sustituible.
- Sprites placeholder generados en `Assets/Resources/Crew/`:
  - `Elena.png`, `Marco.png`, `Nadia.png`, `Tomas.png`, `Lucia.png`.
- Los sprites se importan como Sprite con filtro Point, sin compresión y sin mipmaps:
  - `Assets/Editor/CrewSpriteImportSettings.cs`.
- El token de trabajador es una ficha visual con su sprite y nombre. Se mueve:
  - Pasea por la cubierta cuando está libre.
  - Camina hasta la sala asignada.
  - Se puede arrastrar a una sala.
  - Al hacer clic abre el carnet.
- Movimiento gestionado por `Phase1UIController.AnimateTokens`, programado cada 50 ms con el scheduler de UI Toolkit.
- Si `characterSprite` está vacío, el token intenta cargar `Resources/Crew/<nombre-del-asset-del-tripulante>`; si tampoco existe, usa el retrato o un color placeholder.

### 4.6 Corrección del texto borroso

El texto borroso no era de UI Toolkit: el **Game View Scale** estaba en 1.5x, por lo que el render se ampliaba.

- `Assets/Editor/GameViewScaleFixer.cs` fija la escala del Game View a 1x al cargar/compilar el editor.
- Menú manual: **Shifting Winds → Arreglar escala del Game View (1x)**.
- Detalle técnico importante:
  - `UnityEditor.GameView` está en **`UnityEditor.CoreModule`**, no en `UnityEditor.dll`.
  - La escala real está en `GameView.m_ZoomArea.m_Scale` (un `Vector2`) y en `m_defaultScale` (float).
  - El corrector fija ambos a 1.
- Es una utilidad solo de editor; no afecta a builds.

### 4.7 Limpieza realizada

- Eliminada la UI uGUI antigua (`HudView`, `UIFactory`, `ShipView`, `RoomPanelView`, `CrewCardView`, `CrewTokenView`, `RoomSlotMarker`).
- Eliminados `UITheme`, sus referencias y los assets importados de TextMeshPro, que ya no se usan.
- El `FlyingShip.png` original está respaldado como `Assets/Sprites/FlyingShip_Original.png`; el `FlyingShip.png` actual está limpio de rótulos/paneles horneados.
- La UI usa la versión limpia del casco a través de `GameDatabase.shipHullSprite`.

## 5. Verificación y estado de pruebas

- **Compilación runtime**: verificada con Roslyn de Unity (`Editor/Data/NetCoreRuntime/dotnet.exe` + `Editor/Data/DotNetSdkRoslyn/csc.dll`) sobre todos los scripts de `Assets/Scripts`.
- **Compilación editor**: verificada con el mismo método sobre `Assets/Editor`.
- **Nombres UXML**: comprobado que todos los `Q<...>("nombre")` del controlador existen en los UXML/templates.
- **Claves de localización**: comprobado que todas las claves usadas existen en la tabla integrada.
- **Unity**: la última compilación autocompletada por Unity fue el 2026-11-07 a las 14:49; importó correctamente `Phase1.uxml`, `Phase1.uss` y los sprites de `Assets/Resources/Crew/`.
- **Prueba visual en Play Mode**:
  - La base UI Toolkit anterior se probó en Play: clic en token, carnet, arrastre a Cocina, construcción de Camarotes extra, avance de turno, debug y reinicio.
  - La última iteración (inglés/localización + SHIFT + trabajadores en movimiento + nuevo corrector de escala) **está compilada pero pendiente de una prueba visual final en Play Mode**. No se pudo hacer porque el editor estaba en segundo plano y no se quiso robar el foco de otra ventana.
  - Al retomar: abrir `Prototype.unity`, comprobar que el Game View marca `1x`, poner 16:9 y pulsar Play.

## 6. Cómo abrir y probar

1. Abrir el proyecto con Unity **6000.3.8f1**.
2. Abrir `Assets/Scenes/Prototype.unity`.
3. Game View: **16:9** y **Scale 1x**. Si no está a 1x:
   - Dejar que Unity compile `GameViewScaleFixer.cs`.
   - O ejecutar **Shifting Winds → Arreglar escala del Game View (1x)**.
4. Pulsar **Play**.
5. Flujo de prueba:
   - La UI debe estar en **inglés**.
   - Los trabajadores deben moverse por la cubierta con su sprite.
   - Clic en un trabajador → abre el carnet con stats SHIFT.
   - Arrastrar un trabajador a Cocina/Taller/Camarotes → se asigna y camina hasta la sala.
   - Clic en un hueco vacío o su botón BUILD → menú de construcción.
   - Taller → botón REPAIR · 5M.
   - ADVANCE TURN → producción/consumo/necesidades/casco.
   - DEBUG (F1) → recursos, daño/reparación, reclutar, curar, matar, forzar derrota y cambio de idioma.
   - CERRAR/ESC para cerrar modales.
6. Si hace falta preparar/actualizar assets:
   - Parar Play Mode.
   - Ejecutar **Shifting Winds → Setup Fase 1**.
   - El setup es idempotente: crea assets que falten, asigna referencias y actualiza la escena. No sobrescribe valores existentes de salas/tripulantes/eventos, salvo campos nuevos vacíos.
   - Crea/asigna `Assets/Data/Localization.asset` y los `characterSprite` de los tripulantes.

## 7. Arquitectura y archivos clave

### Datos (ScriptableObjects)

- `Assets/Data/GameConfig.asset` — balance y valores iniciales.
- `Assets/Data/GameDatabase.asset` — configuración, layout, localización, salas iniciales/construibles, tripulación, rasgos, sprites de casco/cielo.
- `Assets/Data/ShipLayout.asset` — posiciones de las 8 salas, posiciones de fichas, tamaño del canvas/ship/room/token.
- `Assets/Data/Rooms/*.asset` — definiciones de salas.
  - `Helm_Start`, `Beds_Start` (3 camas), `Kitchen_Start`, `Workshop_Start`: salas iniciales.
  - `Beds_Extra` (+2 camas), `Kitchen`, `Workshop`, `Recreation`: construibles.
- `Assets/Data/Crew/*.asset` — 5 fichas: Elena, Marco, Nadia, Tomás, Lucía.
- `Assets/Data/Traits/*.asset` — 8 rasgos.
- `Assets/Data/Localization.asset` — se crea con el setup; opcional.

### Core

- `Assets/Scripts/Core/GameController.cs`
- `Assets/Scripts/Core/GameState.cs`
- `Assets/Scripts/Core/CrewMember.cs`
- `Assets/Scripts/Core/RoomState.cs`

### Sistemas

- `Assets/Scripts/Systems/TurnResolver.cs`
- `Assets/Scripts/Systems/RoomSystem.cs`
- `Assets/Scripts/Systems/NeedsSystem.cs`
- `Assets/Scripts/Systems/IntegritySystem.cs`

### Localización

- `Assets/Scripts/Localization/Localization.cs`
- `Assets/Scripts/Localization/LocalizationDatabase.cs`

### UI

- `Assets/Scripts/UI/GameBootstrap.cs`
- `Assets/Scripts/UI/Phase1UIController.cs`
- `Assets/UI/Phase1.uxml`
- `Assets/UI/Phase1.uss`
- `Assets/UI/RoomSlot.uxml`
- `Assets/UI/CrewCard.uxml`
- `Assets/UI/CrewToken.uxml`
- `Assets/UI/BuildRow.uxml`
- `Assets/UI/Phase1Theme.tss`
- `Assets/UI/Phase1PanelSettings.asset`

### Editor

- `Assets/Editor/Phase1Setup.cs`
- `Assets/Editor/CrewSpriteImportSettings.cs`
- `Assets/Editor/GameViewScaleFixer.cs`

### Arte placeholder

- `Assets/Sprites/FlyingShip.png` — casco limpio.
- `Assets/Sprites/FlyingShip_Original.png` — respaldo original.
- `Assets/Sprites/SkyBackground.png` — cielo.
- `Assets/Resources/Crew/*.png` — sprites de cuerpo completo de tripulantes.

## 8. Dónde sustituir arte/contenido

- **UI (layout, colores, tamaños, fuentes):** `Assets/UI/Phase1.uss` y `*.uxml`.
- **Salas:** `RoomDefinition` en `Assets/Data/Rooms/*.asset`:
  - `backgroundSprite`, `iconSprite`, `placeholderColor`, `workSlots`, `bedCapacity`, `buildCost`.
- **Tripulantes:** `CrewDefinition` en `Assets/Data/Crew/*.asset`:
  - `portrait`, `characterSprite`, `placeholderColor`, stats, `traits`.
- **Casco y cielo:** `GameDatabase.shipHullSprite` / `skySprite`.
  - Importante: la UI usa el sprite del `GameDatabase`, no el `SpriteRenderer` de la escena; el render del mundo está oculto en Play.
- **Posiciones del barco y fichas:** `ShipLayout.asset`.
  - Si los campos nuevos de UI no aparecen en el Inspector, ejecutar el setup una vez para serializarlos.
- **Textos:** `Localization.asset` (si existe) o `Localization.GetDefaultEntries()` en código.
- **Balance:** `GameConfig.asset`.

## 9. Limitaciones / gotchas conocidos

- La tabla de localización actual tiene **inglés y español**. Para añadir otro idioma hay que ampliar `GameLanguage`, `LocalizationEntry` y la tabla.
- Los logs ya emitidos no se retraducen al cambiar de idioma; los nuevos sí.
- El menú de construcción crea **4 filas** (`BuildRoomCount = 4`). Añadir más salas construibles requiere ampliar la UI.
- El HUD y las fichas asumen **8 salas** (`RoomCount = 8`) y **5 tripulantes** (`CrewCardCount = 5`). Si se amplía, actualizar constantes y UXML/plantillas.
- Los trabajadores en movimiento pueden solaparse con el texto del panel de su sala. Ajustar el offset objetivo en `AnimateTokens` o el tamaño de token si molesta.
- La escena oculta la cámara/sky/hull del mundo en runtime; el barco es UI. No buscar los paneles en world space.
- `GameViewScaleFixer` solo actúa en el editor. En builds, la escala del Game View no existe; si una build se ve borrosa, habría que revisar PanelSettings/fuente.
- El setup puede guardar la escena y reasignar referencias; ejecutarlo con Play Mode detenido.
- No hay guardado, audio, arte final, mapa ni eventos todavía.
- No se ha hecho commit desde esta sesión; el working tree contiene todos los cambios.

## 10. Roadmap acordado

### Fase 2 — Personas y eventos
- Rasgos y afinidad simples (2 rasgos por tripulante; compartir sala modifica afinidad).
- 8 eventos con opciones, requisitos y desenlaces por rasgo + fallback.
- Modal de evento, ficha de tripulante y panel de relaciones.
- Efectos en moral, producción y decisiones.

### Fase 3 — Vientos, viajes y saqueo
- Mapa de 6 nodos.
- Corrientes activas que cambian cada 3 turnos.
- Viajes de 2–4 turnos; ruta comprometida.
- Aterrizaje, selección de 1–3 saqueadores.
- Eventos de saqueo y eventos de peligro en el barco mientras está en tierra.
- Botín, heridos, reclutas, agotamiento/replenitud de nodos.

### Fase 4 — Run completa y pulido
- Curva de dificultad infinita.
- Balance de recursos/necesidades.
- Pantalla de fin/reinicio pulida.
- Onboarding, limpieza de placeholders y tests de lógica.
- Eventual guardado/audio/arte final fuera del prototipo.

## 11. Instrucciones para futuras sesiones de Claude

1. Leer este `CLAUDE.md`, `concepto.md` y las anotaciones de `gdd.pdf` antes de tocar diseño.
2. La UI es **UI Toolkit con UXML/USS**, no uGUI/TMP. No reintroducir la UI antigua.
3. Todo texto de UI debe pasar por `Localization.T`; inglés por defecto.
4. Antes de editar UXML, revisar los `Q<...>("nombre")` de `Phase1UIController` para mantener los nombres.
5. Los datos de juego van en ScriptableObjects; la lógica de UI en `Phase1UIController`.
6. Si se usa Unity MCP, comprobar primero que el editor está conectado y fuera de Play Mode para ejecutar el setup. Si MCP no está disponible, se puede validar compilación con el Roslyn de Unity:
   - `Editor/Data/NetCoreRuntime/dotnet.exe`
   - `Editor/Data/DotNetSdkRoslyn/csc.dll`
   - `.rsp` generados en `Temp/CompileCheck/` (si no existen, regenerarlos a partir de los `.csproj`).
7. El log de Unity está en `%LOCALAPPDATA%\Unity\Editor\Editor.log`.
8. Para el desenfoque, comprobar siempre el Scale del Game View antes de tocar la fuente/UI.
9. No hacer commits ni pushes salvo que el usuario lo pida.
10. Mantener el arte placeholder y las referencias serializadas para que el usuario pueda sustituirlo desde el Inspector.
