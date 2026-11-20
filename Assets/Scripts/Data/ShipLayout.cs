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
        public Vector2 roomUiSize = new Vector2(138f, 72f);
        public Vector2 crewTokenUiSize = new Vector2(40f, 60f);

        [Header("Paneles")]
        [Range(0.25f, 2f)] public float panelScale = 1f;

        [Tooltip("Orden: 0 Taller, 1 Camarotes, 2 Cocina, 3 hueco superior derecho, 4-7 huecos restantes.")]
        public List<Vector2> slotPositions = new List<Vector2>
        {
            new Vector2(-1080.5f,  -806.0f), // Slot 0: Taller (Upper Aft)
            new Vector2( -550.5f,  -788.0f), // Slot 1: Camarotes (Upper Mid-Aft)
            new Vector2(  235.5f,  -768.0f), // Slot 2: Cocina (Upper Mid-Fore)
            new Vector2(  765.5f,  -748.0f), // Slot 3: Hueco superior (Upper Bow)
            new Vector2(-1074.5f, -1096.0f), // Slot 4: Hueco inferior (Lower Aft)
            new Vector2( -544.5f, -1078.0f), // Slot 5: Hueco inferior (Lower Mid-Aft)
            new Vector2(  231.5f, -1058.0f), // Slot 6: Hueco inferior (Lower Mid-Fore)
            new Vector2(-1634.5f,  -528.0f)  // Slot 7: Camarote de popa (Stern Cabin)
        };

        [Header("Fichas de tripulante en cubierta")]
        [Tooltip("Hasta 5 posiciones. Las fichas se arrastran desde aquí a las salas.")]
        public List<Vector2> crewDeckPositions = new List<Vector2>
        {
            new Vector2(-996.5f, -582.0f), // Deck 0: Cubierta trasera
            new Vector2(-596.5f, -582.0f), // Deck 1: Cubierta media-trasera
            new Vector2(-146.5f, -582.0f), // Deck 2: Cubierta central
            new Vector2( 303.5f, -582.0f), // Deck 3: Cubierta media-delantera
            new Vector2( 753.5f, -582.0f)  // Deck 4: Cubierta delantera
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
