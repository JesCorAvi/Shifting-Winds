using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Extensión parcial de GameController para la orquestación del bucle de simulación en tiempo real continuo.
    /// </summary>
    public partial class GameController
    {
        public SimulationTimeSystem SimulationTime { get; } = new SimulationTimeSystem();

        public SimulationSpeed SimulationSpeed => SimulationTime.CurrentSpeed;
        public float SpeedMultiplier => SimulationTime.SpeedMultiplier;

        public void SetSimulationSpeed(SimulationSpeed speed)
        {
            SimulationTime.SetSpeed(speed);
            NotifyStateChanged();
        }

        public void ToggleSimulationPause()
        {
            SimulationTime.TogglePause();
            NotifyStateChanged();
        }

        private void Update()
        {
            if (State != null && !State.IsGameOver && !State.IsInitialEmbarkationPending)
            {
                SimulationTime.UpdateSimulation(State, Time.unscaledDeltaTime, this);
            }
        }
    }
}
