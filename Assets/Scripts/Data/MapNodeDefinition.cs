using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Nodo del mapa de vientos. Guarda su posición, bioma asociado, arte
    /// sustituible y botín. Diseñado para que artistas y diseñadores puedan
    /// personalizar cada punto o heredar del bioma.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Map Node", fileName = "MapNode")]
    public class MapNodeDefinition : ScriptableObject
    {
        [Header("Identidad")]
        public string nodeId = "node";
        public string displayName = "Node";
        [TextArea(2, 5)] public string description;

        [Header("Bioma")]
        [Tooltip("Bioma al que pertenece este nodo. Define el fondo, botín por defecto e iconos.")]
        public BiomeDefinition biome;

        [Header("Mapa")]
        [Tooltip("Posición en el canvas del mapa; X derecha, Y arriba.")]
        public Vector2 mapPosition;

        [Header("Arte sustituible (Artistas)")]
        [Tooltip("Icono en el mapa. Si está vacío, usa el del bioma.")]
        public Sprite icon;
        [Tooltip("Ilustración única del lugar (si este nodo tiene arte exclusivo en vez del genérico del bioma).")]
        public Sprite uniqueArtworkOverride;
        [Tooltip("Color de sustitución mientras los artistas preparan los iconos.")]
        public Color placeholderColor = new Color(0.30f, 0.38f, 0.46f, 1f);

        [Header("Botín base por incursión (Diseñadores)")]
        [Tooltip("Si es > 0, anula el botín del bioma. Si es 0, usa el del bioma.")]
        [Min(0)] public int lootFood;
        [Min(0)] public int lootMaterials;
        [Min(0)] public int maxLootCharges = 1;
        [Tooltip("Turnos sin saquear antes de recuperar cargas (0 = sin reposición, saqueo único).")]
        [Min(0)] public int replenishTurns = 0;
        [Tooltip("Turnos de expedición específicos. Si es 0, toma el del bioma.")]
        [Min(0)] public int customExpeditionTurns = 0;

        public int EffectiveFood => lootFood > 0 || biome == null ? lootFood : biome.defaultFood;
        public int EffectiveMaterials => lootMaterials > 0 || biome == null ? lootMaterials : biome.defaultMaterials;
        public int EffectiveLootCharges
        {
            get
            {
                int raw = maxLootCharges > 0 || biome == null ? maxLootCharges : biome.defaultLootCharges;
                return raw > 0 ? 1 : 0;
            }
        }
        public int EffectiveReplenishTurns => 0;
        public int EffectiveExpeditionTurns => customExpeditionTurns > 0 ? customExpeditionTurns : (biome != null ? biome.defaultExpeditionTurns : 1);
        public Sprite EffectiveIcon => icon != null ? icon : (biome != null ? biome.mapPinIcon : null);
        public Color EffectiveColor => placeholderColor.a > 0.05f ? placeholderColor : (biome != null ? biome.ambientColor : Color.gray);
    }
}
