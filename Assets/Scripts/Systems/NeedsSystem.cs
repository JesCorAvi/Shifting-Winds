using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Consumo de comida, desgaste de necesidades, moral y salud.
    /// Se resuelve después de la producción para que la comida del turno cuente.
    /// </summary>
    public static class NeedsSystem
    {
        private const float RecreationTeamMoraleBonus = 1f;

        public static void Resolve(GameState state, List<string> log)
        {
            List<CrewMember> living = state.Crew.Where(c => c.IsAlive).ToList();
            if (living.Count == 0)
                return;

            // Los más hambrientos comen primero.
            List<CrewMember> mealOrder = living.OrderBy(c => c.Hunger).ToList();
            int fed = 0;
            int unfed = 0;

            foreach (CrewMember crew in mealOrder)
            {
                crew.Hunger -= state.Config.hungerDecayPerTurn;

                if (state.Food > 0)
                {
                    state.Food -= state.Config.foodPerCrewPerTurn;
                    crew.Hunger += state.Config.hungerRecoverPerMeal;
                    fed++;
                }
                else
                {
                    // Sin ración, el hambre cae más rápido.
                    crew.Hunger -= state.Config.hungerDecayPerTurn;
                    unfed++;
                }
            }

            if (fed > 0)
                log.Add(Localization.T("log.rations", fed, state.Food));

            if (unfed > 0)
                log.Add(Localization.T("log.no_food", unfed));

            bool hasRecreationWorker = state.BuiltRooms(RoomType.Recreation)
                .Any(room => room.Workers.Any(c => c.IsAlive));

            foreach (CrewMember crew in living)
            {
                RoomType? roomType = crew.AssignedRoom != null && crew.AssignedRoom.IsBuilt
                    ? crew.AssignedRoom.Definition.type
                    : (RoomType?)null;

                if (roomType == RoomType.Beds)
                {
                    crew.Energy += state.Config.energyRestGain;
                    crew.Morale += state.Config.restingMoraleGain;
                    crew.Trauma -= state.Config.traumaRecoveryRest;
                }
                else if (roomType.HasValue)
                {
                    crew.Energy -= state.Config.energyWorkCost;
                }
                else
                {
                    crew.Energy += state.Config.energyIdleGain;
                }

                crew.Morale -= state.Config.moraleBaseDecay;

                if (crew.Hunger < state.Config.lowNeedThreshold || crew.Energy < state.Config.lowNeedThreshold)
                    crew.Morale -= state.Config.moraleLowNeedPenalty;

                if (roomType == RoomType.Recreation)
                {
                    crew.Morale += state.Config.recreationMoraleGain;
                    crew.Trauma -= state.Config.traumaRecoveryRecreation;
                }

                if (hasRecreationWorker)
                    crew.Morale += RecreationTeamMoraleBonus;

                if (crew.HasTrait(TraitId.Optimista))
                    crew.Morale += state.Config.optimistMoraleBonus;

                if (crew.HasTrait(TraitId.Pesimista))
                    crew.Morale -= state.Config.pessimistMoralePenalty;

                if (crew.Hunger <= 0f)
                    crew.Health -= state.Config.healthLossNoFood;

                if (crew.Energy <= 0f)
                    crew.Health -= state.Config.healthLossNoEnergy;

                if (crew.Hunger > state.Config.healthRecoveryThreshold
                    && crew.Energy > state.Config.healthRecoveryThreshold)
                {
                    crew.Health += state.Config.healthRecovery;
                }

                if (crew.Hunger <= 0f)
                    log.Add(Localization.T("log.starving", crew.FirstName));

                if (crew.Energy <= 0f)
                    log.Add(Localization.T("log.exhausted", crew.FirstName));

                crew.ClampValues();
            }
        }
    }
}
