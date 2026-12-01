using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private VisualElement eventModal;
        private Label eventTitle;
        private Label eventCategory;
        private Label eventDescription;
        private Label eventHint;
        private VisualElement eventOptions;
        private VisualElement eventOutcome;
        private Label eventOutcomeHeading;
        private Label eventOutcomeText;
        private Label eventEffectsHeading;
        private Label eventOutcomeEffects;
        private Button eventContinue;

        private EventDefinition lastEventModalEvent;

        private void UpdateEventModal(GameState state)
        {
            if (controller.PendingEvent == null || IsRopeAscentActive() || IsExpeditionCinematicActive)
            {
                if (IsOpen(eventModal))
                    Hide(eventModal);
                lastEventModalEvent = null;
                return;
            }

            bool wasOpen = IsOpen(eventModal);
            if (!wasOpen)
            {
                HideBuild();
                HideCarnet();
                HideDebug();
                HideRelations();
                HideMap();
                HideLoot();
                HideHelp();
                Show(eventModal);
                AudioManager.PlayEventOpen();
            }

            EventDefinition evt = controller.PendingEvent;
            string pairA = controller.ActiveEventPairA != null ? controller.ActiveEventPairA.FirstName : "";
            string pairB = controller.ActiveEventPairB != null ? controller.ActiveEventPairB.FirstName : "";
            SetLabelTextIfChanged(eventTitle, evt.GetTitle(pairA, pairB));
            SetEventCategory(evt.category);
            SetLabelTextIfChanged(eventDescription, evt.GetDescription(pairA, pairB));

            EventSystem.EventResolution resolution = controller.LastEventResolution;
            bool resolved = resolution != null;

            if (eventHint != null)
                eventHint.style.display = resolved ? DisplayStyle.None : DisplayStyle.Flex;
            if (eventOptions != null)
                eventOptions.style.display = resolved ? DisplayStyle.None : DisplayStyle.Flex;

            if (!resolved)
            {
                if (IsOpen(eventOutcome))
                    Hide(eventOutcome);
                if (!wasOpen || lastEventModalEvent != evt)
                {
                    lastEventModalEvent = evt;
                    BuildEventOptions(evt, state);
                }
                return;
            }

            if (!IsOpen(eventOutcome))
                Show(eventOutcome);
            eventOutcomeText.text = resolution.Outcome.GetText(
                resolution.Involved != null ? resolution.Involved.FirstName : string.Empty);

            string effects = EventSystem.DescribeEffects(resolution.Outcome, resolution.Involved, controller.ActiveEventPairA, controller.ActiveEventPairB);

            if (controller.HasLootResult)
            {
                string loot = controller.LootWasLost
                    ? Localization.T("loot.result_lost")
                    : Localization.T("loot.result", controller.LootFoodGained, controller.LootMaterialsGained);

                effects = string.IsNullOrEmpty(effects) ? loot : effects + "  ·  " + loot;
            }

            eventOutcomeEffects.text = effects;
            if (eventEffectsHeading != null)
                eventEffectsHeading.style.display = string.IsNullOrEmpty(effects) ? DisplayStyle.None : DisplayStyle.Flex;
            if (eventOutcomeEffects != null)
                eventOutcomeEffects.style.display = string.IsNullOrEmpty(effects) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void BuildEventOptions(EventDefinition evt, GameState state)
        {
            if (eventOptions == null)
                return;

            eventOptions.Clear();
            if (evt.options == null)
                return;

            for (int i = 0; i < evt.options.Count; i++)
            {
                EventOption option = evt.options[i];
                if (option == null)
                    continue;

                int optionIndex = i;
                IReadOnlyList<CrewMember> candidates = controller.PendingEvent != null
                                                       && controller.PendingEvent.category == EventCategory.Loot
                                                       && controller.PendingLooters != null
                                                       && controller.PendingLooters.Count > 0
                    ? controller.PendingLooters
                    : null;
                CrewMember involved = EventSystem.FindInvolvedCrew(state, option, candidates);
                bool trainingBlocked = TutorialSystem.IsLearningProtectionActive(state) && HasLethalOutcome(option);
                bool canChoose = EventSystem.CanChooseOption(state, option, candidates) && !trainingBlocked;
                bool isPartyScoped = candidates != null;

                VisualElement row = new VisualElement();
                row.AddToClassList("event-option");
                if (!canChoose)
                    row.AddToClassList("is-disabled");

                Label label = new Label(option.GetLabel());
                label.AddToClassList("event-option-label");

                Label hint = new Label(BuildEventOptionHint(evt.category, option, involved, canChoose, isPartyScoped, trainingBlocked));
                hint.AddToClassList("event-option-hint");

                Button hit = new Button(() => controller.ChooseEventOption(optionIndex));
                hit.AddToClassList("event-option-hit");
                hit.focusable = false;
                hit.SetEnabled(canChoose);

                row.Add(label);
                row.Add(hint);
                row.Add(hit);
                eventOptions.Add(row);
            }
        }

        private string BuildEventOptionHint(
            EventCategory category,
            EventOption option,
            CrewMember involved,
            bool canChoose,
            bool isPartyScoped = false,
            bool trainingBlocked = false)
        {
            List<string> tags = new List<string>();

            if (option.requiredTrait != TraitId.None)
            {
                string traitName = Localization.TraitName(option.requiredTrait);
                if (involved != null)
                    tags.Add(Localization.T("ui.event.trait_ready", traitName, involved.FirstName));
                else if (option.requiresTraitPresent)
                    tags.Add(Localization.T("ui.event.requires_trait_blocked", traitName));
                else
                    tags.Add(Localization.T(isPartyScoped ? "ui.event.trait_missing_party" : "ui.event.trait_missing", traitName));
            }
            else
            {
                tags.Add(Localization.T("ui.event.plain"));
            }

            if (option.requiredFood > 0)
                tags.Add(Localization.T("event.effect.cost_food", option.requiredFood));

            if (option.requiredMaterials > 0)
                tags.Add(Localization.T("event.effect.cost_materials", option.requiredMaterials));

            if (option.requiredStat != CrewStatType.None)
            {
                string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                tags.Add(Localization.T("event.effect.stat_check", statName, option.minStatValue));
            }

            if (option.hasSuccessChance)
                tags.Add(Localization.T("event.effect.chance", Mathf.RoundToInt(option.successChancePercent)));

            if (HasLethalOutcome(option))
                tags.Insert(0, Localization.T("ui.event.risk.death"));

            string mainHint = string.Join(" · ", tags);

            if (canChoose)
                return mainHint;

            List<string> blockers = new List<string>();
            if (trainingBlocked)
                blockers.Add(Localization.T("ui.event.training_safe"));

            if (option.requiresFreeBed && controller.State != null)
            {
                if (controller.State.LivingCrewCount >= controller.State.CrewCapacity)
                    blockers.Add(Localization.T("ui.event.no_bed"));
                else if (!controller.State.HasRecruitAvailable)
                    blockers.Add(Localization.T("ui.event.no_survivors"));
            }

            if (controller.State != null)
            {
                if (option.requiredFood > 0 && controller.State.Food < option.requiredFood)
                    blockers.Add(Localization.T("ui.event.no_food"));
                if (option.requiredMaterials > 0 && controller.State.Materials < option.requiredMaterials)
                    blockers.Add(Localization.T("ui.event.no_materials"));
                if (option.requiredStat != CrewStatType.None)
                {
                    string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                    blockers.Add(Localization.T("ui.event.no_stat", statName, option.minStatValue));
                }
            }

            string blockedText = blockers.Count > 0 ? string.Join(" · ", blockers) : Localization.T("ui.event.blocked");
            return blockedText + " · " + mainHint;
        }

        private static bool HasLethalOutcome(EventOption option)
        {
            if (option == null)
                return false;

            if (option.hasSuccessChance && option.failureOutcome != null
                && (option.failureOutcome.killInvolved || option.failureOutcome.killRandomCrew))
                return true;

            if (option.defaultOutcome != null
                && (option.defaultOutcome.killInvolved || option.defaultOutcome.killRandomCrew))
                return true;

            return option.traitOutcome != null
                   && (option.traitOutcome.killInvolved || option.traitOutcome.killRandomCrew);
        }

        private void SetEventCategory(EventCategory category)
        {
            if (eventCategory == null)
                return;

            eventCategory.RemoveFromClassList("category-ship");
            eventCategory.RemoveFromClassList("category-loot");
            eventCategory.RemoveFromClassList("category-danger");
            eventCategory.RemoveFromClassList("category-relationship");
            eventCategory.RemoveFromClassList("category-production");
            eventCategory.RemoveFromClassList("category-world");

            switch (category)
            {
                case EventCategory.Loot:
                    eventCategory.text = Localization.T("ui.event.category.loot");
                    eventCategory.AddToClassList("category-loot");
                    break;
                case EventCategory.Danger:
                    eventCategory.text = Localization.T("ui.event.category.danger");
                    eventCategory.AddToClassList("category-danger");
                    break;
                case EventCategory.Relationship:
                    eventCategory.text = Localization.T("ui.event.category.relationship");
                    eventCategory.AddToClassList("category-relationship");
                    break;
                case EventCategory.Production:
                    eventCategory.text = Localization.T("ui.event.category.production");
                    eventCategory.AddToClassList("category-production");
                    break;
                case EventCategory.World:
                    eventCategory.text = Localization.T("ui.event.category.world");
                    eventCategory.AddToClassList("category-world");
                    break;
                default:
                    eventCategory.text = Localization.T("ui.event.category.ship");
                    eventCategory.AddToClassList("category-ship");
                    break;
            }
        }
    }
}
