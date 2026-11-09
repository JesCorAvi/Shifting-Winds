using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Curva de dificultad infinita: cada cierto número de turnos sube la
    /// presión del viento, encareciendo el desgaste y aumentando la frecuencia
    /// de eventos y peligros.
    /// </summary>
    public static class DifficultySystem
    {
        public static int GetTier(GameState state)
        {
            if (state == null || state.Config == null)
                return 0;

            GameConfig config = state.Config;
            int interval = Mathf.Max(1, config.difficultyTierTurns);
            int rawTier = Mathf.Max(0, state.Turn - 1) / interval;
            return Mathf.Clamp(rawTier, 0, Mathf.Max(0, config.difficultyMaxTier));
        }

        public static void UpdateMaxTier(GameState state)
        {
            if (state == null || state.Stats == null)
                return;

            state.Stats.MaxThreatTier = Mathf.Max(state.Stats.MaxThreatTier, GetTier(state));
        }

        public static float GetExtraHullWear(GameState state)
        {
            if (state == null || state.Config == null)
                return 0f;

            return GetTier(state) * state.Config.difficultyHullWearPerTier;
        }

        public static float GetEventChanceBonus(GameState state)
        {
            if (state == null || state.Config == null)
                return 0f;

            return GetTier(state) * state.Config.difficultyEventChancePerTier;
        }

        public static float GetLandedDangerBonus(GameState state)
        {
            if (state == null || state.Config == null)
                return 0f;

            return GetTier(state) * state.Config.difficultyLandedDangerPerTier;
        }

        public static string GetTierName(int tier)
        {
            int clamped = Mathf.Clamp(tier, 0, 4);
            return Localization.T($"ui.threat.{clamped}");
        }
    }
}
