using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class CrewCardUI
    {
        public readonly VisualElement Root;
        public readonly VisualElement PortraitBox;
        public readonly Image Portrait;
        public readonly Label Initials;
        public readonly Label Name;
        public readonly Label Assignment;
        public readonly Label StatS;
        public readonly Label StatH;
        public readonly Label StatI;
        public readonly Label StatF;
        public readonly Label StatT;
        public readonly Label HungerLabel;
        public readonly Label EnergyLabel;
        public readonly Label MoraleLabel;
        public readonly Label HealthLabel;
        public readonly VisualElement HungerFill;
        public readonly VisualElement EnergyFill;
        public readonly VisualElement MoraleFill;
        public readonly VisualElement HealthFill;
        public readonly Label HungerValue;
        public readonly Label EnergyValue;
        public readonly Label MoraleValue;
        public readonly Label HealthValue;
        public readonly Button Hit;
        public readonly VisualElement StatusDotHunger;
        public readonly VisualElement StatusDotEnergy;
        public readonly VisualElement StatusDotMorale;
        public CrewMember Crew { get; private set; }

        public CrewCardUI(VisualElement root)
        {
            Root = root;
            PortraitBox = root.Q<VisualElement>("card-portrait-box");
            Portrait = root.Q<Image>("card-portrait");
            Initials = root.Q<Label>("card-initials");
            Name = root.Q<Label>("card-name");
            Assignment = root.Q<Label>("card-assignment");
            StatS = root.Q<Label>("card-stat-s");
            StatH = root.Q<Label>("card-stat-h");
            StatI = root.Q<Label>("card-stat-i");
            StatF = root.Q<Label>("card-stat-f");
            StatT = root.Q<Label>("card-stat-t");
            HungerLabel = root.Q<Label>("card-hunger-label");
            EnergyLabel = root.Q<Label>("card-energy-label");
            MoraleLabel = root.Q<Label>("card-morale-label");
            HealthLabel = root.Q<Label>("card-health-label");
            HungerFill = root.Q<VisualElement>("card-hunger-fill");
            EnergyFill = root.Q<VisualElement>("card-energy-fill");
            MoraleFill = root.Q<VisualElement>("card-morale-fill");
            HealthFill = root.Q<VisualElement>("card-health-fill");
            HungerValue = root.Q<Label>("card-hunger-value");
            EnergyValue = root.Q<Label>("card-energy-value");
            MoraleValue = root.Q<Label>("card-morale-value");
            HealthValue = root.Q<Label>("card-health-value");
            Hit = root.Q<Button>("card-hit");
            StatusDotHunger = root.Q<VisualElement>("status-dot-hunger");
            StatusDotEnergy = root.Q<VisualElement>("status-dot-energy");
            StatusDotMorale = root.Q<VisualElement>("status-dot-morale");
            if (Portrait != null) Portrait.scaleMode = ScaleMode.ScaleAndCrop;
        }

        public void SetCrew(CrewMember crew, bool selected)
        {
            Crew = crew;
            if (crew == null)
            {
                Root.style.display = DisplayStyle.None;
                if (Hit != null) Hit.SetEnabled(false);
                return;
            }

            Root.style.display = DisplayStyle.Flex;
            if (Hit != null) Hit.SetEnabled(true);
            if (selected)
                Root.AddToClassList("selected");
            else
                Root.RemoveFromClassList("selected");

            Sprite portraitSpr = crew.PortraitSprite;
            bool hasPortrait = portraitSpr != null;
            if (PortraitBox != null)
                PortraitBox.style.backgroundColor = hasPortrait ? Color.clear : (crew.Definition != null ? crew.Definition.placeholderColor : Color.clear);
            if (Portrait != null && Portrait.sprite != portraitSpr)
                Portrait.sprite = portraitSpr;
            if (Initials != null)
            {
                Initials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;
                Initials.text = crew.Initials;
                Initials.style.color = GameUIController.GetContrastColor(crew.Definition != null ? crew.Definition.placeholderColor : Color.white);
            }

            if (Name != null) Name.text = crew.FullName;
            if (Assignment != null)
            {
                Assignment.text = crew.AssignmentLabel;
                if (crew.AssignedRoom != null)
                    Assignment.AddToClassList("is-active");
                else
                    Assignment.RemoveFromClassList("is-active");
            }

            if (StatS != null) StatS.text = Mathf.RoundToInt(crew.Strength).ToString();
            if (StatH != null) StatH.text = Mathf.RoundToInt(crew.Health).ToString();
            if (StatI != null) StatI.text = Mathf.RoundToInt(crew.Intelligence).ToString();
            if (StatF != null) StatF.text = Mathf.RoundToInt(crew.Faith).ToString();
            if (StatT != null) StatT.text = Mathf.RoundToInt(crew.Trauma).ToString();

            if (HungerLabel != null) HungerLabel.text = Localization.T("ui.carnet.hunger");
            if (EnergyLabel != null) EnergyLabel.text = Localization.T("ui.carnet.energy");
            if (MoraleLabel != null) MoraleLabel.text = Localization.T("ui.carnet.morale");
            if (HealthLabel != null) HealthLabel.text = Localization.T("ui.carnet.health");

            if (HungerFill != null) GameUIController.SetBar(HungerFill, HungerValue, crew.Hunger);
            if (EnergyFill != null) GameUIController.SetBar(EnergyFill, EnergyValue, crew.Energy);
            if (MoraleFill != null) GameUIController.SetBar(MoraleFill, MoraleValue, crew.Morale);
            if (HealthFill != null)
            {
                float hpNorm = Mathf.Clamp01(crew.Health / 100f);
                HealthFill.style.width = Length.Percent(hpNorm * 100f);
                if (HealthValue != null) HealthValue.text = crew.Health.ToString("0");
                if (hpNorm < 0.25f) HealthFill.style.backgroundColor = new Color(0.9f, 0.25f, 0.2f, 1f);
                else if (hpNorm < 0.5f) HealthFill.style.backgroundColor = new Color(0.95f, 0.7f, 0.2f, 1f);
                else HealthFill.style.backgroundColor = new Color(0.18f, 0.8f, 0.44f, 1f);
            }

            if (StatusDotHunger != null) StatusDotHunger.EnableInClassList("hidden", crew.Hunger >= 30f);
            if (StatusDotEnergy != null) StatusDotEnergy.EnableInClassList("hidden", crew.Energy >= 30f);
            if (StatusDotMorale != null) StatusDotMorale.EnableInClassList("hidden", crew.Morale >= 30f);
        }
    }
}
