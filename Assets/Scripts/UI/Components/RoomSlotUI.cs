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

        private VisualElement breakdownOverlay;
        private Label breakdownLabel;
        private VisualElement repairProgressBar;
        private VisualElement repairProgressFill;
        private Sprite lastAppliedRoomSprite;
        private bool hasAppliedRoomSprite;
        private bool repairOverlayVisible;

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

            breakdownOverlay = root.Q<VisualElement>("room-breakdown-overlay");
            if (breakdownOverlay == null)
            {
                breakdownOverlay = new VisualElement();
                breakdownOverlay.name = "room-breakdown-overlay";
                breakdownOverlay.style.position = Position.Absolute;
                breakdownOverlay.style.left = 0;
                breakdownOverlay.style.top = 0;
                breakdownOverlay.style.right = 0;
                breakdownOverlay.style.bottom = 0;
                breakdownOverlay.style.backgroundColor = new Color(0.85f, 0.15f, 0.12f, 0.40f);
                breakdownOverlay.style.alignItems = Align.Center;
                breakdownOverlay.style.justifyContent = Justify.Center;
                breakdownOverlay.pickingMode = PickingMode.Ignore;
                breakdownOverlay.style.display = DisplayStyle.None;

                breakdownLabel = new Label("¡AVERÍA!");
                breakdownLabel.style.fontSize = 11;
                breakdownLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                breakdownLabel.style.color = Color.white;
                breakdownOverlay.Add(breakdownLabel);

                repairProgressBar = new VisualElement();
                repairProgressBar.style.width = Length.Percent(70);
                repairProgressBar.style.height = 4;
                repairProgressBar.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
                repairProgressBar.style.marginTop = 3;

                repairProgressFill = new VisualElement();
                repairProgressFill.style.height = Length.Percent(100);
                repairProgressFill.style.backgroundColor = new Color(0.95f, 0.75f, 0.2f, 1f);
                repairProgressBar.Add(repairProgressFill);
                breakdownOverlay.Add(repairProgressBar);

                root.Add(breakdownOverlay);
            }
        }

        private void ApplyRoomBackgroundSprite(Sprite sprite, Color fallbackColor)
        {
            if (sprite != null)
            {
                if (!hasAppliedRoomSprite || lastAppliedRoomSprite != sprite)
                {
                    Root.style.backgroundImage = new StyleBackground(sprite);
                    lastAppliedRoomSprite = sprite;
                    hasAppliedRoomSprite = true;
                }
            }
            else
            {
                if (!hasAppliedRoomSprite || lastAppliedRoomSprite != null)
                {
                    Root.style.backgroundImage = StyleKeyword.None;
                    lastAppliedRoomSprite = null;
                    hasAppliedRoomSprite = true;
                }
                Root.style.backgroundColor = fallbackColor;
            }
        }

        public void SetRoom(RoomState room, GameState state)
        {
            CurrentRoom = room;
            if (room == null || !room.IsBuilt)
            {
                Root.AddToClassList("empty");
                // La bahía vacía debe dejar ver el casco del barco: sin sprite ni relleno propio.
                ApplyRoomBackgroundSprite(null, Color.clear);

                if (Badge != null)
                    Badge.style.display = DisplayStyle.None;

                if (breakdownOverlay != null)
                    breakdownOverlay.style.display = DisplayStyle.None;
                repairOverlayVisible = false;

                Action.style.display = DisplayStyle.Flex;
                Action.SetEnabled(true);
                Action.text = Localization.T("ui.room.build");
                return;
            }

            RoomDefinition definition = room.Definition;
            Root.RemoveFromClassList("empty");
            ApplyRoomBackgroundSprite(definition.backgroundSprite, definition.placeholderColor);

            Action.style.display = DisplayStyle.None;

            if (Badge != null)
            {
                Badge.style.display = DisplayStyle.Flex;
                if (BadgeIcon != null)
                    BadgeIcon.text = GameUIController.GetRoomIcon(definition.type);
                if (BadgeName != null)
                    BadgeName.text = Localization.RoomName(definition.type).ToUpperInvariant();
                int workerOrOccupantCount = (definition.type == RoomType.Beds && state != null) 
                    ? state.GetSleepingOccupants(room) 
                    : room.Workers.Count;

                if (BadgeCount != null)
                    BadgeCount.text = GameUIController.FormatCapacityDots(workerOrOccupantCount, room.Capacity);

                Badge.EnableInClassList("full", workerOrOccupantCount >= room.Capacity);
            }

            RefreshRepairVisuals(state);
        }

        /// <summary>
        /// Actualiza solo la capa de avería/reparación. Se puede invocar cada frame para que
        /// la barra de progreso avance en tiempo real mientras el operario repara en la sala.
        /// </summary>
        public void RefreshRepairVisuals(GameState state)
        {
            if (breakdownOverlay == null)
                return;

            RoomState room = CurrentRoom;
            if (room == null || !room.IsBuilt || !room.IsBroken)
            {
                if (repairOverlayVisible)
                {
                    breakdownOverlay.style.display = DisplayStyle.None;
                    repairOverlayVisible = false;
                }
                return;
            }

            if (!repairOverlayVisible)
            {
                breakdownOverlay.style.display = DisplayStyle.Flex;
                repairOverlayVisible = true;
            }

            if (room.IsBeingRepaired)
            {
                bool repairerEnRoute = room.RepairWorker != null &&
                                       room.RepairWorker.ActivityState == CrewActivityState.WalkingToBreakdown;

                if (repairerEnRoute)
                {
                    if (repairProgressBar != null)
                        repairProgressBar.style.display = DisplayStyle.None;
                    if (breakdownLabel != null)
                        breakdownLabel.text = Localization.T("breakdown.repairer_en_route");
                    return;
                }

                if (repairProgressBar != null)
                    repairProgressBar.style.display = DisplayStyle.Flex;

                float duration = (state != null && state.Config != null)
                    ? Mathf.Max(0.01f, state.Config.roomBreakdownRepairDuration)
                    : 8f;
                float pct = Mathf.Clamp01(room.RepairProgress / duration);
                if (repairProgressFill != null)
                    repairProgressFill.style.width = Length.Percent(pct * 100f);
                if (breakdownLabel != null)
                    breakdownLabel.text = Localization.T("breakdown.repairing_progress", (pct * 100f).ToString("0"));
            }
            else
            {
                if (repairProgressBar != null)
                    repairProgressBar.style.display = DisplayStyle.None;
                if (breakdownLabel != null)
                    breakdownLabel.text = Localization.T("breakdown.broken_label");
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
                    int bedOccupants = (state != null) ? state.GetSleepingOccupants(room) : room.Workers.Count;
                    return Localization.T("ui.room.beds_status", bedOccupants, room.Capacity, state.Config.sleepEnergyRecoveryPerSecond.ToString("0.#"));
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
                case RoomType.Storage:
                    return Localization.T("ui.room.storage_status", state.Food, state.MaxFood, state.Materials, state.MaxMaterials);
                case RoomType.Library:
                    return Localization.T("ui.room.library_status", room.Workers.Count);
                case RoomType.Gym:
                    return Localization.T("ui.room.gym_status", room.Workers.Count);
                case RoomType.Brig:
                    return Localization.T("ui.room.brig_status", room.Workers.Count, room.Capacity);
                case RoomType.Cartographer:
                    return Localization.T("ui.room.cartographer_status", (MapSystem.GetCartographerSpeedBonus(state) * 100f).ToString("0"));
                case RoomType.Counselor:
                    return Localization.T("ui.room.counselor_status", room.Workers.Count);
                default:
                    return Localization.RoomDescription(room.Definition.type);
            }
        }

        /// <summary>
        /// Aplica el tinte atmosférico independiente a la bahía según si está construida (iluminada por dentro)
        /// o vacía/en construcción (oscurecida en la noche).
        /// </summary>
        public void ApplyAtmosphericTint(Color builtTint, Color unbuiltTint)
        {
            if (Root == null) return;
            bool isBuilt = CurrentRoom != null && CurrentRoom.IsBuilt;
            Root.style.unityBackgroundImageTintColor = isBuilt ? builtTint : unbuiltTint;
        }
    }
}
