using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class CrewTokenUI
    {
        public readonly VisualElement Root;
        public readonly Image Character;
        public readonly Label Name;
        public readonly Label StatusIcon;
        public CrewMember Crew { get; private set; }

        public float FacingDirection = 1f;
        public float DeckLeft;
        public float DeckTop;
        public float CurrentLeft;
        public float CurrentTop;
        public float TargetLeft;
        public float TargetTop;
        public float NextWanderTime;
        public bool MotionInitialized;
        public bool Pressed;
        public bool Moved;
        public int PointerId;
        public Vector2 StartPointer;
        public float StartLeft;
        public float StartTop;

        public CrewTokenUI(VisualElement root)
        {
            Root = root;
            Character = root.Q<Image>("token-character");
            Name = root.Q<Label>("token-name");
            StatusIcon = root.Q<Label>("token-status-icon");

            Character.scaleMode = ScaleMode.ScaleToFit;
            Character.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));
            Root.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));

            if (StatusIcon != null)
                StatusIcon.pickingMode = PickingMode.Ignore;

            Phase1UIController.SetChildrenPickingIgnore(root);
            root.pickingMode = PickingMode.Position;
        }

        public void SetCrew(CrewMember crew, bool selected)
        {
            Crew = crew;
            if (crew == null || crew.IsOnExpedition)
            {
                Root.style.display = DisplayStyle.None;
                return;
            }

            Root.style.display = DisplayStyle.Flex;
            if (selected)
                Root.AddToClassList("selected");
            else
                Root.RemoveFromClassList("selected");

            Sprite character = crew.CharacterSprite;

            Character.sprite = character;
            Character.style.backgroundColor = character == null && crew.Definition != null
                ? crew.Definition.placeholderColor
                : Color.clear;
            Name.text = crew.FirstName;
        }
    }
}
