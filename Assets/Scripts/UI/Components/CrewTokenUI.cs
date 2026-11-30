using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class CrewTokenUI
    {
        public readonly VisualElement Root;
        public readonly VisualElement Shadow;
        public readonly Image Character;
        public readonly Label Name;
        public readonly Label StatusIcon;
        public CrewMember Crew { get; private set; }

        // Kit de pesca anclado directamente al token del tripulante
        public readonly VisualElement FishingContainer;
        public readonly VisualElement FishingRod;
        public readonly VisualElement FishingLine;
        public readonly VisualElement FishingLineSub;
        public readonly VisualElement FishingHook;
        public readonly Label FishingCatchFloat;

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
        public bool IsHovered;
        public float WalkDistance;
        public int PointerId;
        public Vector2 StartPointer;
        public float StartLeft;
        public float StartTop;
        public readonly System.Collections.Generic.List<Vector2> Waypoints = new System.Collections.Generic.List<Vector2>();
        public int WaypointIndex;
        public Vector2 LastNavTarget = new Vector2(-9999f, -9999f);

        public CrewTokenUI(VisualElement root)
        {
            Root = root;
            Shadow = root.Q<VisualElement>("token-shadow");
            if (Shadow == null)
            {
                Shadow = new VisualElement { name = "token-shadow" };
                Shadow.AddToClassList("token-shadow");
                root.Insert(0, Shadow);
            }
            Shadow.pickingMode = PickingMode.Ignore;

            Character = root.Q<Image>("token-character");
            Name = root.Q<Label>("token-name");
            StatusIcon = root.Q<Label>("token-status-icon");

            Character.scaleMode = ScaleMode.ScaleToFit;
            Character.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));
            Root.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));

            if (StatusIcon != null)
                StatusIcon.pickingMode = PickingMode.Ignore;
            if (Name != null)
                Name.pickingMode = PickingMode.Ignore;

            // Elementos visuales de pesca anclados en jerarquía local para heredar zoom, escala y paneo
            FishingContainer = new VisualElement { name = "token-fishing-container" };
            FishingContainer.AddToClassList("token-fishing-container");
            FishingContainer.pickingMode = PickingMode.Ignore;

            FishingLine = new VisualElement { name = "token-fishing-line" };
            FishingLine.AddToClassList("fishing-line");
            FishingLine.pickingMode = PickingMode.Ignore;

            FishingLineSub = new VisualElement { name = "token-fishing-line-sub" };
            FishingLineSub.AddToClassList("fishing-line");
            FishingLineSub.pickingMode = PickingMode.Ignore;

            FishingHook = new VisualElement { name = "token-fishing-hook" };
            FishingHook.AddToClassList("fishing-hook");
            FishingHook.pickingMode = PickingMode.Ignore;

            FishingRod = new VisualElement { name = "token-fishing-rod" };
            FishingRod.AddToClassList("fishing-rod");
            FishingRod.pickingMode = PickingMode.Ignore;

            FishingCatchFloat = new Label { name = "token-fishing-catch" };
            FishingCatchFloat.AddToClassList("token-fishing-catch");
            FishingCatchFloat.pickingMode = PickingMode.Ignore;

            FishingContainer.Add(FishingLine);
            FishingContainer.Add(FishingLineSub);
            FishingContainer.Add(FishingHook);
            FishingContainer.Add(FishingRod);
            FishingContainer.Add(FishingCatchFloat);

            Root.Add(FishingContainer);
            HideFishingKit();

            GameUIController.SetChildrenPickingIgnore(root);
            root.pickingMode = PickingMode.Position;

            root.RegisterCallback<PointerEnterEvent>(evt => IsHovered = true);
            root.RegisterCallback<PointerLeaveEvent>(evt => IsHovered = false);
        }

        public void HideFishingKit()
        {
            if (FishingContainer != null) FishingContainer.style.display = DisplayStyle.None;
            if (FishingRod != null) FishingRod.style.display = DisplayStyle.None;
            if (FishingLine != null) FishingLine.style.display = DisplayStyle.None;
            if (FishingLineSub != null) FishingLineSub.style.display = DisplayStyle.None;
            if (FishingHook != null) FishingHook.style.display = DisplayStyle.None;
            if (FishingCatchFloat != null) FishingCatchFloat.style.display = DisplayStyle.None;
        }

        public void SetCrew(CrewMember crew, bool selected)
        {
            Crew = crew;
            if (crew == null || crew.IsOnExpedition)
            {
                HideFishingKit();
                Root.style.display = DisplayStyle.None;
                return;
            }

            Root.style.display = DisplayStyle.Flex;
            if (selected)
                Root.AddToClassList("selected");
            else
                Root.RemoveFromClassList("selected");

            Sprite character = crew.CharacterSprite;

            if (Character.sprite != character)
                Character.sprite = character;
            Character.style.backgroundColor = character == null && crew.Definition != null
                ? crew.Definition.placeholderColor
                : Color.clear;
            Name.text = crew.FirstName;
        }
    }
}
