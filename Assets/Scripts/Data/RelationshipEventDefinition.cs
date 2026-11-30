using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Evento narrativo enfocado en provocar giros drásticos entre parejas de tripulantes.
    /// Puede requerir estados específicos (ej. estar en Amor para Ruptura, o en Enemigos para Reconciliación),
    /// convivencia en sala compartida, y sus probabilidades pueden verse alteradas por los rasgos de los involucrados.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Relationship Event", fileName = "RelationshipEvent")]
    public class RelationshipEventDefinition : EventDefinition
    {
        [Header("Condiciones de Estado de Relación")]
        [Tooltip("Requiere que la pareja esté en un estado de relación específico para poder dispararse.")]
        public bool requireSpecificTier = true;
        public RelationshipTier requiredTier = RelationshipTier.Love;

        [Tooltip("Si es true, permite que la pareja esté en cualquiera de los estados de esta lista.")]
        public bool allowMultipleTiers = false;
        public List<RelationshipTier> allowedTiers = new List<RelationshipTier>();

        [Tooltip("Requiere que los dos personajes estén compartiendo la misma sala actualmente.")]
        public bool requiresSharingRoom = false;

        [Header("Modificadores de Probabilidad por Rasgos")]
        [Tooltip("Rasgos que aumentan el peso o probabilidad de que ocurra este giro dramático.")]
        public List<TraitId> boostingTraits = new List<TraitId>();
        [Range(1f, 3f)]
        public float boostingTraitMultiplier = 1.5f;

        public RelationshipEventDefinition()
        {
            category = EventCategory.Relationship;
        }

        public bool IsTierMatching(RelationshipTier currentTier)
        {
            if (!requireSpecificTier)
                return true;

            if (allowMultipleTiers && allowedTiers != null && allowedTiers.Count > 0)
                return allowedTiers.Contains(currentTier);

            return currentTier == requiredTier;
        }

        /// <summary>
        /// Busca la primera pareja de tripulantes vivos que cumpla los requisitos de estado y sala del evento.
        /// </summary>
        public bool TryFindEligiblePair(GameState state, out CrewMember a, out CrewMember b)
        {
            a = null;
            b = null;

            if (state == null || state.Crew == null)
                return false;

            List<CrewMember> living = new List<CrewMember>();
            for (int i = 0; i < state.Crew.Count; i++)
            {
                if (state.Crew[i] != null && state.Crew[i].IsAlive)
                    living.Add(state.Crew[i]);
            }

            if (living.Count < 2)
                return false;

            for (int i = 0; i < living.Count; i++)
            {
                for (int j = i + 1; j < living.Count; j++)
                {
                    CrewMember cA = living[i];
                    CrewMember cB = living[j];

                    if (requiresSharingRoom)
                    {
                        if (cA.AssignedRoom == null || cA.AssignedRoom != cB.AssignedRoom || !cA.AssignedRoom.IsBuilt)
                            continue;
                    }

                    CrewRelationship rel = RelationshipSystem.Find(state, cA, cB);
                    RelationshipTier tier = rel != null ? rel.GetTier(state.Config) : RelationshipTier.Neutral;

                    if (IsTierMatching(tier))
                    {
                        a = cA;
                        b = cB;
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Calcula el peso dinámico del evento modulado por los rasgos de los tripulantes involucrados.
        /// </summary>
        public float CalculateDynamicWeight(GameState state, CrewMember a, CrewMember b)
        {
            float baseW = Mathf.Max(0.01f, weight);
            if (boostingTraits == null || boostingTraits.Count == 0 || a == null || b == null)
                return baseW;

            int matchCount = 0;
            for (int i = 0; i < boostingTraits.Count; i++)
            {
                TraitId t = boostingTraits[i];
                if (t == TraitId.None) continue;
                if (a.HasTrait(t)) matchCount++;
                if (b.HasTrait(t)) matchCount++;
            }

            if (matchCount > 0)
                baseW *= Mathf.Pow(boostingTraitMultiplier, matchCount);

            return baseW;
        }
    }
}
