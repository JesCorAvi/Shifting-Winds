using System.Collections.Generic;

namespace ShiftingWinds
{
    /// <summary>
    /// Orden de resolución de un turno. Mantenerlo aquí permite probar la
    /// simulación sin depender de la UI.
    /// </summary>
    public static class TurnResolver
    {
        public static List<string> Resolve(GameState state)
        {
            List<string> log = new List<string>();
            log.Add(Localization.T("log.turn", state.Turn));

            RoomSystem.Resolve(state, log);
            NeedsSystem.Resolve(state, log);
            RelationshipSystem.ResolveTurn(state, log);
            IntegritySystem.Resolve(state, log);
            MapSystem.ResolveTurn(state, log);

            state.CleanupDeadCrew(log);
            state.CheckGameOver();

            if (state.IsGameOver)
                log.Add(state.GameOverReason);

            state.Turn++;
            DifficultySystem.UpdateMaxTier(state);
            return log;
        }
    }
}
