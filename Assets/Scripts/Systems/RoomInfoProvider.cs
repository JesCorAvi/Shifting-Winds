using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public enum RoomCategory
    {
        All = 0,
        Living = 1,       // Vida (Camarotes, Recreación)
        Production = 2,   // Producción (Cocina, Taller, Almacenamiento)
        Mind = 3,         // Mente (Biblioteca, Gimnasio, Orientador)
        Order = 4,        // Orden (Cárcel)
        Navigation = 5    // Navegación (Cartógrafo)
    }

    public struct RoomStatLine
    {
        public string IconKey;
        public string LabelKey;
        public string ValueText;
        public bool IsPositive;

        public RoomStatLine(string iconKey, string labelKey, string valueText, bool isPositive = true)
        {
            IconKey = iconKey;
            LabelKey = labelKey;
            ValueText = valueText;
            IsPositive = isPositive;
        }
    }

    public sealed class RoomInfoModel
    {
        public RoomType Type;
        public RoomCategory Category;
        public string CategoryKey;
        public int Cost;
        public bool IsUnique;
        public int WorkSlots;
        public int BedCapacity;
        public readonly List<RoomStatLine> Stats = new List<RoomStatLine>();
        public readonly List<string> BestWithKeys = new List<string>();
    }

    /// <summary>
    /// Proveedor de datos exactos desacoplado para la construcción de salas.
    /// Lee de GameConfig y RoomDefinition para no inventar números ni hardcodear mecánicas.
    /// </summary>
    public static class RoomInfoProvider
    {
        public static RoomCategory GetCategory(RoomType type)
        {
            switch (type)
            {
                case RoomType.Beds:
                case RoomType.Recreation:
                    return RoomCategory.Living;

                case RoomType.Kitchen:
                case RoomType.Workshop:
                case RoomType.Storage:
                    return RoomCategory.Production;

                case RoomType.Library:
                case RoomType.Gym:
                case RoomType.Counselor:
                    return RoomCategory.Mind;

                case RoomType.Brig:
                    return RoomCategory.Order;

                case RoomType.Cartographer:
                case RoomType.ExteriorHelm:
                case RoomType.Mast:
                case RoomType.CrowNest:
                    return RoomCategory.Navigation;

                default:
                    return RoomCategory.Living;
            }
        }

        public static string GetCategoryKey(RoomCategory category)
        {
            switch (category)
            {
                case RoomCategory.Living: return "ui.build.cat_living";
                case RoomCategory.Production: return "ui.build.cat_production";
                case RoomCategory.Mind: return "ui.build.cat_mind";
                case RoomCategory.Order: return "ui.build.cat_order";
                case RoomCategory.Navigation: return "ui.build.cat_navigation";
                default: return "ui.build.cat_all";
            }
        }

        public static RoomInfoModel GetRoomInfo(RoomType type, GameConfig config, RoomDefinition definition = null)
        {
            RoomCategory category = GetCategory(type);
            RoomInfoModel info = new RoomInfoModel
            {
                Type = type,
                Category = category,
                CategoryKey = GetCategoryKey(category),
                Cost = definition != null ? definition.buildCost : 20,
                IsUnique = definition != null && definition.unique,
                WorkSlots = definition != null ? definition.workSlots : 2,
                BedCapacity = definition != null ? definition.bedCapacity : 0
            };

            if (config == null)
                return info;

            switch (type)
            {
                case RoomType.Beds:
                    int beds = info.BedCapacity > 0 ? info.BedCapacity : 2;
                    info.Stats.Add(new RoomStatLine("people", "room.stat.crew_cap", $"+{beds}"));
                    info.Stats.Add(new RoomStatLine("energy", "room.stat.energy_rest", $"+{config.sleepEnergyRecoveryPerSecond:0.#}/s"));
                    break;

                case RoomType.Kitchen:
                    info.Stats.Add(new RoomStatLine("food", "room.stat.food_prod", $"+{config.foodBasePerWorker:0.#}"));
                    info.Stats.Add(new RoomStatLine("strength", "room.stat.food_scaling", $"+{config.foodPerStrength:0.##} / STR"));
                    info.BestWithKeys.Add("room.best.strength");
                    info.BestWithKeys.Add("room.best.gymrat");
                    break;

                case RoomType.Workshop:
                    float cyclesPerDay = config.secondsPerDay / Mathf.Max(1f, config.secondsPerCycle);
                    info.Stats.Add(new RoomStatLine("repair", "room.stat.hull_repair", $"+{config.repairBasePerWorker * cyclesPerDay:0.#}"));
                    info.Stats.Add(new RoomStatLine("wrench", "room.stat.breakdown_fix", $"{config.roomBreakdownRepairDuration:0}s ({config.roomBreakdownMaterialCost}M)"));
                    info.BestWithKeys.Add("room.best.strength");
                    info.BestWithKeys.Add("room.best.handy");
                    break;

                case RoomType.Recreation:
                    info.Stats.Add(new RoomStatLine("morale", "room.stat.morale_boost", $"+{config.recreationMoraleGain:0}"));
                    info.Stats.Add(new RoomStatLine("trauma", "room.stat.trauma_relief", $"-{config.traumaRecoveryRecreation:0}"));
                    info.Stats.Add(new RoomStatLine("morale", "room.stat.morale_aura", $"+{config.recreationTeamMoraleGain:0.#}"));
                    info.BestWithKeys.Add("room.best.optimist");
                    break;

                case RoomType.Storage:
                    info.Stats.Add(new RoomStatLine("food", "room.stat.storage_food", $"+{config.storageFoodBonus}"));
                    info.Stats.Add(new RoomStatLine("material", "room.stat.storage_mats", $"+{config.storageMaterialsBonus}"));
                    break;

                case RoomType.Library:
                    info.Stats.Add(new RoomStatLine("intellect", "room.stat.int_training", $"+1 / {config.libraryStudySecondsPerPoint:0}s"));
                    info.BestWithKeys.Add("room.best.intelligence");
                    break;

                case RoomType.Gym:
                    info.Stats.Add(new RoomStatLine("strength", "room.stat.str_training", $"+1 / {config.gymTrainSecondsPerPoint:0}s"));
                    info.BestWithKeys.Add("room.best.strength");
                    info.BestWithKeys.Add("room.best.gymrat");
                    break;

                case RoomType.Brig:
                    info.Stats.Add(new RoomStatLine("lock", "room.stat.brig_contain", Localization.T("room.stat.brig_contain_val")));
                    info.Stats.Add(new RoomStatLine("shield", "room.stat.brig_fight_stop", Localization.T("room.stat.brig_fight_stop_val")));
                    break;

                case RoomType.Cartographer:
                    info.Stats.Add(new RoomStatLine("speed", "room.stat.travel_speed", $"+{config.cartographerTravelSpeedBonusPerInt * 100f:0}% / INT"));
                    info.Stats.Add(new RoomStatLine("wind", "room.stat.wind_forecast", $"\u2265 {config.cartographerWindPredictionThreshold} INT"));
                    info.BestWithKeys.Add("room.best.intelligence");
                    break;

                case RoomType.Counselor:
                    info.Stats.Add(new RoomStatLine("faith", "room.stat.faith_rehab", $"+{config.counselorFaithRecoveryRate:0.##}/s"));
                    info.Stats.Add(new RoomStatLine("trauma", "room.stat.trauma_rehab", $"-{config.counselorTraumaRecoveryRate:0.##}/s"));
                    info.BestWithKeys.Add("room.best.counselor");
                    break;
            }

            return info;
        }
    }
}
