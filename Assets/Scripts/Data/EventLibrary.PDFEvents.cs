using System.Collections.Generic;

namespace ShiftingWinds
{
    /// <summary>
    /// Definiciones por defecto de los 11 eventos narrativos de bioma y búnker.
    /// </summary>
    public static partial class EventLibrary
    {
        private static void AddPdfBiomeAndBunkerEvents(List<EventDefinition> list)
        {
            list.Add(CreateForestGiantMushroom());
            list.Add(CreateRuinedCityWindBeams());
            list.Add(CreateSmallTownChildren());
            list.Add(CreateNomadSettlementCaravan());
            list.Add(CreateDesertMirageOasis());
            list.Add(CreateOceanCalmShore());
            list.Add(CreateFarmUnitedFamily());
            list.Add(CreateDenseForestCanopy());
            list.Add(CreateThemeParkRustedRides());
            list.Add(CreateAbandonedChurchCross());
            list.Add(CreateBunkerBuriedHatch());
        }

        private static EventDefinition CreateForestGiantMushroom()
        {
            EventDefinition evt = CreateBilingual(
                "forest_giant_mushroom",
                "Giant Forest Mushroom",
                "La Seta Gigante del Bosque",
                "The scouts push into the woods and spot a mushroom far larger than anything natural.",
                "Los exploradores se adentran en el bosque y ven una seta algo más grande de lo normal.",
                BiomeCategory.Forest);

            evt.options.Add(TraitGatedOption(
                "Harvest without cutting the root",
                "Coger la seta dejando el micelio intacto",
                TraitId.Naturalista,
                RichOutcome(
                    "{0} harvests the cap cleanly without severing the mycelium so it will grow back later. Not poisonous at all.",
                    "{0} coge la seta sin cortarla completamente para que, si vuelves al lugar, haya crecido de nuevo. La seta no es venenosa.",
                    food: 4,
                    replenishCurrentNodeLoot: true)));

            evt.options.Add(TraitGatedOption(
                "Inspect the surrounding insects",
                "Analizar los insectos que la rodean",
                TraitId.Biologo,
                RichOutcome(
                    "Judging by the insects around the cap, {0} confirms it is safe to eat and packs the whole mushroom aboard.",
                    "A juzgar por los insectos que rodean la seta, {0} confirma que no es venenosa y la recoge para el barco.",
                    food: 5,
                    partyFaith: 6f)));

            evt.options.Add(PlainOption(
                "Take the mushroom",
                "Coger la seta",
                RichOutcome(
                    "You haul the giant mushroom back to the galley — miraculously it turns out hearty and harmless.",
                    "Llevas la seta al barco esperando que no cause ningún efecto secundario, y resulta ser un manjar seguro.",
                    food: 4),
                hasSuccessChance: true,
                successChancePercent: 65,
                failureOutcome: RichOutcome(
                    "You bring the mushroom aboard hoping for the best... by midnight everyone regrets dinner.",
                    "Llevas la seta al barco esperando que no cause ningún efecto secundario... pero os deja el estómago destrozado.",
                    food: 1,
                    partyHealth: -10f,
                    partyEnergy: -12f)));

            evt.options.Add(PlainOption(
                "Leave the mushroom behind",
                "No coger la seta",
                RichOutcome(
                    "You leave it in the moss; better an empty belly than a long night of agony.",
                    "No te llevas la seta al barco; prefieres pasar hambre que sufrir una noche horrible.",
                    partyMorale: 2f)));

            return evt;
        }

        private static EventDefinition CreateRuinedCityWindBeams()
        {
            EventDefinition evt = CreateBilingual(
                "ruined_city_wind_beams",
                "Hollow Ruined City",
                "Ciudad Abandonada",
                "The wind whistles through empty doorframes and shattered windows. Almost nothing stands intact, making the ruins quick to sweep.",
                "El viento resuena a través de lo que antes eran puertas y ventanas; no queda ninguna en pie, así que tardaréis menos en registrar el sitio.",
                BiomeCategory.RuinedCity);

            evt.options.Add(TraitGatedOption(
                "Heave the fallen storeroom beam",
                "Levantar la viga del almacén",
                TraitId.Gymrat,
                RichOutcome(
                    "{0} lifts a heavy girder blocking a storeroom. Alongside rotting corpses lie intact cans of food and useful scrap.",
                    "{0} levanta la viga que bloqueaba un almacén; entre varios cuerpos pudriéndose aún quedan latas de comida y chatarra útil.",
                    food: 5,
                    materials: 3)));

            evt.options.Add(TraitGatedOption(
                "Indulge in the grim leftovers",
                "Aprovechar los restos humanos",
                TraitId.Canibal,
                RichOutcome(
                    "To {0}, this shattered block looks like an open buffet. They sate their hunger completely in silence.",
                    "Esto parece un bufé libre para {0} entre los restos caídos. Sacia toda su hambre de inmediato.",
                    involvedHunger: 100f,
                    involvedFaith: -6f,
                    involvedTrauma: 4f)));

            evt.options.Add(PlainOption(
                "Explore the ruined streets",
                "Explorar la ciudad",
                RichOutcome(
                    "You find nothing useful among the rubble, and the sight of so many corpses shakes your faith.",
                    "Exploras la ciudad sin encontrar nada útil, y ver tantos cadáveres te baja la fe.",
                    partyFaith: -8f,
                    partyMorale: -3f)));

            evt.options.Add(PlainOption(
                "Bury the dead",
                "Enterrar los cuerpos",
                RichOutcome(
                    "You spend time burying the bodies you find. A quiet sense of purpose restores the explorers' faith.",
                    "Entierras los cuerpos que encuentras. El gesto devuelve algo de fe a tus exploradores.",
                    partyFaith: 10f,
                    partyEnergy: -6f)));

            return evt;
        }

        private static EventDefinition CreateSmallTownChildren()
        {
            EventDefinition evt = CreateBilingual(
                "small_town_children",
                "Laughter in a Small Town",
                "Pueblo Pequeño",
                "Stepping off the airship, you hear something long forgotten: children laughing and playing in the square of a rebuilt little town.",
                "Al bajar de la nave oyes algo olvidado hace tiempo: risas de niños que juegan alegremente en el centro de un pueblecito reconstruido.",
                BiomeCategory.SmallTown);

            evt.options.Add(TraitGatedOption(
                "Share sky tales in the square",
                "Contar historias en la plaza",
                TraitId.Filosofo,
                RichOutcome(
                    "{0} speaks of the old world and life among the clouds. Moved by hope, a townsfolk joins the crew!",
                    "{0} comparte recuerdos del viejo mundo y aventuras en los cielos; crece la esperanza y una persona se une a la tripulación.",
                    partyFaith: 10f,
                    recruit: true),
                requiresFreeBed: true));

            evt.options.Add(TraitGatedOption(
                "Chase the children into a game",
                "Correr a jugar con los niños",
                TraitId.Perezoso,
                RichOutcome(
                    "{0} chases frightened kids thinking it's tag straight onto a porch — a terrified parent fires a shotgun point-blank!",
                    "{0} corre tras los niños pensando que juegan al pilla-pilla hasta la puerta de una casa; el padre sale escopeta en mano y dispara en el acto.",
                    partyTrauma: 12f,
                    killInvolved: true)));

            evt.options.Add(PlainOption(
                "Sneak over to steal crops",
                "Acercarse en sigilo a robar comida",
                RichOutcome(
                    "You snatch fresh vegetables from a garden before angry locals notice and drive you out in a hail of stones.",
                    "Consigues robar algunas verduras de una cosecha reciente, pero se dan cuenta y te echan a pedradas.",
                    food: 4,
                    partyHealth: -14f)));

            evt.options.Add(PlainOption(
                "Call out for the town leader",
                "Preguntar por el líder del pueblo",
                RichOutcome(
                    "The leader listens to your plight. Though food is scarce, they gladly spare a crate of materials.",
                    "El líder sale y comprende vuestra situación; aunque no les sobra nada, te entrega una caja con materiales.",
                    materials: 6,
                    partyMorale: 3f)));

            return evt;
        }

        private static EventDefinition CreateNomadSettlementCaravan()
        {
            EventDefinition evt = CreateBilingual(
                "nomad_settlement_caravan",
                "The Nomad Caravan",
                "Asentamiento Nómada",
                "A vast cloud of dust rolls across the plain — camel-drawn wagons carrying an entire nomadic caravan.",
                "Visualizas una gran nube de polvo que se acerca: unos carromatos tirados por camellos que llevan a cuestas toda una vida nómada.",
                BiomeCategory.NomadSettlement);

            evt.options.Add(TraitGatedOption(
                "Demand they halt before you",
                "Imponerse frente a la nube de polvo",
                TraitId.Autoritario,
                RichOutcome(
                    "{0} stands rigid expecting them to bow to command presence. The riders laugh and roll right past.",
                    "{0} se planta esperando que frenen ante su porte autoritario; pasan de largo riéndose de su cara de asombro.",
                    partyFaith: -8f,
                    involvedMorale: -8f)));

            evt.options.Add(TraitGatedOption(
                "Meet the passing nomads openly",
                "Salir al paso de la caravana",
                TraitId.Discapacitado,
                RichOutcome(
                    "Struck by seeing {0} travel despite every hardship, the nomads stop to talk, give wise counsel, and share supplies.",
                    "A los nómadas les sorprende encontrar a {0}; se detienen a charlar, os aconsejan sobre tierras lejanas y comparten recursos.",
                    food: 3,
                    materials: 3,
                    partyFaith: 10f)));

            evt.options.Add(PlainOption(
                "Stand waiting with arms open",
                "Quedarse con los brazos extendidos",
                RichOutcome(
                    "The wagons rush right past, though a smiling traveler leans out and lands a crisp high-five in passing.",
                    "Pasan de largo y de uno de los carruajes asoma una mano que te choca la palma. Al menos os arranca una sonrisa.",
                    partyMorale: 5f,
                    partyFaith: 2f)));

            evt.options.Add(PlainOption(
                "Sing and dance Judas loudly",
                "Cantar y bailar Judas a pleno pulmón",
                RichOutcome(
                    "Your full choreography wins over the caravan — they clap along and pay in scrap for autographs!",
                    "Te sabes la coreografía entera de Judas; los nómadas te hacen coro y te pagan los autógrafos con materiales.",
                    materials: 5,
                    partyEnergy: -5f,
                    partyFaith: 8f)));

            return evt;
        }

        private static EventDefinition CreateDesertMirageOasis()
        {
            EventDefinition evt = CreateBilingual(
                "desert_mirage_oasis",
                "Mirage in the Desert",
                "Desierto",
                "An endless desert burns beneath the sun. Windblown sand stings your eyes as an oasis shimmers on the horizon.",
                "Un vasto desierto se alza ante tu mirada; la arena se mete en los ojos mientras divisas lo que parece un oasis en la distancia.",
                BiomeCategory.Desert);

            evt.options.Add(TraitGatedOption(
                "Reflect on the ship as your oasis",
                "Reflexionar sobre vuestro oasis celeste",
                TraitId.Creyente,
                RichOutcome(
                    "{0} realizes your airship is already a living oasis above the ashes, lifting everyone's hope for paradise.",
                    "{0} comprende que el barco es vuestro pequeño oasis sobre las cenizas del mundo y reaviva la esperanza.",
                    partyMorale: 4f,
                    partyFaith: 12f)));

            evt.options.Add(TraitGatedOption(
                "Dismiss the optical illusion",
                "Descartarlo como otro espejismo",
                TraitId.Inmaduro,
                RichOutcome(
                    "{0} shrugs it off like that saucer in the clouds yesterday and heads straight back without touching anything.",
                    "{0} decide que es solo una ilusión, como el platillo que juró ver el otro día, y regresa sin que pase nada.")));

            evt.options.Add(PlainOption(
                "Turn back after ten paces",
                "Darse la vuelta a los diez pasos",
                RichOutcome(
                    "Too far to walk — you turn back and your boot strikes a half-buried case holding canned rations and a medkit!",
                    "Tras diez tristes pasos sabes que está demasiado lejos; al volverte pisas un maletín con latas y un botiquín.",
                    food: 3,
                    partyHealth: 12f)));

            evt.options.Add(PlainOption(
                "March toward the oasis",
                "Caminar hacia el oasis",
                RichOutcome(
                    "Unprepared for the blistering heat, you suffer sunburns reaching the palms, though you gather fresh dates.",
                    "El sol abrasador te provoca quemaduras al cruzar la arena, aunque logras traer algo de comida de las palmeras.",
                    food: 5,
                    partyHealth: -18f)));

            return evt;
        }

        private static EventDefinition CreateOceanCalmShore()
        {
            EventDefinition evt = CreateBilingual(
                "ocean_calm_shore",
                "Tranquil Ocean Horizon",
                "Océano",
                "The ocean lies impossibly calm, almost paradisiacal; soft waves tap against rocks while fish splash in the sun.",
                "El océano está sumamente tranquilo, casi paradisíaco; las olas golpean suave las rocas y algún pez chapotea bajo el sol.",
                BiomeCategory.Ocean);

            evt.options.Add(TraitGatedOption(
                "Strip bare and bask in freedom",
                "Desnudarse y disfrutar del sol",
                TraitId.Nudista,
                RichOutcome(
                    "Finally free from watchful eyes, {0} sunbathes naked far too long — returning lobster-red yet deeply uplifted.",
                    "Sin nadie que le juzgue, {0} disfruta desnudo demasiado rato bajo el sol; vuelve quemado entero, pero valió la pena.",
                    involvedHealth: -16f,
                    involvedFaith: 14f)));

            evt.options.Add(TraitGatedOption(
                "Unwind in peaceful solitude",
                "Disfrutar de la soledad frente al mar",
                TraitId.Introvertido,
                RichOutcome(
                    "With precious space away from deck chatter, {0} finds calm listening to the quiet tide.",
                    "Por fin con espacio personal sin preguntas ni agobios, {0} encuentra paz y fuerzas frente al mar en calma.",
                    involvedMorale: 6f,
                    involvedHealth: 10f,
                    involvedFaith: 10f)));

            evt.options.Add(PlainOption(
                "Improvise bait and fish",
                "Improvisar un cebo y pescar",
                RichOutcome(
                    "Using stray shipboard insects as makeshift bait, you haul in a healthy catch for the galley.",
                    "Aprovechas algunos insectos del barco como cebo improvisado y logras pescar varias piezas.",
                    food: 5)));

            evt.options.Add(PlainOption(
                "Go for a swim",
                "Darse un chapuzón y entrenar",
                RichOutcome(
                    "In the biggest swimming pool on Earth, you swim hard to clear your mind and build real strength.",
                    "Nadas en la piscina más grande del mundo para desahogarte y ganar algo de fuerza haciendo ejercicio.",
                    partyMorale: 4f,
                    partyEnergy: -8f,
                    partyStrength: 1)));

            return evt;
        }

        private static EventDefinition CreateFarmUnitedFamily()
        {
            EventDefinition evt = CreateBilingual(
                "farm_united_family",
                "The Storybook Red Farm",
                "Granja",
                "Freshly painted red with neat gardens and cows, a cozy farm outside a village looks pulled straight from a fairytale.",
                "Una pequeña granja con huertos y vacas llama vuestra atención; está recién pintada de rojo y parece sacada de un cuento.",
                BiomeCategory.Farm);

            evt.options.Add(TraitGatedOption(
                "Observe the family over coffee",
                "Aceptar el café y observar",
                TraitId.Madurito,
                RichOutcome(
                    "Multiple generations and zero outsiders... {0} pieces the truth together, makes an excuse, and leaves disgusted.",
                    "Al ver tantas generaciones sin nadie fuera de la familia, {0} ata cabos, inventa una excusa y sale asqueado.",
                    involvedMorale: -6f,
                    involvedFaith: -10f)));

            evt.options.Add(TraitGatedOption(
                "Join them as kin",
                "Compartir mesa con naturalidad",
                TraitId.Endogamo,
                RichOutcome(
                    "A tightly bound family with no outsiders — just like {0}'s own. Feeling right at home, you leave with generous food.",
                    "Una familia muy unida y sin extraños; {0} está en su salsa, no los juzga y regresa con provisiones.",
                    food: 4,
                    involvedFaith: 12f)));

            evt.options.Add(PlainOption(
                "Politely ask for leftovers",
                "Pedir algo de comida que les sobre",
                RichOutcome(
                    "Overjoyed to have company, the family fires up a barbecue and packs up all the leftovers for your voyage.",
                    "La familia, encantada con la visita, hace una barbacoa y deja que os llevéis todas las sobras.",
                    food: 6,
                    partyMorale: 5f)));

            evt.options.Add(PlainOption(
                "Demand they surrender all food",
                "Exigir toda su comida",
                RichOutcome(
                    "There are far more cousins than you counted — they thrash the party soundly and toss you past the fence.",
                    "Al exigirles toda la comida descubres que son demasiados y os propinan la paliza de vuestra vida.",
                    partyHealth: -28f,
                    partyTrauma: 6f)));

            return evt;
        }

        private static EventDefinition CreateDenseForestCanopy()
        {
            EventDefinition evt = CreateBilingual(
                "dense_forest_canopy",
                "The Pitch-Black Canopy",
                "Bosque Denso",
                "Sinking through thick branches, you reach the forest floor where not a single beam of daylight breaks through.",
                "Al bajar atraviesas las copas hasta llegar al suelo; ni un solo rayo de luz consigue atravesar el denso follaje.",
                BiomeCategory.DenseForest);

            evt.options.Add(TraitGatedOption(
                "Light a small candle",
                "Encender una pequeña vela",
                TraitId.Manitas,
                RichOutcome(
                    "At {0}'s spark, unseen creatures scatter from the unfamiliar light, letting the party forage safely.",
                    "Al encender {0} la vela se oyen criaturas huir de la luz, permitiéndoos explorar sin problemas.",
                    food: 5,
                    materials: 3)));

            evt.options.Add(TraitGatedOption(
                "Slip quietly back from the dark",
                "Volver al barco desde las sombras",
                TraitId.Introvertido,
                RichOutcome(
                    "Used to quiet darkness yet sensing hidden eyes, {0} wisely retreats back up to the ship unharmed.",
                    "Acostumbrado a las sombras pero sintiendo que os observan, {0} vuelve arriba al barco sin arriesgarse.",
                    involvedMorale: 2f)));

            evt.options.Add(PlainOption(
                "Explore in near-total darkness",
                "Explorar sin apenas luz",
                RichOutcome(
                    "You can barely see your hand before a giant feline predator pounces from the dark and mauls the party!",
                    "Apenas ves a tres palmos; un gato gigante habituado a la oscuridad se abalanza sobre ti sin dar tregua.",
                    partyHealth: -35f,
                    partyTrauma: 8f)));

            evt.options.Add(PlainOption(
                "Push deep into the dark hollow",
                "Adentrarse a oscuras en el bosque",
                RichOutcome(
                    "You grope blindly into a forgotten hunter's cache and sprint back to the rope with supplies.",
                    "Avanzas a tientas hasta dar con restos de suministros y logras escapar antes de que ataquen las bestias.",
                    food: 5,
                    materials: 4,
                    partyHealth: -10f),
                hasSuccessChance: true,
                successChancePercent: 35,
                failureOutcome: RichOutcome(
                    "Fangs flash in the blackness — a nocturnal beast drags a crewmate into the undergrowth!",
                    "Un animal acostumbrado a la oscuridad se abalanza sobre ti en la penumbra y acabas muriendo al instante.",
                    partyTrauma: 14f,
                    killRandomCrew: true)));

            return evt;
        }

        private static EventDefinition CreateThemeParkRustedRides()
        {
            EventDefinition evt = CreateBilingual(
                "theme_park_rusted_rides",
                "Abandoned Amusement Park",
                "Parque de Atracciones Abandonado",
                "Through weeds and rusted iron rise frozen carousel horses, picked stalls, and a towering Ferris wheel.",
                "Entre maleza y restos oxidados encontráis un antiguo parque de atracciones con tiovivo inmóvil, puestos saqueados y una enorme noria.",
                BiomeCategory.ThemePark);

            evt.options.Add(TraitGatedOption(
                "Revive the carousel gears",
                "Arreglar y encender el tiovivo",
                TraitId.Optimista,
                RichOutcome(
                    "{0} coaxes the carousel back to life. Despite warped music and wobbling steeds, everyone shares a warm moment.",
                    "{0} consigue devolver a la vida el mecanismo del tiovivo; pese a la música distorsionada pasáis un gran rato.",
                    partyMorale: 8f,
                    partyFaith: 10f)));

            evt.options.Add(TraitGatedOption(
                "Rush onto the roller coaster",
                "Lanzarse a la montaña rusa",
                TraitId.Impulsivo,
                RichOutcome(
                    "{0} hits the controls and stops a sparking car — uncovering an abandoned backpack stuffed with canned food!",
                    "{0} pulsa los botones y una chispa frena el vagón, donde descubre una mochila olvidada llena de latas de comida.",
                    food: 6,
                    involvedHealth: -8f)));

            evt.options.Add(PlainOption(
                "Test the Ferris wheel controls",
                "Subirse a la noria",
                RichOutcome(
                    "As you force the rusted lever, a loose bolt snaps under tension and smashes straight into your face!",
                    "Al intentar accionar los mecanismos de la noria, una tuerca sale disparada y te golpea con fuerza en la cara.",
                    partyMorale: -3f,
                    partyHealth: -22f)));

            evt.options.Add(PlainOption(
                "Ignore the Ferris wheel",
                "Ignorar la noria",
                RichOutcome(
                    "Walking past the towering wheel, you spot a crate of maintenance materials waiting near the gate.",
                    "Decides ignorar la imponente noria y al salir encuentras una caja con materiales para reparar atracciones.",
                    materials: 6)));

            return evt;
        }

        private static EventDefinition CreateAbandonedChurchCross()
        {
            EventDefinition evt = CreateBilingual(
                "abandoned_church_cross",
                "The Ruined Church",
                "Iglesia Abandonada",
                "Walls and roof have collapsed in this ruined church, yet the old wooden crucifix atop the bell tower remains intact.",
                "Un edificio en ruinas sin paredes ni parte del techo, aunque el crucifijo de madera antigua en lo más alto sigue intacto.",
                BiomeCategory.AbandonedChurch);

            evt.options.Add(TraitGatedOption(
                "Salvage the finest structural stone",
                "Aprovechar la arquitectura entre ruinas",
                TraitId.Ateo,
                RichOutcome(
                    "Setting faith aside, {0} admires the old stonework and strips rich building materials from the nave.",
                    "Aunque no comparta su culto, {0} aprecia la arquitectura de los restos y rescata abundantes materiales útiles.",
                    materials: 9,
                    partyMorale: 2f)));

            evt.options.Add(TraitGatedOption(
                "Step inside to pay respects",
                "Entrar a mostrar respeto ante la cruz",
                TraitId.Creyente,
                RichOutcome(
                    "Moved by the unblemished cross standing above the ruins, {0} kneels quietly and renews everyone's faith.",
                    "Asombrado por la cruz intacta en lo alto, {0} entra a mostrar sus respetos y reaviva la fe del grupo.",
                    partyTrauma: -5f,
                    partyFaith: 14f)));

            evt.options.Add(PlainOption(
                "Search through the rubble",
                "Rebuscar entre los escombros",
                RichOutcome(
                    "Distracted by the haunting beauty of the ruins, you gather only a small handful of materials.",
                    "Te distraes con la belleza del edificio y apenas consigues recolectar unos pocos materiales.",
                    materials: 3)));

            evt.options.Add(PlainOption(
                "Walk around the churchyard",
                "Dar una vuelta alrededor de la iglesia",
                RichOutcome(
                    "Nothing remains outside — every crate and shed was stripped bare long ago.",
                    "No encuentras nada en los alrededores; parece que todo fue saqueado hace tiempo.",
                    partyEnergy: -3f)));

            return evt;
        }

        private static EventDefinition CreateBunkerBuriedHatch()
        {
            EventDefinition evt = CreateBilingual(
                "bunker_buried_hatch",
                "The Half-Buried Bunker",
                "El Búnker Semienterrado",
                "Something metallic glints in an overgrown field — a half-buried iron bunker door lined with dusty bones of people who tried to escape.",
                "Ves brillar entre la maleza una puerta de hierro semienterrada; tras abrirla encuentras cadáveres de quienes intentaron escapar por pasillos polvorientos.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 0.30f);
            evt.cooldownTurns = 6;

            evt.options.Add(TraitGatedOption(
                "Investigate the bunker laboratory",
                "Investigar el laboratorio del búnker",
                TraitId.Cientifico,
                RichOutcome(
                    "{0} opens the lab wing, recovering valuable hardware plus an untouched wall medkit.",
                    "{0} inspecciona el laboratorio del búnker, recuperando equipamiento útil y un botiquín médico intacto.",
                    materials: 6,
                    partyHealth: 12f)));

            evt.options.Add(TraitGatedOption(
                "Strike the crumbling wall in dread",
                "Golpear la pared desesperado",
                TraitId.Pesimista,
                RichOutcome(
                    "Overcome by bleak thoughts, {0} punches a weak partition — cracking it open into a hidden supply vault!",
                    "Atrapado por la desesperación, {0} golpea la pared hasta derribarla y descubre una sala secreta con víveres y materiales.",
                    food: 3,
                    materials: 5,
                    partyFaith: -6f)));

            evt.options.Add(PlainOption(
                "Follow the dusty hall to the mess",
                "Registrar el pasillo hasta el comedor",
                RichOutcome(
                    "In the old canteen you find a sealed cache of canned food and useful salvage.",
                    "En el viejo comedor encontráis una caja sellada de latas y piezas de chatarra útiles.",
                    food: 8,
                    materials: 6,
                    partyMorale: 3f),
                hasSuccessChance: true,
                successChancePercent: 60,
                failureOutcome: RichOutcome(
                    "A rusted beam gives way in the dark; the collapse takes a crewmate with it.",
                    "Un haz de vigas oxidadas cede en la oscuridad; el derrumbe se lleva a un tripulante.",
                    partyTrauma: 12f,
                    killRandomCrew: true)));

            evt.options.Add(PlainOption(
                "Leave the cold silence at once",
                "Marcharse sin investigar más",
                RichOutcome(
                    "If steel walls couldn't save them, how safe is your ship? You retreat chilled to the bone.",
                    "El frío y el silencio te incomodan: si ni protegidos por acero se salvaron, el barco tampoco parece seguro.",
                    partyMorale: -2f,
                    partyFaith: -4f)));

            return evt;
        }
    }
}
