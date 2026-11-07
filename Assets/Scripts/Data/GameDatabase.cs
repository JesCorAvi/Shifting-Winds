using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Punto único de carga de datos del prototipo. Las listas y sprites son
    /// referencias de editor, por lo que se pueden sustituir por arte final.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Game Database", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public GameConfig config;

        [Header("Salas")]
        [Tooltip("Orden inicial de los huecos: 0 = Timón, 1 = Camarotes, 2 = Cocina, 3 = Taller.")]
        public List<RoomDefinition> startingRooms = new List<RoomDefinition>();
        [Tooltip("Salas disponibles en el menú de construcción.")]
        public List<RoomDefinition> buildableRooms = new List<RoomDefinition>();

        [Header("Personas")]
        public List<CrewDefinition> crew = new List<CrewDefinition>();
        public List<TraitDefinition> traits = new List<TraitDefinition>();

        [Header("Eventos (Fase 2)")]
        public List<EventDefinition> events = new List<EventDefinition>();

        [Header("Mapa de vientos (Fase 3)")]
        public List<MapNodeDefinition> mapNodes = new List<MapNodeDefinition>();

        [Header("Disposición física del interior (editable)")]
        public ShipLayout shipLayout;

        [Header("Localización (inglés por defecto)")]
        public LocalizationDatabase localization;

        [Header("Arte de fondo y casco (sustituible)")]
        public Sprite shipHullSprite;
        public Sprite skySprite;

        public RoomDefinition GetStartingRoomAt(int startingIndex)
        {
            if (startingRooms == null || startingIndex < 0 || startingIndex >= startingRooms.Count)
                return null;

            return startingRooms[startingIndex];
        }

        public CrewDefinition GetCrewDefinition(int index)
        {
            if (crew == null || index < 0 || index >= crew.Count)
                return null;

            return crew[index];
        }
    }
}
