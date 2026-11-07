using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Afinidad simple entre tripulantes. Compartir sala acerca o separa a la
    /// pareja según sus rasgos; los amigos suben la moral y los rivales la bajan.
    /// También modula la eficiencia de quien trabaja acompañado.
    /// </summary>
    public static class RelationshipSystem
    {
        private const float MinAffinity = -100f;
        private const float MaxAffinity = 100f;

        public static CrewRelationship GetOrCreate(GameState state, CrewMember a, CrewMember b)
        {
            if (state == null || a == null || b == null || a == b)
                return null;

            foreach (CrewRelationship relationship in state.Relationships)
            {
                if (relationship.Involves(a) && relationship.Involves(b))
                    return relationship;
            }

            CrewRelationship created = new CrewRelationship(a, b);
            state.Relationships.Add(created);
            return created;
        }

        public static float GetAffinity(GameState state, CrewMember a, CrewMember b)
        {
            CrewRelationship relationship = Find(state, a, b);
            return relationship != null ? relationship.Affinity : 0f;
        }

        public static CrewRelationship Find(GameState state, CrewMember a, CrewMember b)
        {
            if (state == null || a == null || b == null || a == b)
                return null;

            foreach (CrewRelationship relationship in state.Relationships)
            {
                if (relationship.Involves(a) && relationship.Involves(b))
                    return relationship;
            }

            return null;
        }

        public static void Adjust(GameState state, CrewMember a, CrewMember b, float delta, List<string> log = null)
        {
            CrewRelationship relationship = GetOrCreate(state, a, b);
            if (relationship == null || Mathf.Approximately(delta, 0f))
                return;

            float before = relationship.Affinity;
            relationship.Affinity = Mathf.Clamp(before + delta, MinAffinity, MaxAffinity);

            if (log == null || Mathf.Approximately(before, relationship.Affinity))
                return;

            float friendThreshold = state.Config.friendThreshold;
            float rivalThreshold = state.Config.rivalThreshold;

            if (before < friendThreshold && relationship.Affinity >= friendThreshold)
                log.Add(Localization.T("log.friends", a.FirstName, b.FirstName));
            else if (before > rivalThreshold && relationship.Affinity <= rivalThreshold)
                log.Add(Localization.T("log.rivals", a.FirstName, b.FirstName));
        }

        /// <summary>
        /// Ajusta la pareja con la afinidad más baja. Se usa para eventos en los
        /// que la tensión estalla entre los tripulantes más distanciados.
        /// </summary>
        public static bool AdjustLowestPair(GameState state, float delta, List<string> log = null)
        {
            List<CrewMember> living = LivingCrew(state);
            if (living.Count < 2 || Mathf.Approximately(delta, 0f))
                return false;

            CrewMember first = null;
            CrewMember second = null;
            float lowest = float.MaxValue;

            for (int i = 0; i < living.Count; i++)
            {
                for (int j = i + 1; j < living.Count; j++)
                {
                    float affinity = GetAffinity(state, living[i], living[j]);
                    if (affinity >= lowest)
                        continue;

                    lowest = affinity;
                    first = living[i];
                    second = living[j];
                }
            }

            if (first == null)
                return false;

            Adjust(state, first, second, delta, log);
            return true;
        }

        public static void ResolveTurn(GameState state, List<string> log)
        {
            Prune(state);

            List<CrewMember> living = LivingCrew(state);

            // 1. La convivencia cambia los vínculos.
            for (int i = 0; i < living.Count; i++)
            {
                for (int j = i + 1; j < living.Count; j++)
                {
                    CrewMember a = living[i];
                    CrewMember b = living[j];
                    if (!ShareRoom(a, b))
                        continue;

                    float delta = state.Config.affinityShareGain
                                  + TraitAffinityDelta(state.Config, a)
                                  + TraitAffinityDelta(state.Config, b);

                    Adjust(state, a, b, delta, log);
                }
            }

            // 2. Los vínculos actuales afectan a la moral del turno siguiente.
            foreach (CrewMember crew in living)
            {
                if (crew.AssignedRoom == null || !crew.AssignedRoom.IsBuilt)
                    continue;

                foreach (CrewMember roommate in crew.AssignedRoom.Workers)
                {
                    if (roommate == null || roommate == crew || !roommate.IsAlive)
                        continue;

                    float affinity = GetAffinity(state, crew, roommate);
                    if (affinity >= state.Config.friendThreshold)
                        crew.Morale += state.Config.friendMoraleBonus;
                    else if (affinity <= state.Config.rivalThreshold)
                        crew.Morale -= state.Config.rivalMoralePenalty;
                }

                crew.ClampValues();
            }
        }

        /// <summary>
        /// Multiplicador de trabajo por llevarse bien (o mal) con los compañeros
        /// de la misma sala. Sin compañeros devuelve 1.
        /// </summary>
        public static float TeamworkMultiplier(GameState state, CrewMember worker)
        {
            if (state == null || worker == null || worker.AssignedRoom == null || !worker.AssignedRoom.IsBuilt)
                return 1f;

            RoomState room = worker.AssignedRoom;
            if (room.Workers.Count < 2)
                return 1f;

            float total = 0f;
            int count = 0;

            foreach (CrewMember roommate in room.Workers)
            {
                if (roommate == null || roommate == worker || !roommate.IsAlive)
                    continue;

                total += GetAffinity(state, worker, roommate);
                count++;
            }

            if (count == 0)
                return 1f;

            float average = total / count / MaxAffinity;
            return Mathf.Clamp(1f + state.Config.affinityWorkBonus * average, 0.5f, 1.5f);
        }

        public static void Prune(GameState state)
        {
            if (state == null)
                return;

            state.Relationships.RemoveAll(relationship =>
                relationship == null
                || relationship.A == null
                || relationship.B == null
                || !relationship.A.IsAlive
                || !relationship.B.IsAlive
                || !state.Crew.Contains(relationship.A)
                || !state.Crew.Contains(relationship.B));
        }

        private static List<CrewMember> LivingCrew(GameState state)
        {
            List<CrewMember> living = new List<CrewMember>();
            if (state == null)
                return living;

            foreach (CrewMember crew in state.Crew)
            {
                if (crew != null && crew.IsAlive)
                    living.Add(crew);
            }

            return living;
        }

        private static bool ShareRoom(CrewMember a, CrewMember b)
        {
            return a != null && b != null
                   && a.AssignedRoom != null
                   && a.AssignedRoom == b.AssignedRoom
                   && a.AssignedRoom.IsBuilt;
        }

        private static float TraitAffinityDelta(GameConfig config, CrewMember crew)
        {
            float delta = 0f;

            if (crew.HasTrait(TraitId.Extrovertido))
                delta += config.affinityExtrovertBonus;
            if (crew.HasTrait(TraitId.Introvertido))
                delta -= config.affinityIntrovertPenalty;
            if (crew.HasTrait(TraitId.Optimista))
                delta += config.affinityOptimistBonus;
            if (crew.HasTrait(TraitId.Pesimista))
                delta -= config.affinityPessimistPenalty;

            return delta;
        }
    }
}
