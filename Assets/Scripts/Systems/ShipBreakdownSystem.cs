using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema de Averías Localizadas en salas.
    /// Las salas averiadas quedan inoperativas, drenan integridad del casco
    /// y requieren que operarios del Taller se desplacen físicamente a repararlas.
    /// </summary>
    public static class ShipBreakdownSystem
    {
        private static float breakdownCheckTimer = 0f;

        public static void Update(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            // 1. Chequeo periódico de nuevas averías
            breakdownCheckTimer += dt;
            float checkInterval = Mathf.Max(10f, config.secondsPerCycle);
            if (breakdownCheckTimer >= checkInterval)
            {
                breakdownCheckTimer = 0f;
                TryTriggerRandomBreakdown(state, config, controller);
            }

            // 2. Gestión de reparaciones físicas desde el Taller
            UpdateBreakdownRepairs(state, config, dt, controller);
        }

        public static bool TryTriggerRandomBreakdown(GameState state, GameConfig config, GameController controller)
        {
            if (state == null || config == null) return false;

            int tier = DifficultySystem.GetTier(state);
            float chance = Mathf.Clamp01(config.roomBreakdownChancePerCycle + tier * 0.04f);
            if (Random.value > chance)
                return false;

            // Buscar candidatos: salas construidas que no estén ya averiadas
            List<RoomState> candidates = state.AllStations
                .Where(r => r != null && r.IsBuilt && !r.IsBroken)
                .ToList();

            if (candidates.Count == 0)
                return false;

            RoomState chosen = candidates[Random.Range(0, candidates.Count)];
            TriggerBreakdown(chosen, state, controller);
            return true;
        }

        public static void TriggerBreakdown(RoomState room, GameState state, GameController controller)
        {
            if (room == null || !room.IsBuilt || room.IsBroken)
                return;

            room.SetBroken(true);

            // Expulsar trabajadores de la sala averiada
            for (int i = room.Workers.Count - 1; i >= 0; i--)
            {
                CrewMember worker = room.Workers[i];
                if (worker != null)
                {
                    room.Unassign(worker);
                    worker.ActivityState = CrewActivityState.Idle;
                    worker.CurrentJob = null;
                    worker.TargetRoom = null;
                }
            }

            string roomName = room.DisplayName;
            controller?.AddLog(Localization.T("breakdown.triggered", roomName));
            AudioManager.PlayRoomBreakdownAlert();
        }

        private static void UpdateBreakdownRepairs(GameState state, GameConfig config, float dt, GameController controller)
        {
            // Encontrar todas las salas averiadas
            List<RoomState> brokenRooms = state.AllStations
                .Where(r => r != null && r.IsBuilt && r.IsBroken)
                .ToList();

            if (brokenRooms.Count == 0)
                return;

            // Buscar un Taller operativo con operarios libres
            RoomState workshop = state.GetFirstBuiltRoom(RoomType.Workshop);
            bool workshopOperational = workshop != null && !workshop.IsBroken;

            for (int i = 0; i < brokenRooms.Count; i++)
            {
                RoomState broken = brokenRooms[i];
                if (broken == null) continue;

                // Verificar si el reparador asignado sigue siendo válido
                if (broken.IsBeingRepaired && broken.RepairWorker != null)
                {
                    CrewMember worker = broken.RepairWorker;
                    if (!worker.IsAlive || worker.IsImprisoned || worker.IsFighting)
                    {
                        broken.ResetRepair();
                        continue;
                    }

                    // El operario se está desplazando a la sala averiada
                    if (worker.ActivityState == CrewActivityState.WalkingToBreakdown)
                    {
                        worker.ActivityTimer -= dt;
                        if (worker.ActivityTimer <= 0f)
                        {
                            worker.ActivityState = CrewActivityState.RepairingBreakdown;
                        }
                        continue;
                    }

                    // El operario está reparando activamente
                    if (worker.ActivityState == CrewActivityState.RepairingBreakdown)
                    {
                        // Comprobar disponibilidad de materiales
                        int cost = config.roomBreakdownMaterialCost;
                        if (state.Materials < cost)
                        {
                            // Materiales insuficientes: la reparación se pausa
                            continue;
                        }

                        broken.RepairProgress += dt * worker.GetJobEffectivenessMultiplier(CrewJobType.Repair);
                        if (broken.RepairProgress >= config.roomBreakdownRepairDuration)
                        {
                            // Reparación completada
                            state.Materials = Mathf.Max(0, state.Materials - cost);
                            broken.SetBroken(false);

                            string roomName = broken.DisplayName;
                            controller?.AddLog(Localization.T("breakdown.repaired", roomName));
                            AudioManager.PlayRepairHit();

                            // Devolver al operario al Taller
                            worker.ActivityState = CrewActivityState.WalkingToStation;
                            worker.TargetRoom = workshop;
                            worker.ActivityTimer = 1.0f;
                            if (workshop != null && workshop.CanAcceptWorker)
                            {
                                workshop.Assign(worker);
                            }
                        }
                    }
                }
                else if (workshopOperational && workshop.Workers.Count > 0)
                {
                    // Buscar un operario disponible en el Taller que no esté reparando averías
                    CrewMember candidate = workshop.Workers.FirstOrDefault(w =>
                        w != null && w.IsAlive && !w.IsImprisoned && !w.IsFighting &&
                        w.ActivityState == CrewActivityState.Working);

                    if (candidate != null)
                    {
                        broken.IsBeingRepaired = true;
                        broken.RepairWorker = candidate;
                        candidate.ActivityState = CrewActivityState.WalkingToBreakdown;
                        candidate.TargetRoom = broken;
                        candidate.ActivityTimer = 1.0f;
                    }
                }
            }
        }
    }
}
