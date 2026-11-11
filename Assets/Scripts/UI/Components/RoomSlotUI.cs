using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class RoomSlotUI
    {
        public readonly VisualElement Root;
        public readonly int SlotIndex;
        public readonly VisualElement Badge;
        public readonly Label BadgeIcon;
        public readonly Label BadgeName;
        public readonly Label BadgeCount;
        public readonly Button Hit;
        public readonly Button Action;
        public RoomState CurrentRoom { get; private set; }

        public RoomSlotUI(VisualElement root, int slotIndex)
        {
            Root = root;
            SlotIndex = slotIndex;
            Badge = root.Q<VisualElement>("room-badge");
            BadgeIcon = root.Q<Label>("room-badge-icon");
            BadgeName = root.Q<Label>("room-badge-name");
            BadgeCount = root.Q<Label>("room-badge-count");
            Hit = root.Q<Button>("room-hit");
            Action = root.Q<Button>("room-action");
        }

        public void SetRoom(RoomState room, GameState state, Sprite emptyRoomSprite)
        {
            CurrentRoom = room;
            if (room == null || !room.IsBuilt)
            {
                Root.AddToClassList("empty");
                if (emptyRoomSprite != null)
                    Root.style.backgroundImage = new StyleBackground(emptyRoomSprite);
                else
                    Root.style.backgroundColor = new Color(0.12f, 0.09f, 0.07f, 1f);

                if (Badge != null)
                    Badge.style.display = DisplayStyle.None;

                Action.style.display = DisplayStyle.Flex;
                Action.SetEnabled(true);
                Action.text = Localization.T("ui.room.build");
                return;
            }

            RoomDefinition definition = room.Definition;
            Root.RemoveFromClassList("empty");
            if (definition.backgroundSprite != null)
                Root.style.backgroundImage = new StyleBackground(definition.backgroundSprite);
            else
                Root.style.backgroundColor = definition.placeholderColor;

            Action.style.display = DisplayStyle.None;

            if (Badge != null)
            {
                Badge.style.display = DisplayStyle.Flex;
                if (BadgeIcon != null)
                    BadgeIcon.text = Phase1UIController.GetRoomIcon(definition.type);
                if (BadgeName != null)
                    BadgeName.text = Localization.RoomName(definition.type).ToUpperInvariant();
                if (BadgeCount != null)
                    BadgeCount.text = Phase1UIController.FormatCapacityDots(room.Workers.Count, room.Capacity);

                Badge.EnableInClassList("full", room.IsFull);
            }
        }

        public static string BuildStatus(RoomState room, GameState state)
        {
            if (room == null || !room.IsBuilt)
                return string.Empty;

            switch (room.Definition.type)
            {
                case RoomType.Kitchen:
                {
                    float food = RoomSystem.EstimateFoodProduction(room, state);
                    return food > 0.01f
                        ? Localization.T("ui.room.food_status", food.ToString("0.#"))
                        : Localization.T("ui.room.no_cook");
                }
                case RoomType.Workshop:
                {
                    float repair = IntegritySystem.EstimateWorkshopRepair(room, state);
                    return repair > 0.01f
                        ? Localization.T("ui.room.repair_status", repair.ToString("0.#"))
                        : Localization.T("ui.room.no_mechanic");
                }
                case RoomType.Beds:
                    return Localization.T("ui.room.beds_status", room.Workers.Count, room.Definition.bedCapacity, state.Config.energyRestGain.ToString("0"));
                case RoomType.Recreation:
                    return room.Workers.Count > 0
                        ? Localization.T(
                            "ui.room.recreation_status",
                            state.Config.recreationMoraleGain.ToString("0"),
                            state.Config.traumaRecoveryRecreation.ToString("0"))
                        : Localization.T("ui.room.no_staff");
                case RoomType.ExteriorHelm:
                    if (room.Workers.Count > 0)
                        return Localization.T("ui.room.helm_pilot", ((1f - state.Config.pilotWearMultiplier) * 100f).ToString("0"));
                    return Localization.T("ui.room.no_pilot");
                default:
                    return Localization.RoomDescription(room.Definition.type);
            }
        }
    }
}
