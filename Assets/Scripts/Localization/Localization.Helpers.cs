namespace ShiftingWinds
{
    public static partial class Localization
    {
        public static string LanguageLabel(GameLanguage language)
        {
            return language == GameLanguage.Spanish ? "ESPAÑOL" : "ENGLISH";
        }

        public static string RoomName(RoomType type)
        {
            return T($"room.{RoomId(type)}.name");
        }

        public static string RoomDescription(RoomType type)
        {
            return T($"room.{RoomId(type)}.desc");
        }

        public static string RoomShortLabel(RoomType type)
        {
            string name = RoomName(type);
            return string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpperInvariant();
        }

        public static string MapNodeName(MapNodeDefinition node)
        {
            if (node == null)
                return string.Empty;

            string key = $"map.node.{node.nodeId}.name";
            return entries.ContainsKey(key) ? T(key) : node.displayName;
        }

        public static string MapNodeDescription(MapNodeDefinition node)
        {
            if (node == null)
                return string.Empty;

            string key = $"map.node.{node.nodeId}.desc";
            return entries.ContainsKey(key) ? T(key) : node.description;
        }

        public static string BiomeName(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.name";
            return entries.ContainsKey(key) ? T(key) : biome.displayName;
        }

        public static string BiomeDescription(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.desc";
            return entries.ContainsKey(key) ? T(key) : biome.description;
        }

        public static string JobName(CrewJobType job)
        {
            switch (job)
            {
                case CrewJobType.Helm:
                    return T("job.helm");
                case CrewJobType.Repair:
                    return T("job.repair");
                case CrewJobType.Cook:
                    return T("job.cook");
                case CrewJobType.Sail:
                    return T("job.sail");
                case CrewJobType.Scout:
                    return T("job.scout");
                case CrewJobType.Recreation:
                    return T("job.recreation");
                case CrewJobType.Storage:
                    return T("job.storage");
                case CrewJobType.Study:
                    return T("job.study");
                case CrewJobType.Train:
                    return T("job.train");
                case CrewJobType.Counsel:
                    return T("job.counsel");
                case CrewJobType.Cartography:
                    return T("job.cartography");
                default:
                    return job.ToString();
            }
        }

        public static string ActivityName(CrewActivityState activity)
        {
            switch (activity)
            {
                case CrewActivityState.Idle:
                    return T("activity.idle");
                case CrewActivityState.WalkingToStation:
                    return T("activity.walking_station");
                case CrewActivityState.Working:
                    return T("activity.working");
                case CrewActivityState.WalkingToKitchen:
                    return T("activity.walking_kitchen");
                case CrewActivityState.Eating:
                    return T("activity.eating");
                case CrewActivityState.WalkingToCabin:
                    return T("activity.walking_cabin");
                case CrewActivityState.Sleeping:
                    return T("activity.sleeping");
                case CrewActivityState.WalkingToBrig:
                    return T("activity.walking_brig");
                case CrewActivityState.Imprisoned:
                    return T("activity.imprisoned");
                case CrewActivityState.WalkingToBreakdown:
                    return T("activity.walking_breakdown");
                case CrewActivityState.RepairingBreakdown:
                    return T("activity.repairing_breakdown");
                case CrewActivityState.Fighting:
                    return T("activity.fighting");
                case CrewActivityState.Counseling:
                    return T("activity.counseling");
                case CrewActivityState.BeingCounseled:
                    return T("activity.being_counseled");
                case CrewActivityState.Studying:
                    return T("activity.studying");
                case CrewActivityState.Training:
                    return T("activity.training");
                default:
                    return activity.ToString();
            }
        }

        public static string SpeedName(SimulationSpeed speed)
        {
            switch (speed)
            {
                case SimulationSpeed.Paused:
                    return T("speed.paused");
                case SimulationSpeed.Normal:
                    return T("speed.normal");
                case SimulationSpeed.Fast:
                    return T("speed.fast");
                case SimulationSpeed.Ultra:
                    return T("speed.ultra");
                default:
                    return speed.ToString();
            }
        }

        public static string WindPatternName(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.name";
            return entries.ContainsKey(key) ? T(key) : pattern.patternName;
        }

        public static string WindPatternSubtitle(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.subtitle";
            return entries.ContainsKey(key) ? T(key) : pattern.dramaticSubtitle;
        }

        public static string TraitName(TraitDefinition trait)
        {
            if (trait == null)
                return string.Empty;

            string key = $"trait.{trait.id}.name";
            return entries.ContainsKey(key) ? T(key) : trait.displayName;
        }

        public static string TraitDescription(TraitDefinition trait)
        {
            if (trait == null)
                return string.Empty;

            string key = $"trait.{trait.id}.desc";
            return entries.ContainsKey(key) ? T(key) : trait.description;
        }

        public static string TraitName(TraitId id)
        {
            if (id == TraitId.None)
                return string.Empty;

            string key = $"trait.{id}.name";
            return entries.ContainsKey(key) ? T(key) : id.ToString();
        }

        private static string RoomId(RoomType type)
        {
            switch (type)
            {
                case RoomType.Beds: return "beds";
                case RoomType.Kitchen: return "kitchen";
                case RoomType.Workshop: return "workshop";
                case RoomType.Recreation: return "recreation";
                case RoomType.ExteriorHelm: return "exterior_helm";
                case RoomType.Mast: return "mast";
                case RoomType.CrowNest: return "crow_nest";
                case RoomType.Storage: return "storage";
                case RoomType.Library: return "library";
                case RoomType.Gym: return "gym";
                case RoomType.Brig: return "brig";
                case RoomType.Cartographer: return "cartographer";
                case RoomType.Counselor: return "counselor";
                default: return "workshop";
            }
        }
    }
}
