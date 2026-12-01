using UnityEngine;

namespace ShiftingWinds
{
    public partial class GameController
    {
        private const string SurvivorEncounterEventId = "survivor_encounter";

        /// <summary>
        /// Mejora la sala de Camas existente sumando una cama (sin construir otra sala).
        /// </summary>
        public bool UpgradeBeds(RoomState room)
        {
            if (State == null)
                return false;

            bool success = State.TryUpgradeBeds(room, out string message);
            AddLog(message);
            if (success) AudioManager.PlayRoomBuild();
            else AudioManager.PlayErrorBlocked();
            NotifyStateChanged();
            return success;
        }

        /// <summary>
        /// Tirada de encuentro con superviviente al final de una expedición.
        /// Se muestra incluso sin cama libre: las opciones de reclutamiento quedarán
        /// bloqueadas y el jugador aprenderá a mejorar las Camas (FOMO).
        /// </summary>
        public bool TryTriggerSurvivorEncounter()
        {
            if (State == null || State.Config == null || State.IsGameOver || PendingEvent != null)
                return false;

            if (State.Stats == null || State.LivingCrewCount >= State.Config.maxCrew)
                return false;

            int cooldown = Mathf.Max(0, State.Config.survivorEncounterCooldownExpeditions);
            if (State.Stats.LootRuns - State.LastSurvivorEncounterLootRun < cooldown)
                return false;

            float chance = Mathf.Clamp01(State.Config.survivorEncounterChance);
            if (chance <= 0f || Random.value > chance)
                return false;

            EventDefinition evt = eventPool.Find(e => e != null && e.eventId == SurvivorEncounterEventId);
            if (evt == null)
                return false;

            State.LastSurvivorEncounterLootRun = State.Stats.LootRuns;
            BeginEvent(evt);
            return true;
        }
    }
}
