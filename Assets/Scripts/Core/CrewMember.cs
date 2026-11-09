using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Estado de un tripulante durante la partida. La definición es el asset
    /// editable y aquí guardamos los valores que cambian con los turnos.
    /// </summary>
    public class CrewMember
    {
        public CrewDefinition Definition;
        public float Health;
        public float Hunger;
        public float Energy;
        public float Morale;
        public float Trauma;
        public RoomState AssignedRoom;
        public bool IsOnExpedition;
        public int ExpeditionTurnsRemaining;

        public CrewMember(CrewDefinition definition, GameConfig config)
        {
            Definition = definition;
            Health = config.startingHealth;
            Hunger = config.startingHunger;
            Energy = config.startingEnergy;
            Morale = config.startingMorale;
            Trauma = Mathf.Clamp(definition.startingTrauma, 0f, 100f);
        }

        public string FullName => Definition != null ? Definition.FullName : "Tripulante";
        public string FirstName => Definition != null ? Definition.crewName : "Tripulante";
        public int Strength => Definition != null ? Definition.strength : 1;
        public int Intelligence => Definition != null ? Definition.intelligence : 1;
        public int Faith => Definition != null ? Definition.faith : 1;
        public float MaxHealth => Definition != null ? Definition.maxHealth : 100f;
        public bool IsAlive => Health > 0.01f;

        public bool IsWorking =>
            !IsOnExpedition && AssignedRoom != null && AssignedRoom.IsBuilt && AssignedRoom.Definition.type != RoomType.Beds;

        public bool IsResting =>
            !IsOnExpedition && AssignedRoom != null && AssignedRoom.IsBuilt && AssignedRoom.Definition.type == RoomType.Beds;

        public string AssignmentLabel
        {
            get
            {
                if (IsOnExpedition)
                    return Localization.T("assignment.expedition", ExpeditionTurnsRemaining);
                return AssignedRoom == null || !AssignedRoom.IsBuilt ? Localization.T("assignment.deck") : AssignedRoom.DisplayName;
            }
        }

        public IReadOnlyList<TraitDefinition> Traits =>
            Definition != null && Definition.traits != null ? Definition.traits : System.Array.Empty<TraitDefinition>();

        public bool HasTrait(TraitId traitId)
        {
            if (Definition == null || Definition.traits == null)
                return false;

            for (int i = 0; i < Definition.traits.Count; i++)
            {
                if (Definition.traits[i] != null && Definition.traits[i].id == traitId)
                    return true;
            }

            return false;
        }

        public TraitDefinition GetTrait(TraitId traitId)
        {
            if (Definition == null || Definition.traits == null)
                return null;

            for (int i = 0; i < Definition.traits.Count; i++)
            {
                if (Definition.traits[i] != null && Definition.traits[i].id == traitId)
                    return Definition.traits[i];
            }

            return null;
        }

        /// <summary>
        /// Multiplicador de trabajo según moral, energía y trauma.
        /// </summary>
        public float Efficiency(GameConfig config)
        {
            if (!IsAlive)
                return 0f;

            float moraleFactor = Mathf.Clamp01(Morale / 100f);
            float energyFactor = Mathf.Clamp01(Energy / 100f);
            float efficiency = config.efficiencyBase
                               + config.efficiencyFromMorale * moraleFactor
                               + config.efficiencyFromEnergy * energyFactor;

            if (Morale < config.lowMoraleThreshold)
                efficiency *= config.lowMoraleEfficiencyMultiplier;

            if (Energy < config.lowEnergyThreshold)
                efficiency *= config.lowEnergyEfficiencyMultiplier;

            if (Trauma > 0f)
                efficiency *= Mathf.Clamp01(1f - Trauma / 200f);

            return Mathf.Clamp01(efficiency);
        }

        public void ClampValues()
        {
            Health = Mathf.Clamp(Health, 0f, MaxHealth);
            Hunger = Mathf.Clamp(Hunger, 0f, 100f);
            Energy = Mathf.Clamp(Energy, 0f, 100f);
            Morale = Mathf.Clamp(Morale, 0f, 100f);
            Trauma = Mathf.Clamp(Trauma, 0f, 100f);
        }
    }
}
