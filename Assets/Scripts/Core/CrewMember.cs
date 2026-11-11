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

        public string CustomFirstName;
        public string CustomSurname;
        public CrewAppearance Appearance;

        public int BaseStrength = 3;
        public int BaseIntelligence = 3;
        public int BaseFaith = 3;
        public float BaseMaxHealth = 100f;
        public List<TraitDefinition> CustomTraits = new List<TraitDefinition>();
        public CharacterCustomizationLibrary CustomizationLibrary { get; set; }

        private Sprite cachedPortrait;
        private Sprite cachedCharacterToken;
        private CharacterCustomizationLibrary ResolvedLibrary => CustomizationLibrary ?? CharacterSpriteGenerator.DefaultLibrary;

        public CrewMember(CrewDefinition definition, GameConfig config, CharacterCustomizationLibrary library = null)
        {
            CustomizationLibrary = library;
            Definition = definition;
            Health = config != null ? config.startingHealth : 100f;
            Hunger = config != null ? config.startingHunger : 80f;
            Energy = config != null ? config.startingEnergy : 80f;
            Morale = config != null ? config.startingMorale : 70f;
            Trauma = definition != null ? Mathf.Clamp(definition.startingTrauma, 0f, 100f) : 0f;

            if (definition != null)
            {
                CustomFirstName = definition.crewName;
                CustomSurname = definition.surname;
                if (definition.appearance != null)
                    Appearance = definition.appearance.Clone();
                else
                    Appearance = CrewAppearance.CreateRandom(library);
            }
            else
            {
                CustomFirstName = "Tripulante";
                CustomSurname = string.Empty;
                Appearance = CrewAppearance.CreateRandom(library);
            }
        }

        public string FirstName => !string.IsNullOrEmpty(CustomFirstName) ? CustomFirstName : (Definition != null ? Definition.crewName : "Tripulante");
        public string Surname => !string.IsNullOrEmpty(CustomSurname) ? CustomSurname : (Definition != null ? Definition.surname : string.Empty);
        public string FullName => $"{FirstName} {Surname}".Trim();
        public string Initials => string.IsNullOrEmpty(FirstName) ? "?" : FirstName.Substring(0, 1) + (string.IsNullOrEmpty(Surname) ? "" : Surname.Substring(0, 1));

        public Sprite PortraitSprite
        {
            get
            {
                if (cachedPortrait == null && Appearance != null)
                    cachedPortrait = CharacterSpriteGenerator.GeneratePortrait(Appearance, ResolvedLibrary);

                return cachedPortrait ?? (Definition != null ? Definition.portrait : null);
            }
        }

        public Sprite CharacterSprite
        {
            get
            {
                if (cachedCharacterToken == null && Appearance != null)
                    cachedCharacterToken = CharacterSpriteGenerator.GenerateCharacterToken(Appearance, ResolvedLibrary);

                return cachedCharacterToken ?? (Definition != null ? (Definition.characterSprite ?? Definition.portrait) : null);
            }
        }

        public void InvalidateSpriteCache(CharacterCustomizationLibrary library = null)
        {
            if (library != null)
                CustomizationLibrary = library;
            cachedPortrait = CharacterSpriteGenerator.GeneratePortrait(Appearance, ResolvedLibrary);
            cachedCharacterToken = CharacterSpriteGenerator.GenerateCharacterToken(Appearance, ResolvedLibrary);
        }
        public int Strength => Definition != null ? Definition.strength : BaseStrength;
        public int Intelligence => Definition != null ? Definition.intelligence : BaseIntelligence;
        public int Faith => Definition != null ? Definition.faith : BaseFaith;
        public float MaxHealth => Definition != null ? Definition.maxHealth : BaseMaxHealth;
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
            CustomTraits != null && CustomTraits.Count > 0 ? CustomTraits :
            (Definition != null && Definition.traits != null ? Definition.traits : System.Array.Empty<TraitDefinition>());

        public bool HasTrait(TraitId traitId)
        {
            var traits = Traits;
            if (traits == null) return false;
            for (int i = 0; i < traits.Count; i++)
            {
                if (traits[i] != null && traits[i].id == traitId)
                    return true;
            }
            return false;
        }

        public TraitDefinition GetTrait(TraitId traitId)
        {
            var traits = Traits;
            if (traits == null) return null;
            for (int i = 0; i < traits.Count; i++)
            {
                if (traits[i] != null && traits[i].id == traitId)
                    return traits[i];
            }
            return null;
        }

        public bool AddTrait(TraitId traitId, GameDatabase database)
        {
            if (traitId == TraitId.None || HasTrait(traitId)) return false;
            EnsureCustomTraits();
            TraitDefinition def = database != null && database.traits != null
                ? database.traits.Find(t => t != null && t.id == traitId)
                : null;
            if (def != null)
            {
                CustomTraits.Add(def);
                return true;
            }
            return false;
        }

        public bool RemoveTrait(TraitId traitId)
        {
            if (traitId == TraitId.None || !HasTrait(traitId)) return false;
            EnsureCustomTraits();
            return CustomTraits.RemoveAll(t => t != null && t.id == traitId) > 0;
        }

        private void EnsureCustomTraits()
        {
            if (CustomTraits == null)
                CustomTraits = new List<TraitDefinition>();

            if (CustomTraits.Count == 0 && Definition != null && Definition.traits != null)
            {
                foreach (var t in Definition.traits)
                {
                    if (t != null)
                        CustomTraits.Add(t);
                }
            }
        }

        /// <summary>
        /// Genera un tripulante 100% procedural con nombre, apariencia modular, atributos y rasgos aleatorios.
        /// </summary>
        public static CrewMember CreateRandomCrew(GameConfig config, CharacterCustomizationLibrary library, List<TraitDefinition> availableTraits)
        {
            CrewMember member = new CrewMember(null, config, library);

            if (library != null)
            {
                var (fn, sn) = library.GenerateRandomName();
                member.CustomFirstName = fn;
                member.CustomSurname = sn;
            }
            else
            {
                member.CustomFirstName = "Tripulante";
                member.CustomSurname = "";
            }

            member.BaseStrength = UnityEngine.Random.Range(2, 7);
            member.BaseIntelligence = UnityEngine.Random.Range(2, 7);
            member.BaseFaith = UnityEngine.Random.Range(2, 7);
            member.BaseMaxHealth = config != null ? config.startingHealth : 100f;

            if (availableTraits != null && availableTraits.Count > 0)
            {
                int traitCount = UnityEngine.Random.Range(1, 3);
                List<TraitDefinition> pool = new List<TraitDefinition>(availableTraits);
                for (int i = 0; i < pool.Count; i++)
                {
                    int r = UnityEngine.Random.Range(i, pool.Count);
                    var tmp = pool[i]; pool[i] = pool[r]; pool[r] = tmp;
                }
                for (int i = 0; i < Mathf.Min(traitCount, pool.Count); i++)
                {
                    if (pool[i] != null)
                        member.CustomTraits.Add(pool[i]);
                }
            }

            return member;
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
