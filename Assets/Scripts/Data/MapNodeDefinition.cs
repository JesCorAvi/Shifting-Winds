using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Nodo del mapa de vientos. Guarda su posición, arte placeholder y el
    /// botín base que queda en el lugar. Los textos viven en localización.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Map Node", fileName = "MapNode")]
    public class MapNodeDefinition : ScriptableObject
    {
        [Header("Identidad")]
        public string nodeId = "node";
        public string displayName = "Node";
        [TextArea(2, 5)] public string description;

        [Header("Mapa")]
        [Tooltip("Posición en el canvas del mapa; X derecha, Y arriba.")]
        public Vector2 mapPosition;

        [Header("Arte sustituible")]
        public Sprite icon;
        public Color placeholderColor = new Color(0.30f, 0.38f, 0.46f, 1f);

        [Header("Botín base por incursión")]
        [Min(0)] public int lootFood;
        [Min(0)] public int lootMaterials;
        [Min(0)] public int maxLootCharges = 2;
        [Tooltip("Turnos sin saquear antes de recuperar todas las cargas.")]
        [Min(0)] public int replenishTurns = 6;
    }
}
