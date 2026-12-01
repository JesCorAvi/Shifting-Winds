using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema de salud psicológica de la tripulación.
    /// Controla la Fe (caída por hambre y daño de nave, estados moderado y crítico),
    /// el Trauma (estados moderado y severo, duelo por muerte de allegados),
    /// y la recuperación asistida por el Orientador o pasiva.
    /// </summary>
    public static class CrewMentalHealthSystem
    {
        public static void Update(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            List<CrewMember> crewList = state.Crew;
            if (crewList == null || crewList.Count == 0)
                return;

            // 1. Localizar si hay un Orientador operativo y activo
            CrewMember activeCounselor = GetActiveCounselor(state);
            CrewMember patientBeingTreated = null;

            if (activeCounselor != null)
            {
                patientBeingTreated = FindMostCriticalPatient(crewList, config);
                if (patientBeingTreated != null)
                {
                    TreatPatient(patientBeingTreated, activeCounselor, config, dt);
                }
                else if (activeCounselor.ActivityState == CrewActivityState.Counseling)
                {
                    activeCounselor.ActivityState = CrewActivityState.Working;
                }
            }

            // 2. Procesar desgaste de Fe y recuperación natural para cada tripulante vivo
            for (int i = 0; i < crewList.Count; i++)
            {
                CrewMember crew = crewList[i];
                if (crew == null || !crew.IsAlive || crew.IsOnExpedition)
                    continue;

                UpdateFaithDecay(crew, state, config, dt);

                // Si no está siendo tratado intensivamente por el Orientador, aplicar recuperación estándar
                if (crew != patientBeingTreated)
                {
                    UpdateNaturalRecovery(crew, config, dt);
                }

                crew.ClampValues();
            }
        }

        private static CrewMember GetActiveCounselor(GameState state)
        {
            RoomState counselorRoom = state.GetFirstBuiltRoom(RoomType.Counselor);
            if (counselorRoom == null || counselorRoom.IsBroken)
                return null;

            return counselorRoom.Workers.FirstOrDefault(w =>
                w != null && w.IsAlive && !w.IsImprisoned && !w.IsFighting &&
                (w.ActivityState == CrewActivityState.Working || w.ActivityState == CrewActivityState.Counseling));
        }

        private static CrewMember FindMostCriticalPatient(List<CrewMember> crewList, GameConfig config)
        {
            CrewMember bestCandidate = null;
            float worstScore = 0f; // Mayor es peor situación

            for (int i = 0; i < crewList.Count; i++)
            {
                CrewMember c = crewList[i];
                if (c == null || !c.IsAlive || c.IsImprisoned || c.IsFighting || c.IsOnExpedition)
                    continue;

                bool isFaithCrit = c.Faith < config.faithCriticalThreshold;
                bool isTraumaSev = c.Trauma > config.traumaSevereThreshold;

                if (isFaithCrit || isTraumaSev)
                {
                    float score = 0f;
                    if (isFaithCrit) score += (config.faithCriticalThreshold - c.Faith) * 2f;
                    if (isTraumaSev) score += (c.Trauma - config.traumaSevereThreshold) * 2f;

                    if (score > worstScore)
                    {
                        worstScore = score;
                        bestCandidate = c;
                    }
                }
            }

            return bestCandidate;
        }

        private static void TreatPatient(CrewMember patient, CrewMember counselor, GameConfig config, float dt)
        {
            counselor.ActivityState = CrewActivityState.Counseling;

            // Llevar la Fe hasta el estado moderado (penúltimo)
            if (patient.Faith < config.faithModerateThreshold)
            {
                patient.Faith = Mathf.Clamp(patient.Faith + config.counselorFaithRecoveryRate * dt, 0f, config.faithModerateThreshold);
            }

            // Reducir el Trauma hasta el estado moderado (penúltimo)
            if (patient.Trauma > config.traumaModerateThreshold)
            {
                patient.Trauma = Mathf.Clamp(patient.Trauma - config.counselorTraumaRecoveryRate * dt, config.traumaModerateThreshold, 100f);
            }
        }

        private static void UpdateFaithDecay(CrewMember crew, GameState state, GameConfig config, float dt)
        {
            float decayFromHunger = 0f;
            float decayFromDamage = 0f;

            // Hambre individual o escasez general de comida
            if (state.Food <= config.foodShortageThreshold || crew.Hunger < config.criticalHungerThreshold)
            {
                decayFromHunger = config.faithDecayRateHunger * dt;
                crew.FaithDroppingFromHunger = true;
            }
            else
            {
                crew.FaithDroppingFromHunger = false;
            }

            // Estado malo del barco (integridad baja o averías localizadas activas)
            int brokenCount = state.AllStations.Count(r => r != null && r.IsBuilt && r.IsBroken);
            bool hullDamaged = state.Integrity < config.integrityDamageThreshold;

            crew.FaithDroppingFromHullDamage = hullDamaged;
            crew.FaithDroppingFromBrokenRooms = brokenCount > 0;

            if (hullDamaged || brokenCount > 0)
            {
                float baseDamageDecay = hullDamaged ? config.faithDecayRateShipDamage : 0f;
                float roomDamageDecay = brokenCount * config.faithDecayRatePerBrokenRoom;
                decayFromDamage = (baseDamageDecay + roomDamageDecay) * dt;
                crew.FaithDroppingFromShipDamage = true;
            }
            else
            {
                crew.FaithDroppingFromShipDamage = false;
            }

            // Aplicar decaimiento con tope máximo configurable por tick
            float combinedDecay = decayFromHunger + decayFromDamage;
            if (combinedDecay > 0f)
            {
                float maxTickDrop = config.faithDecayMaxPerTick * dt;
                float actualDrop = Mathf.Min(combinedDecay, maxTickDrop);
                crew.Faith = Mathf.Clamp(crew.Faith - actualDrop, 0f, 100f);
            }
        }

        private static void UpdateNaturalRecovery(CrewMember crew, GameConfig config, float dt)
        {
            // Recuperación muy lenta si está en estado crítico de Fe
            if (crew.Faith < config.faithCriticalThreshold)
            {
                if (!crew.FaithDroppingFromHunger && !crew.FaithDroppingFromShipDamage)
                    crew.Faith = Mathf.Clamp(crew.Faith + config.faithCriticalRecoveryRate * dt, 0f, 100f);
            }
            // Recuperación pasiva normal en estado moderado
            else if (crew.Faith < 100f && !crew.FaithDroppingFromHunger && !crew.FaithDroppingFromShipDamage)
            {
                crew.Faith = Mathf.Clamp(crew.Faith + config.faithPassiveRecoveryRate * dt, 0f, 100f);
            }

            // Recuperación muy lenta si está en estado severo de Trauma
            if (crew.Trauma > config.traumaSevereThreshold)
            {
                crew.Trauma = Mathf.Clamp(crew.Trauma - config.traumaSevereRecoveryRate * dt, 0f, 100f);
            }
            // Recuperación pasiva normal en estado moderado
            else if (crew.Trauma > 0f && crew.Trauma <= config.traumaSevereThreshold)
            {
                crew.Trauma = Mathf.Clamp(crew.Trauma - config.traumaPassiveRecoveryRate * dt, 0f, 100f);
            }
        }

        /// <summary>
        /// Procesa el impacto de Trauma por duelo cuando fallece un tripulante.
        /// Aplica trauma proporcional a la intensidad y tipo de vínculo una sola vez.
        /// </summary>
        public static void ProcessCrewBereavement(GameState state, CrewMember deceased, GameConfig config, GameController controller)
        {
            if (state == null || deceased == null || config == null)
                return;

            string deceasedId = !string.IsNullOrEmpty(deceased.FullName) ? deceased.FullName : "Unknown";
            if (state.ProcessedBereavementDeaths.Contains(deceasedId))
                return; // Ya procesado, evitar duplicados

            state.ProcessedBereavementDeaths.Add(deceasedId);

            float loveThresh = config.loveThreshold;
            float friendThresh = config.friendThreshold;
            float rivalThresh = config.rivalThreshold;

            List<string> affectedNames = new List<string>();

            for (int i = 0; i < state.Crew.Count; i++)
            {
                CrewMember survivor = state.Crew[i];
                if (survivor == null || survivor == deceased || !survivor.IsAlive)
                    continue;

                float aff = RelationshipSystem.GetAffinity(state, survivor, deceased);

                float mult = config.bereavementNeutralMultiplier;
                if (aff >= loveThresh)
                    mult = config.bereavementPartnerMultiplier;
                else if (aff >= friendThresh)
                    mult = config.bereavementFriendMultiplier;
                else if (aff <= rivalThresh)
                    mult = config.bereavementRivalMultiplier;

                if (mult <= 0f)
                    continue;

                float affRatio = Mathf.Clamp01(Mathf.Abs(aff) / Mathf.Max(1f, loveThresh));
                if (affRatio < 0.1f) affRatio = 0.5f;

                float traumaGain = Mathf.Min(config.bereavementMaxTrauma, config.bereavementBaseTrauma * mult * affRatio);
                if (traumaGain > 0f)
                {
                    survivor.Trauma = Mathf.Clamp(survivor.Trauma + traumaGain, 0f, 100f);
                    affectedNames.Add(survivor.FirstName);
                }
            }

            if (affectedNames.Count > 0 && controller != null)
            {
                string names = string.Join(", ", affectedNames);
                controller.AddLog(Localization.T("bereavement.mourning_impact", names, deceased.FullName));
            }
        }
    }
}
