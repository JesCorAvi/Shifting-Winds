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
                "The top HUD monitors Food, Materials, and Hull Integrity. Warehouse rooms expand storage caps. On the right, the 24-hour clock progresses through solar phases (Dawn, Day, Dusk, Night) with simulation speeds (0x Pause, 1x, 2x, 3x).",
                "En el HUD superior supervisas Comida, Materiales e Integridad del casco. Las salas de Almacén amplían los topes. A la derecha, el Reloj de 24 horas avanza por fases (Amanecer, Día, Ocaso, Noche) con velocidades de simulación (0x Pausa, 1x, 2x, 3x)."));
            list.Add(E("tutorial.topbar.obj",
                "Click a simulation speed (1x, 2x, 3x) or press Space to toggle pause.",
                "Haz clic en una velocidad (1x, 2x, 3x) o pulsa Espacio para alternar la pausa."));

            // Paso 2/7: Camera & Views
            list.Add(E("tutorial.camera.title", "Camera Controls & Airship Views", "Control de Cámara y Visión de la Nave"));
            list.Add(E("tutorial.camera.desc",
                "Drag the mouse or use arrow keys to pan. Use the scroll wheel to zoom in and out. Zooming transitions smoothly between the exterior deck overview and interior living bays.",
                "Arrastra el ratón o usa las flechas para mover la vista. Usa la rueda para hacer zoom. El zoom transiciona suavemente entre la panorámica exterior de cubierta y las bahías interiores."));
            list.Add(E("tutorial.camera.obj",
                "Scroll the mouse wheel to zoom or drag to pan the camera.",
                "Usa la rueda del ratón para hacer zoom o arrastra para mover la cámara."));

            // Paso 3/7: Crew & SHIFT Stats
            list.Add(E("tutorial.crew.title", "Crew Needs & S-H-I-F-T Attributes", "Necesidades de Tripulantes y Atributos S-H-I-F-T"));
            list.Add(E("tutorial.crew.desc",
                "Each sailor has biological needs (Hunger, Energy, Morale), unique personality traits, and SHIFT stats (Strength, Health, Intelligence, Faith, Trauma). Critical Faith or high Trauma leads to breakdown or disobedience.",
                "Cada tripulante tiene necesidades biológicas (Hambre, Energía, Moral), rasgos únicos y atributos SHIFT (Fuerza, Salud, Inteligencia, Fe y Trauma). La Fe crítica o el Trauma alto provocan colapsos o desobediencia."));
            list.Add(E("tutorial.crew.obj",
                "Click any crew token on deck or open the Crew Carnet inspector.",
                "Haz clic en un tripulante en cubierta o abre el Carnet de tripulación."));

            // Paso 4/7: Autonomous Job Queue
            list.Add(E("tutorial.jobs.title", "Autonomous Priority Queue", "Cola Autónoma de Prioridades"));
            list.Add(E("tutorial.jobs.desc",
                "Sailors act autonomously: they check their ordered JobPriorities queue and seek open stations. If hunger drops below 25%, they pause to eat in the Kitchen 🍲; if exhausted, they rest in Bunks 💤.",
                "Los tripulantes operan de forma autónoma: evalúan su cola ordenada de prioridades y buscan puestos libres. Si el hambre baja del 25%, van a comer a la Cocina 🍲; si se agotan, duermen en los Camarotes 💤."));
            list.Add(E("tutorial.jobs.obj",
                "Open the Priorities panel and assign or reorder tasks for your sailor.",
                "Abre el panel de Prioridades y asigna o reordena tareas para tu tripulante."));

            // Paso 5/7: Rooms & Breakdowns
            list.Add(E("tutorial.rooms.title", "Interior Bays, Stations & Breakdowns", "Bahías Interiores, Estaciones y Averías"));
            list.Add(E("tutorial.rooms.desc",
                "The airship holds 8 interior bays (10 constructible rooms: Kitchen, Workshop, Gym, Library, Brig, Counselor...) and 3 deck stations (Helm, Mast, Crow's Nest). Broken rooms halt work and drain hull integrity until Workshop workers repair them.",
                "El dirigible dispone de 8 bahías interiores (10 tipos de salas: Cocina, Taller, Gimnasio, Biblioteca, Cárcel, Orientador...) y 3 estaciones en cubierta (Timón, Mástil, Vigía). Las salas averiadas quedan inoperativas y dañan el casco hasta ser reparadas por operarios del Taller."));
            list.Add(E("tutorial.rooms.obj",
                "Click an interior room bay or deck station to inspect it.",
                "Haz clic en una bahía interior o estación de cubierta para examinarla."));

            // Paso 6/7: Map & Winds
            list.Add(E("tutorial.map.title", "Archipelago Map & Wind Currents", "Mapa de Archipiélago y Corrientes de Viento"));
            list.Add(E("tutorial.map.desc",
                "Open the nautical chart to plan flight routes. Wind currents rotate periodically: tailwinds accelerate travel, while headwinds slow you down and increase wear. Cartographers boost voyage speed!",
                "Abre la carta náutica para planificar rutas de vuelo. Las corrientes de viento rotan periódicamente: volar a favor acelera tu viaje; volar en contra te ralentiza y desgasta el casco. ¡Los Cartógrafos aumentan la velocidad de vuelo!"));
            list.Add(E("tutorial.map.obj",
                "Click the Map button to open the nautical chart.",
                "Haz clic en el botón del Mapa para abrir la carta náutica."));

            // Paso 7/7: Expeditions & Narrative Director
            list.Add(E("tutorial.expeditions.title", "Expeditions, Dilemmas & Mental Health", "Expediciones, Dilemas y Salud Mental"));
            list.Add(E("tutorial.expeditions.desc",
                "Landing at archipelago nodes allows sending looting expeditions (beware of airship assaults!). The asynchronous Narrative Director presents moral dilemmas affecting faith and trauma. The Counselor helps rehabilitate stressed crew members!",
                "Al aterrizar en nodos terrestres puedes enviar expediciones a saquear recursos (¡cuidado con los asaltos al dirigible!). El Director Narrativo asíncrono planteará dilemas morales que afectarán la fe y el trauma. ¡El Orientador te ayudará a rehabilitarlos!"));
            list.Add(E("tutorial.expeditions.obj",
                "Training complete! Click Finish to begin your voyage across the skies.",
                "¡Entrenamiento completado! Haz clic en Finalizar para comenzar tu travesía celeste."));

            // Ajustes y Menú de Pausa
            list.Add(E("tutorial.menu.restart", "Restart Flight Tutorial", "Reiniciar Tutorial Interactivo"));
            list.Add(E("tutorial.menu.restart_done", "Flight tutorial restarted!", "¡Tutorial interactivo reiniciado!"));
        }
    }
}
