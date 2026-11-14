namespace ShiftingWinds
{
    /// <summary>
    /// Estados de actividad autónoma en tiempo real de los tripulantes.
    /// </summary>
    public enum CrewActivityState
    {
        Idle = 0,
        WalkingToStation = 1,
        Working = 2,
        WalkingToKitchen = 3,
        Eating = 4,
        WalkingToCabin = 5,
        Sleeping = 6,
        WalkingToBrig = 7,
        Imprisoned = 8,
        WalkingToBreakdown = 9,
        RepairingBreakdown = 10,
        Fighting = 11,
        Counseling = 12,
        BeingCounseled = 13,
        Studying = 14,
        Training = 15
    }
}
