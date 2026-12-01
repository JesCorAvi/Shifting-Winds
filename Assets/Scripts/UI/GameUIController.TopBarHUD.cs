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
        private VisualElement peopleChip;
        private VisualElement moraleChip;
        private VisualElement integrityChip;
        private Label foodValue;
        private Label materialValue;
        private Label peopleValue;
        private Button peopleUpgradeButton;
        private Label moraleValue;
        private Label integrityValue;
        private Label foodRateLabel;
        private Label materialRateLabel;
        private Label moraleRateLabel;
        private Label integrityRateLabel;
        private Label logText;
        private Label helpText;

        private Label locationLabel;
        private Label locationValue;
        private VisualElement threatChip;
        private Label threatLabel;
        private Label threatValue;

        // Controles de tiempo real continuo
        private Button speedPauseBtn;
        private Button speed1xBtn;
        private Button speed2xBtn;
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

        private float lastTopBarFrameUpdate;

        private static void SetLabelTextIfChanged(TextElement label, string text)
        {
            if (label != null && label.text != text)
                label.text = text;
        }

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

            SetLabelTextIfChanged(turnLabel, Localization.T("ui.day", state.Turn));
            SetLabelTextIfChanged(peopleValue, $"{state.LivingCrewCount}/{state.CrewCapacity}");
            UpdatePeopleUpgradeButton(state);
            SetLabelTextIfChanged(moraleValue, $"{state.AverageMorale:0}");
            SetLabelTextIfChanged(integrityValue, $"{state.Integrity:0}%");

            UpdateResourceCapacityDisplay(foodValue, foodChip, state.Food, state.MaxFood, 3f, 0f, ref foodCapAlertState, "food");
            UpdateResourceCapacityDisplay(materialValue, materialChip, state.Materials, state.MaxMaterials, 10f, 0f, ref materialCapAlertState, "materials");

            SetValueState(moraleValue, state.AverageMorale, 60f, 30f);
            SetValueState(integrityValue, state.Integrity, 60f, 30f);

            UpdateDailyRateBadges(state);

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
                SetLabelTextIfChanged(valueLabel, $"{current}/{max}");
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
                SetLabelTextIfChanged(locationValue, Localization.T("ui.location.traveling_countdown", dest, timeStr, pct));
            }
            else if (state.Map.IsExpeditionActive)
            {
                SetLabelTextIfChanged(locationValue, $"{MapSystem.GetCurrentNodeName(state)} [EXP]");
            }
            else if (state.Map.IsLanded)
            {
                SetLabelTextIfChanged(locationValue, Localization.T("ui.location.landed", MapSystem.GetCurrentNodeName(state)));
            }
            else
            {
                SetLabelTextIfChanged(locationValue, MapSystem.GetCurrentNodeName(state));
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
                SetLabelTextIfChanged(mapButton, Localization.T("ui.map.traveling_time", timeStr));
            }
            else if (state.Map.IsExpeditionActive)
            {
                MapExpedition exp = state.Map.Expedition;
                float remSec = Mathf.Max(0f, exp.RemainingSeconds);
                int minutes = Mathf.FloorToInt(remSec / 60f);
                int seconds = Mathf.FloorToInt(remSec % 60f);
                string timeStr = $"{minutes:00}:{seconds:00}";
                SetLabelTextIfChanged(mapButton, Localization.T("ui.button.expedition", timeStr));
            }
            else if (state.Map.IsLanded)
            {
                SetLabelTextIfChanged(mapButton, Localization.T("ui.map.landed"));
            }
            else
            {
                SetLabelTextIfChanged(mapButton, Localization.T("ui.map"));
            }
        }

        private void UpdateThreatChip(GameState state)
        {
            if (threatValue == null || state == null)
                return;

            int tier = DifficultySystem.GetTier(state);
            SetLabelTextIfChanged(threatValue, DifficultySystem.GetTierName(tier));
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
            cycleProgressFill = root.Q<VisualElement>("cycle-progress-fill");
            cycleTimeLabel = root.Q<Label>("cycle-time-label");

            if (speedPauseBtn != null)
                speedPauseBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Paused); NotifyTutorialSpeedChanged(); };
            if (speed1xBtn != null)
                speed1xBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Normal); NotifyTutorialSpeedChanged(); };
            if (speed2xBtn != null)
                speed2xBtn.clicked += () => { controller.SetSimulationSpeed(SimulationSpeed.Fast); NotifyTutorialSpeedChanged(); };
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

            if (controller.SimulationTime != null && state != null && state.Config != null)
            {
                if (state.Map != null && state.Map.Travel != null)
                {
                    MapTravel travel = state.Map.Travel;
                    float total = travel.TotalDurationSeconds > 0f ? travel.TotalDurationSeconds : Mathf.Max(1f, travel.TotalTurns * state.Config.secondsPerCycle);
                    float travelProgress = Mathf.Clamp01(1f - (travel.RemainingSeconds / total));

                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(travelProgress * 100f);

                    SetLabelTextIfChanged(cycleTimeLabel, $"{state.SolarPhaseSymbol} {state.FormattedTime} • {Mathf.CeilToInt(travel.RemainingSeconds)}s");
                }
                else if (state.Map != null && state.Map.IsExpeditionActive)
                {
                    MapExpedition exp = state.Map.Expedition;
                    float expSecsPerTurn = state.Config != null ? state.Config.EffectiveExpeditionSecondsPerTurn : 25f;
                    float total = exp.TotalDurationSeconds > 0f ? exp.TotalDurationSeconds : Mathf.Max(5f, exp.TotalTurns * expSecsPerTurn);
                    float expProgress = Mathf.Clamp01(1f - (exp.RemainingSeconds / total));

                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(expProgress * 100f);

                    SetLabelTextIfChanged(cycleTimeLabel, $"{state.SolarPhaseSymbol} {state.FormattedTime} • EXP {Mathf.CeilToInt(exp.RemainingSeconds)}s");
                }
                else
                {
                    float dayProgress = state.DayTimeNormalized;
                    if (cycleProgressFill != null)
                        cycleProgressFill.style.width = Length.Percent(dayProgress * 100f);

                    string alertMarker = state.IsWindShiftImminent ? " (!)" : "";
                    SetLabelTextIfChanged(cycleTimeLabel, $"{state.SolarPhaseSymbol} {state.FormattedTime}{alertMarker}");
                }
            }
        }

        private static void SetButtonActive(Button btn, bool active)
        {
            if (btn == null) return;
            btn.EnableInClassList("speed-btn-active", active);
        }

        private void UpdateDailyRateBadges(GameState state)
        {
            DailyResourceRates rates = ResourceRateCalculator.Calculate(state);
            UpdateFoodRateBadge(rates);
            SetRateBadge(moraleRateLabel, rates.MoraleNetPerDay, "0.0");
            SetRateBadge(integrityRateLabel, rates.HullNetPerDay, "0.0", "%");
        }

        private void UpdatePeopleUpgradeButton(GameState state)
        {
            if (peopleUpgradeButton == null || state == null || state.Config == null)
                return;

            RoomState beds = state.GetFirstBuiltRoom(RoomType.Beds);
            bool canUpgrade = beds != null && !beds.IsBroken && beds.Capacity < state.Config.maxCrew;
            peopleUpgradeButton.style.display = canUpgrade ? DisplayStyle.Flex : DisplayStyle.None;

            if (!canUpgrade)
                return;

            bool affordable = state.Materials >= state.Config.bedsUpgradeCost;
            peopleUpgradeButton.SetEnabled(affordable);
            peopleUpgradeButton.style.opacity = affordable ? 1f : 0.45f;
        }

        private void UpdateFoodRateBadge(DailyResourceRates rates)
        {
            if (foodRateLabel == null)
                return;

            if (rates.ActiveCooksCount <= 0)
            {
                SetRateBadge(foodRateLabel, rates.FoodNetMinPerDay, "0.0");
                return;
            }

            foodRateLabel.RemoveFromClassList("rate-pos");
            foodRateLabel.RemoveFromClassList("rate-neg");
            foodRateLabel.RemoveFromClassList("rate-warn");

            string minStr = FormatSignedRate(rates.FoodNetMinPerDay, "0.0", string.Empty);
            string maxStr = FormatSignedRate(rates.FoodNetMaxPerDay, "0.0", string.Empty);
            SetLabelTextIfChanged(foodRateLabel, $"{minStr}..{maxStr}/d");

            if (rates.FoodNetMinPerDay >= -0.05f)
                foodRateLabel.AddToClassList("rate-pos");
            else if (rates.FoodNetMaxPerDay > 0.05f)
                foodRateLabel.AddToClassList("rate-warn");
            else
                foodRateLabel.AddToClassList("rate-neg");
        }

        private static void SetRateBadge(Label label, float netPerDay, string format, string unit = "")
        {
            if (label == null) return;
            label.RemoveFromClassList("rate-pos");
            label.RemoveFromClassList("rate-neg");
            label.RemoveFromClassList("rate-warn");

            if (netPerDay > 0.05f)
            {
                SetLabelTextIfChanged(label, $"+{netPerDay.ToString(format)}{unit}/d");
                label.AddToClassList("rate-pos");
            }
            else if (netPerDay < -0.05f)
            {
                SetLabelTextIfChanged(label, $"{netPerDay.ToString(format)}{unit}/d");
                label.AddToClassList("rate-neg");
            }
            else
            {
                SetLabelTextIfChanged(label, $"0{unit}/d");
            }
        }

        private enum TopBarResourceKind
        {
            Food,
            Materials,
            People,
            Morale,
            Integrity
        }

        private void BindTopBarTooltips()
        {
            RegisterTopBarChipTooltip(foodChip, TopBarResourceKind.Food);
            RegisterTopBarChipTooltip(materialChip, TopBarResourceKind.Materials);
            RegisterTopBarChipTooltip(peopleChip, TopBarResourceKind.People);
            RegisterTopBarChipTooltip(moraleChip, TopBarResourceKind.Morale);
            RegisterTopBarChipTooltip(integrityChip, TopBarResourceKind.Integrity);
            RegisterThreatChipTooltip(threatChip);
        }

        private void RegisterThreatChipTooltip(VisualElement chip)
        {
            if (chip == null) return;
            chip.RegisterCallback<PointerEnterEvent>(evt =>
            {
                evt.StopPropagation();
                ShowThreatTooltip(evt);
            });
            chip.RegisterCallback<PointerMoveEvent>(evt =>
            {
                evt.StopPropagation();
                MoveTooltip(evt);
            });
            chip.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
        }

        private void ShowThreatTooltip(PointerEnterEvent evt)
        {
            if (gameTooltip == null || controller == null || controller.State == null || controller.State.Config == null)
                return;

            if (suppressTooltipsUntilPointerMove || suppressTooltipsFrames > 0 || IsExpeditionCinematicActive || IsAnyModalOpen())
            {
                HideTooltip();
                return;
            }

            GameState state = controller.State;
            GameConfig config = state.Config;
            int interval = Mathf.Max(1, config.difficultyTierTurns);
            int maxTier = Mathf.Max(0, config.difficultyMaxTier);
            int tier = DifficultySystem.GetTier(state);

            string nextText;
            if (tier >= maxTier)
            {
                nextText = Localization.T("ui.tooltip.threat_max");
            }
            else
            {
                int nextThresholdTurn = (tier + 1) * interval + 1;
                int daysToNext = Mathf.Max(0, nextThresholdTurn - state.Turn);
                nextText = Localization.T("ui.tooltip.threat_next", daysToNext);
            }

            isInteriorTooltipActive = false;
            SetTooltipStatRowsVisible(true);

            if (tooltipIcon != null) tooltipIcon.text = string.Empty;
            if (tooltipTitle != null) tooltipTitle.text = Localization.T("ui.threat").ToUpperInvariant();
            if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.difficulty");
            if (tooltipDesc != null) tooltipDesc.text = Localization.T("ui.tooltip.threat_desc", interval);
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_current");
            if (tooltipEffect != null) tooltipEffect.text = Localization.T("ui.tooltip.threat_current", DifficultySystem.GetTierName(tier), state.Turn);
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_next");
            if (tooltipCrew != null) tooltipCrew.text = nextText;
            SetTooltipHint(Localization.T("ui.tooltip.threat_hint"), false);

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void RegisterTopBarChipTooltip(VisualElement chip, TopBarResourceKind kind)
        {
            if (chip == null) return;
            chip.RegisterCallback<PointerEnterEvent>(evt => ShowTopBarTooltip(evt, kind));
            chip.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
            chip.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
        }

        private void ShowTopBarTooltip(PointerEnterEvent evt, TopBarResourceKind kind)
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
            GameState state = controller.State;
            DailyResourceRates rates = ResourceRateCalculator.Calculate(state);

            if (tooltipIcon != null) tooltipIcon.text = string.Empty;
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_current");
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_daily_balance");

            string title = string.Empty;
            string tag = Localization.T("ui.tooltip.tag.resource");
            string desc = string.Empty;
            string currentText = string.Empty;
            string statusText = Localization.T("ui.tooltip.status_normal");
            string hint = string.Empty;

            switch (kind)
            {
                case TopBarResourceKind.Food:
                    title = Localization.T("ui.food").ToUpperInvariant();
                    desc = $"{Localization.T("ui.tooltip.food_desc")}\n{Localization.T("ui.tooltip.food_breakdown", rates.FoodConsumptionPerDay.ToString("0.0"), rates.ActiveCooksCount, rates.FoodMinProdPerDay.ToString("0.0"), rates.LivingCrewCount, rates.FoodMaxProdPerDay.ToString("0.0"))}";
                    currentText = $"{state.Food} / {state.MaxFood} ({GetResourceStatusText(state.Food, state.MaxFood, 3)})";
                    statusText = rates.ActiveCooksCount > 0
                        ? $"{FormatSignedRate(rates.FoodNetMinPerDay, "0.0", string.Empty)} .. {FormatSignedRate(rates.FoodNetMaxPerDay, "0.0", "/d")}"
                        : FormatSignedRate(rates.FoodNetMinPerDay, "0.0", "/d");
                    hint = Localization.T("ui.tooltip.food_hint");
                    break;

                case TopBarResourceKind.Materials:
                    if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_status");
                    title = Localization.T("ui.material").ToUpperInvariant();
                    string matBreakdown = rates.BrokenRoomsCount > 0
                        ? Localization.T("ui.tooltip.materials_breakdown_broken", rates.BrokenRoomsCount, rates.PendingRepairMaterialCost)
                        : Localization.T("ui.tooltip.materials_breakdown_ok");
                    desc = $"{Localization.T("ui.tooltip.materials_desc")}\n{matBreakdown}";
                    currentText = $"{state.Materials} / {state.MaxMaterials} ({GetResourceStatusText(state.Materials, state.MaxMaterials, 10)})";
                    statusText = rates.PendingRepairMaterialCost > 0
                        ? Localization.T("ui.tooltip.materials_pending_repair", rates.PendingRepairMaterialCost)
                        : Localization.T("ui.tooltip.materials_no_pending");
                    hint = Localization.T("ui.tooltip.materials_hint");
                    break;

                case TopBarResourceKind.People:
                    if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_status");
                    title = Localization.T("ui.people").ToUpperInvariant();
                    tag = Localization.T("ui.tooltip.tag.ship_stat");
                    desc = Localization.T("ui.tooltip.people_desc");
                    RoomState bedsRoom = state.GetFirstBuiltRoom(RoomType.Beds);
                    if (bedsRoom != null && state.Config != null)
                    {
                        string bedLine = bedsRoom.Capacity >= state.Config.maxCrew
                            ? Localization.T("ui.tooltip.people_beds_max", bedsRoom.Capacity)
                            : Localization.T("ui.tooltip.people_beds_upgrade", bedsRoom.Capacity, state.Config.bedsUpgradeCost);
                        desc = $"{desc}\n{bedLine}";
                    }
                    currentText = $"{state.LivingCrewCount} / {state.CrewCapacity}";
                    statusText = state.LivingCrewCount >= state.CrewCapacity
                        ? Localization.T("ui.tooltip.status_full_cap")
                        : Localization.T("ui.tooltip.status_normal");
                    hint = Localization.T("ui.tooltip.people_hint");
                    break;

                case TopBarResourceKind.Morale:
                    title = Localization.T("ui.morale").ToUpperInvariant();
                    tag = Localization.T("ui.tooltip.tag.ship_stat");
                    var moraleLines = new System.Text.StringBuilder();
                    moraleLines.AppendLine(Localization.T("ui.tooltip.morale_desc"));
                    moraleLines.AppendLine(Localization.T("ui.tooltip.morale_base_line", rates.MoraleBaseDecayPerDay.ToString("0.0")));
                    if (rates.LowNeedsCrewCount > 0)
                        moraleLines.AppendLine(Localization.T("ui.tooltip.morale_needs_line", rates.LowNeedsCrewCount, rates.MoraleLowNeedsPenaltyPerDay.ToString("0.0")));
                    moraleLines.AppendLine(rates.HasActiveRecreation || rates.RecreationWorkersCount > 0
                        ? Localization.T("ui.tooltip.morale_rec_line", rates.RecreationWorkersCount, rates.MoraleRecreationGainPerDay.ToString("0.0"))
                        : Localization.T("ui.tooltip.morale_rec_off_line"));
                    if (rates.MoraleFriendsBonusPerDay > 0.01f)
                        moraleLines.AppendLine(Localization.T("ui.tooltip.morale_friends_line", rates.MoraleFriendsBonusPerDay.ToString("0.0")));
                    if (rates.OptimistCount > 0)
                        moraleLines.AppendLine(Localization.T("ui.tooltip.morale_opt_line", rates.OptimistCount, (rates.OptimistCount * state.Config.optimistMoraleBonus / Mathf.Max(1, rates.LivingCrewCount)).ToString("0.0")));
                    if (rates.PessimistCount > 0)
                        moraleLines.AppendLine(Localization.T("ui.tooltip.morale_pes_line", rates.PessimistCount, (rates.PessimistCount * state.Config.pessimistMoralePenalty / Mathf.Max(1, rates.LivingCrewCount)).ToString("0.0")));
                    desc = moraleLines.ToString().TrimEnd();
                    currentText = $"{state.AverageMorale:0}%";
                    statusText = FormatSignedRate(rates.MoraleNetPerDay, "0.0", "/d");
                    hint = Localization.T("ui.tooltip.morale_hint");
                    break;

                case TopBarResourceKind.Integrity:
                    title = Localization.T("ui.integrity").ToUpperInvariant();
                    tag = Localization.T("ui.tooltip.tag.ship_stat");
                    string pilotNote = rates.HasActivePilot ? Localization.T("ui.tooltip.pilot_on") : Localization.T("ui.tooltip.pilot_off");
                    desc = $"{Localization.T("ui.tooltip.integrity_desc")}\n{Localization.T("ui.tooltip.integrity_breakdown", rates.HullBaseAndPressureWearPerDay.ToString("0.0"), pilotNote, rates.HullBreakdownDrainPerDay.ToString("0.0"), rates.HullWorkshopRepairPerDay.ToString("0.0"))}";
                    currentText = $"{state.Integrity:0}%";
                    statusText = FormatSignedRate(rates.HullNetPerDay, "0.0", "%/d");
                    hint = Localization.T("ui.tooltip.integrity_hint");
                    break;
            }

            if (tooltipTitle != null) tooltipTitle.text = title;
            if (tooltipTag != null) tooltipTag.text = tag;
            if (tooltipDesc != null) tooltipDesc.text = desc;
            if (tooltipEffect != null) tooltipEffect.text = currentText;
            if (tooltipCrew != null) tooltipCrew.text = statusText;
            SetTooltipHint(hint, false);

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private static string FormatSignedRate(float val, string format, string suffix)
        {
            if (val > 0.05f) return $"+{val.ToString(format)}{suffix}";
            if (val < -0.05f) return $"{val.ToString(format)}{suffix}";
            return $"0{suffix}";
        }

        private static string GetResourceStatusText(int current, int max, int warnBelow)
        {
            ResourceCapState capState = GetCapState(current, max);
            if (capState == ResourceCapState.Full)
                return Localization.T("ui.tooltip.status_full_cap");
            if (capState == ResourceCapState.NearCap)
                return Localization.T("ui.tooltip.status_near_cap");
            if (current <= 0)
                return Localization.T("ui.tooltip.status_danger");
            if (current < warnBelow)
                return Localization.T("ui.tooltip.status_warn");
            return Localization.T("ui.tooltip.status_normal");
        }

        #endregion
    }
}
