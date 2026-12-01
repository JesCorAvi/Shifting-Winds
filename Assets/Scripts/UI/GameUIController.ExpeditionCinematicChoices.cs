using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private enum OutcomePillTone
        {
            Positive,
            Negative,
            Warning
        }

        private void BuildCinematicEventOptions(EventDefinition evt, GameState state)
        {
            if (expeditionOptionsContainer == null)
                return;

            expeditionOptionsContainer.Clear();
            expeditionOptionsContainer.RemoveFromClassList("is-grid-2col");

            if (evt == null || evt.options == null || state == null)
                return;

            int optionCount = 0;
            for (int i = 0; i < evt.options.Count; i++)
            {
                if (evt.options[i] != null)
                    optionCount++;
            }

            bool useTwoColGrid = optionCount >= 3;
            expeditionOptionsContainer.EnableInClassList("is-grid-2col", useTwoColGrid);

            IReadOnlyList<CrewMember> candidates = evt.category == EventCategory.Loot && cinematicParty.Count > 0
                ? cinematicParty
                : null;

            for (int i = 0; i < evt.options.Count; i++)
            {
                EventOption option = evt.options[i];
                if (option == null)
                    continue;

                int optionIndex = i;
                CrewMember involved = EventSystem.FindInvolvedCrew(state, option, candidates);
                bool trainingBlocked = TutorialSystem.IsLearningProtectionActive(state) && HasLethalOutcome(option);
                bool canChoose = EventSystem.CanChooseOption(state, option, candidates) && !trainingBlocked;

                VisualElement row = new VisualElement();
                row.AddToClassList("expedition-option");
                if (useTwoColGrid)
                    row.AddToClassList("is-grid-item");
                if (!canChoose)
                    row.AddToClassList("is-disabled");

                Label label = new Label(option.GetLabel());
                label.AddToClassList("expedition-option-label");
                label.pickingMode = PickingMode.Ignore;

                Label hint = new Label(BuildCinematicOptionSubHint(evt.category, option, canChoose));
                hint.AddToClassList("expedition-option-hint");
                hint.pickingMode = PickingMode.Ignore;

                row.Add(label);

                bool hasHint = !string.IsNullOrEmpty(hint.text);
                bool hasBadge = !canChoose || (option.requiredTrait != TraitId.None && involved != null);
                if (hasHint || hasBadge)
                {
                    VisualElement metaRow = new VisualElement();
                    metaRow.AddToClassList("expedition-option-meta-row");
                    metaRow.pickingMode = PickingMode.Ignore;

                    if (hasHint)
                        metaRow.Add(hint);

                    if (!canChoose)
                    {
                        metaRow.Add(BuildOptionRequirementBadge(
                            GameIconGenerator.LockIcon,
                            BuildMissingRequirementText(state, option, involved, trainingBlocked),
                            isLocked: true));
                    }
                    else if (option.requiredTrait != TraitId.None && involved != null)
                    {
                        metaRow.Add(BuildOptionRequirementBadge(
                            GameIconGenerator.CheckIcon,
                            Localization.T("ui.exp_cinematic.trait_unlocked", Localization.TraitName(option.requiredTrait), involved.FirstName),
                            isLocked: false));
                    }

                    row.Add(metaRow);
                }

                Button hit = new Button(() => OnChooseCinematicOption(optionIndex));
                hit.AddToClassList("expedition-option-hit");
                hit.focusable = false;
                hit.SetEnabled(canChoose);

                EventOption capturedOption = option;
                row.RegisterCallback<PointerEnterEvent>(_ => HighlightQualifiedCrewForOption(capturedOption, cinematicParty));
                row.RegisterCallback<PointerLeaveEvent>(_ => HighlightQualifiedCrewForOption(null, cinematicParty));

                row.Add(hit);
                expeditionOptionsContainer.Add(row);
            }
        }

        private string BuildCinematicOptionSubHint(EventCategory category, EventOption option, bool canChoose)
        {
            List<string> tags = new List<string>();
            if (HasLethalOutcome(option))
                tags.Add(Localization.T("ui.event.risk.death"));
            if (option.requiredFood > 0)
                tags.Add(Localization.T("event.effect.cost_food", option.requiredFood));
            if (option.requiredMaterials > 0)
                tags.Add(Localization.T("event.effect.cost_materials", option.requiredMaterials));
            if (canChoose && option.requiredStat != CrewStatType.None)
            {
                string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                tags.Add(Localization.T("event.effect.stat_check", statName, option.minStatValue));
            }
            if (option.hasSuccessChance)
                tags.Add(Localization.T("event.effect.chance", Mathf.RoundToInt(option.successChancePercent)));

            if (tags.Count > 0)
                return string.Join(" · ", tags);

            if (!canChoose || option.requiredTrait != TraitId.None)
                return string.Empty;

            return category == EventCategory.Loot
                ? Localization.T("ui.event.plain")
                : string.Empty;
        }

        private static VisualElement BuildOptionRequirementBadge(Sprite iconSprite, string text, bool isLocked)
        {
            VisualElement badge = new VisualElement();
            badge.AddToClassList("expedition-option-badge");
            badge.AddToClassList(isLocked ? "is-locked" : "is-trait-ready");
            badge.pickingMode = PickingMode.Ignore;

            if (iconSprite != null)
            {
                Image icon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = iconSprite };
                icon.AddToClassList("expedition-option-badge-icon");
                icon.pickingMode = PickingMode.Ignore;
                badge.Add(icon);
            }

            Label lbl = new Label(text);
            lbl.AddToClassList("expedition-option-badge-text");
            lbl.pickingMode = PickingMode.Ignore;
            badge.Add(lbl);
            return badge;
        }

        private static string BuildMissingRequirementText(GameState state, EventOption option, CrewMember involved, bool trainingBlocked = false)
        {
            if (option == null)
                return Localization.T("ui.event.blocked");

            if (trainingBlocked)
                return Localization.T("ui.event.training_safe");

            if (option.requiredTrait != TraitId.None && involved == null)
                return Localization.T("ui.exp_cinematic.req_trait", Localization.TraitName(option.requiredTrait));

            if (option.requiredStat != CrewStatType.None && involved == null)
            {
                string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                return Localization.T("ui.exp_cinematic.req_stat", statName, option.minStatValue);
            }

            if (option.requiredFood > 0 && state != null && state.Food < option.requiredFood)
                return Localization.T("ui.exp_cinematic.req_food", option.requiredFood);

            if (option.requiredMaterials > 0 && state != null && state.Materials < option.requiredMaterials)
                return Localization.T("ui.exp_cinematic.req_materials", option.requiredMaterials);

            if (option.requiresFreeBed)
                return Localization.T("ui.event.no_bed");

            return Localization.T("ui.event.blocked");
        }

        private void PopulateOutcomePills(
            EventSystem.EventResolution resolution,
            bool isDanger,
            int spentFoodOption,
            int spentMatsOption)
        {
            if (expeditionOutcomePills == null || expeditionOutcomeEffectsBox == null)
                return;

            expeditionOutcomePills.Clear();
            EventOutcome outcome = resolution != null ? resolution.Outcome : null;
            CrewMember involved = resolution != null ? resolution.Involved : null;

            if (spentFoodOption > 0)
            {
                AddOutcomePill(
                    GameIconGenerator.FoodBadgeIcon,
                    Localization.T("event.effect.cost_food", spentFoodOption),
                    OutcomePillTone.Warning);
            }

            if (spentMatsOption > 0)
            {
                AddOutcomePill(
                    GameIconGenerator.MaterialIcon,
                    Localization.T("event.effect.cost_materials", spentMatsOption),
                    OutcomePillTone.Warning);
            }

            if (outcome != null)
            {
                if (outcome.food != 0)
                {
                    AddOutcomePill(
                        GameIconGenerator.FoodBadgeIcon,
                        Localization.T("event.effect.food", SignedDelta(outcome.food)),
                        outcome.food > 0 ? OutcomePillTone.Positive : OutcomePillTone.Negative);
                }

                if (outcome.materials != 0)
                {
                    AddOutcomePill(
                        GameIconGenerator.MaterialIcon,
                        Localization.T("event.effect.materials", SignedDelta(outcome.materials)),
                        outcome.materials > 0 ? OutcomePillTone.Positive : OutcomePillTone.Negative);
                }

                if (Mathf.Abs(outcome.integrity) >= 0.1f)
                {
                    AddOutcomePill(
                        GameIconGenerator.RepairingRoom,
                        Localization.T("event.effect.integrity", SignedDelta(outcome.integrity)),
                        outcome.integrity > 0 ? OutcomePillTone.Positive : OutcomePillTone.Negative);
                }

                AddCrewStatOutcomePill(outcome.groupHealth, null, "event.stat.health", true, false, GameIconGenerator.HeartIcon);
                AddCrewStatOutcomePill(outcome.partyHealth, null, "event.stat.health", false, true, GameIconGenerator.HeartIcon);
                AddCrewStatOutcomePill(outcome.involvedHealth, involved, "event.stat.health", false, false, GameIconGenerator.HeartIcon);

                AddCrewStatOutcomePill(outcome.groupMorale, null, "event.stat.morale", true, false, GameIconGenerator.MoraleIcon);
                AddCrewStatOutcomePill(outcome.partyMorale, null, "event.stat.morale", false, true, GameIconGenerator.MoraleIcon);
                AddCrewStatOutcomePill(outcome.involvedMorale, involved, "event.stat.morale", false, false, GameIconGenerator.MoraleIcon);

                AddCrewStatOutcomePill(outcome.groupTrauma, null, "event.stat.trauma", true, false, GameIconGenerator.TraumaHigh, invertColor: true);
                AddCrewStatOutcomePill(outcome.partyTrauma, null, "event.stat.trauma", false, true, GameIconGenerator.TraumaHigh, invertColor: true);
                AddCrewStatOutcomePill(outcome.involvedTrauma, involved, "event.stat.trauma", false, false, GameIconGenerator.TraumaHigh, invertColor: true);

                AddCrewStatOutcomePill(outcome.groupFaith, null, "event.stat.faith", true, false, GameIconGenerator.FaithLow);
                AddCrewStatOutcomePill(outcome.partyFaith, null, "event.stat.faith", false, true, GameIconGenerator.FaithLow);
                AddCrewStatOutcomePill(outcome.involvedFaith, involved, "event.stat.faith", false, false, GameIconGenerator.FaithLow);

                AddCrewStatOutcomePill(outcome.groupEnergy, null, "event.stat.energy", true, false, GameIconGenerator.SleepIcon);
                AddCrewStatOutcomePill(outcome.partyEnergy, null, "event.stat.energy", false, true, GameIconGenerator.SleepIcon);
                AddCrewStatOutcomePill(outcome.involvedEnergy, involved, "event.stat.energy", false, false, GameIconGenerator.SleepIcon);

                if (outcome.partyStrength != 0)
                    AddCrewStatOutcomePill(outcome.partyStrength, null, "event.stat.strength", false, true, GameIconGenerator.FriendSynergy);
                if (outcome.involvedStrength != 0 && involved != null)
                    AddCrewStatOutcomePill(outcome.involvedStrength, involved, "event.stat.strength", false, false, GameIconGenerator.FriendSynergy);

                if (outcome.killInvolved && involved != null)
                {
                    AddOutcomePill(
                        GameIconGenerator.FallenIcon,
                        Localization.T("event.effect.crew_killed", involved.FirstName),
                        OutcomePillTone.Negative);
                }
                else if (outcome.killRandomCrew)
                {
                    AddOutcomePill(
                        GameIconGenerator.FallenIcon,
                        Localization.T("event.effect.random_killed"),
                        OutcomePillTone.Negative);
                }

                if (involved != null && outcome.grantTraitToInvolved && outcome.traitToGrant != TraitId.None)
                {
                    AddOutcomePill(
                        GameIconGenerator.FriendSynergy,
                        Localization.T("event.effect.trait_granted", involved.FirstName, Localization.TraitName(outcome.traitToGrant)),
                        OutcomePillTone.Positive);
                }

                if (involved != null && outcome.removeTraitFromInvolved && outcome.traitToRemove != TraitId.None)
                {
                    AddOutcomePill(
                        GameIconGenerator.CheckIcon,
                        Localization.T("event.effect.trait_removed", involved.FirstName, Localization.TraitName(outcome.traitToRemove)),
                        OutcomePillTone.Warning);
                }

                if (outcome.replenishCurrentNodeLoot)
                {
                    AddOutcomePill(
                        GameIconGenerator.CheckIcon,
                        Localization.T("event.effect.node_replenish", "Node loot +1"),
                        OutcomePillTone.Positive);
                }

                if (outcome.forceWindShift)
                {
                    AddOutcomePill(
                        GameIconGenerator.WindPredictionArrow,
                        Localization.T("event.effect.wind_shift"),
                        OutcomePillTone.Warning);
                }

                if (outcome.travelTurnsDelta != 0)
                {
                    AddOutcomePill(
                        GameIconGenerator.WindPredictionArrow,
                        Localization.T("event.effect.travel_turns", SignedDelta(outcome.travelTurnsDelta)),
                        outcome.travelTurnsDelta < 0 ? OutcomePillTone.Positive : OutcomePillTone.Warning);
                }

                if (outcome.recruit)
                {
                    AddOutcomePill(
                        GameIconGenerator.FriendSynergy,
                        Localization.T("event.effect.recruit"),
                        OutcomePillTone.Positive);
                }

                if (outcome.damageRandomRoom)
                {
                    AddOutcomePill(
                        GameIconGenerator.WarningIcon,
                        Localization.T("event.effect.room_damaged", Localization.T("ui.event.random_room")),
                        OutcomePillTone.Negative);
                }
                else if (outcome.targetRoomDamage)
                {
                    AddOutcomePill(
                        GameIconGenerator.WarningIcon,
                        Localization.T("event.effect.room_damaged", Localization.RoomName(outcome.roomToDamage)),
                        OutcomePillTone.Negative);
                }
            }

            if (controller.HasLootResult && !isDanger)
            {
                if (controller.LootWasLost)
                {
                    AddOutcomePill(
                        GameIconGenerator.WarningIcon,
                        Localization.T("loot.result_lost"),
                        OutcomePillTone.Negative);
                }
                else
                {
                    if (controller.LootFoodGained > 0)
                    {
                        AddOutcomePill(
                            GameIconGenerator.FoodBadgeIcon,
                            Localization.T("ui.exp_cinematic.pill_loot_food", controller.LootFoodGained),
                            OutcomePillTone.Positive);
                    }
                    if (controller.LootMaterialsGained > 0)
                    {
                        AddOutcomePill(
                            GameIconGenerator.MaterialIcon,
                            Localization.T("ui.exp_cinematic.pill_loot_mats", controller.LootMaterialsGained),
                            OutcomePillTone.Positive);
                    }
                }
            }

            if (expeditionOutcomePills.childCount > 0)
                Show(expeditionOutcomeEffectsBox);
            else
                Hide(expeditionOutcomeEffectsBox);
        }

        private void AddCrewStatOutcomePill(
            float value,
            CrewMember involved,
            string statKey,
            bool isGroup,
            bool isParty,
            Sprite icon,
            bool invertColor = false)
        {
            if (Mathf.Abs(value) < 0.01f)
                return;

            string text;
            if (isGroup)
                text = Localization.T("event.effect.group", Localization.T(statKey), SignedDelta(value));
            else if (isParty)
                text = Localization.T("event.effect.party", Localization.T(statKey), SignedDelta(value));
            else if (involved != null)
                text = Localization.T("event.effect.involved", involved.FirstName, Localization.T(statKey), SignedDelta(value));
            else
                return;

            bool positive = invertColor ? value < 0f : value > 0f;
            AddOutcomePill(icon, text, positive ? OutcomePillTone.Positive : (invertColor && value > 0f ? OutcomePillTone.Warning : OutcomePillTone.Negative));
        }

        private void AddOutcomePill(Sprite iconSprite, string text, OutcomePillTone tone)
        {
            if (expeditionOutcomePills == null || string.IsNullOrEmpty(text))
                return;

            VisualElement pill = new VisualElement();
            pill.AddToClassList("expedition-outcome-pill");
            switch (tone)
            {
                case OutcomePillTone.Positive:
                    pill.AddToClassList("is-positive");
                    break;
                case OutcomePillTone.Negative:
                    pill.AddToClassList("is-negative");
                    break;
                default:
                    pill.AddToClassList("is-warning");
                    break;
            }
            pill.pickingMode = PickingMode.Ignore;

            if (iconSprite != null)
            {
                Image icon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = iconSprite };
                icon.AddToClassList("expedition-outcome-pill-icon");
                icon.pickingMode = PickingMode.Ignore;
                pill.Add(icon);
            }

            Label lbl = new Label(text);
            lbl.AddToClassList("expedition-outcome-pill-text");
            lbl.pickingMode = PickingMode.Ignore;
            pill.Add(lbl);
            expeditionOutcomePills.Add(pill);
        }

        private static string SignedDelta(float value)
        {
            return value.ToString("+0.#;-0.#;0");
        }
    }
}
