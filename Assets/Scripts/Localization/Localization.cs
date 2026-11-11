using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Localización centralizada. El inglés es el idioma por defecto y el español
    /// queda incluido como segundo idioma. Los textos se pueden sobrescribir con
    /// el asset LocalizationDatabase sin tocar código.
    /// </summary>
    public static class Localization
    {
        public static GameLanguage CurrentLanguage { get; private set; } = GameLanguage.English;
        public static event Action LanguageChanged;

        private static readonly Dictionary<string, LocalizationEntry> entries = new Dictionary<string, LocalizationEntry>();

        // Etiquetas de sistema que deben seguir a la build aunque el asset de
        // localización venga de una fase anterior.
        private static readonly HashSet<string> SystemKeys = new HashSet<string>
        {
            "ui.phase",
            "ui.help",
            "ui.debug.title",
            "log.hint",
            "menu.title",
            "menu.subtitle",
            "menu.tagline",
            "menu.new_game",
            "menu.new_game_sub",
            "menu.continue",
            "menu.settings",
            "menu.settings_sub",
            "menu.quit",
            "menu.quit_sub",
            "menu.no_save",
            "menu.save_info",
            "menu.version",
            "menu.quick_lang",
            "settings.title",
            "settings.language",
            "settings.master_volume",
            "settings.music_volume",
            "settings.sfx_volume",
            "settings.fullscreen",
            "settings.reset_tutorials",
            "settings.reset_tutorials_done",
            "settings.close",
            "pause.title",
            "pause.resume",
            "pause.save",
            "pause.load",
            "pause.settings",
            "pause.main_menu",
            "pause.quit",
            "pause.saved_toast",
            "pause.loaded_toast",
            "pause.return_confirm",
            "ui.menu_button",
            "slots.title_manage",
            "slots.title_load",
            "slots.title_save",
            "slots.title_new",
            "slots.subtitle_load",
            "slots.subtitle_save",
            "slots.subtitle_new",
            "slots.active_indicator",
            "slots.active_prefix",
            "slots.slot_header",
            "slots.active_badge",
            "slots.empty",
            "slots.empty_desc",
            "slots.btn_load",
            "slots.btn_save",
            "slots.btn_overwrite",
            "slots.btn_new",
            "slots.btn_delete",
            "slots.close",
            "slots.meta_format",
            "slots.toast_saved",
            "slots.toast_loaded",
            "slots.toast_deleted",
            "slots.toast_autosave",
            "slots.autosave_toast",
            "slots.slot_format",
            "map.node.oceano_este.name",
            "map.node.oceano_este.desc",
            "custom.editor.role_default",
            "embark.random",
            "embark.no_traits",
            "embark.crew_member",
            "custom.prompt.title",
            "custom.prompt.subtitle",
            "custom.prompt.skip",
            "custom.prompt.edit",
            "embark.title",
            "embark.subtitle",
            "embark.ship_label",
            "embark.launch",
            "embark.traits_section",
            "embark.traits_hint"
        };

        static Localization()
        {
            ResetToDefaults();
        }

        public static void Initialize(LocalizationDatabase database)
        {
            ResetToDefaults();

            if (database == null || database.entries == null)
                return;

            foreach (LocalizationEntry entry in database.entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.key))
                    continue;

                entries[entry.key] = entry;
            }

            ApplySystemDefaults();
        }

        private static void ApplySystemDefaults()
        {
            foreach (LocalizationEntry entry in GetDefaultEntries())
            {
                if (entry != null && SystemKeys.Contains(entry.key))
                    entries[entry.key] = entry;
            }
        }

        public static void SetLanguage(GameLanguage language)
        {
            if (CurrentLanguage == language)
                return;

            CurrentLanguage = language;
            LanguageChanged?.Invoke();
        }

        public static string T(string key, params object[] args)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (!entries.TryGetValue(key, out LocalizationEntry entry))
                return args != null && args.Length > 0 ? SafeFormat(key, args) : key;

            string value = CurrentLanguage == GameLanguage.Spanish ? entry.spanish : entry.english;
            if (string.IsNullOrEmpty(value))
                value = string.IsNullOrEmpty(entry.english) ? entry.spanish : entry.english;
            if (string.IsNullOrEmpty(value))
                value = key;

            return args != null && args.Length > 0 ? SafeFormat(value, args) : value;
        }

        public static bool TryGetEntry(string key, out string english, out string spanish)
        {
            if (!string.IsNullOrEmpty(key) && entries.TryGetValue(key, out LocalizationEntry entry))
            {
                english = entry.english;
                spanish = entry.spanish;
                return true;
            }
            english = null;
            spanish = null;
            return false;
        }

        public static void SetEntry(string key, string english, string spanish)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (entries.TryGetValue(key, out LocalizationEntry existing))
            {
                existing.english = english;
                existing.spanish = spanish;
            }
            else
            {
                entries[key] = new LocalizationEntry { key = key, english = english, spanish = spanish };
            }
        }

        public static string LanguageLabel(GameLanguage language)
        {
            return language == GameLanguage.Spanish ? "ESPAÑOL" : "ENGLISH";
        }

        public static string RoomName(RoomType type)
        {
            return T($"room.{RoomId(type)}.name");
        }

        public static string RoomDescription(RoomType type)
        {
            return T($"room.{RoomId(type)}.desc");
        }

        public static string RoomShortLabel(RoomType type)
        {
            string name = RoomName(type);
            return string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpperInvariant();
        }

        public static string MapNodeName(MapNodeDefinition node)
        {
            if (node == null)
                return string.Empty;

            string key = $"map.node.{node.nodeId}.name";
            return entries.ContainsKey(key) ? T(key) : node.displayName;
        }

        public static string MapNodeDescription(MapNodeDefinition node)
        {
            if (node == null)
                return string.Empty;

            string key = $"map.node.{node.nodeId}.desc";
            return entries.ContainsKey(key) ? T(key) : node.description;
        }

        public static string BiomeName(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.name";
            return entries.ContainsKey(key) ? T(key) : biome.displayName;
        }

        public static string BiomeDescription(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.desc";
            return entries.ContainsKey(key) ? T(key) : biome.description;
        }

        public static string WindPatternName(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.name";
            return entries.ContainsKey(key) ? T(key) : pattern.patternName;
        }

        public static string WindPatternSubtitle(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.subtitle";
            return entries.ContainsKey(key) ? T(key) : pattern.dramaticSubtitle;
        }


        public static string TraitName(TraitDefinition trait)
        {
            if (trait == null)
                return string.Empty;

            string key = $"trait.{trait.id}.name";
            return entries.ContainsKey(key) ? T(key) : trait.displayName;
        }

        public static string TraitDescription(TraitDefinition trait)
        {
            if (trait == null)
                return string.Empty;

            string key = $"trait.{trait.id}.desc";
            return entries.ContainsKey(key) ? T(key) : trait.description;
        }

        public static string TraitName(TraitId id)
        {
            if (id == TraitId.None)
                return string.Empty;

            string key = $"trait.{id}.name";
            return entries.ContainsKey(key) ? T(key) : id.ToString();
        }

        public static List<LocalizationEntry> GetDefaultEntries()
        {
            List<LocalizationEntry> list = new List<LocalizationEntry>
            {
                // Menú Principal (Start Screen)
                E("menu.title", "SHIFTING WINDS", "SHIFTING WINDS"),
                E("menu.subtitle", "EXPEDITION ACROSS THE SKIES", "EXPEDICIÓN EN LOS CIELOS"),
                E("menu.new_game", "START EXPEDITION", "INICIAR PARTIDA"),
                E("menu.new_game_sub", "Begin a new voyage across the skies", "Comienza una nueva travesía celeste"),
                E("menu.continue", "LOAD EXPEDITION", "CARGAR PARTIDA"),
                E("menu.settings", "SETTINGS", "AJUSTES"),
                E("menu.settings_sub", "Language, audio and preferences", "Idioma, sonido y preferencias"),
                E("menu.quit", "QUIT GAME", "SALIR"),
                E("menu.quit_sub", "Close the game", "Cerrar el juego"),
                E("menu.no_save", "NO SAVED GAME", "SIN PARTIDA GUARDADA"),
                E("menu.save_info", "{0} • Turn {1} • {2} crew", "{0} • Turno {1} • {2} tripulantes"),
                E("menu.version", "v0.9.4 Prototype • Antigravity Engine", "v0.9.4 Prototipo • Antigravity Engine"),
                E("menu.tagline", "Sail the skies, guide your crew, and endure the shifting currents.", "Surca los cielos, guía a tu tripulación y sobrevive a las corrientes cambiantes."),
                E("menu.quick_lang", "ES / EN", "ES / EN"),

                // Ajustes (Settings Modal)
                E("settings.title", "SETTINGS", "AJUSTES"),
                E("settings.language", "Language", "Idioma"),
                E("settings.master_volume", "Master Volume", "Volumen Maestro"),
                E("settings.music_volume", "Music Volume", "Volumen de Música"),
                E("settings.sfx_volume", "Effects Volume", "Volumen de Efectos"),
                E("settings.fullscreen", "Fullscreen Mode", "Pantalla Completa"),
                E("settings.reset_tutorials", "Reset Tips & Tutorial", "Reiniciar Consejos de Ayuda"),
                E("settings.reset_tutorials_done", "Tutorial hints reset!", "¡Consejos reiniciados!"),
                E("settings.close", "BACK", "VOLVER"),

                // Pausa en Partida (In-Game Pause Modal)
                E("pause.title", "EXPEDITION PAUSED", "EXPEDICIÓN EN PAUSA"),
                E("pause.resume", "RESUME EXPEDITION", "CONTINUAR EXPEDICIÓN"),
                E("pause.save", "SAVE EXPEDITION", "GUARDAR PARTIDA"),
                E("pause.load", "LOAD EXPEDITION", "CARGAR PARTIDA"),
                E("pause.settings", "SETTINGS", "AJUSTES"),
                E("pause.main_menu", "RETURN TO MAIN MENU", "MENÚ PRINCIPAL"),
                E("pause.quit", "QUIT TO DESKTOP", "SALIR AL ESCRITORIO"),
                E("pause.saved_toast", "Expedition saved successfully!", "¡Partida guardada con éxito!"),
                E("pause.loaded_toast", "Expedition loaded successfully!", "¡Partida cargada con éxito!"),
                E("pause.return_confirm", "Any unsaved changes will be lost. Return to Main Menu?", "¿Volver al menú principal? Se perderá el progreso no guardado."),
                E("ui.menu_button", "MENU (ESC)", "MENÚ (ESC)"),

                // Ranuras de Guardado (4 Slots System)
                E("slots.title_manage", "SAVE SLOTS", "RANURAS DE GUARDADO"),
                E("slots.title_load", "LOAD EXPEDITION", "CARGAR PARTIDA"),
                E("slots.title_save", "SAVE EXPEDITION", "GUARDAR PARTIDA"),
                E("slots.title_new", "CHOOSE SAVE SLOT", "ELEGIR RANURA DE PARTIDA"),
                E("slots.subtitle_load", "Select a slot to continue your voyage.", "Selecciona una ranura para continuar tu expedición."),
                E("slots.subtitle_save", "Choose a slot to save your current progress.", "Elige una ranura donde guardar tu progreso actual."),
                E("slots.subtitle_new", "Choose which slot to start your new voyage in.", "Elige en qué ranura deseas iniciar tu nueva travesía."),
                E("slots.active_indicator", "Active: Slot {0}", "Ranura Activa en Juego: Ranura {0}"),
                E("slots.slot_header", "SLOT {0}", "RANURA {0}"),
                E("slots.active_badge", "ACTIVE", "ACTIVA"),
                E("slots.empty", "EMPTY SLOT", "RANURA VACÍA"),
                E("slots.empty_desc", "No voyage saved. Ready for a new expedition.", "Sin expedición guardada. Lista para una nueva travesía."),
                E("slots.btn_load", "LOAD", "CARGAR"),
                E("slots.btn_save", "SAVE HERE", "GUARDAR AQUÍ"),
                E("slots.btn_overwrite", "OVERWRITE", "SOBRESCRIBIR"),
                E("slots.btn_new", "NEW VOYAGE", "NUEVA PARTIDA"),
                E("slots.btn_delete", "DELETE", "BORRAR"),
                E("slots.close", "BACK", "VOLVER"),
                E("slots.active_prefix", "ACTIVE SLOT: ", "RANURA ACTIVA: "),
                E("slots.autosave_toast", "Auto-saved • Slot {0}", "Auto-guardado • Ranura {0}"),
                E("slots.slot_format", "Slot {0}: {1}", "Ranura {0}: {1}"),
                E("slots.meta_format", "Turn {0} • {1} Crew • Integrity {2}% • {3} Food • {4} Mat.", "Turno {0} • {1} Tripulantes • Casco {2}% • {3} Comida • {4} Mat."),
                E("slots.toast_saved", "Game saved to Slot {0}!", "¡Partida guardada en la Ranura {0}!"),
                E("slots.toast_loaded", "Slot {0} loaded successfully!", "¡Ranura {0} cargada con éxito!"),
                E("slots.toast_deleted", "Slot {0} deleted.", "Ranura {0} eliminada."),
                E("slots.toast_autosave", "Auto-saved to Slot {0} (Turn {1})", "Auto-guardado en Ranura {0} (Turno {1})"),

                E("ui.turn", "Turn {0}", "Turno {0}"),
                E("ui.food", "FOOD", "COMIDA"),
                E("ui.food.abbr", "FOD", "COM"),
                E("view.mode_exterior", "EXTERIOR FLIGHT MODE", "MODO NAVEGACIÓN EXTERIOR"),
                E("view.mode_xray", "INTERIOR X-RAY MODE", "MODO INTERIOR (RAYOS X)"),
                E("ui.material", "MATERIAL", "MATERIAL"),
                E("ui.material.abbr", "MAT", "MAT"),
                E("ui.people", "PEOPLE", "PERSONAS"),
                E("ui.people.abbr", "POP", "POB"),
                E("ui.morale", "MORALE", "MORAL"),
                E("ui.morale.abbr", "MOR", "MOR"),
                E("ui.integrity", "INTEGRITY", "INTEGRIDAD"),
                E("ui.integrity.abbr", "INT", "INT"),
                E("ui.phase", "ENDLESS FLIGHT", "VUELO SIN FIN"),
                E("ui.log", "LOG", "REGISTRO"),
                E("ui.log.history", "LOG", "HISTORIAL"),
                E("ui.log.history_title", "FLIGHT LOG", "REGISTRO DE VUELO"),
                E("ui.inspector.title", "CREW INSPECTOR", "INSPECTOR DE TRIPULANTE"),
                E("ui.inspector.close", "CLOSE", "CERRAR"),
                E("ui.log.empty", "No news yet.", "Sin novedades."),
                E("ui.advance", "ADVANCE TURN", "AVANZAR TURNO"),
                E("ui.rest", "REST", "DESCANSAR"),
                E("ui.unassign", "UNASSIGN", "QUITAR DE SALA"),
                E("ui.debug", "DEBUG (F1)", "DEBUG (F1)"),
                E("ui.carnet", "VIEW ID CARD", "VER CARNET"),
                E("ui.help", "Click or drag a crew token to a room.\nOpen MAP & WINDS to sail, land and loot nodes.\nCurrents shift every 3 turns; a route commits when you set sail.\nWhile landed, loot with 1-3 crew and take off before danger finds you.", "Clica o arrastra una ficha a una sala.\nAbre MAPA Y VIENTOS para navegar, aterrizar y saquear nodos.\nLas corrientes cambian cada 3 turnos; la ruta se compromete al zarpar.\nEn tierra, saquea con 1-3 tripulantes y despega antes de que llegue el peligro."),
                E("ui.help.button", "HOW TO PLAY", "CÓMO JUGAR"),
                E("ui.help.title", "HOW TO FLY", "CÓMO VOLAR"),
                E("ui.help.subtitle", "Keep the airship in the air for as long as you can.", "Mantén el dirigible en el aire todo lo que puedas."),
                E("ui.help.body", "Keep the airship flying. Assign crew to rooms, produce food, repair the hull and sail the winds for salvage.\n\nCrew who share a room build bonds. Friends lift morale and work better together.\n\nOpen MAP & WINDS to choose a route. Travel takes 2-4 turns and cannot be changed once you set sail.\n\nWhen you land, send 1-3 crew to loot. Traits change the outcome; danger may follow.\n\nPressure rises every {0} turns. Survive as long as you can and beat your best score.", "Mantén el dirigible volando. Asigna tripulantes a las salas, produce comida, repara el casco y navega los vientos en busca de botín.\n\nLos que comparten sala crean vínculos. Los amigos suben la moral y trabajan mejor juntos.\n\nAbre MAPA Y VIENTOS para elegir ruta. El viaje dura 2-4 turnos y no se puede cambiar al zarpar.\n\nAl aterrizar, envía a 1-3 tripulantes a saquear. Los rasgos cambian el desenlace; puede llegar el peligro.\n\nLa presión sube cada {0} turnos. Sobrevive todo lo que puedas y supera tu mejor marca."),
                E("ui.help.close", "GOT IT", "ENTENDIDO"),
                E("ui.threat", "PRESSURE", "PRESIÓN"),
                E("ui.threat.0", "CALM", "CALMA"),
                E("ui.threat.1", "STRAINED", "TENSA"),
                E("ui.threat.2", "HARSH", "DURA"),
                E("ui.threat.3", "SEVERE", "SEVERA"),
                E("ui.threat.4", "CRITICAL", "CRÍTICA"),
                E("ui.room.empty_title", "EMPTY SLOT", "HUECO VACÍO"),
                E("ui.room.empty_hint", "Click to build a room.", "Pulsa para construir una sala."),
                E("ui.room.available", "{0} rooms available.", "{0} salas disponibles."),
                E("ui.room.build", "BUILD", "CONSTRUIR"),
                E("ui.room.unassigned", "Unassigned · click or drag", "Sin asignar · clic o arrastra"),
                E("ui.room.beds_free", "Free beds · click or drag", "Camas libres · clic o arrastra"),
                E("ui.room.assigned", "Assigned: {0}", "Asignados: {0}"),
                E("ui.room.resting", "Resting: {0}", "Descansando: {0}"),
                E("ui.room.beds_status", "Beds {0}/{1} · rest +{2} energy", "Camas {0}/{1} · descanso +{2} energía"),
                E("ui.room.food_status", "Food +{0} / turn", "Comida +{0} / turno"),
                E("ui.room.no_cook", "No cook. Assign someone to produce.", "Sin cocinero. Asigna a alguien para producir."),
                E("ui.room.repair_status", "Hull repair +{0} / turn", "Reparación +{0} integridad / turno"),
                E("ui.room.no_mechanic", "No mechanic. Assign someone to repair.", "Sin mecánico. Asigna a alguien para reparar."),
                E("ui.room.recreation_status", "Morale +{0} · trauma -{1} / turn to assigned crew", "Ánimo +{0} · trauma -{1} / turno a los asignados"),
                E("ui.room.no_staff", "No staff. Assign someone to lift spirits.", "Sin personal. Asigna a alguien para animar al grupo."),
                E("ui.room.helm_pilot", "Pilot aboard · hull wear -{0}%", "Piloto a bordo · desgaste del casco -{0}%"),
                E("ui.room.no_pilot", "No pilot. The hull wears twice as fast.", "Sin piloto. El casco se desgasta el doble."),
                E("ui.room.repair_button", "REPAIR · {0}M", "REPARAR · {0}M"),
                E("ui.build.title", "BUILD ROOM", "CONSTRUIR SALA"),
                E("ui.build.subtitle", "Slot {0} · Materials available: {1}", "Hueco {0} · Material disponible: {1}"),
                E("ui.build.button", "BUILD", "CONSTRUIR"),
                E("ui.build.no_materials", "NOT ENOUGH MATERIAL", "FALTA MATERIAL"),
                E("ui.cost", "{0} MATERIAL", "{0} MATERIAL"),
                // Tooltips universales y estaciones de cubierta
                E("ui.tooltip.tag.interior", "INTERIOR ROOM", "SALA INTERIOR"),
                E("ui.tooltip.tag.deck", "DECK STATION", "ESTACIÓN DE CUBIERTA"),
                E("ui.tooltip.tag.bay", "AVAILABLE BAY", "BAHÍA DISPONIBLE"),
                E("ui.tooltip.bay_desc", "Structural hull frame space ready to construct a new room with Materials.", "Espacio en el armazón del casco preparado para construir una nueva sala con Materiales."),
                E("ui.tooltip.bay_effect", "{0} Materials in cargo", "{0} Materiales en almacén"),
                E("ui.tooltip.bay_crew", "No room built", "Sin sala construida"),
                E("ui.tooltip.bay_hint", "Click [+ BUILD] to select a room to construct.", "Pulsa en [+ CONSTRUIR] para elegir la sala a edificar."),
                E("ui.tooltip.lbl_effect", "Effect:", "Efecto:"),
                E("ui.tooltip.lbl_crew", "Crew:", "Dotación:"),
                E("ui.tooltip.crew_empty", "0/{0} (No crew assigned)", "0/{0} (Sin tripulación)"),
                E("ui.tooltip.crew_count", "{0}/{1} ({2})", "{0}/{1} ({2})"),
                E("ui.tooltip.hint_room", "Drag a crew member to assign or click to manage.", "Arrastra un tripulante para asignar o pulsa para gestionar."),
                E("ui.tooltip.hint_station", "Drag a crew member here to assign to this deck station.", "Arrastra un tripulante aquí para asignar a esta estación exterior."),
                E("ui.tooltip.helm_effect_on", "Hull wear -{0}% · Helmsman bonus active", "Desgaste del casco -{0}% · Bono Timonel activo"),
                E("ui.tooltip.helm_effect_off", "No helmsman · Hull suffers double wear", "Sin timonel · El casco sufre el doble de desgaste"),
                E("ui.tooltip.mast_effect_full", "Trimmed sails: -1 travel turn on long routes", "Velas optimizadas: -1 turno de travesía en rutas largas"),
                E("ui.tooltip.mast_effect_partial", "1 sailor at the rigging · Need 2 for full bonus", "1 marinero en el velamen · Se necesitan 2 para bono completo"),
                E("ui.tooltip.mast_effect_off", "No sailors at the mast", "Sin marineros en el mástil"),
                E("ui.tooltip.crows_effect_on", "Lookout on watch: +25% loot at salvage nodes", "Vigía en guardia: +25% botín en nodos de saqueo"),
                E("ui.tooltip.crows_effect_off", "No lookout · No early salvage spotting", "Sin vigía · No hay anticipación de recursos"),
                E("station.helm", "HELM", "TIMÓN"),
                E("station.mast", "MAST", "MÁSTIL"),
                E("station.crow_nest", "LOOKOUT", "VIGÍA"),
                E("ui.carnet.title", "CREW ID CARD", "CARNET DE TRIPULANTE"),
                E("ui.carnet.assignment", "Assignment: {0}", "Asignación: {0}"),
                E("ui.carnet.traits", "TRAITS\n{0}", "RASGOS\n{0}"),
                E("ui.carnet.no_traits", "No traits", "Sin rasgos"),
                E("ui.carnet.relations", "BONDS\n{0}", "VÍNCULOS\n{0}"),
                E("ui.carnet.no_bonds", "No strong bonds yet.", "Aún no hay vínculos fuertes."),
                E("ui.carnet.hunger", "HUNGER", "HAMBRE"),
                E("ui.carnet.energy", "ENERGY", "ENERGÍA"),
                E("ui.carnet.morale", "MORALE", "ÁNIMO"),
                E("ui.carnet.health", "HEALTH", "SALUD"),
                E("ui.carnet.rest", "REST", "DESCANSAR"),
                E("ui.carnet.unassign", "UNASSIGN", "QUITAR DE SALA"),
                E("ui.carnet.close", "CLOSE", "CERRAR"),
                E("ui.debug.title", "DEBUG · TOOLS", "DEBUG · HERRAMIENTAS"),
                E("ui.debug.food", "+10 FOOD", "+10 COMIDA"),
                E("ui.debug.material", "+20 MATERIAL", "+20 MATERIAL"),
                E("ui.debug.recruit", "RECRUIT", "RECLUTAR"),
                E("ui.debug.heal", "HEAL ALL", "CURAR A TODOS"),
                E("ui.debug.damage", "DAMAGE HULL -20", "DAÑAR CASCO -20"),
                E("ui.debug.repair", "REPAIR HULL +20", "REPARAR CASCO +20"),
                E("ui.debug.kill", "KILL SELECTED", "MATAR SELECCIONADO"),
                E("ui.debug.defeat", "FORCE DEFEAT", "FORZAR DERROTA"),
                E("ui.debug.note", "Test shortcuts. F1 or ESC to close.", "Atajos de prueba. F1 o ESC para cerrar."),
                E("ui.debug.language", "LANGUAGE: {0}", "IDIOMA: {0}"),
                E("ui.debug.event", "TRIGGER EVENT", "LANZAR EVENTO"),
                E("ui.map", "MAP & WINDS", "MAPA Y VIENTOS"),
                E("ui.map.traveling", "TRAVELING · {0}", "VIAJANDO · {0}"),
                E("ui.map.landed", "LANDED · LOOT", "ATERRIZADO · SAQUEAR"),
                E("ui.map.title", "WINDS & ROUTES", "VIENTOS Y RUTAS"),
                E("ui.map.subtitle", "Currents shift every {0} turns. A route is committed once you set sail.", "Las corrientes cambian cada {0} turnos. La ruta se compromete al zarpar."),
                E("ui.map.status.anchored", "Anchored at {0}. Currents shift in {1} turns.", "Anclados en {0}. Las corrientes cambian en {1} turnos."),
                E("ui.map.status.traveling", "Under way to {0} · {1} turns left.", "En camino a {0} · quedan {1} turnos."),
                E("ui.map.status.landed", "Landed at {0}. The ship is exposed.", "Aterrizados en {0}. La nave está expuesta."),
                E("ui.map.routes", "ACTIVE CURRENTS", "CORRIENTES ACTIVAS"),
                E("ui.map.route", "{0} · {1} turns", "{0} · {1} turnos"),
                E("ui.map.sail", "SET SAIL", "ZARPAR"),
                E("ui.map.loot", "LOOT", "SAQUEAR"),
                E("ui.map.takeoff", "TAKE OFF", "DESPEGAR"),
                E("ui.map.close", "CLOSE", "CERRAR"),
                E("ui.map.no_route", "No active current to this node.", "No hay corriente activa a este nodo."),
                E("ui.map.current", "CURRENT", "ACTUAL"),
                E("ui.map.charges", "{0}/{1} salvage", "{0}/{1} saqueo"),
                E("ui.map.no_salvage", "NO SALVAGE", "SIN SAQUEO"),
                E("ui.map.node_travel", "Travel: {0} turns", "Viaje: {0} turnos"),
                E("ui.map.node_loot", "Base haul: Food {0} · Material {1}", "Botín base: Comida {0} · Material {1}"),
                E("ui.map.node_info", "{0}/{1} salvage · Base haul: Food {2} · Material {3}", "{0}/{1} saqueo · Botín base: Comida {2} · Material {3}"),
                E("ui.map.landed_hint", "Take off before setting sail.", "Despega antes de zarpar."),
                E("ui.map.traveling_hint", "The route is committed. Finish the journey first.", "La ruta está comprometida. Termina el viaje primero."),
                E("ui.location", "LOCATION", "UBICACIÓN"),
                E("ui.location.traveling", "{0} · {1} turns", "{0} · {1} turnos"),
                E("ui.location.landed", "{0} · LANDED", "{0} · ATERRIZADO"),
                E("ui.loot.title", "LOOTING PARTY", "PARTIDA DE SAQUEO"),
                E("ui.loot.node", "Salvaging: {0}", "Saqueando: {0}"),
                E("ui.loot.info", "Salvage left: {0}/{1} · Base haul: Food {2} · Material {3}", "Saqueo restante: {0}/{1} · Botín base: Comida {2} · Material {3}"),
                E("ui.loot.hint", "Select 1-{0} crew. Traits change the outcome; injuries are possible.", "Selecciona 1-{0} tripulantes. Los rasgos cambian el desenlace; puede haber heridos."),
                E("ui.loot.selected", "{0}/{1} selected", "{0}/{1} seleccionados"),
                E("ui.loot.confirm", "SEND THE PARTY", "ENVIAR LA PARTIDA"),
                E("ui.loot.cancel", "CANCEL", "CANCELAR"),
                E("ui.loot.close", "CLOSE", "CERRAR"),
                E("ui.loot.no_charges", "This node has no salvage left.", "Este nodo no tiene saqueo."),
                E("ui.loot.row_meta", "{0} · Health {1}", "{0} · Salud {1}"),
                E("ui.event.category.ship", "SHIP EVENT", "EVENTO DE LA NAVE"),
                E("ui.event.category.loot", "LOOTING", "SAQUEO"),
                E("ui.event.category.danger", "DANGER", "PELIGRO"),
                E("ui.event.category.relationship", "RELATIONSHIP DRAMA", "GIRO DE RELACIÓN"),
                E("ui.event.category.production", "PRODUCTION", "PRODUCCIÓN"),
                E("ui.event.category.world", "WORLD EVENT", "EVENTO DEL MUNDO"),
                E("ui.relations", "RELATIONS", "RELACIONES"),
                E("ui.relations.title", "CREW RELATIONS", "RELACIONES DE LA TRIPULACIÓN"),
                E("ui.relations.subtitle", "Crew who share a room grow closer or further apart. Friends lift morale; rivals drag it down.", "Los tripulantes que comparten sala se acercan o se distancian. Los amigos suben la moral; los rivales la hunden."),
                E("ui.relations.empty", "Not enough crew to compare.", "No hay suficientes tripulantes para comparar."),
                E("ui.relations.enemies", "ENEMIES", "ENEMIGOS"),
                E("ui.relations.rivals", "RIVALS", "RIVALES"),
                E("ui.relations.neutral", "NEUTRAL", "NEUTRAL"),
                E("ui.relations.friends", "FRIENDS", "AMIGOS"),
                E("ui.relations.love", "LOVE", "AMOR"),
                E("ui.relations.sharing", " · sharing a room", " · comparten sala"),
                E("ui.relations.close", "CLOSE", "CERRAR"),
                E("ui.event.hint", "Choose how the crew responds. A matching trait changes the outcome.", "Elige cómo responde la tripulación. Un rasgo compatible cambia el desenlace."),
                E("ui.event.continue", "CONTINUE", "CONTINUAR"),
                E("ui.event.trait_ready", "TRAIT · {0} — {1}", "RASGO · {0} — {1}"),
                E("ui.event.trait_missing", "TRAIT · {0} — no crew aboard", "RASGO · {0} — nadie a bordo"),
                E("ui.event.trait_missing_party", "TRAIT · {0} — not in the party", "RASGO · {0} — no está en la partida"),
                E("ui.event.plain", "NO TRAIT CHECK", "SIN CONTROL DE RASGO"),
                E("ui.event.no_bed", "NO FREE BUNK", "SIN LITERA LIBRE"),
                E("ui.event.no_survivors", "NO SURVIVORS LEFT", "NO QUEDAN SUPERVIVIENTES"),
                E("ui.event.no_food", "NOT ENOUGH FOOD", "COMIDA INSUFICIENTE"),
                E("ui.event.no_materials", "NOT ENOUGH MATERIALS", "MATERIALES INSUFICIENTES"),
                E("ui.event.no_stat", "{0} {1}+ REQUIRED", "REQUIERE {0} {1}+"),
                E("ui.event.outcome", "OUTCOME", "DESENLACE"),
                E("ui.event.effects", "EFFECTS", "EFECTOS"),
                E("ui.gameover.title", "RUN OVER", "FIN DE LA PARTIDA"),
                E("ui.gameover.turns", "Turns survived: {0}", "Turnos sobrevividos: {0}"),
                E("ui.gameover.summary", "RUN SUMMARY", "RESUMEN DE LA PARTIDA"),
                E("ui.gameover.stats", "Nodes: {0} · Events: {1} · Loot runs: {2}\nRecruited: {3} · Lost: {4} · Pressure: {5}", "Nodos: {0} · Eventos: {1} · Saqueos: {2}\nReclutados: {3} · Perdidos: {4} · Presión: {5}"),
                E("ui.gameover.score", "Score: {0}", "Puntuación: {0}"),
                E("ui.gameover.best", "Best: {0}", "Mejor: {0}"),
                E("ui.gameover.new_best", "NEW BEST · {0}", "¡NUEVO RÉCORD! · {0}"),
                E("ui.gameover.restart", "RESTART", "REINICIAR"),
                E("ui.gameover.crew_dead", "The whole crew is dead.", "Toda la tripulación ha muerto."),
                E("ui.gameover.hull_broken", "The hull gave way and the airship went down.", "El casco se ha partido y el dirigible ha caído."),
                E("ui.gameover.ended", "The run is over.", "Fin de la partida."),
                E("assignment.deck", "On deck", "En cubierta"),
                E("room.slot", "Slot {0}", "Hueco {0}"),
                E("room.helm.name", "Helm", "Timón"),
                E("room.helm.desc", "Navigation. A pilot reduces hull wear.", "Navegación. Un piloto reduce el desgaste del casco."),
                E("room.beds.name", "Bunks", "Camarotes"),
                E("room.beds.desc", "Beds and rest. Sets crew capacity.", "Camas y descanso. Marca el tope de tripulación."),
                E("room.kitchen.name", "Kitchen", "Cocina"),
                E("room.kitchen.desc", "Produces Food based on crew Strength and efficiency.", "Produce Comida según la Fuerza y la eficiencia de los asignados."),
                E("room.workshop.name", "Workshop", "Taller"),
                E("room.workshop.desc", "Repairs the hull. A Handy crew member is more effective.", "Repara el casco. Manitas mejora la reparación."),
                E("room.recreation.name", "Rec Room", "Recreación"),
                E("room.recreation.desc", "Restores Morale for assigned crew and a little for everyone.", "Recupera Ánimo de los asignados y un poco del grupo."),
                E("room.exterior_helm.name", "Helm (Deck)", "Timón (Cubierta)"),
                E("room.exterior_helm.desc", "Deck helm. A helmsman reduces hull wear and navigates shifting winds.", "Timón en cubierta. Un piloto reduce el desgaste del casco y sortea las corrientes."),
                E("room.mast.name", "Mast", "Mástil"),
                E("room.mast.desc", "Mast and rigging. Up to 2 sailors handle sails and speed up travel.", "Mástil y aparejos. Hasta 2 marineros operan el velamen y aceleran la navegación."),
                E("room.crow_nest.name", "Crow's Nest", "Vigía"),
                E("room.crow_nest.desc", "Lookout aloft. Scans the skies, warns of hazards, and spots valuable loot.", "Puesto de vigía en lo alto. Otea el horizonte, anticipa peligros y descubre mejor botín."),
                E("log.lookout_bonus", "The lookout spots hidden supplies (+{0} Food, +{1} Materials).", "El vigía avista suministros ocultos (+{0} Comida, +{1} Materiales)."),
                E("log.mast_boost", "Trimmed sails at the mast shorten travel by 1 turn.", "Las velas desplegadas en el mástil acortan el viaje en 1 turno."),
                E("map.node.nest.name", "The Nest", "El Nido"),
                E("map.node.nest.desc", "The crew's safe anchorage. There is nothing worth salvaging here.", "El anclaje seguro de la tripulación. No hay nada que saquear aquí."),
                E("map.node.ashfall.name", "Ashfall", "Ceniza"),
                E("map.node.ashfall.desc", "A buried town under gray ash. Tools and scrap in equal measure.", "Un pueblo enterrado bajo ceniza gris. Herramientas y chatarra a partes iguales."),
                E("map.node.greenhouse.name", "Greenhouse", "Invernadero"),
                E("map.node.greenhouse.desc", "Cracked glass and dead vines, but the seed vault might still hold.", "Cristales rotos y enredaderas muertas, pero la cámara de semillas podría guardar algo."),
                E("map.node.narrows.name", "The Narrows", "El Estrecho"),
                E("map.node.narrows.desc", "A canyon choked with wrecked convoy trucks.", "Un cañón atascado de camiones de convoy destrozados."),
                E("map.node.scrapyard.name", "Scrapyard", "El Desguace"),
                E("map.node.scrapyard.desc", "A mountain of rusted machinery and stripped hulls.", "Una montaña de maquinaria oxidada y cascos desguazados."),
                E("map.node.deadlake.name", "Dead Lake", "Lago Muerto"),
                E("map.node.deadlake.desc", "A dry lakebed dotted with sunken boats and old camps.", "Un lecho seco salpicado de barcas hundidas y campamentos viejos."),
                E("trait.Manitas.name", "Handy", "Manitas"),
                E("trait.Manitas.desc", "Repairs the hull 50% faster in the Workshop.", "Repara el casco un 50% más rápido en el Taller."),
                E("trait.Gymrat.name", "Gym Rat", "Gymrat"),
                E("trait.Gymrat.desc", "Works 20% faster in the Kitchen and Workshop.", "Trabaja un 20% más rápido en Cocina y Taller."),
                E("trait.Optimista.name", "Optimist", "Optimista"),
                E("trait.Optimista.desc", "+3 morale each turn.", "+3 de ánimo cada turno."),
                E("trait.Pesimista.name", "Pessimist", "Pesimista"),
                E("trait.Pesimista.desc", "-3 morale each turn.", "-3 de ánimo cada turno."),
                E("trait.Impulsivo.name", "Impulsive", "Impulsivo"),
                E("trait.Impulsivo.desc", "Acts before thinking in events. Often finds more loot — and more trouble.", "Actúa antes de pensar en los eventos. A menudo encuentra más botín... y más problemas."),
                E("trait.Naturalista.name", "Naturalist", "Naturalista"),
                E("trait.Naturalista.desc", "Reads weather and finds food in events. Will improve looting in forests and farms.", "Lee el tiempo y encuentra comida en los eventos. Mejorará el saqueo en bosques y granjas."),
                E("trait.Introvertido.name", "Introvert", "Introvertido"),
                E("trait.Introvertido.desc", "Bonds slowly with roommates, but keeps a cool head in social events.", "Crea vínculos despacio con sus compañeros, pero mantiene la cabeza fría en eventos sociales."),
                E("trait.Extrovertido.name", "Extrovert", "Extrovertido"),
                E("trait.Extrovertido.desc", "Bonds quickly with roommates and shines in social events.", "Crea vínculos rápido con sus compañeros y brilla en eventos sociales."),

                // Eventos de Fase 2. Los textos se resuelven por clave para que
                // el contenido también exista en inglés y español.
                E("event.storm.title", "A Storm Front", "Frente de tormenta"),
                E("event.storm.desc", "Black clouds churn ahead. The airship groans as the wind tears at the hull.", "Nubes negras se arremolinan delante. El dirigible cruje mientras el viento azota el casco."),
                E("event.storm.opt1.label", "Brace the hull", "Reforzar el casco"),
                E("event.storm.opt1.trait", "{0} crawls along the struts and lashes the seams tight. The storm leaves its mark, but the hull holds.", "{0} recorre los puntales y ata las juntas con fuerza. La tormenta deja su marca, pero el casco aguanta."),
                E("event.storm.opt1.default", "The crew ties down what it can, but a seam bursts under the pressure.", "La tripulación asegura lo que puede, pero una junta revienta por la presión."),
                E("event.storm.opt2.label", "Ride the high winds", "Subir a la corriente alta"),
                E("event.storm.opt2.trait", "{0} reads the clouds and finds a gap in the front. The ship slips through almost untouched.", "{0} lee las nubes y encuentra un hueco en el frente. La nave se cuela casi intacta."),
                E("event.storm.opt2.default", "The helm fights the wind blindly. The hull takes a beating.", "El timón lucha contra el viento a ciegas. El casco recibe una paliza."),
                E("event.storm.opt3.label", "Lighten the load", "Aligerar la carga"),
                E("event.storm.opt3.default", "Crates go overboard to gain height. The storm passes, but the supplies are gone.", "Las cajas caen al vacío para ganar altura. La tormenta pasa, pero los suministros se han ido."),

                E("event.crate.title", "A Crate in the Rigging", "Una caja en el aparejo"),
                E("event.crate.desc", "A sealed supply crate is tangled in the ropes. The markings washed away long ago.", "Una caja de suministros sellada está enredada en las cuerdas. Las marcas se borraron hace mucho."),
                E("event.crate.opt1.label", "Pry it open now", "Forzarla ahora"),
                E("event.crate.opt1.trait", "{0} rips the lid off before anyone can stop it. The crate is full of tools — and a sharp surprise.", "{0} arranca la tapa antes de que nadie pueda evitarlo. La caja está llena de herramientas... y de una sorpresa cortante."),
                E("event.crate.opt1.default", "The crew works the lid open carefully. Useful scraps inside.", "La tripulación abre la tapa con cuidado. Dentro hay restos útiles."),
                E("event.crate.opt2.label", "Winch it onto the deck", "Subirla con el cabrestante"),
                E("event.crate.opt2.trait", "{0} secures the crate with a proper harness. Everything inside survives the trip.", "{0} asegura la caja con un arnés adecuado. Todo lo que hay dentro sobrevive al viaje."),
                E("event.crate.opt2.default", "The crate swings wildly and cracks against the hull. Half the contents are lost.", "La caja oscila sin control y choca contra el casco. Se pierde la mitad del contenido."),
                E("event.crate.opt3.label", "Cut it loose", "Cortar las cuerdas"),
                E("event.crate.opt3.default", "The crate vanishes into the clouds. The crew breathes easier.", "La caja desaparece entre las nubes. La tripulación respira más tranquila."),

                E("event.signal.title", "A Distress Signal", "Una señal de socorro"),
                E("event.signal.desc", "A cracked relay repeats the same coordinates. Someone down there is still alive.", "Un repetidor agrietado repite las mismas coordenadas. Alguien ahí abajo sigue vivo."),
                E("event.signal.opt1.label", "Answer the call", "Responder a la llamada"),
                E("event.signal.opt1.trait", "{0} talks the survivor through the wreckage. They climb aboard with a shaky smile.", "{0} guía al superviviente entre los restos. Sube a bordo con una sonrisa temblorosa."),
                E("event.signal.opt1.default", "The crew follows the signal and finds a survivor. There is barely room, but no one is left behind.", "La tripulación sigue la señal y encuentra a un superviviente. Apenas hay sitio, pero nadie se queda atrás."),
                E("event.signal.opt2.label", "Broadcast a warning", "Emitir una advertencia"),
                E("event.signal.opt2.trait", "{0} keeps the channel open and lifts the crew's spirits with a steady voice.", "{0} mantiene abierto el canal y anima a la tripulación con una voz firme."),
                E("event.signal.opt2.default", "The warning goes out, but the silence afterward weighs on everyone.", "La advertencia se emite, pero el silencio posterior pesa sobre todos."),
                E("event.signal.opt3.label", "Stay silent", "Mantener silencio"),
                E("event.signal.opt3.trait", "{0} turns the radio off. They have heard too many traps dressed as rescue.", "{0} apaga la radio. Ha oído demasiadas trampas disfrazadas de rescate."),
                E("event.signal.opt3.default", "The signal fades behind the clouds. Nobody says what they are thinking.", "La señal se desvanece tras las nubes. Nadie dice lo que piensa."),

                E("event.fire.title", "Fire in the Galley", "Fuego en la cocina"),
                E("event.fire.desc", "Grease has caught fire in the Kitchen. Smoke crawls along the ceiling.", "La grasa se ha incendiado en la cocina. El humo trepa por el techo."),
                E("event.fire.opt1.label", "Smother it with wet cloth", "Sofocarlo con tela húmeda"),
                E("event.fire.opt1.trait", "{0} cuts off the air and beats the flames down. The Kitchen survives.", "{0} corta el aire y sofoca las llamas. La cocina sobrevive."),
                E("event.fire.opt1.default", "The crew throws water and cloth at the flames. The fire dies, but the stores are ruined.", "La tripulación lanza agua y tela a las llamas. El fuego muere, pero los víveres están arruinados."),
                E("event.fire.opt2.label", "Dump the burning stores", "Tirar los víveres ardiendo"),
                E("event.fire.opt2.default", "The burning shelves go out the hatch. The crew is safe, but dinner is gone.", "Los estantes en llamas salen por la escotilla. La tripulación está a salvo, pero la cena se ha ido."),
                E("event.fire.opt3.label", "Fight it bare-handed", "Luchar a mano limpia"),
                E("event.fire.opt3.trait", "{0} charges into the smoke and drags the burning barrel out. The crew cheers.", "{0} entra en el humo y saca el barril ardiendo. La tripulación vitorea."),
                E("event.fire.opt3.default", "The crew fights the fire with whatever is at hand. It costs them.", "La tripulación lucha contra el fuego con lo que tiene a mano. Les cuesta caro."),

                E("event.nightmares.title", "Night Terrors", "Pesadillas"),
                E("event.nightmares.desc", "A scream cuts through the night. Someone is reliving the fall of the old world.", "Un grito corta la noche. Alguien revive la caída del viejo mundo."),
                E("event.nightmares.opt1.label", "Sit with them until dawn", "Quedarse con ellos hasta el amanecer"),
                E("event.nightmares.opt1.trait", "{0} sits beside them and talks about the day the winds changed. The shaking stops.", "{0} se sienta a su lado y habla del día en que cambiaron los vientos. El temblor se detiene."),
                E("event.nightmares.opt1.default", "The crew takes turns keeping watch. Nobody sleeps well.", "La tripulación hace turnos de vigilancia. Nadie duerme bien."),
                E("event.nightmares.opt2.label", "Let them cope alone", "Dejar que lo superen solos"),
                E("event.nightmares.opt2.trait", "{0} knows better than to crowd them. By morning, they are steady again.", "{0} sabe que no debe agobiarlos. Por la mañana, vuelven a estar estables."),
                E("event.nightmares.opt2.default", "The sobbing stops eventually. The silence is worse.", "El llanto cesa con el tiempo. El silencio es peor."),
                E("event.nightmares.opt3.label", "Wake everyone for cards", "Despertar a todos para jugar a las cartas"),
                E("event.nightmares.opt3.trait", "{0} deals the cards and starts a ridiculous story. Laughter breaks the tension.", "{0} reparte las cartas y empieza una historia absurda. La risa rompe la tensión."),
                E("event.nightmares.opt3.default", "The game starts badly and ends worse. Everyone goes back to bed tired.", "La partida empieza mal y acaba peor. Todos vuelven a la cama cansados."),

                E("event.farm.title", "Ruined Fields", "Campos en ruinas"),
                E("event.farm.desc", "A dead farm drifts below the airship. There might be something left in the silos.", "Una granja muerta pasa bajo el dirigible. Puede que quede algo en los silos."),
                E("event.farm.opt1.label", "Send a foraging party", "Enviar un grupo de búsqueda"),
                E("event.farm.opt1.trait", "{0} finds a dry silo under the ash and fills every sack they can haul.", "{0} encuentra un silo seco bajo la ceniza y llena todos los sacos que pueden cargar."),
                E("event.farm.opt1.default", "The party comes back with a few edible roots and a lot of ash.", "El grupo vuelve con unas pocas raíces comestibles y mucha ceniza."),
                E("event.farm.opt2.label", "Strip the sheds for parts", "Desmantelar los cobertizos"),
                E("event.farm.opt2.trait", "{0} tears the old machinery apart and hauls back a full load of scrap.", "{0} desmonta la vieja maquinaria y trae una carga completa de chatarra."),
                E("event.farm.opt2.default", "The sheds are already picked clean. The crew wastes the day searching.", "Los cobertizos ya están vacíos. La tripulación pierde el día buscando."),
                E("event.farm.opt3.label", "Keep flying", "Seguir volando"),
                E("event.farm.opt3.default", "The farm disappears behind the clouds. The crew saves its strength.", "La granja desaparece tras las nubes. La tripulación ahorra fuerzas."),

                E("event.argument.title", "A Heated Argument", "Una discusión acalorada"),
                E("event.argument.desc", "Two crew members are shouting over a spilled ration. The whole deck is watching.", "Dos tripulantes gritan por una ración derramada. Toda la cubierta mira."),
                E("event.argument.opt1.label", "Step in and mediate", "Intervenir y mediar"),
                E("event.argument.opt1.trait", "{0} gets both of them talking instead of shouting. The ration is forgotten.", "{0} consigue que ambos hablen en vez de gritar. La ración queda olvidada."),
                E("event.argument.opt1.default", "The crew separates them before someone throws a punch. Nothing is settled.", "La tripulación los separa antes de que alguien lance un puñetazo. Nada queda resuelto."),
                E("event.argument.opt2.label", "Let them settle it", "Dejar que lo resuelvan"),
                E("event.argument.opt2.trait", "{0} lets them shout it out, then drags both to the galley. It works.", "{0} deja que griten, luego arrastra a los dos a la cocina. Funciona."),
                E("event.argument.opt2.default", "The argument ends with a split lip and a cold silence.", "La discusión acaba con un labio partido y un silencio gélido."),
                E("event.argument.opt3.label", "Take away the ration", "Quitarles la ración"),
                E("event.argument.opt3.trait", "{0} coldly reminds them what real hunger feels like. The fight stops, but nobody thanks them.", "{0} les recuerda con frialdad lo que es el hambre de verdad. La pelea termina, pero nadie se lo agradece."),
                E("event.argument.opt3.default", "The punishment shames them both. The deck stays quiet.", "El castigo avergüenza a ambos. La cubierta queda en silencio."),

                E("event.breakup.title", "Dramatic Breakup: {0} & {1}", "Ruptura Dramática: {0} y {1}"),
                E("event.breakup.desc", "A heartbreaking confrontation shatters the bond between {0} and {1}. What was once deep love collapses under the relentless pressure of the voyage.", "Una confrontación desgarradora estalla entre {0} y {1}. Lo que antes era un amor apasionado se derrumba ante la brutal presión del viaje."),
                E("event.breakup.opt1.label", "Mediate with emotional care", "Mediar con empatía emocional"),
                E("event.breakup.opt1.trait", "{0} intervenes with gentle wisdom. The couple steps back before hatred takes hold, parting ways with quiet sadness.", "{0} interviene con templanza y sabiduría. La pareja se separa con tristeza antes de que el odio los consuma."),
                E("event.breakup.opt1.default", "The clumsy attempt at mediation backfires. They turn on each other with open fury, swearing lifelong hatred.", "El torpe intento de mediación fracasa. Estallan en cólera y se declaran enemigos a muerte."),
                E("event.breakup.opt2.label", "Order an immediate separation", "Ordenar separación inmediata de salas"),
                E("event.breakup.opt2.trait", "{0} enforces order swiftly. Bitter rivalry replaces their shared affection.", "{0} impone orden con rapidez. Una fría rivalidad sustituye su antiguo afecto."),
                E("event.breakup.opt2.default", "They withdraw into sullen hostility. Cold rivalry takes root.", "Se repliegan con hostilidad. Una distante rivalidad se instala entre ambos."),

                E("event.hate_to_love.title", "From Hate to Love: {0} & {1}", "Del Odio al Amor: {0} y {1}"),
                E("event.hate_to_love.desc", "Trapped together resolving a catastrophic malfunction, an unexpected spark ignites between {0} and {1}. Their hostility transforms into overpowering passion.", "Atrapados juntos resolviendo una avería catastrófica, una chispa inesperada salta entre {0} y {1}. Su enemistad se transforma de golpe en una pasión arrolladora."),
                E("event.hate_to_love.opt1.label", "Surrender to the newfound passion", "Entregarse a la pasión repentina"),
                E("event.hate_to_love.opt1.trait", "{0} celebrates their unexpected union. The crew is stunned, but love has conquered hostility!", "{0} celebra su inesperada unión. ¡La tripulación queda asombrada ante este amor apasionado!"),
                E("event.hate_to_love.opt1.default", "Past grievances dissolve completely. They fall deeply and passionately in love!", "Los viejos rencores se desvanecen por completo. ¡Han caído en un amor ciego y apasionado!"),
                E("event.hate_to_love.opt2.label", "Channel the energy into camaraderie", "Canalizar la energía en pura camaradería"),
                E("event.hate_to_love.opt2.trait", "{0} turns their intensity into productive teamwork. They emerge as firm, trusted friends.", "{0} canaliza la energía hacia el trabajo en equipo. Salen de allí como sólidos amigos de confianza."),
                E("event.hate_to_love.opt2.default", "They acknowledge mutual respect. Their feud ends and a solid friendship begins.", "Reconocen su respeto mutuo. La enemistad termina y nace una amistad sincera."),

                E("event.stowaway.title", "A Stowaway", "Un polizón"),
                E("event.stowaway.desc", "A thin stranger crawls out of the cargo hold. They look more hungry than dangerous.", "Un desconocido flaco sale del depósito de carga. Parece más hambriento que peligroso."),
                E("event.stowaway.opt1.label", "Give them a bunk", "Darles una litera"),
                E("event.stowaway.opt1.trait", "{0} shares a blanket and a few stories. By morning, the stranger is one of the crew.", "{0} comparte una manta y unas historias. Por la mañana, el desconocido es uno más."),
                E("event.stowaway.opt1.default", "The stranger gets a bunk and a ration. The crew watches them all night.", "El desconocido recibe una litera y una ración. La tripulación lo vigila toda la noche."),
                E("event.stowaway.opt2.label", "Share a meal and let them go", "Compartir comida y dejarlos marchar"),
                E("event.stowaway.opt2.trait", "{0} packs a ration and a kind word. The stranger leaves lighter, and so does the crew.", "{0} prepara una ración y una palabra amable. El desconocido se va más ligero, y la tripulación también."),
                E("event.stowaway.opt2.default", "The stranger eats quickly and slips away with a nod. The crew feels the loss.", "El desconocido come rápido y se marcha con un gesto. La tripulación siente la pérdida."),
                E("event.stowaway.opt3.label", "Search them for supplies", "Registrarles en busca de suministros"),
                E("event.stowaway.opt3.trait", "{0} finds a hidden tool roll, then lets the stranger keep their boots. Nobody argues.", "{0} encuentra un rollo de herramientas escondido y deja que el desconocido se quede con sus botas. Nadie protesta."),
                E("event.stowaway.opt3.default", "The search turns ugly. There is little to show for it.", "El registro se vuelve feo. Apenas hay nada que mostrar."),

                // Eventos de saqueo (Fase 3).
                E("event.loot_clinic.title", "The Ruined Clinic", "La clínica en ruinas"),
                E("event.loot_clinic.desc", "Dust and shattered glass. A few sealed cabinets might still hold something useful.", "Polvo y cristales rotos. Puede que algunas vitrinas selladas guarden algo útil."),
                E("event.loot_clinic.opt1.label", "Search the cabinets", "Registrar las vitrinas"),
                E("event.loot_clinic.opt1.trait", "{0} pries the cabinets open without breaking the seals. Bandages and pills — and a little food.", "{0} abre las vitrinas sin romper los sellos. Vendas, pastillas... y algo de comida."),
                E("event.loot_clinic.opt1.default", "The cabinets crumble at the touch. A few supplies survive.", "Las vitrinas se deshacen al tocarlas. Sobreviven unos pocos suministros."),
                E("event.loot_clinic.opt2.label", "Smash and grab", "Romper y coger"),
                E("event.loot_clinic.opt2.trait", "{0} kicks the cabinets apart and grabs everything in reach. Glass cuts deep, but the haul is good.", "{0} derriba las vitrinas a patadas y agarra todo lo que alcanza. El cristal corta, pero el botín es bueno."),
                E("event.loot_clinic.opt2.default", "The noise draws attention. The party grabs what it can and runs.", "El ruido llama la atención. La partida coge lo que puede y corre."),
                E("event.loot_clinic.opt3.label", "Leave it", "Dejarlo"),
                E("event.loot_clinic.opt3.default", "The clinic is too quiet. The party backs out.", "La clínica está demasiado silenciosa. La partida retrocede."),

                E("event.loot_generator.title", "The Dead Generator", "El generador muerto"),
                E("event.loot_generator.desc", "A hulking generator sits half-buried in ash. Its copper guts are still intact.", "Un generador enorme está semienterrado en ceniza. Sus tripas de cobre siguen intactas."),
                E("event.loot_generator.opt1.label", "Strip the copper", "Extraer el cobre"),
                E("event.loot_generator.opt1.trait", "{0} knows exactly where to cut. The copper comes free in clean coils.", "{0} sabe exactamente dónde cortar. El cobre sale en bobinas limpias."),
                E("event.loot_generator.opt1.default", "The party hacks at the casing until their arms ache.", "La partida golpea la carcasa hasta que le duelen los brazos."),
                E("event.loot_generator.opt2.label", "Drain the fuel lines", "Vaciar las líneas de combustible"),
                E("event.loot_generator.opt2.trait", "{0} wrenches the lines open and fills every can they brought.", "{0} abre las líneas a la fuerza y llena todas las latas que trajeron."),
                E("event.loot_generator.opt2.default", "The lines are dry and the cans stay empty.", "Las líneas están secas y las latas se quedan vacías."),
                E("event.loot_generator.opt3.label", "Mark it and move on", "Marcarlo y seguir"),
                E("event.loot_generator.opt3.default", "The generator stays where it fell.", "El generador se queda donde cayó."),

                E("event.loot_survivor.title", "Someone in the Rubble", "Alguien entre los escombros"),
                E("event.loot_survivor.desc", "A weak voice calls from under a collapsed wall. They are pinned, not dead.", "Una voz débil llama bajo una pared derrumbada. Están atrapados, no muertos."),
                E("event.loot_survivor.opt1.label", "Dig them out", "Sacarlos de ahí"),
                E("event.loot_survivor.opt1.trait", "{0} lifts the slab and pulls the survivor free. They have a bad leg, but they can walk.", "{0} levanta la losa y saca al superviviente. Tiene una pierna mala, pero puede caminar."),
                E("event.loot_survivor.opt1.default", "The party digs with bare hands. The survivor is free, but it takes a toll.", "La partida cava con las manos desnudas. El superviviente queda libre, pero les pasa factura."),
                E("event.loot_survivor.opt2.label", "Pass supplies through the gap", "Pasar suministros por el hueco"),
                E("event.loot_survivor.opt2.trait", "{0} kneels by the gap and talks to them while passing water. The voice grows steadier.", "{0} se arrodilla junto al hueco y les habla mientras les pasa agua. La voz se vuelve más firme."),
                E("event.loot_survivor.opt2.default", "The party leaves a canteen and moves on. The voice follows them.", "La partida deja una cantimplora y sigue. La voz los persigue."),
                E("event.loot_survivor.opt3.label", "Leave", "Marcharse"),
                E("event.loot_survivor.opt3.default", "The rubble settles behind them.", "Los escombros se asientan a sus espaldas."),

                E("event.loot_collapse.title", "The Floor Gives Way", "El suelo cede"),
                E("event.loot_collapse.desc", "The floor of the old warehouse groans. Half the party is already inside.", "El suelo del viejo almacén cruje. Media partida ya está dentro."),
                E("event.loot_collapse.opt1.label", "Pull them out", "Sacarlos"),
                E("event.loot_collapse.opt1.trait", "{0} hauls two of them back through the gap before the floor drops.", "{0} saca a dos por el hueco antes de que el suelo caiga."),
                E("event.loot_collapse.opt1.default", "The party drags everyone out, but not before the floor takes its due.", "La partida los saca a todos, pero el suelo se cobra su parte."),
                E("event.loot_collapse.opt2.label", "Cut the packs loose", "Soltar las mochilas"),
                E("event.loot_collapse.opt2.trait", "{0} cuts the straps and shoves them toward the door. The packs fall with the floor.", "{0} corta las correas y los empuja hacia la puerta. Las mochilas caen con el suelo."),
                E("event.loot_collapse.opt2.default", "The packs go down with the floor. The party escapes empty-handed.", "Las mochilas caen con el suelo. La partida escapa con las manos vacías."),
                E("event.loot_collapse.opt3.label", "Freeze", "Quedarse quietos"),
                E("event.loot_collapse.opt3.default", "The floor holds, barely. Everyone backs out slowly.", "El suelo aguanta, apenas. Todos retroceden despacio."),

                E("event.loot_dogs.title", "Wild Dogs", "Perros salvajes"),
                E("event.loot_dogs.desc", "A pack of thin dogs circles the salvage. They are hungry, not stupid.", "Una jauría de perros flacos rodea el botín. Tienen hambre, no son tontos."),
                E("event.loot_dogs.opt1.label", "Fight them off", "Ahuyentarlos"),
                E("event.loot_dogs.opt1.trait", "{0} charges the pack with a pipe. The dogs scatter, leaving their den.", "{0} carga contra la jauría con un tubo. Los perros se dispersan y abandonan su guarida."),
                E("event.loot_dogs.opt1.default", "The party fights them off with sticks. It is ugly and close.", "La partida los ahuyenta con palos. Es feo y demasiado cerca."),
                E("event.loot_dogs.opt2.label", "Throw them food", "Lanzarles comida"),
                E("event.loot_dogs.opt2.trait", "{0} tosses a ration wide and calm. The pack follows it, not the party.", "{0} lanza una ración lejos y con calma. La jauría la sigue a ella, no a la partida."),
                E("event.loot_dogs.opt2.default", "The dogs take the ration and keep circling. The party retreats.", "Los perros se llevan la ración y siguen rondando. La partida se retira."),
                E("event.loot_dogs.opt3.label", "Back away", "Retroceder"),
                E("event.loot_dogs.opt3.default", "The party leaves the salvage to the dogs.", "La partida deja el botín a los perros."),

                // Eventos de peligro mientras la nave está en tierra.
                E("event.danger_raiders.title", "Scavengers on the Ridge", "Carroñeros en la cresta"),
                E("event.danger_raiders.desc", "Figures with rifles are working their way down the slope toward the airship. They have seen you.", "Figuras con rifles bajan por la ladera hacia el dirigible. Os han visto."),
                E("event.danger_raiders.opt1.label", "Stand your ground", "Mantener la posición"),
                E("event.danger_raiders.opt1.trait", "{0} organizes the defense and holds the ramp. A few shots, no casualties.", "{0} organiza la defensa y aguanta la rampa. Unos disparos, sin bajas."),
                E("event.danger_raiders.opt1.default", "The crew fires wildly and drives them off. The hull pays for it.", "La tripulación dispara sin orden y los ahuyenta. El casco lo paga."),
                E("event.danger_raiders.opt2.label", "Pay them off", "Pagarles"),
                E("event.danger_raiders.opt2.trait", "{0} counts out a bribe and haggles them down. They leave.", "{0} cuenta un soborno y regatea hasta bajarlo. Se marchan."),
                E("event.danger_raiders.opt2.default", "The scavengers take the offering and keep walking. It costs more than it should.", "Los carroñeros toman la ofrenda y siguen su camino. Cuesta más de lo que debería."),
                E("event.danger_raiders.opt3.label", "Hide and wait", "Esconderse y esperar"),
                E("event.danger_raiders.opt3.trait", "{0} kills the lights and keeps everyone still. The raiders pass.", "{0} apaga las luces y mantiene a todos quietos. Los carroñeros pasan de largo."),
                E("event.danger_raiders.opt3.default", "The crew hides in the hold for hours. The raiders take a crate.", "La tripulación se esconde en la bodega durante horas. Los carroñeros se llevan una caja."),

                E("event.danger_storm.title", "A Storm Wall", "Un muro de tormenta"),
                E("event.danger_storm.desc", "The horizon turns black and starts to move. A storm wall is coming across the flats.", "El horizonte se vuelve negro y empieza a moverse. Un muro de tormenta cruza la llanura."),
                E("event.danger_storm.opt1.label", "Climb through it", "Ascender a través"),
                E("event.danger_storm.opt1.trait", "{0} reads the wall and finds the thin edge. The ship climbs through.", "{0} lee el muro y encuentra su borde débil. La nave asciende a través."),
                E("event.danger_storm.opt1.default", "The ship climbs blind and takes the full blow.", "La nave asciende a ciegas y recibe el golpe completo."),
                E("event.danger_storm.opt2.label", "Anchor down and brace", "Anclar y asegurar"),
                E("event.danger_storm.opt2.trait", "{0} lashes the hull to the ground and seals the vents. The ship shakes but holds.", "{0} ata el casco al suelo y sella las ventilaciones. La nave tiembla pero aguanta."),
                E("event.danger_storm.opt2.default", "The anchors tear loose and the hull screams.", "Los anclajes se sueltan y el casco grita."),
                E("event.danger_storm.opt3.label", "Dump ballast", "Soltar lastre"),
                E("event.danger_storm.opt3.default", "The crew dumps cargo to keep the ship steady.", "La tripulación suelta carga para mantener la nave estable."),

                E("event.danger_sandstorm.title", "Ash Storm", "Tormenta de ceniza"),
                E("event.danger_sandstorm.desc", "The wind rises and the air turns gray. Ash gets into everything.", "El viento arrecia y el aire se vuelve gris. La ceniza se mete en todo."),
                E("event.danger_sandstorm.opt1.label", "Seal the ship", "Sellar la nave"),
                E("event.danger_sandstorm.opt1.trait", "{0} patches the vents and seals the deck. The crew breathes easy.", "{0} parchea las ventilaciones y sella la cubierta. La tripulación respira tranquila."),
                E("event.danger_sandstorm.opt1.default", "The crew stuffs rags into the gaps. It is not enough.", "La tripulación mete trapos en las grietas. No es suficiente."),
                E("event.danger_sandstorm.opt2.label", "Wait it out", "Esperar a que pase"),
                E("event.danger_sandstorm.opt2.trait", "{0} keeps the crew busy with stories while the storm passes. Spirits hold.", "{0} mantiene a la tripulación entretenida con historias mientras pasa la tormenta. El ánimo aguanta."),
                E("event.danger_sandstorm.opt2.default", "The storm lasts longer than anyone expected. The crew sits in silence.", "La tormenta dura más de lo esperado. La tripulación se sienta en silencio."),
                E("event.danger_sandstorm.opt3.label", "Move deeper into the wreck", "Adentrarse en los restos"),
                E("event.danger_sandstorm.opt3.trait", "{0} leads the crew into a sheltered trench. The ship waits alone.", "{0} guía a la tripulación a una trinchera resguardada. La nave espera sola."),
                E("event.danger_sandstorm.opt3.default", "The party gets lost in the ash and comes back exhausted.", "La partida se pierde en la ceniza y vuelve agotada."),

                E("event.effect.food", "Food {0}", "Comida {0}"),
                E("event.effect.materials", "Material {0}", "Material {0}"),
                E("event.effect.integrity", "Hull {0}", "Casco {0}"),
                E("event.effect.group", "Crew {0} {1}", "Tripulación: {0} {1}"),
                E("event.effect.party", "Loot party {0} {1}", "Partida: {0} {1}"),
                E("event.effect.involved", "{0}: {1} {2}", "{0}: {1} {2}"),
                E("event.effect.affinity", "Bond {0}", "Vínculo {0}"),
                E("event.effect.force_tier", "Relationship forced to {0}!", "¡Relación forzada a {0}!"),
                E("event.effect.pair_affinity", "Couple bond {0}", "Vínculo de pareja {0}"),
                E("event.effect.recruit", "New survivor", "Nuevo superviviente"),
                E("event.stat.morale", "morale", "moral"),
                E("event.stat.health", "health", "salud"),
                E("event.stat.energy", "energy", "energía"),
                E("event.stat.trauma", "trauma", "trauma"),
                E("event.stat.hunger", "hunger", "hambre"),
                E("event.effect.travel_turns", "Travel time {0} turns", "Tiempo de viaje {0} turnos"),
                E("event.effect.wind_shift", "Sudden wind current shift!", "¡Cambio repentino de corrientes de viento!"),
                E("event.effect.room_damaged", "Room damaged: {0}", "Sala averiada: {0}"),
                E("ui.event.random_room", "Random room", "Sala aleatoria"),
                E("event.effect.crew_killed", "{0} was lost!", "¡{0} ha perecido!"),
                E("event.effect.random_killed", "A crew member was lost!", "¡Un tripulante ha caído al vacío!"),
                E("event.effect.trait_granted", "{0} gained trait: {1}", "{0} adquiere el rasgo: {1}"),
                E("event.effect.trait_removed", "{0} lost trait: {1}", "{0} pierde el rasgo: {1}"),
                E("event.effect.pair_stat", "Couple {0} {1}", "Pareja: {0} {1}"),
                E("event.effect.cost_food", "-{0} Food", "-{0} Comida"),
                E("event.effect.cost_materials", "-{0} Materials", "-{0} Materiales"),
                E("event.effect.stat_check", "{0} {1}+", "{0} {1}+"),
                E("event.effect.chance", "{0}% success chance", "{0}% prob. de éxito"),
                E("event.stat.strength", "Strength", "Fuerza"),
                E("event.stat.intelligence", "Intelligence", "Inteligencia"),
                E("event.stat.faith", "Faith", "Fe"),

                E("loot.result", "Loot: {0} food · {1} material", "Botín: {0} comida · {1} material"),
                E("loot.result_lost", "The salvage never made it back.", "El botín nunca regresó."),
                E("log.travel_start", "The airship sets sail for {0}. {1} turns.", "El dirigible zarpa hacia {0}. {1} turnos."),
                E("log.travel_progress", "Under way to {0} · {1} turns left.", "En camino a {0} · quedan {1} turnos."),
                E("log.arrived", "Arrived at {0}. The airship lands.", "Llegada a {0}. El dirigible aterriza."),
                E("log.takeoff", "The airship lifts off from {0}.", "El dirigible despega de {0}."),
                E("log.travel_invalid", "Invalid destination.", "Destino inválido."),
                E("log.already_sailing", "The airship is already under way.", "El dirigible ya está en camino."),
                E("log.takeoff_first", "Take off before setting sail.", "Despega antes de zarpar."),
                E("log.no_current", "No active current to {0}.", "No hay corriente activa hacia {0}."),
                E("log.not_landed", "The airship is not on the ground.", "El dirigible no está en tierra."),
                E("log.loot_unavailable", "There is nothing to loot here right now.", "Ahora mismo no hay nada que saquear aquí."),
                E("log.loot_start", "The looting party goes down at {0} ({1} crew).", "La partida de saqueo baja en {0} ({1} tripulantes)."),
                E("log.loot_base", "Recovered {0} food and {1} material.", "Se recuperaron {0} de comida y {1} de material."),
                E("log.loot_lost", "The looting party is lost. The salvage from {0} is abandoned.", "La partida de saqueo se ha perdido. El botín de {0} queda abandonado."),
                E("log.node_depleted", "{0} is picked clean.", "A {0} no le queda nada."),
                E("log.node_replenished", "New salvage has appeared at {0}.", "Ha aparecido nuevo botín en {0}."),
                E("log.landed_danger", "Danger while the ship is on the ground!", "¡Peligro con la nave en tierra!"),
                E("log.event", "Event: {0}.", "Evento: {0}."),
                E("log.event_result", "{0}", "{0}"),
                E("log.event_pending", "Resolve the current event first.", "Resuelve el evento actual primero."),
                E("log.event_no_bed", "There is no free bunk for a new survivor.", "No hay litera libre para un nuevo superviviente."),
                E("log.friends", "{0} and {1} are becoming friends.", "{0} y {1} se están haciendo amigos."),
                E("log.rivals", "{0} and {1} are at each other's throats.", "{0} y {1} están a la greña."),
                E("log.relations.love", "{0} and {1} have fallen deeply in love!", "¡{0} y {1} se han enamorado!"),
                E("log.relations.friends", "{0} and {1} have forged a true friendship.", "{0} y {1} se han hecho amigos."),
                E("log.relations.rivals", "{0} and {1} have become bitter rivals.", "{0} y {1} se han vuelto rivales."),
                E("log.relations.enemies", "{0} and {1} are now sworn enemies!", "¡{0} y {1} ahora son enemigos acérrimos!"),
                E("log.relations.neutral", "{0} and {1} are now on neutral terms.", "La relación entre {0} y {1} es ahora neutral."),
                E("log.welcome", "The airship takes off. Manage the crew and keep the hull intact.", "El dirigible despega. Gestiona a la tripulación y mantén el casco entero."),
                E("log.hint", "Click a crew token and then a room, or drag the token. Open MAP & WINDS to sail and loot. Use HOW TO PLAY for the full briefing.", "Clica un tripulante y luego una sala, o arrastra su ficha. Abre MAPA Y VIENTOS para navegar y saquear. Usa CÓMO JUGAR para la guía completa."),
                E("log.select_first", "Select a crew member in the roster first.", "Selecciona primero un tripulante en la barra inferior."),
                E("log.no_selection", "No crew member selected.", "No hay tripulante seleccionado."),
                E("log.select_alive", "Select a living crew member.", "Selecciona un tripulante vivo."),
                E("log.empty_slot_to_build", "That slot is empty. Build a room first.", "Ese hueco está vacío. Construye una sala primero."),
                E("log.already_in", "{0} is already in {1}.", "{0} ya está en {1}."),
                E("log.room_full", "{0} is full.", "{0} está lleno."),
                E("log.move", "{0} moves from {1} to {2}.", "{0} pasa de {1} a {2}."),
                E("log.assign", "{0} assigned to {1}.", "{0} asignado a {1}."),
                E("log.unassign", "{0} returns to the deck.", "{0} vuelve a cubierta."),
                E("log.already_deck", "{0} is already on deck.", "{0} ya está en cubierta."),
                E("log.no_beds", "No free beds. Build another Bunks room.", "No hay camas libres. Construye otra Camarotes."),
                E("log.build_invalid", "Invalid slot.", "Hueco inválido."),
                E("log.build_occupied", "That slot is already occupied.", "Ese hueco ya está ocupado."),
                E("log.build_not_buildable", "That room cannot be built.", "Esa sala no se puede construir."),
                E("log.build_unique", "Only one room of that type is allowed.", "Solo puede haber una sala de ese tipo."),
                E("log.build_no_material", "Not enough material: need {0}, have {1}.", "Falta material: necesitas {0} y tienes {1}."),
                E("log.build", "Built {0} for {1} material.", "Construida {0} por {1} material."),
                E("log.repair_max", "The hull is already at maximum.", "El casco ya está al máximo."),
                E("log.no_material", "Not enough material: need {0}, have {1}.", "Falta material: necesitas {0} y tienes {1}."),
                E("log.repair", "Emergency repair: +{0} integrity for {1} material.", "Reparación de emergencia: +{0} integridad por {1} material."),
                E("log.recruit_full", "No free beds ({0}/{1}). Build another Bunks room.", "No hay camas libres ({0}/{1}). Construye otra Camarotes."),
                E("log.recruit_none", "No more survivors available in the prototype.", "No quedan supervivientes disponibles en el prototipo."),
                E("log.recruit", "{0} has joined the crew.", "{0} se ha unido a la tripulación."),
                E("log.turn", "— Turn {0} —", "— Turno {0} —"),
                E("log.kitchen", "Kitchen: +{0} food.", "Cocina: +{0} comida."),
                E("log.rations", "Rations distributed: {0}. Food left: {1}.", "Raciones repartidas: {0}. Comida restante: {1}."),
                E("log.no_food", "No food for {0} crew member(s). Hunger rises.", "Sin comida para {0} tripulante(s). El hambre aprieta."),
                E("log.workshop", "Workshop: +{0} integrity.", "Taller: +{0} integridad."),
                E("log.wear", "Hull wear: -{0}{1}.", "Desgaste del casco: -{0}{1}."),
                E("log.wear_pilot", " (pilot at the helm)", " (piloto en el timón)"),
                E("log.stable", "The hull is holding steady.", "El casco se mantiene estable."),
                E("log.dead", "{0} has died.", "{0} ha muerto."),
                E("log.starving", "{0} is starving.", "{0} se muere de hambre."),
                E("log.exhausted", "{0} is exhausted.", "{0} está agotado."),
                E("log.game_over", "The run is over. Restart to try again.", "La partida ha terminado. Reinicia para volver a intentarlo."),
                E("log.debug_food", "Debug: food {0} (total {1}).", "Debug: comida {0} (total {1})."),
                E("log.debug_material", "Debug: material {0} (total {1}).", "Debug: material {0} (total {1})."),
                E("log.debug_damage", "Debug: hull damaged {0} (integrity {1}).", "Debug: casco dañado {0} (integridad {1})."),
                E("log.debug_repair", "Debug: hull repaired {0} (integrity {1}).", "Debug: casco reparado {0} (integridad {1})."),
                E("log.debug_heal", "Debug: crew healed and needs restored.", "Debug: tripulación curada y necesidades restauradas."),
                E("log.debug_kill", "Debug: {0} removed.", "Debug: {0} eliminado."),
                E("log.debug_defeat", "Debug: run ended by force.", "Debug: fin forzado de la partida."),
                E("log.new_run", "New run. The airship takes off again.", "Nueva partida. El dirigible vuelve a despegar."),
                E("log.new_run_hint", "Click a crew token and then a room.", "Clica un tripulante y luego una sala."),

                // Expediciones y vientos dinámicos
                E("assignment.expedition", "EXPEDITION ({0} turns)", "EXPEDICIÓN ({0} turnos)"),
                E("log.loot_dispatched", "Party sent to {0} ({1} crew, returns in {2} turns).", "Partida enviada a {0} ({1} tripulantes, regreso en {2} turnos)."),
                E("log.expedition_progress", "The party is still scavenging {0} ({1} turns left).", "La expedición continúa explorando {0} ({1} turnos restantes)."),
                E("log.expedition_returned", "The scavenging party has returned safely from {0}!", "¡La partida de saqueo ha regresado con vida de {0}!"),
                E("log.cannot_leave_expedition", "Cannot set sail while a party is on the ground.", "No puedes zarpar mientras tengas una expedición en tierra."),
                E("log.cannot_takeoff_expedition", "Cannot take off: party is still scavenging ({0} turns left).", "No puedes despegar con una expedición en tierra ({0} turnos restantes)."),
                E("log.wind_shift", "WIND SHIFT! Currents have changed: {0}.", "¡CAMBIO DE VIENTO! Las corrientes han cambiado: {0}."),
                E("log.wind_favorable", "tailwind", "viento a favor"),
                E("log.wind_unfavorable", "crosswind", "viento cruzado"),
                E("log.travel_start_detail", "Heading to {0} ({1} turns, {2}).", "Rumbo a {0} ({1} turnos, {2})."),
                E("ui.wind_shift.title", "WIND SHIFT", "CAMBIO DE VIENTO"),
                E("ui.wind_shift.eyebrow", "ATMOSPHERIC SHIFT", "EVENTO CLIMÁTICO"),
                E("ui.wind_shift.close", "CONTINUE FLIGHT", "CONTINUAR VUELO")
            ,

                // --- BIOMAS ---
                E("biome.hub.name", "Central Town", "Pueblo Central"),
                E("biome.hub.desc", "Safe crew shelter. No salvage left, ideal for anchoring.", "El refugio seguro de la tripulación. Sin botín restante, ideal para fondear."),
                E("biome.forest.name", "Forest", "Bosque"),
                E("biome.forest.desc", "Resilient timber trees and small game. Balanced basic resources.", "Árboles de madera resistente y fauna menor. Recursos básicos equilibrados."),
                E("biome.dense_forest.name", "Dense Forest", "Bosque Denso"),
                E("biome.dense_forest.desc", "Wild vegetation and thick fog. Abundant forage, higher danger.", "Vegetación salvaje y densa niebla. Abundante alimento silvestre pero riesgo elevado."),
                E("biome.ruined_city.name", "Ruined City", "Ciudad Abandonada"),
                E("biome.ruined_city.desc", "Crumbling skyscrapers and collapsed highways. Rich in scrap and materials.", "Rascacielos derruidos y autopistas colapsadas. El mayor yacimiento de materiales y chatarra."),
                E("biome.small_town.name", "Small Town", "Pueblo Pequeño"),
                E("biome.small_town.desc", "Low houses buried in dust. May hold provisions and survivors.", "Casas bajas enterradas en polvo. Puede haber provisiones y supervivientes."),
                E("biome.nomad_settlement.name", "Nomad Settlement", "Asentamiento Nómada"),
                E("biome.nomad_settlement.desc", "Makeshift tents and convoys. Great place for bartering and recruitment.", "Tiendas y convoyes improvisados. Gran lugar para trueques y reclutamiento."),
                E("biome.desert.name", "Desert", "Desierto"),
                E("biome.desert.desc", "Endless scorched dunes whipped by sandstorms. Fallen airship wreckage.", "Dunas eternas azotadas por tormentas de arena. Restos de naves caídas."),
                E("biome.ocean.name", "Ocean", "Océano"),
                E("biome.ocean.desc", "Deep inhospitable waters. Fast currents but no land salvage.", "Aguas profundas e inhóspitas. Corrientes de viento muy rápidas pero sin botín terrestre."),
                E("biome.farm.name", "Farm", "Granja"),
                E("biome.farm.desc", "Old silos and dry fields still holding grain and seeds.", "Antiguos silos y campos secos que aún conservan semillas y grano conservado."),
                E("biome.theme_park.name", "Theme Park", "Parque de Atracciones"),
                E("biome.theme_park.desc", "Rusted rides and collapsed Ferris wheels. Surreal mood stirring nostalgia.", "Atracciones oxidadas y norias colapsadas. Un lugar surrealista que despierta nostalgia."),
                E("biome.church.name", "Abandoned Church", "Iglesia Abandonada"),
                E("biome.church.desc", "Ruined sanctuary with broken stained glass. Solemn atmosphere that eases trauma.", "Templo en ruinas con vidrieras rotas. Atmósfera solemne que disipa el trauma."),

                // --- NODOS DEL MAPA ---
                E("map.node.pueblo_central.name", "Central Town", "Pueblo Central"),
                E("map.node.pueblo_central.desc", "Starting point of the airship. No salvage left.", "Punto de partida de la nave. Sin botín."),
                E("map.node.granja_norte.name", "Valley Farms", "Granjas del Valle"),
                E("map.node.granja_norte.desc", "Old grain silos beneath the northern winds.", "Antiguos silos de grano bajo el viento norte."),
                E("map.node.ciudad_alta.name", "High Metropolis", "Metrópolis Alta"),
                E("map.node.ciudad_alta.desc", "Cloud-shrouded skyscrapers packed with structural steel.", "Rascacielos cubiertos de nubes repletos de acero."),
                E("map.node.iglesia_cumbres.name", "Peak Chapel", "Capilla de las Alturas"),
                E("map.node.iglesia_cumbres.desc", "Solitary monastery nestled among the rocky crags.", "Monasterio solitario entre las rocas."),
                E("map.node.desierto_sur.name", "Red Dunes", "Dunas Rojas"),
                E("map.node.desierto_sur.desc", "Seas of scorched sand whipped by dry squalls.", "Mares de arena calcinada."),
                E("map.node.oceano_vacio.name", "Silent Gulf", "Golfo Silencioso"),
                E("map.node.oceano_vacio.desc", "Dark waters churned by tempestuous air currents.", "Aguas oscuras con corrientes tempestuosas."),
                E("map.node.parque_olvidado.name", "Forgotten Park", "Parque del Olvido"),
                E("map.node.parque_olvidado.desc", "Abandoned Ferris wheel and bleached carousels.", "Noria abandonada y carruseles descoloridos."),
                E("map.node.bosque_alto_o.name", "Pine Forest", "Bosque de Pinos"),
                E("map.node.bosque_alto_o.desc", "Cold pinewoods lashed by prevailing winds.", "Pinares fríos azotados por el viento."),
                E("map.node.asentamiento_o.name", "Free Camp", "Campamento Libre"),
                E("map.node.asentamiento_o.desc", "Traders and nomads of the western plains.", "Comerciantes y nómadas del oeste."),
                E("map.node.bosque_denso_o.name", "Umbral Jungle", "Selva Umbría"),
                E("map.node.bosque_denso_o.desc", "Dense undergrowth bursting with wild berries and game.", "Espesura densa llena de bayas y caza."),
                E("map.node.ciudad_baja_o.name", "West Industrial District", "Distrito Industrial Oeste"),
                E("map.node.ciudad_baja_o.desc", "Abandoned metal foundries and rusting factories.", "Fundiciones de metal abandonadas."),
                E("map.node.pueblo_viejo_o.name", "Ford Village", "Poblado del Vado"),
                E("map.node.pueblo_viejo_o.desc", "Rural village with sturdy stone homesteads.", "Aldea rural con casas de piedra."),
                E("map.node.desierto_borde_o.name", "Cracked Lands", "Tierras Agrietadas"),
                E("map.node.desierto_borde_o.desc", "Barren earth strewn with sun-bleached bones and scrap.", "Tierra yerma salpicada de huesos y chatarra."),
                E("map.node.granja_este.name", "Golden Fields", "Campos Dorados"),
                E("map.node.granja_este.desc", "Dry orchards preserving resilient edible roots.", "Huertos secos con raíces comestibles."),
                E("map.node.pueblo_este.name", "Cliffside Village", "Aldea del Risco"),
                E("map.node.pueblo_este.desc", "A peaceful community of friendly survivors.", "Comunidad de supervivientes amistosos."),
                E("map.node.bosque_este.name", "Misty Grove", "Arboleda Brumosa"),
                E("map.node.bosque_este.desc", "Thick woodland crisscrossed by ancient trails.", "Bosque espeso con senderos marcados."),
                E("map.node.asentamiento_este.name", "Eastern Caravan", "Caravana Oriental"),
                E("map.node.asentamiento_este.desc", "Bustling trade outpost dealing in cloth and salvaged metal.", "Puesto comercial de chatarra y telas."),
                E("map.node.bosque_denso_este.name", "Wild Frontier", "Frontera Salvaje"),
                E("map.node.bosque_denso_este.desc", "Impenetrable brush concealing long-lost secrets.", "Maleza impenetrable y secretos olvidados."),
                E("map.node.playa_este.name", "Shattered Coast", "Costa Quebrada"),
                E("map.node.playa_este.desc", "Jagged cliffs beaten by relentless sea spray and updrafts.", "Acantilados afilados batidos por la bruma marina."),
                E("map.node.oceano_este.name", "Eastern Ocean", "Océano Este"),
                E("map.node.oceano_este.desc", "Cliffs lined with the wreckage of lost airships.", "Acantilados con restos de barcos náufragos."),

                // --- PATRONES DE VIENTO ---
                E("wind.pattern.north_gale.name", "Pattern I: North Gale", "Patrón I: Galerna del Norte"),
                E("wind.pattern.north_gale.subtitle", "Ascending winds driving the ship toward northern heights and ruins.", "Vientos ascendentes que impulsan la nave hacia las alturas y ruinas norteñas."),
                E("wind.pattern.orbital_drift.name", "Pattern II: Orbital Vortex", "Patrón II: Torbellino Orbital"),
                E("wind.pattern.orbital_drift.subtitle", "A massive vortex sweeping the ship across lateral outposts.", "Un gran vórtice circundante que arrastra la nave a través de los puestos laterales."),
                E("wind.pattern.south_tempest.name", "Pattern III: South Tempest", "Patrón III: Temporal del Sur"),
                E("wind.pattern.south_tempest.subtitle", "Fierce gusts toward the open sea and southern dunes.", "Ráfagas intensas hacia el mar abierto y las dunas meridionales."),
                E("wind.pattern.vertical_fountain.name", "Pattern IV: Symmetric Convection", "Patrón IV: Convección Simétrica"),
                E("wind.pattern.vertical_fountain.subtitle", "Thermal front splitting currents between zenith and nadir.", "Frente térmico que bifurca las corrientes entre el cenit y el nadir de la región."),

                // --- UI DEL MAPA Y TOOLTIP ---
                E("ui.map.turn", "turn", "turno"),
                E("ui.map.turns", "turns", "turnos"),
                E("wind.favorable", "Favorable wind", "Viento favorable"),
                E("wind.unfavorable", "Unfavorable wind", "Viento desfavorable"),
                E("ui.map.tooltip.loot", "Salvage: {0}/{1} charges (+{2} food, +{3} mat.) · {4}t expedition", "Botín: {0}/{1} cargas (+{2} com., +{3} mat.) · {4}t de expedición"),
                E("ui.map.tooltip.no_loot", "Shelter Zone · No salvageable loot", "Zona de Refugio · Sin botín de saqueo"),
                E("ui.map.tooltip.here_landed", "Your ship is here (Landed)", "Tu nave está aquí (Aterrizada)"),
                E("ui.map.tooltip.here_anchored", "Your ship is here (Anchored)", "Tu nave está aquí (Anclada)"),
                E("ui.map.tooltip.in_flight", "In flight to {0} ({1}t left)", "En vuelo hacia {0} ({1}t restantes)"),
                E("ui.map.tooltip.route", "Accessible route: {0} {1} ({2})", "Rumbo accesible: {0} {1} ({2})"),
                E("ui.map.tooltip.no_current", "No direct current (wait for wind shift)", "Sin corriente directa (espera cambio de vientos)"),
                E("ui.map.expedition_active", "Expedition in progress ({0} turns left).", "Expedición en curso ({0} turnos restantes)."),
                E("ui.map.status.expedition", "{0} · EXPEDITION ({1} turns left)", "{0} · EXPEDICIÓN ({1} turnos restantes)"),
                E("ui.button.expedition", "EXPEDITION · {0}", "EXPEDICIÓN · {0}"),

                // --- PERSONALIZACIÓN DE PERSONAJES  ---
                E("embark.title", "NEW EXPEDITION: PREPARE SHIP", "NUEVA EXPEDICIÓN: PREPARAR NAVE"),
                E("embark.subtitle", "Customize your airship and select your starting crew before setting sail.", "Personaliza tu navío volador y selecciona la tripulación inicial antes de zarpar."),
                E("embark.ship_label", "Airship Name:", "Nombre de la Nave:"),
                E("embark.random", "RANDOM", "AZAR"),
                E("embark.no_traits", "No traits", "Sin rasgos"),
                E("embark.crew_member", "Crew Member {0}", "Tripulante {0}"),
                E("embark.tab_prefix", "Crew Member", "Tripulante"),
                E("embark.traits_section", "PERSONALITY TRAITS (CHOOSE UP TO 2)", "RASGOS DE PERSONALIDAD (ELIGE HASTA 2)"),
                E("embark.traits_hint", "Select initial traits for this crew member.", "Selecciona los rasgos iniciales para este tripulante."),
                E("embark.traits_none", "No traits selected", "Sin rasgos seleccionados"),
                E("embark.launch", "SET SAIL: EMBARK", "ZARPAR: INICIAR EXPEDICIÓN"),
                E("log.embark_success", "The airship {0} sets sail into the shifting winds with its initial crew!", "¡La nave {0} zarpa hacia los vientos cambiantes con su tripulación inicial!"),
                E("custom.prompt.title", "NEW CREW MEMBER", "NUEVO TRIPULANTE"),
                E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?"),
                E("custom.prompt.skip", "KEEP APPEARANCE", "MANTENER ASPECTO"),
                E("custom.prompt.edit", "CUSTOMIZE", "PERSONALIZAR"),
                E("custom.editor.role_default", "Skyfarer", "Tripulante del Viento"),
                E("custom.editor.token_hint", "In-Ship Appearance", "Aspecto en Nave"),
                E("custom.editor.title", "CUSTOMIZE CREW MEMBER", "PERSONALIZAR TRIPULANTE"),
                E("custom.editor.save", "SAVE CREW MEMBER", "GUARDAR TRIPULANTE"),
                E("custom.editor.cancel", "CANCEL", "CANCELAR"),
                E("custom.editor.random_all", "RANDOMIZE ALL", "ALEATORIO COMPLETO"),
                E("custom.editor.random_name", "RANDOM NAME", "GENERAR NOMBRE"),
                E("custom.editor.reset", "RESET", "RESTABLECER"),
                E("custom.editor.identity", "IDENTITY", "IDENTIDAD"),
                E("custom.editor.firstname", "First Name:", "Nombre:"),
                E("custom.editor.surname", "Surname:", "Apellido:"),
                E("custom.editor.body_section", "PHYSIQUE & SKIN", "FISIONOMÍA Y PIEL"),
                E("custom.editor.body_type", "Body Type:", "Tipo de Cuerpo:"),
                E("custom.editor.skin_tone", "Skin Tone:", "Tono de Piel:"),
                E("custom.editor.hair_section", "HAIR & FACIAL HAIR", "CABELLO Y VELLO FACIAL"),
                E("custom.editor.hair_style", "Hairstyle:", "Estilo de Pelo:"),
                E("custom.editor.hair_color", "Hair Color:", "Color de Pelo:"),
                E("custom.editor.facial_hair", "Facial Hair:", "Barba / Vello:"),
                E("custom.editor.face_section", "FACE & ACCESSORIES", "ROSTRO Y ACCESORIOS"),
                E("custom.editor.face_detail", "Facial Detail:", "Detalle Facial:"),
                E("custom.editor.outfit_section", "OUTFIT & CLOTHING", "ATUENDO Y VESTIMENTA"),
                E("custom.editor.outfit", "Outfit / Clothes:", "Ropa / Uniforme:"),
                E("custom.editor.cloth_primary", "Primary Color:", "Color Principal:"),
                E("custom.editor.cloth_secondary", "Secondary Color:", "Color Secundario:"),

                E("custom.body.standard", "Standard", "Estándar"),
                E("custom.body.slender", "Slender", "Delgado"),
                E("custom.body.muscular", "Athletic", "Atlético"),
                E("custom.body.heavy", "Heavy", "Robusto"),

                E("custom.hair.bald", "Bald", "Calvo"),
                E("custom.hair.short", "Short Crop", "Corto"),
                E("custom.hair.messy", "Messy Tufts", "Despeinado"),
                E("custom.hair.ponytail", "Ponytail", "Coleta"),
                E("custom.hair.shaved", "Undercut", "Rapado Lateral"),
                E("custom.hair.braids", "Warrior Braids", "Trenzas"),
                E("custom.hair.long", "Wild Mane", "Melena Salvaje"),
                E("custom.hair.mohawk", "Wasteland Mohawk", "Cresta Mohawk"),
                E("custom.hair.topknot", "High Topknot", "Moño Alto"),
                E("custom.hair.dreads", "Desert Dreads", "Rastas"),

                E("custom.facial.none", "Clean Shaven", "Sin Barba"),
                E("custom.facial.stubble", "Five O'Clock Shadow", "Barba Corta"),
                E("custom.facial.full_beard", "Full Bushy Beard", "Barba Espesa"),
                E("custom.facial.goatee", "Pointed Goatee", "Perilla"),
                E("custom.facial.mustache", "Grown Mustache", "Bigote"),
                E("custom.facial.braided", "Braided Beard", "Barba Trenzada"),

                E("custom.detail.none", "Clean Face", "Sin Detalles"),
                E("custom.detail.eyepatch", "Leather Eyepatch", "Parche de Ojo"),
                E("custom.detail.eye_scar", "Eye Slash Scar", "Cicatriz en Ojo"),
                E("custom.detail.cross_scar", "Crossed Battle Scar", "Cicatriz en Cruz"),
                E("custom.detail.goggles", "Forehead Goggles", "Gafas de Piloto"),
                E("custom.detail.war_paint", "Rust War Paint", "Pintura de Guerra"),
                E("custom.detail.dust_mask", "Filter Dust Mask", "Máscara de Polvo"),

                E("custom.outfit.pilot", "Flight Pilot Tunic", "Túnica de Piloto"),
                E("custom.outfit.mechanic", "Mechanic Overalls", "Mono de Mecánico"),
                E("custom.outfit.nomad", "Nomad Wanderer Robes", "Ropajes Nómadas"),
                E("custom.outfit.sailor", "Heavy Sailor Coat", "Capote Marinero"),
                E("custom.outfit.scrap", "Riveted Scrap Armor", "Armadura de Chatarra"),
                E("custom.outfit.wanderer", "Rugged Scavenger Vest", "Chaleco de Vagabundo")
            };

            return list;
        }

        private static void ResetToDefaults()
        {
            entries.Clear();
            foreach (LocalizationEntry entry in GetDefaultEntries())
                entries[entry.key] = entry;
        }

        private static LocalizationEntry E(string key, string english, string spanish)
        {
            return new LocalizationEntry { key = key, english = english, spanish = spanish };
        }

        private static string SafeFormat(string value, object[] args)
        {
            try
            {
                return string.Format(value, args);
            }
            catch (FormatException)
            {
                return value;
            }
        }

        private static string RoomId(RoomType type)
        {
            switch (type)
            {
                case RoomType.Beds: return "beds";
                case RoomType.Kitchen: return "kitchen";
                case RoomType.Workshop: return "workshop";
                case RoomType.Recreation: return "recreation";
                case RoomType.ExteriorHelm: return "exterior_helm";
                case RoomType.Mast: return "mast";
                case RoomType.CrowNest: return "crow_nest";
                default: return "workshop";
            }
        }
    }
}
