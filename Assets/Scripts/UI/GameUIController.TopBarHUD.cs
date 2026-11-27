using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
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
        private VisualElement foodChip;
        private VisualElement materialChip;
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

        private enum ResourceCapState
        {
            Normal,
            NearCap,
            Full
        }

        private ResourceCapState foodCapAlertState = ResourceCapState.Normal;
        private ResourceCapState materialCapAlertState = ResourceCapState.Normal;
        private GameState lastObservedCapState = null;

        #endregion

        #region TopBar HUD Logic

        private void UpdateTopBarHUD(GameState state)
        {
            if (state == null)
                return;

            if (lastObservedCapState != state)
            {
                if (lastObservedCapState != null)
                    lastObservedCapState.OnResourceCapped -= HandleResourceCapped;

                lastObservedCapState = state;

                if (lastObservedCapState != null)
                    lastObservedCapState.OnResourceCapped += HandleResourceCapped;

                foodCapAlertState = GetCapState(state.Food, state.MaxFood);
                materialCapAlertState = GetCapState(state.Materials, state.MaxMaterials);
            }

            if (turnLabel != null)
                turnLabel.text = Localization.T("ui.day", state.Turn);
            if (peopleValue != null)
                peopleValue.text = $"{state.LivingCrewCount}/{state.CrewCapacity}";
            if (moraleValue != null)
                moraleValue.text = $"{state.AverageMorale:0}";
            if (integrityValue != null)
                integrityValue.text = $"{state.Integrity:0}%";

            UpdateResourceCapacityDisplay(foodValue, foodChip, state.Food, state.MaxFood, 3f, 0f, ref foodCapAlertState, "food");
            UpdateResourceCapacityDisplay(materialValue, materialChip, state.Materials, state.MaxMaterials, 10f, 0f, ref materialCapAlertState, "materials");

            SetValueState(moraleValue, state.AverageMorale, 60f, 30f);
            SetValueState(integrityValue, state.Integrity, 60f, 30f);

            UpdateLocationChip(state);
            UpdateMapButton(state);
            UpdateThreatChip(state);
            UpdateSpeedControls(state);
        }

        private void CleanupTopBarHUD()
        {
            if (lastObservedCapState != null)
            {
                lastObservedCapState.OnResourceCapped -= HandleResourceCapped;
                lastObservedCapState = null;
            }
        }

        private void HandleResourceCapped(string message)
        {
            if (!string.IsNullOrEmpty(message))
                controller?.AddLog(message);
        }

        private static ResourceCapState GetCapState(int current, int max)
        {
            if (current >= max)
                return ResourceCapState.Full;

            int nearThreshold = Mathf.Max(1, Mathf.FloorToInt(max * 0.90f));
            if (current >= nearThreshold)
                return ResourceCapState.NearCap;

            return ResourceCapState.Normal;
        }

        private void UpdateResourceCapacityDisplay(
            Label valueLabel,
            VisualElement chipElement,
            int current,
            int max,
            float scarcityWarnBelow,
            float scarcityDangerBelow,
            ref ResourceCapState alertState,
            string resourceKey)
        {
            if (valueLabel != null)
            {
                valueLabel.text = $"{current}/{max}";
                valueLabel.RemoveFromClassList("value-warn");
                valueLabel.RemoveFromClassList("value-danger");
            }

            if (chipElement != null)
            {
                chipElement.RemoveFromClassList("cap-alert");
                chipElement.RemoveFromClassList("cap-full");
            }

            ResourceCapState newState = GetCapState(current, max);

            // Al acercarse o llegar al límite de capacidad, se resalta en rojo
            if (newState == ResourceCapState.Full)
            {
                valueLabel?.AddToClassList("value-danger");
                chipElement?.AddToClassList("cap-full");

                if (alertState != ResourceCapState.Full)
                {
                    controller?.AddLog(Localization.T($"ui.alert.{resourceKey}_full_cap", current, max));
                }
            }
            else if (newState == ResourceCapState.NearCap)
            {
                valueLabel?.AddToClassList("value-danger");
                chipElement?.AddToClassList("cap-alert");

                if (alertState == ResourceCapState.Normal)
                {
                    controller?.AddLog(Localization.T($"ui.alert.{resourceKey}_near_cap", current, max));
                }
            }
            else
            {
                // Escasez tradicional si los recursos son críticamente bajos
                if (valueLabel != null)
                {
                    if (current <= scarcityDangerBelow)
                        valueLabel.AddToClassList("value-danger");
                    else if (current < scarcityWarnBelow)
                        valueLabel.AddToClassList("value-warn");
                }
            }

            alertState = newState;
        }

        private void UpdateLocationChip(GameState state)
        {
            if (locationValue == null || state.Map == null)
                return;

            if (state.Map.Travel != null)
            {
                MapTravel travel = state.Map.Travel;
                float remSec = Mathf.Max(0f, travel.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";

                float totalSec = travel.TotalDurationSeconds > 0f ? travel.TotalDurationSeconds : Mathf.Max(1f, travel.TotalTurns * 60f);
                float progress = Mathf.Clamp01(1f - (remSec / totalSec));
                int pct = Mathf.RoundToInt(progress * 100f);

                string dest = MapSystem.GetTravelDestinationName(state);
                locationValue.text = Localization.T("ui.location.traveling_countdown", dest, timeStr, pct);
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
                MapTravel travel = state.Map.Travel;
                float remSec = Mathf.Max(0f, travel.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";
                mapButton.text = Localization.T("ui.map.traveling_time", timeStr);
            }
            else if (state.Map.IsExpeditionActive)
            {
                MapExpedition exp = state.Map.Expedition;
                float remSec = Mathf.Max(0f, exp.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";
                mapButton.text = Localization.T("ui.button.expedition", timeStr);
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
                speedPauseBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Paused); NotifyTutorialSpeedChanged(); };
            if (speed1xBtn != null)
                speed1xBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Normal); NotifyTutorialSpeedChanged(); };
            if (speed2xBtn != null)
                speed2xBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Fast); NotifyTutorialSpeedChanged(); };
            if (speed3xBtn != null)
                speed3xBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Ultra); NotifyTutorialSpeedChanged(); };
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
                if (state.Map != null && state.Map.Travel != null)
                {
                    MapTravel travel = state.Map.Travel;
                    float total = travel.TotalDurationSeconds > 0f ? travel.TotalDurationSeconds : Mathf.Max(1f, travel.TotalTurns * state.Config.secondsPerCycle);
                    float travelProgress = Mathf.Clamp01(1f - (travel.RemainingSeconds / total));

                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(travelProgress * 100f);

                    if (cycleTimeLabel != null)
                        cycleTimeLabel.text = $"{state.SolarPhaseSymbol} {state.FormattedTime} • {Mathf.CeilToInt(travel.RemainingSeconds)}s";
                }
                else if (state.Map != null && state.Map.IsExpeditionActive)
                {
                    MapExpedition exp = state.Map.Expedition;
                    float expSecsPerTurn = state.Config != null ? state.Config.EffectiveExpeditionSecondsPerTurn : 25f;
                    float total = exp.TotalDurationSeconds > 0f ? exp.TotalDurationSeconds : Mathf.Max(5f, exp.TotalTurns * expSecsPerTurn);
                    float expProgress = Mathf.Clamp01(1f - (exp.RemainingSeconds / total));

                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(expProgress * 100f);

                    if (cycleTimeLabel != null)
                        cycleTimeLabel.text = $"{state.SolarPhaseSymbol} {state.FormattedTime} • EXP {Mathf.CeilToInt(exp.RemainingSeconds)}s";
                }
                else
                {
                    float dayProgress = state.DayTimeNormalized;
                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(dayProgress * 100f);

                    if (cycleTimeLabel != null)
                    {
                        string alertMarker = state.IsWindShiftImminent ? " (!)" : "";
                        cycleTimeLabel.text = $"{state.SolarPhaseSymbol} {state.FormattedTime}{alertMarker}";
                    }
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
