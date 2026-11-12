using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Reloj y motor de tiempo continuo para la simulación en tiempo real.
    /// Gestiona las velocidades (Pausa, 1x, 2x, 3x), la acumulación de ciclos,
    /// el desgaste continuo del casco, el avance de viajes y las pausas automáticas de modales.
    /// </summary>
    public class SimulationTimeSystem
    {
        public SimulationSpeed CurrentSpeed { get; private set; } = SimulationSpeed.Normal;
        public bool IsPausedByModal { get; private set; }

        public float CycleTimer { get; set; }
        public float TravelTimer { get; set; }

        public float SpeedMultiplier
        {
            get
            {
                if (IsPausedByModal || CurrentSpeed == SimulationSpeed.Paused)
                    return 0f;

                switch (CurrentSpeed)
                {
                    case SimulationSpeed.Normal:
                        return 1f;
                    case SimulationSpeed.Fast:
                        return 2f;
                    case SimulationSpeed.Ultra:
                        return 3f;
                    default:
                        return 1f;
                }
            }
        }

        public float CycleProgress(GameConfig config)
        {
            float total = config != null ? Mathf.Max(1f, config.secondsPerCycle) : 60f;
            return Mathf.Clamp01(CycleTimer / total);
        }

        public void SetSpeed(SimulationSpeed speed)
        {
            CurrentSpeed = speed;
        }

        public void TogglePause()
        {
            if (CurrentSpeed == SimulationSpeed.Paused)
                CurrentSpeed = SimulationSpeed.Normal;
            else
                CurrentSpeed = SimulationSpeed.Paused;
        }

        public void SetPausedByModal(bool paused)
        {
            IsPausedByModal = paused;
        }

        /// <summary>
        /// Actualiza la simulación continua. Se llama desde el bucle Update() principal.
        /// </summary>
        public void UpdateSimulation(GameState state, float unscaledDeltaTime, GameController controller)
        {
            if (state == null || state.Config == null || state.IsGameOver || state.IsInitialEmbarkationPending)
                return;

            float dt = Mathf.Min(unscaledDeltaTime, 0.2f) * SpeedMultiplier;
            if (dt <= 0f)
                return;

            GameConfig config = state.Config;

            // 1. Simulación continua de tripulantes autónomos y prioridades estilo Kenshi
            CrewAutonomousAISystem.Update(state, dt);

            // 2. Desgaste continuo de integridad del casco
            UpdateContinuousHullWear(state, config, dt);

            // 3. Avance continuo de viaje en curso
            UpdateContinuousTravel(state, config, dt, controller);

            // 4. Acumulador de Ciclo / Día en tiempo real
            CycleTimer += dt;
            if (CycleTimer >= config.secondsPerCycle)
            {
                CycleTimer -= config.secondsPerCycle;
                CompleteCycle(state, config, controller);
            }
        }

        /// <summary>
        /// Desgaste continuo del casco por segundo, reducido por la presencia de un timonel activo.
        /// </summary>
        private void UpdateContinuousHullWear(GameState state, GameConfig config, float dt)
        {
            bool hasPilot = state.ExteriorHelm != null && state.ExteriorHelm.Workers.Any(c => c.IsAlive && c.ActivityState == CrewActivityState.Working);

            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);
            float wearRate = (config.integrityWearPerTurn + DifficultySystem.GetExtraHullWear(state)) / cycleSecs;
            if (hasPilot)
                wearRate *= config.pilotWearMultiplier;

            state.Integrity = Mathf.Clamp(state.Integrity - wearRate * dt, 0f, config.maxIntegrity);
            state.CheckGameOver();
        }

        /// <summary>
        /// Avance continuo del progreso de viaje entre islas.
        /// </summary>
        private void UpdateContinuousTravel(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state.Map == null || state.Map.Travel == null)
                return;

            TravelTimer += dt;
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);
            if (TravelTimer >= cycleSecs)
            {
                TravelTimer -= cycleSecs;
                MapTravel travel = state.Map.Travel;
                travel.TurnsRemaining--;

                string destination = MapSystem.GetNodeName(state, travel.ToNodeIndex);
                if (travel.TurnsRemaining > 0)
                {
                    controller?.AddLog(Localization.T("log.travel_progress", destination, travel.TurnsRemaining));
                }
                else
                {
                    state.Map.CurrentNodeIndex = travel.ToNodeIndex;
                    state.Map.Travel = null;
                    state.Map.IsLanded = true;

                    if (state.Stats != null)
                    {
                        state.Stats.NodesVisited++;
                        state.Stats.TravelTurns += travel.TotalTurns;
                    }

                    controller?.AddLog(Localization.T("log.arrived", destination));
                }
            }
        }

        /// <summary>
        /// Se dispara al completarse un ciclo de 60 segundos: avanza el turno/día, rota vientos y evalúa eventos.
        /// </summary>
        private void CompleteCycle(GameState state, GameConfig config, GameController controller)
        {
            state.Turn++;
            DifficultySystem.UpdateMaxTier(state);

            // Reponer cargas de nodos
            MapSystem.ReplenishNodes(state, null);

            // Rotación de vientos si no está en vuelo
            WindSystem.ResolveTurn(state, null);

            controller?.AddLog(Localization.T("log.turn", state.Turn));

            // Comprobar eventos narrativos de la ronda (pausan automáticamente el reloj si surgen)
            if (controller != null && !controller.HasPendingEvent && !state.IsGameOver)
            {
                controller.CheckTurnEvent();
            }

            // Auto-guardado periódico
            if (!state.IsInitialEmbarkationPending && !state.IsGameOver)
            {
                SaveSystem.Save(state, SaveSystem.ActiveSlotIndex);
            }
        }
    }
}
