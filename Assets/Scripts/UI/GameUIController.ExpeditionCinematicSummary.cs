using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private void ShowSummaryVignette()
        {
            cinematicPhase = ExpeditionCinematicPhase.VignetteSummary;
            SetDangerTint(false);
            Hide(expeditionChroniclePanel);
            Hide(expeditionPortraitsColumn);
            if (expeditionStageActors != null)
                expeditionStageActors.style.display = DisplayStyle.None;
            Show(expeditionSummaryBackdrop);

            GameState state = controller.State;
            int endFood = state != null ? state.Food : expStartFood + expReportedLootFood;
            int endMats = state != null ? state.Materials : expStartMaterials + expReportedLootMats;

            LootSystem.ExpeditionResourceDelta foodDelta = LootSystem.ReconcileExpeditionResourceDelta(
                expStartFood,
                endFood,
                expGrossFoodGained,
                expGrossFoodSpent);
            LootSystem.ExpeditionResourceDelta matsDelta = LootSystem.ReconcileExpeditionResourceDelta(
                expStartMaterials,
                endMats,
                expGrossMatsGained,
                expGrossMatsSpent);

            summaryTargetFood = foodDelta.Net;
            summaryTargetMats = matsDelta.Net;
            summaryCounterTimer = 0f;

            if (expeditionSummaryTitle != null)
                expeditionSummaryTitle.text = Localization.T("ui.exp_cinematic.summary_title");
            if (expeditionSummarySubtitle != null)
            {
                string place = cinematicNode != null ? Localization.MapNodeName(cinematicNode) : string.Empty;
                expeditionSummarySubtitle.text = place;
            }
            if (expeditionSummaryLootHeading != null)
                expeditionSummaryLootHeading.text = Localization.T("ui.exp_cinematic.summary_loot_heading");
            if (expeditionSummaryFoodLbl != null)
                expeditionSummaryFoodLbl.text = Localization.T("ui.food");
            if (expeditionSummaryMatsLbl != null)
                expeditionSummaryMatsLbl.text = Localization.T("ui.material");
            if (expeditionSummaryPartyHeading != null)
                expeditionSummaryPartyHeading.text = Localization.T("ui.exp_cinematic.summary_party_heading");
            if (expeditionReturnBtn != null)
                expeditionReturnBtn.text = Localization.T("ui.exp_cinematic.return_btn");

            ApplySummaryCounterStyle(expeditionSummaryFoodNum, summaryTargetFood, 0);
            ApplySummaryCounterStyle(expeditionSummaryMatsNum, summaryTargetMats, 0);
            ApplySummaryBreakdownLabel(expeditionSummaryFoodBreakdown, foodDelta);
            ApplySummaryBreakdownLabel(expeditionSummaryMatsBreakdown, matsDelta);

            List<string> extras = new List<string>();
            if (expLootWasLost)
                extras.Add(Localization.T("loot.result_lost"));

            bool hasLookout = state != null
                && state.GetFirstBuiltRoom(RoomType.CrowNest) != null
                && state.GetFirstBuiltRoom(RoomType.CrowNest).Workers.Count > 0;
            if (hasLookout && !expLootWasLost && (summaryTargetFood > 0 || summaryTargetMats > 0))
                extras.Add(Localization.T("ui.exp_cinematic.lookout_bonus_note"));

            if (state != null)
            {
                float integrityDelta = state.Integrity - expStartIntegrity;
                if (Mathf.Abs(integrityDelta) >= 0.5f)
                    extras.Add(Localization.T("event.effect.integrity", integrityDelta.ToString("+0;-0;0")));

                int recruits = state.LivingCrewCount - expStartLivingCrew;
                if (recruits > 0)
                    extras.Add(Localization.T("event.effect.recruit"));
            }
            if (expReplenishedNode)
                extras.Add(Localization.T("ui.exp_cinematic.node_replenished"));

            if (expeditionSummaryExtras != null)
            {
                expeditionSummaryExtras.text = string.Join("  ·  ", extras);
                expeditionSummaryExtras.style.display = extras.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            PopulateSummaryPartyCards();
        }

        private static void ApplySummaryCounterStyle(Label numLabel, int finalTarget, int currentDisplay)
        {
            if (numLabel == null)
                return;

            numLabel.text = currentDisplay > 0 ? $"+{currentDisplay}" : currentDisplay.ToString();
            numLabel.EnableInClassList("is-negative", finalTarget < 0);
            numLabel.EnableInClassList("is-zero", finalTarget == 0);
        }

        private static void ApplySummaryBreakdownLabel(Label breakdownLbl, LootSystem.ExpeditionResourceDelta delta)
        {
            if (breakdownLbl == null)
                return;

            if (delta.Gained > 0 && delta.Spent > 0)
            {
                breakdownLbl.text = Localization.T(
                    "ui.exp_cinematic.net_breakdown",
                    $"+{delta.Gained}",
                    $"-{delta.Spent}",
                    SignedDelta(delta.Net));
                breakdownLbl.RemoveFromClassList("hidden");
            }
            else if (delta.WasCapped)
            {
                breakdownLbl.text = Localization.T("ui.exp_cinematic.net_capped", SignedDelta(delta.Net));
                breakdownLbl.RemoveFromClassList("hidden");
            }
            else
            {
                breakdownLbl.AddToClassList("hidden");
                breakdownLbl.text = string.Empty;
            }
        }

        private void PopulateSummaryPartyCards()
        {
            if (expeditionSummaryPartyRow == null)
                return;

            expeditionSummaryPartyRow.Clear();
            for (int i = 0; i < initialPartySnapshots.Count; i++)
            {
                CrewMetricSnapshot start = initialPartySnapshots[i];
                CrewMember c = start.Crew;
                if (c == null)
                    continue;

                VisualElement card = new VisualElement();
                card.AddToClassList("expedition-summary-crew-card");
                if (!c.IsAlive)
                    card.AddToClassList("is-fallen");

                VisualElement portraitWrap = new VisualElement();
                portraitWrap.AddToClassList("expedition-summary-crew-portrait-wrap");

                Image portrait = new Image();
                portrait.AddToClassList("expedition-summary-crew-portrait");
                portrait.scaleMode = ScaleMode.ScaleToFit;
                portrait.sprite = c.PortraitSprite;
                portraitWrap.Add(portrait);

                if (!c.IsAlive && GameIconGenerator.FallenIcon != null)
                {
                    Image fallenIcon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = GameIconGenerator.FallenIcon };
                    fallenIcon.AddToClassList("expedition-summary-crew-fallen-icon");
                    fallenIcon.pickingMode = PickingMode.Ignore;
                    portraitWrap.Add(fallenIcon);
                }

                VisualElement infoCol = new VisualElement();
                infoCol.AddToClassList("expedition-summary-crew-info");

                Label nameLbl = new Label(c.FullName);
                nameLbl.AddToClassList("expedition-summary-crew-name");

                string deltaSummary = BuildCrewNetSummaryText(start, c);
                Label deltaLbl = new Label(deltaSummary);
                deltaLbl.AddToClassList("expedition-summary-crew-delta");
                if (!c.IsAlive || c.Health < start.Health - 0.5f || c.Health < c.MaxHealth * 0.65f)
                    deltaLbl.AddToClassList("is-negative");
                else if (c.Trauma > start.Trauma + 0.5f || c.Trauma >= 35f)
                    deltaLbl.AddToClassList("is-warning");

                infoCol.Add(nameLbl);
                infoCol.Add(deltaLbl);
                card.Add(portraitWrap);
                card.Add(infoCol);
                expeditionSummaryPartyRow.Add(card);
            }
        }

        private static string BuildCrewNetSummaryText(CrewMetricSnapshot start, CrewMember current)
        {
            if (current == null || !current.IsAlive)
                return Localization.T("ui.exp_cinematic.fallen_long");

            List<string> changes = new List<string>();
            float hp = current.Health - start.Health;
            float morale = current.Morale - start.Morale;
            float faith = current.Faith - start.Faith;
            float trauma = current.Trauma - start.Trauma;
            int str = current.Strength - start.Strength;

            if (Mathf.Abs(hp) >= 0.5f) changes.Add($"{hp:+0;-0} {Localization.T("ui.carnet.health")}");
            if (Mathf.Abs(morale) >= 0.5f) changes.Add($"{morale:+0;-0} {Localization.T("ui.carnet.morale")}");
            if (Mathf.Abs(faith) >= 0.5f) changes.Add($"{faith:+0;-0} {Localization.T("event.stat.faith")}");
            if (Mathf.Abs(trauma) >= 0.5f) changes.Add($"{trauma:+0;-0} {Localization.T("event.stat.trauma")}");
            if (str != 0) changes.Add($"{str:+0;-0} {Localization.T("event.stat.strength")}");

            if (changes.Count > 0)
                return string.Join(" · ", changes);

            return current.Health < current.MaxHealth * 0.85f
                ? Localization.T("ui.exp_cinematic.injured", Mathf.RoundToInt(current.Health))
                : Localization.T("ui.exp_cinematic.unscathed");
        }

        private void UpdateSummaryCounter(float dt)
        {
            if (cinematicPhase != ExpeditionCinematicPhase.VignetteSummary || summaryCounterTimer >= SummaryCounterDuration)
                return;

            summaryCounterTimer = Mathf.Min(SummaryCounterDuration, summaryCounterTimer + dt);
            float t = Mathf.SmoothStep(0f, 1f, summaryCounterTimer / SummaryCounterDuration);
            int curFood = Mathf.RoundToInt(Mathf.Lerp(0f, summaryTargetFood, t));
            int curMats = Mathf.RoundToInt(Mathf.Lerp(0f, summaryTargetMats, t));
            ApplySummaryCounterStyle(expeditionSummaryFoodNum, summaryTargetFood, curFood);
            ApplySummaryCounterStyle(expeditionSummaryMatsNum, summaryTargetMats, curMats);
        }
    }
}
