using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Producción de las salas que generan recursos.
    /// En Fase 1 solo la Cocina produce Comida de forma directa.
    /// </summary>
    public static class RoomSystem
    {
        public static void Resolve(GameState state, List<string> log)
        {
            float foodProduced = 0f;

            foreach (RoomState kitchen in state.BuiltRooms(RoomType.Kitchen))
                foodProduced += EstimateFoodProduction(kitchen, state.Config);

            int roundedFood = Mathf.RoundToInt(foodProduced);
            if (roundedFood > 0)
            {
                state.Food += roundedFood;
                log.Add(Localization.T("log.kitchen", roundedFood));
            }
        }

        /// <summary>
        /// Estimación usada por la UI para mostrar la producción del turno actual.
        /// </summary>
        public static float EstimateFoodProduction(RoomState kitchen, GameConfig config)
        {
            if (kitchen == null || !kitchen.IsBuilt || kitchen.Definition.type != RoomType.Kitchen)
                return 0f;

            float total = 0f;
            foreach (CrewMember worker in kitchen.Workers)
            {
                if (worker == null || !worker.IsAlive)
                    continue;

                float baseAmount = config.foodBasePerWorker + worker.Strength * config.foodPerStrength;
                float amount = baseAmount * worker.Efficiency(config);

                if (worker.HasTrait(TraitId.Gymrat))
                    amount *= config.gymratWorkMultiplier;

                total += amount;
            }

            return total;
        }
    }
}
