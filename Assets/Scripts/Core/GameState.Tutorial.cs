namespace ShiftingWinds
{
    public partial class GameState
    {
        public bool TutorialCompleted = false;
        public TutorialStepId CurrentTutorialStep = TutorialStepId.None;
        public bool TutorialObjectiveCompleted = false;
        public bool TutorialLootObjectiveSeen = false;

        /// <summary>
        /// Indica si el jugador se encuentra actualmente realizando el tutorial interactivo.
        /// </summary>
        public bool IsTutorialActive =>
            !TutorialCompleted &&
            CurrentTutorialStep != TutorialStepId.None &&
            CurrentTutorialStep != TutorialStepId.Completed;

        /// <summary>
        /// Devuelve el número de paso actual (1..7) o 0 si no está en un paso interactivo.
        /// </summary>
        public int TutorialStepNumber
        {
            get
            {
                if (CurrentTutorialStep >= TutorialStepId.TopBarAndClock && CurrentTutorialStep <= TutorialStepId.ExpeditionsAndEvents)
                {
                    return (int)CurrentTutorialStep - (int)TutorialStepId.TopBarAndClock + 1;
                }
                return 0;
            }
        }

        public TutorialState Tutorial => new TutorialState { isCompleted = TutorialCompleted, currentStep = CurrentTutorialStep };
    }
}
