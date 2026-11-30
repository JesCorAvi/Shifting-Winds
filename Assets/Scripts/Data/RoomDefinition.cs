using UnityEngine;

namespace ShiftingWinds
{
    public enum RoomType
    {
        Beds = 1,
        Kitchen = 2,
        Workshop = 3,
        Recreation = 4,
        ExteriorHelm = 5,
        Mast = 6,
        CrowNest = 7,
        Storage = 8,
        Library = 9,
        Gym = 10,
        Brig = 11,
        Cartographer = 12,
        Counselor = 13
    }

    /// <summary>
    /// Definición editable de una sala. El arte es opcional: si no hay sprite,
    /// la UI usa el color y la etiqueta corta como placeholder sustituible.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Room", fileName = "Room")]
    public class RoomDefinition : ScriptableObject
    {
        public RoomType type;
        public string displayName = "Sala";
        [TextArea(2, 5)] public string description;
        public string shortLabel = "S";

        [Header("Arte sustituible")]
        public Sprite backgroundSprite;
        public Sprite iconSprite;
        public Color placeholderColor = new Color(0.20f, 0.27f, 0.33f, 0.96f);

        [Header("Reglas")]
        [Min(1)] public int workSlots = 2;
        [Min(0)] public int bedCapacity = 0;
        [Min(0)] public int buildCost = 0;
        public bool buildable = false;
        public bool unique = false;

        public string BuildCostLabel => $"{buildCost} material";
    }
}
