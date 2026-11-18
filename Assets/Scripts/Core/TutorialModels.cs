using System;

namespace ShiftingWinds
{
    /// <summary>
    /// Identificadores de pasos secuenciales para el Tutorial Interactivo Paso a Paso.
    /// </summary>
    public enum TutorialStepId
    {
        None = 0,
        WelcomePrompt = 1,      // Modal inicial: ¿Iniciar entrenamiento o saltar?
        TopBarAndClock = 2,     // Paso 1/7: Recursos vitales, topes de almacén y reloj circadiano (0x/1x/2x/3x)
        CameraAndViews = 3,     // Paso 2/7: Paneo, zoom y transición entre cubierta exterior y bahías interiores
        CrewAndShiftStats = 4,  // Paso 3/7: Selección de tripulante, necesidades biológicas y desglose SHIFT
        AutonomousJobQueue = 5, // Paso 4/7: Cola de tareas autónomas JobPriorities e interrupciones biológicas
        RoomsAndBreakdowns = 6, // Paso 5/7: 8 bahías interiores (10 tipos de salas), estaciones y averías
        MapAndWinds = 7,        // Paso 6/7: Mapa de archipiélago, vientos rotatorios y Cartógrafo
        ExpeditionsAndEvents = 8,// Paso 7/7: Saqueo en tierra, dilemas morales y salud mental (Orientador)
        Completed = 9           // Tutorial finalizado
    }

    /// <summary>
    /// Datos de estado para la persistencia y gestión de la progresión del tutorial.
    /// </summary>
    [Serializable]
    public class TutorialState
    {
        public bool isCompleted = false;
        public TutorialStepId currentStep = TutorialStepId.None;

        public const int TotalInteractiveSteps = 7;

        public bool IsActive => !isCompleted && currentStep != TutorialStepId.None && currentStep != TutorialStepId.Completed;

        public int StepNumber
        {
            get
            {
                if (currentStep >= TutorialStepId.TopBarAndClock && currentStep <= TutorialStepId.ExpeditionsAndEvents)
                {
                    return (int)currentStep - (int)TutorialStepId.TopBarAndClock + 1;
                }
                return 0;
            }
        }

        public string StepDisplay => StepNumber > 0 ? $"{StepNumber}/{TotalInteractiveSteps}" : string.Empty;
    }
}
