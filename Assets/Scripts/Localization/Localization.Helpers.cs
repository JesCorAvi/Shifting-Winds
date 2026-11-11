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
                default: return "workshop";
            }
        }
    }
}
