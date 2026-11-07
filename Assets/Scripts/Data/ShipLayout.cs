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
        public Vector2 hullWorldSize = new Vector2(22f, 11f);

        [Header("UI Toolkit")]
        public Vector2 shipUiSize = new Vector2(1500f, 750f);
        public Vector2 roomUiSize = new Vector2(260f, 130f);
        public Vector2 crewTokenUiSize = new Vector2(64f, 112f);

        [Header("Paneles")]
        [Range(0.25f, 2f)] public float panelScale = 1f;

        [Tooltip("Orden: 0 Timón, 1 Camarotes, 2 Cocina, 3 hueco superior derecho, 4 Taller, 5-7 huecos inferiores.")]
        public List<Vector2> slotPositions = new List<Vector2>
        {
            new Vector2(-707f, -22f),
            new Vector2(-312f, -22f),
            new Vector2(95f, -22f),
            new Vector2(500f, -22f),
            new Vector2(-670f, -245f),
            new Vector2(-257f, -245f),
            new Vector2(112f, -245f),
            new Vector2(482f, -245f)
        };

        [Header("Fichas de tripulante en cubierta")]
        [Tooltip("Hasta 5 posiciones. Las fichas se arrastran desde aquí a las salas.")]
        public List<Vector2> crewDeckPositions = new List<Vector2>
        {
            new Vector2(-196f, 145f),
            new Vector2(-98f, 145f),
            new Vector2(0f, 145f),
            new Vector2(98f, 145f),
            new Vector2(196f, 145f)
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
