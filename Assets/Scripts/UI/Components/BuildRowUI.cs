using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class BuildRowUI
    {
        public readonly VisualElement Root;
        public readonly Label Name;
        public readonly Label Description;
        public readonly Label Cost;
        public readonly Button BuildButton;
        public RoomDefinition Definition { get; private set; }

        public BuildRowUI(VisualElement root)
        {
            Root = root;
            Name = root.Q<Label>("build-name");
            Description = root.Q<Label>("build-desc");
            Cost = root.Q<Label>("build-cost");
            BuildButton = root.Q<Button>("build-button");
        }

        public void SetDefinition(RoomDefinition definition, int materials)
        {
            Definition = definition;
            if (definition == null)
            {
                Root.style.display = DisplayStyle.None;
                return;
            }

            Root.style.display = DisplayStyle.Flex;
            Name.text = Localization.RoomName(definition.type);
            Description.text = Localization.RoomDescription(definition.type);
            Cost.text = Localization.T("ui.cost", definition.buildCost);

            bool canBuild = materials >= definition.buildCost;
            BuildButton.SetEnabled(canBuild);
            BuildButton.text = canBuild
                ? Localization.T("ui.build.button")
                : Localization.T("ui.build.no_materials");
        }
    }
}
