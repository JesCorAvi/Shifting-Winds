using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Tarjeta de sala interactiva para la columna izquierda del modal de construcción.
    /// Componente puro de UI Toolkit con soporte de estados, hover, foco y selección.
    /// </summary>
    public sealed class RoomCardElement : VisualElement
    {
        public readonly RoomDefinition Definition;
        public readonly RoomInfoModel Info;

        private readonly VisualElement iconBox;
        private readonly Label nameLabel;
        private readonly VisualElement costChip;
        private readonly Label costText;
        private readonly Label badgeLabel;

        public event Action<RoomCardElement> Clicked;
        public event Action<RoomCardElement> DoubleClicked;

        private float lastClickTime;
        private const float DoubleClickThreshold = 0.35f;

        public bool CanAfford { get; private set; }
        public bool IsAlreadyBuilt { get; private set; }
        public bool IsTutorialRecommended { get; private set; }
        public bool IsBlocked => !CanAfford || IsAlreadyBuilt;

        public RoomCardElement(RoomDefinition definition, RoomInfoModel info)
        {
            Definition = definition;
            Info = info;

            focusable = true;
            AddToClassList("room-card");

            // Cabecera de la tarjeta: Icono + Nombre
            VisualElement topRow = new VisualElement();
            topRow.AddToClassList("room-card-top");
            topRow.pickingMode = PickingMode.Ignore;

            iconBox = new VisualElement();
            iconBox.AddToClassList("room-card-icon");
            iconBox.pickingMode = PickingMode.Ignore;

            Sprite icon = definition != null && definition.iconSprite != null
                ? definition.iconSprite
                : GameIconGenerator.GetRoomIcon(definition != null ? definition.type : RoomType.Workshop);
            if (icon != null)
                iconBox.style.backgroundImage = new StyleBackground(icon);

            topRow.Add(iconBox);

            nameLabel = new Label(definition != null ? Localization.RoomName(definition.type) : "Sala");
            nameLabel.AddToClassList("room-card-title");
            nameLabel.pickingMode = PickingMode.Ignore;
            topRow.Add(nameLabel);

            Add(topRow);

            // Pie de la tarjeta: Coste + Badge de estado
            VisualElement bottomRow = new VisualElement();
            bottomRow.AddToClassList("room-card-bottom");
            bottomRow.pickingMode = PickingMode.Ignore;

            costChip = new VisualElement();
            costChip.AddToClassList("room-card-cost-chip");
            costChip.pickingMode = PickingMode.Ignore;

            VisualElement matIcon = new VisualElement();
            matIcon.AddToClassList("room-card-cost-icon");
            matIcon.pickingMode = PickingMode.Ignore;
            if (GameIconGenerator.MaterialIcon != null)
                matIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.MaterialIcon);
            costChip.Add(matIcon);

            costText = new Label(definition != null ? $"{definition.buildCost}M" : "0M");
            costText.AddToClassList("room-card-cost-text");
            costText.pickingMode = PickingMode.Ignore;
            costChip.Add(costText);

            bottomRow.Add(costChip);

            badgeLabel = new Label();
            badgeLabel.AddToClassList("room-card-badge");
            badgeLabel.pickingMode = PickingMode.Ignore;
            badgeLabel.style.display = DisplayStyle.None;
            bottomRow.Add(badgeLabel);

            Add(bottomRow);

            // Eventos de ratón
            RegisterCallback<ClickEvent>(OnClick);
        }

        private void OnClick(ClickEvent evt)
        {
            float now = Time.unscaledTime;
            if (now - lastClickTime < DoubleClickThreshold)
            {
                lastClickTime = 0f;
                DoubleClicked?.Invoke(this);
            }
            else
            {
                lastClickTime = now;
                Clicked?.Invoke(this);
            }
        }

        public void RefreshState(GameState state)
        {
            if (Definition == null || state == null)
                return;

            nameLabel.text = Localization.RoomName(Definition.type);

            CanAfford = state.Materials >= Definition.buildCost;
            IsAlreadyBuilt = Definition.unique && state.HasBuiltRoom(Definition.type);

            EnableInClassList("cant-afford", !CanAfford);
            EnableInClassList("already-built", IsAlreadyBuilt);

            if (IsAlreadyBuilt)
            {
                badgeLabel.style.display = DisplayStyle.Flex;
                badgeLabel.text = Localization.T("ui.build.badge_built");
                badgeLabel.ClearClassList();
                badgeLabel.AddToClassList("room-card-badge");
                badgeLabel.AddToClassList("badge-built");
            }
            else if (!CanAfford)
            {
                badgeLabel.style.display = DisplayStyle.Flex;
                int missing = Definition.buildCost - state.Materials;
                badgeLabel.text = Localization.T("ui.build.badge_missing", missing);
                badgeLabel.ClearClassList();
                badgeLabel.AddToClassList("room-card-badge");
                badgeLabel.AddToClassList("badge-missing");
            }
            else if (IsTutorialRecommended)
            {
                badgeLabel.style.display = DisplayStyle.Flex;
                badgeLabel.text = Localization.T("ui.build.tutorial_pick");
                badgeLabel.ClearClassList();
                badgeLabel.AddToClassList("room-card-badge");
                badgeLabel.AddToClassList("badge-tutorial");
            }
            else
            {
                badgeLabel.style.display = DisplayStyle.None;
            }

            costText.text = $"{Definition.buildCost}M";
        }

        public void SetTutorialRecommended(bool recommended)
        {
            IsTutorialRecommended = recommended;
            EnableInClassList("tutorial-pick", recommended);
        }

        public void SetSelected(bool selected)
        {
            EnableInClassList("selected", selected);
        }
    }
}
