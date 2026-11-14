using System;

namespace ShiftingWinds
{
    /// <summary>
    /// Pelea activa entre dos tripulantes rivales en una sala.
    /// Interrumpe el trabajo y drena salud hasta resolverse.
    /// </summary>
    public class ActiveRoomFight
    {
        public RoomState Room;
        public CrewMember FighterA;
        public CrewMember FighterB;
        public float DurationRemaining;
        public float DamageTickTimer;

        public bool Involves(CrewMember crew)
        {
            return crew != null && (FighterA == crew || FighterB == crew);
        }

        public CrewMember GetOpponent(CrewMember crew)
        {
            if (crew == FighterA) return FighterB;
            if (crew == FighterB) return FighterA;
            return null;
        }
    }

    [Serializable]
    public class SavedFightData
    {
        public int roomSlotIndex;
        public int fighterAIndex;
        public int fighterBIndex;
        public float durationRemaining;
    }
}
