using System;
using System.Collections.Generic;

namespace ShiftingWinds
{
    /// <summary>
    /// Ruta calculada entre dos nodos. Contiene la duración en turnos teniendo
    /// en cuenta distancia, vientos y habilidad del timonel.
    /// </summary>
    [Serializable]
    public class WindRoute
    {
        public int fromNode;
        public int toNode;
        public int travelTurns;
        public bool isFavorable;

        public WindRoute(int from, int to, int turns, bool favorable = true)
        {
            fromNode = from;
            toNode = to;
            travelTurns = turns;
            isFavorable = favorable;
        }
    }

    public class MapTravel
    {
        public int FromNodeIndex;
        public int ToNodeIndex;
        public int TotalTurns;
        public int TurnsRemaining;
        public float TotalDurationSeconds;
        public float RemainingSeconds;
    }

    public class MapNodeState
    {
        public int LootCharges;
        public int LastLootTurn = -999;
        public bool IsDiscovered;
        public bool IsVisited;
    }

    /// <summary>
    /// Expedición de saqueo activa. Los tripulantes están fuera de la nave
    /// explorando el nodo durante varios turnos.
    /// </summary>
    public class MapExpedition
    {
        public int NodeIndex;
        public int TotalTurns;
        public int TurnsRemaining;
        public float TotalDurationSeconds;
        public float RemainingSeconds;
        public readonly List<CrewMember> Looters = new List<CrewMember>();
    }

    /// <summary>
    /// Estado del mapa: posición de la nave, estado de aterrizaje, corrientes de viento,
    /// expediciones en curso y botín restante en cada nodo.
    /// </summary>
    public class MapState
    {
        public int CurrentNodeIndex;
        public bool IsLanded;
        public MapTravel Travel;
        public readonly List<MapNodeState> Nodes = new List<MapNodeState>();

        // Ciclo de Vientos y Anuncio Épico
        public int WindPatternIndex = 0;
        public int TurnsUntilWindShift = 4;
        public bool WindShiftOccurredThisTurn = false;
        public string LastShiftPatternName = string.Empty;
        public string LastShiftSubtitle = string.Empty;

        // Expedición en tierra
        public MapExpedition Expedition;

        public bool IsTraveling => Travel != null;
        public bool IsExpeditionActive => Expedition != null && (Expedition.TurnsRemaining > 0 || Expedition.RemainingSeconds > 0f);

        public MapNodeState GetNodeState(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                return null;

            return Nodes[index];
        }

        public bool IsNodeDiscovered(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                return false;

            return Nodes[index] != null && Nodes[index].IsDiscovered;
        }

        public void DiscoverNode(int index)
        {
            if (index >= 0 && index < Nodes.Count && Nodes[index] != null)
            {
                Nodes[index].IsDiscovered = true;
            }
        }

        public bool IsNodeVisited(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                return false;

            return Nodes[index] != null && Nodes[index].IsVisited;
        }

        public void VisitNode(int index)
        {
            if (index >= 0 && index < Nodes.Count && Nodes[index] != null)
            {
                Nodes[index].IsVisited = true;
                Nodes[index].IsDiscovered = true;
            }
        }

        public MapNodeState CurrentNodeState => GetNodeState(CurrentNodeIndex);
    }
}
