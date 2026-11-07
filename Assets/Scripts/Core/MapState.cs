using System;
using System.Collections.Generic;

namespace ShiftingWinds
{
    /// <summary>
    /// Ruta activa generada por los vientos. No es un asset: las corrientes
    /// se recalculan a partir de las posiciones de los nodos y del turno.
    /// </summary>
    [Serializable]
    public class WindRoute
    {
        public int fromNode;
        public int toNode;
        public int travelTurns;

        public WindRoute(int from, int to, int turns)
        {
            fromNode = from;
            toNode = to;
            travelTurns = turns;
        }
    }

    public class MapTravel
    {
        public int FromNodeIndex;
        public int ToNodeIndex;
        public int TotalTurns;
        public int TurnsRemaining;
    }

    public class MapNodeState
    {
        public int LootCharges;
        public int LastLootTurn = -999;
    }

    /// <summary>
    /// Estado del mapa: dónde está la nave, si está en tierra y cuánto botín
    /// queda en cada nodo.
    /// </summary>
    public class MapState
    {
        public int CurrentNodeIndex;
        public bool IsLanded;
        public MapTravel Travel;
        public readonly List<MapNodeState> Nodes = new List<MapNodeState>();

        public bool IsTraveling => Travel != null;

        public MapNodeState GetNodeState(int index)
        {
            if (index < 0 || index >= Nodes.Count)
                return null;

            return Nodes[index];
        }

        public MapNodeState CurrentNodeState => GetNodeState(CurrentNodeIndex);
    }
}
