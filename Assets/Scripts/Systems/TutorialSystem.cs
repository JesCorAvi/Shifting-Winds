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
            return state.IsTutorialActive && state.CurrentTutorialStep < TutorialStepId.ExpeditionsAndEvents;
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
            if (next == TutorialStepId.Completed)
            {
                state.TutorialCompleted = true;
            }

            OnStepChanged?.Invoke(old, next);
            return next;
        }

        /// <summary>
        /// Intenta avanzar el tutorial si el jugador realiza la acción requerida por el paso actual.
        /// </summary>
        public static bool TryTriggerReactiveAction(GameState state, TutorialStepId triggeringStep)
        {
            if (state == null || !state.IsTutorialActive) return false;

            if (state.CurrentTutorialStep == triggeringStep)
            {
                NextStep(state);
                return true;
            }
            return false;
        }
    }
}
