using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public enum EventCategory
    {
        Ship,
        Loot,
        Danger
    }

    /// <summary>
    /// Efecto de una rama de evento. Los textos viven en la tabla de
    /// localización; los números se pueden ajustar desde el Inspector.
    /// </summary>
    [Serializable]
    public class EventOutcome
    {
        [Header("Texto")]
        [Tooltip("Clave de localización del desenlace, por ejemplo event.storm.opt1.trait.")]
        public string textKey;

        [Header("Recursos")]
        public int food;
        public int materials;
        public float integrity;

        [Header("Toda la tripulación viva")]
        public float groupMorale;
        public float groupHealth;
        public float groupEnergy;
        public float groupTrauma;

        [Header("Partida de saqueo (solo eventos Loot)")]
        public float partyMorale;
        public float partyHealth;
        public float partyEnergy;
        public float partyTrauma;

        [Header("Tripulante implicado (el que tiene el rasgo)")]
        public float involvedMorale;
        public float involvedHealth;
        public float involvedEnergy;
        public float involvedTrauma;

        [Header("Relaciones y reclutamiento")]
        [Tooltip("Ajusta el vínculo de la pareja con menos afinidad de la nave.")]
        public float lowestPairAffinity;
        public bool recruit;
    }

    /// <summary>
    /// Opción que el jugador puede elegir en un evento. Si hay un tripulante
    /// vivo con requiredTrait se usa traitOutcome; si no, defaultOutcome.
    /// </summary>
    [Serializable]
    public class EventOption
    {
        [Tooltip("Clave de localización del botón, por ejemplo event.storm.opt1.label.")]
        public string labelKey;
        public TraitId requiredTrait = TraitId.None;
        [Tooltip("Solo disponible si hay una cama libre para un nuevo recluta.")]
        public bool requiresFreeBed;
        public EventOutcome traitOutcome = new EventOutcome();
        public EventOutcome defaultOutcome = new EventOutcome();
    }

    /// <summary>
    /// Evento de tripulación editable. La UI lee los textos por clave de
    /// localización para mantener inglés/español sin duplicar contenido.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Event", fileName = "Event")]
    public class EventDefinition : ScriptableObject
    {
        [Header("Identidad")]
        [Tooltip("Identificador único; se usa para los cooldowns y el nombre del asset.")]
        public string eventId = "event";
        [Tooltip("Ship = eventos aleatorios de la nave; Loot = al saquear; Danger = peligro en tierra.")]
        public EventCategory category = EventCategory.Ship;
        [Tooltip("Clave de localización del título, por ejemplo event.storm.title.")]
        public string titleKey;
        [Tooltip("Clave de localización de la descripción, por ejemplo event.storm.desc.")]
        [TextArea(2, 5)] public string descriptionKey;

        [Header("Aparición")]
        [Min(1)] public int minTurn = 1;
        [Min(0)] public int cooldownTurns = 4;
        [Min(0.01f)] public float weight = 1f;
        [Min(1)] public int minLivingCrew = 1;

        [Header("Requisitos")]
        public bool requiresBuiltRoom;
        public RoomType requiredRoom;

        [Header("Opciones")]
        public List<EventOption> options = new List<EventOption>();
    }
}
