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

        public static List<LocalizationEntry> GetDefaultEntries()
        {
            List<LocalizationEntry> list = new List<LocalizationEntry>
            {
                E("ui.turn", "Turn {0}", "Turno {0}"),
                E("ui.food", "FOOD", "COMIDA"),
                E("ui.material", "MATERIAL", "MATERIAL"),
                E("ui.people", "PEOPLE", "PERSONAS"),
                E("ui.morale", "MORALE", "MORAL"),
                E("ui.integrity", "INTEGRITY", "INTEGRIDAD"),
                E("ui.phase", "PHASE 1 · THE SHIP", "FASE 1 · EL BARCO"),
                E("ui.log", "LOG", "REGISTRO"),
                E("ui.log.empty", "No news yet.", "Sin novedades."),
                E("ui.advance", "ADVANCE TURN", "AVANZAR TURNO"),
                E("ui.rest", "REST", "DESCANSAR"),
                E("ui.unassign", "UNASSIGN", "QUITAR DE SALA"),
                E("ui.debug", "DEBUG (F1)", "DEBUG (F1)"),
                E("ui.carnet", "VIEW ID CARD", "VER CARNET"),
                E("ui.help", "Click or drag a crew token to a room.\nAdvance the turn to produce and consume.\nThe Workshop repairs the hull; the Kitchen makes food.\nClick a token to open its ID card.", "Clica o arrastra una ficha a una sala.\nAvanza el turno para producir y consumir.\nEl Taller repara el casco; la Cocina produce comida.\nClica una ficha para abrir su carnet."),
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
                E("ui.room.recreation_status", "Morale +{0} / turn to assigned crew", "Ánimo +{0} / turno a los asignados"),
                E("ui.room.no_staff", "No staff. Assign someone to lift spirits.", "Sin personal. Asigna a alguien para animar al grupo."),
                E("ui.room.helm_pilot", "Pilot aboard · hull wear -{0}%", "Piloto a bordo · desgaste del casco -{0}%"),
                E("ui.room.no_pilot", "No pilot. The hull wears twice as fast.", "Sin piloto. El casco se desgasta el doble."),
                E("ui.room.repair_button", "REPAIR · {0}M", "REPARAR · {0}M"),
                E("ui.build.title", "BUILD ROOM", "CONSTRUIR SALA"),
                E("ui.build.subtitle", "Slot {0} · Materials available: {1}", "Hueco {0} · Material disponible: {1}"),
                E("ui.build.button", "BUILD", "CONSTRUIR"),
                E("ui.build.no_materials", "NOT ENOUGH MATERIAL", "FALTA MATERIAL"),
                E("ui.cost", "{0} MATERIAL", "{0} MATERIAL"),
                E("ui.carnet.title", "CREW ID CARD", "CARNET DE TRIPULANTE"),
                E("ui.carnet.assignment", "Assignment: {0}", "Asignación: {0}"),
                E("ui.carnet.traits", "TRAITS\n{0}", "RASGOS\n{0}"),
                E("ui.carnet.no_traits", "No traits", "Sin rasgos"),
                E("ui.carnet.hunger", "HUNGER", "HAMBRE"),
                E("ui.carnet.energy", "ENERGY", "ENERGÍA"),
                E("ui.carnet.morale", "MORALE", "ÁNIMO"),
                E("ui.carnet.health", "HEALTH", "SALUD"),
                E("ui.carnet.rest", "REST", "DESCANSAR"),
                E("ui.carnet.unassign", "UNASSIGN", "QUITAR DE SALA"),
                E("ui.carnet.close", "CLOSE", "CERRAR"),
                E("ui.debug.title", "DEBUG · PHASE 1", "DEBUG · FASE 1"),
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
                E("ui.gameover.title", "RUN OVER", "FIN DE LA PARTIDA"),
                E("ui.gameover.turns", "Turns survived: {0}", "Turnos sobrevividos: {0}"),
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
                E("trait.Manitas.name", "Handy", "Manitas"),
                E("trait.Manitas.desc", "Repairs the hull 50% faster in the Workshop.", "Repara el casco un 50% más rápido en el Taller."),
                E("trait.Gymrat.name", "Gym Rat", "Gymrat"),
                E("trait.Gymrat.desc", "Works 20% faster in the Kitchen and Workshop.", "Trabaja un 20% más rápido en Cocina y Taller."),
                E("trait.Optimista.name", "Optimist", "Optimista"),
                E("trait.Optimista.desc", "+3 morale each turn.", "+3 de ánimo cada turno."),
                E("trait.Pesimista.name", "Pessimist", "Pesimista"),
                E("trait.Pesimista.desc", "-3 morale each turn.", "-3 de ánimo cada turno."),
                E("trait.Impulsivo.name", "Impulsive", "Impulsivo"),
                E("trait.Impulsivo.desc", "Will affect events and decisions (Phase 2).", "Afectará a eventos y decisiones (Fase 2)."),
                E("trait.Naturalista.name", "Naturalist", "Naturalista"),
                E("trait.Naturalista.desc", "Will affect looting in forests and farms (Phase 3).", "Afectará al saqueo en bosques y granjas (Fase 3)."),
                E("trait.Introvertido.name", "Introvert", "Introvertido"),
                E("trait.Introvertido.desc", "Will affect relationships when sharing a room (Phase 2).", "Afectará a las relaciones al compartir sala (Fase 2)."),
                E("trait.Extrovertido.name", "Extrovert", "Extrovertido"),
                E("trait.Extrovertido.desc", "Will affect relationships when sharing a room (Phase 2).", "Afectará a las relaciones al compartir sala (Fase 2)."),
                E("log.welcome", "The airship takes off. Manage the crew and keep the hull intact.", "El dirigible despega. Gestiona a la tripulación y mantén el casco entero."),
                E("log.hint", "Click a crew token and then a room, or drag the token. Advance the turn to produce and consume.", "Clica un tripulante y luego una sala, o arrastra su ficha. Avanza el turno para producir y consumir."),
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
                E("log.new_run_hint", "Click a crew token and then a room.", "Clica un tripulante y luego una sala.")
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
                case RoomType.Helm: return "helm";
                case RoomType.Beds: return "beds";
                case RoomType.Kitchen: return "kitchen";
                case RoomType.Workshop: return "workshop";
                case RoomType.Recreation: return "recreation";
                default: return "helm";
            }
        }
    }
}
