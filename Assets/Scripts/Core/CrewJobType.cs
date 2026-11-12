namespace ShiftingWinds
{
    /// <summary>
    /// Tipos de tareas/trabajos que los tripulantes pueden tener en su cola de prioridades estilo Kenshi.
    /// </summary>
    public enum CrewJobType
    {
        Helm = 1,
        Repair = 2,
        Cook = 3,
        Sail = 4,
        Scout = 5,
        Recreation = 6
    }

    public static class CrewJobExtensions
    {
        public static RoomType ToRoomType(this CrewJobType job)
        {
            switch (job)
            {
                case CrewJobType.Helm:
                    return RoomType.ExteriorHelm;
                case CrewJobType.Repair:
                    return RoomType.Workshop;
                case CrewJobType.Cook:
                    return RoomType.Kitchen;
                case CrewJobType.Sail:
                    return RoomType.Mast;
                case CrewJobType.Scout:
                    return RoomType.CrowNest;
                case CrewJobType.Recreation:
                    return RoomType.Recreation;
                default:
                    return RoomType.Workshop;
            }
        }

        public static CrewJobType? FromRoomType(RoomType roomType)
        {
            switch (roomType)
            {
                case RoomType.ExteriorHelm:
                    return CrewJobType.Helm;
                case RoomType.Workshop:
                    return CrewJobType.Repair;
                case RoomType.Kitchen:
                    return CrewJobType.Cook;
                case RoomType.Mast:
                    return CrewJobType.Sail;
                case RoomType.CrowNest:
                    return CrewJobType.Scout;
                case RoomType.Recreation:
                    return CrewJobType.Recreation;
                default:
                    return null;
            }
        }
    }
}
