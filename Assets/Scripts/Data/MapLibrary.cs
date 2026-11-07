using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Los 6 nodos del prototipo. El setup los copia a Assets/Data/Map para
    /// poder editarlos; si no existen, el juego usa estas definiciones.
    /// </summary>
    public static class MapLibrary
    {
        public static List<MapNodeDefinition> CreateDefaultNodes()
        {
            return new List<MapNodeDefinition>
            {
                Node(
                    "nest", "The Nest",
                    "The crew's safe anchorage. There is nothing worth salvaging here.",
                    new Vector2(-330f, 0f),
                    new Color(0.26f, 0.40f, 0.42f), 0, 0, 0, 0),

                Node(
                    "ashfall", "Ashfall",
                    "A buried town under gray ash. Tools and scrap in equal measure.",
                    new Vector2(-160f, 190f),
                    new Color(0.46f, 0.42f, 0.38f), 2, 8, 2, 6),

                Node(
                    "greenhouse", "Greenhouse",
                    "Cracked glass and dead vines, but the seed vault might still hold.",
                    new Vector2(110f, 190f),
                    new Color(0.34f, 0.50f, 0.32f), 10, 3, 2, 5),

                Node(
                    "narrows", "The Narrows",
                    "A canyon choked with wrecked convoy trucks.",
                    new Vector2(330f, 0f),
                    new Color(0.35f, 0.44f, 0.55f), 1, 12, 2, 7),

                Node(
                    "scrapyard", "Scrapyard",
                    "A mountain of rusted machinery and stripped hulls.",
                    new Vector2(110f, -190f),
                    new Color(0.55f, 0.38f, 0.22f), 0, 14, 3, 6),

                Node(
                    "deadlake", "Dead Lake",
                    "A dry lakebed dotted with sunken boats and old camps.",
                    new Vector2(-160f, -190f),
                    new Color(0.28f, 0.42f, 0.52f), 6, 5, 2, 5)
            };
        }

        private static MapNodeDefinition Node(
            string id,
            string displayName,
            string description,
            Vector2 position,
            Color color,
            int food,
            int materials,
            int charges,
            int replenish)
        {
            MapNodeDefinition node = ScriptableObject.CreateInstance<MapNodeDefinition>();
            node.name = id;
            node.nodeId = id;
            node.displayName = displayName;
            node.description = description;
            node.mapPosition = position;
            node.placeholderColor = color;
            node.lootFood = food;
            node.lootMaterials = materials;
            node.maxLootCharges = charges;
            node.replenishTurns = replenish;
            return node;
        }
    }
}
