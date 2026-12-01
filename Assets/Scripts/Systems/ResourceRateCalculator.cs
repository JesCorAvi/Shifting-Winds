using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Desglose calculado en tiempo real del superávit o déficit diario (por ciclo de 24h)
    /// para los recursos principales de la barra superior.
    /// </summary>
    public struct DailyResourceRates
    {
        public float FoodConsumptionPerDay;
        public float FoodMinProdPerDay;
        public float FoodMaxProdPerDay;
        public int LivingCrewCount;
        public int ActiveCooksCount;
        public float FoodNetMinPerDay;
        public float FoodNetMaxPerDay;

        public int BrokenRoomsCount;
        public int PendingRepairMaterialCost;
        public float MaterialsNetPerDay;

        public float MoraleBaseDecayPerDay;
        public float MoraleLowNeedsPenaltyPerDay;
        public int LowNeedsCrewCount;
        public float MoraleRecreationGainPerDay;
        public bool HasActiveRecreation;
        public int RecreationWorkersCount;
        public float MoraleTraitsNetPerDay;
        public int OptimistCount;
        public int PessimistCount;
        public float MoraleFriendsBonusPerDay;
        public float MoraleNetPerDay;

        public float HullBaseAndPressureWearPerDay;
        public bool IsTraveling;
        public bool HasActivePilot;
        public float HullBreakdownDrainPerDay;
        public float HullWorkshopRepairPerDay;
        public float HullNetPerDay;
    }

    public static class ResourceRateCalculator
    {
        public static DailyResourceRates Calculate(GameState state)
        {
            DailyResourceRates r = new DailyResourceRates();
            if (state == null || state.Config == null)
                return r;

            GameConfig config = state.Config;
            float cycleSecs = Mathf.Max(1f, config.secondsPerCycle);
            float daySecs = Mathf.Max(cycleSecs, config.secondsPerDay);
            float cyclesPerDay = daySecs / cycleSecs;
            float restorePerRation = Mathf.Max(1f, config.eatingHungerRestore);

            // 1. Comida (consumo diario de raciones + cocineros activos cazando)
            float totalHungerPerDay = 0f;
            int livingCount = 0;
            for (int i = 0; i < state.Crew.Count; i++)
            {
                CrewMember crew = state.Crew[i];
                if (crew == null || !crew.IsAlive) continue;
                livingCount++;

                float decay = config.hungerDecayPerSecond * daySecs;
                if (crew.HasTrait(TraitId.Gymrat))
                    decay *= 1.15f;
                totalHungerPerDay += decay;
            }

            r.LivingCrewCount = livingCount;
            r.FoodConsumptionPerDay = totalHungerPerDay / restorePerRation;
            float minCookProd = 0f;
            float maxCookHarpoonBonus = 0f;
            foreach (RoomState kitchen in state.BuiltRooms(RoomType.Kitchen))
            {
                if (kitchen == null || kitchen.IsBroken) continue;
                for (int i = 0; i < kitchen.Workers.Count; i++)
                {
                    CrewMember worker = kitchen.Workers[i];
                    if (worker == null || !worker.IsAlive || worker.IsFighting)
                        continue;

                    r.ActiveCooksCount++;
                    float minPerDay = (config.foodBasePerWorker + worker.Strength * config.foodPerStrength)
                                      * worker.Efficiency(config)
                                      * RelationshipSystem.TeamworkMultiplier(state, worker)
                                      * worker.GetJobEffectivenessMultiplier(CrewJobType.Cook);
                    if (worker.HasTrait(TraitId.Gymrat))
                        minPerDay *= config.gymratWorkMultiplier;
                    minCookProd += minPerDay;

                    float hitChance = Mathf.Clamp(0.35f + worker.Strength * 0.08f, 0.35f, 0.90f);
                    float expectedHuntPerDay = config.harpoonFoodReward * 1.5f * hitChance;
                    maxCookHarpoonBonus += expectedHuntPerDay;
                }
            }
            r.FoodMinProdPerDay = minCookProd;
            r.FoodMaxProdPerDay = minCookProd + maxCookHarpoonBonus;
            r.FoodNetMinPerDay = r.FoodMinProdPerDay - r.FoodConsumptionPerDay;
            r.FoodNetMaxPerDay = r.FoodMaxProdPerDay - r.FoodConsumptionPerDay;

            // 2. Materiales (sin drenaje pasivo; coste pendiente si hay salas averiadas)
            for (int i = 0; i < state.Rooms.Count; i++)
            {
                RoomState room = state.Rooms[i];
                if (room != null && room.IsBuilt && room.IsBroken)
                    r.BrokenRoomsCount++;
            }
            r.PendingRepairMaterialCost = r.BrokenRoomsCount * config.roomBreakdownMaterialCost;
            r.MaterialsNetPerDay = 0f;

            // 3. Moral media diaria
            bool hasActiveRecreation = state.BuiltRooms(RoomType.Recreation)
                .Any(rm => rm != null && !rm.IsBroken && rm.Workers.Any(w => w != null && w.IsAlive && w.ActivityState == CrewActivityState.Working));
            r.HasActiveRecreation = hasActiveRecreation;

            if (livingCount > 0)
            {
                float sumBase = 0f;
                float sumLowNeeds = 0f;
                float sumRec = 0f;
                float sumTraits = 0f;
                float sumPassiveRec = 0f;

                for (int i = 0; i < state.Crew.Count; i++)
                {
                    CrewMember crew = state.Crew[i];
                    if (crew == null || !crew.IsAlive) continue;

                    if (crew.AssignedRoom != null && crew.AssignedRoom.Type == RoomType.Recreation && !crew.AssignedRoom.IsBroken)
                    {
                        r.RecreationWorkersCount++;
                        sumRec += config.recreationMoraleGain * crew.Efficiency(config) * crew.GetJobEffectivenessMultiplier(CrewJobType.Recreation);
                    }
                    else
                    {
                        sumBase += config.moraleBaseDecay;
                        if (crew.Hunger < config.criticalHungerThreshold || crew.Energy < config.criticalEnergyThreshold)
                        {
                            r.LowNeedsCrewCount++;
                            sumLowNeeds += config.moraleLowNeedPenalty;
                        }

                        if (hasActiveRecreation)
                            sumPassiveRec += config.recreationTeamMoraleGain;

                        if (crew.HasTrait(TraitId.Optimista))
                        {
                            r.OptimistCount++;
                            sumTraits += config.optimistMoraleBonus;
                        }
                        else if (crew.HasTrait(TraitId.Pesimista))
                        {
                            r.PessimistCount++;
                            sumTraits -= config.pessimistMoralePenalty;
                        }
                    }
                }

                float friendRecoveryPerDay = 0f;
                for (int i = 0; i < state.Crew.Count; i++)
                {
                    CrewMember a = state.Crew[i];
                    if (a == null || !a.IsAlive || a.AssignedRoom == null || !a.AssignedRoom.IsBuilt)
                        continue;

                    for (int j = i + 1; j < state.Crew.Count; j++)
                    {
                        CrewMember b = state.Crew[j];
                        if (b == null || !b.IsAlive || b.AssignedRoom != a.AssignedRoom)
                            continue;

                        if (RelationshipSystem.GetAffinity(state, a, b) >= config.friendThreshold)
                            friendRecoveryPerDay += config.friendSynergyMoraleRecovery * 2f * daySecs;
                    }
                }

                r.MoraleBaseDecayPerDay = sumBase / livingCount * cyclesPerDay;
                r.MoraleLowNeedsPenaltyPerDay = sumLowNeeds / livingCount * cyclesPerDay;
                r.MoraleRecreationGainPerDay = (sumRec + sumPassiveRec) / livingCount * cyclesPerDay;
                r.MoraleTraitsNetPerDay = sumTraits / livingCount * cyclesPerDay;
                r.MoraleFriendsBonusPerDay = friendRecoveryPerDay / livingCount;
                r.MoraleNetPerDay = r.MoraleRecreationGainPerDay + r.MoraleFriendsBonusPerDay + r.MoraleTraitsNetPerDay
                                  - r.MoraleBaseDecayPerDay - r.MoraleLowNeedsPenaltyPerDay;
            }

            // 4. Integridad del casco (%/día)
            r.IsTraveling = state.Map != null && state.Map.IsTraveling;
            r.HasActivePilot = state.ExteriorHelm != null
                && state.ExteriorHelm.Workers.Any(c => c != null && c.IsAlive && c.ActivityState == CrewActivityState.Working);

            float wearPerDay = (config.integrityWearPerTurn + DifficultySystem.GetExtraHullWear(state)) * cyclesPerDay;
            if (r.IsTraveling)
                wearPerDay *= 1.35f;
            if (r.HasActivePilot)
                wearPerDay *= config.pilotWearMultiplier;
            r.HullBaseAndPressureWearPerDay = wearPerDay;

            int allBrokenCount = state.AllStations.Count(rm => rm != null && rm.IsBuilt && rm.IsBroken);
            r.HullBreakdownDrainPerDay = allBrokenCount * config.roomBreakdownIntegrityDrainPerSecond * daySecs;

            float repairPerDay = 0f;
            foreach (RoomState workshop in state.BuiltRooms(RoomType.Workshop))
            {
                if (workshop == null || workshop.IsBroken) continue;
                for (int i = 0; i < workshop.Workers.Count; i++)
                {
                    CrewMember worker = workshop.Workers[i];
                    if (worker == null || !worker.IsAlive || worker.ActivityState != CrewActivityState.Working || worker.IsFighting)
                        continue;

                    float baseRepair = config.repairBasePerWorker + worker.Strength * config.repairPerStrength;
                    float workerRate = baseRepair * worker.Efficiency(config) * RelationshipSystem.TeamworkMultiplier(state, worker) * worker.GetJobEffectivenessMultiplier(CrewJobType.Repair);
                    if (worker.HasTrait(TraitId.Manitas))
                        workerRate *= config.manitasRepairMultiplier;
                    repairPerDay += workerRate * cyclesPerDay;
                }
            }
            r.HullWorkshopRepairPerDay = repairPerDay;
            r.HullNetPerDay = r.HullWorkshopRepairPerDay - r.HullBaseAndPressureWearPerDay - r.HullBreakdownDrainPerDay;

            return r;
        }
    }
}
