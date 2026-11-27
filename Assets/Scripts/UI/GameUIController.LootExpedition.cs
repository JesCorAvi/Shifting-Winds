using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private readonly List<CrewMember> lootSelection = new List<CrewMember>();

        private VisualElement lootModal;
        private Label lootTitle;
        private Label lootNode;
        private Label lootInfo;
        private Label lootHint;
        private Label lootSelected;
        private VisualElement lootRows;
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
            lootSelection.Clear();
            Show(lootModal);
            RefreshLootModal();
        }

        private void HideLoot()
        {
            Hide(lootModal);
            lootSelection.Clear();
        }

        private void CancelLoot()
        {
            HideLoot();
            OpenMap();
        }

        private void RefreshLootModal()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || !state.Map.IsLanded)
            {
                HideLoot();
                return;
            }

            int nodeIndex = state.Map.CurrentNodeIndex;
            if (nodeIndex < 0 || nodeIndex >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[nodeIndex];
            int charges = MapSystem.GetLootCharges(state, nodeIndex);
            int maxCharges = definition != null ? definition.maxLootCharges : 0;

            LootSystem.EstimateBaseLoot(
                definition,
                Mathf.Max(1, lootSelection.Count),
                state.Config,
                out int food,
                out int materials);

            lootNode.text = Localization.T("ui.loot.node", Localization.MapNodeName(definition));
            lootInfo.text = Localization.T("ui.loot.info", charges, maxCharges, food, materials);
            lootHint.text = charges > 0
                ? Localization.T("ui.loot.hint", state.Config.lootMaxParty)
                : Localization.T("ui.loot.no_charges");

            lootSelection.RemoveAll(crew => crew == null || !crew.IsAlive || crew.IsImprisoned || crew.IsOnExpedition || !state.Crew.Contains(crew));
            lootRows.Clear();

            foreach (CrewMember crew in state.Crew)
            {
                if (crew == null || !crew.IsAlive || crew.IsImprisoned || crew.IsOnExpedition)
                    continue;

                bool selected = lootSelection.Contains(crew);
                VisualElement row = new VisualElement();
                row.AddToClassList("loot-row");
                if (selected)
                    row.AddToClassList("is-selected");

                Label name = new Label(crew.FullName);
                name.AddToClassList("loot-row-name");
                name.pickingMode = PickingMode.Ignore;

                Label meta = new Label(Localization.T(
                    "ui.loot.row_meta",
                    crew.AssignmentLabel,
                    crew.Health.ToString("0")));
                meta.AddToClassList("loot-row-meta");
                meta.pickingMode = PickingMode.Ignore;

                Button hit = new Button(() => ToggleLootSelection(crew));
                hit.AddToClassList("loot-row-hit");
                hit.focusable = false;

                row.Add(name);
                row.Add(meta);
                row.Add(hit);
                lootRows.Add(row);
            }

            lootSelected.text = Localization.T(
                "ui.loot.selected",
                lootSelection.Count,
                state.Config.lootMaxParty);
            lootConfirm.SetEnabled(charges > 0 && lootSelection.Count > 0);
            lootConfirm.text = Localization.T("ui.loot.confirm");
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
                HideLoot();
                TriggerRopeDescent(chosen);
            }
            else
            {
                RefreshLootModal();
            }
        }
    }
}
