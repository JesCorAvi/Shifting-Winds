using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Catálogo de eventos narrativos por defecto.
    /// Incluye los 4 eventos de relaciones entre tripulantes y los 11 eventos de bioma/búnker.
    /// </summary>
    public static partial class EventLibrary
    {
        public static List<EventDefinition> CreateDefaults()
        {
            List<EventDefinition> list = new List<EventDefinition>
            {
                CreateArgument(),
                CreateBreakup(),
                CreateHateToLove(),
                CreateUnexpectedSpark()
            };

            AddPdfBiomeAndBunkerEvents(list);
            AddSurvivalAndDangerEvents(list);
            return list;
        }

        private static EventDefinition CreateArgument()
        {
            EventDefinition evt = Create("argument", "event.argument.title", "event.argument.desc", 4, 4, 0.9f);
            evt.titleEnglish = "A Heated Argument";
            evt.titleSpanish = "Una discusión acalorada";
            evt.descriptionEnglish = "Two crew members are shouting over a spilled ration. The whole deck is watching.";
            evt.descriptionSpanish = "Dos tripulantes gritan por una ración derramada. Toda la cubierta mira.";
            evt.category = EventCategory.Ship;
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

        private static EventDefinition Create(string id, string titleKey, string descKey, int minTurn, int cooldown, float weight)
        {
            EventDefinition evt = ScriptableObject.CreateInstance<EventDefinition>();
            evt.name = id;
            evt.eventId = id;
            evt.titleKey = titleKey;
            evt.descriptionKey = descKey;
            evt.minTurn = minTurn;
            evt.cooldownTurns = cooldown;
            evt.weight = weight;
            return evt;
        }

        private static EventDefinition CreateBilingual(
            string id,
            string titleEn,
            string titleEs,
            string descEn,
            string descEs,
            BiomeCategory biome,
            bool requireSpecificBiome = true,
            float weight = 1.0f)
        {
            EventDefinition evt = ScriptableObject.CreateInstance<EventDefinition>();
            evt.name = id;
            evt.eventId = id;
            evt.titleEnglish = titleEn;
            evt.titleSpanish = titleEs;
            evt.descriptionEnglish = descEn;
            evt.descriptionSpanish = descEs;
            evt.category = EventCategory.Loot;
            evt.navigationState = EventNavigationStateRequirement.OnlyWhileLanded;
            evt.requireSpecificBiome = requireSpecificBiome;
            evt.requiredBiome = biome;
            evt.minTurn = 1;
            evt.cooldownTurns = 2;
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

        private static EventOption TraitGatedOption(
            string labelEn,
            string labelEs,
            TraitId trait,
            EventOutcome outcome,
            bool requiresFreeBed = false)
        {
            return new EventOption
            {
                labelEnglish = labelEn,
                labelSpanish = labelEs,
                requiredTrait = trait,
                requiresTraitPresent = trait != TraitId.None,
                requiresFreeBed = requiresFreeBed,
                traitOutcome = outcome ?? new EventOutcome(),
                defaultOutcome = outcome ?? new EventOutcome()
            };
        }

        private static EventOption PlainOption(
            string labelEn,
            string labelEs,
            EventOutcome defaultOutcome,
            bool hasSuccessChance = false,
            int successChancePercent = 75,
            EventOutcome failureOutcome = null)
        {
            return new EventOption
            {
                labelEnglish = labelEn,
                labelSpanish = labelEs,
                requiredTrait = TraitId.None,
                requiresTraitPresent = false,
                hasSuccessChance = hasSuccessChance,
                successChancePercent = successChancePercent,
                defaultOutcome = defaultOutcome ?? new EventOutcome(),
                failureOutcome = failureOutcome ?? new EventOutcome(),
                traitOutcome = new EventOutcome()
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

        private static EventOutcome RichOutcome(
            string textEn,
            string textEs,
            int food = 0,
            int materials = 0,
            float integrity = 0f,
            float groupMorale = 0f,
            float partyMorale = 0f,
            float partyHealth = 0f,
            float partyEnergy = 0f,
            float partyTrauma = 0f,
            float partyFaith = 0f,
            int partyStrength = 0,
            float involvedMorale = 0f,
            float involvedHealth = 0f,
            float involvedEnergy = 0f,
            float involvedTrauma = 0f,
            float involvedHunger = 0f,
            float involvedFaith = 0f,
            int involvedStrength = 0,
            bool recruit = false,
            bool killInvolved = false,
            bool killRandomCrew = false,
            bool replenishCurrentNodeLoot = false)
        {
            return new EventOutcome
            {
                textEnglish = textEn,
                textSpanish = textEs,
                food = food,
                materials = materials,
                integrity = integrity,
                groupMorale = groupMorale,
                partyMorale = partyMorale,
                partyHealth = partyHealth,
                partyEnergy = partyEnergy,
                partyTrauma = partyTrauma,
                partyFaith = partyFaith,
                partyStrength = partyStrength,
                involvedMorale = involvedMorale,
                involvedHealth = involvedHealth,
                involvedEnergy = involvedEnergy,
                involvedTrauma = involvedTrauma,
                involvedHunger = involvedHunger,
                involvedFaith = involvedFaith,
                involvedStrength = involvedStrength,
                recruit = recruit,
                killInvolved = killInvolved,
                killRandomCrew = killRandomCrew,
                replenishCurrentNodeLoot = replenishCurrentNodeLoot
            };
        }

        public static RelationshipEventDefinition CreateBreakup()
        {
            RelationshipEventDefinition evt = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            evt.name = "breakup";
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
            evt.name = "hate_to_love";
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

        public static RelationshipEventDefinition CreateUnexpectedSpark()
        {
            RelationshipEventDefinition evt = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            evt.name = "event_014133";
            evt.eventId = "relationship_breakup";
            evt.titleKey = "event.relationship_breakup.title";
            evt.titleEnglish = "An Unexpected Spark: {0} & {1}";
            evt.titleSpanish = "Una Chispa Inesperada: {0} y {1}";
            evt.descriptionKey = "event.relationship_breakup.desc";
            evt.descriptionEnglish = "While working under harsh conditions, {0} and {1} unexpectedly see a different side of each other. The frost begins to melt.";
            evt.descriptionSpanish = "Trabajando bajo duras condiciones, {0} y {1} descubren una faceta inesperada del otro. El hielo comienza a derretirse.";
            evt.category = EventCategory.Relationship;
            evt.minTurn = 1;
            evt.cooldownTurns = 4;
            evt.weight = 1.0f;
            evt.minLivingCrew = 1;
            evt.requireSpecificTier = true;
            evt.requiredTier = RelationshipTier.Love;
            evt.allowMultipleTiers = true;
            evt.allowedTiers = new List<RelationshipTier> { RelationshipTier.Rivalry };
            evt.boostingTraits = new List<TraitId>();
            evt.boostingTraitMultiplier = 1.5f;

            EventOutcome opt1Def = Outcome(string.Empty);
            opt1Def.textEnglish = "Against all odds, old grudges wash away in an intense surge of affection.";
            opt1Def.textSpanish = "Contra todo pronóstico, viejos rencores se desvanecen en una intensa ola de afecto sincero.";
            opt1Def.applyDrasticRelationshipChange = true;
            opt1Def.forceRelationshipTier = true;
            opt1Def.targetRelationshipTier = RelationshipTier.Love;
            opt1Def.forcedExactAffinity = 80f;
            opt1Def.pairMorale = 25f;

            EventOption opt1 = Option(string.Empty, TraitId.None, null, opt1Def);
            opt1.labelEnglish = "Acknowledge the connection and forgive";
            opt1.labelSpanish = "Reconocer la conexión y perdonar";
            evt.options.Add(opt1);

            EventOutcome opt2Def = Outcome(string.Empty);
            opt2Def.textEnglish = "They shake hands and agree to put animosity aside for the ship's survival.";
            opt2Def.textSpanish = "Se dan la mano y acuerdan dejar a un lado la animadversión por el bien del barco.";
            opt2Def.applyDrasticRelationshipChange = true;
            opt2Def.forceRelationshipTier = true;
            opt2Def.targetRelationshipTier = RelationshipTier.Neutral;

            EventOption opt2 = Option(string.Empty, TraitId.None, null, opt2Def);
            opt2.labelEnglish = "Call a temporary truce";
            opt2.labelSpanish = "Pactar una tregua neutral";
            evt.options.Add(opt2);
            return evt;
        }
    }
}
