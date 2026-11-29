using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Eventos de peligro terrestre (EventCategory.Danger) y contingencias aéreas de nave (EventCategory.Ship)
    /// para sostener la tensión real del Director Narrativo y los desembarcos en biomas peligrosos.
    /// </summary>
    public static partial class EventLibrary
    {
        private static void AddSurvivalAndDangerEvents(List<EventDefinition> list)
        {
            list.Add(CreateDangerScavengerAmbush());
            list.Add(CreateDangerSporeSquall());
            list.Add(CreateDangerFeralPack());

            list.Add(CreateShipEnvelopeTear());
            list.Add(CreateShipJetstreamShear());
            list.Add(CreateShipCisternRot());
            list.Add(CreateShipStowawayNet());
        }

        private static EventDefinition CreateDangerScavengerAmbush()
        {
            EventDefinition evt = CreateBilingual(
                "danger_scavenger_ambush",
                "Ground Scavenger Ambush",
                "Emboscada de Saqueadores",
                "Armed silhouettes emerge from ruined walls along the trail back, cutting off the expedition's path with makeshift rifles!",
                "Siluetas armadas surgen entre los muros en ruinas del sendero de regreso, cortando el paso al equipo con rifles improvisados.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.2f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Break through their flank by force",
                "Romper su flanco a la carga",
                TraitId.Gymrat,
                RichOutcome(
                    "{0} leads a fierce charge through the rubble, scattering the raiders and seizing their scrap pouch.",
                    "{0} encabeza una carga decidida entre los escombros, dispersa a los asaltantes y confisca chatarra útil.",
                    materials: 4,
                    involvedHealth: -10f,
                    partyMorale: 3f)));

            evt.options.Add(PlainOption(
                "Buy safe passage with food rations",
                "Sobornarles con raciones de comida",
                RichOutcome(
                    "You toss down precious food packs. They grab the rations and fade back into the ruins without firing.",
                    "Arrojas paquetes de víveres al suelo; recogen la comida y se retiran entre las ruinas sin disparar.",
                    food: -3,
                    partyMorale: -3f)));

            evt.options.Add(PlainOption(
                "Dash for the ropes under fire",
                "Correr hacia las cuerdas bajo fuego",
                RichOutcome(
                    "Slugs kick up dust and graze the expedition team as everyone sprints back toward the extraction lines.",
                    "Las balas levantan polvo e hieren al grupo mientras todos corren a cubierto hacia las cuerdas de regreso.",
                    partyHealth: -15f,
                    partyEnergy: -10f,
                    partyFaith: -5f)));

            return evt;
        }

        private static EventDefinition CreateDangerSporeSquall()
        {
            EventDefinition evt = CreateBilingual(
                "danger_spore_squall",
                "Corrosive Ash Squall",
                "Turbonada de Ceniza Corrosiva",
                "A toxic squall sweeps across the open ground, stinging eyes and choking the party miles from shelter.",
                "Un vendaval cargado de ceniza tóxica barre el terreno abierto, abrasando ojos y gargantas lejos de cualquier refugio.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Rig improvised filter masks",
                "Improvisar máscaras de filtro",
                TraitId.Manitas,
                RichOutcome(
                    "{0} quickly crafts dampened cloth filters with spare metal clips, keeping the party shielded from the acid dust.",
                    "{0} improvisa filtros de tela húmeda con piezas de chatarra y protege al grupo del polvo corrosivo.",
                    materials: -1,
                    partyEnergy: -5f,
                    partyMorale: 2f)));

            evt.options.Add(PlainOption(
                "Shield packs with spare scrap tarps",
                "Cubrirse con lonas y planchas de chatarra",
                RichOutcome(
                    "You sacrifice spare salvage plates to build a makeshift windbreak until the worst of the gust blows over.",
                    "Sacrificas planchas de chatarra para levantar un parapeto improvisado hasta que pasa lo peor de la racha.",
                    materials: -3,
                    partyEnergy: -7f)));

            evt.options.Add(PlainOption(
                "Push through the squall exposed",
                "Atravesar la nube tóxica a paso firme",
                RichOutcome(
                    "Corrosive grit burns lungs and skin before the team breaks clear of the choking cloud.",
                    "La ceniza ácida quema la piel y los pulmones del equipo hasta que logran dejar atrás la nube tóxica.",
                    partyHealth: -12f,
                    partyEnergy: -12f,
                    partyTrauma: 4f)));

            return evt;
        }

        private static EventDefinition CreateDangerFeralPack()
        {
            EventDefinition evt = CreateBilingual(
                "danger_feral_pack",
                "Feral Pack on the Trail",
                "Manada Salvaje en el Sendero",
                "Hungry surface beasts stalk out of the mist and surround the party on foot, blocking the route back toward the ropes.",
                "Bestias famélicas emergen de la bruma y rodean al grupo a pie, cortando el camino de vuelta hacia las cuerdas.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Scatter the pack with flare sparks",
                "Dispersarlas con bengalas de mano",
                TraitId.Naturalista,
                RichOutcome(
                    "{0} reads the alpha's panic cues, scatters the pack cleanly, and recovers edible meat for the galley.",
                    "{0} aprovecha el instinto de huida de la manada para dispersarla y recoger carne aprovechable.",
                    food: 2,
                    partyEnergy: -6f)));

            evt.options.Add(PlainOption(
                "Toss ration bait to break away",
                "Lanzar cebo para abrir paso",
                RichOutcome(
                    "Rations hit the dirt and distract the beasts long enough for the party to slip away toward the clearing.",
                    "Las raciones caen al suelo y distraen a las bestias el tiempo justo para escapar hacia el claro.",
                    food: -2)));

            evt.options.Add(PlainOption(
                "Fight them off with field tools",
                "Hacerlas retroceder con herramientas",
                RichOutcome(
                    "Teeth and claws tear through packs and sleeves before the beasts finally retreat into the haze.",
                    "Garras y fauces desgarran macutos y brazos antes de que las bestias huyan entre la bruma.",
                    partyHealth: -16f,
                    partyTrauma: 6f)));

            return evt;
        }

        private static EventDefinition CreateShipEnvelopeTear()
        {
            EventDefinition evt = CreateBilingual(
                "ship_envelope_tear",
                "Envelope Seam Fracture",
                "Rotura en la Envoltura",
                "A high-altitude gust rips open an upper lifting seam; warm gas hisses through the canvas.",
                "Una racha de altura abre una costura del globo principal; el gas asciende silbando por la lona rasgada.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.1f);
            evt.category = EventCategory.Ship;
            evt.navigationState = EventNavigationStateRequirement.Any;
            evt.minTurn = 1;
            evt.cooldownTurns = 3;

            evt.options.Add(TraitGatedOption(
                "Stitch the canvas mid-flight",
                "Recoser la lona en pleno vuelo",
                TraitId.Manitas,
                RichOutcome(
                    "{0} harnesses onto the rigging and stitches a tight patch without wasting precious reserves.",
                    "{0} se asegura al aparejo y recose el desgarrón con maestría sin desperdiciar material extra.",
                    materials: -1,
                    integrity: -2f)));

            evt.options.Add(PlainOption(
                "Bolt an emergency patch",
                "Clavar un parche de emergencia",
                RichOutcome(
                    "Heavy scrap rivets hold the seam shut before more lift bleeds away.",
                    "Los remaches de chatarra cierran la fuga antes de perder sustentación.",
                    materials: -4,
                    integrity: -3f)));

            evt.options.Add(PlainOption(
                "Vent pressure and ride it out",
                "Aliviar presión y aguantar",
                RichOutcome(
                    "The frame groans violently as buoyancy drops, rattling nerves across the deck.",
                    "La estructura cruje al perder empuje y sacude los ánimos de toda la cubierta.",
                    integrity: -14f,
                    groupMorale: -4f)));

            return evt;
        }

        private static EventDefinition CreateShipJetstreamShear()
        {
            EventDefinition evt = CreateBilingual(
                "ship_jetstream_shear",
                "Violent Wind Shear",
                "Cizalladura Violenta",
                "Crossing thermal currents slam broadside into the airship, straining every spar and bulkhead.",
                "Corrientes térmicas cruzadas golpean de través al dirigible, poniendo al límite cada cuaderna.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.1f);
            evt.category = EventCategory.Ship;
            evt.navigationState = EventNavigationStateRequirement.OnlyWhileFlying;
            evt.minTurn = 1;
            evt.cooldownTurns = 3;

            evt.options.Add(TraitGatedOption(
                "Cut across the downdraft nose-first",
                "Cortar la racha poniendo proa al viento",
                TraitId.Extrovertido,
                RichOutcome(
                    "{0} rallies deck stations in crisp cadence; the ship slices through the shear almost unscathed.",
                    "{0} coordina los puestos a voces firmes; la nave atraviesa la turbulencia casi intacta.",
                    integrity: -2f,
                    groupMorale: 2f)));

            evt.options.Add(PlainOption(
                "Brace crew and haul sails tight",
                "Asegurar tripulación y aferrar velas",
                RichOutcome(
                    "Everyone strains hard on the halyards, sparing the hull at the cost of heavy fatigue.",
                    "Todos tiran de las drizas para salvar el casco a costa de un agotamiento duro.",
                    integrity: -4f,
                    partyEnergy: -14f)));

            evt.options.Add(PlainOption(
                "Hold course and absorb the blow",
                "Mantener rumbo y encajar el golpe",
                RichOutcome(
                    "A brutal broadside slams loose gear across rooms and batters the keel.",
                    "El golpe de costado lanza equipo suelto por las salas y castiga la quilla.",
                    integrity: -13f,
                    partyHealth: -8f,
                    groupMorale: -3f)));

            return evt;
        }

        private static EventDefinition CreateShipCisternRot()
        {
            EventDefinition evt = CreateBilingual(
                "ship_cistern_rot",
                "Spoiled Larder Crates",
                "Moho en la Despensa",
                "Condensation seeped into the lower larder racks — half the top crates smell sour and damp.",
                "La condensación se ha filtrado en las cajas inferiores de la despensa; parte de los víveres hiede a humedad.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Ship;
            evt.navigationState = EventNavigationStateRequirement.Any;
            evt.minTurn = 2;
            evt.cooldownTurns = 4;

            evt.options.Add(TraitGatedOption(
                "Separate edible portions chemically",
                "Separar las raciones salvables",
                TraitId.Biologo,
                RichOutcome(
                    "{0} isolates the mold strains early and salvages nearly all dry provisions.",
                    "{0} aísla el foco de moho a tiempo y rescata casi todas las provisiones secas.",
                    food: -1,
                    partyFaith: 3f)));

            evt.options.Add(PlainOption(
                "Jetty the spoiled crates immediately",
                "Desechar las cajas dañadas de inmediato",
                RichOutcome(
                    "You dump the ruined rations overboard before spoilage spreads to the rest of the hold.",
                    "Arrojas las cajas dañadas al vacío antes de que el moho contamine el resto de la bodega.",
                    food: -4,
                    groupMorale: -2f)));

            evt.options.Add(PlainOption(
                "Boil and stretch what remains",
                "Hervir y racionar lo restante",
                RichOutcome(
                    "You keep the rations on the menu, though bitter stew leaves stomachs aching.",
                    "Mantienes las raciones en la mesa, aunque el guiso amargo pasa factura al estómago.",
                    food: -1,
                    partyHealth: -10f,
                    groupMorale: -5f)));

            return evt;
        }

        private static EventDefinition CreateShipStowawayNet()
        {
            EventDefinition evt = CreateBilingual(
                "ship_stowaway_net",
                "Loose Cargo Net",
                "Red de Carga Desprendida",
                "A heavy rigging sling snaps free beneath the hull, dangling vital salvage over the clouds.",
                "Una eslinga de carga cede bajo la quilla, dejando parte de los pertrechos colgando sobre las nubes.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Ship;
            evt.navigationState = EventNavigationStateRequirement.Any;
            evt.minTurn = 1;
            evt.cooldownTurns = 3;

            evt.options.Add(PlainOption(
                "Risk the climb to haul it back",
                "Bajar al aparejo y recuperarlo",
                RichOutcome(
                    "Bruised knuckles and frantic hauling drag every last bar of scrap back onto the deck.",
                    "A fuerza de brazos conseguís izar de nuevo toda la carga a cubierta.",
                    materials: 2,
                    partyEnergy: -10f),
                hasSuccessChance: true,
                successChancePercent: 70,
                failureOutcome: RichOutcome(
                    "The cable snaps mid-pull — swinging back hard into the deck team and losing the bundle.",
                    "El cable revienta en pleno tirón, golpea a la cuadrilla y la carga se pierde en las nubes.",
                    materials: -4,
                    partyHealth: -14f,
                    partyTrauma: 5f)));

            evt.options.Add(PlainOption(
                "Cut the sling loose for safety",
                "Cortar el cabo por seguridad",
                RichOutcome(
                    "You let the dangling crate drop into the abyss rather than risk falling crew.",
                    "Sueltas la carga al abismo antes que arriesgar a nadie colgando de la quilla.",
                    materials: -3,
                    groupMorale: -2f)));

            return evt;
        }
    }
}
