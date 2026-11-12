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

        // Controles de tiempo real continuo
        private Button speedPauseBtn;
        private Button speed1xBtn;
        private Button speed2xBtn;
        private Button speed3xBtn;
        private VisualElement cycleProgressFill;
        private Label cycleTimeLabel;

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
            UpdateSpeedControls(state);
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

        private void BindSpeedControls(VisualElement root)
        {
            if (root == null)
                return;

            speedPauseBtn = root.Q<Button>("speed-pause-btn");
            speed1xBtn = root.Q<Button>("speed-1x-btn");
            speed2xBtn = root.Q<Button>("speed-2x-btn");
            speed3xBtn = root.Q<Button>("speed-3x-btn");
            cycleProgressFill = root.Q<VisualElement>("cycle-progress-fill");
            cycleTimeLabel = root.Q<Label>("cycle-time-label");

            if (speedPauseBtn != null)
                speedPauseBtn.clicked += () => controller.SetSimulationSpeed(SimulationSpeed.Paused);
            if (speed1xBtn != null)
                speed1xBtn.clicked += () => controller.SetSimulationSpeed(SimulationSpeed.Normal);
            if (speed2xBtn != null)
                speed2xBtn.clicked += () => controller.SetSimulationSpeed(SimulationSpeed.Fast);
            if (speed3xBtn != null)
                speed3xBtn.clicked += () => controller.SetSimulationSpeed(SimulationSpeed.Ultra);
        }

        private void UpdateSpeedControls(GameState state)
        {
            if (controller == null)
                return;

            SimulationSpeed current = controller.SimulationSpeed;
            bool isPaused = controller.SimulationTime != null && (controller.SimulationTime.IsPausedByModal || current == SimulationSpeed.Paused);

            SetButtonActive(speedPauseBtn, isPaused);
            SetButtonActive(speed1xBtn, !isPaused && current == SimulationSpeed.Normal);
            SetButtonActive(speed2xBtn, !isPaused && current == SimulationSpeed.Fast);
            SetButtonActive(speed3xBtn, !isPaused && current == SimulationSpeed.Ultra);

            if (controller.SimulationTime != null && state != null && state.Config != null)
            {
                float progress = controller.SimulationTime.CycleProgress(state.Config);
                if (cycleProgressFill != null)
                    cycleProgressFill.style.width = Length.Percent(progress * 100f);

                if (cycleTimeLabel != null)
                {
                    float remainingSecs = Mathf.Max(0f, state.Config.secondsPerCycle - controller.SimulationTime.CycleTimer);
                    cycleTimeLabel.text = $"{Mathf.CeilToInt(remainingSecs)}s";
                }
            }
        }

        private static void SetButtonActive(Button btn, bool active)
        {
            if (btn == null) return;
            btn.EnableInClassList("speed-btn-active", active);
        }

        #endregion
    }
}
