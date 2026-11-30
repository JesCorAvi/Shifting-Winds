using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private VisualElement masteryModal;
        private Label masteryTitle;
        private Label masterySubtitle;
        private ScrollView masteryRows;
        private Button masteryClose;
        private Button masteryCloseBottom;
        private Button masteryButton;
        private CrewMember masteryCrew;

        private void OpenMasteryForSelectedCrew()
        {
            if (controller == null || controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            CrewMember crew = controller.SelectedCrew;
            if (crew == null || !crew.IsAlive)
                return;

            masteryCrew = crew;
            HideBuild();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(masteryModal);
            RefreshMastery();
        }

        private void HideMastery()
        {
            Hide(masteryModal);
            masteryCrew = null;
        }

        private void RefreshMastery()
        {
            if (masteryModal == null || !IsOpen(masteryModal) || masteryRows == null)
                return;

            if (masteryCrew == null || !masteryCrew.IsAlive)
            {
                HideMastery();
                return;
            }

            if (masteryTitle != null)
                masteryTitle.text = Localization.T("ui.mastery.title");

            if (masterySubtitle != null)
                masterySubtitle.text = Localization.T("ui.mastery.subtitle", masteryCrew.FullName);

            masteryRows.Clear();

            foreach (CrewJobType job in Enum.GetValues(typeof(CrewJobType)))
            {
                float bonus = masteryCrew.GetJobMasteryBonus(job);
                float pct = bonus * 100f;
                float fillRatio = Mathf.Clamp01(bonus / CrewMember.MaxJobMasteryBonus);

                VisualElement row = new VisualElement();
                row.AddToClassList("mastery-row");

                Image icon = new Image();
                icon.AddToClassList("mastery-icon");
                icon.sprite = GameIconGenerator.GetJobIcon(job);
                row.Add(icon);

                VisualElement info = new VisualElement();
                info.AddToClassList("mastery-info");

                Label nameLbl = new Label(Localization.JobName(job));
                nameLbl.AddToClassList("mastery-job-name");
                info.Add(nameLbl);

                VisualElement track = new VisualElement();
                track.AddToClassList("mastery-bar-track");
                VisualElement fill = new VisualElement();
                fill.AddToClassList("mastery-bar-fill");
                fill.style.width = Length.Percent(fillRatio * 100f);
                track.Add(fill);
                info.Add(track);
                row.Add(info);

                bool isMaxed = bonus >= CrewMember.MaxJobMasteryBonus - 0.0005f;
                string valText = isMaxed
                    ? Localization.T("ui.mastery.maxed")
                    : Localization.T("ui.mastery.bonus_fmt", pct.ToString("0.#"));

                Label valLbl = new Label(valText);
                valLbl.AddToClassList("mastery-bonus-val");
                if (isMaxed) valLbl.AddToClassList("is-maxed");
                row.Add(valLbl);

                masteryRows.Add(row);
            }
        }
    }
}
