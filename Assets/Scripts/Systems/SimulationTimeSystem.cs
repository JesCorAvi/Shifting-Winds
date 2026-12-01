using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Reloj circadiano (24 horas) y motor de simulación continua en tiempo real.
    /// Controla las velocidades de simulación (Pausa, 1x, 2x, 3x), el paso del día (amanecer a las 06:00),
    /// el director de eventos narrativos asíncrono y la meteorología dinámica independiente.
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
                    case SimulationSpeed.Ultra:
                        return 2f;
                    default:
                        return 1f;
                }
            }
        }

        public float DayProgress(GameState state)
        {
            return state != null ? Mathf.Clamp01(state.DayTimeNormalized) : 0.25f;
        }

        public float CycleProgress(GameConfig config)
        {
            float total = config != null ? Mathf.Max(1f, config.secondsPerCycle) : 60f;
            return Mathf.Clamp01(CycleTimer / total);
        }

        public void SetSpeed(SimulationSpeed speed)
        {
            CurrentSpeed = speed == SimulationSpeed.Ultra ? SimulationSpeed.Fast : speed;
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
        /// Actualiza la simulación continua. Se invoca desde el bucle Update() principal.
        /// </summary>
        public void UpdateSimulation(GameState state, float unscaledDeltaTime, GameController controller)
        {
            if (state == null || state.Config == null || state.IsGameOver || state.IsInitialEmbarkationPending)
                return;

            float dt = Mathf.Min(unscaledDeltaTime, 0.2f) * SpeedMultiplier;
            if (dt <= 0f)
                return;

            GameConfig config = state.Config;
            bool tutorialProtection = TutorialSystem.IsLearningProtectionActive(state);

            // 1. Simulación continua de tripulantes autónomos y colas de prioridades
            CrewAutonomousAISystem.Update(state, dt);

            // 1b. Salud psicológica (Fe, Trauma, Orientador)
            CrewMentalHealthSystem.Update(state, config, dt, controller);

            // 1c. Sinergias de amigos y peleas de rivales en salas
            if (!tutorialProtection)
                RoomSynergyAndFightsSystem.Update(state, config, dt, controller);

            // 1d. Estudio y entrenamiento SHIFT (Biblioteca y Gimnasio)
            TrainingAndStudySystem.Update(state, config, dt, controller);

            // 1e. Averías localizadas y reparaciones físicas del Taller
            if (!tutorialProtection)
            {
                ShipBreakdownSystem.Update(state, config, dt, controller);
            }

            // 2. Desgaste continuo de integridad del casco
            if (!tutorialProtection)
                UpdateContinuousHullWear(state, config, dt);

            // 3. Avance continuo de viaje en curso
            UpdateContinuousTravel(state, config, dt, controller);

            // 3b. Avance continuo de expedición en curso (saqueo en tierra)
            UpdateContinuousExpedition(state, config, dt, controller);

            // 4. Reloj Circadiano de 24 Horas (congelado durante el tutorial)
            if (!tutorialProtection)
                UpdateCircadianClock(state, config, dt, controller);

            // 5. Director Narrativo Asíncrono
            UpdateNarrativeDirector(state, config, dt, controller);

            // 6. Meteorología Dinámica Asíncrona (Rotación de vientos)
            if (!tutorialProtection)
                UpdateDynamicWeather(state, config, dt, controller);
        }

        /// <summary>
        /// Avanza el reloj circadiano y gestiona la transición orgánica al amanecer (06:00 AM / Día + 1).
        /// </summary>
        private void UpdateCircadianClock(GameState state, GameConfig config, float dt, GameController controller)
        {
            float daySeconds = config.secondsPerDay > 0f ? config.secondsPerDay : 180f;
            float prevNormalized = state.DayTimeNormalized;
            float deltaNormalized = dt / daySeconds;
            float nextNormalized = prevNormalized + deltaNormalized;

            const float DawnThreshold = 0.25f; // 06:00 AM (6h / 24h = 0.25)

            // Detectar cruce del amanecer de 06:00 AM
            bool crossedDawn = false;
            if (nextNormalized >= 1.0f)
            {
                float wrapped = nextNormalized - 1.0f;
                state.DayTimeNormalized = wrapped;
                crossedDawn = (prevNormalized < DawnThreshold && nextNormalized >= DawnThreshold) ||
                              (wrapped >= DawnThreshold);
            }
            else
            {
                state.DayTimeNormalized = nextNormalized;
                crossedDawn = (prevNormalized < DawnThreshold && nextNormalized >= DawnThreshold);
            }

            // Acumulador de compatibilidad para medidores legado
            float cycleSecs = config.secondsPerCycle > 0f ? config.secondsPerCycle : 60f;
            CycleTimer = (CycleTimer + dt) % cycleSecs;

            if (crossedDawn)
            {
                OnNewDayDawn(state, config, controller);
            }
        }

        /// <summary>
        /// Se dispara orgánicamente al amanecer (06:00 AM): avanza el día, actualiza presión y repone el mapa.
        /// No bloquea ni fuerza eventos narrativos en ese instante exacto.
        /// </summary>
        private void OnNewDayDawn(GameState state, GameConfig config, GameController controller)
        {
            state.Turn++;
            DifficultySystem.UpdateMaxTier(state);

            // Reponer cargas de saqueo en nodos del mapa
            List<string> replenishLog = new List<string>();
            MapSystem.ReplenishNodes(state, replenishLog);
            if (controller != null)
            {
                for (int i = 0; i < replenishLog.Count; i++)
                    controller.AddLog(replenishLog[i]);
            }

            controller?.AddLog(Localization.T("log.new_day", state.Turn));

            // Auto-guardado diario seguro
            if (!state.IsInitialEmbarkationPending && !state.IsGameOver)
            {
                SaveSystem.Save(state, SaveSystem.ActiveSlotIndex);
            }
        }

        /// <summary>
        /// Director de eventos narrativos asíncrono con temporizador estocástico modulado por la dificultad.
        /// </summary>
        private void UpdateNarrativeDirector(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (TutorialSystem.IsLearningProtectionActive(state))
            {
                state.EventDirectorTimer = Mathf.Max(state.EventDirectorTimer, 60f);
                return;
            }

            state.EventDirectorTimer -= dt;
            if (state.EventDirectorTimer <= 0f)
            {
                // Calcular siguiente intervalo aleatorio
                float minSec = config.minEventIntervalSeconds > 0f ? config.minEventIntervalSeconds : 45f;
                float maxSec = config.maxEventIntervalSeconds > minSec ? config.maxEventIntervalSeconds : 120f;

                int tier = DifficultySystem.GetTier(state);
                float pressureModifier = Mathf.Clamp(1.0f - (tier * 0.08f), 0.65f, 1.0f);
                state.EventDirectorTimer = UnityEngine.Random.Range(minSec, maxSec) * pressureModifier;

                // Evaluar si surge un evento o dilema moral
                if (controller != null && !controller.HasPendingEvent && !state.IsGameOver && !state.IsInitialEmbarkationPending)
                {
                    controller.CheckNarrativeEvent();
                }
            }
        }

        /// <summary>
        /// Meteorología dinámica: actualiza el temporizador de rotación de vientos y emite avisos de cambio inminente.
        /// </summary>
        private void UpdateDynamicWeather(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state.Map == null || state.Map.IsTraveling)
                return; // En vuelo las corrientes se mantienen estables

            float daySeconds = config.secondsPerDay > 0f ? config.secondsPerDay : 180f;
            float inGameHoursPassed = dt * (24f / daySeconds);
            state.WindShiftTimerHours += inGameHoursPassed;

            // Alerta previa de cambio inminente de corrientes
            if (state.IsWindShiftImminent && !state.WindShiftWarningEmitted)
            {
                state.WindShiftWarningEmitted = true;
                controller?.AddLog(Localization.T("log.wind_shift_imminent"));
            }

            // Giro meteorológico
            if (state.WindShiftTimerHours >= state.HoursUntilWindShift)
            {
                WindSystem.AdvanceWindPattern(state, null);
                if (controller != null)
                {
                    WindPatternDefinition pattern = WindSystem.GetActivePattern(state);
                    if (pattern != null)
                        controller.AddLog(Localization.T("log.wind_shift", Localization.WindPatternName(pattern)));
                }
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
            if (state.Map != null && state.Map.IsTraveling)
                wearRate *= 1.35f; // Mayor estrés estructural al surcar corrientes activas
            if (hasPilot)
                wearRate *= config.pilotWearMultiplier;

            // Drenaje continuo extra por cada sala con avería localizada activa
            int brokenCount = state.AllStations.Count(r => r != null && r.IsBuilt && r.IsBroken);
            float breakdownWear = brokenCount * config.roomBreakdownIntegrityDrainPerSecond;

            state.Integrity = Mathf.Clamp(state.Integrity - (wearRate + breakdownWear) * dt, 0f, config.maxIntegrity);
            state.CheckGameOver();
        }

        /// <summary>
        /// Avance continuo del progreso de viaje entre islas con cuenta atrás en segundos en tiempo real.
        /// </summary>
        private void UpdateContinuousTravel(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state.Map == null || state.Map.Travel == null)
                return;

            MapTravel travel = state.Map.Travel;
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);

            if (travel.TotalDurationSeconds <= 0f)
            {
                travel.TotalDurationSeconds = Mathf.Max(1f, travel.TotalTurns * cycleSecs);
                travel.RemainingSeconds = Mathf.Max(1f, travel.TurnsRemaining * cycleSecs);
            }

            travel.RemainingSeconds -= dt;
            int prevTurns = travel.TurnsRemaining;
            travel.TurnsRemaining = Mathf.Max(0, Mathf.CeilToInt(travel.RemainingSeconds / cycleSecs));

            if (travel.TurnsRemaining < prevTurns && travel.TurnsRemaining > 0)
            {
                string destination = MapSystem.GetNodeName(state, travel.ToNodeIndex);
                controller?.AddLog(Localization.T("log.travel_progress", destination, travel.TurnsRemaining));
            }

            if (travel.RemainingSeconds <= 0f)
            {
                travel.RemainingSeconds = 0f;
                travel.TurnsRemaining = 0;
                string destination = MapSystem.GetNodeName(state, travel.ToNodeIndex);
                state.Map.CurrentNodeIndex = travel.ToNodeIndex;
                state.Map.Travel = null;
                state.Map.IsLanded = true;
                state.Map.VisitNode(state.Map.CurrentNodeIndex);
                MapSystem.UpdateNodeDiscovery(state);

                if (state.Stats != null)
                {
                    state.Stats.NodesVisited++;
                    state.Stats.TravelTurns += travel.TotalTurns;
                }

                controller?.AddLog(Localization.T("log.arrived", destination));
                AudioManager.PlayShipArriveLand();
                controller?.NotifyStateChanged();
            }
        }

        /// <summary>
        /// Avance continuo del progreso de expedición de saqueo en tierra con cuenta atrás en tiempo real.
        /// </summary>
        private void UpdateContinuousExpedition(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state.Map == null || state.Map.Expedition == null)
                return;

            MapExpedition expedition = state.Map.Expedition;
            float cycleSecs = config.EffectiveExpeditionSecondsPerTurn;

            if (expedition.TotalDurationSeconds <= 0f)
            {
                expedition.TotalDurationSeconds = Mathf.Max(5f, expedition.TotalTurns * cycleSecs);
                expedition.RemainingSeconds = Mathf.Max(5f, expedition.TurnsRemaining * cycleSecs);
            }

            expedition.RemainingSeconds -= dt;
            int prevTurns = expedition.TurnsRemaining;
            expedition.TurnsRemaining = Mathf.Max(0, Mathf.CeilToInt(expedition.RemainingSeconds / cycleSecs));

            // Sincronizar en los tripulantes asignados a la expedición
            for (int i = 0; i < expedition.Looters.Count; i++)
            {
                if (expedition.Looters[i] != null)
                    expedition.Looters[i].ExpeditionTurnsRemaining = expedition.TurnsRemaining;
            }

            if (expedition.TurnsRemaining < prevTurns && expedition.TurnsRemaining > 0)
            {
                string nodeName = MapSystem.GetNodeName(state, expedition.NodeIndex);
                controller?.AddLog(Localization.T("log.expedition_progress", nodeName, expedition.TurnsRemaining));
            }

            if (expedition.RemainingSeconds <= 0f)
            {
                expedition.RemainingSeconds = 0f;
                expedition.TurnsRemaining = 0;

                for (int i = 0; i < expedition.Looters.Count; i++)
                {
                    if (expedition.Looters[i] != null)
                        expedition.Looters[i].ExpeditionTurnsRemaining = 0;
                }

                // Resolver retorno automático e inicio de evento/botín de saqueo en tiempo real
                controller?.CheckExpeditionReturn();
            }
        }

        /// <summary>
        /// Método de compatibilidad legado para forzar la resolución de un ciclo completo (utilizado en tests).
        /// </summary>
        public void CompleteCycle(GameState state, GameConfig config, GameController controller)
        {
            OnNewDayDawn(state, config, controller);
        }
    }
}
