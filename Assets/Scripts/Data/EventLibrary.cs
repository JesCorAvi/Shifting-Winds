using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Los 8 eventos del prototipo. El setup los copia a Assets/Data/Events
    /// para poder editarlos desde el Inspector; si no existen, el juego usa
    /// estas definiciones en memoria para que nunca falte contenido.
    /// </summary>
    public static class EventLibrary
    {
        public static List<EventDefinition> CreateDefaults()
        {
            return new List<EventDefinition>
            {
                CreateStorm(),
                CreateCrate(),
                CreateSignal(),
                CreateFire(),
                CreateNightmares(),
                CreateFarm(),
                CreateArgument(),
                CreateStowaway(),
                CreateLootClinic(),
                CreateLootGenerator(),
                CreateLootSurvivor(),
                CreateLootCollapse(),
                CreateLootDogs(),
                CreateDangerRaiders(),
                CreateDangerStorm(),
                CreateDangerSandstorm(),
                CreateBreakup(),
                CreateHateToLove()
            };
        }

        private static EventDefinition CreateStorm()
        {
            EventDefinition evt = Create("storm", "event.storm.title", "event.storm.desc", 2, 5, 1.2f);
            evt.options.Add(Option(
                "event.storm.opt1.label",
                TraitId.Manitas,
                Outcome("event.storm.opt1.trait", integrity: -6f, involvedTrauma: 4f),
                Outcome("event.storm.opt1.default", integrity: -16f, groupMorale: -4f)));
            evt.options.Add(Option(
                "event.storm.opt2.label",
                TraitId.Naturalista,
                Outcome("event.storm.opt2.trait", integrity: -2f, groupMorale: 2f),
                Outcome("event.storm.opt2.default", integrity: -10f, groupEnergy: -6f)));
            evt.options.Add(Option(
                "event.storm.opt3.label",
                TraitId.None,
                null,
                Outcome("event.storm.opt3.default", food: -2, materials: -4, integrity: -3f, groupMorale: -1f)));
            return evt;
        }

        private static EventDefinition CreateCrate()
        {
            EventDefinition evt = Create("crate", "event.crate.title", "event.crate.desc", 2, 4, 1f);
            evt.options.Add(Option(
                "event.crate.opt1.label",
                TraitId.Impulsivo,
                Outcome("event.crate.opt1.trait", materials: 14, involvedHealth: -10f, involvedTrauma: 6f),
                Outcome("event.crate.opt1.default", materials: 6)));
            evt.options.Add(Option(
                "event.crate.opt2.label",
                TraitId.Manitas,
                Outcome("event.crate.opt2.trait", materials: 10, food: 2),
                Outcome("event.crate.opt2.default", materials: 3)));
            evt.options.Add(Option(
                "event.crate.opt3.label",
                TraitId.None,
                null,
                Outcome("event.crate.opt3.default", groupMorale: 2f)));
            return evt;
        }

        private static EventDefinition CreateSignal()
        {
            EventDefinition evt = Create("signal", "event.signal.title", "event.signal.desc", 3, 6, 1f);

            EventOption answer = Option(
                "event.signal.opt1.label",
                TraitId.Extrovertido,
                Outcome("event.signal.opt1.trait", groupMorale: 6f, recruit: true),
                Outcome("event.signal.opt1.default", food: -2, groupMorale: 3f, recruit: true));
            answer.requiresFreeBed = true;
            evt.options.Add(answer);

            evt.options.Add(Option(
                "event.signal.opt2.label",
                TraitId.Optimista,
                Outcome("event.signal.opt2.trait", food: -1, groupMorale: 4f),
                Outcome("event.signal.opt2.default", groupMorale: -2f)));
            evt.options.Add(Option(
                "event.signal.opt3.label",
                TraitId.Introvertido,
                Outcome("event.signal.opt3.trait", groupMorale: 1f),
                Outcome("event.signal.opt3.default", groupMorale: -4f, groupTrauma: 2f)));
            return evt;
        }

        private static EventDefinition CreateFire()
        {
            EventDefinition evt = Create("fire", "event.fire.title", "event.fire.desc", 3, 6, 1.1f);
            evt.requiresBuiltRoom = true;
            evt.requiredRoom = RoomType.Kitchen;

            evt.options.Add(Option(
                "event.fire.opt1.label",
                TraitId.Manitas,
                Outcome("event.fire.opt1.trait", food: -2, integrity: -1f, involvedTrauma: 3f),
                Outcome("event.fire.opt1.default", food: -7, integrity: -4f, groupMorale: -2f)));
            evt.options.Add(Option(
                "event.fire.opt2.label",
                TraitId.None,
                null,
                Outcome("event.fire.opt2.default", food: -8, groupMorale: -1f)));
            evt.options.Add(Option(
                "event.fire.opt3.label",
                TraitId.Impulsivo,
                Outcome("event.fire.opt3.trait", food: -2, involvedHealth: -12f, groupMorale: 5f),
                Outcome("event.fire.opt3.default", food: -5, groupHealth: -4f, groupMorale: -2f)));
            return evt;
        }

        private static EventDefinition CreateNightmares()
        {
            EventDefinition evt = Create("nightmares", "event.nightmares.title", "event.nightmares.desc", 3, 5, 1.1f);
            evt.options.Add(Option(
                "event.nightmares.opt1.label",
                TraitId.Optimista,
                Outcome("event.nightmares.opt1.trait", groupMorale: 4f, groupTrauma: -4f, involvedMorale: 3f),
                Outcome("event.nightmares.opt1.default", groupEnergy: -4f, groupMorale: -1f)));
            evt.options.Add(Option(
                "event.nightmares.opt2.label",
                TraitId.Introvertido,
                Outcome("event.nightmares.opt2.trait", groupMorale: 1f, involvedMorale: 2f, involvedTrauma: -2f),
                Outcome("event.nightmares.opt2.default", groupMorale: -3f, groupTrauma: 3f)));
            evt.options.Add(Option(
                "event.nightmares.opt3.label",
                TraitId.Extrovertido,
                Outcome("event.nightmares.opt3.trait", groupMorale: 7f, groupEnergy: -6f),
                Outcome("event.nightmares.opt3.default", groupEnergy: -8f, groupMorale: -2f)));
            return evt;
        }

        private static EventDefinition CreateFarm()
        {
            EventDefinition evt = Create("farm", "event.farm.title", "event.farm.desc", 3, 5, 1f);
            evt.options.Add(Option(
                "event.farm.opt1.label",
                TraitId.Naturalista,
                Outcome("event.farm.opt1.trait", food: 9, materials: 2),
                Outcome("event.farm.opt1.default", food: 3)));
            evt.options.Add(Option(
                "event.farm.opt2.label",
                TraitId.Gymrat,
                Outcome("event.farm.opt2.trait", materials: 11, groupEnergy: -6f),
                Outcome("event.farm.opt2.default", materials: 3, groupEnergy: -8f, groupMorale: -1f)));
            evt.options.Add(Option(
                "event.farm.opt3.label",
                TraitId.None,
                null,
                Outcome("event.farm.opt3.default", groupEnergy: 2f)));
            return evt;
        }

        private static EventDefinition CreateArgument()
        {
            EventDefinition evt = Create("argument", "event.argument.title", "event.argument.desc", 4, 4, 0.9f);
            evt.minLivingCrew = 2;
            evt.options.Add(Option(
                "event.argument.opt1.label",
                TraitId.Extrovertido,
                Outcome("event.argument.opt1.trait", groupMorale: 3f, lowestPairAffinity: 14f),
                Outcome("event.argument.opt1.default", groupMorale: -2f, lowestPairAffinity: -4f)));
            evt.options.Add(Option(
                "event.argument.opt2.label",
                TraitId.Impulsivo,
                Outcome("event.argument.opt2.trait", groupMorale: 1f, involvedMorale: 2f, lowestPairAffinity: -2f),
                Outcome("event.argument.opt2.default", groupMorale: -4f, groupHealth: -2f, lowestPairAffinity: -10f)));
            evt.options.Add(Option(
                "event.argument.opt3.label",
                TraitId.Pesimista,
                Outcome("event.argument.opt3.trait", groupMorale: -2f, lowestPairAffinity: 4f),
                Outcome("event.argument.opt3.default", groupMorale: -3f, lowestPairAffinity: 2f)));
            return evt;
        }

        private static EventDefinition CreateStowaway()
        {
            EventDefinition evt = Create("stowaway", "event.stowaway.title", "event.stowaway.desc", 4, 6, 0.9f);

            EventOption keep = Option(
                "event.stowaway.opt1.label",
                TraitId.Extrovertido,
                Outcome("event.stowaway.opt1.trait", groupMorale: 6f, recruit: true),
                Outcome("event.stowaway.opt1.default", food: -2, groupMorale: 2f, recruit: true));
            keep.requiresFreeBed = true;
            evt.options.Add(keep);

            evt.options.Add(Option(
                "event.stowaway.opt2.label",
                TraitId.Optimista,
                Outcome("event.stowaway.opt2.trait", food: -1, groupMorale: 4f),
                Outcome("event.stowaway.opt2.default", food: -1, groupMorale: -1f)));
            evt.options.Add(Option(
                "event.stowaway.opt3.label",
                TraitId.Pesimista,
                Outcome("event.stowaway.opt3.trait", materials: 8, groupMorale: -2f),
                Outcome("event.stowaway.opt3.default", materials: 3, groupMorale: -6f, groupTrauma: 3f)));
            return evt;
        }

        private static EventDefinition CreateLootClinic()
        {
            EventDefinition evt = Create("loot_clinic", "event.loot_clinic.title", "event.loot_clinic.desc", 1, 2, 1f);
            evt.category = EventCategory.Loot;
            evt.options.Add(Option(
                "event.loot_clinic.opt1.label",
                TraitId.Manitas,
                Outcome("event.loot_clinic.opt1.trait", food: 4, partyTrauma: -3f, involvedMorale: 2f),
                Outcome("event.loot_clinic.opt1.default", food: 1, partyHealth: -2f)));
            evt.options.Add(Option(
                "event.loot_clinic.opt2.label",
                TraitId.Impulsivo,
                Outcome("event.loot_clinic.opt2.trait", food: 6, partyHealth: -6f, partyTrauma: 4f),
                Outcome("event.loot_clinic.opt2.default", food: 3, partyTrauma: 3f)));
            evt.options.Add(Option(
                "event.loot_clinic.opt3.label",
                TraitId.None,
                null,
                Outcome("event.loot_clinic.opt3.default", partyMorale: 1f)));
            return evt;
        }

        private static EventDefinition CreateLootGenerator()
        {
            EventDefinition evt = Create("loot_generator", "event.loot_generator.title", "event.loot_generator.desc", 1, 2, 1f);
            evt.category = EventCategory.Loot;
            evt.options.Add(Option(
                "event.loot_generator.opt1.label",
                TraitId.Manitas,
                Outcome("event.loot_generator.opt1.trait", materials: 10, partyEnergy: -8f),
                Outcome("event.loot_generator.opt1.default", materials: 5, partyEnergy: -12f)));
            evt.options.Add(Option(
                "event.loot_generator.opt2.label",
                TraitId.Gymrat,
                Outcome("event.loot_generator.opt2.trait", materials: 7, partyEnergy: -6f, partyTrauma: 2f),
                Outcome("event.loot_generator.opt2.default", materials: 1, partyEnergy: -6f)));
            evt.options.Add(Option(
                "event.loot_generator.opt3.label",
                TraitId.None,
                null,
                Outcome("event.loot_generator.opt3.default", partyMorale: 1f)));
            return evt;
        }

        private static EventDefinition CreateLootSurvivor()
        {
            EventDefinition evt = Create("loot_survivor", "event.loot_survivor.title", "event.loot_survivor.desc", 1, 2, 1f);
            evt.category = EventCategory.Loot;

            EventOption rescue = Option(
                "event.loot_survivor.opt1.label",
                TraitId.Gymrat,
                Outcome("event.loot_survivor.opt1.trait", food: -1, groupMorale: 4f, partyHealth: -3f, recruit: true),
                Outcome("event.loot_survivor.opt1.default", food: -1, groupMorale: 2f, partyHealth: -7f, recruit: true));
            rescue.requiresFreeBed = true;
            evt.options.Add(rescue);

            evt.options.Add(Option(
                "event.loot_survivor.opt2.label",
                TraitId.Optimista,
                Outcome("event.loot_survivor.opt2.trait", food: -2, groupMorale: 3f, partyMorale: 2f),
                Outcome("event.loot_survivor.opt2.default", food: -2, groupMorale: -2f, partyTrauma: 2f)));
            evt.options.Add(Option(
                "event.loot_survivor.opt3.label",
                TraitId.None,
                null,
                Outcome("event.loot_survivor.opt3.default", groupMorale: -4f, partyTrauma: 3f)));
            return evt;
        }

        private static EventDefinition CreateLootCollapse()
        {
            EventDefinition evt = Create("loot_collapse", "event.loot_collapse.title", "event.loot_collapse.desc", 1, 2, 1f);
            evt.category = EventCategory.Loot;
            evt.options.Add(Option(
                "event.loot_collapse.opt1.label",
                TraitId.Gymrat,
                Outcome("event.loot_collapse.opt1.trait", materials: 4, groupMorale: 2f, partyHealth: -4f),
                Outcome("event.loot_collapse.opt1.default", materials: 2, partyHealth: -9f, partyTrauma: 4f)));
            evt.options.Add(Option(
                "event.loot_collapse.opt2.label",
                TraitId.Impulsivo,
                Outcome("event.loot_collapse.opt2.trait", materials: -3, partyHealth: -2f, partyMorale: -2f),
                Outcome("event.loot_collapse.opt2.default", materials: -4, partyHealth: -4f, partyMorale: -3f)));
            evt.options.Add(Option(
                "event.loot_collapse.opt3.label",
                TraitId.None,
                null,
                Outcome("event.loot_collapse.opt3.default", partyEnergy: -6f, partyMorale: -1f, partyTrauma: 2f)));
            return evt;
        }

        private static EventDefinition CreateLootDogs()
        {
            EventDefinition evt = Create("loot_dogs", "event.loot_dogs.title", "event.loot_dogs.desc", 1, 2, 1f);
            evt.category = EventCategory.Loot;
            evt.options.Add(Option(
                "event.loot_dogs.opt1.label",
                TraitId.Impulsivo,
                Outcome("event.loot_dogs.opt1.trait", food: 5, partyHealth: -8f, partyTrauma: 3f),
                Outcome("event.loot_dogs.opt1.default", food: 2, partyHealth: -10f, partyTrauma: 4f)));
            evt.options.Add(Option(
                "event.loot_dogs.opt2.label",
                TraitId.Naturalista,
                Outcome("event.loot_dogs.opt2.trait", food: -2, partyMorale: 3f),
                Outcome("event.loot_dogs.opt2.default", food: -2, partyHealth: -3f, partyTrauma: 2f)));
            evt.options.Add(Option(
                "event.loot_dogs.opt3.label",
                TraitId.None,
                null,
                Outcome("event.loot_dogs.opt3.default", partyMorale: -2f, partyTrauma: 1f)));
            return evt;
        }

        private static EventDefinition CreateDangerRaiders()
        {
            EventDefinition evt = Create("danger_raiders", "event.danger_raiders.title", "event.danger_raiders.desc", 1, 3, 1f);
            evt.category = EventCategory.Danger;
            evt.options.Add(Option(
                "event.danger_raiders.opt1.label",
                TraitId.Gymrat,
                Outcome("event.danger_raiders.opt1.trait", integrity: -4f, groupMorale: 2f),
                Outcome("event.danger_raiders.opt1.default", integrity: -12f, groupHealth: -3f, groupMorale: -4f)));
            evt.options.Add(Option(
                "event.danger_raiders.opt2.label",
                TraitId.Pesimista,
                Outcome("event.danger_raiders.opt2.trait", materials: -6, groupMorale: 1f),
                Outcome("event.danger_raiders.opt2.default", materials: -10, groupMorale: -3f)));
            evt.options.Add(Option(
                "event.danger_raiders.opt3.label",
                TraitId.Introvertido,
                Outcome("event.danger_raiders.opt3.trait", groupMorale: 2f, groupEnergy: -4f),
                Outcome("event.danger_raiders.opt3.default", materials: -4, groupEnergy: -6f, groupMorale: -2f)));
            return evt;
        }

        private static EventDefinition CreateDangerStorm()
        {
            EventDefinition evt = Create("danger_storm", "event.danger_storm.title", "event.danger_storm.desc", 1, 3, 1f);
            evt.category = EventCategory.Danger;
            evt.options.Add(Option(
                "event.danger_storm.opt1.label",
                TraitId.Naturalista,
                Outcome("event.danger_storm.opt1.trait", integrity: -5f, groupEnergy: -5f),
                Outcome("event.danger_storm.opt1.default", integrity: -14f, groupHealth: -4f, groupEnergy: -8f)));
            evt.options.Add(Option(
                "event.danger_storm.opt2.label",
                TraitId.Manitas,
                Outcome("event.danger_storm.opt2.trait", integrity: -8f, groupEnergy: -4f, groupMorale: 1f),
                Outcome("event.danger_storm.opt2.default", integrity: -18f, groupHealth: -5f, groupMorale: -4f)));
            evt.options.Add(Option(
                "event.danger_storm.opt3.label",
                TraitId.None,
                null,
                Outcome("event.danger_storm.opt3.default", materials: -5, integrity: -3f, groupMorale: -1f)));
            return evt;
        }

        private static EventDefinition CreateDangerSandstorm()
        {
            EventDefinition evt = Create("danger_sandstorm", "event.danger_sandstorm.title", "event.danger_sandstorm.desc", 1, 3, 1f);
            evt.category = EventCategory.Danger;
            evt.options.Add(Option(
                "event.danger_sandstorm.opt1.label",
                TraitId.Manitas,
                Outcome("event.danger_sandstorm.opt1.trait", integrity: -2f, groupHealth: -1f),
                Outcome("event.danger_sandstorm.opt1.default", integrity: -4f, groupHealth: -5f, groupEnergy: -4f)));
            evt.options.Add(Option(
                "event.danger_sandstorm.opt2.label",
                TraitId.Optimista,
                Outcome("event.danger_sandstorm.opt2.trait", groupMorale: 3f, groupEnergy: -6f),
                Outcome("event.danger_sandstorm.opt2.default", groupMorale: -3f, groupEnergy: -8f)));
            evt.options.Add(Option(
                "event.danger_sandstorm.opt3.label",
                TraitId.Naturalista,
                Outcome("event.danger_sandstorm.opt3.trait", integrity: -1f, groupEnergy: -4f, groupMorale: 1f),
                Outcome("event.danger_sandstorm.opt3.default", groupEnergy: -10f, groupMorale: -2f)));
            return evt;
        }

        private static EventDefinition Create(string id, string titleKey, string descriptionKey, int minTurn, int cooldown, float weight)
        {
            EventDefinition evt = ScriptableObject.CreateInstance<EventDefinition>();
            evt.name = id;
            evt.eventId = id;
            evt.titleKey = titleKey;
            evt.descriptionKey = descriptionKey;
            evt.minTurn = minTurn;
            evt.cooldownTurns = cooldown;
            evt.weight = weight;
            return evt;
        }

        private static EventOption Option(string labelKey, TraitId trait, EventOutcome traitOutcome, EventOutcome defaultOutcome)
        {
            return new EventOption
            {
                labelKey = labelKey,
                requiredTrait = trait,
                traitOutcome = traitOutcome ?? new EventOutcome(),
                defaultOutcome = defaultOutcome ?? new EventOutcome()
            };
        }

        private static EventOutcome Outcome(
            string textKey,
            int food = 0,
            int materials = 0,
            float integrity = 0f,
            float groupMorale = 0f,
            float groupHealth = 0f,
            float groupEnergy = 0f,
            float groupTrauma = 0f,
            float involvedMorale = 0f,
            float involvedHealth = 0f,
            float involvedEnergy = 0f,
            float involvedTrauma = 0f,
            float partyMorale = 0f,
            float partyHealth = 0f,
            float partyEnergy = 0f,
            float partyTrauma = 0f,
            float lowestPairAffinity = 0f,
            bool recruit = false)
        {
            return new EventOutcome
            {
                textKey = textKey,
                food = food,
                materials = materials,
                integrity = integrity,
                groupMorale = groupMorale,
                groupHealth = groupHealth,
                groupEnergy = groupEnergy,
                groupTrauma = groupTrauma,
                involvedMorale = involvedMorale,
                involvedHealth = involvedHealth,
                involvedEnergy = involvedEnergy,
                involvedTrauma = involvedTrauma,
                partyMorale = partyMorale,
                partyHealth = partyHealth,
                partyEnergy = partyEnergy,
                partyTrauma = partyTrauma,
                lowestPairAffinity = lowestPairAffinity,
                recruit = recruit
            };
        }

        public static RelationshipEventDefinition CreateBreakup()
        {
            RelationshipEventDefinition evt = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            evt.eventId = "breakup";
            evt.titleKey = "event.breakup.title";
            evt.titleEnglish = "Dramatic Breakup: {0} & {1}";
            evt.titleSpanish = "Ruptura Dramática: {0} y {1}";
            evt.descriptionKey = "event.breakup.desc";
            evt.descriptionEnglish = "A heartbreaking confrontation shatters the bond between {0} and {1}. What was once deep love collapses under the relentless pressure of the voyage.";
            evt.descriptionSpanish = "Una confrontación desgarradora estalla entre {0} y {1}. Lo que antes era un amor apasionado se derrumba ante la brutal presión del viaje.";
            evt.category = EventCategory.Relationship;
            evt.minTurn = 2;
            evt.cooldownTurns = 5;
            evt.weight = 1.2f;
            evt.minLivingCrew = 2;
            evt.requireSpecificTier = true;
            evt.requiredTier = RelationshipTier.Love;
            evt.boostingTraits = new List<TraitId> { TraitId.Impulsivo, TraitId.Pesimista };
            evt.boostingTraitMultiplier = 1.4f;

            EventOutcome opt1Trait = Outcome("event.breakup.opt1.trait");
            opt1Trait.textEnglish = "{0} intervenes with gentle wisdom. The couple steps back before hatred takes hold, parting ways with quiet sadness.";
            opt1Trait.textSpanish = "{0} interviene con templanza y sabiduría. La pareja se separa con tristeza antes de que el odio los consuma.";
            opt1Trait.applyDrasticRelationshipChange = true;
            opt1Trait.forceRelationshipTier = true;
            opt1Trait.targetRelationshipTier = RelationshipTier.Rivalry;
            opt1Trait.forcedExactAffinity = -20f;

            EventOutcome opt1Def = Outcome("event.breakup.opt1.default", groupMorale: -5f);
            opt1Def.textEnglish = "The clumsy attempt at mediation backfires. They turn on each other with open fury, swearing lifelong hatred.";
            opt1Def.textSpanish = "El torpe intento de mediación fracasa. Estallan en cólera y se declaran enemigos a muerte.";
            opt1Def.applyDrasticRelationshipChange = true;
            opt1Def.forceRelationshipTier = true;
            opt1Def.targetRelationshipTier = RelationshipTier.Enemies;
            opt1Def.forcedExactAffinity = -75f;

            EventOption opt1 = Option("event.breakup.opt1.label", TraitId.Optimista, opt1Trait, opt1Def);
            opt1.labelEnglish = "Mediate with emotional care";
            opt1.labelSpanish = "Mediar con empatía emocional";
            evt.options.Add(opt1);

            EventOutcome opt2Def = Outcome("event.breakup.opt2.default");
            opt2Def.textEnglish = "They withdraw into sullen hostility. Cold rivalry takes root.";
            opt2Def.textSpanish = "Se repliegan con hostilidad. Una distante rivalidad se instala entre ambos.";
            opt2Def.applyDrasticRelationshipChange = true;
            opt2Def.forceRelationshipTier = true;
            opt2Def.targetRelationshipTier = RelationshipTier.Rivalry;
            opt2Def.forcedExactAffinity = -30f;

            EventOption opt2 = Option("event.breakup.opt2.label", TraitId.None, null, opt2Def);
            opt2.labelEnglish = "Order an immediate separation";
            opt2.labelSpanish = "Ordenar separación inmediata de salas";
            evt.options.Add(opt2);
            return evt;
        }

        public static RelationshipEventDefinition CreateHateToLove()
        {
            RelationshipEventDefinition evt = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            evt.eventId = "hate_to_love";
            evt.titleKey = "event.hate_to_love.title";
            evt.titleEnglish = "From Hatred to Passion: {0} & {1}";
            evt.titleSpanish = "Del Odio al Amor: {0} y {1}";
            evt.descriptionKey = "event.hate_to_love.desc";
            evt.descriptionEnglish = "An adrenaline-fueled crisis forces {0} and {1} to fight back-to-back. The burning friction between them suddenly sparks into passionate intensity.";
            evt.descriptionSpanish = "Una crisis extrema obliga a {0} y {1} a luchar codo con codo. La intensa fricción entre ambos de pronto se transforma en una pasión desbordante.";
            evt.category = EventCategory.Relationship;
            evt.minTurn = 2;
            evt.cooldownTurns = 6;
            evt.weight = 1.0f;
            evt.minLivingCrew = 2;
            evt.requireSpecificTier = false;
            evt.allowMultipleTiers = true;
            evt.allowedTiers = new List<RelationshipTier> { RelationshipTier.Enemies, RelationshipTier.Rivalry };
            evt.boostingTraits = new List<TraitId> { TraitId.Impulsivo, TraitId.Optimista };
            evt.boostingTraitMultiplier = 1.5f;

            EventOutcome opt1Def = Outcome("event.hate_to_love.opt1.default", groupMorale: 8f);
            opt1Def.textEnglish = "In a breathtaking moment of vulnerability, they embrace. Hatred turns into undeniable love!";
            opt1Def.textSpanish = "En un arrebato de emoción desarmante, se funden en un abrazo. ¡El odio se transforma en amor apasionado!";
            opt1Def.applyDrasticRelationshipChange = true;
            opt1Def.forceRelationshipTier = true;
            opt1Def.targetRelationshipTier = RelationshipTier.Love;
            opt1Def.forcedExactAffinity = 75f;

            EventOption opt1 = Option("event.hate_to_love.opt1.label", TraitId.None, null, opt1Def);
            opt1.labelEnglish = "Let passion take over";
            opt1.labelSpanish = "Dejar fluir la pasión";
            evt.options.Add(opt1);

            EventOutcome opt2Trait = Outcome("event.hate_to_love.opt2.trait", materials: 5, groupMorale: 4f);
            opt2Trait.textEnglish = "{0} helps them channel tension into cooperative work. They forge a strong mutual respect.";
            opt2Trait.textSpanish = "{0} les ayuda a canalizar la adrenalina hacia el trabajo en equipo. Nace un profundo respeto mutuo.";
            opt2Trait.applyDrasticRelationshipChange = true;
            opt2Trait.forceRelationshipTier = true;
            opt2Trait.targetRelationshipTier = RelationshipTier.Friendship;
            opt2Trait.forcedExactAffinity = 35f;

            EventOutcome opt2Def = Outcome("event.hate_to_love.opt2.default");
            opt2Def.textEnglish = "They cool down and call a quiet truce. An unexpected friendship begins to form.";
            opt2Def.textSpanish = "Se calman y pactan una tregua en silencio. Comienza a brotar una amistad sincera.";
            opt2Def.applyDrasticRelationshipChange = true;
            opt2Def.forceRelationshipTier = true;
            opt2Def.targetRelationshipTier = RelationshipTier.Friendship;
            opt2Def.forcedExactAffinity = 25f;

            EventOption opt2 = Option("event.hate_to_love.opt2.label", TraitId.Manitas, opt2Trait, opt2Def);
            opt2.labelEnglish = "Channel the adrenaline into duty";
            opt2.labelSpanish = "Canalizar la adrenalina en trabajo";
            evt.options.Add(opt2);
            return evt;
        }
    }
}
