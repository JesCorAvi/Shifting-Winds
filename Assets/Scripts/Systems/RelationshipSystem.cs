using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema dinámico de relaciones personales y química de convivencia.
    /// La convivencia en una misma sala desencadena interacciones con azar ponderado
    /// según la matriz interna de afinidad entre rasgos.
    /// Modula la producción (buffs/debuffs) y la moral de la tripulación en base a 5 estados.
    /// </summary>
    public static class RelationshipSystem
    {
        public const float MinAffinity = -100f;
        public const float MaxAffinity = 100f;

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

        public static RelationshipTier GetTier(GameState state, CrewMember a, CrewMember b)
        {
            CrewRelationship relationship = Find(state, a, b);
            return relationship != null ? relationship.GetTier(state != null ? state.Config : null) : RelationshipTier.Neutral;
        }

        public static void Adjust(GameState state, CrewMember a, CrewMember b, float delta, List<string> log = null)
        {
            CrewRelationship relationship = GetOrCreate(state, a, b);
            if (relationship == null || Mathf.Approximately(delta, 0f))
                return;

            GameConfig config = state != null ? state.Config : null;
            RelationshipTier beforeTier = relationship.GetTier(config);
            float before = relationship.Affinity;

            relationship.Affinity = Mathf.Clamp(before + delta, MinAffinity, MaxAffinity);
            RelationshipTier afterTier = relationship.GetTier(config);

            if (log == null || beforeTier == afterTier)
                return;

            switch (afterTier)
            {
                case RelationshipTier.Love:
                    log.Add(Localization.T("log.relations.love", a.FirstName, b.FirstName));
                    break;
                case RelationshipTier.Friendship:
                    log.Add(Localization.T("log.relations.friends", a.FirstName, b.FirstName));
                    break;
                case RelationshipTier.Rivalry:
                    log.Add(Localization.T("log.relations.rivals", a.FirstName, b.FirstName));
                    break;
                case RelationshipTier.Enemies:
                    log.Add(Localization.T("log.relations.enemies", a.FirstName, b.FirstName));
                    break;
                case RelationshipTier.Neutral:
                    log.Add(Localization.T("log.relations.neutral", a.FirstName, b.FirstName));
                    break;
            }
        }

        /// <summary>
        /// Establece directamente un valor exacto de afinidad entre dos tripulantes.
        /// </summary>
        public static void SetAffinity(GameState state, CrewMember a, CrewMember b, float exactAffinity, List<string> log = null)
        {
            CrewRelationship relationship = GetOrCreate(state, a, b);
            if (relationship == null)
                return;

            float delta = exactAffinity - relationship.Affinity;
            Adjust(state, a, b, delta, log);
        }

        /// <summary>
        /// Fuerza un salto directo al estado especificado (Love, Friendship, Neutral, Rivalry, Enemies).
        /// </summary>
        public static void ForceTier(GameState state, CrewMember a, CrewMember b, RelationshipTier targetTier, float exactAffinity = 0f, List<string> log = null)
        {
            GameConfig config = state != null ? state.Config : null;
            float targetValue = exactAffinity;

            if (Mathf.Approximately(exactAffinity, 0f))
            {
                float loveTh = config != null ? config.loveThreshold : 50f;
                float friendTh = config != null ? config.friendThreshold : 15f;
                float rivalTh = config != null ? config.rivalThreshold : -15f;
                float enemyTh = config != null ? config.enemyThreshold : -50f;

                switch (targetTier)
                {
                    case RelationshipTier.Love:
                        targetValue = Mathf.Min(loveTh + 15f, MaxAffinity);
                        break;
                    case RelationshipTier.Friendship:
                        targetValue = (friendTh + loveTh) / 2f;
                        break;
                    case RelationshipTier.Neutral:
                        targetValue = 0f;
                        break;
                    case RelationshipTier.Rivalry:
                        targetValue = (rivalTh + enemyTh) / 2f;
                        break;
                    case RelationshipTier.Enemies:
                        targetValue = Mathf.Max(enemyTh - 15f, MinAffinity);
                        break;
                }
            }

            SetAffinity(state, a, b, targetValue, log);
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

        /// <summary>
        /// Interacciones sociales continuas: cada cierto intervalo, las parejas que comparten
        /// sala tiran azar según la matriz de compatibilidad de rasgos. Pueden acercar o
        /// enfriar la relación, permitiendo que surjan rivalidades de forma natural en
        /// tiempo real, no solo mediante eventos narrativos.
        /// </summary>
        public static void UpdateContinuousInteractions(GameState state, GameConfig config, float dt)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            float interval = Mathf.Max(5f, config.relationshipInteractionIntervalSeconds);
            state.RelationshipInteractionTimer += dt;
            if (state.RelationshipInteractionTimer < interval)
                return;

            state.RelationshipInteractionTimer = 0f;

            List<CrewMember> living = LivingCrew(state);
            if (living.Count < 2)
                return;

            TraitCompatibilityMatrix matrix = state.Database != null ? state.Database.traitCompatibility : null;

            for (int i = 0; i < living.Count; i++)
            {
                CrewMember a = living[i];
                if (!IsSociallyAvailable(a))
                    continue;

                for (int j = i + 1; j < living.Count; j++)
                {
                    CrewMember b = living[j];
                    if (!IsSociallyAvailable(b) || !ShareRoom(a, b))
                        continue;

                    float synergy = matrix != null
                        ? matrix.EvaluateSynergy(a, b)
                        : TraitAffinityDelta(config, a) + TraitAffinityDelta(config, b);

                    float positiveChance = Mathf.Clamp(
                        config.basePositiveInteractionChance + synergy * config.traitSynergyWeight,
                        0.05f, 0.95f);

                    float delta;
                    if (Random.value < positiveChance)
                        delta = Random.Range(config.minInteractionGain, config.maxInteractionGain);
                    else
                        delta = -Random.Range(config.minInteractionLoss, config.maxInteractionLoss);

                    Adjust(state, a, b, delta);
                }
            }
        }

        private static bool IsSociallyAvailable(CrewMember crew)
        {
            return crew != null && crew.IsAlive && !crew.IsOnExpedition && !crew.IsImprisoned && !crew.IsFighting;
        }

        public static void ResolveTurn(GameState state, List<string> log)
        {
            Prune(state);

            List<CrewMember> living = LivingCrew(state);
            GameConfig config = state != null ? state.Config : null;
            TraitCompatibilityMatrix matrix = (state != null && state.Database != null) ? state.Database.traitCompatibility : null;

            // 1. La convivencia en una sala compartida desencadena interacción con azar ponderado
            for (int i = 0; i < living.Count; i++)
            {
                for (int j = i + 1; j < living.Count; j++)
                {
                    CrewMember a = living[i];
                    CrewMember b = living[j];
                    if (!ShareRoom(a, b))
                        continue;

                    float synergy = 0f;
                    if (matrix != null)
                    {
                        synergy = matrix.EvaluateSynergy(a, b);
                    }
                    else
                    {
                        // Fallback heurístico si no hay asset de matriz asignado
                        synergy = TraitAffinityDelta(config, a) + TraitAffinityDelta(config, b);
                    }

                    float baseChance = config != null ? config.basePositiveInteractionChance : 0.50f;
                    float weight = config != null ? config.traitSynergyWeight : 0.10f;
                    float positiveChance = Mathf.Clamp(baseChance + (synergy * weight), 0.05f, 0.95f);

                    float roll = Random.value;
                    float delta;

                    if (roll < positiveChance)
                    {
                        float minGain = config != null ? config.minInteractionGain : 2f;
                        float maxGain = config != null ? config.maxInteractionGain : 6f;
                        delta = Random.Range(minGain, maxGain);
                    }
                    else
                    {
                        float minLoss = config != null ? config.minInteractionLoss : 2f;
                        float maxLoss = config != null ? config.maxInteractionLoss : 6f;
                        delta = -Random.Range(minLoss, maxLoss);
                    }

                    Adjust(state, a, b, delta, log);
                }
            }

            // 2. Los vínculos actuales afectan a la moral del turno siguiente según el estado de la relación
            foreach (CrewMember crew in living)
            {
                if (crew.AssignedRoom == null || !crew.AssignedRoom.IsBuilt)
                    continue;

                foreach (CrewMember roommate in crew.AssignedRoom.Workers)
                {
                    if (roommate == null || roommate == crew || !roommate.IsAlive)
                        continue;

                    CrewRelationship rel = Find(state, crew, roommate);
                    RelationshipTier tier = rel != null ? rel.GetTier(config) : RelationshipTier.Neutral;

                    if (config != null)
                    {
                        switch (tier)
                        {
                            case RelationshipTier.Love:
                                crew.Morale += config.loveMoraleBonus;
                                break;
                            case RelationshipTier.Friendship:
                                crew.Morale += config.friendMoraleBonus;
                                break;
                            case RelationshipTier.Rivalry:
                                crew.Morale -= config.rivalMoralePenalty;
                                break;
                            case RelationshipTier.Enemies:
                                crew.Morale -= config.enemyMoralePenalty;
                                break;
                            case RelationshipTier.Neutral:
                            default:
                                break;
                        }
                    }
                }

                crew.ClampValues();
            }
        }

        /// <summary>
        /// Multiplicador de trabajo por llevarse bien (o mal) con los compañeros de la misma sala:
        /// - Amistad / Amor: Reciben buff (multiplicador positivo).
        /// - Rivalidad / Enemigos: Reciben debuff (penalización).
        /// - Neutral: La producción no se ve afectada (1.0f).
        /// Si no tiene compañeros devuelve 1.0f.
        /// </summary>
        public static float TeamworkMultiplier(GameState state, CrewMember worker)
        {
            if (state == null || worker == null || worker.AssignedRoom == null || !worker.AssignedRoom.IsBuilt)
                return 1f;

            RoomState room = worker.AssignedRoom;
            if (room.Workers.Count < 2)
                return 1f;

            GameConfig config = state.Config;
            float totalMultiplier = 0f;
            int count = 0;

            foreach (CrewMember roommate in room.Workers)
            {
                if (roommate == null || roommate == worker || !roommate.IsAlive)
                    continue;

                CrewRelationship rel = Find(state, worker, roommate);
                RelationshipTier tier = rel != null ? rel.GetTier(config) : RelationshipTier.Neutral;

                float pairMult = 1f;
                switch (tier)
                {
                    case RelationshipTier.Love:
                        pairMult = 1f + (config != null ? config.loveWorkBonus : 0.25f);
                        break;
                    case RelationshipTier.Friendship:
                        pairMult = 1f + (config != null ? config.friendWorkBonus : 0.15f);
                        break;
                    case RelationshipTier.Neutral:
                        pairMult = 1f; // En estado Neutral, la producción no se ve afectada
                        break;
                    case RelationshipTier.Rivalry:
                        pairMult = 1f - (config != null ? config.rivalWorkPenalty : 0.15f);
                        break;
                    case RelationshipTier.Enemies:
                        pairMult = 1f - (config != null ? config.enemyWorkPenalty : 0.30f);
                        break;
                }

                totalMultiplier += pairMult;
                count++;
            }

            if (count == 0)
                return 1f;

            float average = totalMultiplier / count;
            return Mathf.Clamp(average, 0.4f, 1.8f);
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
            if (config == null || crew == null)
                return 0f;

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
