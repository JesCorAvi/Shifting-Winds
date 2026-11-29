using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private readonly List<CrewMember> lootSelection = new List<CrewMember>();
        private bool lootPausedSimulation;

        private VisualElement lootModal;
        private Label lootTitle;
        private Label lootNode;
        private Label lootInfo;
        private Label lootHint;
        private Label lootSelected;
        private VisualElement lootRows;
        private VisualElement lootPartySummary;
        private Label lootSummaryTitle;
        private Label lootSummaryStats;
        private Label lootSummaryTraits;
        private Button lootConfirm;
        private Button lootCancel;
        private Button lootClose;

        private void OpenLoot()
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (!MapSystem.CanLoot(controller.State))
                return;

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideHelp();
            HideTooltip();

            if (!lootPausedSimulation)
            {
                controller.SimulationTime?.SetPausedByModal(true);
                lootPausedSimulation = true;
            }

            lootSelection.Clear();
            Show(lootModal);
            RefreshLootModal();
        }

        private void HideLoot()
        {
            HideLoot(false);
        }

        private void HideLoot(bool keepPaused)
        {
            Hide(lootModal);
            lootSelection.Clear();

            if (lootPausedSimulation)
            {
                lootPausedSimulation = false;
                if (!keepPaused && controller != null && !controller.HasPendingEvent && !IsExpeditionCinematicActive)
                    controller.SimulationTime?.SetPausedByModal(false);
            }
        }

        private void CancelLoot()
        {
            HideLoot(false);
            OpenMap();
        }

        private void RefreshLootModal()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || !state.Map.IsLanded)
            {
                HideLoot(false);
                return;
            }

            int nodeIndex = state.Map.CurrentNodeIndex;
            if (nodeIndex < 0 || nodeIndex >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[nodeIndex];
            int charges = MapSystem.GetLootCharges(state, nodeIndex);
            int maxCharges = definition != null ? definition.EffectiveLootCharges : 0;

            LootSystem.EstimateBaseLoot(
                definition,
                Mathf.Max(1, lootSelection.Count),
                state.Config,
                out int food,
                out int materials);

            float baseDanger = definition != null && definition.biome != null
                ? definition.biome.dangerChance
                : state.Config.landedDangerChance;
            int dangerPct = Mathf.RoundToInt(Mathf.Clamp01(baseDanger + DifficultySystem.GetLandedDangerBonus(state)) * 100f);

            if (lootTitle != null) lootTitle.text = Localization.T("ui.loot.title");
            if (lootNode != null) lootNode.text = Localization.T("ui.loot.node", Localization.MapNodeName(definition));
            if (lootInfo != null) lootInfo.text = Localization.T("ui.loot.info_rich", charges, maxCharges, dangerPct, food, materials);
            if (lootHint != null)
            {
                lootHint.text = charges > 0
                    ? Localization.T("ui.loot.hint", state.Config.lootMaxParty)
                    : Localization.T("ui.loot.no_charges");
            }

            lootSelection.RemoveAll(crew => crew == null || !crew.IsAlive || crew.IsImprisoned || crew.IsOnExpedition || !state.Crew.Contains(crew));
            lootRows.Clear();

            foreach (CrewMember crew in state.Crew)
            {
                if (crew == null || !crew.IsAlive || crew.IsImprisoned || crew.IsOnExpedition)
                    continue;

                bool selected = lootSelection.Contains(crew);
                lootRows.Add(BuildLootCrewCard(crew, selected));
            }

            if (lootSelected != null)
                lootSelected.text = Localization.T("ui.loot.selected", lootSelection.Count, state.Config.lootMaxParty);

            RefreshLootPartySummary(state, food, materials);

            if (lootConfirm != null)
            {
                lootConfirm.SetEnabled(charges > 0 && lootSelection.Count > 0);
                lootConfirm.text = Localization.T("ui.loot.confirm");
            }
        }

        private VisualElement BuildLootCrewCard(CrewMember crew, bool selected)
        {
            Button card = new Button(() => ToggleLootSelection(crew));
            card.focusable = false;
            card.AddToClassList("loot-row");
            if (selected)
                card.AddToClassList("is-selected");

            VisualElement portraitWrap = new VisualElement();
            portraitWrap.AddToClassList("loot-row-portrait-wrap");
            portraitWrap.pickingMode = PickingMode.Ignore;

            Image portrait = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = crew.PortraitSprite };
            portrait.AddToClassList("loot-row-portrait");
            portrait.pickingMode = PickingMode.Ignore;
            portraitWrap.Add(portrait);

            VisualElement body = new VisualElement();
            body.AddToClassList("loot-row-body");
            body.pickingMode = PickingMode.Ignore;

            VisualElement top = new VisualElement();
            top.AddToClassList("loot-row-top");
            top.pickingMode = PickingMode.Ignore;

            Label name = new Label(crew.FullName);
            name.AddToClassList("loot-row-name");
            name.pickingMode = PickingMode.Ignore;

            Label role = new Label(crew.AssignmentLabel);
            role.AddToClassList("loot-row-role");
            role.pickingMode = PickingMode.Ignore;

            top.Add(name);
            top.Add(role);
            body.Add(top);

            VisualElement metrics = new VisualElement();
            metrics.AddToClassList("loot-row-metrics");
            metrics.pickingMode = PickingMode.Ignore;

            metrics.Add(BuildLootHealthBlock(crew));
            metrics.Add(BuildLootStatChip(Localization.T("ui.loot.stat_str", crew.Strength), "is-shift"));
            metrics.Add(BuildLootStatChip(Localization.T("ui.loot.stat_int", crew.Intelligence), "is-shift"));

            if (crew.Trauma >= 35f)
            {
                metrics.Add(BuildLootAlertChip(
                    GameIconGenerator.TraumaHigh,
                    Localization.T("ui.loot.trauma_label", Mathf.RoundToInt(crew.Trauma)),
                    "is-trauma"));
            }

            if (crew.Faith < 40f)
            {
                metrics.Add(BuildLootAlertChip(
                    GameIconGenerator.FaithLow,
                    Localization.T("ui.loot.faith_low_label", Mathf.RoundToInt(crew.Faith)),
                    "is-faith"));
            }

            body.Add(metrics);
            body.Add(BuildLootTraitsRow(crew));

            VisualElement checkBox = new VisualElement();
            checkBox.AddToClassList("loot-row-check");
            checkBox.pickingMode = PickingMode.Ignore;
            if (selected)
            {
                checkBox.AddToClassList("is-selected");
                Image checkIcon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = GameIconGenerator.CheckIcon };
                checkIcon.AddToClassList("loot-row-check-icon");
                checkIcon.pickingMode = PickingMode.Ignore;
                checkBox.Add(checkIcon);
            }

            card.Add(portraitWrap);
            card.Add(body);
            card.Add(checkBox);
            return card;
        }

        private VisualElement BuildLootHealthBlock(CrewMember crew)
        {
            VisualElement hpWrap = new VisualElement();
            hpWrap.AddToClassList("loot-hp-wrap");
            hpWrap.pickingMode = PickingMode.Ignore;

            Image heart = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = GameIconGenerator.HeartIcon };
            heart.AddToClassList("loot-hp-icon");
            heart.pickingMode = PickingMode.Ignore;

            float hpPct = crew.MaxHealth > 0f ? Mathf.Clamp01(crew.Health / crew.MaxHealth) * 100f : 0f;
            VisualElement track = new VisualElement();
            track.AddToClassList("loot-hp-track");
            track.pickingMode = PickingMode.Ignore;

            VisualElement fill = new VisualElement();
            fill.AddToClassList("loot-hp-fill");
            fill.style.width = new Length(hpPct, LengthUnit.Percent);
            fill.style.backgroundColor = hpPct >= 65f
                ? new StyleColor(new Color(0.28f, 0.56f, 0.25f))
                : hpPct >= 35f
                    ? new StyleColor(new Color(0.76f, 0.50f, 0.14f))
                    : new StyleColor(new Color(0.70f, 0.22f, 0.18f));
            fill.pickingMode = PickingMode.Ignore;
            track.Add(fill);

            Label hpLbl = new Label(Localization.T("ui.loot.hp_label", Mathf.RoundToInt(hpPct)));
            hpLbl.AddToClassList("loot-hp-text");
            hpLbl.pickingMode = PickingMode.Ignore;

            hpWrap.Add(heart);
            hpWrap.Add(track);
            hpWrap.Add(hpLbl);
            return hpWrap;
        }

        private VisualElement BuildLootStatChip(string text, string extraClass)
        {
            Label chip = new Label(text);
            chip.AddToClassList("loot-stat-chip");
            if (!string.IsNullOrEmpty(extraClass))
                chip.AddToClassList(extraClass);
            chip.pickingMode = PickingMode.Ignore;
            return chip;
        }

        private VisualElement BuildLootAlertChip(Sprite iconSprite, string text, string extraClass)
        {
            VisualElement chip = new VisualElement();
            chip.AddToClassList("loot-alert-chip");
            if (!string.IsNullOrEmpty(extraClass))
                chip.AddToClassList(extraClass);
            chip.pickingMode = PickingMode.Ignore;

            if (iconSprite != null)
            {
                Image icon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = iconSprite };
                icon.AddToClassList("loot-alert-icon");
                icon.pickingMode = PickingMode.Ignore;
                chip.Add(icon);
            }

            Label lbl = new Label(text);
            lbl.AddToClassList("loot-alert-text");
            lbl.pickingMode = PickingMode.Ignore;
            chip.Add(lbl);
            return chip;
        }

        private VisualElement BuildLootTraitsRow(CrewMember crew)
        {
            VisualElement traitsRow = new VisualElement();
            traitsRow.AddToClassList("loot-traits-row");
            traitsRow.pickingMode = PickingMode.Ignore;

            IReadOnlyList<TraitDefinition> traits = crew.Traits;
            if (traits == null || traits.Count == 0)
            {
                Label emptyChip = new Label(Localization.T("ui.loot.no_traits_chip"));
                emptyChip.AddToClassList("loot-trait-chip");
                emptyChip.AddToClassList("is-empty");
                emptyChip.pickingMode = PickingMode.Ignore;
                traitsRow.Add(emptyChip);
                return traitsRow;
            }

            for (int i = 0; i < traits.Count; i++)
            {
                TraitDefinition trait = traits[i];
                if (trait == null) continue;
                Label chip = new Label(Localization.TraitName(trait));
                chip.AddToClassList("loot-trait-chip");
                chip.pickingMode = PickingMode.Ignore;
                traitsRow.Add(chip);
            }

            return traitsRow;
        }

        private void RefreshLootPartySummary(GameState state, int food, int materials)
        {
            if (lootPartySummary == null)
                return;

            if (lootSummaryTitle != null)
                lootSummaryTitle.text = Localization.T("ui.loot.summary_title");

            if (lootSelection.Count == 0)
            {
                if (lootSummaryStats != null)
                    lootSummaryStats.text = Localization.T("ui.loot.summary_empty", state.Config.lootMaxParty);
                if (lootSummaryTraits != null)
                    lootSummaryTraits.AddToClassList("hidden");
                return;
            }

            int maxStr = 0;
            int maxInt = 0;
            int minHp = 100;
            List<string> uniqueTraits = new List<string>();

            for (int i = 0; i < lootSelection.Count; i++)
            {
                CrewMember member = lootSelection[i];
                if (member == null) continue;
                if (member.Strength > maxStr) maxStr = member.Strength;
                if (member.Intelligence > maxInt) maxInt = member.Intelligence;
                int hpPct = member.MaxHealth > 0f ? Mathf.RoundToInt(Mathf.Clamp01(member.Health / member.MaxHealth) * 100f) : 0;
                if (hpPct < minHp) minHp = hpPct;

                if (member.Traits != null)
                {
                    for (int t = 0; t < member.Traits.Count; t++)
                    {
                        TraitDefinition tr = member.Traits[t];
                        if (tr == null) continue;
                        string traitLabel = Localization.TraitName(tr);
                        if (!string.IsNullOrEmpty(traitLabel) && !uniqueTraits.Contains(traitLabel))
                            uniqueTraits.Add(traitLabel);
                    }
                }
            }

            if (lootSummaryStats != null)
            {
                lootSummaryStats.text = Localization.T(
                    "ui.loot.summary_stats",
                    lootSelection.Count,
                    state.Config.lootMaxParty,
                    maxStr,
                    maxInt,
                    minHp,
                    food,
                    materials);
            }

            if (lootSummaryTraits != null)
            {
                lootSummaryTraits.RemoveFromClassList("hidden");
                lootSummaryTraits.text = uniqueTraits.Count > 0
                    ? Localization.T("ui.loot.summary_traits", string.Join(" · ", uniqueTraits))
                    : Localization.T("ui.loot.summary_no_traits");
            }
        }

        private void ToggleLootSelection(CrewMember crew)
        {
            if (crew == null || controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (lootSelection.Contains(crew))
            {
                lootSelection.Remove(crew);
            }
            else if (lootSelection.Count < controller.State.Config.lootMaxParty)
            {
                lootSelection.Add(crew);
            }
            else
            {
                return;
            }

            RefreshLootModal();
        }

        private void OnConfirmLoot()
        {
            if (lootSelection.Count == 0)
                return;

            List<CrewMember> chosen = new List<CrewMember>(lootSelection);
            if (controller.StartLoot(chosen))
            {
                HideTooltip();
                HideLoot(true);
                TriggerRopeDescent(chosen);
            }
            else
            {
                RefreshLootModal();
            }
        }
    }
}
