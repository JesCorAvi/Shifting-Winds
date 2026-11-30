namespace ShiftingWinds
{
    /// <summary>
    /// Tipos de tareas/trabajos que los tripulantes pueden tener en su cola de prioridades autónomas.
    /// </summary>
    public enum CrewJobType
    {
        Helm = 1,
        Repair = 2,
        Cook = 3,
        Sail = 4,
        Scout = 5,
        Recreation = 6,
        Storage = 7,
        Study = 8,
        Train = 9,
        Counsel = 10,
        Cartography = 11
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
                case CrewJobType.Storage:
                    return RoomType.Storage;
                case CrewJobType.Study:
                    return RoomType.Library;
                case CrewJobType.Train:
                    return RoomType.Gym;
                case CrewJobType.Counsel:
                    return RoomType.Counselor;
                case CrewJobType.Cartography:
                    return RoomType.Cartographer;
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
                case RoomType.Storage:
                    return CrewJobType.Storage;
                case RoomType.Library:
                    return CrewJobType.Study;
                case RoomType.Gym:
                    return CrewJobType.Train;
                case RoomType.Counselor:
                    return CrewJobType.Counsel;
                case RoomType.Cartographer:
                    return CrewJobType.Cartography;
                default:
                    return null;
            }
        }
    }
}
