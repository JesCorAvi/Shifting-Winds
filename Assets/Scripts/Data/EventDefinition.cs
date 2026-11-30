using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public enum EventCategory
    {
        Ship,
        Loot,
        Danger,
        Relationship,
        Production,
        World
    }

    public enum CrewStatType
    {
        None,
        Strength,
        Intelligence,
        Faith
    }

    public enum EventNavigationStateRequirement
    {
        Any,
        OnlyWhileFlying,
        OnlyWhileLanded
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

        [Header("Textos Bilingües")]
        [Tooltip("Texto del desenlace en inglés.")]
        [TextArea(1, 3)] public string textEnglish;
        [Tooltip("Texto del desenlace en español.")]
        [TextArea(1, 3)] public string textSpanish;

        public string GetText(params object[] args)
        {
            string text = Localization.CurrentLanguage == GameLanguage.Spanish ? textSpanish : textEnglish;
            if (string.IsNullOrEmpty(text))
                text = string.IsNullOrEmpty(textEnglish) ? textSpanish : textEnglish;
            if (!string.IsNullOrEmpty(text))
                return args != null && args.Length > 0 ? SafeFormat(text, args) : text;
            if (!string.IsNullOrEmpty(textKey))
                return Localization.T(textKey, args);
            return string.Empty;
        }

        private static string SafeFormat(string value, object[] args)
        {
            try { return string.Format(value, args); }
            catch (FormatException) { return value; }
        }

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

        [Header("Giros Drásticos de Relaciones")]
        [Tooltip("Si es true, este desenlace altera la relación entre los personajes involucrados en el evento.")]
        public bool applyDrasticRelationshipChange;

        [Tooltip("Modificación numérica directa de la afinidad (ej. -50 o +60).")]
        public float relationshipAffinityDelta;

        [Tooltip("Si es true, fuerza un salto directo al estado objetivo ignorando la afinidad previa.")]
        public bool forceRelationshipTier;

        [Tooltip("Estado objetivo al que saltará la relación.")]
        public RelationshipTier targetRelationshipTier = RelationshipTier.Neutral;

        [Tooltip("Valor exacto de afinidad asignado. Si es 0 y forceRelationshipTier es true, usará el valor umbral del estado.")]
        public float forcedExactAffinity;

        [Header("Hambre y Saciedad")]
        [Tooltip("Modifica el hambre de toda la tripulación (+ sacia, - hambrienta).")]
        public float groupHunger;
        [Tooltip("Modifica el hambre del tripulante implicado.")]
        public float involvedHunger;

        [Header("Navegación y Vientos")]
        [Tooltip("Modifica los turnos restantes de viaje: negativo acelera, positivo retrasa.")]
        public int travelTurnsDelta;
        [Tooltip("Provoca un cambio forzado e inmediato en la corriente de vientos.")]
        public bool forceWindShift;

        [Header("Daños en Salas")]
        [Tooltip("Inutiliza / daña una sala construida al azar.")]
        public bool damageRandomRoom;
        [Tooltip("Inutiliza / daña una sala de tipo específico.")]
        public bool targetRoomDamage;
        public RoomType roomToDamage = RoomType.Workshop;

        [Header("Bajas y Rasgos de Tripulación")]
        [Tooltip("El tripulante implicado muere o se pierde para siempre.")]
        public bool killInvolved;
        [Tooltip("Un tripulante vivo al azar muere o se pierde en el evento.")]
        public bool killRandomCrew;
        [Tooltip("Otorga un rasgo al tripulante implicado.")]
        public bool grantTraitToInvolved;
        public TraitId traitToGrant = TraitId.None;
        [Tooltip("Elimina un rasgo del tripulante implicado.")]
        public bool removeTraitFromInvolved;
        public TraitId traitToRemove = TraitId.None;

        [Header("Efectos sobre la Pareja Implicada")]
        public float pairMorale;
        public float pairHealth;
        public float pairEnergy;

        [Header("Fe (Faith), Fuerza (Strength) y Nodos")]
        [Tooltip("Modifica la Fe de toda la tripulación viva.")]
        public float groupFaith;
        [Tooltip("Modifica la Fe de la partida de exploración.")]
        public float partyFaith;
        [Tooltip("Modifica la Fe del tripulante implicado.")]
        public float involvedFaith;
        [Tooltip("Modifica permanentemente la Fuerza del tripulante implicado.")]
        public int involvedStrength;
        [Tooltip("Modifica permanentemente la Fuerza de la partida de exploración.")]
        public int partyStrength;
        [Tooltip("Si es true, repone 1 carga de saqueo en el nodo actual al volver.")]
        public bool replenishCurrentNodeLoot;
    }

    /// <summary>
    /// Opción que el jugador puede elegir en un evento. Puede requerir que alguien
    /// posea el rasgo (requiresTraitPresent = true) o usar un desenlace alternativo.
    /// </summary>
    [Serializable]
    public class EventOption
    {
        [Tooltip("Clave de localización del botón, por ejemplo event.storm.opt1.label.")]
        public string labelKey;

        [Header("Textos Bilingües")]
        [Tooltip("Texto del botón en inglés.")]
        public string labelEnglish;
        [Tooltip("Texto del botón en español.")]
        public string labelSpanish;

        public string GetLabel()
        {
            string text = Localization.CurrentLanguage == GameLanguage.Spanish ? labelSpanish : labelEnglish;
            if (string.IsNullOrEmpty(text))
                text = string.IsNullOrEmpty(labelEnglish) ? labelSpanish : labelEnglish;
            if (!string.IsNullOrEmpty(text))
                return text;
            if (!string.IsNullOrEmpty(labelKey))
                return Localization.T(labelKey);
            return "Continuar";
        }

        [Header("Requisitos de Rasgo y Cama")]
        public TraitId requiredTrait = TraitId.None;
        [Tooltip("Si es true, la opción solo puede elegirse si un tripulante elegible posee requiredTrait.")]
        public bool requiresTraitPresent;
        [Tooltip("Solo disponible si hay una cama libre para un nuevo recluta.")]
        public bool requiresFreeBed;

        [Header("Costes de Recursos")]
        [Tooltip("Comida necesaria para poder elegir esta opción (se consume como coste).")]
        public int requiredFood;
        [Tooltip("Materiales necesarios para poder elegir esta opción (se consumen como coste).")]
        public int requiredMaterials;

        [Header("Prueba de Atributo")]
        public CrewStatType requiredStat = CrewStatType.None;
        [Min(1)] public int minStatValue = 4;

        [Header("Azar y Probabilidad de Éxito")]
        [Tooltip("Si es true, la opción evalúa una tirada de azar entre éxito y fracaso.")]
        public bool hasSuccessChance;
        [Range(1f, 99f)] public float successChancePercent = 75f;
        public EventOutcome failureOutcome = new EventOutcome();

        [Header("Desenlaces Principales")]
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

        [Header("Textos Bilingües (Inglés y Español)")]
        [Tooltip("Título en inglés")]
        public string titleEnglish;
        [Tooltip("Título en español")]
        public string titleSpanish;

        [Tooltip("Descripción del evento en inglés.")]
        [TextArea(2, 5)] public string descriptionEnglish;
        [Tooltip("Descripción del evento en español.")]
        [TextArea(2, 5)] public string descriptionSpanish;

        public string GetTitle(params object[] args)
        {
            string text = Localization.CurrentLanguage == GameLanguage.Spanish ? titleSpanish : titleEnglish;
            if (string.IsNullOrEmpty(text))
                text = string.IsNullOrEmpty(titleEnglish) ? titleSpanish : titleEnglish;
            if (!string.IsNullOrEmpty(text))
                return args != null && args.Length > 0 ? SafeFormat(text, args) : text;
            if (!string.IsNullOrEmpty(titleKey))
                return Localization.T(titleKey, args);
            return eventId;
        }

        public string GetDescription(params object[] args)
        {
            string text = Localization.CurrentLanguage == GameLanguage.Spanish ? descriptionSpanish : descriptionEnglish;
            if (string.IsNullOrEmpty(text))
                text = string.IsNullOrEmpty(descriptionEnglish) ? descriptionSpanish : descriptionEnglish;
            if (!string.IsNullOrEmpty(text))
                return args != null && args.Length > 0 ? SafeFormat(text, args) : text;
            if (!string.IsNullOrEmpty(descriptionKey))
                return Localization.T(descriptionKey, args);
            return string.Empty;
        }

        private static string SafeFormat(string value, object[] args)
        {
            try { return string.Format(value, args); }
            catch (FormatException) { return value; }
        }

        [Header("Aparición y Turnos")]
        [Min(1)] public int minTurn = 1;
        [Tooltip("Turno máximo para aparecer. 0 = sin límite.")]
        public int maxTurn = 0;
        [Min(0)] public int cooldownTurns = 4;
        [Min(0.01f)] public float weight = 1f;
        [Tooltip("Si es true, este evento solo puede ocurrir una vez por partida.")]
        public bool isOneShot;

        [Header("Requisitos de Tripulación")]
        [Min(1)] public int minLivingCrew = 1;
        [Tooltip("Máximo de tripulantes vivos. 0 = sin límite.")]
        public int maxLivingCrew = 0;
        [Tooltip("Requiere al menos un tripulante vivo con salud baja (< 40%).")]
        public bool requireInjuredCrew;
        [Tooltip("Requiere al menos un tripulante vivo con trauma alto (> 50%).")]
        public bool requireHighTraumaCrew;
        [Tooltip("Requiere que al menos un tripulante vivo posea este rasgo.")]
        public bool requireTraitInCrew;
        public TraitId requiredCrewTrait = TraitId.None;

        [Header("Requisitos de Recursos")]
        public bool requireLowFood;
        public int maxFoodThreshold = 4;
        public bool requireHighFood;
        public int minFoodThreshold = 15;
        public bool requireLowMaterials;
        public int maxMaterialsThreshold = 3;
        public bool requireLowIntegrity;
        public float maxIntegrityThreshold = 40f;

        [Header("Requisitos de Entorno y Navegación")]
        public EventNavigationStateRequirement navigationState = EventNavigationStateRequirement.Any;
        [Tooltip("Si es true, este evento pertenece al casco o barquilla del dirigible y se excluye de las expediciones a pie en tierra.")]
        public bool isShipHullEvent;
        public bool requireSpecificBiome;
        public BiomeCategory requiredBiome = BiomeCategory.Forest;
        [Range(0, 4)] public int minThreatTier = 0;
        [Range(0, 4)] public int maxThreatTier = 0;

        [Header("Requisitos de Salas")]
        public bool requiresBuiltRoom;
        public RoomType requiredRoom;

        [Header("Arte Cinematográfico (Expediciones)")]
        [Tooltip("Si está asignado, anula el splash art del bioma al mostrarse este evento (ej. Búnker).")]
        public Sprite splashArtOverride;

        [Header("Opciones")]
        public List<EventOption> options = new List<EventOption>();
    }
}
