using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Mejor marca local de la run. Usa PlayerPrefs para sobrevivir a reinicios
    /// sin introducir un sistema de guardado completo.
    /// </summary>
    public static class RunRecord
    {
        private const string BestScoreKey = "ShiftingWinds.BestScore";
        private const string BestTurnsKey = "ShiftingWinds.BestTurns";

        public static int BestScore => PlayerPrefs.GetInt(BestScoreKey, 0);
        public static int BestTurns => PlayerPrefs.GetInt(BestTurnsKey, 0);

        public static bool Submit(int score, int turns, out int bestScore, out int bestTurns)
        {
            int storedScore = BestScore;
            int storedTurns = BestTurns;

            bool newBest = score > storedScore
                           || (score == storedScore && turns > storedTurns);

            bestScore = Mathf.Max(storedScore, score);
            bestTurns = Mathf.Max(storedTurns, turns);

            if (score > storedScore)
                PlayerPrefs.SetInt(BestScoreKey, score);
            if (turns > storedTurns)
                PlayerPrefs.SetInt(BestTurnsKey, turns);
            PlayerPrefs.Save();

            return newBest;
        }
    }
}
