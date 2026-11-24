using System.Collections.Generic;

namespace ShiftingWinds
{
    public static partial class Localization
    {
        private static void AddDefaultGameplayEntries(List<LocalizationEntry> list)
        {
            // --- SALAS DE LA NAVE ---
            list.Add(E("assignment.deck", "On deck", "En cubierta"));
            list.Add(E("room.slot", "Slot {0}", "Hueco {0}"));
            list.Add(E("room.helm.name", "Helm", "Timón"));
            list.Add(E("room.helm.desc", "Navigation. A pilot reduces hull wear.", "Navegación. Un piloto reduce el desgaste del casco."));
            list.Add(E("room.beds.name", "Bunks", "Camarotes"));
            list.Add(E("room.beds.desc", "Beds and rest. Sets crew capacity.", "Camas y descanso. Marca el tope de tripulación."));
            list.Add(E("room.kitchen.name", "Kitchen", "Cocina"));
            list.Add(E("room.kitchen.desc", "Produces Food based on crew Strength and efficiency.", "Produce Comida según la Fuerza y la eficiencia de los asignados."));
            list.Add(E("room.workshop.name", "Workshop", "Taller"));
            list.Add(E("room.workshop.desc", "Repairs the hull. A Handy crew member is more effective.", "Repara el casco. Manitas mejora la reparación."));
            list.Add(E("room.recreation.name", "Rec Room", "Recreación"));
            list.Add(E("room.recreation.desc", "Restores Morale for assigned crew and a little for everyone.", "Recupera Ánimo de los asignados y un poco del grupo."));
            list.Add(E("room.exterior_helm.name", "Helm (Deck)", "Timón (Cubierta)"));
            list.Add(E("room.exterior_helm.desc", "Deck helm. A helmsman reduces hull wear and navigates shifting winds.", "Timón en cubierta. Un piloto reduce el desgaste del casco y sortea las corrientes."));
            list.Add(E("room.mast.name", "Mast", "Mástil"));
            list.Add(E("room.mast.desc", "Mast and rigging. Up to 2 sailors handle sails and speed up travel.", "Mástil y aparejos. Hasta 2 marineros operan el velamen y aceleran la navegación."));
            list.Add(E("room.crow_nest.name", "Crow's Nest", "Vigía"));
            list.Add(E("room.crow_nest.desc", "Lookout aloft. Scans the skies, warns of hazards, and spots valuable loot.", "Puesto de vigía en lo alto. Otea el horizonte, anticipa peligros y descubre mejor botín."));
            list.Add(E("room.storage.name", "Storage Bay", "Almacenamiento"));
            list.Add(E("room.storage.desc", "Expands maximum storage capacity for Food and Materials.", "Amplía la capacidad máxima de almacén para Comida y Materiales."));
            list.Add(E("room.library.name", "Library", "Biblioteca"));
            list.Add(E("room.library.desc", "Crew studying here permanently increases their Intelligence (SHIFT).", "Los tripulantes que estudian aquí aumentan su Inteligencia permanentemente."));
            list.Add(E("room.gym.name", "Gymnasium", "Gimnasio"));
            list.Add(E("room.gym.desc", "Crew training here permanently increases their Strength (SHIFT).", "Los tripulantes que entrenan aquí aumentan su Fuerza permanentemente."));
            list.Add(E("room.brig.name", "Brig", "Cárcel"));
            list.Add(E("room.brig.desc", "Containment cell for rebellious crew members. Disables autonomy until released.", "Celda de contención para tripulantes rebeldes. Anula su autonomía hasta su liberación."));
            list.Add(E("room.cartographer.name", "Cartographer's Office", "Cartógrafo"));
            list.Add(E("room.cartographer.desc", "Scales with Intelligence to speed up air travel and predict wind shift directions.", "Escala con Inteligencia para acelerar viajes aéreos y predecir la dirección del viento."));
            list.Add(E("room.counselor.name", "Counselor's Quarters", "Orientador"));
            list.Add(E("room.counselor.desc", "An assigned counselor rapidly treats critical Faith loss and severe Trauma.", "Un orientador asignado rehabilita con rapidez la Fe crítica y el Trauma severo."));

            // --- ESTADÍSTICAS Y BONIFICACIONES DE SALAS (BUILD ROOM MODAL) ---
            list.Add(E("room.stat.crew_cap", "Crew Capacity", "Capacidad de tripulantes"));
            list.Add(E("room.stat.energy_rest", "Energy Recovery", "Recuperación de energía"));
            list.Add(E("room.stat.food_prod", "Base Food Production", "Producción base de comida"));
            list.Add(E("room.stat.food_scaling", "Strength Scaling", "Escalado por Fuerza"));
            list.Add(E("room.stat.hull_repair", "Base Hull Repair", "Reparación base de casco"));
            list.Add(E("room.stat.breakdown_fix", "Repair Breakdowns", "Repara averías de sala"));
            list.Add(E("room.stat.morale_boost", "Morale Recovery", "Recuperación de moral"));
            list.Add(E("room.stat.trauma_relief", "Trauma Recovery", "Alivio de trauma"));
            list.Add(E("room.stat.storage_food", "Food Capacity Bonus", "Bono almacén comida"));
            list.Add(E("room.stat.storage_mats", "Material Capacity Bonus", "Bono almacén materiales"));
            list.Add(E("room.stat.int_training", "Intelligence Gain", "Estudio de Inteligencia"));
            list.Add(E("room.stat.str_training", "Strength Gain", "Entrenamiento de Fuerza"));
            list.Add(E("room.stat.brig_contain", "Autonomous Lock", "Anula autonomía"));
            list.Add(E("room.stat.brig_contain_val", "Suppresses disobedience", "Suprime desobediencia"));
            list.Add(E("room.stat.brig_fight_stop", "Rivalry Control", "Control de rivales"));
            list.Add(E("room.stat.brig_fight_stop_val", "Prevents fights & riots", "Evita peleas y altercados"));
            list.Add(E("room.stat.travel_speed", "Air Travel Speed", "Velocidad de viaje"));
            list.Add(E("room.stat.wind_forecast", "Wind Forecast", "Predicción de viento"));
            list.Add(E("room.stat.faith_rehab", "Critical Faith Rehab", "Rehabilitación de Fe"));
            list.Add(E("room.stat.trauma_rehab", "Severe Trauma Rehab", "Alivio de Trauma severo"));
            list.Add(E("room.best.strength", "Strength (SHIFT)", "Fuerza (SHIFT)"));
            list.Add(E("room.best.intelligence", "Intelligence (SHIFT)", "Inteligencia (SHIFT)"));
            list.Add(E("room.best.handy", "Handy trait (+50% repair)", "Rasgo Manitas (+50% reparación)"));
            list.Add(E("room.best.gymrat", "Gymrat trait (+20% food)", "Rasgo Gymrat (+20% comida)"));
            list.Add(E("room.best.optimist", "Optimist trait (+Morale)", "Rasgo Optimista (+Moral)"));
            list.Add(E("room.best.counselor", "High Faith / Counseling", "Fe alta / Orientación"));

            // --- SISTEMA DE CAZA AÉREA CON ARPÓN ---
            list.Add(E("hunt.sighting", "Prey sighted in the cloud currents!", "¡Presa avistada en las corrientes nubosas!"));
            list.Add(E("hunt.aiming", "Aiming harpoon...", "Apuntando arpón..."));
            list.Add(E("hunt.throw", "Harpoon away!", "¡Lanzamiento de arpón!"));
            list.Add(E("hunt.hit", "Direct hit! Prey harpooned!", "¡Blanco directo! Presa arponada"));
            list.Add(E("hunt.miss", "Missed! The harpoon plunged into the clouds.", "¡Tiro fallido! El arpón cayó al vacío"));
            list.Add(E("hunt.retry", "Preparing next attempt ({0}/{1})...", "Preparando nuevo intento ({0}/{1})..."));
            list.Add(E("hunt.catch_reward", "+{0} Food (Catch prepared)", "+{0} Comida (Presa faenada)"));
            list.Add(E("hunt.exhausted", "The prey escaped into the wind currents.", "La presa escapó entre las corrientes"));

            // --- NODOS DE MAPA INICIALES ---
            list.Add(E("map.node.nest.name", "The Nest", "El Nido"));
            list.Add(E("map.node.nest.desc", "The crew's safe anchorage. There is nothing worth salvaging here.", "El anclaje seguro de la tripulación. No hay nada que saquear aquí."));
            list.Add(E("map.node.ashfall.name", "Ashfall", "Ceniza"));
            list.Add(E("map.node.ashfall.desc", "A buried town under gray ash. Tools and scrap in equal measure.", "Un pueblo enterrado bajo ceniza gris. Herramientas y chatarra a partes iguales."));
            list.Add(E("map.node.greenhouse.name", "Greenhouse", "Invernadero"));
            list.Add(E("map.node.greenhouse.desc", "Cracked glass and dead vines, but the seed vault might still hold.", "Cristales rotos y enredaderas muertas, pero la cámara de semillas podría guardar algo."));
            list.Add(E("map.node.narrows.name", "The Narrows", "El Estrecho"));
            list.Add(E("map.node.narrows.desc", "A canyon choked with wrecked convoy trucks.", "Un cañón atascado de camiones de convoy destrozados."));
            list.Add(E("map.node.scrapyard.name", "Scrapyard", "El Desguace"));
            list.Add(E("map.node.scrapyard.desc", "A mountain of rusted machinery and stripped hulls.", "Una montaña de maquinaria oxidada y cascos desguazados."));
            list.Add(E("map.node.deadlake.name", "Dead Lake", "Lago Muerto"));
            list.Add(E("map.node.deadlake.desc", "A dry lakebed dotted with sunken boats and old camps.", "Un lecho seco salpicado de barcas hundidas y campamentos viejos."));

            // --- RASGOS / TRAITS ---
            list.Add(E("trait.Manitas.name", "Handy", "Manitas"));
            list.Add(E("trait.Manitas.desc", "Repairs the hull 50% faster in the Workshop.", "Repara el casco un 50% más rápido en el Taller."));
            list.Add(E("trait.Gymrat.name", "Gym Rat", "Gymrat"));
            list.Add(E("trait.Gymrat.desc", "Works 20% faster in the Kitchen and Workshop.", "Trabaja un 20% más rápido en Cocina y Taller."));
            list.Add(E("trait.Optimista.name", "Optimist", "Optimista"));
            list.Add(E("trait.Optimista.desc", "+3 morale each turn.", "+3 de ánimo cada turno."));
            list.Add(E("trait.Pesimista.name", "Pessimist", "Pesimista"));
            list.Add(E("trait.Pesimista.desc", "-3 morale each turn.", "-3 de ánimo cada turno."));
            list.Add(E("trait.Impulsivo.name", "Impulsive", "Impulsivo"));
            list.Add(E("trait.Impulsivo.desc", "Acts before thinking in events. Often finds more loot — and more trouble.", "Actúa antes de pensar en los eventos. A menudo encuentra más botín... y más problemas."));
            list.Add(E("trait.Naturalista.name", "Naturalist", "Naturalista"));
            list.Add(E("trait.Naturalista.desc", "Reads weather and finds food in events. Will improve looting in forests and farms.", "Lee el tiempo y encuentra comida en los eventos. Mejorará el saqueo en bosques y granjas."));
            list.Add(E("trait.Introvertido.name", "Introvert", "Introvertido"));
            list.Add(E("trait.Introvertido.desc", "Bonds slowly with roommates, but keeps a cool head in social events.", "Crea vínculos despacio con sus compañeros, pero mantiene la cabeza fría en eventos sociales."));
            list.Add(E("trait.Extrovertido.name", "Extrovert", "Extrovertido"));
            list.Add(E("trait.Extrovertido.desc", "Bonds quickly with roommates and shines in social events.", "Crea vínculos rápido con sus compañeros y brilla en eventos sociales."));

            // --- EVENTOS NARRATIVOS (FASE 2) ---
            list.Add(E("event.storm.title", "A Storm Front", "Frente de tormenta"));
            list.Add(E("event.storm.desc", "Black clouds churn ahead. The airship groans as the wind tears at the hull.", "Nubes negras se arremolinan delante. El dirigible cruje mientras el viento azota el casco."));
            list.Add(E("event.storm.opt1.label", "Brace the hull", "Reforzar el casco"));
            list.Add(E("event.storm.opt1.trait", "{0} crawls along the struts and lashes the seams tight. The storm leaves its mark, but the hull holds.", "{0} recorre los puntales y ata las juntas con fuerza. La tormenta deja su marca, pero el casco aguanta."));
            list.Add(E("event.storm.opt1.default", "The crew ties down what it can, but a seam bursts under the pressure.", "La tripulación asegura lo que puede, pero una junta revienta por la presión."));
            list.Add(E("event.storm.opt2.label", "Ride the high winds", "Subir a la corriente alta"));
            list.Add(E("event.storm.opt2.trait", "{0} reads the clouds and finds a gap in the front. The ship slips through almost untouched.", "{0} lee las nubes y encuentra un hueco en el frente. La nave se cuela casi intacta."));
            list.Add(E("event.storm.opt2.default", "The helm fights the wind blindly. The hull takes a beating.", "El timón lucha contra el viento a ciegas. El casco recibe una paliza."));
            list.Add(E("event.storm.opt3.label", "Lighten the load", "Aligerar la carga"));
            list.Add(E("event.storm.opt3.default", "Crates go overboard to gain height. The storm passes, but the supplies are gone.", "Las cajas caen al vacío para ganar altura. La tormenta pasa, pero los suministros se han ido."));

            list.Add(E("event.crate.title", "A Crate in the Rigging", "Una caja en el aparejo"));
            list.Add(E("event.crate.desc", "A sealed supply crate is tangled in the ropes. The markings washed away long ago.", "Una caja de suministros sellada está enredada en las cuerdas. Las marcas se borraron hace mucho."));
            list.Add(E("event.crate.opt1.label", "Pry it open now", "Forzarla ahora"));
            list.Add(E("event.crate.opt1.trait", "{0} rips the lid off before anyone can stop it. The crate is full of tools — and a sharp surprise.", "{0} arranca la tapa antes de que nadie pueda evitarlo. La caja está llena de herramientas... y de una sorpresa cortante."));
            list.Add(E("event.crate.opt1.default", "The crew works the lid open carefully. Useful scraps inside.", "La tripulación abre la tapa con cuidado. Dentro hay restos útiles."));
            list.Add(E("event.crate.opt2.label", "Winch it onto the deck", "Subirla con el cabrestante"));
            list.Add(E("event.crate.opt2.trait", "{0} secures the crate with a proper harness. Everything inside survives the trip.", "{0} asegura la caja con un arnés adecuado. Todo lo que hay dentro sobrevive al viaje."));
            list.Add(E("event.crate.opt2.default", "The crate swings wildly and cracks against the hull. Half the contents are lost.", "La caja oscila sin control y choca contra el casco. Se pierde la mitad del contenido."));
            list.Add(E("event.crate.opt3.label", "Cut it loose", "Cortar las cuerdas"));
            list.Add(E("event.crate.opt3.default", "The crate vanishes into the clouds. The crew breathes easier.", "La caja desaparece entre las nubes. La tripulación respira más tranquila."));

            list.Add(E("event.signal.title", "A Distress Signal", "Una señal de socorro"));
            list.Add(E("event.signal.desc", "A cracked relay repeats the same coordinates. Someone down there is still alive.", "Un repetidor agrietado repite las mismas coordenadas. Alguien ahí abajo sigue vivo."));
            list.Add(E("event.signal.opt1.label", "Answer the call", "Responder a la llamada"));
            list.Add(E("event.signal.opt1.trait", "{0} talks the survivor through the wreckage. They climb aboard with a shaky smile.", "{0} guía al superviviente entre los restos. Sube a bordo con una sonrisa temblorosa."));
            list.Add(E("event.signal.opt1.default", "The crew follows the signal and finds a survivor. There is barely room, but no one is left behind.", "La tripulación sigue la señal y encuentra a un superviviente. Apenas hay sitio, pero nadie se queda atrás."));
            list.Add(E("event.signal.opt2.label", "Broadcast a warning", "Emitir una advertencia"));
            list.Add(E("event.signal.opt2.trait", "{0} keeps the channel open and lifts the crew's spirits with a steady voice.", "{0} mantiene abierto el canal y anima a la tripulación con una voz firme."));
            list.Add(E("event.signal.opt2.default", "The warning goes out, but the silence afterward weighs on everyone.", "La advertencia se emite, pero el silencio posterior pesa sobre todos."));
            list.Add(E("event.signal.opt3.label", "Stay silent", "Mantener silencio"));
            list.Add(E("event.signal.opt3.trait", "{0} turns the radio off. They have heard too many traps dressed as rescue.", "{0} apaga la radio. Ha oído demasiadas trampas disfrazadas de rescate."));
            list.Add(E("event.signal.opt3.default", "The signal fades behind the clouds. Nobody says what they are thinking.", "La señal se desvanece tras las nubes. Nadie dice lo que piensa."));

            list.Add(E("event.fire.title", "Fire in the Galley", "Fuego en la cocina"));
            list.Add(E("event.fire.desc", "Grease has caught fire in the Kitchen. Smoke crawls along the ceiling.", "La grasa se ha incendiado en la cocina. El humo trepa por el techo."));
            list.Add(E("event.fire.opt1.label", "Smother it with wet cloth", "Sofocarlo con tela húmeda"));
            list.Add(E("event.fire.opt1.trait", "{0} cuts off the air and beats the flames down. The Kitchen survives.", "{0} corta el aire y sofoca las llamas. La cocina sobrevive."));
            list.Add(E("event.fire.opt1.default", "The crew throws water and cloth at the flames. The fire dies, but the stores are ruined.", "La tripulación lanza agua y tela a las llamas. El fuego muere, pero los víveres están arruinados."));
            list.Add(E("event.fire.opt2.label", "Dump the burning stores", "Tirar los víveres ardiendo"));
            list.Add(E("event.fire.opt2.default", "The burning shelves go out the hatch. The crew is safe, but dinner is gone.", "Los estantes en llamas salen por la escotilla. La tripulación está a salvo, pero la cena se ha ido."));
            list.Add(E("event.fire.opt3.label", "Fight it bare-handed", "Luchar a mano limpia"));
            list.Add(E("event.fire.opt3.trait", "{0} charges into the smoke and drags the burning barrel out. The crew cheers.", "{0} entra en el humo y saca el barril ardiendo. La tripulación vitorea."));
            list.Add(E("event.fire.opt3.default", "The crew fights the fire with whatever is at hand. It costs them.", "La tripulación lucha contra el fuego con lo que tiene a mano. Les cuesta caro."));

            list.Add(E("event.nightmares.title", "Night Terrors", "Pesadillas"));
            list.Add(E("event.nightmares.desc", "A scream cuts through the night. Someone is reliving the fall of the old world.", "Un grito corta la noche. Alguien revive la caída del viejo mundo."));
            list.Add(E("event.nightmares.opt1.label", "Sit with them until dawn", "Quedarse con ellos hasta el amanecer"));
            list.Add(E("event.nightmares.opt1.trait", "{0} sits beside them and talks about the day the winds changed. The shaking stops.", "{0} se sienta a su lado y habla del día en que cambiaron los vientos. El temblor se detiene."));
            list.Add(E("event.nightmares.opt1.default", "The crew takes turns keeping watch. Nobody sleeps well.", "La tripulación hace turnos de vigilancia. Nadie duerme bien."));
            list.Add(E("event.nightmares.opt2.label", "Let them cope alone", "Dejar que lo superen solos"));
            list.Add(E("event.nightmares.opt2.trait", "{0} knows better than to crowd them. By morning, they are steady again.", "{0} sabe que no debe agobiarlos. Por la mañana, vuelven a estar estables."));
            list.Add(E("event.nightmares.opt2.default", "The sobbing stops eventually. The silence is worse.", "El llanto cesa con el tiempo. El silencio es peor."));
            list.Add(E("event.nightmares.opt3.label", "Wake everyone for cards", "Despertar a todos para jugar a las cartas"));
            list.Add(E("event.nightmares.opt3.trait", "{0} deals the cards and starts a ridiculous story. Laughter breaks the tension.", "{0} reparte las cartas y empieza una historia absurda. La risa rompe la tensión."));
            list.Add(E("event.nightmares.opt3.default", "The game starts badly and ends worse. Everyone goes back to bed tired.", "La partida empieza mal y acaba peor. Todos vuelven a la cama cansados."));

            list.Add(E("event.farm.title", "Ruined Fields", "Campos en ruinas"));
            list.Add(E("event.farm.desc", "A dead farm drifts below the airship. There might be something left in the silos.", "Una granja muerta pasa bajo el dirigible. Puede que quede algo en los silos."));
            list.Add(E("event.farm.opt1.label", "Send a foraging party", "Enviar un grupo de búsqueda"));
            list.Add(E("event.farm.opt1.trait", "{0} finds a dry silo under the ash and fills every sack they can haul.", "{0} encuentra un silo seco bajo la ceniza y llena todos los sacos que pueden cargar."));
            list.Add(E("event.farm.opt1.default", "The party comes back with a few edible roots and a lot of ash.", "El grupo vuelve con unas pocas raíces comestibles y mucha ceniza."));
            list.Add(E("event.farm.opt2.label", "Strip the sheds for parts", "Desmantelar los cobertizos"));
            list.Add(E("event.farm.opt2.trait", "{0} tears the old machinery apart and hauls back a full load of scrap.", "{0} desmonta la vieja maquinaria y trae una carga completa de chatarra."));
            list.Add(E("event.farm.opt2.default", "The sheds are already picked clean. The crew wastes the day searching.", "Los cobertizos ya están vacíos. La tripulación pierde el día buscando."));
            list.Add(E("event.farm.opt3.label", "Keep flying", "Seguir volando"));
            list.Add(E("event.farm.opt3.default", "The farm disappears behind the clouds. The crew saves its strength.", "La granja desaparece tras las nubes. La tripulación ahorra fuerzas."));

            list.Add(E("event.argument.title", "A Heated Argument", "Una discusión acalorada"));
            list.Add(E("event.argument.desc", "Two crew members are shouting over a spilled ration. The whole deck is watching.", "Dos tripulantes gritan por una ración derramada. Toda la cubierta mira."));
            list.Add(E("event.argument.opt1.label", "Step in and mediate", "Intervenir y mediar"));
            list.Add(E("event.argument.opt1.trait", "{0} gets both of them talking instead of shouting. The ration is forgotten.", "{0} consigue que ambos hablen en vez de gritar. La ración queda olvidada."));
            list.Add(E("event.argument.opt1.default", "The crew separates them before someone throws a punch. Nothing is settled.", "La tripulación los separa antes de que alguien lance un puñetazo. Nada queda resuelto."));
            list.Add(E("event.argument.opt2.label", "Let them settle it", "Dejar que lo resuelvan"));
            list.Add(E("event.argument.opt2.trait", "{0} lets them shout it out, then drags both to the galley. It works.", "{0} deja que griten, luego arrastra a los dos a la cocina. Funciona."));
            list.Add(E("event.argument.opt2.default", "The argument ends with a split lip and a cold silence.", "La discusión acaba con un labio partido y un silencio gélido."));
            list.Add(E("event.argument.opt3.label", "Take away the ration", "Quitarles la ración"));
            list.Add(E("event.argument.opt3.trait", "{0} coldly reminds them what real hunger feels like. The fight stops, but nobody thanks them.", "{0} les recuerda con frialdad lo que es el hambre de verdad. La pelea termina, pero nadie se lo agradece."));
            list.Add(E("event.argument.opt3.default", "The punishment shames them both. The deck stays quiet.", "El castigo avergüenza a ambos. La cubierta queda en silencio."));

            list.Add(E("event.breakup.title", "Dramatic Breakup: {0} & {1}", "Ruptura Dramática: {0} y {1}"));
            list.Add(E("event.breakup.desc", "A heartbreaking confrontation shatters the bond between {0} and {1}. What was once deep love collapses under the relentless pressure of the voyage.", "Una confrontación desgarradora estalla entre {0} y {1}. Lo que antes era un amor apasionado se derrumba ante la brutal presión del viaje."));
            list.Add(E("event.breakup.opt1.label", "Mediate with emotional care", "Mediar con empatía emocional"));
            list.Add(E("event.breakup.opt1.trait", "{0} intervenes with gentle wisdom. The couple steps back before hatred takes hold, parting ways with quiet sadness.", "{0} interviene con templanza y sabiduría. La pareja se separa con tristeza antes de que el odio los consuma."));
            list.Add(E("event.breakup.opt1.default", "The clumsy attempt at mediation backfires. They turn on each other with open fury, swearing lifelong hatred.", "El torpe intento de mediación fracasa. Estallan en cólera y se declaran enemigos a muerte."));
            list.Add(E("event.breakup.opt2.label", "Order an immediate separation", "Ordenar separación inmediata de salas"));
            list.Add(E("event.breakup.opt2.trait", "{0} enforces order swiftly. Bitter rivalry replaces their shared affection.", "{0} impone orden con rapidez. Una fría rivalidad sustituye su antiguo afecto."));
            list.Add(E("event.breakup.opt2.default", "They withdraw into sullen hostility. Cold rivalry takes root.", "Se repliegan con hostilidad. Una distante rivalidad se instala entre ambos."));

            list.Add(E("event.hate_to_love.title", "From Hate to Love: {0} & {1}", "Del Odio al Amor: {0} y {1}"));
            list.Add(E("event.hate_to_love.desc", "Trapped together resolving a catastrophic malfunction, an unexpected spark ignites between {0} and {1}. Their hostility transforms into overpowering passion.", "Atrapados juntos resolviendo una avería catastrófica, una chispa inesperada salta entre {0} y {1}. Su enemistad se transforma de golpe en una pasión arrolladora."));
            list.Add(E("event.hate_to_love.opt1.label", "Surrender to the newfound passion", "Entregarse a la pasión repentina"));
            list.Add(E("event.hate_to_love.opt1.trait", "{0} celebrates their unexpected union. The crew is stunned, but love has conquered hostility!", "{0} celebra su inesperada unión. ¡La tripulación queda asombrada ante este amor apasionado!"));
            list.Add(E("event.hate_to_love.opt1.default", "Past grievances dissolve completely. They fall deeply and passionately in love!", "Los viejos rencores se desvanecen por completo. ¡Han caído en un amor ciego y apasionado!"));
            list.Add(E("event.hate_to_love.opt2.label", "Channel the energy into camaraderie", "Canalizar la energía en pura camaradería"));
            list.Add(E("event.hate_to_love.opt2.trait", "{0} turns their intensity into productive teamwork. They emerge as firm, trusted friends.", "{0} canaliza la energía hacia el trabajo en equipo. Salen de allí como sólidos amigos de confianza."));
            list.Add(E("event.hate_to_love.opt2.default", "They acknowledge mutual respect. Their feud ends and a solid friendship begins.", "Reconocen su respeto mutuo. La enemistad termina y nace una amistad sincera."));

            list.Add(E("event.stowaway.title", "A Stowaway", "Un polizón"));
            list.Add(E("event.stowaway.desc", "A thin stranger crawls out of the cargo hold. They look more hungry than dangerous.", "Un desconocido flaco sale del depósito de carga. Parece más hambriento que peligroso."));
            list.Add(E("event.stowaway.opt1.label", "Give them a bunk", "Darles una litera"));
            list.Add(E("event.stowaway.opt1.trait", "{0} shares a blanket and a few stories. By morning, the stranger is one of the crew.", "{0} comparte una manta y unas historias. Por la mañana, el desconocido es uno más."));
            list.Add(E("event.stowaway.opt1.default", "The stranger gets a bunk and a ration. The crew watches them all night.", "El desconocido recibe una litera y una ración. La tripulación lo vigila toda la noche."));
            list.Add(E("event.stowaway.opt2.label", "Share a meal and let them go", "Compartir comida y dejarlos marchar"));
            list.Add(E("event.stowaway.opt2.trait", "{0} packs a ration and a kind word. The stranger leaves lighter, and so does the crew.", "{0} prepara una ración y una palabra amable. El desconocido se va más ligero, y la tripulación también."));
            list.Add(E("event.stowaway.opt2.default", "The stranger eats quickly and slips away with a nod. The crew feels the loss.", "El desconocido come rápido y se marcha con un gesto. La tripulación siente la pérdida."));
            list.Add(E("event.stowaway.opt3.label", "Search them for supplies", "Registrarles en busca de suministros"));
            list.Add(E("event.stowaway.opt3.trait", "{0} finds a hidden tool roll, then lets the stranger keep their boots. Nobody argues.", "{0} encuentra un rollo de herramientas escondido y deja que el desconocido se quede con sus botas. Nadie protesta."));
            list.Add(E("event.stowaway.opt3.default", "The search turns ugly. There is little to show for it.", "El registro se vuelve feo. Apenas hay nada que mostrar."));

            // --- EVENTOS DE SAQUEO (FASE 3) ---
            list.Add(E("event.loot_clinic.title", "The Ruined Clinic", "La clínica en ruinas"));
            list.Add(E("event.loot_clinic.desc", "Dust and shattered glass. A few sealed cabinets might still hold something useful.", "Polvo y cristales rotos. Puede que algunas vitrinas selladas guarden algo útil."));
            list.Add(E("event.loot_clinic.opt1.label", "Search the cabinets", "Registrar las vitrinas"));
            list.Add(E("event.loot_clinic.opt1.trait", "{0} pries the cabinets open without breaking the seals. Bandages and pills — and a little food.", "{0} abre las vitrinas sin romper los sellos. Vendas, pastillas... y algo de comida."));
            list.Add(E("event.loot_clinic.opt1.default", "The cabinets crumble at the touch. A few supplies survive.", "Las vitrinas se deshacen al tocarlas. Sobreviven unos pocos suministros."));
            list.Add(E("event.loot_clinic.opt2.label", "Smash and grab", "Romper y coger"));
            list.Add(E("event.loot_clinic.opt2.trait", "{0} kicks the cabinets apart and grabs everything in reach. Glass cuts deep, but the haul is good.", "{0} derriba las vitrinas a patadas y agarra todo lo que alcanza. El cristal corta, pero el botín es bueno."));
            list.Add(E("event.loot_clinic.opt2.default", "The noise draws attention. The party grabs what it can and runs.", "El ruido llama la atención. La partida coge lo que puede y corre."));
            list.Add(E("event.loot_clinic.opt3.label", "Leave it", "Dejarlo"));
            list.Add(E("event.loot_clinic.opt3.default", "The clinic is too quiet. The party backs out.", "La clínica está demasiado silenciosa. La partida retrocede."));

            list.Add(E("event.loot_generator.title", "The Dead Generator", "El generador muerto"));
            list.Add(E("event.loot_generator.desc", "A hulking generator sits half-buried in ash. Its copper guts are still intact.", "Un generador enorme está semienterrado en ceniza. Sus tripas de cobre siguen intactas."));
            list.Add(E("event.loot_generator.opt1.label", "Strip the copper", "Extraer el cobre"));
            list.Add(E("event.loot_generator.opt1.trait", "{0} knows exactly where to cut. The copper comes free in clean coils.", "{0} sabe exactamente dónde cortar. El cobre sale en bobinas limpias."));
            list.Add(E("event.loot_generator.opt1.default", "The party hacks at the casing until their arms ache.", "La partida golpea la carcasa hasta que le duelen los brazos."));
            list.Add(E("event.loot_generator.opt2.label", "Drain the fuel lines", "Vaciar las líneas de combustible"));
            list.Add(E("event.loot_generator.opt2.trait", "{0} wrenches the lines open and fills every can they brought.", "{0} abre las líneas a la fuerza y llena todas las latas que trajeron."));
            list.Add(E("event.loot_generator.opt2.default", "The lines are dry and the cans stay empty.", "Las líneas están secas y las latas se quedan vacías."));
            list.Add(E("event.loot_generator.opt3.label", "Mark it and move on", "Marcarlo y seguir"));
            list.Add(E("event.loot_generator.opt3.default", "The generator stays where it fell.", "El generador se queda donde cayó."));

            list.Add(E("event.loot_survivor.title", "Someone in the Rubble", "Alguien entre los escombros"));
            list.Add(E("event.loot_survivor.desc", "A weak voice calls from under a collapsed wall. They are pinned, not dead.", "Una voz débil llama bajo una pared derrumbada. Están atrapados, no muertos."));
            list.Add(E("event.loot_survivor.opt1.label", "Dig them out", "Sacarlos de ahí"));
            list.Add(E("event.loot_survivor.opt1.trait", "{0} lifts the slab and pulls the survivor free. They have a bad leg, but they can walk.", "{0} levanta la losa y saca al superviviente. Tiene una pierna mala, pero puede caminar."));
            list.Add(E("event.loot_survivor.opt1.default", "The party digs with bare hands. The survivor is free, but it takes a toll.", "La partida cava con las manos desnudas. El superviviente queda libre, pero les pasa factura."));
            list.Add(E("event.loot_survivor.opt2.label", "Pass supplies through the gap", "Pasar suministros por el hueco"));
            list.Add(E("event.loot_survivor.opt2.trait", "{0} kneels by the gap and talks to them while passing water. The voice grows steadier.", "{0} se arrodilla junto al hueco y les habla mientras les pasa agua. La voz se vuelve más firme."));
            list.Add(E("event.loot_survivor.opt2.default", "The party leaves a canteen and moves on. The voice follows them.", "La partida deja una cantimplora y sigue. La voz los persigue."));
            list.Add(E("event.loot_survivor.opt3.label", "Leave", "Marcharse"));
            list.Add(E("event.loot_survivor.opt3.default", "The rubble settles behind them.", "Los escombros se asientan a sus espaldas."));

            list.Add(E("event.loot_collapse.title", "The Floor Gives Way", "El suelo cede"));
            list.Add(E("event.loot_collapse.desc", "The floor of the old warehouse groans. Half the party is already inside.", "El suelo del viejo almacén cruje. Media partida ya está dentro."));
            list.Add(E("event.loot_collapse.opt1.label", "Pull them out", "Sacarlos"));
            list.Add(E("event.loot_collapse.opt1.trait", "{0} hauls two of them back through the gap before the floor drops.", "{0} saca a dos por el hueco antes de que el suelo caiga."));
            list.Add(E("event.loot_collapse.opt1.default", "The party drags everyone out, but not before the floor takes its due.", "La partida los saca a todos, pero el suelo se cobra su parte."));
            list.Add(E("event.loot_collapse.opt2.label", "Cut the packs loose", "Soltar las mochilas"));
            list.Add(E("event.loot_collapse.opt2.trait", "{0} cuts the straps and shoves them toward the door. The packs fall with the floor.", "{0} corta las correas y los empuja hacia la puerta. Las mochilas caen con el suelo."));
            list.Add(E("event.loot_collapse.opt2.default", "The packs go down with the floor. The party escapes empty-handed.", "Las mochilas caen con el suelo. La partida escapa con las manos vacías."));
            list.Add(E("event.loot_collapse.opt3.label", "Freeze", "Quedarse quietos"));
            list.Add(E("event.loot_collapse.opt3.default", "The floor holds, barely. Everyone backs out slowly.", "El suelo aguanta, apenas. Todos retroceden despacio."));

            list.Add(E("event.loot_dogs.title", "Wild Dogs", "Perros salvajes"));
            list.Add(E("event.loot_dogs.desc", "A pack of thin dogs circles the salvage. They are hungry, not stupid.", "Una jauría de perros flacos rodea el botín. Tienen hambre, no son tontos."));
            list.Add(E("event.loot_dogs.opt1.label", "Fight them off", "Ahuyentarlos"));
            list.Add(E("event.loot_dogs.opt1.trait", "{0} charges the pack with a pipe. The dogs scatter, leaving their den.", "{0} carga contra la jauría con un tubo. Los perros se dispersan y abandonan su guarida."));
            list.Add(E("event.loot_dogs.opt1.default", "The party fights them off with sticks. It is ugly and close.", "La partida los ahuyenta con palos. Es feo y demasiado cerca."));
            list.Add(E("event.loot_dogs.opt2.label", "Throw them food", "Lanzarles comida"));
            list.Add(E("event.loot_dogs.opt2.trait", "{0} tosses a ration wide and calm. The pack follows it, not the party.", "{0} lanza una ración lejos y con calma. La jauría la sigue a ella, no a la partida."));
            list.Add(E("event.loot_dogs.opt2.default", "The dogs take the ration and keep circling. The party retreats.", "Los perros se llevan la ración y siguen rondando. La partida se retira."));
            list.Add(E("event.loot_dogs.opt3.label", "Back away", "Retroceder"));
            list.Add(E("event.loot_dogs.opt3.default", "The party leaves the salvage to the dogs.", "La partida deja el botín a los perros."));

            // --- PELIGROS EN TIERRA ---
            list.Add(E("event.danger_raiders.title", "Scavengers on the Ridge", "Carroñeros en la cresta"));
            list.Add(E("event.danger_raiders.desc", "Figures with rifles are working their way down the slope toward the airship. They have seen you.", "Figuras con rifles bajan por la ladera hacia el dirigible. Os han visto."));
            list.Add(E("event.danger_raiders.opt1.label", "Stand your ground", "Mantener la posición"));
            list.Add(E("event.danger_raiders.opt1.trait", "{0} organizes the defense and holds the ramp. A few shots, no casualties.", "{0} organiza la defensa y aguanta la rampa. Unos disparos, sin bajas."));
            list.Add(E("event.danger_raiders.opt1.default", "The crew fires wildly and drives them off. The hull pays for it.", "La tripulación dispara sin orden y los ahuyenta. El casco lo paga."));
            list.Add(E("event.danger_raiders.opt2.label", "Pay them off", "Pagarles"));
            list.Add(E("event.danger_raiders.opt2.trait", "{0} counts out a bribe and haggles them down. They leave.", "{0} cuenta un soborno y regatea hasta bajarlo. Se marchan."));
            list.Add(E("event.danger_raiders.opt2.default", "The scavengers take the offering and keep walking. It costs more than it should.", "Los carroñeros toman la ofrenda y siguen su camino. Cuesta más de lo que debería."));
            list.Add(E("event.danger_raiders.opt3.label", "Hide and wait", "Esconderse y esperar"));
            list.Add(E("event.danger_raiders.opt3.trait", "{0} kills the lights and keeps everyone still. The raiders pass.", "{0} apaga las luces y mantiene a todos quietos. Los carroñeros pasan de largo."));
            list.Add(E("event.danger_raiders.opt3.default", "The crew hides in the hold for hours. The raiders take a crate.", "La tripulación se esconde en la bodega durante horas. Los carroñeros se llevan una caja."));

            list.Add(E("event.danger_storm.title", "A Storm Wall", "Un muro de tormenta"));
            list.Add(E("event.danger_storm.desc", "The horizon turns black and starts to move. A storm wall is coming across the flats.", "El horizonte se vuelve negro y empieza a moverse. Un muro de tormenta cruza la llanura."));
            list.Add(E("event.danger_storm.opt1.label", "Climb through it", "Ascender a través"));
            list.Add(E("event.danger_storm.opt1.trait", "{0} reads the wall and finds the thin edge. The ship climbs through.", "{0} lee el muro y encuentra su borde débil. La nave asciende a través."));
            list.Add(E("event.danger_storm.opt1.default", "The ship climbs blind and takes the full blow.", "La nave asciende a ciegas y recibe el golpe completo."));
            list.Add(E("event.danger_storm.opt2.label", "Anchor down and brace", "Anclar y asegurar"));
            list.Add(E("event.danger_storm.opt2.trait", "{0} lashes the hull to the ground and seals the vents. The ship shakes but holds.", "{0} ata el casco al suelo y sella las ventilaciones. La nave tiembla pero aguanta."));
            list.Add(E("event.danger_storm.opt2.default", "The anchors tear loose and the hull screams.", "Los anclajes se sueltan y el casco grita."));
            list.Add(E("event.danger_storm.opt3.label", "Dump ballast", "Soltar lastre"));
            list.Add(E("event.danger_storm.opt3.default", "The crew dumps cargo to keep the ship steady.", "La tripulación suelta carga para mantener la nave estable."));

            list.Add(E("event.danger_sandstorm.title", "Ash Storm", "Tormenta de ceniza"));
            list.Add(E("event.danger_sandstorm.desc", "The wind rises and the air turns gray. Ash gets into everything.", "El viento arrecia y el aire se vuelve gris. La ceniza se mete en todo."));
            list.Add(E("event.danger_sandstorm.opt1.label", "Seal the ship", "Sellar la nave"));
            list.Add(E("event.danger_sandstorm.opt1.trait", "{0} patches the vents and seals the deck. The crew breathes easy.", "{0} parchea las ventilaciones y sella la cubierta. La tripulación respira tranquila."));
            list.Add(E("event.danger_sandstorm.opt1.default", "The crew stuffs rags into the gaps. It is not enough.", "La tripulación mete trapos en las grietas. No es suficiente."));
            list.Add(E("event.danger_sandstorm.opt2.label", "Wait it out", "Esperar a que pase"));
            list.Add(E("event.danger_sandstorm.opt2.trait", "{0} keeps the crew busy with stories while the storm passes. Spirits hold.", "{0} mantiene a la tripulación entretenida con historias mientras pasa la tormenta. El ánimo aguanta."));
            list.Add(E("event.danger_sandstorm.opt2.default", "The storm lasts longer than anyone expected. The crew sits in silence.", "La tormenta dura más de lo esperado. La tripulación se sienta en silencio."));
            list.Add(E("event.danger_sandstorm.opt3.label", "Move deeper into the wreck", "Adentrarse en los restos"));
            list.Add(E("event.danger_sandstorm.opt3.trait", "{0} leads the crew into a sheltered trench. The ship waits alone.", "{0} guía a la tripulación a una trinchera resguardada. La nave espera sola."));
            list.Add(E("event.danger_sandstorm.opt3.default", "The party gets lost in the ash and comes back exhausted.", "La partida se pierde en la ceniza y vuelve agotada."));

            // --- EFECTOS Y STATS DE EVENTOS ---
            list.Add(E("event.effect.food", "Food {0}", "Comida {0}"));
            list.Add(E("event.effect.materials", "Material {0}", "Material {0}"));
            list.Add(E("event.effect.integrity", "Hull {0}", "Casco {0}"));
            list.Add(E("event.effect.group", "Crew {0} {1}", "Tripulación: {0} {1}"));
            list.Add(E("event.effect.party", "Loot party {0} {1}", "Partida: {0} {1}"));
            list.Add(E("event.effect.involved", "{0}: {1} {2}", "{0}: {1} {2}"));
            list.Add(E("event.effect.affinity", "Bond {0}", "Vínculo {0}"));
            list.Add(E("event.effect.force_tier", "Relationship forced to {0}!", "¡Relación forzada a {0}!"));
            list.Add(E("event.effect.pair_affinity", "Couple bond {0}", "Vínculo de pareja {0}"));
            list.Add(E("event.effect.recruit", "New survivor", "Nuevo superviviente"));
            list.Add(E("event.stat.morale", "morale", "moral"));
            list.Add(E("event.stat.health", "health", "salud"));
            list.Add(E("event.stat.energy", "energy", "energía"));
            list.Add(E("event.stat.trauma", "trauma", "trauma"));
            list.Add(E("event.stat.hunger", "hunger", "hambre"));
            list.Add(E("event.effect.travel_turns", "Travel time {0} turns", "Tiempo de viaje {0} turnos"));
            list.Add(E("event.effect.wind_shift", "Sudden wind current shift!", "¡Cambio repentino de corrientes de viento!"));
            list.Add(E("event.effect.room_damaged", "Room damaged: {0}", "Sala averiada: {0}"));
            list.Add(E("ui.event.random_room", "Random room", "Sala aleatoria"));
            list.Add(E("event.effect.crew_killed", "{0} was lost!", "¡{0} ha perecido!"));
            list.Add(E("event.effect.random_killed", "A crew member was lost!", "¡Un tripulante ha caído al vacío!"));
            list.Add(E("event.effect.trait_granted", "{0} gained trait: {1}", "{0} adquiere el rasgo: {1}"));
            list.Add(E("event.effect.trait_removed", "{0} lost trait: {1}", "{0} pierde el rasgo: {1}"));
            list.Add(E("event.effect.pair_stat", "Couple {0} {1}", "Pareja: {0} {1}"));
            list.Add(E("event.effect.cost_food", "-{0} Food", "-{0} Comida"));
            list.Add(E("event.effect.cost_materials", "-{0} Materials", "-{0} Materiales"));
            list.Add(E("event.effect.stat_check", "{0} {1}+", "{0} {1}+"));
            list.Add(E("event.effect.chance", "{0}% success chance", "{0}% prob. de éxito"));
            list.Add(E("event.stat.strength", "Strength", "Fuerza"));
            list.Add(E("event.stat.intelligence", "Intelligence", "Inteligencia"));
            list.Add(E("event.stat.faith", "Faith", "Fe"));

            // --- RESULTADOS Y MENSAJES DE LOG ---
            list.Add(E("loot.result", "Loot: {0} food · {1} material", "Botín: {0} comida · {1} material"));
            list.Add(E("loot.result_lost", "The salvage never made it back.", "El botín nunca regresó."));
            list.Add(E("log.travel_start", "The airship sets sail for {0}. {1} turns.", "El dirigible zarpa hacia {0}. {1} turnos."));
            list.Add(E("log.travel_progress", "Under way to {0} · {1} turns left.", "En camino a {0} · quedan {1} turnos."));
            list.Add(E("log.arrived", "Arrived at {0}. The airship lands.", "Llegada a {0}. El dirigible aterriza."));
            list.Add(E("log.takeoff", "The airship lifts off from {0}.", "El dirigible despega de {0}."));
            list.Add(E("log.travel_invalid", "Invalid destination.", "Destino inválido."));
            list.Add(E("log.already_sailing", "The airship is already under way.", "El dirigible ya está en camino."));
            list.Add(E("log.takeoff_first", "Take off before setting sail.", "Despega antes de zarpar."));
            list.Add(E("log.no_current", "No active current to {0}.", "No hay corriente activa hacia {0}."));
            list.Add(E("log.no_wind_route", "No wind current flows in that direction.", "No hay corriente de viento en esa dirección."));
            list.Add(E("log.not_landed", "The airship is not on the ground.", "El dirigible no está en tierra."));
            list.Add(E("log.loot_unavailable", "There is nothing to loot here right now.", "Ahora mismo no hay nada que saquear aquí."));
            list.Add(E("log.loot_start", "The looting party goes down at {0} ({1} crew).", "La partida de saqueo baja en {0} ({1} tripulantes)."));
            list.Add(E("log.loot_base", "Recovered {0} food and {1} material.", "Se recuperaron {0} de comida y {1} de material."));
            list.Add(E("log.loot_lost", "The looting party is lost. The salvage from {0} is abandoned.", "La partida de saqueo se ha perdido. El botín de {0} queda abandonado."));
            list.Add(E("log.node_depleted", "{0} is picked clean.", "A {0} no le queda nada."));
            list.Add(E("log.node_replenished", "New salvage has appeared at {0}.", "Ha aparecido nuevo botín en {0}."));
            list.Add(E("log.landed_danger", "Danger while the ship is on the ground!", "¡Peligro con la nave en tierra!"));
            list.Add(E("log.event", "Event: {0}.", "Evento: {0}."));
            list.Add(E("log.event_result", "{0}", "{0}"));
            list.Add(E("log.event_pending", "Resolve the current event first.", "Resuelve el evento actual primero."));
            list.Add(E("log.event_no_bed", "There is no free bunk for a new survivor.", "No hay litera libre para un nuevo superviviente."));
            list.Add(E("log.friends", "{0} and {1} are becoming friends.", "{0} y {1} se están haciendo amigos."));
            list.Add(E("log.rivals", "{0} and {1} are at each other's throats.", "{0} y {1} están a la greña."));
            list.Add(E("log.relations.love", "{0} and {1} have fallen deeply in love!", "¡{0} y {1} se han enamorado!"));
            list.Add(E("log.relations.friends", "{0} and {1} have forged a true friendship.", "{0} y {1} se han hecho amigos."));
            list.Add(E("log.relations.rivals", "{0} and {1} have become bitter rivals.", "{0} y {1} se han vuelto rivales."));
            list.Add(E("log.relations.enemies", "{0} and {1} are now sworn enemies!", "¡{0} y {1} ahora son enemigos acérrimos!"));
            list.Add(E("log.relations.neutral", "{0} and {1} are now on neutral terms.", "La relación entre {0} y {1} es ahora neutral."));
            list.Add(E("log.welcome", "The airship takes off. Manage the crew and keep the hull intact.", "El dirigible despega. Gestiona a la tripulación y mantén el casco entero."));
            list.Add(E("log.hint", "Click a crew token and then a room, or drag the token. Open MAP & WINDS to sail and loot. Use HOW TO PLAY for the full briefing.", "Clica un tripulante y luego una sala, o arrastra su ficha. Abre MAPA Y VIENTOS para navegar y saquear. Usa CÓMO JUGAR para la guía completa."));
            list.Add(E("log.select_first", "Select a crew member in the roster first.", "Selecciona primero un tripulante en la barra inferior."));
            list.Add(E("log.no_selection", "No crew member selected.", "No hay tripulante seleccionado."));
            list.Add(E("log.select_alive", "Select a living crew member.", "Selecciona un tripulante vivo."));
            list.Add(E("log.empty_slot_to_build", "That slot is empty. Build a room first.", "Ese hueco está vacío. Construye una sala primero."));
            list.Add(E("log.already_in", "{0} is already in {1}.", "{0} ya está en {1}."));
            list.Add(E("log.room_full", "{0} is full.", "{0} está lleno."));
            list.Add(E("log.move", "{0} moves from {1} to {2}.", "{0} pasa de {1} a {2}."));
            list.Add(E("log.assign", "{0} assigned to {1}.", "{0} asignado a {1}."));
            list.Add(E("log.unassign", "{0} returns to the deck.", "{0} vuelve a cubierta."));
            list.Add(E("log.already_deck", "{0} is already on deck.", "{0} ya está en cubierta."));
            list.Add(E("log.no_beds", "No free beds. Build another Bunks room.", "No hay camas libres. Construye otra Camarotes."));
            list.Add(E("log.build_invalid", "Invalid slot.", "Hueco inválido."));
            list.Add(E("log.build_occupied", "That slot is already occupied.", "Ese hueco ya está ocupado."));
            list.Add(E("log.build_not_buildable", "That room cannot be built.", "Esa sala no se puede construir."));
            list.Add(E("log.build_unique", "Only one room of that type is allowed.", "Solo puede haber una sala de ese tipo."));
            list.Add(E("log.build_no_material", "Not enough material: need {0}, have {1}.", "Falta material: necesitas {0} y tienes {1}."));
            list.Add(E("log.build", "Built {0} for {1} material.", "Construida {0} por {1} material."));
            list.Add(E("log.repair_max", "The hull is already at maximum.", "El casco ya está al máximo."));
            list.Add(E("log.no_material", "Not enough material: need {0}, have {1}.", "Falta material: necesitas {0} y tienes {1}."));
            list.Add(E("log.repair", "Emergency repair: +{0} integrity for {1} material.", "Reparación de emergencia: +{0} integridad por {1} material."));
            list.Add(E("log.recruit_full", "No free beds ({0}/{1}). Build another Bunks room.", "No hay camas libres ({0}/{1}). Construye otra Camarotes."));
            list.Add(E("log.recruit_none", "No more survivors available in the prototype.", "No quedan supervivientes disponibles en el prototipo."));
            list.Add(E("log.recruit", "{0} has joined the crew.", "{0} se ha unido a la tripulación."));
            list.Add(E("log.turn", "— Turn {0} —", "— Turno {0} —"));
            list.Add(E("log.new_day", "— Day {0} Dawns —", "— Amanece el Día {0} —"));
            list.Add(E("log.wind_shift_imminent", "Notice: Atmospheric pressure fluctuates. Wind shift imminent!", "Aviso: La presión atmosférica fluctúa. ¡Giro de vientos inminente!"));
            list.Add(E("log.kitchen", "Kitchen: +{0} food.", "Cocina: +{0} comida."));
            list.Add(E("log.rations", "Rations distributed: {0}. Food left: {1}.", "Raciones repartidas: {0}. Comida restante: {1}."));
            list.Add(E("log.no_food", "No food for {0} crew member(s). Hunger rises.", "Sin comida para {0} tripulante(s). El hambre aprieta."));
            list.Add(E("log.workshop", "Workshop: +{0} integrity.", "Taller: +{0} integridad."));
            list.Add(E("log.wear", "Hull wear: -{0}{1}.", "Desgaste del casco: -{0}{1}."));
            list.Add(E("log.wear_pilot", " (pilot at the helm)", " (piloto en el timón)"));
            list.Add(E("log.stable", "The hull is holding steady.", "El casco se mantiene estable."));
            list.Add(E("log.dead", "{0} has died.", "{0} ha muerto."));
            list.Add(E("log.starving", "{0} is starving.", "{0} se muere de hambre."));
            list.Add(E("log.exhausted", "{0} is exhausted.", "{0} está agotado."));
            list.Add(E("log.game_over", "The run is over. Restart to try again.", "La partida ha terminado. Reinicia para volver a intentarlo."));
            list.Add(E("log.debug_food", "Debug: food {0} (total {1}).", "Debug: comida {0} (total {1})."));
            list.Add(E("log.debug_material", "Debug: material {0} (total {1}).", "Debug: material {0} (total {1})."));
            list.Add(E("log.debug_damage", "Debug: hull damaged {0} (integrity {1}).", "Debug: casco dañado {0} (integridad {1})."));
            list.Add(E("log.debug_repair", "Debug: hull repaired {0} (integrity {1}).", "Debug: casco reparado {0} (integridad {1})."));
            list.Add(E("log.debug_heal", "Debug: crew healed and needs restored.", "Debug: tripulación curada y necesidades restauradas."));
            list.Add(E("log.debug_kill", "Debug: {0} removed.", "Debug: {0} eliminado."));
            list.Add(E("log.debug_defeat", "Debug: run ended by force.", "Debug: fin forzado de la partida."));
            list.Add(E("log.new_run", "New run. The airship takes off again.", "Nueva partida. El dirigible vuelve a despegar."));
            list.Add(E("log.new_run_hint", "Click a crew token and then a room.", "Clica un tripulante y luego una sala."));

            // --- EXPEDICIONES Y VIENTOS DINÁMICOS ---
            list.Add(E("assignment.expedition", "EXPEDITION ({0} turns)", "EXPEDICIÓN ({0} turnos)"));
            list.Add(E("log.loot_dispatched", "Party sent to {0} ({1} crew, returns in {2} turns).", "Partida enviada a {0} ({1} tripulantes, regreso en {2} turnos)."));
            list.Add(E("log.expedition_progress", "The party is still scavenging {0} ({1} turns left).", "La expedición continúa explorando {0} ({1} turnos restantes)."));
            list.Add(E("log.expedition_returned", "The scavenging party has returned safely from {0}!", "¡La partida de saqueo ha regresado con vida de {0}!"));
            list.Add(E("log.cannot_leave_expedition", "Cannot set sail while a party is on the ground.", "No puedes zarpar mientras tengas una expedición en tierra."));
            list.Add(E("log.cannot_takeoff_expedition", "Cannot take off: party is still scavenging ({0} turns left).", "No puedes despegar con una expedición en tierra ({0} turnos restantes)."));
            list.Add(E("log.wind_shift", "WIND SHIFT! Currents have changed: {0}.", "¡CAMBIO DE VIENTO! Las corrientes han cambiado: {0}."));
            list.Add(E("log.wind_favorable", "tailwind", "viento a favor"));
            list.Add(E("log.wind_unfavorable", "crosswind", "viento cruzado"));
            list.Add(E("log.travel_start_detail", "Heading to {0} ({1} turns, {2}).", "Rumbo a {0} ({1} turnos, {2})."));
            list.Add(E("ui.wind_shift.title", "WIND SHIFT", "CAMBIO DE VIENTO"));
            list.Add(E("ui.wind_shift.eyebrow", "ATMOSPHERIC SHIFT", "EVENTO CLIMÁTICO"));
            list.Add(E("ui.wind_shift.close", "CONTINUE FLIGHT", "CONTINUAR VUELO"));

            // --- BIOMAS ---
            list.Add(E("biome.hub.name", "Central Town", "Pueblo Central"));
            list.Add(E("biome.hub.desc", "Safe crew shelter. No salvage left, ideal for anchoring.", "El refugio seguro de la tripulación. Sin botín restante, ideal para fondear."));
            list.Add(E("biome.forest.name", "Forest", "Bosque"));
            list.Add(E("biome.forest.desc", "Resilient timber trees and small game. Balanced basic resources.", "Árboles de madera resistente y fauna menor. Recursos básicos equilibrados."));
            list.Add(E("biome.dense_forest.name", "Dense Forest", "Bosque Denso"));
            list.Add(E("biome.dense_forest.desc", "Wild vegetation and thick fog. Abundant forage, higher danger.", "Vegetación salvaje y densa niebla. Abundante alimento silvestre pero riesgo elevado."));
            list.Add(E("biome.ruined_city.name", "Ruined City", "Ciudad Abandonada"));
            list.Add(E("biome.ruined_city.desc", "Crumbling skyscrapers and collapsed highways. Rich in scrap and materials.", "Rascacielos derruidos y autopistas colapsadas. El mayor yacimiento de materiales y chatarra."));
            list.Add(E("biome.small_town.name", "Small Town", "Pueblo Pequeño"));
            list.Add(E("biome.small_town.desc", "Low houses buried in dust. May hold provisions and survivors.", "Casas bajas enterradas en polvo. Puede haber provisiones y supervivientes."));
            list.Add(E("biome.nomad_settlement.name", "Nomad Settlement", "Asentamiento Nómada"));
            list.Add(E("biome.nomad_settlement.desc", "Makeshift tents and convoys. Great place for bartering and recruitment.", "Tiendas y convoyes improvisados. Gran lugar para trueques y reclutamiento."));
            list.Add(E("biome.desert.name", "Desert", "Desierto"));
            list.Add(E("biome.desert.desc", "Endless scorched dunes whipped by sandstorms. Fallen airship wreckage.", "Dunas eternas azotadas por tormentas de arena. Restos de naves caídas."));
            list.Add(E("biome.ocean.name", "Ocean", "Océano"));
            list.Add(E("biome.ocean.desc", "Deep inhospitable waters. Fast currents but no land salvage.", "Aguas profundas e inhóspitas. Corrientes de viento muy rápidas pero sin botín terrestre."));
            list.Add(E("biome.farm.name", "Farm", "Granja"));
            list.Add(E("biome.farm.desc", "Old silos and dry fields still holding grain and seeds.", "Antiguos silos y campos secos que aún conservan semillas y grano conservado."));
            list.Add(E("biome.theme_park.name", "Theme Park", "Parque de Atracciones"));
            list.Add(E("biome.theme_park.desc", "Rusted rides and collapsed Ferris wheels. Surreal mood stirring nostalgia.", "Atracciones oxidadas y norias colapsadas. Un lugar surrealista que despierta nostalgia."));
            list.Add(E("biome.church.name", "Abandoned Church", "Iglesia Abandonada"));
            list.Add(E("biome.church.desc", "Ruined sanctuary with broken stained glass. Solemn atmosphere that eases trauma.", "Templo en ruinas con vidrieras rotas. Atmósfera solemne que disipa el trauma."));

            // --- NODOS DEL MAPA ---
            list.Add(E("map.node.pueblo_central.name", "Central Town", "Pueblo Central"));
            list.Add(E("map.node.pueblo_central.desc", "Starting point of the airship. No salvage left.", "Punto de partida de la nave. Sin botín."));
            list.Add(E("map.node.granja_norte.name", "Valley Farms", "Granjas del Valle"));
            list.Add(E("map.node.granja_norte.desc", "Old grain silos beneath the northern winds.", "Antiguos silos de grano bajo el viento norte."));
            list.Add(E("map.node.ciudad_alta.name", "High Metropolis", "Metrópolis Alta"));
            list.Add(E("map.node.ciudad_alta.desc", "Cloud-shrouded skyscrapers packed with structural steel.", "Rascacielos cubiertos de nubes repletos de acero."));
            list.Add(E("map.node.iglesia_cumbres.name", "Peak Chapel", "Capilla de las Alturas"));
            list.Add(E("map.node.iglesia_cumbres.desc", "Solitary monastery nestled among the rocky crags.", "Monasterio solitario entre las rocas."));
            list.Add(E("map.node.desierto_sur.name", "Red Dunes", "Dunas Rojas"));
            list.Add(E("map.node.desierto_sur.desc", "Seas of scorched sand whipped by dry squalls.", "Mares de arena calcinada."));
            list.Add(E("map.node.oceano_vacio.name", "Silent Gulf", "Golfo Silencioso"));
            list.Add(E("map.node.oceano_vacio.desc", "Dark waters churned by tempestuous air currents.", "Aguas oscuras con corrientes tempestuosas."));
            list.Add(E("map.node.parque_olvidado.name", "Forgotten Park", "Parque del Olvido"));
            list.Add(E("map.node.parque_olvidado.desc", "Abandoned Ferris wheel and bleached carousels.", "Noria abandonada y carruseles descoloridos."));
            list.Add(E("map.node.bosque_alto_o.name", "Pine Forest", "Bosque de Pinos"));
            list.Add(E("map.node.bosque_alto_o.desc", "Cold pinewoods lashed by prevailing winds.", "Pinares fríos azotados por el viento."));
            list.Add(E("map.node.asentamiento_o.name", "Free Camp", "Campamento Libre"));
            list.Add(E("map.node.asentamiento_o.desc", "Traders and nomads of the western plains.", "Comerciantes y nómadas del oeste."));
            list.Add(E("map.node.bosque_denso_o.name", "Umbral Jungle", "Selva Umbría"));
            list.Add(E("map.node.bosque_denso_o.desc", "Dense undergrowth bursting with wild berries and game.", "Espesura densa llena de bayas y caza."));
            list.Add(E("map.node.ciudad_baja_o.name", "West Industrial District", "Distrito Industrial Oeste"));
            list.Add(E("map.node.ciudad_baja_o.desc", "Abandoned metal foundries and rusting factories.", "Fundiciones de metal abandonadas."));
            list.Add(E("map.node.pueblo_viejo_o.name", "Ford Village", "Poblado del Vado"));
            list.Add(E("map.node.pueblo_viejo_o.desc", "Rural village with sturdy stone homesteads.", "Aldea rural con casas de piedra."));
            list.Add(E("map.node.desierto_borde_o.name", "Cracked Lands", "Tierras Agrietadas"));
            list.Add(E("map.node.desierto_borde_o.desc", "Barren earth strewn with sun-bleached bones and scrap.", "Tierra yerma salpicada de huesos y chatarra."));
            list.Add(E("map.node.granja_este.name", "Golden Fields", "Campos Dorados"));
            list.Add(E("map.node.granja_este.desc", "Dry orchards preserving resilient edible roots.", "Huertos secos con raíces comestibles."));
            list.Add(E("map.node.pueblo_este.name", "Cliffside Village", "Aldea del Risco"));
            list.Add(E("map.node.pueblo_este.desc", "A peaceful community of friendly survivors.", "Comunidad de supervivientes amistosos."));
            list.Add(E("map.node.bosque_este.name", "Misty Grove", "Arboleda Brumosa"));
            list.Add(E("map.node.bosque_este.desc", "Thick woodland crisscrossed by ancient trails.", "Bosque espeso con senderos marcados."));
            list.Add(E("map.node.asentamiento_este.name", "Eastern Caravan", "Caravana Oriental"));
            list.Add(E("map.node.asentamiento_este.desc", "Bustling trade outpost dealing in cloth and salvaged metal.", "Puesto comercial de chatarra y telas."));
            list.Add(E("map.node.bosque_denso_este.name", "Wild Frontier", "Frontera Salvaje"));
            list.Add(E("map.node.bosque_denso_este.desc", "Impenetrable brush concealing long-lost secrets.", "Maleza impenetrable y secretos olvidados."));
            list.Add(E("map.node.playa_este.name", "Shattered Coast", "Costa Quebrada"));
            list.Add(E("map.node.playa_este.desc", "Jagged cliffs beaten by relentless sea spray and updrafts.", "Acantilados afilados batidos por la bruma marina."));
            list.Add(E("map.node.oceano_este.name", "Eastern Ocean", "Océano Este"));
            list.Add(E("map.node.oceano_este.desc", "Cliffs lined with the wreckage of lost airships.", "Acantilados con restos de barcos náufragos."));

            // --- PATRONES DE VIENTO ---
            list.Add(E("wind.pattern.north_gale.name", "Pattern I: North Gale", "Patrón I: Galerna del Norte"));
            list.Add(E("wind.pattern.north_gale.subtitle", "Ascending winds driving the ship toward northern heights and ruins.", "Vientos ascendentes que impulsan la nave hacia las alturas y ruinas norteñas."));
            list.Add(E("wind.pattern.orbital_drift.name", "Pattern II: Orbital Vortex", "Patrón II: Torbellino Orbital"));
            list.Add(E("wind.pattern.orbital_drift.subtitle", "A massive vortex sweeping the ship across lateral outposts.", "Un gran vórtice circundante que arrastra la nave a través de los puestos laterales."));
            list.Add(E("wind.pattern.south_tempest.name", "Pattern III: South Tempest", "Patrón III: Temporal del Sur"));
            list.Add(E("wind.pattern.south_tempest.subtitle", "Fierce gusts toward the open sea and southern dunes.", "Ráfagas intensas hacia el mar abierto y las dunas meridionales."));
            list.Add(E("wind.pattern.vertical_fountain.name", "Pattern IV: Symmetric Convection", "Patrón IV: Convección Simétrica"));
            list.Add(E("wind.pattern.vertical_fountain.subtitle", "Thermal front splitting currents between zenith and nadir.", "Frente térmico que bifurca las corrientes entre el cenit y el nadir de la región."));
        }
    }
}
