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
        public float Faith;
        public RoomState AssignedRoom;
        public bool IsOnExpedition;
        public int ExpeditionTurnsRemaining;

        // Cárcel, entrenamiento y estado psicológico
        public bool IsImprisoned = false;
        public float StudyProgress = 0f;
        public float TrainProgress = 0f;
        public bool IsFighting = false;
        public CrewMember FightOpponent;
        public bool FaithDroppingFromHunger = false;
        public bool FaithDroppingFromShipDamage = false;
        /// <summary>La Fe cae porque la integridad del casco está por debajo del umbral.</summary>
        public bool FaithDroppingFromHullDamage = false;
        /// <summary>La Fe cae por una o varias salas con avería localizada activa.</summary>
        public bool FaithDroppingFromBrokenRooms = false;

        // Máquina de estados autónomos y cola de prioridades
        public List<CrewJobType> JobPriorities = new List<CrewJobType>();
        public readonly Dictionary<CrewJobType, float> JobMastery = new Dictionary<CrewJobType, float>();
        public const float MaxJobMasteryBonus = 0.25f;
        public const float JobMasteryGainPerSecond = 0.0018f;
        public const int MaxBaseStat = 10;
        public CrewActivityState ActivityState = CrewActivityState.Idle;
        public CrewJobType? CurrentJob;
        public RoomState TargetRoom;
        public float ActivityTimer = 0f;
        public float ReevaluateTimer = 0f;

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
            Faith = config != null ? config.startingFaith : (definition != null ? Mathf.Clamp(definition.faith * 10f, 0f, 100f) : 80f);

            if (definition != null)
            {
                CustomFirstName = definition.crewName;
                CustomSurname = definition.surname;
                BaseStrength = definition.strength;
                BaseIntelligence = definition.intelligence;
                BaseFaith = definition.faith;
                BaseMaxHealth = definition.maxHealth;
                if (definition.appearance != null)
                {
                    Appearance = definition.appearance.Clone();
                    Appearance.EnsureValidParts(library);
                }
                else
                    Appearance = CrewAppearance.CreateRandom(library);
            }
            else
            {
                CustomFirstName = "Tripulante";
                CustomSurname = string.Empty;
                Appearance = CrewAppearance.CreateRandom(library);
            }

            // Las tareas por defecto empiezan vacías: el jugador las asigna desde la UI
            JobPriorities = new List<CrewJobType>();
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
        public int Strength
        {
            get => BaseStrength;
            set => BaseStrength = Mathf.Clamp(value, 1, MaxBaseStat);
        }

        public int Intelligence
        {
            get => BaseIntelligence;
            set => BaseIntelligence = Mathf.Clamp(value, 1, MaxBaseStat);
        }

        public float MaxHealth => Definition != null ? Definition.maxHealth : BaseMaxHealth;
        public bool IsAlive => Health > 0.01f;

        public bool IsWorking =>
            !IsImprisoned && !IsOnExpedition && AssignedRoom != null && AssignedRoom.IsBuilt && AssignedRoom.Definition.type != RoomType.Beds;

        public bool IsResting =>
            !IsOnExpedition && AssignedRoom != null && AssignedRoom.IsBuilt && AssignedRoom.Definition.type == RoomType.Beds;

        public string AssignmentLabel
        {
            get
            {
                if (IsImprisoned)
                    return Localization.T("activity.imprisoned");
                if (IsOnExpedition)
                    return Localization.T("assignment.expedition", ExpeditionTurnsRemaining);
                return AssignedRoom == null || !AssignedRoom.IsBuilt ? Localization.T("assignment.deck") : AssignedRoom.DisplayName;
            }
        }

        public string ActivityLabel
        {
            get
            {
                if (IsImprisoned)
                    return Localization.T("activity.imprisoned");

                if (IsOnExpedition)
                    return Localization.T("assignment.expedition", ExpeditionTurnsRemaining);

                switch (ActivityState)
                {
                    case CrewActivityState.Eating:
                        return Localization.T("activity.eating");
                    case CrewActivityState.WalkingToKitchen:
                        return Localization.T("activity.walking_kitchen");
                    case CrewActivityState.Sleeping:
                        return Localization.T("activity.sleeping");
                    case CrewActivityState.WalkingToCabin:
                        return Localization.T("activity.walking_cabin");
                    case CrewActivityState.WalkingToStation:
                        string stationName = TargetRoom != null ? TargetRoom.DisplayName : (AssignedRoom != null ? AssignedRoom.DisplayName : Localization.T("assignment.station"));
                        return Localization.T("activity.walking_station", stationName);
                    case CrewActivityState.Working:
                        string workRoom = AssignedRoom != null ? AssignedRoom.DisplayName : Localization.T("assignment.station");
                        return Localization.T("activity.working", workRoom);
                    case CrewActivityState.WalkingToBrig:
                        return Localization.T("activity.walking_brig");
                    case CrewActivityState.Imprisoned:
                        return Localization.T("activity.imprisoned");
                    case CrewActivityState.WalkingToBreakdown:
                    {
                        string targetBreakdown = TargetRoom != null ? TargetRoom.DisplayName : Localization.T("breakdown.broken_label");
                        return Localization.T("activity.walking_breakdown", targetBreakdown);
                    }
                    case CrewActivityState.RepairingBreakdown:
                    {
                        string repairingRoom = TargetRoom != null ? TargetRoom.DisplayName : Localization.T("breakdown.broken_label");
                        return Localization.T("activity.repairing_breakdown", repairingRoom);
                    }
                    case CrewActivityState.Fighting:
                        return Localization.T("activity.fighting");
                    case CrewActivityState.Counseling:
                        return Localization.T("activity.counseling");
                    case CrewActivityState.BeingCounseled:
                        return Localization.T("activity.being_counseled");
                    case CrewActivityState.Studying:
                        return Localization.T("activity.studying");
                    case CrewActivityState.Training:
                        return Localization.T("activity.training");
                    case CrewActivityState.Idle:
                    default:
                        return Localization.T("activity.idle");
                }
            }
        }

        public void SetDefaultJobPriorities()
        {
            if (JobPriorities == null)
                JobPriorities = new List<CrewJobType>();
            else
                JobPriorities.Clear();

            JobPriorities.Add(CrewJobType.Helm);
            JobPriorities.Add(CrewJobType.Repair);
            JobPriorities.Add(CrewJobType.Cook);
            JobPriorities.Add(CrewJobType.Sail);
            JobPriorities.Add(CrewJobType.Scout);
            JobPriorities.Add(CrewJobType.Recreation);
        }

        public void AddJob(CrewJobType job)
        {
            if (JobPriorities == null)
                JobPriorities = new List<CrewJobType>();
            if (!JobPriorities.Contains(job))
                JobPriorities.Add(job);
        }

        public bool RemoveJob(CrewJobType job)
        {
            if (JobPriorities == null) return false;
            return JobPriorities.Remove(job);
        }

        public void MoveJobUp(int index)
        {
            if (JobPriorities == null || index <= 0 || index >= JobPriorities.Count)
                return;
            CrewJobType temp = JobPriorities[index];
            JobPriorities[index] = JobPriorities[index - 1];
            JobPriorities[index - 1] = temp;
        }

        public void MoveJobDown(int index)
        {
            if (JobPriorities == null || index < 0 || index >= JobPriorities.Count - 1)
                return;
            CrewJobType temp = JobPriorities[index];
            JobPriorities[index] = JobPriorities[index + 1];
            JobPriorities[index + 1] = temp;
        }

        public float GetJobMasteryBonus(CrewJobType job)
        {
            return JobMastery.TryGetValue(job, out float val) ? Mathf.Clamp(val, 0f, MaxJobMasteryBonus) : 0f;
        }

        public float GetJobEffectivenessMultiplier(CrewJobType job)
        {
            return 1f + GetJobMasteryBonus(job);
        }

        public void AddJobMastery(CrewJobType job, float amount)
        {
            if (amount <= 0f) return;
            float current = GetJobMasteryBonus(job);
            if (current >= MaxJobMasteryBonus) return;
            JobMastery[job] = Mathf.Clamp(current + amount, 0f, MaxJobMasteryBonus);
        }

        public static bool TryGetJobForRoom(RoomType roomType, out CrewJobType job)
        {
            switch (roomType)
            {
                case RoomType.ExteriorHelm: job = CrewJobType.Helm; return true;
                case RoomType.Workshop: job = CrewJobType.Repair; return true;
                case RoomType.Kitchen: job = CrewJobType.Cook; return true;
                case RoomType.Mast: job = CrewJobType.Sail; return true;
                case RoomType.CrowNest: job = CrewJobType.Scout; return true;
                case RoomType.Recreation: job = CrewJobType.Recreation; return true;
                case RoomType.Storage: job = CrewJobType.Storage; return true;
                case RoomType.Library: job = CrewJobType.Study; return true;
                case RoomType.Gym: job = CrewJobType.Train; return true;
                case RoomType.Counselor: job = CrewJobType.Counsel; return true;
                case RoomType.Cartographer: job = CrewJobType.Cartography; return true;
                default: job = default; return false;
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

        public bool IsFaithCritical(GameConfig config)
        {
            float crit = config != null ? config.faithCriticalThreshold : 15f;
            return Faith < crit;
        }

        public bool IsFaithModerate(GameConfig config)
        {
            float crit = config != null ? config.faithCriticalThreshold : 15f;
            float mod = config != null ? config.faithModerateThreshold : 40f;
            return Faith >= crit && Faith < mod;
        }

        public bool IsTraumaSevere(GameConfig config)
        {
            float sev = config != null ? config.traumaSevereThreshold : 85f;
            return Trauma > sev;
        }

        public bool IsTraumaModerate(GameConfig config)
        {
            float mod = config != null ? config.traumaModerateThreshold : 50f;
            float sev = config != null ? config.traumaSevereThreshold : 85f;
            return Trauma > mod && Trauma <= sev;
        }

        public void ClampValues()
        {
            Health = Mathf.Clamp(Health, 0f, MaxHealth);
            Hunger = Mathf.Clamp(Hunger, 0f, 100f);
            Energy = Mathf.Clamp(Energy, 0f, 100f);
            Morale = Mathf.Clamp(Morale, 0f, 100f);
            Trauma = Mathf.Clamp(Trauma, 0f, 100f);
            Faith = Mathf.Clamp(Faith, 0f, 100f);
        }
    }
}
