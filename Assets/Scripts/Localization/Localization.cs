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
                E("ui.turn", "Turn {0}", "Turno {0}"),
                E("ui.food", "FOOD", "COMIDA"),
                E("ui.material", "MATERIAL", "MATERIAL"),
                E("ui.people", "PEOPLE", "PERSONAS"),
                E("ui.morale", "MORALE", "MORAL"),
                E("ui.integrity", "INTEGRITY", "INTEGRIDAD"),
                E("ui.phase", "PHASE 2 · CREW & EVENTS", "FASE 2 · TRIPULACIÓN Y EVENTOS"),
                E("ui.log", "LOG", "REGISTRO"),
                E("ui.log.empty", "No news yet.", "Sin novedades."),
                E("ui.advance", "ADVANCE TURN", "AVANZAR TURNO"),
                E("ui.rest", "REST", "DESCANSAR"),
                E("ui.unassign", "UNASSIGN", "QUITAR DE SALA"),
                E("ui.debug", "DEBUG (F1)", "DEBUG (F1)"),
                E("ui.carnet", "VIEW ID CARD", "VER CARNET"),
                E("ui.help", "Click or drag a crew token to a room.\nAdvance the turn to produce, consume and trigger events.\nCrew who share a room build bonds; friends work better together.\nClick a token for its ID card; RELATIONS shows every bond.", "Clica o arrastra una ficha a una sala.\nAvanza el turno para producir, consumir y lanzar eventos.\nLos que comparten sala crean vínculos; los amigos trabajan mejor.\nClica una ficha para su carnet; RELACIONES muestra los vínculos."),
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
                E("ui.debug.title", "DEBUG · PHASE 2", "DEBUG · FASE 2"),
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
                E("ui.relations", "RELATIONS", "RELACIONES"),
                E("ui.relations.title", "CREW RELATIONS", "RELACIONES DE LA TRIPULACIÓN"),
                E("ui.relations.subtitle", "Crew who share a room grow closer or further apart. Friends lift morale; rivals drag it down.", "Los tripulantes que comparten sala se acercan o se distancian. Los amigos suben la moral; los rivales la hunden."),
                E("ui.relations.empty", "Not enough crew to compare.", "No hay suficientes tripulantes para comparar."),
                E("ui.relations.friends", "FRIENDS", "AMIGOS"),
                E("ui.relations.rivals", "RIVALS", "RIVALES"),
                E("ui.relations.neutral", "NEUTRAL", "NEUTRAL"),
                E("ui.relations.sharing", " · sharing a room", " · comparten sala"),
                E("ui.relations.close", "CLOSE", "CERRAR"),
                E("ui.event.hint", "Choose how the crew responds. A matching trait changes the outcome.", "Elige cómo responde la tripulación. Un rasgo compatible cambia el desenlace."),
                E("ui.event.continue", "CONTINUE", "CONTINUAR"),
                E("ui.event.trait_ready", "TRAIT · {0} — {1}", "RASGO · {0} — {1}"),
                E("ui.event.trait_missing", "TRAIT · {0} — no crew aboard", "RASGO · {0} — nadie a bordo"),
                E("ui.event.plain", "NO TRAIT CHECK", "SIN CONTROL DE RASGO"),
                E("ui.event.no_bed", "NO FREE BUNK", "SIN LITERA LIBRE"),
                E("ui.event.no_survivors", "NO SURVIVORS LEFT", "NO QUEDAN SUPERVIVIENTES"),
                E("ui.event.outcome", "OUTCOME", "DESENLACE"),
                E("ui.event.effects", "EFFECTS", "EFECTOS"),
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

                E("event.effect.food", "Food {0}", "Comida {0}"),
                E("event.effect.materials", "Material {0}", "Material {0}"),
                E("event.effect.integrity", "Hull {0}", "Casco {0}"),
                E("event.effect.group", "Crew {0} {1}", "Tripulación: {0} {1}"),
                E("event.effect.involved", "{0}: {1} {2}", "{0}: {1} {2}"),
                E("event.effect.affinity", "Bond {0}", "Vínculo {0}"),
                E("event.effect.recruit", "New survivor", "Nuevo superviviente"),
                E("event.stat.morale", "morale", "moral"),
                E("event.stat.health", "health", "salud"),
                E("event.stat.energy", "energy", "energía"),
                E("event.stat.trauma", "trauma", "trauma"),

                E("log.event", "Event: {0}.", "Evento: {0}."),
                E("log.event_result", "{0}", "{0}"),
                E("log.event_pending", "Resolve the current event first.", "Resuelve el evento actual primero."),
                E("log.event_no_bed", "There is no free bunk for a new survivor.", "No hay litera libre para un nuevo superviviente."),
                E("log.friends", "{0} and {1} are becoming friends.", "{0} y {1} se están haciendo amigos."),
                E("log.rivals", "{0} and {1} are at each other's throats.", "{0} y {1} están a la greña."),
                E("log.welcome", "The airship takes off. Manage the crew and keep the hull intact.", "El dirigible despega. Gestiona a la tripulación y mantén el casco entero."),
                E("log.hint", "Click a crew token and then a room, or drag the token. Advance the turn to produce, consume and face events.", "Clica un tripulante y luego una sala, o arrastra su ficha. Avanza el turno para producir, consumir y afrontar eventos."),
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
