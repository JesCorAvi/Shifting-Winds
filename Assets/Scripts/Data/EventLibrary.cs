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
                CreateStowaway()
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
                lowestPairAffinity = lowestPairAffinity,
                recruit = recruit
            };
        }
    }
}
