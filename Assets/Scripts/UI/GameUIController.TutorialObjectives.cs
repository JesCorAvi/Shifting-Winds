using UnityEngine;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        /// <summary>
        /// Evalúa el objetivo del paso actual y lo completa cuando se cumple la condición.
        /// Se llama en cada Refresh, de modo que también funciona si el jugador realiza
        /// la acción con la tarjeta guía oculta (mapa, evento o cinemática).
        /// </summary>
        private void EvaluateTutorialObjective(GameState state)
        {
            if (controller == null || state == null || !state.IsTutorialActive || state.TutorialObjectiveCompleted)
                return;

            // Cualquier expedición de saqueo resuelta durante el tutorial cuenta para
            // la primera misión, incluso si ocurrió antes de llegar al paso 7.
            if (controller.HasLootResult)
                state.TutorialLootObjectiveSeen = true;

            switch (state.CurrentTutorialStep)
            {
                case TutorialStepId.AutonomousJobQueue:
                    if (TutorialSystem.HasCookAndMechanic(state))
                        TutorialSystem.TryCompleteObjective(state);
                    break;

                case TutorialStepId.RoomsAndBreakdowns:
                    if (TutorialSystem.HasBuiltNewRoom(state))
                        TutorialSystem.TryCompleteObjective(state);
                    break;

                case TutorialStepId.MapAndWinds:
                    // Refuerzo por si el mapa ya estaba abierto al entrar en el paso.
                    if (IsOpen(mapModal))
                        TutorialSystem.TryCompleteObjective(state);
                    break;

                case TutorialStepId.ExpeditionsAndEvents:
                    if (state.TutorialLootObjectiveSeen)
                        TutorialSystem.TryCompleteObjective(state);
                    break;
            }
        }
    }
}
