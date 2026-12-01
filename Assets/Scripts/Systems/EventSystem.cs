using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Elección y resolución de eventos. El rasgo del tripulante implicado
    /// decide qué rama de la opción se aplica; si no hay nadie con ese rasgo,
    /// se usa el desenlace por defecto.
    /// </summary>
    public static partial class EventSystem
    {
        public class EventResolution
        {
            public EventDefinition Definition;
            public EventOption Option;
            public CrewMember Involved;
            public EventOutcome Outcome;
            public CrewMember TargetCrewA;
            public CrewMember TargetCrewB;

            public bool UsedTrait => Involved != null;
        }

        public static bool TryTrigger(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            out EventDefinition triggered)
        {
            return TryTriggerWithPair(state, events, category, out triggered, out _, out _);
        }

        public static bool TryTriggerWithPair(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            out EventDefinition triggered,
            out CrewMember pairA,
            out CrewMember pairB)
        {
            triggered = null;
            pairA = null;
            pairB = null;

            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return false;

            GameConfig config = state.Config;
            if (state.Turn < config.firstEventTurn)
                return false;

            if (state.Turn - state.LastEventTurn < config.eventMinGapTurns)
                return false;

            float eventChance = Mathf.Clamp01(
                config.eventChance + DifficultySystem.GetEventChanceBonus(state));

            if (eventChance <= 0f || Random.value > eventChance)
                return false;

            List<EventDefinition> candidates = BuildCandidates(state, events, category, false);
            if (candidates.Count == 0)
                return false;

            triggered = PickWeighted(candidates, state);
            if (triggered is RelationshipEventDefinition relEvt)
                relEvt.TryFindEligiblePair(state, out pairA, out pairB);

            state.LastEventTurn = state.Turn;
            state.MarkEventTriggered(triggered.eventId, state.Turn);
            return true;
        }

        /// <summary>
        /// Selección centralizada que evalúa todos los eventos elegibles para el turno
        /// (incluyendo Nave, Relaciones, Producción y Mundo en vuelo, o Peligro en tierra).
        /// </summary>
        public static bool TryTriggerTurnEvent(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            out EventDefinition triggered,
            out CrewMember targetA,
            out CrewMember targetB)
        {
            triggered = null;
            targetA = null;
            targetB = null;

            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return false;

            GameConfig config = state.Config;
            if (state.Turn < config.firstEventTurn)
                return false;

            if (state.Turn - state.LastEventTurn < config.eventMinGapTurns)
                return false;

            float eventChance = Mathf.Clamp01(
                config.eventChance + DifficultySystem.GetEventChanceBonus(state));

            if (eventChance <= 0f || Random.value > eventChance)
                return false;

            bool isLanded = state.Map != null && state.Map.IsLanded;
            List<EventDefinition> candidates = new List<EventDefinition>();

            foreach (EventDefinition evt in events)
            {
                if (evt == null) continue;
                if (isLanded)
                {
                    if (evt.category != EventCategory.Danger &&
                        evt.category != EventCategory.Loot &&
                        evt.category != EventCategory.Relationship &&
                        evt.category != EventCategory.Ship)
                        continue;
                }
                else
                {
                    if (evt.category == EventCategory.Loot || evt.category == EventCategory.Danger) continue;
                }

                if (!IsEligible(state, evt, false))
                    continue;

                candidates.Add(evt);
            }

            if (candidates.Count == 0)
                return false;

            triggered = PickWeighted(candidates, state);
            if (triggered is RelationshipEventDefinition relEvt)
                relEvt.TryFindEligiblePair(state, out targetA, out targetB);

            state.LastEventTurn = state.Turn;
            state.MarkEventTriggered(triggered.eventId, state.Turn);
            return true;
        }

        /// <summary>
        /// Elección forzada para saqueo o peligro en tierra. Ignora la
        /// probabilidad y el hueco global, pero respeta requisitos y cooldown.
        /// </summary>
        public static EventDefinition SelectEvent(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            bool ignoreCooldown = false)
        {
            return SelectEventInternal(state, events, category, ignoreCooldown, false);
        }

        /// <summary>
        /// Selección para expediciones a pie en superficie: excluye eventos marcados
        /// para el casco/barquilla del dirigible o exclusivos de vuelo.
        /// </summary>
        public static EventDefinition SelectGroundEvent(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            bool ignoreCooldown = false)
        {
            return SelectEventInternal(state, events, category, ignoreCooldown, true);
        }

        private static EventDefinition SelectEventInternal(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            bool ignoreCooldown,
            bool groundExpeditionOnly)
        {
            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return null;

            List<EventDefinition> candidates = BuildCandidates(state, events, category, ignoreCooldown, groundExpeditionOnly);
            if (candidates.Count == 0)
                return null;

            EventDefinition selected = PickWeighted(candidates, state);
            state.MarkEventTriggered(selected.eventId, state.Turn);
            return selected;
        }

        /// <summary>
        /// Selección con un evento excluido. Se usa en el tutorial para evitar que la
        /// primera expedición caiga en eventos con un abanico de opciones demasiado hostil.
        /// </summary>
        public static EventDefinition SelectEventExcluding(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            string excludedEventId,
            bool ignoreCooldown = false)
        {
            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return null;

            List<EventDefinition> candidates = new List<EventDefinition>();
            foreach (EventDefinition evt in events)
            {
                if (evt == null || evt.category != category)
                    continue;
                if (!string.IsNullOrEmpty(excludedEventId) && evt.eventId == excludedEventId)
                    continue;
                if (!IsEligible(state, evt, ignoreCooldown))
                    continue;

                candidates.Add(evt);
            }

            if (candidates.Count == 0)
                return null;

            EventDefinition selected = PickWeighted(candidates, state);
            state.MarkEventTriggered(selected.eventId, state.Turn);
            return selected;
        }

        public static bool IsEligible(GameState state, EventDefinition evt, bool ignoreCooldown = false)
        {
            if (state == null || evt == null)
                return false;

            if (evt.options == null || evt.options.Count == 0)
                return false;

            // Turnos
            if (state.Turn < evt.minTurn)
                return false;

            if (evt.maxTurn > 0 && state.Turn > evt.maxTurn)
                return false;

            // One-Shot
            if (evt.isOneShot && state.GetLastEventTurn(evt.eventId) > -900)
                return false;

            // Cooldown
            if (!ignoreCooldown
                && state.Turn - state.GetLastEventTurn(evt.eventId) < evt.cooldownTurns)
            {
                return false;
            }

            // Tripulación viva mín / máx
            if (state.LivingCrewCount < Mathf.Max(1, evt.minLivingCrew))
                return false;

            if (evt.maxLivingCrew > 0 && state.LivingCrewCount > evt.maxLivingCrew)
                return false;

            // Condiciones de Tripulación
            if (evt.requireInjuredCrew)
            {
                bool hasInjured = false;
                foreach (var c in state.Crew)
                {
                    if (c != null && c.IsAlive && c.Health < 40f)
                    {
                        hasInjured = true;
                        break;
                    }
                }
                if (!hasInjured) return false;
            }

            if (evt.requireHighTraumaCrew)
            {
                bool hasTrauma = false;
                foreach (var c in state.Crew)
                {
                    if (c != null && c.IsAlive && c.Trauma > 50f)
                    {
                        hasTrauma = true;
                        break;
                    }
                }
                if (!hasTrauma) return false;
            }

            if (evt.requireTraitInCrew && evt.requiredCrewTrait != TraitId.None)
            {
                bool hasTrait = false;
                foreach (var c in state.Crew)
                {
                    if (c != null && c.IsAlive && c.HasTrait(evt.requiredCrewTrait))
                    {
                        hasTrait = true;
                        break;
                    }
                }
                if (!hasTrait) return false;
            }

            // Umbrales de Recursos
            if (evt.requireLowFood && state.Food > evt.maxFoodThreshold)
                return false;

            if (evt.requireHighFood && state.Food < evt.minFoodThreshold)
                return false;

            if (evt.requireLowMaterials && state.Materials > evt.maxMaterialsThreshold)
                return false;

            if (evt.requireLowIntegrity && state.Integrity > evt.maxIntegrityThreshold)
                return false;

            // Navegación y Vuelo
            if (evt.navigationState == EventNavigationStateRequirement.OnlyWhileFlying)
            {
                if (state.Map != null && state.Map.IsLanded)
                    return false;
            }
            else if (evt.navigationState == EventNavigationStateRequirement.OnlyWhileLanded)
            {
                if (state.Map != null && !state.Map.IsLanded)
                    return false;
            }

            // Nivel de Amenaza (Tier)
            int threatTier = DifficultySystem.GetTier(state);
            if (threatTier < evt.minThreatTier)
                return false;

            if (evt.maxThreatTier > 0 && threatTier > evt.maxThreatTier)
                return false;

            // Bioma requerido
            if (evt.requireSpecificBiome && state.Map != null && state.MapNodes != null)
            {
                int nodeIdx = state.Map.CurrentNodeIndex;
                if (nodeIdx >= 0 && nodeIdx < state.MapNodes.Count)
                {
                    MapNodeDefinition node = state.MapNodes[nodeIdx];
                    if (node == null || node.biome == null || node.biome.category != evt.requiredBiome)
                        return false;
                }
            }

            // Salas requeridas
            if (evt.requiresBuiltRoom && !state.HasBuiltRoom(evt.requiredRoom))
                return false;

            // Giros de Relaciones
            if (evt is RelationshipEventDefinition relEvt)
            {
                if (!relEvt.TryFindEligiblePair(state, out _, out _))
                    return false;
            }

            return true;
        }

        private static List<EventDefinition> BuildCandidates(
            GameState state,
            IReadOnlyList<EventDefinition> events,
            EventCategory category,
            bool ignoreCooldown,
            bool groundExpeditionOnly = false)
        {
            List<EventDefinition> candidates = new List<EventDefinition>();

            foreach (EventDefinition evt in events)
            {
                if (evt == null || evt.category != category)
                    continue;

                if (groundExpeditionOnly && !IsEligibleForGroundExpedition(evt))
                    continue;

                if (!IsEligible(state, evt, ignoreCooldown))
                    continue;

                candidates.Add(evt);
            }

            return candidates;
        }

        public static bool IsEligibleForGroundExpedition(EventDefinition evt)
        {
            if (evt == null || evt.isShipHullEvent)
                return false;

            if (evt.navigationState == EventNavigationStateRequirement.OnlyWhileFlying)
                return false;

            string desc = ((evt.descriptionEnglish ?? string.Empty) + " " + (evt.descriptionSpanish ?? string.Empty)).ToLowerInvariant();
            if (desc.Contains("beneath the gondola") || desc.Contains("lower rigging") || desc.Contains("hull ribs"))
                return false;

            return true;
        }

        private static EventDefinition PickWeighted(List<EventDefinition> candidates, GameState state = null)
        {
            float totalWeight = 0f;
            foreach (EventDefinition evt in candidates)
            {
                float w = Mathf.Max(0.01f, evt.weight);
                if (evt is RelationshipEventDefinition relEvt && state != null)
                {
                    if (relEvt.TryFindEligiblePair(state, out CrewMember a, out CrewMember b))
                        w = relEvt.CalculateDynamicWeight(state, a, b);
                }
                totalWeight += w;
            }

            float roll = Random.value * totalWeight;
            foreach (EventDefinition evt in candidates)
            {
                float w = Mathf.Max(0.01f, evt.weight);
                if (evt is RelationshipEventDefinition relEvt && state != null)
                {
                    if (relEvt.TryFindEligiblePair(state, out CrewMember a, out CrewMember b))
                        w = relEvt.CalculateDynamicWeight(state, a, b);
                }

                roll -= w;
                if (roll > 0f)
                    continue;

                return evt;
            }

            return candidates[candidates.Count - 1];
        }

    }
}
