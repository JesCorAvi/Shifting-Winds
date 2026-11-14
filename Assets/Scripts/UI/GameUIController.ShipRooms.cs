using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private VisualElement buildModal;
        private Label buildTitle;
        private Label buildSubtitle;
        private Button buildClose;

        private bool isBuildModeActive = false;
        private int pendingBuildSlot = -1;

        // Tooltip Universal
        private VisualElement gameTooltip;
        private Label tooltipIcon;
        private Label tooltipTitle;
        private Label tooltipTag;
        private Label tooltipDesc;
        private Label tooltipEffect;
        private Label tooltipCrew;
        private Label tooltipHint;
        private Label tooltipLblEffect;
        private Label tooltipLblCrew;
        private Sprite cachedEmptyRoomSprite;

        private void LayoutRoom(RoomSlotUI room)
        {
            Vector2 position = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
            Vector2 size = RoomSize;
            room.Root.style.width = size.x;
            room.Root.style.height = size.y;
            room.Root.style.left = position.x - size.x * 0.5f;
            room.Root.style.top = position.y - size.y * 0.5f;
        }

        private void OnRoomClicked(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear clics en salas interiores durante el modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            RoomState room = controller.State.Rooms[slotIndex];
            if (room == null || !room.IsBuilt)
            {
                OpenBuild(slotIndex);
                return;
            }

            if (controller.SelectedCrew != null)
            {
                controller.AssignSelectedCrew(room);
            }
            else if (room.Workers.Count > 0)
            {
                controller.SelectCrew(room.Workers[0]);
            }
            else
            {
                controller.AddLog(room.DisplayName + ": " + Localization.RoomDescription(room.Definition.type));
            }
        }

        private void OnStationClicked(int stationIndex)
        {
            if (controller == null || controller.State == null || controller.State.IsGameOver)
                return;

            int extIndex = stationIndex - 100;
            if (extIndex < 0 || extIndex >= controller.State.ExteriorStations.Count)
                return;

            RoomState station = controller.State.ExteriorStations[extIndex];
            if (controller.SelectedCrew != null)
            {
                controller.AssignSelectedCrew(station);
            }
            else if (station.Workers.Count > 0)
            {
                controller.SelectCrew(station.Workers[0]);
            }
            else
            {
                controller.AddLog(station.DisplayName + ": " + Localization.RoomDescription(station.Type));
            }
        }

        private void OnRoomAction(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear acciones de salas interiores durante el modo exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            RoomState room = controller.State.Rooms[slotIndex];
            if (room == null || !room.IsBuilt)
            {
                OpenBuild(slotIndex);
                return;
            }

            if (room.Definition.type == RoomType.Workshop)
                controller.RepairHull();
        }

        private void OpenBuild(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear apertura del modal de construcción en modo exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            pendingBuildSlot = slotIndex;
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(buildModal);
            RefreshBuildModal();
        }

        private void HideBuild()
        {
            Hide(buildModal);
            pendingBuildSlot = -1;
        }

        private void RefreshBuildModal()
        {
            if (controller.State == null || pendingBuildSlot < 0)
                return;

            buildSubtitle.text = Localization.T("ui.build.subtitle", pendingBuildSlot + 1, controller.State.Materials);

            int targetCount = (database != null && database.buildableRooms != null) ? database.buildableRooms.Count : buildRows.Count;
            if (buildRowsContainer != null && buildRows.Count != targetCount)
            {
                buildRowsContainer.Clear();
                buildRows.Clear();
                for (int i = 0; i < targetCount; i++)
                {
                    VisualElement element = InstantiateRoot(buildRowTemplate, "build-row");
                    element.name = $"build-row-{i}";
                    buildRowsContainer.Add(element);
                    BuildRowUI row = new BuildRowUI(element);
                    row.BuildButton.clicked += () => TryBuild(row.Definition);
                    buildRows.Add(row);
                }
            }

            for (int i = 0; i < buildRows.Count; i++)
            {
                RoomDefinition definition = (database != null && database.buildableRooms != null && i < database.buildableRooms.Count) ? database.buildableRooms[i] : null;
                buildRows[i].SetDefinition(definition, controller.State.Materials);
            }
        }

        private void TryBuild(RoomDefinition definition)
        {
            if (pendingBuildSlot < 0 || definition == null)
                return;

            if (controller.BuildRoom(pendingBuildSlot, definition))
                HideBuild();
            else
                RefreshBuildModal();
        }

        private int FindRoomSlotUnder(Vector2 panelPosition)
        {
            if (root == null || root.panel == null)
                return -1;

            bool isExterior = cameraElevation > 0.15f || targetElevation > 0.5f;
            VisualElement picked = root.panel.Pick(panelPosition);
            VisualElement current = picked;
            while (current != null)
            {
                if (current.userData is int slot)
                {
                    // En modo navegación exterior, ignorar completamente las salas interiores
                    // Solo las estaciones exteriores en cubierta (>= 100) son seleccionables
                    if (isExterior && slot < 100)
                        return -1;

                    return slot;
                }
                current = current.parent;
            }

            return -1;
        }

        private Vector2 GetSlotCanvasPosition(int index)
        {
            if (layout != null)
                return layout.GetPosition(index, FallbackSlotPosition(index));

            return FallbackSlotPosition(index);
        }

        private Vector2 GetDeckCanvasPosition(int index)
        {
            if (layout != null)
                return layout.GetCrewDeckPosition(index, FallbackDeckPosition(index));

            return FallbackDeckPosition(index);
        }

        private static Vector2 FallbackSlotPosition(int index)
        {
            switch (index)
            {
                case 0: return new Vector2(-623f, -40f);
                case 1: return new Vector2(-235f, -40f);
                case 2: return new Vector2(154f, -40f);
                case 3: return new Vector2(543f, -40f);
                case 4: return new Vector2(-623f, -242f);
                case 5: return new Vector2(-235f, -242f);
                case 6: return new Vector2(154f, -242f);
                default: return new Vector2(543f, -242f);
            }
        }

        private static Vector2 FallbackDeckPosition(int index)
        {
            switch (index)
            {
                case 0: return new Vector2(-484f, 150f);
                case 1: return new Vector2(-279f, 150f);
                case 2: return new Vector2(-73f, 150f);
                case 3: return new Vector2(132f, 150f);
                default: return new Vector2(337f, 150f);
            }
        }

        private Vector2 CanvasToShipUi(Vector2 canvasPosition)
        {
            Vector2 worldSize = layout != null && layout.hullWorldSize.x > 0.01f && layout.hullWorldSize.y > 0.01f
                ? layout.hullWorldSize
                : new Vector2(22f, 11f);
            Vector2 shipSize = ShipSize;
            float canvasScale = layout != null && layout.canvasScale > 0.0001f ? layout.canvasScale : 0.01f;

            float worldX = canvasPosition.x * canvasScale;
            float worldY = canvasPosition.y * canvasScale;
            float u = (worldX + worldSize.x * 0.5f) / worldSize.x;
            float v = (worldSize.y * 0.5f - worldY) / worldSize.y;
            return new Vector2(u * shipSize.x, v * shipSize.y);
        }

        private void ShowRoomTooltip(PointerEnterEvent evt, RoomSlotUI roomSlot)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            // Bloquear tooltips interiores en modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
            {
                HideTooltip();
                isInteriorTooltipActive = false;
                return;
            }

            isInteriorTooltipActive = true;
            GameState state = controller.State;
            RoomState room = roomSlot.CurrentRoom;

            if (room == null || !room.IsBuilt)
            {
                if (tooltipIcon != null) tooltipIcon.text = string.Empty;
                if (tooltipTitle != null) tooltipTitle.text = Localization.T("ui.room.empty_title");
                if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.bay");
                if (tooltipDesc != null) tooltipDesc.text = Localization.T("ui.tooltip.bay_desc");
                if (tooltipEffect != null) tooltipEffect.text = Localization.T("ui.tooltip.bay_effect", state.Materials);
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.bay_crew");
                if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.bay_hint");
            }
            else
            {
                RoomDefinition def = room.Definition;
                if (tooltipIcon != null) tooltipIcon.text = GetRoomIcon(def.type);
                if (tooltipTitle != null) tooltipTitle.text = room.DisplayName.ToUpperInvariant();
                if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.interior");
                if (tooltipDesc != null) tooltipDesc.text = Localization.RoomDescription(def.type);
                if (tooltipEffect != null) tooltipEffect.text = RoomSlotUI.BuildStatus(room, state);

                if (room.Workers.Count == 0)
                {
                    if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_empty", room.Capacity);
                }
                else
                {
                    string names = string.Join(" · ", room.Workers.Where(w => w != null).Select(w => w.FirstName));
                    if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_count", room.Workers.Count, room.Capacity, names);
                }

                if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.hint_room");
            }

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void ShowExteriorStationTooltip(PointerEnterEvent evt, int extIndex)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            isInteriorTooltipActive = false;
            GameState state = controller.State;
            if (extIndex < 0 || extIndex >= state.ExteriorStations.Count)
                return;

            RoomState station = state.ExteriorStations[extIndex];
            if (tooltipIcon != null) tooltipIcon.text = GetRoomIcon(station.Type);
            if (tooltipTitle != null) tooltipTitle.text = station.DisplayName.ToUpperInvariant();
            if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.deck");
            if (tooltipDesc != null) tooltipDesc.text = Localization.RoomDescription(station.Type);

            switch (station.Type)
            {
                case RoomType.ExteriorHelm:
                    bool hasPilot = station.Workers.Any(w => w.IsAlive);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = hasPilot
                            ? Localization.T("ui.tooltip.helm_effect_on", ((1f - state.Config.pilotWearMultiplier) * 100f).ToString("0"))
                            : Localization.T("ui.tooltip.helm_effect_off");
                    }
                    break;

                case RoomType.Mast:
                    int sailors = station.Workers.Count(w => w.IsAlive && !w.IsOnExpedition);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = sailors >= 2
                            ? Localization.T("ui.tooltip.mast_effect_full")
                            : (sailors == 1 ? Localization.T("ui.tooltip.mast_effect_partial") : Localization.T("ui.tooltip.mast_effect_off"));
                    }
                    break;

                case RoomType.CrowNest:
                    bool hasLookout = station.Workers.Any(w => w.IsAlive && !w.IsOnExpedition);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = hasLookout
                            ? Localization.T("ui.tooltip.crows_effect_on")
                            : Localization.T("ui.tooltip.crows_effect_off");
                    }
                    break;
            }

            if (station.Workers.Count == 0)
            {
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_empty", station.Capacity);
            }
            else
            {
                string names = string.Join(" · ", station.Workers.Where(w => w != null).Select(w => w.FirstName));
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_count", station.Workers.Count, station.Capacity, names);
            }

            if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.hint_station");
            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void MoveTooltip(PointerMoveEvent evt)
        {
            PositionTooltip(evt.position);
        }

        private void HideTooltip()
        {
            isInteriorTooltipActive = false;
            if (gameTooltip != null)
                gameTooltip.AddToClassList("hidden");
        }

        private void PositionTooltip(Vector2 mousePosition)
        {
            if (gameTooltip == null || root == null)
                return;

            float tooltipWidth = gameTooltip.resolvedStyle.width > 0 ? gameTooltip.resolvedStyle.width : 290f;
            float tooltipHeight = gameTooltip.resolvedStyle.height > 0 ? gameTooltip.resolvedStyle.height : 175f;
            float screenWidth = root.resolvedStyle.width > 0 ? root.resolvedStyle.width : 1920f;
            float screenHeight = root.resolvedStyle.height > 0 ? root.resolvedStyle.height : 1080f;

            float targetX = mousePosition.x + 16f;
            float targetY = mousePosition.y + 16f;

            if (targetX + tooltipWidth > screenWidth - 12f)
                targetX = mousePosition.x - tooltipWidth - 16f;

            if (targetY + tooltipHeight > screenHeight - 12f)
                targetY = mousePosition.y - tooltipHeight - 16f;

            gameTooltip.style.left = Mathf.Max(12f, targetX);
            gameTooltip.style.top = Mathf.Max(12f, targetY);
        }
    }
}
