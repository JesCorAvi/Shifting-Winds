using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class Phase1UIController
    {
        #region TopBar HUD Fields

        private Label turnLabel;
        private Label foodLabel;
        private Label materialLabel;
        private Label peopleLabel;
        private Label moraleLabel;
        private Label integrityLabel;
        private Label phaseLabel;
        private Label logTitle;
        private Label foodValue;
        private Label materialValue;
        private Label peopleValue;
        private Label moraleValue;
        private Label integrityValue;
        private Label logText;
        private Label helpText;

        private Label locationLabel;
        private Label locationValue;
        private Label threatLabel;
        private Label threatValue;

        #endregion

        #region TopBar HUD Logic

        private void UpdateTopBarHUD(GameState state)
        {
            if (state == null)
                return;

            if (turnLabel != null)
                turnLabel.text = Localization.T("ui.turn", state.Turn);
            if (foodValue != null)
                foodValue.text = state.Food.ToString();
            if (materialValue != null)
                materialValue.text = state.Materials.ToString();
            if (peopleValue != null)
                peopleValue.text = $"{state.LivingCrewCount}/{state.CrewCapacity}";
            if (moraleValue != null)
                moraleValue.text = $"{state.AverageMorale:0}";
            if (integrityValue != null)
                integrityValue.text = $"{state.Integrity:0}%";

            SetValueState(foodValue, state.Food, 3f, 0f);
            SetValueState(materialValue, state.Materials, 10f, 0f);
            SetValueState(moraleValue, state.AverageMorale, 60f, 30f);
            SetValueState(integrityValue, state.Integrity, 60f, 30f);

            UpdateLocationChip(state);
            UpdateMapButton(state);
            UpdateThreatChip(state);
        }

        private void UpdateLocationChip(GameState state)
        {
            if (locationValue == null || state.Map == null)
                return;

            if (state.Map.Travel != null)
            {
                locationValue.text = Localization.T(
                    "ui.location.traveling",
                    MapSystem.GetTravelDestinationName(state),
                    state.Map.Travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                locationValue.text = $"{MapSystem.GetCurrentNodeName(state)} [EXP]";
            }
            else if (state.Map.IsLanded)
            {
                locationValue.text = Localization.T("ui.location.landed", MapSystem.GetCurrentNodeName(state));
            }
            else
            {
                locationValue.text = MapSystem.GetCurrentNodeName(state);
            }
        }

        private void UpdateMapButton(GameState state)
        {
            if (mapButton == null || state.Map == null)
                return;

            if (state.Map.Travel != null)
            {
                mapButton.text = Localization.T("ui.map.traveling", state.Map.Travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                mapButton.text = Localization.T("ui.button.expedition", state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                mapButton.text = Localization.T("ui.map.landed");
            }
            else
            {
                mapButton.text = Localization.T("ui.map");
            }
        }

        private void UpdateThreatChip(GameState state)
        {
            if (threatValue == null || state == null)
                return;

            int tier = DifficultySystem.GetTier(state);
            threatValue.text = DifficultySystem.GetTierName(tier);
            threatValue.RemoveFromClassList("value-warn");
            threatValue.RemoveFromClassList("value-danger");

            if (tier >= 3)
                threatValue.AddToClassList("value-danger");
            else if (tier >= 1)
                threatValue.AddToClassList("value-warn");
        }

        private void SetValueState(Label label, float value, float warnBelow, float dangerBelow)
        {
            if (label == null)
                return;

            label.RemoveFromClassList("value-warn");
            label.RemoveFromClassList("value-danger");

            if (value <= dangerBelow)
                label.AddToClassList("value-danger");
            else if (value < warnBelow)
                label.AddToClassList("value-warn");
        }

        #endregion
    }
}
