using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    [Serializable]
    public class WindConnection
    {
        public int fromNodeIndex;
        public int toNodeIndex;
        [Tooltip("Si el viento sopla a favor en esta conexión.")]
        public bool isFavorable = true;
        [Tooltip("Modificador manual de turnos (-1 = más rápido, +1 = más lento).")]
        public int turnsModifier = 0;

        public WindConnection() { }

        public WindConnection(int from, int to, bool favorable = true, int modifier = 0)
        {
            fromNodeIndex = from;
            toNodeIndex = to;
            isFavorable = favorable;
            turnsModifier = modifier;
        }
    }

    /// <summary>
    /// Patrón de vientos / Corrientes activas en el mapa.
    /// Inspirado en los 4 diagramas de corrientes climáticas.
    /// Totalmente editable desde el Inspector para añadir o modificar corrientes.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Wind Pattern", fileName = "WindPattern_New")]
    public class WindPatternDefinition : ScriptableObject
    {
        [Header("Identidad")]
        public string patternId = "pattern_1";
        public string patternName = "Patrón I: Viento del Norte";
        [TextArea(1, 3)]
        public string dramaticSubtitle = "Corrientes rápidas hacia las ruinas del norte.";

        [Header("Dirección General y Arte (Artistas)")]
        [Tooltip("Ángulo visual del viento en grados (0 = Este, 90 = Norte).")]
        public float visualWindAngle = 45f;
        [Tooltip("Textura o partículas de viento.")]
        public Sprite windStreakOverlay;

        [Header("Conexiones de Corriente (Diseñadores)")]
        public List<WindConnection> connections = new List<WindConnection>();

        public bool HasConnection(int from, int to, out bool favorable, out int modifier)
        {
            favorable = false;
            modifier = 0;
            if (connections == null)
                return false;

            for (int i = 0; i < connections.Count; i++)
            {
                if (connections[i] != null && connections[i].fromNodeIndex == from && connections[i].toNodeIndex == to)
                {
                    favorable = connections[i].isFavorable;
                    modifier = connections[i].turnsModifier;
                    return true;
                }
            }

            return false;
        }
    }
}
