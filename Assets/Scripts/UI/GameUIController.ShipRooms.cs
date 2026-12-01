using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private float lastRepairVisualsFrameUpdate;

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
        private VisualElement tooltipLowerRow;
        private Label tooltipLblLower;
        private Label tooltipLower;

        private void LayoutRoom(RoomSlotUI room)
        {
            Vector2 position = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
            Vector2 size = RoomSize;
            room.Root.style.width = size.x;
            room.Root.style.height = size.y;
            room.Root.style.left = position.x - size.x * 0.5f;
            room.Root.style.top = position.y - size.y * 0.5f;
        }

        /// <summary>
        /// Vuelve a aplicar las posiciones del ShipLayout a las bahías ya creadas.
        /// La usa la herramienta de edición de bahías para previsualizar en Play.
        /// </summary>
        public void RefreshRoomLayout()
        {
            if (roomSlots == null)
                return;

            for (int i = 0; i < roomSlots.Count; i++)
            {
                if (roomSlots[i] != null)
                    LayoutRoom(roomSlots[i]);
            }
        }

        private void OnRoomClicked(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear clics en salas interiores durante el modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            RoomState room = controller.State.Rooms[slotIndex];
            NotifyTutorialRoomInspected();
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
            NotifyTutorialRoomInspected();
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
            NotifyTutorialRoomInspected();
            if (room == null || !room.IsBuilt)
            {
                OpenBuild(slotIndex);
                return;
            }

            if (room.Definition.type == RoomType.Workshop)
                controller.RepairHull();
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
                case 0: return new Vector2(-1022.3f,  -763.5f); // Taller (Upper column 1)
                case 1: return new Vector2( -437.8f,  -763.5f); // Camarotes (Upper column 2)
                case 2: return new Vector2(  142.2f,  -763.5f); // Cocina (Upper column 3)
                case 3: return new Vector2(  721.9f,  -763.5f); // Hueco superior (Upper column 4)
                case 4: return new Vector2(-1022.3f, -1077.8f); // Hueco inferior (Lower column 1)
                case 5: return new Vector2( -437.8f, -1077.8f); // Hueco inferior (Lower column 2)
                case 6: return new Vector2(  142.2f, -1077.8f); // Hueco inferior (Lower column 3)
                default: return new Vector2(  721.9f, -1077.8f); // Slot 7: Hueco inferior (Lower column 4)
            }
        }

        private static Vector2 FallbackDeckPosition(int index)
        {
            switch (index)
            {
                case 0: return new Vector2(-556.0f, -582.0f);
                case 1: return new Vector2(-276.0f, -582.0f);
                case 2: return new Vector2(   3.0f, -582.0f);
                case 3: return new Vector2( 283.0f, -582.0f);
                default: return new Vector2( 562.0f, -582.0f);
            }
        }

        private Vector2 CanvasToShipUi(Vector2 canvasPosition)
        {
            Vector2 worldSize = layout != null && layout.hullWorldSize.x > 0.01f && layout.hullWorldSize.y > 0.01f
                ? layout.hullWorldSize
                : new Vector2(41.93f, 31.16f);
            Vector2 shipSize = ShipSize;
            float canvasScale = layout != null && layout.canvasScale > 0.0001f ? layout.canvasScale : 0.01f;

            float worldX = canvasPosition.x * canvasScale;
            float worldY = canvasPosition.y * canvasScale;
            float u = (worldX + worldSize.x * 0.5f) / worldSize.x;
            float v = (worldSize.y * 0.5f - worldY) / worldSize.y;
            return new Vector2(u * shipSize.x, v * shipSize.y);
        }

        private bool suppressTooltipsUntilPointerMove;
        private int suppressTooltipsFrames;
        private Vector2 suppressedPointerPos;
        private bool hasSuppressedPointerPos;

        public void SuppressTooltipsAfterModalReturn(int minFrames = 2)
        {
            HideTooltip();
            suppressTooltipsUntilPointerMove = true;
            suppressTooltipsFrames = Mathf.Max(suppressTooltipsFrames, minFrames);
            hasSuppressedPointerPos = false;
        }

        private void TickTooltipSuppression()
        {
            if (suppressTooltipsFrames > 0)
                suppressTooltipsFrames--;
        }

        private void NotifyTooltipPointerMoved(Vector2 position)
        {
            if (!suppressTooltipsUntilPointerMove)
                return;

            if (!hasSuppressedPointerPos)
            {
                suppressedPointerPos = position;
                hasSuppressedPointerPos = true;
                return;
            }

            if (suppressTooltipsFrames > 0)
            {
                suppressedPointerPos = position;
                return;
            }

            if ((position - suppressedPointerPos).sqrMagnitude >= 9f)
                suppressTooltipsUntilPointerMove = false;
        }

        private void ShowRoomTooltip(PointerEnterEvent evt, RoomSlotUI roomSlot)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            if (suppressTooltipsUntilPointerMove || suppressTooltipsFrames > 0 || IsExpeditionCinematicActive || IsAnyModalOpen())
            {
                HideTooltip();
                return;
            }

            // Bloquear tooltips interiores en modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
            {
                HideTooltip();
                isInteriorTooltipActive = false;
                return;
            }

            isInteriorTooltipActive = true;
            SetTooltipStatRowsVisible(true);
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_effect");
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_crew");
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
                SetTooltipHint(Localization.T("ui.tooltip.bay_hint"), false);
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

                if (room.IsBroken)
                {
                    if (tooltipTag != null)
                        tooltipTag.text = Localization.T("ui.tooltip.tag.broken");
                    SetTooltipHint(Localization.T("ui.tooltip.broken_room"), true);
                }
                else
                {
                    SetTooltipHint(Localization.T("ui.tooltip.hint_room"), false);
                }
            }

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void ShowExteriorStationTooltip(PointerEnterEvent evt, int extIndex)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            if (suppressTooltipsUntilPointerMove || suppressTooltipsFrames > 0 || IsExpeditionCinematicActive || IsAnyModalOpen())
            {
                HideTooltip();
                return;
            }

            isInteriorTooltipActive = false;
            SetTooltipStatRowsVisible(true);
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_effect");
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_crew");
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

            if (station.IsBroken)
            {
                if (tooltipTag != null)
                    tooltipTag.text = Localization.T("ui.tooltip.tag.broken");
                SetTooltipHint(Localization.T("ui.tooltip.broken_room"), true);
            }
            else
            {
                SetTooltipHint(Localization.T("ui.tooltip.hint_station"), false);
            }
            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void ShowTraitTooltip(PointerEnterEvent evt, TraitDefinition trait)
        {
            if (gameTooltip == null || trait == null)
                return;

            isInteriorTooltipActive = false;
            SetTooltipStatRowsVisible(false);

            if (tooltipIcon != null) tooltipIcon.text = string.Empty;
            if (tooltipTitle != null) tooltipTitle.text = Localization.TraitName(trait).ToUpperInvariant();
            if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.trait");
            if (tooltipDesc != null) tooltipDesc.text = Localization.TraitDescription(trait);
            SetTooltipHint(Localization.T("ui.tooltip.trait_hint"), false);

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void SetTooltipStatRowsVisible(bool visible)
        {
            DisplayStyle ds = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (tooltipEffect?.parent != null) tooltipEffect.parent.style.display = ds;
            if (tooltipCrew?.parent != null) tooltipCrew.parent.style.display = ds;
            SetTooltipLowerRowVisible(false);
        }

        private void SetTooltipLowerRowVisible(bool visible)
        {
            if (tooltipLowerRow != null)
                tooltipLowerRow.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void MoveTooltip(PointerMoveEvent evt)
        {
            PositionTooltip(evt.position);
        }

        private void SetTooltipHint(string text, bool repairWarning)
        {
            if (tooltipHint == null)
                return;
            tooltipHint.text = text;
            tooltipHint.EnableInClassList("repair-warning", repairWarning);
        }

        private void HideTooltip()
        {
            isInteriorTooltipActive = false;
            if (gameTooltip != null)
                gameTooltip.AddToClassList("hidden");
            if (tooltipHint != null)
                tooltipHint.EnableInClassList("repair-warning", false);
            SetTooltipLowerRowVisible(false);
        }

        private void PositionTooltip(Vector2 mousePosition)
        {
            if (gameTooltip == null || root == null)
                return;

            float tooltipWidth = gameTooltip.resolvedStyle.width > 0 ? gameTooltip.resolvedStyle.width : 400f;
            float tooltipHeight = gameTooltip.resolvedStyle.height > 0 ? gameTooltip.resolvedStyle.height : 220f;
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
