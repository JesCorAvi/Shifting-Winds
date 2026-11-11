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
                    if (evt.category != EventCategory.Danger) continue;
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
            if (state == null || state.IsGameOver || events == null || events.Count == 0)
                return null;

            List<EventDefinition> candidates = BuildCandidates(state, events, category, ignoreCooldown);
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
            bool ignoreCooldown)
        {
            List<EventDefinition> candidates = new List<EventDefinition>();

            foreach (EventDefinition evt in events)
            {
                if (evt == null || evt.category != category)
                    continue;

                if (!IsEligible(state, evt, ignoreCooldown))
                    continue;

                candidates.Add(evt);
            }

            return candidates;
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

            if (option.requiredFood > 0 && state.Food < option.requiredFood)
                return false;

            if (option.requiredMaterials > 0 && state.Materials < option.requiredMaterials)
                return false;

            if (option.requiredStat != CrewStatType.None)
            {
                bool hasStat = false;
                foreach (CrewMember c in state.Crew)
                {
                    if (c == null || !c.IsAlive) continue;
                    int statVal = 0;
                    switch (option.requiredStat)
                    {
                        case CrewStatType.Strength: statVal = c.Strength; break;
                        case CrewStatType.Intelligence: statVal = c.Intelligence; break;
                        case CrewStatType.Faith: statVal = c.Faith; break;
                    }
                    if (statVal >= option.minStatValue)
                    {
                        hasStat = true;
                        break;
                    }
                }
                if (!hasStat) return false;
            }

            return true;
        }

        public static CrewMember FindInvolvedCrew(
            GameState state,
            EventOption option,
            IReadOnlyList<CrewMember> candidates = null)
        {
            if (state == null || option == null || option.requiredTrait == TraitId.None)
                return null;

            IReadOnlyList<CrewMember> pool = candidates ?? state.Crew;
            foreach (CrewMember crew in pool)
            {
                if (crew != null && crew.IsAlive && crew.HasTrait(option.requiredTrait))
                    return crew;
            }

            return null;
        }

        public static EventResolution Resolve(
            GameState state,
            EventDefinition evt,
            int optionIndex,
            List<string> log,
            IReadOnlyList<CrewMember> party = null,
            IReadOnlyList<CrewMember> candidateCrew = null)
        {
            return Resolve(state, evt, optionIndex, log, party, candidateCrew, null, null);
        }

        public static EventResolution Resolve(
            GameState state,
            EventDefinition evt,
            int optionIndex,
            List<string> log,
            IReadOnlyList<CrewMember> party,
            IReadOnlyList<CrewMember> candidateCrew,
            CrewMember pairA,
            CrewMember pairB)
        {
            if (state == null || evt == null || evt.options == null
                || optionIndex < 0 || optionIndex >= evt.options.Count)
            {
                return null;
            }

            EventOption option = evt.options[optionIndex];
            if (!CanChooseOption(state, option))
                return null;

            // Consumir costes de la opción
            if (option.requiredFood > 0)
                state.Food = Mathf.Max(0, state.Food - option.requiredFood);

            if (option.requiredMaterials > 0)
                state.Materials = Mathf.Max(0, state.Materials - option.requiredMaterials);

            CrewMember involved = FindInvolvedCrew(state, option, candidateCrew);

            EventOutcome outcome;
            if (option.hasSuccessChance)
            {
                float roll = Random.Range(0f, 100f);
                bool success = roll <= option.successChancePercent;
                if (success)
                {
                    outcome = involved != null && option.traitOutcome != null
                        ? option.traitOutcome
                        : option.defaultOutcome;
                }
                else
                {
                    outcome = option.failureOutcome != null ? option.failureOutcome : option.defaultOutcome;
                }
            }
            else
            {
                outcome = involved != null && option.traitOutcome != null
                    ? option.traitOutcome
                    : option.defaultOutcome;
            }

            if (outcome == null)
                outcome = new EventOutcome();

            ApplyOutcome(state, outcome, involved, party, log, pairA, pairB);

            EventResolution resolution = new EventResolution
            {
                Definition = evt,
                Option = option,
                Involved = involved,
                Outcome = outcome,
                TargetCrewA = pairA,
                TargetCrewB = pairB
            };

            if (log != null)
            {
                string text = outcome.GetText(involved != null ? involved.FirstName : string.Empty);
                if (string.IsNullOrEmpty(text))
                    text = Localization.T(outcome.textKey, involved != null ? involved.FirstName : string.Empty);
                log.Add(Localization.T("log.event_result", text));

                string effects = DescribeEffects(outcome, involved, pairA, pairB);
                if (!string.IsNullOrEmpty(effects))
                    log.Add(effects);
            }

            return resolution;
        }

        public static string DescribeEffects(EventOutcome outcome)
        {
            return DescribeEffects(outcome, null, null, null);
        }

        public static string DescribeEffects(EventOutcome outcome, CrewMember involved)
        {
            return DescribeEffects(outcome, involved, null, null);
        }

        public static string DescribeEffects(EventOutcome outcome, CrewMember involved, CrewMember pairA, CrewMember pairB)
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
            AddGroupEffect(parts, "event.stat.hunger", outcome.groupHunger);

            AddPartyEffect(parts, "event.stat.morale", outcome.partyMorale);
            AddPartyEffect(parts, "event.stat.health", outcome.partyHealth);
            AddPartyEffect(parts, "event.stat.energy", outcome.partyEnergy);
            AddPartyEffect(parts, "event.stat.trauma", outcome.partyTrauma);

            if (involved != null)
            {
                AddInvolvedEffect(parts, involved, "event.stat.morale", outcome.involvedMorale);
                AddInvolvedEffect(parts, involved, "event.stat.health", outcome.involvedHealth);
                AddInvolvedEffect(parts, involved, "event.stat.energy", outcome.involvedEnergy);
                AddInvolvedEffect(parts, involved, "event.stat.trauma", outcome.involvedTrauma);
                AddInvolvedEffect(parts, involved, "event.stat.hunger", outcome.involvedHunger);

                if (outcome.killInvolved)
                    parts.Add(Localization.T("event.effect.crew_killed", involved.FirstName));

                if (outcome.grantTraitToInvolved && outcome.traitToGrant != TraitId.None)
                    parts.Add(Localization.T("event.effect.trait_granted", involved.FirstName, Localization.T($"trait.{outcome.traitToGrant.ToString().ToLower()}.name")));

                if (outcome.removeTraitFromInvolved && outcome.traitToRemove != TraitId.None)
                    parts.Add(Localization.T("event.effect.trait_removed", involved.FirstName, Localization.T($"trait.{outcome.traitToRemove.ToString().ToLower()}.name")));
            }
            else if (outcome.killRandomCrew)
            {
                parts.Add(Localization.T("event.effect.random_killed"));
            }

            if (outcome.travelTurnsDelta != 0)
                parts.Add(Localization.T("event.effect.travel_turns", Signed(outcome.travelTurnsDelta)));

            if (outcome.forceWindShift)
                parts.Add(Localization.T("event.effect.wind_shift"));

            if (outcome.damageRandomRoom)
                parts.Add(Localization.T("event.effect.room_damaged", Localization.T("ui.event.random_room")));
            else if (outcome.targetRoomDamage)
                parts.Add(Localization.T("event.effect.room_damaged", Localization.RoomName(outcome.roomToDamage)));

            if (Mathf.Abs(outcome.pairMorale) > 0.01f)
                parts.Add(Localization.T("event.effect.pair_stat", Localization.T("event.stat.morale"), Signed(outcome.pairMorale)));

            if (Mathf.Abs(outcome.pairHealth) > 0.01f)
                parts.Add(Localization.T("event.effect.pair_stat", Localization.T("event.stat.health"), Signed(outcome.pairHealth)));

            if (Mathf.Abs(outcome.pairEnergy) > 0.01f)
                parts.Add(Localization.T("event.effect.pair_stat", Localization.T("event.stat.energy"), Signed(outcome.pairEnergy)));

            if (Mathf.Abs(outcome.lowestPairAffinity) > 0.01f)
                parts.Add(Localization.T("event.effect.affinity", Signed(outcome.lowestPairAffinity)));

            if (outcome.applyDrasticRelationshipChange)
            {
                if (outcome.forceRelationshipTier)
                {
                    string tierKey = $"ui.relations.{outcome.targetRelationshipTier.ToString().ToLower()}";
                    string tierName = Localization.T(tierKey);
                    parts.Add(Localization.T("event.effect.force_tier", tierName));
                }
                else if (Mathf.Abs(outcome.relationshipAffinityDelta) > 0.01f)
                {
                    parts.Add(Localization.T("event.effect.pair_affinity", Signed(outcome.relationshipAffinityDelta)));
                }
            }

            if (outcome.recruit)
                parts.Add(Localization.T("event.effect.recruit"));

            return string.Join("  ·  ", parts);
        }

        private static void ApplyOutcome(
            GameState state,
            EventOutcome outcome,
            CrewMember involved,
            IReadOnlyList<CrewMember> party,
            List<string> log,
            CrewMember pairA = null,
            CrewMember pairB = null)
        {
            state.Food = Mathf.Max(0, state.Food + outcome.food);
            state.Materials = Mathf.Max(0, state.Materials + outcome.materials);
            state.Integrity = Mathf.Clamp(
                state.Integrity + outcome.integrity,
                0f,
                state.Config.maxIntegrity);

            // Modificadores de grupo
            foreach (CrewMember crew in state.Crew)
            {
                if (crew == null || !crew.IsAlive)
                    continue;

                crew.Morale += outcome.groupMorale;
                crew.Health += outcome.groupHealth;
                crew.Energy += outcome.groupEnergy;
                crew.Trauma += outcome.groupTrauma;
                crew.Hunger += outcome.groupHunger;
                crew.ClampValues();
            }

            // Tripulante implicado
            if (involved != null && involved.IsAlive)
            {
                involved.Morale += outcome.involvedMorale;
                involved.Health += outcome.involvedHealth;
                involved.Energy += outcome.involvedEnergy;
                involved.Trauma += outcome.involvedTrauma;
                involved.Hunger += outcome.involvedHunger;
                involved.ClampValues();

                if (outcome.grantTraitToInvolved && outcome.traitToGrant != TraitId.None)
                {
                    if (involved.AddTrait(outcome.traitToGrant, state.Database))
                    {
                        string tName = Localization.T($"trait.{outcome.traitToGrant.ToString().ToLower()}.name");
                        log?.Add(Localization.T("event.effect.trait_granted", involved.FirstName, tName));
                    }
                }

                if (outcome.removeTraitFromInvolved && outcome.traitToRemove != TraitId.None)
                {
                    if (involved.RemoveTrait(outcome.traitToRemove))
                    {
                        string tName = Localization.T($"trait.{outcome.traitToRemove.ToString().ToLower()}.name");
                        log?.Add(Localization.T("event.effect.trait_removed", involved.FirstName, tName));
                    }
                }

                if (outcome.killInvolved)
                {
                    involved.Health = 0f;
                    log?.Add(Localization.T("event.effect.crew_killed", involved.FirstName));
                }
            }

            // Muerte aleatoria
            if (outcome.killRandomCrew)
            {
                List<CrewMember> aliveCrew = state.Crew.FindAll(c => c != null && c.IsAlive && c != involved);
                if (aliveCrew.Count == 0) aliveCrew = state.Crew.FindAll(c => c != null && c.IsAlive);
                if (aliveCrew.Count > 0)
                {
                    CrewMember victim = aliveCrew[Random.Range(0, aliveCrew.Count)];
                    victim.Health = 0f;
                    log?.Add(Localization.T("event.effect.crew_killed", victim.FirstName));
                }
            }

            // Pareja implicada
            if (pairA != null && pairA.IsAlive)
            {
                pairA.Morale += outcome.pairMorale;
                pairA.Health += outcome.pairHealth;
                pairA.Energy += outcome.pairEnergy;
                pairA.ClampValues();
            }
            if (pairB != null && pairB.IsAlive)
            {
                pairB.Morale += outcome.pairMorale;
                pairB.Health += outcome.pairHealth;
                pairB.Energy += outcome.pairEnergy;
                pairB.ClampValues();
            }

            // Partida de saqueo
            if (party != null)
            {
                foreach (CrewMember looter in party)
                {
                    if (looter == null || !looter.IsAlive || !state.Crew.Contains(looter))
                        continue;

                    looter.Morale += outcome.partyMorale;
                    looter.Health += outcome.partyHealth;
                    looter.Energy += outcome.partyEnergy;
                    looter.Trauma += outcome.partyTrauma;
                    looter.ClampValues();
                }
            }

            // Navegación: Modificar turnos de viaje
            if (outcome.travelTurnsDelta != 0 && state.Map != null && state.Map.IsTraveling && state.Map.Travel != null)
            {
                state.Map.Travel.TurnsRemaining = Mathf.Max(1, state.Map.Travel.TurnsRemaining + outcome.travelTurnsDelta);
                log?.Add(Localization.T("event.effect.travel_turns", Signed(outcome.travelTurnsDelta)));
            }

            // Vientos: Forzar cambio de corriente
            if (outcome.forceWindShift && state.Map != null)
            {
                List<WindPatternDefinition> patterns = WindSystem.GetPatterns(state);
                if (patterns != null && patterns.Count > 1)
                {
                    state.Map.WindPatternIndex = (state.Map.WindPatternIndex + 1) % patterns.Count;
                    state.Map.TurnsUntilWindShift = Random.Range(3, 6);
                    state.Map.WindShiftOccurredThisTurn = true;
                    WindPatternDefinition newPattern = WindSystem.GetActivePattern(state);
                    if (newPattern != null)
                    {
                        state.Map.LastShiftPatternName = newPattern.patternName;
                        state.Map.LastShiftSubtitle = newPattern.dramaticSubtitle;
                        log?.Add(Localization.T("log.wind_shift", newPattern.patternName));
                    }
                }
            }

            // Daño a salas del barco
            if (outcome.damageRandomRoom)
            {
                List<RoomState> built = state.Rooms.FindAll(r => r != null && r.IsBuilt && r.Definition.type != RoomType.Helm && r.Definition.type != RoomType.Beds);
                if (built.Count > 0)
                {
                    RoomState target = built[Random.Range(0, built.Count)];
                    string rName = target.DisplayName;
                    target.Dismantle();
                    log?.Add(Localization.T("event.effect.room_damaged", rName));
                }
            }
            else if (outcome.targetRoomDamage)
            {
                RoomState target = state.Rooms.Find(r => r != null && r.IsBuilt && r.Definition.type == outcome.roomToDamage);
                if (target != null)
                {
                    string rName = target.DisplayName;
                    target.Dismantle();
                    log?.Add(Localization.T("event.effect.room_damaged", rName));
                }
            }

            // Reclutamiento
            if (outcome.recruit)
            {
                state.TryRecruitNext(out string recruitMessage);
                if (!string.IsNullOrEmpty(recruitMessage) && log != null)
                    log.Add(recruitMessage);
            }

            // Ajuste de pareja más baja
            if (Mathf.Abs(outcome.lowestPairAffinity) > 0.01f)
                RelationshipSystem.AdjustLowestPair(state, outcome.lowestPairAffinity, log);

            // Giros drásticos de relaciones
            if (outcome.applyDrasticRelationshipChange)
            {
                CrewMember tA = pairA;
                CrewMember tB = pairB;

                if ((tA == null || tB == null) && state.Crew != null && state.Crew.Count >= 2)
                {
                    tA = state.Crew[0];
                    tB = state.Crew[1];
                }

                if (tA != null && tB != null && tA.IsAlive && tB.IsAlive)
                {
                    if (outcome.forceRelationshipTier)
                    {
                        RelationshipSystem.ForceTier(
                            state, tA, tB,
                            outcome.targetRelationshipTier,
                            outcome.forcedExactAffinity,
                            log);
                    }
                    else if (Mathf.Abs(outcome.relationshipAffinityDelta) > 0.01f)
                    {
                        RelationshipSystem.Adjust(state, tA, tB, outcome.relationshipAffinityDelta, log);
                    }
                }
            }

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

        private static void AddPartyEffect(List<string> parts, string statKey, float value)
        {
            if (Mathf.Abs(value) < 0.01f)
                return;

            parts.Add(Localization.T(
                "event.effect.party",
                Localization.T(statKey),
                Signed(value)));
        }

        private static string Signed(float value)
        {
            return value.ToString("+0.#;-0.#;0");
        }
    }
}
