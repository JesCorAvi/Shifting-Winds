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
                "Ground Scavenger Raid",
                "Emboscada de Saqueadores",
                "Armed silhouettes emerge from the ruins while the mooring ropes are down, aiming makeshift rifles at the gondola!",
                "Siluetas armadas surgen entre las ruinas mientras el barco sigue amarrado en tierra y apuntan sus rifles improvisados a la barquilla.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.2f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Hold the boarding gangway by force",
                "Repeler el abordaje en la pasarela",
                TraitId.Gymrat,
                RichOutcome(
                    "{0} leads the counter-charge at the ramp, scattering the raiders and seizing their ammo pouch as materials.",
                    "{0} encabeza la defensa en la pasarela, ahuyenta a los asaltantes y confisca chatarra útil.",
                    materials: 4,
                    involvedHealth: -10f,
                    partyMorale: 3f)));

            evt.options.Add(PlainOption(
                "Buy them off with food crates",
                "Sobornarles con raciones de comida",
                RichOutcome(
                    "You toss down precious food crates. They grab the rations and vanish before any shot is fired.",
                    "Arrojas cajas de víveres por la borda; recogen la comida y se retiran sin disparar.",
                    food: -3,
                    partyMorale: -3f)));

            evt.options.Add(PlainOption(
                "Cut the lines under fire",
                "Soltar amarras bajo fuego",
                RichOutcome(
                    "Slugs punch into the wooden planking and injure a defender as you scramble to break free.",
                    "Los disparos perforan la cubierta y hieren a la tripulación mientras forcejeáis para soltar amarras.",
                    integrity: -11f,
                    partyHealth: -14f,
                    partyFaith: -5f)));

            return evt;
        }

        private static EventDefinition CreateDangerSporeSquall()
        {
            EventDefinition evt = CreateBilingual(
                "danger_spore_squall",
                "Corrosive Ash Squall",
                "Turbonada de Ceniza Corrosiva",
                "A toxic wind gusts off the wasteland, coating the hull ribs and choking anyone caught near the hatches.",
                "Un viento cargado de ceniza ácida azota desde la superficie, mordiendo los costados del casco y asfixiando las escotillas.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Caulk the vents and oil the joints",
                "Sellar compuertas y engrasar juntas",
                TraitId.Manitas,
                RichOutcome(
                    "{0} seals the lower valves before the ash bites deep into the frame, keeping damage minimal.",
                    "{0} sella las válvulas inferiores antes de que la ceniza corroa la estructura, limitando el daño.",
                    integrity: -4f,
                    materials: -1)));

            evt.options.Add(PlainOption(
                "Seal hatches with spare scrap",
                "Blindar escotillas con chatarra",
                RichOutcome(
                    "You sacrifice spare scrap plates to shield the vital seams from the acid dust.",
                    "Sacrificas planchas de chatarra para proteger las juntas vitales del polvo corrosivo.",
                    materials: -3,
                    integrity: -3f)));

            evt.options.Add(PlainOption(
                "Weather the squall exposed",
                "Aguantar el vendaval al descubierto",
                RichOutcome(
                    "Corrosive grit scours the envelope and burns everyone's lungs until the gust finally passes.",
                    "La nube ácida castiga el dirigible y quema los pulmones de la tripulación hasta que amaina.",
                    integrity: -12f,
                    partyHealth: -10f,
                    partyEnergy: -10f)));

            return evt;
        }

        private static EventDefinition CreateDangerFeralPack()
        {
            EventDefinition evt = CreateBilingual(
                "danger_feral_pack",
                "Swarm Below the Hull",
                "Enjambre Bajo la Quilla",
                "Hungry surface beasts converge beneath the gondola, gnawing at the lower rigging while the airship sits low.",
                "Bestias famélicas se congregan bajo la barquilla y desgarran los aparejos inferiores aprovechando la poca altura.",
                BiomeCategory.CentralHub,
                requireSpecificBiome: false,
                weight: 1.0f);
            evt.category = EventCategory.Danger;
            evt.cooldownTurns = 2;

            evt.options.Add(TraitGatedOption(
                "Drive them off with harpoon flares",
                "Ahuyentarlas con bengalas de arpón",
                TraitId.Naturalista,
                RichOutcome(
                    "{0} reads the pack's panic trigger and scatters them cleanly, even dragging one carcass aboard.",
                    "{0} aprovecha el comportamiento de la manada para dispersarla y subir una presa abatida a cubierta.",
                    food: 2,
                    partyEnergy: -6f)));

            evt.options.Add(PlainOption(
                "Drop bait to distract the pack",
                "Lanzar cebo para distraerlas",
                RichOutcome(
                    "Rations hit the dirt and buy just enough breathing room to retract the lower tackle.",
                    "Las raciones caen al suelo y compran segundos suficientes para recoger los cabos.",
                    food: -2)));

            evt.options.Add(PlainOption(
                "Fight them off with tools",
                "Hacerlas retroceder a golpes",
                RichOutcome(
                    "Teeth and claws tear through sleeves and lower cables before the beasts scatter into the haze.",
                    "Garras y fauces desgarran cabos y extremidades antes de que las bestias huyan entre la bruma.",
                    integrity: -8f,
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
