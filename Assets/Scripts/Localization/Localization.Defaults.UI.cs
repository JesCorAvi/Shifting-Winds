using System.Collections.Generic;

namespace ShiftingWinds
{
    public static partial class Localization
    {
        private static void AddDefaultUIEntries(List<LocalizationEntry> list)
        {
            // Menú Principal (Start Screen)
            list.Add(E("menu.title", "SHIFTING WINDS", "SHIFTING WINDS"));
            list.Add(E("menu.subtitle", "EXPEDITION ACROSS THE SKIES", "EXPEDICIÓN EN LOS CIELOS"));
            list.Add(E("menu.new_game", "START EXPEDITION", "INICIAR PARTIDA"));
            list.Add(E("menu.new_game_sub", "Begin a new voyage across the skies", "Comienza una nueva travesía celeste"));
            list.Add(E("menu.continue", "LOAD EXPEDITION", "CARGAR PARTIDA"));
            list.Add(E("menu.settings", "SETTINGS", "AJUSTES"));
            list.Add(E("menu.settings_sub", "Language, audio and preferences", "Idioma, sonido y preferencias"));
            list.Add(E("menu.quit", "QUIT GAME", "SALIR"));
            list.Add(E("menu.quit_sub", "Close the game", "Cerrar el juego"));
            list.Add(E("menu.no_save", "NO SAVED GAME", "SIN PARTIDA GUARDADA"));
            list.Add(E("menu.save_info", "{0} • Turn {1} • {2} crew", "{0} • Turno {1} • {2} tripulantes"));
            list.Add(E("menu.version", "v0.9.4 Prototype • Antigravity Engine", "v0.9.4 Prototipo • Antigravity Engine"));
            list.Add(E("menu.tagline", "Sail the skies, guide your crew, and endure the shifting currents.", "Surca los cielos, guía a tu tripulación y sobrevive a las corrientes cambiantes."));
            list.Add(E("menu.quick_lang", "ES / EN", "ES / EN"));

            // Ajustes (Settings Modal)
            list.Add(E("settings.title", "SETTINGS", "AJUSTES"));
            list.Add(E("settings.language", "Language", "Idioma"));
            list.Add(E("settings.master_volume", "Master Volume", "Volumen Maestro"));
            list.Add(E("settings.music_volume", "Music Volume", "Volumen de Música"));
            list.Add(E("settings.sfx_volume", "Effects Volume", "Volumen de Efectos"));
            list.Add(E("settings.fullscreen", "Fullscreen Mode", "Pantalla Completa"));
            list.Add(E("settings.reset_tutorials", "Reset Tips & Tutorial", "Reiniciar Consejos de Ayuda"));
            list.Add(E("settings.reset_tutorials_done", "Tutorial hints reset!", "¡Consejos reiniciados!"));
            list.Add(E("settings.close", "BACK", "VOLVER"));

            // Pausa en Partida (In-Game Pause Modal)
            list.Add(E("pause.title", "EXPEDITION PAUSED", "EXPEDICIÓN EN PAUSA"));
            list.Add(E("pause.resume", "RESUME EXPEDITION", "CONTINUAR EXPEDICIÓN"));
            list.Add(E("pause.save", "SAVE EXPEDITION", "GUARDAR PARTIDA"));
            list.Add(E("pause.load", "LOAD EXPEDITION", "CARGAR PARTIDA"));
            list.Add(E("pause.settings", "SETTINGS", "AJUSTES"));
            list.Add(E("pause.main_menu", "RETURN TO MAIN MENU", "MENÚ PRINCIPAL"));
            list.Add(E("pause.quit", "QUIT TO DESKTOP", "SALIR AL ESCRITORIO"));
            list.Add(E("pause.saved_toast", "Expedition saved successfully!", "¡Partida guardada con éxito!"));
            list.Add(E("pause.loaded_toast", "Expedition loaded successfully!", "¡Partida cargada con éxito!"));
            list.Add(E("pause.return_confirm", "Any unsaved changes will be lost. Return to Main Menu?", "¿Volver al menú principal? Se perderá el progreso no guardado."));
            list.Add(E("ui.menu_button", "MENU (ESC)", "MENÚ (ESC)"));

            // Ranuras de Guardado (4 Slots System)
            list.Add(E("slots.title_manage", "SAVE SLOTS", "RANURAS DE GUARDADO"));
            list.Add(E("slots.title_load", "LOAD EXPEDITION", "CARGAR PARTIDA"));
            list.Add(E("slots.title_save", "SAVE EXPEDITION", "GUARDAR PARTIDA"));
            list.Add(E("slots.title_new", "CHOOSE SAVE SLOT", "ELEGIR RANURA DE PARTIDA"));
            list.Add(E("slots.subtitle_load", "Select a slot to continue your voyage.", "Selecciona una ranura para continuar tu expedición."));
            list.Add(E("slots.subtitle_save", "Choose a slot to save your current progress.", "Elige una ranura donde guardar tu progreso actual."));
            list.Add(E("slots.subtitle_new", "Choose which slot to start your new voyage in.", "Elige en qué ranura deseas iniciar tu nueva travesía."));
            list.Add(E("slots.active_indicator", "Active: Slot {0}", "Ranura Activa en Juego: Ranura {0}"));
            list.Add(E("slots.slot_header", "SLOT {0}", "RANURA {0}"));
            list.Add(E("slots.active_badge", "ACTIVE", "ACTIVA"));
            list.Add(E("slots.empty", "EMPTY SLOT", "RANURA VACÍA"));
            list.Add(E("slots.empty_desc", "No voyage saved. Ready for a new expedition.", "Sin expedición guardada. Lista para una nueva travesía."));
            list.Add(E("slots.btn_load", "LOAD", "CARGAR"));
            list.Add(E("slots.btn_save", "SAVE HERE", "GUARDAR AQUÍ"));
            list.Add(E("slots.btn_overwrite", "OVERWRITE", "SOBRESCRIBIR"));
            list.Add(E("slots.btn_new", "NEW VOYAGE", "NUEVA PARTIDA"));
            list.Add(E("slots.btn_delete", "DELETE", "BORRAR"));
            list.Add(E("slots.close", "BACK", "VOLVER"));
            list.Add(E("slots.active_prefix", "ACTIVE SLOT: ", "RANURA ACTIVA: "));
            list.Add(E("slots.autosave_toast", "Auto-saved • Slot {0}", "Auto-guardado • Ranura {0}"));
            list.Add(E("slots.slot_format", "Slot {0}: {1}", "Ranura {0}: {1}"));
            list.Add(E("slots.meta_format", "Turn {0} • {1} Crew • Integrity {2}% • {3} Food • {4} Mat.", "Turno {0} • {1} Tripulantes • Casco {2}% • {3} Comida • {4} Mat."));
            list.Add(E("slots.toast_saved", "Game saved to Slot {0}!", "¡Partida guardada en la Ranura {0}!"));
            list.Add(E("slots.toast_loaded", "Slot {0} loaded successfully!", "¡Ranura {0} cargada con éxito!"));
            list.Add(E("slots.toast_deleted", "Slot {0} deleted.", "Ranura {0} eliminada."));
            list.Add(E("slots.toast_autosave", "Auto-saved to Slot {0} (Turn {1})", "Auto-guardado en Ranura {0} (Turno {1})"));

            // HUD y Recursos
            list.Add(E("ui.turn", "Turn {0}", "Turno {0}"));
            list.Add(E("ui.day", "Day {0}", "Día {0}"));
            list.Add(E("ui.solar.dawn", "Dawn", "Amanecer"));
            list.Add(E("ui.solar.day", "Day", "Día"));
            list.Add(E("ui.solar.dusk", "Dusk", "Atardecer"));
            list.Add(E("ui.solar.night", "Night", "Noche"));
            list.Add(E("ui.food", "FOOD", "COMIDA"));
            list.Add(E("ui.food.abbr", "FOD", "COM"));
            list.Add(E("view.mode_exterior", "EXTERIOR FLIGHT MODE", "MODO NAVEGACIÓN EXTERIOR"));
            list.Add(E("view.mode_xray", "INTERIOR X-RAY MODE", "MODO INTERIOR (RAYOS X)"));
            list.Add(E("ui.material", "MATERIAL", "MATERIAL"));
            list.Add(E("ui.material.abbr", "MAT", "MAT"));
            list.Add(E("ui.people", "PEOPLE", "PERSONAS"));
            list.Add(E("ui.people.abbr", "POP", "POB"));
            list.Add(E("ui.morale", "MORALE", "MORAL"));
            list.Add(E("ui.morale.abbr", "MOR", "MOR"));
            list.Add(E("ui.integrity", "INTEGRITY", "INTEGRIDAD"));
            list.Add(E("ui.integrity.abbr", "INT", "INT"));
            list.Add(E("ui.phase", "ENDLESS FLIGHT", "VUELO SIN FIN"));
            list.Add(E("ui.log", "LOG", "REGISTRO"));
            list.Add(E("ui.log.history", "LOG", "HISTORIAL"));
            list.Add(E("ui.log.history_title", "FLIGHT LOG", "REGISTRO DE VUELO"));
            list.Add(E("ui.inspector.title", "CREW INSPECTOR", "INSPECTOR DE TRIPULANTE"));
            list.Add(E("ui.inspector.close", "CLOSE", "CERRAR"));
            list.Add(E("ui.log.empty", "No news yet.", "Sin novedades."));
            list.Add(E("ui.advance", "ADVANCE TURN", "AVANZAR TURNO"));
            list.Add(E("ui.rest", "REST", "DESCANSAR"));
            list.Add(E("ui.unassign", "UNASSIGN", "QUITAR DE SALA"));
            list.Add(E("ui.debug", "DEBUG (F1)", "DEBUG (F1)"));
            list.Add(E("ui.carnet", "OPEN FULL PROFILE", "ABRIR FICHA COMPLETA"));
            list.Add(E("ui.help", "Click or drag a crew token to a room.\nOpen MAP & WINDS to sail, land and loot nodes.\nCurrents shift every 3 turns; a route commits when you set sail.\nWhile landed, loot with 1-3 crew and take off before danger finds you.", "Clica o arrastra una ficha a una sala.\nAbre MAPA Y VIENTOS para navegar, aterrizar y saquear nodos.\nLas corrientes cambian cada 3 turnos; la ruta se compromete al zarpar.\nEn tierra, saquea con 1-3 tripulantes y despega antes de que llegue el peligro."));
            list.Add(E("ui.help.button", "HOW TO PLAY", "CÓMO JUGAR"));
            list.Add(E("ui.help.title", "HOW TO FLY", "CÓMO VOLAR"));
            list.Add(E("ui.help.subtitle", "Keep the airship in the air for as long as you can.", "Mantén el dirigible en el aire todo lo que puedas."));
            list.Add(E("ui.help.body", "Keep the airship flying. Assign crew to rooms, produce food, repair the hull and sail the winds for salvage.\n\nCrew who share a room build bonds. Friends lift morale and work better together.\n\nOpen MAP & WINDS to choose a route. Travel takes 2-4 turns and cannot be changed once you set sail.\n\nWhen you land, send 1-3 crew to loot. Traits change the outcome; danger may follow.\n\nPressure rises every {0} turns. Survive as long as you can and beat your best score.", "Mantén el dirigible volando. Asigna tripulantes a las salas, produce comida, repara el casco y navega los vientos en busca de botín.\n\nLos que comparten sala crean vínculos. Los amigos suben la moral y trabajan mejor juntos.\n\nAbre MAPA Y VIENTOS para elegir ruta. El viaje dura 2-4 turnos y no se puede cambiar al zarpar.\n\nAl aterrizar, envía a 1-3 tripulantes a saquear. Los rasgos cambian el desenlace; puede llegar el peligro.\n\nLa presión sube cada {0} turnos. Sobrevive todo lo que puedas y supera tu mejor marca."));
            list.Add(E("ui.help.close", "GOT IT", "ENTENDIDO"));
            list.Add(E("ui.threat", "PRESSURE", "PRESIÓN"));
            list.Add(E("ui.threat.0", "CALM", "CALMA"));
            list.Add(E("ui.threat.1", "STRAINED", "TENSA"));
            list.Add(E("ui.threat.2", "HARSH", "DURA"));
            list.Add(E("ui.threat.3", "SEVERE", "SEVERA"));
            list.Add(E("ui.threat.4", "CRITICAL", "CRÍTICA"));

            // Construcción y Gestión de Salas
            list.Add(E("ui.room.empty_title", "EMPTY SLOT", "HUECO VACÍO"));
            list.Add(E("ui.room.empty_hint", "Click to build a room.", "Pulsa para construir una sala."));
            list.Add(E("ui.room.available", "{0} rooms available.", "{0} salas disponibles."));
            list.Add(E("ui.room.build", "BUILD", "CONSTRUIR"));
            list.Add(E("ui.room.unassigned", "Unassigned · click or drag", "Sin asignar · clic o arrastra"));
            list.Add(E("ui.room.beds_free", "Free beds · click or drag", "Camas libres · clic o arrastra"));
            list.Add(E("ui.room.assigned", "Assigned: {0}", "Asignados: {0}"));
            list.Add(E("ui.room.resting", "Resting: {0}", "Descansando: {0}"));
            list.Add(E("ui.room.beds_status", "Beds {0}/{1} · rest +{2} energy", "Camas {0}/{1} · descanso +{2} energía"));
            list.Add(E("ui.room.food_status", "Food +{0} / turn", "Comida +{0} / turno"));
            list.Add(E("ui.room.no_cook", "No cook. Assign someone to produce.", "Sin cocinero. Asigna a alguien para producir."));
            list.Add(E("ui.room.repair_status", "Hull repair +{0} / turn", "Reparación +{0} integridad / turno"));
            list.Add(E("ui.room.no_mechanic", "No mechanic. Assign someone to repair.", "Sin mecánico. Asigna a alguien para reparar."));
            list.Add(E("ui.room.recreation_status", "Morale +{0} · trauma -{1} / turn to assigned crew", "Ánimo +{0} · trauma -{1} / turno a los asignados"));
            list.Add(E("ui.room.no_staff", "No staff. Assign someone to lift spirits.", "Sin personal. Asigna a alguien para animar al grupo."));
            list.Add(E("ui.room.helm_pilot", "Pilot aboard · hull wear -{0}%", "Piloto a bordo · desgaste del casco -{0}%"));
            list.Add(E("ui.room.no_pilot", "No pilot. The hull wears twice as fast.", "Sin piloto. El casco se desgasta el doble."));
            list.Add(E("ui.room.repair_button", "REPAIR · {0}M", "REPARAR · {0}M"));
            list.Add(E("ui.build.title", "BUILD ROOM", "CONSTRUIR SALA"));
            list.Add(E("ui.build.subtitle", "Slot {0} · Materials available: {1}", "Hueco {0} · Material disponible: {1}"));
            list.Add(E("ui.build.button", "BUILD", "CONSTRUIR"));
            list.Add(E("ui.build.no_materials", "NOT ENOUGH MATERIAL", "FALTA MATERIAL"));
            list.Add(E("ui.cost", "{0} MATERIAL", "{0} MATERIAL"));
            list.Add(E("ui.build.bay_subtitle", "Bay {0}", "Bahía {0}"));
            list.Add(E("ui.build.balance_materials", "{0} / {1}", "{0} / {1}"));
            list.Add(E("ui.build.cat_all", "All", "Todas"));
            list.Add(E("ui.build.cat_living", "Living", "Vida"));
            list.Add(E("ui.build.cat_production", "Production", "Producción"));
            list.Add(E("ui.build.cat_mind", "Mind", "Mente"));
            list.Add(E("ui.build.cat_order", "Order", "Orden"));
            list.Add(E("ui.build.cat_navigation", "Navigation", "Navegación"));
            list.Add(E("ui.build.sec_provides", "WHAT IT PROVIDES", "QUÉ APORTA"));
            list.Add(E("ui.build.sec_best_with", "BEST WITH", "MEJOR CON"));
            list.Add(E("ui.build.sec_cost", "CONSTRUCTION COST", "COSTE DE CONSTRUCCIÓN"));
            list.Add(E("ui.build.cost_materials", "Materials: {0}", "Materiales: {0}"));
            list.Add(E("ui.build.cost_remaining", "Remaining: {0}", "Te quedarán: {0}"));
            list.Add(E("ui.build.cost_missing", "Missing: {0}", "Faltan: {0}"));
            list.Add(E("ui.build.badge_built", "BUILT", "CONSTRUIDA"));
            list.Add(E("ui.build.badge_unique_limit", "UNIQUE", "ÚNICA"));
            list.Add(E("ui.build.badge_missing", "NEED {0}", "FALTAN {0}"));
            list.Add(E("ui.build.button_confirm", "BUILD ROOM", "CONSTRUIR SALA"));
            list.Add(E("ui.build.reason_no_mats", "Insufficient materials to build ({0} needed)", "Materiales insuficientes para construir ({0} necesarios)"));
            list.Add(E("ui.build.reason_unique_built", "This unique room has already been built on the ship", "Esta sala es única y ya está construida en el dirigible"));
            list.Add(E("ui.build.reason_bay_occupied", "This bay is already occupied", "Esta bahía ya se encuentra ocupada"));

            // Tooltips universales y estaciones de cubierta
            list.Add(E("ui.tooltip.tag.interior", "INTERIOR ROOM", "SALA INTERIOR"));
            list.Add(E("ui.tooltip.tag.deck", "DECK STATION", "ESTACIÓN DE CUBIERTA"));
            list.Add(E("ui.tooltip.tag.bay", "AVAILABLE BAY", "BAHÍA DISPONIBLE"));
            list.Add(E("ui.tooltip.bay_desc", "Structural hull frame space ready to construct a new room with Materials.", "Espacio en el armazón del casco preparado para construir una nueva sala con Materiales."));
            list.Add(E("ui.tooltip.bay_effect", "{0} Materials in cargo", "{0} Materiales en almacén"));
            list.Add(E("ui.tooltip.bay_crew", "No room built", "Sin sala construida"));
            list.Add(E("ui.tooltip.bay_hint", "Click [+ BUILD] to select a room to construct.", "Pulsa en [+ CONSTRUIR] para elegir la sala a edificar."));
            list.Add(E("ui.tooltip.lbl_effect", "Effect:", "Efecto:"));
            list.Add(E("ui.tooltip.lbl_crew", "Crew:", "Dotación:"));
            list.Add(E("ui.tooltip.crew_empty", "0/{0} (No crew assigned)", "0/{0} (Sin tripulación)"));
            list.Add(E("ui.tooltip.crew_count", "{0}/{1} ({2})", "{0}/{1} ({2})"));
            list.Add(E("ui.tooltip.hint_room", "Drag a crew member to assign or click to manage.", "Arrastra un tripulante para asignar o pulsa para gestionar."));
            list.Add(E("ui.tooltip.hint_station", "Drag a crew member here to assign to this deck station.", "Arrastra un tripulante aquí para asignar a esta estación exterior."));
            list.Add(E("ui.tooltip.helm_effect_on", "Hull wear -{0}% · Helmsman bonus active", "Desgaste del casco -{0}% · Bono Timonel activo"));
            list.Add(E("ui.tooltip.helm_effect_off", "No helmsman · Hull suffers double wear", "Sin timonel · El casco sufre el doble de desgaste"));
            list.Add(E("ui.tooltip.mast_effect_full", "Trimmed sails: -1 travel turn on long routes", "Velas optimizadas: -1 turno de travesía en rutas largas"));
            list.Add(E("ui.tooltip.mast_effect_partial", "1 sailor at the rigging · Need 2 for full bonus", "1 marinero en el velamen · Se necesitan 2 para bono completo"));
            list.Add(E("ui.tooltip.mast_effect_off", "No sailors at the mast", "Sin marineros en el mástil"));
            list.Add(E("ui.tooltip.crows_effect_on", "Lookout on watch: +25% loot at salvage nodes", "Vigía en guardia: +25% botín en nodos de saqueo"));
            list.Add(E("ui.tooltip.crows_effect_off", "No lookout · No early salvage spotting", "Sin vigía · No hay anticipación de recursos"));
            list.Add(E("station.helm", "HELM", "TIMÓN"));
            list.Add(E("station.mast", "MAST", "MÁSTIL"));
            list.Add(E("station.crow_nest", "LOOKOUT", "VIGÍA"));

            // Carnet y Debug
            list.Add(E("ui.carnet.title", "CREW ID CARD", "CARNET DE TRIPULANTE"));
            list.Add(E("ui.carnet.assignment", "Assignment: {0}", "Asignación: {0}"));
            list.Add(E("ui.carnet.traits", "TRAITS\n{0}", "RASGOS\n{0}"));
            list.Add(E("ui.carnet.no_traits", "No traits", "Sin rasgos"));
            list.Add(E("ui.carnet.relations", "BONDS\n{0}", "VÍNCULOS\n{0}"));
            list.Add(E("ui.carnet.no_bonds", "No strong bonds yet.", "Aún no hay vínculos fuertes."));
            list.Add(E("ui.carnet.hunger", "HUNGER", "HAMBRE"));
            list.Add(E("ui.carnet.energy", "ENERGY", "ENERGÍA"));
            list.Add(E("ui.carnet.morale", "MORALE", "ÁNIMO"));
            list.Add(E("ui.carnet.health", "HEALTH", "SALUD"));
            list.Add(E("ui.carnet.rest", "REST", "DESCANSAR"));
            list.Add(E("ui.carnet.unassign", "UNASSIGN", "QUITAR DE SALA"));
            list.Add(E("ui.carnet.close", "CLOSE", "CERRAR"));
            list.Add(E("ui.debug.title", "DEBUG · TOOLS", "DEBUG · HERRAMIENTAS"));
            list.Add(E("ui.debug.food", "+10 FOOD", "+10 COMIDA"));
            list.Add(E("ui.debug.material", "+20 MATERIAL", "+20 MATERIAL"));
            list.Add(E("ui.debug.recruit", "RECRUIT", "RECLUTAR"));
            list.Add(E("ui.debug.heal", "HEAL ALL", "CURAR A TODOS"));
            list.Add(E("ui.debug.damage", "DAMAGE HULL -20", "DAÑAR CASCO -20"));
            list.Add(E("ui.debug.repair", "REPAIR HULL +20", "REPARAR CASCO +20"));
            list.Add(E("ui.debug.kill", "KILL SELECTED", "MATAR SELECCIONADO"));
            list.Add(E("ui.debug.defeat", "FORCE DEFEAT", "FORZAR DERROTA"));
            list.Add(E("ui.debug.note", "Test shortcuts. F1 or ESC to close.", "Atajos de prueba. F1 o ESC para cerrar."));
            list.Add(E("ui.debug.language", "LANGUAGE: {0}", "IDIOMA: {0}"));
            list.Add(E("ui.debug.event", "TRIGGER EVENT", "LANZAR EVENTO"));

            // Mapa y Navegación
            list.Add(E("ui.map", "MAP & WINDS", "MAPA Y VIENTOS"));
            list.Add(E("ui.map.traveling", "TRAVELING · {0}", "VIAJANDO · {0}"));
            list.Add(E("ui.map.landed", "LANDED · LOOT", "ATERRIZADO · SAQUEAR"));
            list.Add(E("ui.map.title", "WINDS & ROUTES", "VIENTOS Y RUTAS"));
            list.Add(E("ui.map.subtitle", "Currents shift every {0} turns. A route is committed once you set sail.", "Las corrientes cambian cada {0} turnos. La ruta se compromete al zarpar."));
            list.Add(E("ui.map.status.anchored", "Anchored at {0}. Currents shift in {1} turns.", "Anclados en {0}. Las corrientes cambian en {1} turnos."));
            list.Add(E("ui.map.status.traveling", "Under way to {0} · {1} turns left.", "En camino a {0} · quedan {1} turnos."));
            list.Add(E("ui.map.status.landed", "Landed at {0}. The ship is exposed.", "Aterrizados en {0}. La nave está expuesta."));
            list.Add(E("ui.map.routes", "ACTIVE CURRENTS", "CORRIENTES ACTIVAS"));
            list.Add(E("ui.map.route", "{0} · {1} turns", "{0} · {1} turnos"));
            list.Add(E("ui.map.sail", "SET SAIL", "ZARPAR"));
            list.Add(E("ui.map.loot", "LOOT", "SAQUEAR"));
            list.Add(E("ui.map.takeoff", "TAKE OFF", "DESPEGAR"));
            list.Add(E("ui.map.close", "CLOSE", "CERRAR"));
            list.Add(E("ui.map.no_route", "No active current to this node.", "No hay corriente activa a este nodo."));
            list.Add(E("ui.map.current", "CURRENT", "ACTUAL"));
            list.Add(E("ui.map.charges", "{0}/{1} salvage", "{0}/{1} saqueo"));
            list.Add(E("ui.map.no_salvage", "NO SALVAGE", "SIN SAQUEO"));
            list.Add(E("ui.map.node_travel", "Travel: {0} turns", "Viaje: {0} turnos"));
            list.Add(E("ui.map.node_loot", "Base haul: Food {0} · Material {1}", "Botín base: Comida {0} · Material {1}"));
            list.Add(E("ui.map.node_info", "{0}/{1} salvage · Base haul: Food {2} · Material {3}", "{0}/{1} saqueo · Botín base: Comida {2} · Material {3}"));
            list.Add(E("ui.map.landed_hint", "Take off before setting sail.", "Despega antes de zarpar."));
            list.Add(E("ui.map.traveling_hint", "The route is committed. Finish the journey first.", "La ruta está comprometida. Termina el viaje primero."));
            list.Add(E("ui.map.unexplored_title", "UNKNOWN WATERS", "AGUAS INEXPLORADAS"));
            list.Add(E("ui.map.unexplored_desc", "Unexplored territory. Set sail to this node to reveal its biome, name, and resources.", "Territorio inexplorado. Zarpa hacia este nodo para descubrir su bioma, nombre y recursos."));
            list.Add(E("ui.map.tooltip.unknown_loot", "Unknown resources (unexplored)", "Recursos desconocidos (sin explorar)"));
            list.Add(E("ui.location", "LOCATION", "UBICACIÓN"));
            list.Add(E("ui.location.traveling", "{0} · {1} turns", "{0} · {1} turnos"));
            list.Add(E("ui.location.landed", "{0} · LANDED", "{0} · ATERRIZADO"));

            // Expedición / Saqueo
            list.Add(E("ui.loot.title", "LOOTING PARTY", "PARTIDA DE SAQUEO"));
            list.Add(E("ui.loot.node", "Salvaging: {0}", "Saqueando: {0}"));
            list.Add(E("ui.loot.info", "Salvage left: {0}/{1} · Base haul: Food {2} · Material {3}", "Saqueo restante: {0}/{1} · Botín base: Comida {2} · Material {3}"));
            list.Add(E("ui.loot.hint", "Select 1-{0} crew. Traits change the outcome; injuries are possible.", "Selecciona 1-{0} tripulantes. Los rasgos cambian el desenlace; puede haber heridos."));
            list.Add(E("ui.loot.selected", "{0}/{1} selected", "{0}/{1} seleccionados"));
            list.Add(E("ui.loot.confirm", "SEND THE PARTY", "ENVIAR LA PARTIDA"));
            list.Add(E("ui.loot.cancel", "CANCEL", "CANCELAR"));
            list.Add(E("ui.loot.close", "CLOSE", "CERRAR"));
            list.Add(E("ui.loot.no_charges", "This node has no salvage left.", "Este nodo no tiene saqueo."));
            list.Add(E("ui.loot.row_meta", "{0} · Health {1}", "{0} · Salud {1}"));

            // Categorías y Opciones de Eventos
            list.Add(E("ui.event.category.ship", "SHIP EVENT", "EVENTO DE LA NAVE"));
            list.Add(E("ui.event.category.loot", "LOOTING", "SAQUEO"));
            list.Add(E("ui.event.category.danger", "DANGER", "PELIGRO"));
            list.Add(E("ui.event.category.relationship", "RELATIONSHIP DRAMA", "GIRO DE RELACIÓN"));
            list.Add(E("ui.event.category.production", "PRODUCTION", "PRODUCCIÓN"));
            list.Add(E("ui.event.category.world", "WORLD EVENT", "EVENTO DEL MUNDO"));
            list.Add(E("ui.event.hint", "Choose how the crew responds. A matching trait changes the outcome.", "Elige cómo responde la tripulación. Un rasgo compatible cambia el desenlace."));
            list.Add(E("ui.event.continue", "CONTINUE", "CONTINUAR"));
            list.Add(E("ui.event.trait_ready", "TRAIT · {0} — {1}", "RASGO · {0} — {1}"));
            list.Add(E("ui.event.trait_missing", "TRAIT · {0} — no crew aboard", "RASGO · {0} — nadie a bordo"));
            list.Add(E("ui.event.trait_missing_party", "TRAIT · {0} — not in the party", "RASGO · {0} — no está en la partida"));
            list.Add(E("ui.event.requires_trait_blocked", "Requires {0}", "Requiere {0}"));
            list.Add(E("ui.event.blocked", "LOCKED", "BLOQUEADA"));
            list.Add(E("ui.event.plain", "NO TRAIT CHECK", "SIN CONTROL DE RASGO"));
            list.Add(E("ui.event.no_bed", "NO FREE BUNK", "SIN LITERA LIBRE"));
            list.Add(E("ui.event.no_survivors", "NO SURVIVORS LEFT", "NO QUEDAN SUPERVIVIENTES"));
            list.Add(E("ui.event.no_food", "NOT ENOUGH FOOD", "COMIDA INSUFICIENTE"));
            list.Add(E("ui.event.no_materials", "NOT ENOUGH MATERIALS", "MATERIALES INSUFICIENTES"));
            list.Add(E("ui.event.no_stat", "{0} {1}+ REQUIRED", "REQUIERE {0} {1}+"));
            list.Add(E("ui.event.outcome", "OUTCOME", "DESENLACE"));
            list.Add(E("ui.event.effects", "EFFECTS", "EFECTOS"));

            // Relaciones Interpersonales
            list.Add(E("ui.relations", "RELATIONS", "RELACIONES"));
            list.Add(E("ui.relations.title", "CREW RELATIONS", "RELACIONES DE LA TRIPULACIÓN"));
            list.Add(E("ui.relations.subtitle", "Crew who share a room grow closer or further apart. Friends lift morale; rivals drag it down.", "Los tripulantes que comparten sala se acercan o se distancian. Los amigos suben la moral; los rivales la hunden."));
            list.Add(E("ui.relations.empty", "Not enough crew to compare.", "No hay suficientes tripulantes para comparar."));
            list.Add(E("ui.relations.enemies", "ENEMIES", "ENEMIGOS"));
            list.Add(E("ui.relations.rivals", "RIVALS", "RIVALES"));
            list.Add(E("ui.relations.neutral", "NEUTRAL", "NEUTRAL"));
            list.Add(E("ui.relations.friends", "FRIENDS", "AMIGOS"));
            list.Add(E("ui.relations.love", "LOVE", "AMOR"));
            list.Add(E("ui.relations.sharing", " · sharing a room", " · comparten sala"));
            list.Add(E("ui.relations.close", "CLOSE", "CERRAR"));

            // Game Over
            list.Add(E("ui.gameover.title", "RUN OVER", "FIN DE LA PARTIDA"));
            list.Add(E("ui.gameover.turns", "Turns survived: {0}", "Turnos sobrevividos: {0}"));
            list.Add(E("ui.gameover.summary", "RUN SUMMARY", "RESUMEN DE LA PARTIDA"));
            list.Add(E("ui.gameover.stats", "Nodes: {0} · Events: {1} · Loot runs: {2}\nRecruited: {3} · Lost: {4} · Pressure: {5}", "Nodos: {0} · Eventos: {1} · Saqueos: {2}\nReclutados: {3} · Perdidos: {4} · Presión: {5}"));
            list.Add(E("ui.gameover.score", "Score: {0}", "Puntuación: {0}"));
            list.Add(E("ui.gameover.best", "Best: {0}", "Mejor: {0}"));
            list.Add(E("ui.gameover.new_best", "NEW BEST · {0}", "¡NUEVO RÉCORD! · {0}"));
            list.Add(E("ui.gameover.restart", "RESTART", "REINICIAR"));
            list.Add(E("ui.gameover.crew_dead", "The whole crew is dead.", "Toda la tripulación ha muerto."));
            list.Add(E("ui.gameover.hull_broken", "The hull gave way and the airship went down.", "El casco se ha partido y el dirigible ha caído."));
            list.Add(E("ui.gameover.ended", "The run is over.", "Fin de la partida."));

            // Tooltips del Mapa
            list.Add(E("ui.map.turn", "turn", "turno"));
            list.Add(E("ui.map.turns", "turns", "turnos"));
            list.Add(E("wind.favorable", "Favorable wind", "Viento favorable"));
            list.Add(E("wind.unfavorable", "Unfavorable wind", "Viento desfavorable"));
            list.Add(E("ui.map.tooltip.loot", "Salvage: {0}/{1} charges (+{2} food, +{3} mat.) · ~{4}s", "Botín: {0}/{1} cargas (+{2} com., +{3} mat.) · ~{4}s"));
            list.Add(E("ui.map.cannot_takeoff_tooltip", "Wait for the scavenging party to return aboard before taking off.", "Espera a que la partida regrese a bordo antes de despegar."));
            list.Add(E("ui.map.tooltip.no_loot", "Shelter Zone · No salvageable loot", "Zona de Refugio · Sin botín de saqueo"));
            list.Add(E("ui.map.tooltip.here_landed", "Your ship is here (Landed)", "Tu nave está aquí (Aterrizada)"));
            list.Add(E("ui.map.tooltip.here_anchored", "Your ship is here (Anchored)", "Tu nave está aquí (Anclada)"));
            list.Add(E("ui.map.tooltip.in_flight", "In flight to {0} ({1}t left)", "En vuelo hacia {0} ({1}t restantes)"));
            list.Add(E("ui.map.tooltip.route", "Accessible route: {0} {1} ({2})", "Rumbo accesible: {0} {1} ({2})"));
            list.Add(E("ui.map.tooltip.no_current", "No direct current (wait for wind shift)", "Sin corriente directa (espera cambio de vientos)"));
            list.Add(E("ui.map.expedition_active", "Expedition in progress ({0} remaining).", "Expedición en curso ({0} restante)."));
            list.Add(E("ui.map.status.expedition", "{0} · EXPEDITION ({1} remaining)", "{0} · EXPEDICIÓN ({1} restante)"));
            list.Add(E("ui.button.expedition", "EXPEDITION · {0}", "EXPEDICIÓN · {0}"));

            // Personalización de Personajes y Embarque
            list.Add(E("embark.title", "NEW EXPEDITION: PREPARE SHIP", "NUEVA EXPEDICIÓN: PREPARAR NAVE"));
            list.Add(E("embark.subtitle", "Customize your airship and select your starting crew before setting sail.", "Personaliza tu navío volador y selecciona la tripulación inicial antes de zarpar."));
            list.Add(E("embark.ship_label", "Airship Name:", "Nombre de la Nave:"));
            list.Add(E("embark.random", "RANDOM", "AZAR"));
            list.Add(E("embark.no_traits", "No traits", "Sin rasgos"));
            list.Add(E("embark.crew_member", "Crew Member {0}", "Tripulante {0}"));
            list.Add(E("embark.tab_prefix", "Crew Member", "Tripulante"));
            list.Add(E("embark.traits_section", "PERSONALITY TRAITS (CHOOSE UP TO 2)", "RASGOS DE PERSONALIDAD (ELIGE HASTA 2)"));
            list.Add(E("embark.traits_hint", "Select initial traits for this crew member.", "Selecciona los rasgos iniciales para este tripulante."));
            list.Add(E("embark.traits_none", "No traits selected", "Sin rasgos seleccionados"));
            list.Add(E("embark.launch", "SET SAIL: EMBARK", "ZARPAR: INICIAR EXPEDICIÓN"));
            list.Add(E("log.embark_success", "The airship {0} sets sail into the shifting winds with its initial crew!", "¡La nave {0} zarpa hacia los vientos cambiantes con su tripulación inicial!"));
            list.Add(E("custom.prompt.title", "NEW CREW MEMBER", "NUEVO TRIPULANTE"));
            list.Add(E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?"));
            list.Add(E("custom.prompt.skip", "KEEP APPEARANCE", "MANTENER ASPECTO"));
            list.Add(E("custom.prompt.edit", "CUSTOMIZE", "PERSONALIZAR"));
            list.Add(E("custom.editor.role_default", "Skyfarer", "Tripulante del Viento"));
            list.Add(E("custom.editor.token_hint", "In-Ship Appearance", "Aspecto en Nave"));
            list.Add(E("custom.editor.title", "CUSTOMIZE CREW MEMBER", "PERSONALIZAR TRIPULANTE"));
            list.Add(E("custom.editor.save", "SAVE CREW MEMBER", "GUARDAR TRIPULANTE"));
            list.Add(E("custom.editor.cancel", "CANCEL", "CANCELAR"));
            list.Add(E("custom.editor.random_all", "RANDOMIZE ALL", "ALEATORIO COMPLETO"));
            list.Add(E("custom.editor.random_name", "RANDOM NAME", "GENERAR NOMBRE"));
            list.Add(E("custom.editor.reset", "RESET", "RESTABLECER"));
            list.Add(E("custom.editor.identity", "IDENTITY", "IDENTIDAD"));
            list.Add(E("custom.editor.firstname", "First Name:", "Nombre:"));
            list.Add(E("custom.editor.surname", "Surname:", "Apellido:"));
            list.Add(E("custom.editor.body_section", "SKIN & BASE", "PIEL Y ASPECTO BASE"));
            list.Add(E("custom.editor.body_type", "Body Type:", "Tipo de Cuerpo:"));
            list.Add(E("custom.editor.skin_tone", "Skin Color:", "Color de Piel:"));
            list.Add(E("custom.editor.hair_section", "HAIR", "CABELLO"));
            list.Add(E("custom.editor.hair_style", "Hairstyle:", "Estilo de Pelo:"));
            list.Add(E("custom.editor.hair_color", "Hair Color:", "Color de Pelo:"));
            list.Add(E("custom.editor.facial_hair", "Facial Hair:", "Barba / Vello:"));
            list.Add(E("custom.editor.face_section", "FACE (EYES & BROWS)", "ROSTRO (OJOS Y CEJAS)"));
            list.Add(E("custom.editor.eyes", "Eyes:", "Ojos:"));
            list.Add(E("custom.editor.eyebrows", "Eyebrows:", "Cejas:"));
            list.Add(E("custom.editor.face_detail", "Facial Detail:", "Detalle Facial:"));
            list.Add(E("custom.editor.outfit_section", "CLOTHING", "VESTIMENTA"));
            list.Add(E("custom.editor.outfit", "Outfit / Clothes:", "Ropa / Uniforme:"));
            list.Add(E("custom.editor.top_outfit", "Top Garment:", "Ropa Arriba:"));
            list.Add(E("custom.editor.bottom_outfit", "Bottom Garment:", "Ropa Abajo:"));
            list.Add(E("custom.editor.cloth_primary", "Top Color:", "Color Arriba:"));
            list.Add(E("custom.editor.cloth_secondary", "Bottom Color:", "Color Abajo:"));
            list.Add(E("custom.picker.open", "PICK", "ELEGIR"));
            list.Add(E("custom.picker.done", "APPLY", "LISTO"));

            list.Add(E("custom.body.standard", "Standard", "Estándar"));
            list.Add(E("custom.body.slender", "Slender", "Delgado"));
            list.Add(E("custom.body.muscular", "Athletic", "Atlético"));
            list.Add(E("custom.body.heavy", "Heavy", "Robusto"));

            list.Add(E("custom.eyes.01", "Sunglasses", "Gafas de Sol"));
            list.Add(E("custom.eyes.02", "Calm Glasses", "Gafas Serenas"));
            list.Add(E("custom.eyes.03", "Starry Eyes", "Ojos Estrellados"));
            list.Add(E("custom.eyes.04", "Relaxed", "Relajados"));
            list.Add(E("custom.eyes.05", "Dizzy Spiral", "Espirales"));
            list.Add(E("custom.eyes.06", "Dot Eyes", "Botón"));
            list.Add(E("custom.eyes.07", "Sharp Gaze", "Mirada Firme"));

            list.Add(E("custom.eyebrows.01", "Classic", "Clásicas"));
            list.Add(E("custom.eyebrows.02", "Notched", "Con Corte"));
            list.Add(E("custom.eyebrows.03", "Pierced", "Con Piercing"));
            list.Add(E("custom.eyebrows.04", "Thick", "Gruesas"));
            list.Add(E("custom.eyebrows.05", "Thin", "Finas"));
            list.Add(E("custom.eyebrows.06", "Straight", "Rectas"));
            list.Add(E("custom.eyebrows.07", "Short", "Cortas"));

            list.Add(E("custom.hair.bald", "Bald", "Calvo"));
            list.Add(E("custom.hair.01", "Spiky Crest", "Cresta Puntiaguda"));
            list.Add(E("custom.hair.02", "Side Ponytail", "Coleta Lateral"));
            list.Add(E("custom.hair.03", "Spiky Crop", "Corto Despeinado"));
            list.Add(E("custom.hair.04", "Layered Fringe", "Flequillo Largo"));
            list.Add(E("custom.hair.05", "Long Curls", "Rizos Largos"));
            list.Add(E("custom.hair.06", "Fluffy Curls", "Rizos Cortos"));
            list.Add(E("custom.hair.07", "Swept Back", "Tupé"));
            list.Add(E("custom.hair.08", "Straight Bob", "Media Melena"));
            list.Add(E("custom.hair.09", "Bangs Bob", "Melena con Flequillo"));

            list.Add(E("custom.top.01", "Wolf Tee", "Camiseta Lobo"));
            list.Add(E("custom.top.02", "Open Jacket", "Chaqueta Abierta"));
            list.Add(E("custom.top.03", "Crew Sweater", "Sudadera"));
            list.Add(E("custom.top.04", "Jersey #16", "Camiseta 16"));

            list.Add(E("custom.bottom.01", "Cargo Pants", "Pantalón Largo"));
            list.Add(E("custom.bottom.02", "Belted Slacks", "Pantalón con Cinturón"));
            list.Add(E("custom.bottom.03", "Laced Shorts", "Pantalón Corto"));
            list.Add(E("custom.bottom.04", "Sport Shorts", "Bermudas"));
            list.Add(E("custom.hair.short", "Short Crop", "Corto"));
            list.Add(E("custom.hair.messy", "Messy Tufts", "Despeinado"));
            list.Add(E("custom.hair.ponytail", "Ponytail", "Coleta"));
            list.Add(E("custom.hair.shaved", "Undercut", "Rapado Lateral"));
            list.Add(E("custom.hair.braids", "Warrior Braids", "Trenzas"));
            list.Add(E("custom.hair.long", "Wild Mane", "Melena Salvaje"));
            list.Add(E("custom.hair.mohawk", "Wasteland Mohawk", "Cresta Mohawk"));
            list.Add(E("custom.hair.topknot", "High Topknot", "Moño Alto"));
            list.Add(E("custom.hair.dreads", "Desert Dreads", "Rastas"));

            list.Add(E("custom.facial.none", "Clean Shaven", "Sin Barba"));
            list.Add(E("custom.facial.stubble", "Five O'Clock Shadow", "Barba Corta"));
            list.Add(E("custom.facial.full_beard", "Full Bushy Beard", "Barba Espesa"));
            list.Add(E("custom.facial.goatee", "Pointed Goatee", "Perilla"));
            list.Add(E("custom.facial.mustache", "Grown Mustache", "Bigote"));
            list.Add(E("custom.facial.braided", "Braided Beard", "Barba Trenzada"));

            list.Add(E("custom.detail.none", "Clean Face", "Sin Detalles"));
            list.Add(E("custom.detail.eyepatch", "Leather Eyepatch", "Parche de Ojo"));
            list.Add(E("custom.detail.eye_scar", "Eye Slash Scar", "Cicatriz en Ojo"));
            list.Add(E("custom.detail.cross_scar", "Crossed Battle Scar", "Cicatriz en Cruz"));
            list.Add(E("custom.detail.goggles", "Forehead Goggles", "Gafas de Piloto"));
            list.Add(E("custom.detail.war_paint", "Rust War Paint", "Pintura de Guerra"));
            list.Add(E("custom.detail.dust_mask", "Filter Dust Mask", "Máscara de Polvo"));

            list.Add(E("custom.outfit.pilot", "Flight Pilot Tunic", "Túnica de Piloto"));
            list.Add(E("custom.outfit.mechanic", "Mechanic Overalls", "Mono de Mecánico"));
            list.Add(E("custom.outfit.nomad", "Nomad Wanderer Robes", "Ropajes Nómadas"));
            list.Add(E("custom.outfit.sailor", "Heavy Sailor Coat", "Capote Marinero"));
            list.Add(E("custom.outfit.scrap", "Riveted Scrap Armor", "Armadura de Chatarra"));
            list.Add(E("custom.outfit.wanderer", "Rugged Scavenger Vest", "Chaleco de Vagabundo"));

            // Controles de tiempo real continuo
            list.Add(E("speed.paused", "PAUSED", "EN PAUSA"));
            list.Add(E("speed.normal", "NORMAL (1x)", "NORMAL (1x)"));
            list.Add(E("speed.fast", "FAST (2x)", "RÁPIDO (2x)"));
            list.Add(E("speed.ultra", "ULTRA (3x)", "ULTRA (3x)"));

            // Tareas y Trabajos Autónomos
            list.Add(E("job.helm", "Helm", "Timón"));
            list.Add(E("job.repair", "Workshop", "Taller"));
            list.Add(E("job.cook", "Kitchen", "Cocina"));
            list.Add(E("job.sail", "Mast", "Mástil"));
            list.Add(E("job.scout", "Lookout", "Vigía"));
            list.Add(E("job.recreation", "Recreation", "Recreación"));
            list.Add(E("job.storage", "Storage", "Almacenamiento"));
            list.Add(E("job.study", "Study", "Estudio"));
            list.Add(E("job.train", "Train", "Entrenamiento"));
            list.Add(E("job.counsel", "Counsel", "Orientación"));
            list.Add(E("job.cartography", "Cartography", "Cartografía"));

            // Estados de actividad autónoma
            list.Add(E("activity.idle", "Idle on deck", "Inactivo en cubierta"));
            list.Add(E("activity.walking_station", "Walking: {0}", "Caminando: {0}"));
            list.Add(E("activity.working", "Working: {0}", "Trabajando: {0}"));
            list.Add(E("activity.walking_kitchen", "Going to eat in Kitchen", "Yendo a comer a la Cocina"));
            list.Add(E("activity.eating", "Eating in Kitchen", "Comiendo en Cocina"));
            list.Add(E("activity.walking_cabin", "Going to sleep in Cabin", "Yendo a dormir a Camarotes"));
            list.Add(E("activity.sleeping", "Sleeping in Cabin", "Durmiendo en Camarotes"));
            list.Add(E("activity.walking_brig", "Escorted to Brig", "Yendo a la Cárcel"));
            list.Add(E("activity.imprisoned", "Locked in Brig", "Encarcelado"));
            list.Add(E("activity.walking_breakdown", "Walking to repair: {0}", "Yendo a reparar: {0}"));
            list.Add(E("activity.repairing_breakdown", "Repairing breakdown: {0}", "Reparando avería: {0}"));
            list.Add(E("activity.fighting", "Brawling in {0}", "Peleando en {0}"));
            list.Add(E("activity.counseling", "Providing counseling", "Orientando a tripulante"));
            list.Add(E("activity.being_counseled", "In counseling session", "En sesión de orientación"));
            list.Add(E("activity.studying", "Studying in Library", "Estudiando en Biblioteca"));
            list.Add(E("activity.training", "Training in Gymnasium", "Entrenando en Gimnasio"));
            list.Add(E("assignment.station", "Station", "Estación"));

            // Estado de salas en UI
            list.Add(E("ui.room.storage_status", "Food: {0}/{1} · Mats: {2}/{3}", "Comida: {0}/{1} · Mats: {2}/{3}"));
            list.Add(E("ui.room.library_status", "Studying: {0} crew", "Estudiando: {0} tripulantes"));
            list.Add(E("ui.room.gym_status", "Training: {0} crew", "Entrenando: {0} tripulantes"));
            list.Add(E("ui.room.brig_status", "Inmates: {0}/{1}", "Presos: {0}/{1}"));
            list.Add(E("ui.room.cartographer_status", "Travel speed: +{0}%", "Vel. viaje: +{0}%"));
            list.Add(E("ui.room.counselor_status", "Active treatment: {0}", "En tratamiento: {0}"));

            // Cárcel
            list.Add(E("brig.btn_imprison", "SEND TO BRIG", "ENVIAR A LA CÁRCEL"));
            list.Add(E("brig.btn_release", "RELEASE", "LIBERAR"));
            list.Add(E("brig.tooltip_imprison", "Confine this crew member to suppress disruptive behavior.", "Encierra a este tripulante para contener conductas disruptivas."));
            list.Add(E("brig.tooltip_release", "Release this crew member from confinement.", "Libera a este tripulante de su encierro."));
            list.Add(E("brig.tooltip_no_space", "No operational Brig built or no vacant cell.", "No hay Cárcel operativa o no quedan celdas libres."));
            list.Add(E("brig.cannot_assign_imprisoned", "{0} is confined in the Brig. Release them first.", "{0} está en la Cárcel. Libéralo primero."));

            // Averías
            list.Add(E("breakdown.broken_label", "BROKEN", "AVERIADA"));
            list.Add(E("breakdown.repairing_progress", "REPAIRING ({0}%)", "REPARANDO ({0}%)"));
            list.Add(E("breakdown.cannot_assign_broken", "{0} is broken and cannot accept workers.", "{0} está averiada y no admite trabajadores."));

            // Estados psicológicos y badges
            list.Add(E("status.imprisoned", "Imprisoned", "Encarcelado"));
            list.Add(E("status.imprisoned_desc", "Confined to the Brig. Autonomy suspended.", "Encerrado en la Cárcel. Autonomía suspendida."));
            list.Add(E("status.faith_critical", "Faith Crisis", "Crisis de Fe"));
            list.Add(E("status.faith_critical_desc", "Completely ignores orders in Job Priorities.", "Ignora totalmente las tareas asignadas."));
            list.Add(E("status.faith_moderate", "Low Faith", "Fe Baja"));
            list.Add(E("status.faith_moderate_desc", "May occasionally disobey assigned job orders.", "Puede desobedecer ocasionalmente las tareas asignadas."));
            list.Add(E("status.trauma_severe", "Severe Trauma", "Trauma Severo"));
            list.Add(E("status.trauma_severe_desc", "Confined to bunks in deep psychological distress.", "Postrado en la cama por colapso psicológico."));
            list.Add(E("status.trauma_moderate", "Moderate Trauma", "Trauma Moderado"));
            list.Add(E("status.trauma_moderate_desc", "Drains energy significantly faster while working.", "Consume energía más rápido al trabajar."));
            list.Add(E("status.counseling", "Counseling", "Orientación"));
            list.Add(E("status.counseling_desc", "Receiving psychiatric therapy from the ship's counselor.", "En terapia psicológica con el orientador del dirigible."));
            list.Add(E("status.mourning", "In Mourning", "De Luto"));
            list.Add(E("status.mourning_desc", "Grieving the loss of a fallen companion.", "Afligido por la muerte de un compañero cercano."));
            list.Add(E("status.faith_drop_hunger", "Starving", "Hambre Extrema"));
            list.Add(E("status.faith_drop_hunger_desc", "Faith is eroding due to prolonged food scarcity.", "La Fe se erosiona por la escasez prolongada de comida."));
            list.Add(E("status.faith_drop_damage", "Hull Critical", "Casco en Peligro"));
            list.Add(E("status.faith_drop_damage_desc", "Faith is eroding due to catastrophic hull conditions.", "La Fe se erosiona por el estado crítico del casco."));
            list.Add(E("status.fighting", "Brawling", "Peleando"));
            list.Add(E("status.fighting_desc", "Engaged in a violent room brawl with a rival.", "Enzarzado en una violenta pelea de sala con un rival."));
            list.Add(E("status.friend_synergy", "Synergy", "Sinergia"));
            list.Add(E("status.friend_synergy_desc", "Cooperating with a friend: productivity and morale bonus.", "Trabajando con un amigo: bonificación de producción y moral."));

            // Notificaciones varias
            list.Add(E("ui.map.cartographer_prediction", "Next Wind Shift: {0}", "Próximo Viento: {0}"));
            list.Add(E("storage.food_capped", "Food capacity reached ({0}). Production paused.", "Capacidad de comida alcanzada ({0}). Producción pausada."));
            list.Add(E("storage.materials_capped", "Materials capacity reached ({0}).", "Capacidad de materiales alcanzada ({0})."));
            list.Add(E("ui.alert.food_near_cap", "Notice: Food storage almost full ({0}/{1}).", "Aviso: Almacén de comida casi lleno ({0}/{1})."));
            list.Add(E("ui.alert.food_full_cap", "Alert: Food storage at capacity ({0}/{1}). Excess will be discarded.", "Alerta: Almacén de comida al límite ({0}/{1}). Se descartará el exceso."));
            list.Add(E("ui.alert.materials_near_cap", "Notice: Material storage almost full ({0}/{1}).", "Aviso: Almacén de materiales casi lleno ({0}/{1})."));
            list.Add(E("ui.alert.materials_full_cap", "Alert: Material storage at capacity ({0}/{1}). Excess will be discarded.", "Alerta: Almacén de materiales al límite ({0}/{1}). Se descartará el exceso."));
            list.Add(E("study.intelligence_up", "{0} gained +1 Intelligence!", "¡{0} ha ganado +1 Inteligencia!"));
            list.Add(E("gym.strength_up", "{0} gained +1 Strength!", "¡{0} ha ganado +1 Fuerza!"));

            // Interfaz de trabajos (Jobs UI)
            list.Add(E("ui.jobs.title", "JOBS & PRIORITIES", "PRIORIDADES DE TRABAJO"));
            list.Add(E("ui.jobs.add_job", "+ Add Task to Queue...", "+ Añadir Tarea a la Cola..."));
            list.Add(E("ui.jobs.hide_add", "▲ Hide Available Tasks", "▲ Ocultar Tareas Disponibles"));
            list.Add(E("ui.jobs.available_header", "BUILT STATIONS ON AIRSHIP:", "ESTACIONES CONSTRUIDAS EN EL BARCO:"));
            list.Add(E("ui.jobs.all_assigned", "All built tasks assigned", "Todas las tareas construidas asignadas"));
            list.Add(E("ui.jobs.empty", "No jobs assigned. Crew member will rest on deck.", "Sin tareas asignadas. El tripulante descansará en cubierta."));
            list.Add(E("ui.jobs.drag_tooltip", "Drag to reorder priority", "Arrastra para reordenar la prioridad"));

            // Viaje en tiempo real
            list.Add(E("ui.location.traveling_countdown", "{0} — Arrival: {1} ({2}%)", "{0} — Llegada: {1} ({2}%)"));
            list.Add(E("ui.map.traveling_time", "TRAVELING · {0}", "VIAJANDO · {0}"));
            list.Add(E("ui.map.status.traveling_time", "Under way to {0} · ETA {1} ({2} turns).", "En camino a {0} · Llegada en {1} ({2} turnos)."));
            list.Add(E("ui.map.tooltip.in_flight_time", "In flight to {0}\nETA: {1} ({2} turns)", "En vuelo hacia {0}\nLlegada estimada en {1} ({2} turnos)"));
            list.Add(E("ui.map.tooltip.route_time", "{0} {1} ({2} · ~{3})", "{0} {1} ({2} · ~{3})"));

            // Cinemática de Expedición
            list.Add(E("ui.exp_cinematic.badge_arrival", "LANDFALL · ARRIVAL", "TIERRA · LLEGADA"));
            list.Add(E("ui.exp_cinematic.badge_encounter", "EXPEDITION ENCOUNTER", "ENCUENTRO EN TIERRA"));
            list.Add(E("ui.exp_cinematic.badge_danger", "DANGER ON THE GROUND", "PELIGRO EN TIERRA"));
            list.Add(E("ui.exp_cinematic.badge_outcome", "OUTCOME", "DESENLACE"));
            list.Add(E("ui.exp_cinematic.continue", "CONTINUE", "CONTINUAR"));
            list.Add(E("ui.exp_cinematic.click_hint", "Click panel or press Space to continue", "Pulsa en el panel o Espacio para continuar"));
            list.Add(E("ui.exp_cinematic.choice_hint", "Choose how the expedition party acts", "Elige cómo actuará la partida de expedición"));
            list.Add(E("ui.exp_cinematic.summary_title", "EXPEDITION REPORT", "INFORME DE EXPEDICIÓN"));
            list.Add(E("ui.exp_cinematic.summary_loot_heading", "SUPPLIES RECOVERED", "BOTÍN OBTENIDO"));
            list.Add(E("ui.exp_cinematic.summary_party_heading", "EXPEDITION PARTY", "ESTADO DEL GRUPO"));
            list.Add(E("ui.exp_cinematic.return_btn", "RETURN TO THE ZEPHYR", "VOLVER AL CÉFIRO"));
            list.Add(E("ui.exp_cinematic.lookout_bonus_note", "Crow's Nest lookout spotted extra caches (+25%)", "El vigía localizó suministros adicionales (+25%)"));
            list.Add(E("ui.exp_cinematic.node_replenished", "Site resources spared (+1 loot charge)", "Recursos preservados (+1 carga de saqueo)"));
            list.Add(E("ui.exp_cinematic.fallen_short", "FALLEN", "CAÍDO"));
            list.Add(E("ui.exp_cinematic.fallen_long", "Lost during the expedition", "Caído durante la expedición"));
            list.Add(E("ui.exp_cinematic.unscathed", "Unscathed", "Ileso"));
            list.Add(E("ui.exp_cinematic.injured", "Injured ({0} HP)", "Herido ({0} Salud)"));
            list.Add(E("ui.exp_cinematic.unknown_place", "Uncharted Site", "Lugar Inexplorado"));
            list.Add(E("ui.exp_cinematic.skip_hint", "Click or press Space to skip", "Pulsa o presiona Espacio para completar"));
            list.Add(E("ui.exp_cinematic.req_trait", "Requires trait: {0}", "Requiere rasgo: {0}"));
            list.Add(E("ui.exp_cinematic.req_stat", "Requires: {0} {1}+", "Requiere: {0} {1}+"));
            list.Add(E("ui.exp_cinematic.req_food", "Requires: {0} Food", "Requiere: {0} Comida"));
            list.Add(E("ui.exp_cinematic.req_materials", "Requires: {0} Materials", "Requiere: {0} Materiales"));
            list.Add(E("ui.exp_cinematic.trait_unlocked", "Trait ready: {0} ({1})", "Rasgo listo: {0} ({1})"));
            list.Add(E("ui.exp_cinematic.net_breakdown", "Gained {0} / Spent {1} = Net {2}", "Obtenido {0} / Gastado {1} = Neto {2}"));
            list.Add(E("ui.exp_cinematic.net_capped", "Storage cap reached ({0})", "Tope de almacén alcanzado ({0})"));
            list.Add(E("ui.exp_cinematic.net_exact", "Net applied to ship: {0}", "Neto aplicado al barco: {0}"));
            list.Add(E("ui.loot.info_rich", "Charges: {0}/{1} · Risk: {2}% · Base haul: Food +{3} · Mat +{4}", "Cargas: {0}/{1} · Riesgo: {2}% · Botín base: Comida +{3} · Mat +{4}"));
            list.Add(E("ui.loot.summary_title", "TACTICAL PARTY SUMMARY", "RESUMEN TÁCTICO DE LA PARTIDA"));
            list.Add(E("ui.loot.summary_empty", "Select 1-{0} crew members to preview party stats, traits, and estimated haul.", "Selecciona entre 1 y {0} tripulantes para ver sus stats, rasgos y botín estimado."));
            list.Add(E("ui.loot.summary_stats", "Crew: {0}/{1} · Max STR {2} · Max INT {3} · Min HP {4}% · Haul +{5} Food / +{6} Mat", "Grupo: {0}/{1} · FUE máx {2} · INT máx {3} · Salud mín {4}% · Botín +{5} Comida / +{6} Mat"));
            list.Add(E("ui.loot.summary_traits", "Active traits: {0}", "Rasgos activos: {0}"));
            list.Add(E("ui.loot.summary_no_traits", "Active traits: None", "Rasgos activos: Ninguno"));
            list.Add(E("ui.loot.no_traits_chip", "No Traits", "Sin rasgos"));
            list.Add(E("ui.loot.hp_label", "HP {0}%", "Salud {0}%"));
            list.Add(E("ui.loot.trauma_label", "Trauma {0}%", "Trauma {0}%"));
            list.Add(E("ui.loot.faith_low_label", "Faith {0}%", "Fe {0}%"));
            list.Add(E("ui.loot.stat_str", "STR {0}", "FUE {0}"));
            list.Add(E("ui.loot.stat_int", "INT {0}", "INT {0}"));
            list.Add(E("ui.exp_cinematic.badge_trauma_short", "TR {0}", "TR {0}"));
            list.Add(E("ui.exp_cinematic.badge_faith_short", "FA {0}", "FE {0}"));
            list.Add(E("ui.exp_cinematic.pill_loot_food", "Haul: +{0} Food", "Botín: +{0} Comida"));
            list.Add(E("ui.exp_cinematic.pill_loot_mats", "Haul: +{0} Materials", "Botín: +{0} Materiales"));
            list.Add(E("ui.debug.exp_intro_a", "INTRO: A (MARCH)", "INTRO: A (MARCHA)"));
            list.Add(E("ui.debug.exp_intro_b", "INTRO: B (SCATTER)", "INTRO: B (BATIDA)"));
            list.Add(E("ui.exp_cinematic.explore_a", "EXPLORE THE AREA", "EXPLORAR EL SECTOR"));
            list.Add(E("ui.exp_cinematic.explore_b", "SCAVENGE THE AREA", "REGISTRAR LA ZONA"));
            list.Add(E("ui.exp_cinematic.intro_toggle_a", "Mode A: March", "Modo A: Marcha"));
            list.Add(E("ui.exp_cinematic.intro_toggle_b", "Mode B: Batida", "Modo B: Batida"));
            list.Add(E("ui.exp_cinematic.exploring_a_badge", "EXPLORING · MARCH", "EXPLORANDO · MARCHA"));
            list.Add(E("ui.exp_cinematic.exploring_b_badge", "EXPLORING · FORAGE", "EXPLORANDO · BATIDA"));
            list.Add(E("ui.exp_cinematic.exploring_a_title", "Venturing into {0}", "Adentrándose en {0}"));
            list.Add(E("ui.exp_cinematic.exploring_b_title", "Sweeping {0}", "Registrando {0}"));
            list.Add(E("ui.exp_cinematic.exploring_a_body", "The landing party adjusts their packs and pushes deeper into the terrain...", "La partida ajusta las mochilas y avanza hacia el interior del terreno..."));
            list.Add(E("ui.exp_cinematic.exploring_b_body", "The scouts fan out across the perimeter, combing for supplies before anything spots them...", "Los exploradores se dispersan por el perímetro buscando suministros antes de ser vistos..."));
            list.Add(E("ui.exp_cinematic.scavenge_search", "SEARCHING", "BUSCANDO"));
            list.Add(E("ui.exp_cinematic.scavenge_found", "DISCOVERY", "HALLAZGO"));
        }
    }
}
