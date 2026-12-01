using System;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        /// <summary>
        /// Engancha los tooltips de los atributos S-H-I-F-T y de las necesidades
        /// (Hambre, Energía, Moral y Salud) en el inspector flotante y en la ficha.
        /// </summary>
        private void BindCrewStatTooltips(VisualElement root)
        {
            if (root == null)
                return;

            BindHoverTooltip(root.Q<VisualElement>("inspector-shift-s"), evt => ShowShiftTooltip(evt, "s"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-shift-h"), evt => ShowShiftTooltip(evt, "h"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-shift-i"), evt => ShowShiftTooltip(evt, "i"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-shift-f"), evt => ShowShiftTooltip(evt, "f"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-shift-t"), evt => ShowShiftTooltip(evt, "t"));

            BindHoverTooltip(root.Q<VisualElement>("carnet-shift-s"), evt => ShowShiftTooltip(evt, "s"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-shift-h"), evt => ShowShiftTooltip(evt, "h"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-shift-i"), evt => ShowShiftTooltip(evt, "i"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-shift-f"), evt => ShowShiftTooltip(evt, "f"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-shift-t"), evt => ShowShiftTooltip(evt, "t"));

            BindHoverTooltip(root.Q<VisualElement>("inspector-need-hunger"), evt => ShowNeedTooltip(evt, "hunger"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-need-energy"), evt => ShowNeedTooltip(evt, "energy"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-need-morale"), evt => ShowNeedTooltip(evt, "morale"));
            BindHoverTooltip(root.Q<VisualElement>("inspector-need-health"), evt => ShowNeedTooltip(evt, "health"));

            BindHoverTooltip(root.Q<VisualElement>("carnet-need-hunger"), evt => ShowNeedTooltip(evt, "hunger"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-need-energy"), evt => ShowNeedTooltip(evt, "energy"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-need-morale"), evt => ShowNeedTooltip(evt, "morale"));
            BindHoverTooltip(root.Q<VisualElement>("carnet-need-health"), evt => ShowNeedTooltip(evt, "health"));
        }

        private void BindHoverTooltip(VisualElement element, Action<PointerEnterEvent> show)
        {
            if (element == null)
                return;

            element.RegisterCallback<PointerEnterEvent>(evt => show(evt));
            element.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
            element.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
        }

        private bool BeginStatTooltip()
        {
            if (gameTooltip == null || controller == null || controller.State == null || controller.State.Config == null)
                return false;

            isInteriorTooltipActive = false;
            SetTooltipStatRowsVisible(true);
            if (tooltipIcon != null)
                tooltipIcon.text = string.Empty;
            return true;
        }

        private void FinishStatTooltip(PointerEnterEvent evt)
        {
            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void ShowShiftTooltip(PointerEnterEvent evt, string statKey)
        {
            if (!BeginStatTooltip())
                return;

            if (tooltipTitle != null)
                tooltipTitle.text = Localization.T($"ui.shift.{statKey}.title").ToUpperInvariant();
            if (tooltipTag != null)
                tooltipTag.text = Localization.T("ui.tooltip.tag.attribute");
            if (tooltipDesc != null)
                tooltipDesc.text = Localization.T($"ui.shift.{statKey}.desc");
            if (tooltipLblEffect != null)
                tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_affects");
            if (tooltipEffect != null)
                tooltipEffect.text = Localization.T($"ui.shift.{statKey}.affects");
            if (tooltipLblCrew != null)
                tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_improve");
            if (tooltipCrew != null)
                tooltipCrew.text = Localization.T($"ui.shift.{statKey}.improve");
            SetTooltipHint(Localization.T("ui.tooltip.shift_hint"), false);

            FinishStatTooltip(evt);
        }

        private void ShowNeedTooltip(PointerEnterEvent evt, string needKey)
        {
            if (!BeginStatTooltip())
                return;

            if (tooltipTitle != null)
                tooltipTitle.text = Localization.T($"ui.need.{needKey}.title").ToUpperInvariant();
            if (tooltipTag != null)
                tooltipTag.text = Localization.T("ui.tooltip.tag.crew_status");
            if (tooltipDesc != null)
                tooltipDesc.text = Localization.T($"ui.need.{needKey}.desc");
            if (tooltipLblEffect != null)
                tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_affects");
            if (tooltipEffect != null)
                tooltipEffect.text = Localization.T($"ui.need.{needKey}.affects");
            if (tooltipLblCrew != null)
                tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_raise");
            if (tooltipCrew != null)
                tooltipCrew.text = Localization.T($"ui.need.{needKey}.raise");
            if (tooltipLblLower != null)
                tooltipLblLower.text = Localization.T("ui.tooltip.lbl_lower");
            if (tooltipLower != null)
                tooltipLower.text = Localization.T($"ui.need.{needKey}.lower");
            SetTooltipLowerRowVisible(true);
            SetTooltipHint(Localization.T("ui.tooltip.need_hint"), false);

            FinishStatTooltip(evt);
        }
    }
}
