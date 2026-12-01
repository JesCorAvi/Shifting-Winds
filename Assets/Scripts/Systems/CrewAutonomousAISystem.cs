using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Motor de Inteligencia Artificial Autónoma para tripulantes.
    /// Controla la máquina de estados de supervivencia, el consumo continuo de necesidades,
    /// la cola ordenada de prioridades de trabajo y las interrupciones biológicas de máxima prioridad.
    /// </summary>
    public static class CrewAutonomousAISystem
    {
        private static float continuousFoodAccumulator = 0f;

        /// <summary>
        /// Actualiza la simulación continua de todos los tripulantes autónomos vivos.
        /// </summary>
        public static void Update(GameState state, float dt)
        {
            if (state == null || state.Config == null || dt <= 0f)
                return;

            GameConfig config = state.Config;
            List<CrewMember> crewList = state.Crew;
            if (crewList == null || crewList.Count == 0)
                return;

            bool hasActiveRecreation = state.BuiltRooms(RoomType.Recreation).Any(r =>
                r != null && !r.IsBroken && r.Workers.Any(w =>
                    w != null && w.IsAlive && !w.IsImprisoned && !w.IsFighting && !w.IsOnExpedition &&
                    w.ActivityState == CrewActivityState.Working));

            bool tutorialGrace = TutorialSystem.IsLearningProtectionActive(state);

            for (int i = 0; i < crewList.Count; i++)
            {
                CrewMember crew = crewList[i];
                if (crew == null || !crew.IsAlive || crew.IsOnExpedition)
                    continue;

                if (!tutorialGrace)
                    UpdateCrewNeeds(crew, state, config, dt, hasActiveRecreation);
                UpdateCrewStateMachine(crew, state, config, dt);
            }

            UpdateContinuousProduction(state, config, dt);
            UpdateRoomAffinity(state, config, dt);
            RelationshipSystem.UpdateContinuousInteractions(state, config, dt);
        }

        /// <summary>
        /// Desgaste continuo de necesidades (hambre, energía, moral y salud) según la actividad actual.
        /// </summary>
        private static void UpdateCrewNeeds(CrewMember crew, GameState state, GameConfig config, float dt, bool hasActiveRecreation)
        {
            // Decaimiento continuo de hambre (salvo mientras come)
            if (crew.ActivityState != CrewActivityState.Eating)
            {
                float hungerDecay = config.hungerDecayPerSecond * dt;
                if (crew.HasTrait(TraitId.Gymrat))
                    hungerDecay *= 1.15f;
                crew.Hunger = Mathf.Clamp(crew.Hunger - hungerDecay, 0f, 100f);
            }

            // Gasto / recuperación de energía según actividad
            switch (crew.ActivityState)
            {
                case CrewActivityState.Working:
                case CrewActivityState.Studying:
                case CrewActivityState.Training:
                case CrewActivityState.Counseling:
                    float workEnergyCost = config.workEnergyCostPerSecond * dt;
                    if (crew.HasTrait(TraitId.Manitas))
                        workEnergyCost *= 0.85f;
                    if (crew.IsTraumaModerate(config))
                        workEnergyCost *= config.traumaEnergyDrainMultiplier;
                    crew.Energy = Mathf.Clamp(crew.Energy - workEnergyCost, 0f, 100f);
                    break;

                case CrewActivityState.Sleeping:
                    float sleepRecovery = config.sleepEnergyRecoveryPerSecond * dt;
                    if (state.IsNight)
                        sleepRecovery *= 1.10f; // Mejor descanso y recuperación en el sosiego nocturno
                    crew.Energy = Mathf.Clamp(crew.Energy + sleepRecovery, 0f, 100f);
                    crew.Trauma = Mathf.Clamp(crew.Trauma - (config.traumaRecoveryRest / config.secondsPerCycle) * dt, 0f, 100f);
                    break;

                case CrewActivityState.Idle:
                case CrewActivityState.Eating:
                case CrewActivityState.Imprisoned:
                case CrewActivityState.BeingCounseled:
                    float idleRecovery = config.idleEnergyRecoveryPerSecond * dt;
                    crew.Energy = Mathf.Clamp(crew.Energy + idleRecovery, 0f, 100f);
                    break;
            }

            // Progresión de maestría en el oficio activo (máximo +25%)
            if (crew.ActivityState == CrewActivityState.Working && !crew.IsFighting)
            {
                if (crew.CurrentJob.HasValue)
                    crew.AddJobMastery(crew.CurrentJob.Value, CrewMember.JobMasteryGainPerSecond * dt);
                else if (crew.AssignedRoom != null && CrewMember.TryGetJobForRoom(crew.AssignedRoom.Type, out CrewJobType roomJob))
                    crew.AddJobMastery(roomJob, CrewMember.JobMasteryGainPerSecond * dt);
            }

            // Decaimiento y recuperación continua de moral / Recreación en tiempo real
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);
            bool workingInRecreation = crew.ActivityState == CrewActivityState.Working &&
                                       crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt &&
                                       !crew.AssignedRoom.IsBroken && crew.AssignedRoom.Type == RoomType.Recreation;

            if (workingInRecreation)
            {
                float recGain = (config.recreationMoraleGain / cycleSecs) * crew.Efficiency(config) * crew.GetJobEffectivenessMultiplier(CrewJobType.Recreation) * dt;
                float recTraumaHeal = (config.traumaRecoveryRecreation / cycleSecs) * dt;
                crew.Morale = Mathf.Clamp(crew.Morale + recGain, 0f, 100f);
                crew.Trauma = Mathf.Clamp(crew.Trauma - recTraumaHeal, 0f, 100f);
            }
            else
            {
                float moraleDecay = (config.moraleBaseDecay / cycleSecs) * dt;
                if (crew.Hunger < config.criticalHungerThreshold || crew.Energy < config.criticalEnergyThreshold)
                    moraleDecay += (config.moraleLowNeedPenalty / cycleSecs) * dt;

                if (hasActiveRecreation)
                    moraleDecay -= (config.recreationTeamMoraleGain / cycleSecs) * dt;

                if (crew.HasTrait(TraitId.Optimista))
                    moraleDecay -= (config.optimistMoraleBonus / cycleSecs) * dt;
                else if (crew.HasTrait(TraitId.Pesimista))
                    moraleDecay += (config.pessimistMoralePenalty / cycleSecs) * dt;

                crew.Morale = Mathf.Clamp(crew.Morale - moraleDecay, 0f, 100f);
            }

            // Daño por inanición o agotamiento extremo
            if (crew.Hunger <= 0f)
            {
                float damage = (config.healthLossNoFood / config.secondsPerCycle) * dt;
                crew.Health = Mathf.Clamp(crew.Health - damage, 0f, crew.MaxHealth);
            }

            if (crew.Energy <= 0f)
            {
                float damage = (config.healthLossNoEnergy / config.secondsPerCycle) * dt;
                crew.Health = Mathf.Clamp(crew.Health - damage, 0f, crew.MaxHealth);
            }

            // Regeneración de salud si está bien alimentado y descansado
            if (crew.Hunger > config.healthRecoveryThreshold && crew.Energy > config.healthRecoveryThreshold && crew.Health < crew.MaxHealth)
            {
                float heal = (config.healthRecovery / config.secondsPerCycle) * dt;
                crew.Health = Mathf.Clamp(crew.Health + heal, 0f, crew.MaxHealth);
            }
        }

        /// <summary>
        /// Máquina de estados autónomos con prioridad de supervivencia (Hambre y Sueño) sobre el trabajo.
        /// </summary>
        private static void UpdateCrewStateMachine(CrewMember crew, GameState state, GameConfig config, float dt)
        {
            // 0a. Encarcelamiento: anula cualquier autonomía o rebeldía
            if (crew.IsImprisoned)
            {
                if (crew.ActivityState == CrewActivityState.WalkingToBrig)
                {
                    crew.ActivityTimer -= dt;
                    if (crew.ActivityTimer <= 0f)
                        crew.ActivityState = CrewActivityState.Imprisoned;
                }
                else
                {
                    crew.ActivityState = CrewActivityState.Imprisoned;
                    // Atender necesidades básicas en la celda
                    if (crew.Hunger < config.criticalHungerThreshold && state.Food > 0)
                    {
                        state.Food--;
                        crew.Hunger = Mathf.Clamp(crew.Hunger + config.eatingHungerRestore, 0f, 100f);
                    }
                }
                return;
            }

            // 0b. Pelea activa
            if (crew.IsFighting || crew.ActivityState == CrewActivityState.Fighting)
                return;

            // 0c. Reparación física de avería localizada
            if (crew.ActivityState == CrewActivityState.WalkingToBreakdown || crew.ActivityState == CrewActivityState.RepairingBreakdown)
                return;

            // 0d. Trauma severo: encierro forzado en Camas
            if (crew.IsTraumaSevere(config))
            {
                if (crew.ActivityState == CrewActivityState.Sleeping)
                {
                    crew.Energy = 100f;
                    return;
                }
                if (crew.ActivityState == CrewActivityState.WalkingToCabin)
                {
                    crew.ActivityTimer -= dt;
                    if (crew.ActivityTimer <= 0f)
                        crew.ActivityState = CrewActivityState.Sleeping;
                    return;
                }

                RoomState beds = state.GetFirstBedsWithSpace();
                if (beds != null && !beds.IsBroken)
                {
                    crew.TargetRoom = beds;
                    crew.ActivityState = CrewActivityState.WalkingToCabin;
                    crew.ActivityTimer = 1.0f;
                    return;
                }
                else
                {
                    if (crew.ActivityState == CrewActivityState.Working)
                    {
                        if (crew.AssignedRoom != null && crew.AssignedRoom.Type == RoomType.Beds)
                            crew.AssignedRoom.Unassign(crew);
                        crew.ActivityState = CrewActivityState.Idle;
                    }
                    return;
                }
            }

            // 1. Estados transicionales activos con temporizador
            if (crew.ActivityState == CrewActivityState.WalkingToKitchen)
            {
                crew.ActivityTimer -= dt;
                if (crew.ActivityTimer <= 0f)
                {
                    // Llegó a la cocina: consumir 1 ración global y comenzar a comer
                    if (state.Food > 0)
                    {
                        state.Food--;
                        crew.ActivityState = CrewActivityState.Eating;
                        crew.ActivityTimer = config.eatingDuration;
                    }
                    else
                    {
                        // No hay comida disponible: volver a Idle y reevaluar
                        crew.ActivityState = CrewActivityState.Idle;
                        EvaluateJobPriorities(crew, state, config);
                    }
                }
                return;
            }

            if (crew.ActivityState == CrewActivityState.Eating)
            {
                crew.ActivityTimer -= dt;
                // Restaurar hambre gradualmente segundo a segundo (~8 puntos/seg)
                float restoreRate = config.hungerRecoveryPerSecond > 0f ? config.hungerRecoveryPerSecond : 8f;
                crew.Hunger = Mathf.Clamp(crew.Hunger + restoreRate * dt, 0f, 100f);

                // Permanece comiendo hasta que su barra llegue al 95-100% o expire el tiempo
                if (crew.Hunger >= 95f || crew.ActivityTimer <= 0f)
                {
                    // Si no es cocinero de oficio y estaba asignado por error a la cocina, liberar
                    if (crew.AssignedRoom != null && crew.AssignedRoom.Type == RoomType.Kitchen && crew.CurrentJob != CrewJobType.Cook)
                    {
                        crew.AssignedRoom.Unassign(crew);
                    }

                    // Si tiene un puesto de trabajo válido asignado, regresar de inmediato a él
                    if (crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt && !crew.AssignedRoom.IsBroken)
                    {
                        crew.TargetRoom = crew.AssignedRoom;
                        crew.ActivityState = CrewActivityState.WalkingToStation;
                        crew.ActivityTimer = 1.0f;
                        return;
                    }

                    crew.ActivityState = CrewActivityState.Idle;
                    EvaluateJobPriorities(crew, state, config);
                }
                return;
            }

            if (crew.ActivityState == CrewActivityState.WalkingToCabin)
            {
                crew.ActivityTimer -= dt;
                if (crew.ActivityTimer <= 0f)
                {
                    crew.ActivityState = CrewActivityState.Sleeping;
                }
                return;
            }

            if (crew.ActivityState == CrewActivityState.Sleeping)
            {
                // Dormir hasta recuperar el 100% de energía
                if (crew.Energy >= 99.5f)
                {
                    crew.Energy = 100f;

                    // Si estaba asignado manualmente a Camas, liberar puesto de descanso
                    if (crew.AssignedRoom != null && crew.AssignedRoom.Type == RoomType.Beds)
                        crew.AssignedRoom.Unassign(crew);

                    // Si tiene un puesto de trabajo asignado, regresar inmediatamente a él
                    if (crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt && !crew.AssignedRoom.IsBroken)
                    {
                        crew.TargetRoom = crew.AssignedRoom;
                        crew.ActivityState = CrewActivityState.WalkingToStation;
                        crew.ActivityTimer = 1.0f;
                        return;
                    }

                    crew.ActivityState = CrewActivityState.Idle;
                    EvaluateJobPriorities(crew, state, config);
                }
                return;
            }

            // 2. Comprobación de Interrupción de Supervivencia: HAMBRE CRÍTICA (< 25%)
            if (crew.Hunger < config.criticalHungerThreshold && state.Food > 0)
            {
                RoomState kitchen = state.GetFirstBuiltRoom(RoomType.Kitchen);
                if (kitchen != null)
                {
                    // Desplazarse temporalmente a comer sin perder su asignación de trabajo
                    crew.TargetRoom = kitchen;
                    crew.ActivityState = CrewActivityState.WalkingToKitchen;
                    crew.ActivityTimer = 1.0f; // 1 segundo de caminata a la cocina
                    return;
                }
            }

            // 3. Comprobación de Interrupción de Descanso (Energía)
            // Durante la noche (22:00 a 06:00), el umbral de descanso es más permisivo (< 45%) para dormir
            float energyThreshold = state.IsNight ? config.nightEnergyRestThreshold : config.criticalEnergyThreshold;
            if (crew.Energy < energyThreshold)
            {
                RoomState beds = state.GetFirstBedsWithSpace();
                if (beds != null)
                {
                    // Desplazarse a descansar en literas sin perder su asignación de trabajo
                    crew.TargetRoom = beds;
                    crew.ActivityState = CrewActivityState.WalkingToCabin;
                    crew.ActivityTimer = 1.0f; // 1 segundo de caminata a camarotes
                    return;
                }
            }

            // 4. Desplazamiento a la estación de trabajo
            if (crew.ActivityState == CrewActivityState.WalkingToStation)
            {
                crew.ActivityTimer -= dt;
                if (crew.ActivityTimer <= 0f)
                {
                    if (crew.TargetRoom != null && crew.TargetRoom.IsBroken)
                    {
                        crew.ActivityState = CrewActivityState.Idle;
                        EvaluateJobPriorities(crew, state, config);
                    }
                    else
                    {
                        crew.ActivityState = CrewActivityState.Working;
                    }
                }
                return;
            }

            // Si la sala en la que está trabajando quedó averiada, abandonar el puesto
            if (crew.ActivityState == CrewActivityState.Working && crew.AssignedRoom != null && crew.AssignedRoom.IsBroken)
            {
                crew.AssignedRoom.Unassign(crew);
                crew.ActivityState = CrewActivityState.Idle;
                crew.CurrentJob = null;
                crew.TargetRoom = null;
                EvaluateJobPriorities(crew, state, config);
                return;
            }

            // 5. Reevaluación periódica de la Cola de Prioridades Autónomas
            crew.ReevaluateTimer -= dt;
            if (crew.ReevaluateTimer <= 0f || crew.ActivityState == CrewActivityState.Idle)
            {
                crew.ReevaluateTimer = config.aiPriorityEvaluationInterval;
                EvaluateJobPriorities(crew, state, config);
            }
        }

        /// <summary>
        /// Evalúa la lista ordenada de prioridades de un tripulante del índice 0 en adelante (Bucle de Prioridades Autónomas).
        /// </summary>
        public static void EvaluateJobPriorities(CrewMember crew, GameState state, GameConfig config)
        {
            if (crew == null || !crew.IsAlive || crew.IsOnExpedition || crew.IsImprisoned || crew.IsFighting || crew.IsTraumaSevere(config))
                return;

            // Inicializar cola si es nula
            if (crew.JobPriorities == null)
                crew.JobPriorities = new List<CrewJobType>();

            // Comprobación de rebeldía por Fe baja (moderada o crítica)
            bool shouldDisobey = false;
            if (crew.IsFaithCritical(config))
            {
                shouldDisobey = true;
            }
            else if (crew.IsFaithModerate(config))
            {
                shouldDisobey = (Random.value < config.faithDisobeyChance);
            }

            if (shouldDisobey)
            {
                CrewJobType[] allJobs = new[]
                {
                    CrewJobType.Helm, CrewJobType.Repair, CrewJobType.Cook,
                    CrewJobType.Sail, CrewJobType.Scout, CrewJobType.Recreation,
                    CrewJobType.Study, CrewJobType.Train, CrewJobType.Counsel, CrewJobType.Cartography
                };
                int start = Random.Range(0, allJobs.Length);
                for (int offset = 0; offset < allJobs.Length; offset++)
                {
                    CrewJobType randomJob = allJobs[(start + offset) % allJobs.Length];
                    RoomState freeRoom = FindAvailableRoomForJob(state, randomJob.ToRoomType(), crew);
                    if (freeRoom != null && !freeRoom.IsBroken)
                    {
                        if (crew.AssignedRoom != null) crew.AssignedRoom.Unassign(crew);
                        freeRoom.Assign(crew);
                        crew.CurrentJob = randomJob;
                        crew.TargetRoom = freeRoom;
                        crew.ActivityState = CrewActivityState.WalkingToStation;
                        crew.ActivityTimer = 1.0f;
                        return;
                    }
                }
            }

            // Si el tripulante no tiene tareas asignadas en su cola, permanece en su asignación manual o queda Idle
            if (crew.JobPriorities.Count == 0)
            {
                if (crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt && !crew.AssignedRoom.IsBroken)
                {
                    if (crew.ActivityState == CrewActivityState.WalkingToStation || crew.ActivityState == CrewActivityState.Working)
                        return;

                    // Si estaba Idle pero conserva su sala asignada, reincorporarse a ella
                    crew.TargetRoom = crew.AssignedRoom;
                    crew.ActivityState = CrewActivityState.WalkingToStation;
                    crew.ActivityTimer = 1.0f;
                    return;
                }

                // Si tenía un oficio asignado manualmente (ej. Cocinero) y quedó sin sala, reincorporarlo a un puesto libre
                if (crew.CurrentJob.HasValue)
                {
                    RoomType targetType = crew.CurrentJob.Value.ToRoomType();
                    RoomState availableRoom = FindAvailableRoomForJob(state, targetType, crew);
                    if (availableRoom != null && !availableRoom.IsBroken)
                    {
                        availableRoom.Assign(crew);
                        crew.TargetRoom = availableRoom;
                        crew.ActivityState = CrewActivityState.WalkingToStation;
                        crew.ActivityTimer = 1.0f;
                        return;
                    }
                }

                if (crew.ActivityState == CrewActivityState.Working || crew.ActivityState == CrewActivityState.WalkingToStation)
                {
                    if (crew.AssignedRoom != null)
                        crew.AssignedRoom.Unassign(crew);
                    crew.ActivityState = CrewActivityState.Idle;
                    crew.CurrentJob = null;
                    crew.TargetRoom = null;
                }
                return;
            }

            int currentPriorityIndex = int.MaxValue;
            if (crew.CurrentJob.HasValue && crew.ActivityState == CrewActivityState.Working)
            {
                currentPriorityIndex = crew.JobPriorities.IndexOf(crew.CurrentJob.Value);
                if (currentPriorityIndex < 0)
                    currentPriorityIndex = int.MaxValue;
            }

            for (int i = 0; i < crew.JobPriorities.Count; i++)
            {
                CrewJobType candidateJob = crew.JobPriorities[i];
                RoomType targetType = candidateJob.ToRoomType();

                // Si ya estamos trabajando en esta tarea y sigue siendo válida, mantenernos en ella
                if (crew.ActivityState == CrewActivityState.Working && crew.CurrentJob == candidateJob)
                {
                    if (JobRequiresWork(candidateJob, state) && crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt)
                        return; // Continuar en su puesto actual
                }

                // Si la tarea candidata no requiere trabajo (ej. casco 100% para Taller), pasar a la siguiente
                if (!JobRequiresWork(candidateJob, state))
                    continue;

                // Buscar sala construida del tipo requerido con hueco disponible
                RoomState availableRoom = FindAvailableRoomForJob(state, targetType, crew);
                if (availableRoom != null)
                {
                    // Si ya estamos en un trabajo de mayor o igual prioridad, no cambiar hacia peor prioridad
                    if (i >= currentPriorityIndex && crew.ActivityState == CrewActivityState.Working)
                        return;

                    // Promoción o asignación a nueva tarea prioritaria
                    if (crew.AssignedRoom != null)
                        crew.AssignedRoom.Unassign(crew);

                    availableRoom.Assign(crew);
                    crew.CurrentJob = candidateJob;
                    crew.TargetRoom = availableRoom;
                    crew.ActivityState = CrewActivityState.WalkingToStation;
                    crew.ActivityTimer = 1.0f; // Tiempo de desplazamiento a la estación
                    return;
                }
            }

            // Si ninguna tarea de la cola está disponible, quedar en reposo en cubierta (Idle)
            if (crew.ActivityState == CrewActivityState.Working)
            {
                if (crew.AssignedRoom != null)
                    crew.AssignedRoom.Unassign(crew);

                crew.CurrentJob = null;
                crew.TargetRoom = null;
                crew.ActivityState = CrewActivityState.Idle;
            }
        }

        /// <summary>
        /// Comprueba si una tarea requiere trabajo activo o si ya está saturada/completa (ej. Casco al 100%).
        /// </summary>
        private static bool JobRequiresWork(CrewJobType job, GameState state)
        {
            switch (job)
            {
                case CrewJobType.Repair:
                    // Si el casco ya está al 100% y no hay salas averiadas, no es prioritario
                    return state.Integrity < (state.Config != null ? state.Config.maxIntegrity : 100f) ||
                           state.AllStations.Any(r => r != null && r.IsBuilt && r.IsBroken);

                case CrewJobType.Helm:
                case CrewJobType.Cook:
                case CrewJobType.Sail:
                case CrewJobType.Scout:
                case CrewJobType.Recreation:
                case CrewJobType.Storage:
                case CrewJobType.Study:
                case CrewJobType.Train:
                case CrewJobType.Counsel:
                case CrewJobType.Cartography:
                default:
                    return true;
            }
        }

        /// <summary>
        /// Encuentra una sala o estación construida que tenga slots libres para un tripulante.
        /// </summary>
        private static RoomState FindAvailableRoomForJob(GameState state, RoomType type, CrewMember crew)
        {
            // Primero revisar estaciones exteriores
            if (state.ExteriorStations != null)
            {
                for (int i = 0; i < state.ExteriorStations.Count; i++)
                {
                    RoomState station = state.ExteriorStations[i];
                    if (station != null && station.IsBuilt && station.Type == type)
                    {
                        if (station.Workers.Contains(crew) || station.CanAcceptWorker)
                            return station;
                    }
                }
            }

            // Revisar salas interiores
            if (state.Rooms != null)
            {
                for (int i = 0; i < state.Rooms.Count; i++)
                {
                    RoomState room = state.Rooms[i];
                    if (room != null && room.IsBuilt && room.Type == type)
                    {
                        if (room.Workers.Contains(crew) || room.CanAcceptWorker)
                            return room;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Producción continua en tiempo real de Comida (Cocina) y Reparación del Casco (Taller).
        /// </summary>
        private static void UpdateContinuousProduction(GameState state, GameConfig config, float dt)
        {
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);

            // 1. Producción mínima garantizada de Comida en Cocinas (escalada por Fuerza) + bonificación por caza con arpón
            float totalFoodPerSecond = 0f;
            foreach (RoomState kitchen in state.BuiltRooms(RoomType.Kitchen))
            {
                if (kitchen == null || kitchen.IsBroken) continue;
                for (int i = 0; i < kitchen.Workers.Count; i++)
                {
                    CrewMember worker = kitchen.Workers[i];
                    if (worker == null || !worker.IsAlive || worker.IsFighting)
                        continue;

                    if (worker.ActivityState == CrewActivityState.Working)
                    {
                        float foodPerDay = (config.foodBasePerWorker + worker.Strength * config.foodPerStrength)
                                           * worker.Efficiency(config)
                                           * RelationshipSystem.TeamworkMultiplier(state, worker)
                                           * worker.GetJobEffectivenessMultiplier(CrewJobType.Cook);
                        if (worker.HasTrait(TraitId.Gymrat))
                            foodPerDay *= config.gymratWorkMultiplier;
                        totalFoodPerSecond += foodPerDay / Mathf.Max(1f, config.secondsPerDay);
                    }
                }
            }

            continuousFoodAccumulator += totalFoodPerSecond * dt;
            if (continuousFoodAccumulator >= 1f)
            {
                int gained = Mathf.FloorToInt(continuousFoodAccumulator);
                state.AddFood(gained, out int discarded);
                continuousFoodAccumulator -= gained;
            }

            // 2. Reparación continua en Talleres
            if (state.Integrity < config.maxIntegrity)
            {
                float totalRepairPerSecond = 0f;
                foreach (RoomState workshop in state.BuiltRooms(RoomType.Workshop))
                {
                    if (workshop == null || workshop.IsBroken) continue;
                    for (int i = 0; i < workshop.Workers.Count; i++)
                    {
                        CrewMember worker = workshop.Workers[i];
                        if (worker == null || !worker.IsAlive || worker.ActivityState != CrewActivityState.Working || worker.IsFighting)
                            continue;

                        float baseRepair = config.repairBasePerWorker + worker.Strength * config.repairPerStrength;
                        float workerRate = (baseRepair * worker.Efficiency(config) * RelationshipSystem.TeamworkMultiplier(state, worker) * worker.GetJobEffectivenessMultiplier(CrewJobType.Repair)) / cycleSecs;

                        if (worker.HasTrait(TraitId.Manitas))
                            workerRate *= config.manitasRepairMultiplier;

                        totalRepairPerSecond += workerRate;
                    }
                }

                state.Integrity = Mathf.Clamp(state.Integrity + totalRepairPerSecond * dt, 0f, config.maxIntegrity);
            }
        }

        /// <summary>
        /// Evolución suave y continua de afinidad entre tripulantes que comparten sala en tiempo real.
        /// Reducida drásticamente en un ~85-90% (~0.08 puntos/segundo) para que los vínculos tarden minutos en forjarse.
        /// </summary>
        private static void UpdateRoomAffinity(GameState state, GameConfig config, float dt)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            float baseRate = config.affinityRatePerSecond > 0f ? config.affinityRatePerSecond : 0.08f;

            // Recorrer todas las salas habitadas (interiores y exteriores)
            List<RoomState> allRooms = new List<RoomState>();
            if (state.Rooms != null)
                allRooms.AddRange(state.Rooms);
            if (state.ExteriorStations != null)
                allRooms.AddRange(state.ExteriorStations);

            for (int r = 0; r < allRooms.Count; r++)
            {
                RoomState room = allRooms[r];
                if (room == null || !room.IsBuilt || room.Workers.Count < 2)
                    continue;

                for (int i = 0; i < room.Workers.Count; i++)
                {
                    CrewMember a = room.Workers[i];
                    if (a == null || !a.IsAlive || a.IsOnExpedition)
                        continue;

                    for (int j = i + 1; j < room.Workers.Count; j++)
                    {
                        CrewMember b = room.Workers[j];
                        if (b == null || !b.IsAlive || b.IsOnExpedition)
                            continue;

                        // Modulación sutil por rasgos
                        float synergy = 1f;
                        if (a.HasTrait(TraitId.Extrovertido) || b.HasTrait(TraitId.Extrovertido))
                            synergy += 0.25f;
                        if (a.HasTrait(TraitId.Introvertido) || b.HasTrait(TraitId.Introvertido))
                            synergy -= 0.15f;
                        if (a.HasTrait(TraitId.Optimista) || b.HasTrait(TraitId.Optimista))
                            synergy += 0.15f;
                        if (a.HasTrait(TraitId.Pesimista) || b.HasTrait(TraitId.Pesimista))
                            synergy -= 0.15f;

                        float delta = baseRate * synergy * dt;
                        RelationshipSystem.Adjust(state, a, b, delta, null);
                    }
                }
            }
        }
    }
}
