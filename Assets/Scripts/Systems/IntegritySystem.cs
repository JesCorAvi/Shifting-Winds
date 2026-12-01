using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Desgaste del casco y reparación pasiva del Taller.
    /// Un piloto en el Timón reduce el desgaste del viaje.
    /// </summary>
    public static class IntegritySystem
    {
        public static void Resolve(GameState state, List<string> log)
        {
            bool hasPilot = state.ExteriorHelm != null && state.ExteriorHelm.Workers.Any(c => c.IsAlive);

            float wear = state.Config.integrityWearPerTurn + DifficultySystem.GetExtraHullWear(state);
            if (hasPilot)
                wear *= state.Config.pilotWearMultiplier;

            float repair = 0f;

            foreach (RoomState workshop in state.BuiltRooms(RoomType.Workshop))
                repair += EstimateWorkshopRepair(workshop, state);

            float before = state.Integrity;
            state.Integrity = Mathf.Clamp(state.Integrity - wear + repair, 0f, state.Config.maxIntegrity);
            float delta = state.Integrity - before;

            if (repair > 0f)
                log.Add(Localization.T("log.workshop", repair.ToString("0.#")));

            if (wear > 0f)
            {
                string pilotText = hasPilot ? Localization.T("log.wear_pilot") : "";
                log.Add(Localization.T("log.wear", wear.ToString("0.#"), pilotText));
            }

            if (Mathf.Abs(delta) < 0.05f && (wear > 0f || repair > 0f))
                log.Add(Localization.T("log.stable"));
        }

        /// <summary>
        /// Estimación diaria usada por la UI para mostrar la reparación del taller.
        /// </summary>
        public static float EstimateWorkshopRepair(RoomState workshop, GameState state)
        {
            if (state == null || workshop == null || !workshop.IsBuilt || workshop.Definition.type != RoomType.Workshop)
                return 0f;

            GameConfig config = state.Config;
            float daySecs = Mathf.Max(1f, config.secondsPerDay);
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);
            float cyclesPerDay = daySecs / cycleSecs;
            float total = 0f;
            foreach (CrewMember worker in workshop.Workers)
            {
                if (worker == null || !worker.IsAlive)
                    continue;

                float baseAmount = config.repairBasePerWorker
                                   + worker.Strength * config.repairPerStrength;

                float amount = baseAmount * worker.Efficiency(config);
                amount *= RelationshipSystem.TeamworkMultiplier(state, worker);
                amount *= worker.GetJobEffectivenessMultiplier(CrewJobType.Repair);

                if (worker.HasTrait(TraitId.Manitas))
                    amount *= config.manitasRepairMultiplier;

                total += amount * cyclesPerDay;
            }

            return total;
        }
    }
}
