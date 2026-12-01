using System;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Máquina de estados desacoplada para el Tutorial Interactivo Paso a Paso.
    /// Controla el paso actual, la protección durante el aprendizaje (pausando averías y eventos hostiles)
    /// y gestiona tanto el avance manual ("Siguiente") como los disparadores reactivos por acciones del jugador.
    /// </summary>
    public static class TutorialSystem
    {
        public static event Action<TutorialStepId, TutorialStepId> OnStepChanged;

        /// <summary>
        /// Determina si las averías y eventos narrativos hostiles deben pausarse/posponerse
        /// para no saturar al jugador mientras asimila las mecánicas base.
        /// </summary>
        public static bool IsLearningProtectionActive(GameState state)
        {
            if (state == null) return false;
            return state.IsTutorialActive;
        }

        /// <summary>
        /// Muestra el diálogo inicial de bienvenida al cerrar el embarque de nueva partida.
        /// </summary>
        public static void ShowWelcomePrompt(GameState state)
        {
            if (state == null) return;
            TutorialStepId old = state.CurrentTutorialStep;
            state.CurrentTutorialStep = TutorialStepId.WelcomePrompt;
            state.TutorialCompleted = false;
            state.TutorialObjectiveCompleted = false;
            state.TutorialLootObjectiveSeen = false;
            OnStepChanged?.Invoke(old, TutorialStepId.WelcomePrompt);
        }

        /// <summary>
        /// Inicia formalmente el recorrido interactivo en el Paso 1/7 (TopBarAndClock).
        /// </summary>
        public static void StartTutorial(GameState state)
        {
            if (state == null) return;
            TutorialStepId old = state.CurrentTutorialStep;
            state.CurrentTutorialStep = TutorialStepId.TopBarAndClock;
            state.TutorialCompleted = false;
            state.TutorialObjectiveCompleted = false;
            state.TutorialLootObjectiveSeen = false;
            OnStepChanged?.Invoke(old, TutorialStepId.TopBarAndClock);
        }

        /// <summary>
        /// Da por finalizado o cancelado el tutorial, marcándolo como completado.
        /// </summary>
        public static void SkipTutorial(GameState state)
        {
            if (state == null) return;
            TutorialStepId old = state.CurrentTutorialStep;
            state.CurrentTutorialStep = TutorialStepId.Completed;
            state.TutorialCompleted = true;
            OnStepChanged?.Invoke(old, TutorialStepId.Completed);
        }

        /// <summary>
        /// Reinicia el tutorial desde el Paso 1/7 a petición del jugador desde el menú.
        /// </summary>
        public static void RestartTutorial(GameState state)
        {
            if (state == null) return;
            TutorialStepId old = state.CurrentTutorialStep;
            state.TutorialCompleted = false;
            state.CurrentTutorialStep = TutorialStepId.TopBarAndClock;
            state.TutorialObjectiveCompleted = false;
            state.TutorialLootObjectiveSeen = false;
            OnStepChanged?.Invoke(old, TutorialStepId.TopBarAndClock);
        }

        /// <summary>
        /// Avanza secuencialmente al siguiente paso interactivo.
        /// </summary>
        public static TutorialStepId NextStep(GameState state)
        {
            if (state == null) return TutorialStepId.None;

            TutorialStepId old = state.CurrentTutorialStep;
            TutorialStepId next = TutorialStepId.Completed;

            switch (old)
            {
                case TutorialStepId.WelcomePrompt:
                    next = TutorialStepId.TopBarAndClock;
                    break;
                case TutorialStepId.TopBarAndClock:
                    next = TutorialStepId.CameraAndViews;
                    break;
                case TutorialStepId.CameraAndViews:
                    next = TutorialStepId.CrewAndShiftStats;
                    break;
                case TutorialStepId.CrewAndShiftStats:
                    next = TutorialStepId.AutonomousJobQueue;
                    break;
                case TutorialStepId.AutonomousJobQueue:
                    next = TutorialStepId.RoomsAndBreakdowns;
                    break;
                case TutorialStepId.RoomsAndBreakdowns:
                    next = TutorialStepId.MapAndWinds;
                    break;
                case TutorialStepId.MapAndWinds:
                    next = TutorialStepId.ExpeditionsAndEvents;
                    break;
                case TutorialStepId.ExpeditionsAndEvents:
                    next = TutorialStepId.Completed;
                    break;
                default:
                    next = TutorialStepId.Completed;
                    break;
            }

            state.CurrentTutorialStep = next;
            state.TutorialObjectiveCompleted = false;
            if (next == TutorialStepId.Completed)
            {
                state.TutorialCompleted = true;
            }

            OnStepChanged?.Invoke(old, next);
            return next;
        }

        /// <summary>
        /// Marca como completado el objetivo del paso actual. El jugador debe pulsar
        /// Siguiente para avanzar; así puede leer el resultado y el refuerzo visual.
        /// </summary>
        public static bool TryCompleteObjective(GameState state)
        {
            if (state == null || !state.IsTutorialActive || state.TutorialObjectiveCompleted)
                return false;

            state.TutorialObjectiveCompleted = true;
            return true;
        }

        /// <summary>
        /// Disparador reactivo de una acción concreta. Completa el objetivo del paso
        /// si la acción coincide con el paso actual, pero no avanza automáticamente.
        /// </summary>
        public static bool TryTriggerReactiveAction(GameState state, TutorialStepId triggeringStep)
        {
            if (state == null || !state.IsTutorialActive)
                return false;

            if (state.CurrentTutorialStep != triggeringStep)
                return false;

            return TryCompleteObjective(state);
        }

        public static bool CanAdvanceFromObjective(GameState state)
        {
            return state == null || !state.IsTutorialActive || state.TutorialObjectiveCompleted;
        }

        /// <summary>
        /// Comprueba que haya al menos un cocinero y un mecánico distintos, ya sea por
        /// cola de prioridades o por asignación manual a Cocina/Taller.
        /// </summary>
        public static bool HasCookAndMechanic(GameState state)
        {
            if (state == null || state.Crew == null)
                return false;

            CrewMember cook = null;
            CrewMember mechanic = null;

            for (int i = 0; i < state.Crew.Count; i++)
            {
                CrewMember crew = state.Crew[i];
                if (crew == null || !crew.IsAlive)
                    continue;

                if (cook == null && IsCook(crew))
                    cook = crew;
                if (mechanic == null && IsMechanic(crew))
                    mechanic = crew;

                if (cook != null && mechanic != null && cook != mechanic)
                    return true;
            }

            return false;
        }

        private static bool IsCook(CrewMember crew)
        {
            if (crew.JobPriorities != null && crew.JobPriorities.Contains(CrewJobType.Cook))
                return true;
            if (crew.CurrentJob == CrewJobType.Cook)
                return true;
            return crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt
                   && crew.AssignedRoom.Type == RoomType.Kitchen;
        }

        private static bool IsMechanic(CrewMember crew)
        {
            if (crew.JobPriorities != null && crew.JobPriorities.Contains(CrewJobType.Repair))
                return true;
            if (crew.CurrentJob == CrewJobType.Repair)
                return true;
            return crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt
                   && crew.AssignedRoom.Type == RoomType.Workshop;
        }

        /// <summary>
        /// Comprueba que el jugador haya construido al menos una sala nueva
        /// (las salas iniciales no son construibles).
        /// </summary>
        public static bool HasBuiltNewRoom(GameState state)
        {
            if (state == null || state.Rooms == null)
                return false;

            for (int i = 0; i < state.Rooms.Count; i++)
            {
                RoomState room = state.Rooms[i];
                if (room != null && room.IsBuilt && room.Definition != null && room.Definition.buildable)
                    return true;
            }

            return false;
        }
    }
}
