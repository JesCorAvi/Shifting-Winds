using System.Collections.Generic;

namespace ShiftingWinds
{
    public static partial class Localization
    {
        private static void AddDefaultTutorialEntries(List<LocalizationEntry> list)
        {
            // Modal Inicial de Bienvenida (Welcome Prompt)
            list.Add(E("tutorial.welcome.title", "FLIGHT TRAINING", "ENTRENAMIENTO DE VUELO"));
            list.Add(E("tutorial.welcome.subtitle", "Welcome aboard the Wandering Zephyr!", "¡Bienvenido a bordo del Céfiro Errante!"));
            list.Add(E("tutorial.welcome.desc",
                "Would you like an interactive guided tour across the ship systems (vital resources, circadian clock, crew autonomy, room bays, and sky map)?",
                "¿Deseas realizar un recorrido interactivo guiado por los sistemas del dirigible (recursos vitales, reloj circadiano, autonomía de tripulantes, bahías de salas y mapa celeste)?"));
            list.Add(E("tutorial.welcome.start", "START FLIGHT TRAINING", "INICIAR ENTRENAMIENTO"));
            list.Add(E("tutorial.welcome.skip", "SKIP & SAIL FREELY", "SALTAR Y SURCAR LIBREMENTE"));

            // Elementos comunes del Panel Guía
            list.Add(E("tutorial.step_badge", "STEP {0}/7", "PASO {0}/7"));
            list.Add(E("tutorial.btn.next", "Next ❯", "Siguiente ❯"));
            list.Add(E("tutorial.btn.finish", "Ready to Fly! ❯", "¡Listo para Volar! ❯"));
            list.Add(E("tutorial.btn.skip", "Skip Tutorial", "Saltar Tutorial"));
            list.Add(E("tutorial.objective_label", "Objective:", "Objetivo:"));
            list.Add(E("tutorial.completed.toast", "Flight training completed! Good luck in the skies.", "¡Entrenamiento completado! Buena suerte en los cielos."));

            // Paso 1/7: TopBar & Circadian Clock
            list.Add(E("tutorial.topbar.title", "Vital Resources & Circadian Clock", "Recursos Vitales y Reloj Circadiano"));
            list.Add(E("tutorial.topbar.desc",
                "The top-left bar tracks Food, Materials, Crew, Morale, and Hull Integrity (hover any icon for details). Storage rooms expand Food and Materials caps. On the bottom-right, the 24-hour clock cycles through Dawn, Day, Dusk, and Night with Pause (Space), 1x, and 2x speeds.",
                "La barra superior izquierda muestra Comida, Materiales, Tripulación, Moral e Integridad del casco (pasa el ratón para ver detalles). Las salas de Almacenamiento amplían los topes. Abajo a la derecha, el reloj de 24h avanza por Amanecer, Día, Ocaso y Noche con Pausa (Espacio), 1x y 2x."));
            list.Add(E("tutorial.topbar.obj",
                "Click a simulation speed (1x, 2x) or press Space to toggle pause.",
                "Haz clic en una velocidad (1x, 2x) o pulsa Espacio para alternar la pausa."));

            // Paso 2/7: Camera & Views
            list.Add(E("tutorial.camera.title", "Camera Controls & Airship Views", "Control de Cámara y Visión de la Nave"));
            list.Add(E("tutorial.camera.desc",
                "Drag the mouse or use arrow keys to pan. Scroll the wheel (or press X) to zoom smoothly between the exterior deck overview (Helm, Mast, Crow's Nest) and the 8 interior bays.",
                "Arrastra el ratón o usa las flechas para mover la vista. Usa la rueda (o pulsa X) para hacer zoom suavemente entre la cubierta exterior (Timón, Mástil, Vigía) y las 8 bahías interiores."));
            list.Add(E("tutorial.camera.obj",
                "Scroll the mouse wheel to zoom or drag to pan the camera.",
                "Usa la rueda del ratón para hacer zoom o arrastra para mover la cámara."));

            // Paso 3/7: Crew & SHIFT Stats
            list.Add(E("tutorial.crew.title", "Crew Needs & S-H-I-F-T Attributes", "Necesidades y Atributos S-H-I-F-T"));
            list.Add(E("tutorial.crew.desc",
                "Each crew member has Hunger, Energy, Morale, personality traits, and SHIFT stats: Strength (Gym), Health, Intelligence (Library), Faith, and Trauma. Low Faith causes disobedience; high Trauma causes breakdowns—use the Counselor to heal them or the Brig to confine brawlers.",
                "Cada tripulante tiene Hambre, Energía, Moral, rasgos y atributos SHIFT: Fuerza (Gimnasio), Salud, Inteligencia (Biblioteca), Fe y Trauma. Fe baja provoca desobediencia; Trauma alto provoca colapsos: usa el Orientador para rehabilitarlos o la Cárcel para aislar peleas."));
            list.Add(E("tutorial.crew.obj",
                "Click any crew token on deck or open the Crew Carnet inspector.",
                "Haz clic en un tripulante en cubierta o abre el Carnet de tripulación."));

            // Paso 4/7: Autonomous Job Queue
            list.Add(E("tutorial.jobs.title", "Autonomous Priority Queue", "Cola Autónoma de Prioridades"));
            list.Add(E("tutorial.jobs.desc",
                "Crew act autonomously using their ordered Priority Queue (drag & drop or arrows) to staff built rooms. When hungry (<25%), they pause to eat in the Kitchen; when exhausted or at night, they sleep in Bunks. Friends in the same room boost morale and work faster!",
                "Los tripulantes actúan de forma autónoma según su Cola de Prioridades (arrastrar o flechas) para cubrir salas construidas. Si tienen hambre (<25%), comen en la Cocina; si se agotan o es de noche, duermen en Camas. ¡Los amigos en la misma sala suben la moral y rinden más!"));
            list.Add(E("tutorial.jobs.obj",
                "Select a crew member and assign or reorder tasks in their Priorities panel.",
                "Selecciona un tripulante y asigna o reordena tareas en su panel de Prioridades."));

            // Paso 5/7: Rooms & Breakdowns
            list.Add(E("tutorial.rooms.title", "10 Rooms, Deck Stations & Breakdowns", "10 Salas, Estaciones y Averías"));
            list.Add(E("tutorial.rooms.desc",
                "Build up to 8 interior bays across 10 room types: Bunks, Kitchen (harpoon fishing), Workshop (hull & breakdown repairs), Recreation, Storage, Library, Gym, Brig, Cartographer, and Counselor. Broken rooms stop working and damage the hull until Workshop crew repair them.",
                "Construye en las 8 bahías entre 10 tipos de sala: Camas, Cocina (pesca de arpón), Taller (repara casco y averías), Recreación, Almacenamiento, Biblioteca, Gimnasio, Cárcel, Cartógrafo y Orientador. Las salas averiadas se detienen y dañan el casco hasta que el Taller las repare."));
            list.Add(E("tutorial.rooms.obj",
                "Click an interior room bay or deck station to inspect or build.",
                "Haz clic en una bahía interior o estación de cubierta para inspeccionar o construir."));

            // Paso 6/7: Map & Winds
            list.Add(E("tutorial.map.title", "Archipelago Map & Wind Currents", "Mapa de Archipiélago y Corrientes de Viento"));
            list.Add(E("tutorial.map.desc",
                "Open MAP & WINDS to chart real-time flights. Wind currents rotate periodically: tailwinds speed up travel, while headwinds slow you down and wear the hull. Assign a Cartographer to fly faster and forecast wind shifts, and crew the Mast & Helm!",
                "Abre MAPA Y VIENTOS para trazar rutas en tiempo real. Las corrientes rotan periódicamente: el viento a favor acelera el viaje y en contra lo frena y desgasta el casco. ¡Asigna un Cartógrafo para volar más rápido y predecir cambios de viento, y cubre el Mástil y el Timón!"));
            list.Add(E("tutorial.map.obj",
                "Click the Map & Winds button to open the nautical chart.",
                "Haz clic en el botón de Mapa y Vientos para abrir la carta náutica."));

            // Paso 7/7: Expeditions & Narrative Director
            list.Add(E("tutorial.expeditions.title", "Expeditions, Dilemmas & Pressure", "Expediciones, Dilemas y Presión"));
            list.Add(E("tutorial.expeditions.desc",
                "When landed at a node, send 1-3 crew on salvage expeditions (beware of airship assaults!). Narrative dilemmas test your crew's Faith and Trauma, while escalating Pressure increases hull wear over time. You can review everything anytime in HOW TO PLAY.",
                "Al aterrizar en un nodo, envía 1-3 tripulantes a saquear (¡cuidado con los asaltos al dirigible!). Los dilemas narrativos pondrán a prueba la Fe y el Trauma, y la Presión creciente aumentará el desgaste. Puedes consultar todo en CÓMO JUGAR cuando quieras."));
            list.Add(E("tutorial.expeditions.obj",
                "Training complete! Click Ready to Fly to begin your voyage across the skies.",
                "¡Entrenamiento completado! Pulsa ¡Listo para Volar! para comenzar tu travesía celeste."));

            // Ajustes y Menú de Pausa
            list.Add(E("tutorial.menu.restart", "Restart Flight Tutorial", "Reiniciar Tutorial Interactivo"));
            list.Add(E("tutorial.menu.restart_done", "Flight tutorial restarted!", "¡Tutorial interactivo reiniciado!"));
        }
    }
}
