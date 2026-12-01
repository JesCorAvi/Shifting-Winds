using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Producción de las salas que generan recursos.
    /// La Cocina produce Comida; la afinidad con los compañeros de sala
    /// modula la eficiencia de cada trabajador.
    /// </summary>
    public static class RoomSystem
    {
        public static void Resolve(GameState state, List<string> log)
        {
            float foodProduced = 0f;

            foreach (RoomState kitchen in state.BuiltRooms(RoomType.Kitchen))
                foodProduced += EstimateFoodProduction(kitchen, state);

            int roundedFood = Mathf.RoundToInt(foodProduced);
            if (roundedFood > 0)
            {
                state.Food += roundedFood;
                log.Add(Localization.T("log.kitchen", roundedFood));
            }
        }

        /// <summary>
        /// Estimación diaria usada por la UI para mostrar la producción de la cocina.
        /// Los campos de configuración de comida están expresados por día de simulación.
        /// </summary>
        public static float EstimateFoodProduction(RoomState kitchen, GameState state)
        {
            if (state == null || kitchen == null || !kitchen.IsBuilt || kitchen.Definition.type != RoomType.Kitchen)
                return 0f;

            GameConfig config = state.Config;
            float total = 0f;
            foreach (CrewMember worker in kitchen.Workers)
            {
                if (worker == null || !worker.IsAlive)
                    continue;

                float baseAmount = config.foodBasePerWorker + worker.Strength * config.foodPerStrength;
                float amount = baseAmount * worker.Efficiency(config);
                amount *= RelationshipSystem.TeamworkMultiplier(state, worker);
                amount *= worker.GetJobEffectivenessMultiplier(CrewJobType.Cook);

                if (worker.HasTrait(TraitId.Gymrat))
                    amount *= config.gymratWorkMultiplier;

                total += amount;
            }

            return total;
        }
    }
}
