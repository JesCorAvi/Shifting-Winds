using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Elección y resolución de eventos. El rasgo del tripulante implicado
    /// decide qué rama de la opción se aplica; si no hay nadie con ese rasgo,
    /// se usa el desenlace por defecto.
    /// </summary>
    public static class EventSystem
    {
        public class EventResolution
        {
            public EventDefinition Definition;
            public EventOption Option;
            public CrewMember Involved;
            public EventOutcome Outcome;

            public bool UsedTrait => Involved != null;
        }

        public static bool TryTrigger(GameState state, IReadOnlyList<EventDefinition> events, out EventDefinition triggered)
        {
            triggered = null;

            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return false;

            GameConfig config = state.Config;
            if (state.Turn < config.firstEventTurn)
                return false;

            if (state.Turn - state.LastEventTurn < config.eventMinGapTurns)
                return false;

            if (config.eventChance <= 0f || Random.value > config.eventChance)
                return false;

            List<EventDefinition> candidates = new List<EventDefinition>();
            float totalWeight = 0f;

            foreach (EventDefinition evt in events)
            {
                if (!IsEligible(state, evt))
                    continue;

                candidates.Add(evt);
                totalWeight += Mathf.Max(0.01f, evt.weight);
            }

            if (candidates.Count == 0)
                return false;

            float roll = Random.value * totalWeight;
            foreach (EventDefinition evt in candidates)
            {
                roll -= Mathf.Max(0.01f, evt.weight);
                if (roll > 0f)
                    continue;

                triggered = evt;
                break;
            }

            if (triggered == null)
                triggered = candidates[candidates.Count - 1];

            state.LastEventTurn = state.Turn;
            state.MarkEventTriggered(triggered.eventId, state.Turn);
            return true;
        }

        public static bool IsEligible(GameState state, EventDefinition evt)
        {
            if (state == null || evt == null)
                return false;

            if (evt.options == null || evt.options.Count == 0)
                return false;

            if (state.Turn < evt.minTurn)
                return false;

            if (state.Turn - state.GetLastEventTurn(evt.eventId) < evt.cooldownTurns)
                return false;

            if (state.LivingCrewCount < Mathf.Max(1, evt.minLivingCrew))
                return false;

            if (evt.requiresBuiltRoom && !state.HasBuiltRoom(evt.requiredRoom))
                return false;

            return true;
        }

        public static bool CanChooseOption(GameState state, EventOption option)
        {
            if (state == null || option == null)
                return false;

            if (option.requiresFreeBed)
            {
                if (state.LivingCrewCount >= state.CrewCapacity)
                    return false;

                if (!state.HasRecruitAvailable)
                    return false;
            }

            return true;
        }

        public static CrewMember FindInvolvedCrew(GameState state, EventOption option)
        {
            if (state == null || option == null || option.requiredTrait == TraitId.None)
                return null;

            foreach (CrewMember crew in state.Crew)
            {
                if (crew != null && crew.IsAlive && crew.HasTrait(option.requiredTrait))
                    return crew;
            }

            return null;
        }

        public static EventResolution Resolve(GameState state, EventDefinition evt, int optionIndex, List<string> log)
        {
            if (state == null || evt == null || evt.options == null
                || optionIndex < 0 || optionIndex >= evt.options.Count)
            {
                return null;
            }

            EventOption option = evt.options[optionIndex];
            if (!CanChooseOption(state, option))
                return null;

            CrewMember involved = FindInvolvedCrew(state, option);
            EventOutcome outcome = involved != null && option.traitOutcome != null
                ? option.traitOutcome
                : option.defaultOutcome;

            if (outcome == null)
                outcome = new EventOutcome();

            ApplyOutcome(state, outcome, involved, log);

            EventResolution resolution = new EventResolution
            {
                Definition = evt,
                Option = option,
                Involved = involved,
                Outcome = outcome
            };

            if (log != null)
            {
                string text = Localization.T(outcome.textKey, involved != null ? involved.FirstName : string.Empty);
                log.Add(Localization.T("log.event_result", text));

                string effects = DescribeEffects(outcome, involved);
                if (!string.IsNullOrEmpty(effects))
                    log.Add(effects);
            }

            return resolution;
        }

        public static string DescribeEffects(EventOutcome outcome, CrewMember involved)
        {
            if (outcome == null)
                return string.Empty;

            List<string> parts = new List<string>();

            AddResource(parts, "event.effect.food", outcome.food);
            AddResource(parts, "event.effect.materials", outcome.materials);
            AddResource(parts, "event.effect.integrity", outcome.integrity);

            AddGroupEffect(parts, "event.stat.morale", outcome.groupMorale);
            AddGroupEffect(parts, "event.stat.health", outcome.groupHealth);
            AddGroupEffect(parts, "event.stat.energy", outcome.groupEnergy);
            AddGroupEffect(parts, "event.stat.trauma", outcome.groupTrauma);

            if (involved != null)
            {
                AddInvolvedEffect(parts, involved, "event.stat.morale", outcome.involvedMorale);
                AddInvolvedEffect(parts, involved, "event.stat.health", outcome.involvedHealth);
                AddInvolvedEffect(parts, involved, "event.stat.energy", outcome.involvedEnergy);
                AddInvolvedEffect(parts, involved, "event.stat.trauma", outcome.involvedTrauma);
            }

            if (Mathf.Abs(outcome.lowestPairAffinity) > 0.01f)
                parts.Add(Localization.T("event.effect.affinity", Signed(outcome.lowestPairAffinity)));

            if (outcome.recruit)
                parts.Add(Localization.T("event.effect.recruit"));

            return string.Join("  ·  ", parts);
        }

        private static void ApplyOutcome(GameState state, EventOutcome outcome, CrewMember involved, List<string> log)
        {
            state.Food = Mathf.Max(0, state.Food + outcome.food);
            state.Materials = Mathf.Max(0, state.Materials + outcome.materials);
            state.Integrity = Mathf.Clamp(
                state.Integrity + outcome.integrity,
                0f,
                state.Config.maxIntegrity);

            foreach (CrewMember crew in state.Crew)
            {
                if (crew == null || !crew.IsAlive)
                    continue;

                crew.Morale += outcome.groupMorale;
                crew.Health += outcome.groupHealth;
                crew.Energy += outcome.groupEnergy;
                crew.Trauma += outcome.groupTrauma;
                crew.ClampValues();
            }

            if (involved != null && involved.IsAlive)
            {
                involved.Morale += outcome.involvedMorale;
                involved.Health += outcome.involvedHealth;
                involved.Energy += outcome.involvedEnergy;
                involved.Trauma += outcome.involvedTrauma;
                involved.ClampValues();
            }

            if (outcome.recruit)
            {
                state.TryRecruitNext(out string recruitMessage);
                if (!string.IsNullOrEmpty(recruitMessage) && log != null)
                    log.Add(recruitMessage);
            }

            if (Mathf.Abs(outcome.lowestPairAffinity) > 0.01f)
                RelationshipSystem.AdjustLowestPair(state, outcome.lowestPairAffinity, log);

            state.CleanupDeadCrew(log);
            state.CheckGameOver();

            if (state.IsGameOver && log != null)
                log.Add(state.GameOverReason);
        }

        private static void AddResource(List<string> parts, string key, float value)
        {
            if (Mathf.Abs(value) < 0.01f)
                return;

            parts.Add(Localization.T(key, Signed(value)));
        }

        private static void AddGroupEffect(List<string> parts, string statKey, float value)
        {
            if (Mathf.Abs(value) < 0.01f)
                return;

            parts.Add(Localization.T(
                "event.effect.group",
                Localization.T(statKey),
                Signed(value)));
        }

        private static void AddInvolvedEffect(List<string> parts, CrewMember involved, string statKey, float value)
        {
            if (Mathf.Abs(value) < 0.01f)
                return;

            parts.Add(Localization.T(
                "event.effect.involved",
                involved.FirstName,
                Localization.T(statKey),
                Signed(value)));
        }

        private static string Signed(float value)
        {
            return value.ToString("+0.#;-0.#;0");
        }
    }
}
