using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private VisualElement bedsUpgradeModal;
        private Label bedsUpgradeTitle;
        private Label bedsUpgradeDesc;
        private Label bedsUpgradeInfo;
        private Button bedsUpgradeConfirm;
        private Button bedsUpgradeCancel;

        private void BindBedsUpgradeModal()
        {
            bedsUpgradeModal = root.Q<VisualElement>("beds-upgrade-modal");
            bedsUpgradeTitle = root.Q<Label>("beds-upgrade-title");
            bedsUpgradeDesc = root.Q<Label>("beds-upgrade-desc");
            bedsUpgradeInfo = root.Q<Label>("beds-upgrade-info");
            bedsUpgradeConfirm = root.Q<Button>("beds-upgrade-confirm");
            bedsUpgradeCancel = root.Q<Button>("beds-upgrade-cancel");

            if (bedsUpgradeModal != null)
                bedsUpgradeModal.focusable = true;

            if (bedsUpgradeConfirm != null)
                bedsUpgradeConfirm.clicked += ConfirmBedsUpgrade;

            if (bedsUpgradeCancel != null)
                bedsUpgradeCancel.clicked += CloseBedsUpgradeConfirmation;

            if (bedsUpgradeModal != null)
            {
                bedsUpgradeModal.RegisterCallback<KeyDownEvent>(evt =>
                {
                    if (evt.keyCode == KeyCode.Escape && IsOpen(bedsUpgradeModal))
                    {
                        CloseBedsUpgradeConfirmation();
                        evt.StopPropagation();
                    }
                });
            }
        }

        private void OpenBedsUpgradeConfirmation()
        {
            if (bedsUpgradeModal == null || controller == null || controller.State == null || controller.State.Config == null)
                return;

            if (IsExpeditionCinematicActive || IsAnyModalOpen())
                return;

            GameState state = controller.State;
            RoomState beds = state.GetFirstBuiltRoom(RoomType.Beds);
            if (beds == null || beds.IsBroken || beds.Capacity >= state.Config.maxCrew)
                return;

            int cost = Mathf.Max(0, state.Config.bedsUpgradeCost);
            if (state.Materials < cost)
                return;

            if (bedsUpgradeTitle != null)
                bedsUpgradeTitle.text = Localization.T("ui.beds_upgrade.title");
            if (bedsUpgradeDesc != null)
                bedsUpgradeDesc.text = Localization.T("ui.beds_upgrade.desc", beds.Capacity, beds.Capacity + 1, state.Config.maxCrew);
            if (bedsUpgradeInfo != null)
                bedsUpgradeInfo.text = Localization.T("ui.beds_upgrade.info", cost, state.Materials);
            if (bedsUpgradeConfirm != null)
            {
                bedsUpgradeConfirm.text = Localization.T("ui.beds_upgrade.confirm", cost);
                bedsUpgradeConfirm.SetEnabled(true);
            }
            if (bedsUpgradeCancel != null)
                bedsUpgradeCancel.text = Localization.T("ui.beds_upgrade.cancel");

            HideTooltip();
            Show(bedsUpgradeModal);
            controller.SimulationTime?.SetPausedByModal(true);
            UpdateTutorialStepUI();
            bedsUpgradeModal?.Focus();
        }

        private void ConfirmBedsUpgrade()
        {
            if (!IsOpen(bedsUpgradeModal) || controller == null || controller.State == null)
                return;

            RoomState beds = controller.State.GetFirstBuiltRoom(RoomType.Beds);
            CloseBedsUpgradeConfirmation();

            if (beds != null)
                controller.UpgradeBeds(beds);
        }

        private void CloseBedsUpgradeConfirmation()
        {
            if (!IsOpen(bedsUpgradeModal))
                return;

            Hide(bedsUpgradeModal);
            controller?.SimulationTime?.SetPausedByModal(false);
            SuppressTooltipsAfterModalReturn(2);
            UpdateTutorialStepUI();
        }

        private void ShowBedsUpgradeTooltip(PointerEnterEvent evt)
        {
            if (gameTooltip == null || controller == null || controller.State == null || controller.State.Config == null)
                return;

            if (suppressTooltipsUntilPointerMove || suppressTooltipsFrames > 0 || IsExpeditionCinematicActive || IsAnyModalOpen())
            {
                HideTooltip();
                return;
            }

            GameState state = controller.State;
            RoomState beds = state.GetFirstBuiltRoom(RoomType.Beds);
            if (beds == null || beds.IsBroken || beds.Capacity >= state.Config.maxCrew)
                return;

            int cost = Mathf.Max(0, state.Config.bedsUpgradeCost);
            isInteriorTooltipActive = false;
            SetTooltipStatRowsVisible(true);

            if (tooltipIcon != null) tooltipIcon.text = string.Empty;
            if (tooltipTitle != null) tooltipTitle.text = Localization.RoomName(RoomType.Beds).ToUpperInvariant();
            if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.upgrade");
            if (tooltipDesc != null) tooltipDesc.text = Localization.T("ui.tooltip.beds_upgrade_desc");
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_effect");
            if (tooltipEffect != null) tooltipEffect.text = Localization.T("ui.tooltip.beds_upgrade_effect", beds.Capacity, beds.Capacity + 1);
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_cost");
            if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.beds_upgrade_cost", cost, state.Materials);
            if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.beds_upgrade_hint");

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }
    }
}
