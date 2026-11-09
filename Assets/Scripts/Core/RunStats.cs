using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Estadísticas de una partida. Alimentan el resumen de fin de run y la
    /// puntuación local.
    /// </summary>
    public class RunStats
    {
        public int EventsResolved;
        public int LootRuns;
        public int NodesVisited;
        public int CrewRecruited;
        public int CrewLost;
        public int FoodLooted;
        public int MaterialsLooted;
        public int TravelTurns;
        public int MaxThreatTier;

        public int Score(int turn)
        {
            int turnsSurvived = Mathf.Max(0, turn - 1);
            return turnsSurvived * 10
                   + NodesVisited * 30
                   + EventsResolved * 8
                   + LootRuns * 15
                   + FoodLooted * 2
                   + MaterialsLooted
                   + TravelTurns * 3
                   + MaxThreatTier * 40;
        }
    }
}
