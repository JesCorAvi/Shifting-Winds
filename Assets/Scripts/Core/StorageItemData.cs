using System;

namespace ShiftingWinds
{
    /// <summary>
    /// Objeto o equipamiento alojado en la bodega de almacenamiento del dirigible.
    /// Preparado para futuras armas y accesorios equipables.
    /// </summary>
    [Serializable]
    public class ShipStorageItem
    {
        public string itemId;
        public string itemName;
        public string itemType = "Resource"; // "Weapon", "Gear", "Resource"
        public int quantity = 1;
        public int capacityCost = 1;
    }

    [Serializable]
    public class SavedStorageItemData
    {
        public string itemId;
        public string itemName;
        public string itemType;
        public int quantity = 1;
        public int capacityCost = 1;
    }
}
