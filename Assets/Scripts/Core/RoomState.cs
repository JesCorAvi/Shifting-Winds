using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Una de las ocho posiciones del casco. Puede estar vacía o contener una sala.
    /// </summary>
    public class RoomState
    {
        public int SlotIndex;
        public RoomDefinition Definition;
        public int InstanceNumber = 1;
        public readonly List<CrewMember> Workers = new List<CrewMember>();

        public RoomState(int slotIndex)
        {
            SlotIndex = slotIndex;
        }

        public bool IsBuilt => Definition != null;

        public RoomType Type => Definition != null ? Definition.type : RoomType.Workshop;

        public int Capacity
        {
            get
            {
                if (Definition == null)
                    return 0;

                return Definition.type == RoomType.Beds ? Definition.bedCapacity : Definition.workSlots;
            }
        }

        public bool IsFull => Workers.Count >= Capacity;
        public int AvailableSlots => Mathf.Max(0, Capacity - Workers.Count);
        public bool CanAcceptWorker => IsBuilt && !IsFull;

        public string DisplayName
        {
            get
            {
                if (Definition == null)
                    return Localization.T("room.slot", SlotIndex + 1);

                string name = Localization.RoomName(Definition.type);
                return InstanceNumber <= 1 ? name : $"{name} {ToRoman(InstanceNumber)}";
            }
        }

        public void Assign(CrewMember crew)
        {
            if (crew == null || Workers.Contains(crew))
                return;

            Workers.Add(crew);
            crew.AssignedRoom = this;
        }

        public void Unassign(CrewMember crew)
        {
            if (crew == null)
                return;

            Workers.Remove(crew);
            if (crew.AssignedRoom == this)
                crew.AssignedRoom = null;
        }

        public void Clear()
        {
            for (int i = 0; i < Workers.Count; i++)
            {
                if (Workers[i] != null && Workers[i].AssignedRoom == this)
                    Workers[i].AssignedRoom = null;
            }

            Workers.Clear();
        }

        public void Dismantle()
        {
            Clear();
            Definition = null;
            InstanceNumber = 1;
        }

        private static string ToRoman(int value)
        {
            switch (value)
            {
                case 2: return "II";
                case 3: return "III";
                case 4: return "IV";
                case 5: return "V";
                default: return value.ToString();
            }
        }
    }
}
