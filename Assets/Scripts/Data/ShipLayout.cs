using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Posiciones de los ocho paneles de sala sobre el casco. Si dibujas un
    /// casco nuevo con otra distribución, ajusta estos valores en el Inspector
    /// sin tocar código. Las posiciones están en unidades del canvas (1920x1080).
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Ship Layout", fileName = "ShipLayout")]
    public class ShipLayout : ScriptableObject
    {
        [Header("Canvas del interior")]
        public Vector2 canvasSize = new Vector2(1920f, 1080f);
        public float canvasScale = 0.01f;
        public Vector2 hullWorldSize = new Vector2(41.93f, 31.16f);

        [Header("UI Toolkit")]
        public Vector2 shipUiSize = new Vector2(1200f, 892f);
        public Vector2 roomUiSize = new Vector2(149f, 77f);
        public Vector2 crewTokenUiSize = new Vector2(27f, 46f);

        [Header("Paneles")]
        [Range(0.25f, 2f)] public float panelScale = 1f;

        [Tooltip("Orden: 0 Taller, 1 Camarotes, 2 Cocina, 3 hueco superior, 4-7 huecos restantes.")]
        public List<Vector2> slotPositions = new List<Vector2>
        {
            new Vector2(-1022.3f,  -763.5f), // Slot 0: Taller (Upper column 1)
            new Vector2( -437.8f,  -763.5f), // Slot 1: Camarotes (Upper column 2)
            new Vector2(  142.2f,  -763.5f), // Slot 2: Cocina (Upper column 3)
            new Vector2(  721.9f,  -763.5f), // Slot 3: Hueco superior (Upper column 4)
            new Vector2(-1022.3f, -1077.8f), // Slot 4: Hueco inferior (Lower column 1)
            new Vector2( -437.8f, -1077.8f), // Slot 5: Hueco inferior (Lower column 2)
            new Vector2(  142.2f, -1077.8f), // Slot 6: Hueco inferior (Lower column 3)
            new Vector2(  721.9f, -1077.8f)  // Slot 7: Hueco inferior (Lower column 4)
        };

        [Header("Fichas de tripulante en cubierta")]
        [Tooltip("Hasta 5 posiciones. Las fichas se arrastran desde aquí a las salas.")]
        public List<Vector2> crewDeckPositions = new List<Vector2>
        {
            new Vector2(-556.0f, -582.0f), // Deck 0: Cubierta trasera
            new Vector2(-276.0f, -582.0f), // Deck 1: Cubierta media-trasera
            new Vector2(   3.0f, -582.0f), // Deck 2: Cubierta central
            new Vector2( 283.0f, -582.0f), // Deck 3: Cubierta media-delantera
            new Vector2( 562.0f, -582.0f)  // Deck 4: Cubierta delantera
        };
        [Range(0.5f, 2f)] public float crewTokenScale = 1f;

        public Vector2 GetPosition(int index, Vector2 fallback)
        {
            if (slotPositions == null || index < 0 || index >= slotPositions.Count)
                return fallback;

            return slotPositions[index];
        }

        public Vector2 GetCrewDeckPosition(int index, Vector2 fallback)
        {
            if (crewDeckPositions == null || index < 0 || index >= crewDeckPositions.Count)
                return fallback;

            return crewDeckPositions[index];
        }
    }
}
