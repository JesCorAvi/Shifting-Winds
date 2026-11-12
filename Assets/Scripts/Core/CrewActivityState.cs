namespace ShiftingWinds
{
    /// <summary>
    /// Estados de actividad autónoma en tiempo real de los tripulantes (estilo Kenshi).
    /// </summary>
    public enum CrewActivityState
    {
        Idle = 0,
        WalkingToStation = 1,
        Working = 2,
        WalkingToKitchen = 3,
        Eating = 4,
        WalkingToCabin = 5,
        Sleeping = 6
    }
}
