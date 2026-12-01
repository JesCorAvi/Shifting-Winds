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

            // Buscar candidatos: salas construidas que no estén ya averiadas.
            // El Taller queda excluido: es la única estación que puede reparar averías
            // y su caída bloquearía la partida de forma irrecuperable.
            List<RoomState> candidates = state.AllStations
                .Where(r => r != null && r.IsBuilt && !r.IsBroken && r.Definition.type != RoomType.Workshop)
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

            // El Taller nunca se avería: sin él no hay forma de reparar el resto de salas.
            if (room.Definition.type == RoomType.Workshop)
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

                    // Si el operario tiene una necesidad crítica, abandona temporalmente
                    // la reparación para comer o dormir. La avería queda libre para
                    // que otro operario (o él mismo al volver) la retome.
                    if (worker.Hunger < config.criticalHungerThreshold ||
                        worker.Energy < config.criticalEnergyThreshold)
                    {
                        broken.ResetRepair();
                        worker.ActivityState = CrewActivityState.Idle;
                        worker.TargetRoom = null;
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
                            // (el chequeo de necesidades de arriba evita que el operario se quede atrapado).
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

                            // Devolver al operario a su taller de origen
                            RoomState returnRoom = worker.AssignedRoom;
                            worker.ActivityState = CrewActivityState.WalkingToStation;
                            worker.TargetRoom = returnRoom;
                            worker.ActivityTimer = 1.0f;
                            if (returnRoom != null && returnRoom.CanAcceptWorker)
                                returnRoom.Assign(worker);
                        }
                        continue;
                    }

                    // Cualquier otro estado (Idle, WalkingToStation, etc.) deja la avería
                    // bloqueada: se libera para que otro operario pueda retomarla.
                    broken.ResetRepair();
                }
                else
                {
                    // Buscar un operario disponible en cualquiera de los talleres operativos
                    CrewMember candidate = FindAvailableRepairWorker(state);
                    if (candidate == null)
                        continue;

                    broken.IsBeingRepaired = true;
                    broken.RepairWorker = candidate;
                    candidate.ActivityState = CrewActivityState.WalkingToBreakdown;
                    candidate.TargetRoom = broken;
                    // El operario debe desplazarse físicamente hasta la sala averiada antes
                    // de empezar a reparar. El tiempo se estima con la distancia entre la
                    // posición de su Taller y la de la sala en el layout del barco.
                    candidate.ActivityTimer = EstimateRepairTravelTime(controller, candidate.AssignedRoom, broken);
                }
            }
        }

        /// <summary>
        /// Estima el tiempo de caminata desde el Taller hasta la sala averiada usando las
        /// posiciones del layout y la velocidad aproximada de las fichas de tripulante.
        /// </summary>
        private static float EstimateRepairTravelTime(GameController controller, RoomState from, RoomState to)
        {
            // En los smoke tests no hay GameController/UI: se usa un tiempo corto para
            // mantener la simulación determinista.
            if (controller == null)
                return 1.0f;

            ShipLayout layout = controller.Database != null ? controller.Database.shipLayout : null;
            if (layout == null || from == null || to == null ||
                from.SlotIndex < 0 || to.SlotIndex < 0 ||
                layout.slotPositions == null ||
                from.SlotIndex >= layout.slotPositions.Count ||
                to.SlotIndex >= layout.slotPositions.Count)
            {
                return 2.5f;
            }

            float scaleX = layout.canvasSize.x > 0.01f ? layout.shipUiSize.x / layout.canvasSize.x : 1f;
            float scaleY = layout.canvasSize.y > 0.01f ? layout.shipUiSize.y / layout.canvasSize.y : 1f;

            Vector2 a = layout.slotPositions[from.SlotIndex];
            Vector2 b = layout.slotPositions[to.SlotIndex];
            float dx = Mathf.Abs(a.x - b.x) * scaleX;
            float dy = Mathf.Abs(a.y - b.y) * scaleY;

            // Velocidad horizontal/vertical aproximada de las fichas + margen por escaleras.
            float walkSeconds = (dx / 110f + dy / 95f) * 1.25f;
            return Mathf.Clamp(0.7f + walkSeconds, 1.2f, 12f);
        }

        /// <summary>
        /// Devuelve el primer operario libre de cualquier Taller construido y operativo.
        /// Se revisan todos los talleres para que un segundo taller sirva de respaldo real.
        /// </summary>
        private static CrewMember FindAvailableRepairWorker(GameState state)
        {
            foreach (RoomState workshop in state.BuiltRooms(RoomType.Workshop))
            {
                if (workshop == null || workshop.IsBroken || workshop.Workers.Count == 0)
                    continue;

                for (int i = 0; i < workshop.Workers.Count; i++)
                {
                    CrewMember worker = workshop.Workers[i];
                    if (worker == null || !worker.IsAlive || worker.IsImprisoned || worker.IsFighting)
                        continue;

                    if (worker.ActivityState == CrewActivityState.Working)
                        return worker;
                }
            }

            return null;
        }
    }
}
