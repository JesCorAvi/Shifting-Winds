using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private CrewMember inspectedCrew;

        // Carnet Modal
        private VisualElement carnetModal;
        private Label carnetTitle;
        private Button carnetClose;
        private Button carnetCloseBottom;
        private Button carnetRestButton;
        private Button carnetUnassignButton;
        private VisualElement carnetPortraitBox;
        private Image carnetPortrait;
        private Label carnetInitials;
        private Label carnetName;
        private Label carnetAssignment;
        private Label carnetStatS;
        private Label carnetStatH;
        private Label carnetStatI;
        private Label carnetStatF;
        private Label carnetStatT;
        private Label carnetTraits;
        private Label carnetRelations;
        private Label carnetHungerLabel;
        private Label carnetEnergyLabel;
        private Label carnetMoraleLabel;
        private Label carnetHealthLabel;
        private VisualElement carnetHungerFill;
        private VisualElement carnetEnergyFill;
        private VisualElement carnetMoraleFill;
        private VisualElement carnetHealthFill;
        private Label carnetHungerValue;
        private Label carnetEnergyValue;
        private Label carnetMoraleValue;
        private Label carnetHealthValue;

        // Relations Modal
        private VisualElement relationsModal;
        private Label relationsTitle;
        private Label relationsSubtitle;
        private VisualElement relationsRows;
        private Button relationsClose;
        private Button relationsCloseBottom;

        // Inspector de Tripulante Flotante (Drawer)
        private VisualElement crewInspectorDrawer;
        private VisualElement inspectorPortraitBox;
        private Image inspectorPortrait;
        private Label inspectorInitials;
        private Label inspectorName;
        private Label inspectorAssignment;
        private Button inspectorClose;
        private Label inspectorStatS;
        private Label inspectorStatH;
        private Label inspectorStatI;
        private Label inspectorStatF;
        private Label inspectorStatT;
        private Label inspectorHungerLabel;
        private Label inspectorEnergyLabel;
        private Label inspectorMoraleLabel;
        private Label inspectorHealthLabel;
        private VisualElement inspectorHungerFill;
        private VisualElement inspectorEnergyFill;
        private VisualElement inspectorMoraleFill;
        private VisualElement inspectorHealthFill;
        private Label inspectorHungerVal;
        private Label inspectorEnergyVal;
        private Label inspectorMoraleVal;
        private Label inspectorHealthVal;

        private void UpdateCrewInspector(CrewMember crew, bool hasSelection)
        {
            if (crewInspectorDrawer == null)
                return;

            if (crew == null || !hasSelection)
            {
                crewInspectorDrawer.AddToClassList("hidden");
                return;
            }

            crewInspectorDrawer.RemoveFromClassList("hidden");

            if (inspectorName != null) inspectorName.text = crew.FullName;
            if (inspectorAssignment != null) inspectorAssignment.text = crew.AssignmentLabel;

            bool hasPortrait = crew.Definition != null && crew.Definition.portrait != null;
            if (inspectorPortraitBox != null)
                inspectorPortraitBox.style.backgroundColor = crew.Definition != null ? crew.Definition.placeholderColor : Color.clear;
            if (inspectorPortrait != null)
                inspectorPortrait.sprite = hasPortrait ? crew.Definition.portrait : null;
            if (inspectorInitials != null)
            {
                inspectorInitials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;
                inspectorInitials.text = crew.Definition != null ? crew.Definition.Initials : "?";
                inspectorInitials.style.color = GetContrastColor(crew.Definition != null ? crew.Definition.placeholderColor : Color.white);
            }

            if (inspectorStatS != null) inspectorStatS.text = crew.Strength.ToString();
            if (inspectorStatH != null) inspectorStatH.text = crew.Health.ToString("0");
            if (inspectorStatI != null) inspectorStatI.text = crew.Intelligence.ToString();
            if (inspectorStatF != null) inspectorStatF.text = crew.Faith.ToString();
            if (inspectorStatT != null) inspectorStatT.text = crew.Trauma.ToString("0");

            SetBar(inspectorHungerFill, inspectorHungerVal, crew.Hunger);
            SetBar(inspectorEnergyFill, inspectorEnergyVal, crew.Energy);
            SetBar(inspectorMoraleFill, inspectorMoraleVal, crew.Morale);
            SetBar(inspectorHealthFill, inspectorHealthVal, crew.Health);
            UpdateCrewJobsUI(crew);
        }

        public void OpenCarnet(CrewMember crew)
        {
            if (crew == null || controller.State == null || !crew.IsAlive || !controller.State.Crew.Contains(crew))
                return;

            inspectedCrew = crew;
            controller.SelectCrew(crew);
            HideBuild();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(carnetModal);
            RefreshCarnet();
        }

        public void HideCarnet()
        {
            Hide(carnetModal);
            inspectedCrew = null;
            lastJobsCarnetCrew = null;
        }

        private void RefreshCarnet()
        {
            if (inspectedCrew == null || controller.State == null
                || !controller.State.Crew.Contains(inspectedCrew) || !inspectedCrew.IsAlive)
            {
                HideCarnet();
                return;
            }

            CrewMember crew = inspectedCrew;
            Sprite portraitSpr = crew.PortraitSprite;
            bool hasPortrait = portraitSpr != null;

            if (carnetPortraitBox != null)
                carnetPortraitBox.style.backgroundColor = hasPortrait ? Color.clear : (crew.Definition != null ? crew.Definition.placeholderColor : Color.clear);

            if (carnetPortrait != null)
                carnetPortrait.sprite = portraitSpr;

            carnetInitials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;
            carnetInitials.text = crew.Definition != null ? crew.Definition.Initials : "?";
            carnetInitials.style.color = GetContrastColor(crew.Definition != null ? crew.Definition.placeholderColor : Color.white);

            carnetName.text = crew.FullName;
            carnetAssignment.text = Localization.T("ui.carnet.assignment", crew.AssignmentLabel);
            carnetStatS.text = crew.Strength.ToString();
            carnetStatH.text = crew.Health.ToString("0");
            carnetStatI.text = crew.Intelligence.ToString();
            carnetStatF.text = crew.Faith.ToString();
            carnetStatT.text = crew.Trauma.ToString("0");

            string traits = BuildTraits(crew);
            carnetTraits.text = string.IsNullOrEmpty(traits)
                ? Localization.T("ui.carnet.no_traits")
                : Localization.T("ui.carnet.traits", traits);

            if (carnetRelations != null)
                carnetRelations.text = Localization.T("ui.carnet.relations", BuildBondSummary(crew));

            SetBar(carnetHungerFill, carnetHungerValue, crew.Hunger);
            SetBar(carnetEnergyFill, carnetEnergyValue, crew.Energy);
            SetBar(carnetMoraleFill, carnetMoraleValue, crew.Morale);
            SetBar(carnetHealthFill, carnetHealthValue, crew.Health);
            UpdateCrewJobsUI(crew);

            carnetRestButton.SetEnabled(true);
            carnetUnassignButton.SetEnabled(crew.AssignedRoom != null);
        }

        private void ToggleRelations()
        {
            if (IsOpen(relationsModal))
            {
                HideRelations();
                return;
            }

            OpenRelations();
        }

        private void OpenRelations()
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            HideBuild();
            HideCarnet();
            HideDebug();
            HideMap();
            HideLoot();
            HideHelp();
            Show(relationsModal);
            RefreshRelations();
        }

        private void HideRelations()
        {
            Hide(relationsModal);
            if (relationsRows != null)
                relationsRows.Clear();
        }

        private void RefreshRelations()
        {
            if (relationsRows == null || controller.State == null)
                return;

            relationsRows.Clear();

            List<CrewMember> living = new List<CrewMember>();
            foreach (CrewMember crew in controller.State.Crew)
            {
                if (crew != null && crew.IsAlive)
                    living.Add(crew);
            }

            if (living.Count < 2)
            {
                Label empty = new Label(Localization.T("ui.relations.empty"));
                empty.AddToClassList("relations-subtitle");
                relationsRows.Add(empty);
                return;
            }

            for (int i = 0; i < living.Count; i++)
            {
                for (int j = i + 1; j < living.Count; j++)
                {
                    CrewMember a = living[i];
                    CrewMember b = living[j];
                    float affinity = RelationshipSystem.GetAffinity(controller.State, a, b);
                    bool sharing = a.AssignedRoom != null
                                   && a.AssignedRoom == b.AssignedRoom
                                   && a.AssignedRoom.IsBuilt;

                    CrewRelationship rel = RelationshipSystem.Find(controller.State, a, b);
                    RelationshipTier tier = rel != null ? rel.GetTier(controller.State.Config) : RelationshipTier.Neutral;

                    VisualElement row = new VisualElement();
                    row.AddToClassList("relation-row");

                    VisualElement head = new VisualElement();
                    head.AddToClassList("relation-head");

                    Label names = new Label($"{a.FirstName} — {b.FirstName}");
                    names.AddToClassList("relation-names");

                    Label status = new Label(RelationshipStatusText(tier, sharing, a.AssignedRoom));
                    status.AddToClassList("relation-status");
                    status.AddToClassList(RelationshipStatusClass(tier));

                    Label value = new Label(affinity.ToString("+0;-0;0"));
                    value.AddToClassList("relation-value");
                    value.AddToClassList(RelationshipStatusClass(tier));

                    head.Add(names);
                    head.Add(status);
                    head.Add(value);

                    // Barra bipolar inspirada en Red Dead Redemption 2
                    VisualElement barContainer = new VisualElement();
                    barContainer.AddToClassList("relation-bar-bipolar");

                    // Relleno desde el centro (50%) hacia la izquierda o derecha
                    VisualElement fill = new VisualElement();
                    fill.AddToClassList("relation-fill-bipolar");

                    float absAffinity = Mathf.Clamp(Mathf.Abs(affinity), 0f, 100f);
                    float fillWidth = absAffinity / 2f; // De 0% a 50% de la barra total

                    if (affinity > 0.01f)
                    {
                        fill.style.left = Length.Percent(50f);
                        fill.style.width = Length.Percent(fillWidth);
                        fill.AddToClassList(tier == RelationshipTier.Love ? "positive-love" : "positive-friend");
                    }
                    else if (affinity < -0.01f)
                    {
                        fill.style.left = Length.Percent(50f - fillWidth);
                        fill.style.width = Length.Percent(fillWidth);
                        fill.AddToClassList(tier == RelationshipTier.Enemies ? "negative-enemy" : "negative-rival");
                    }
                    else
                    {
                        fill.style.left = Length.Percent(50f);
                        fill.style.width = Length.Percent(0f);
                    }

                    // Marca central neutral (0)
                    VisualElement centerMark = new VisualElement();
                    centerMark.AddToClassList("relation-center-mark");

                    // Aguja / rombo indicador del medidor de afinidad bipolar
                    VisualElement indicator = new VisualElement();
                    indicator.AddToClassList("relation-indicator");
                    float indicatorPos = Mathf.Clamp((affinity + 100f) / 200f * 100f, 0f, 100f);
                    indicator.style.left = Length.Percent(indicatorPos);
                    indicator.AddToClassList(RelationshipIndicatorClass(tier));

                    barContainer.Add(fill);
                    barContainer.Add(centerMark);
                    barContainer.Add(indicator);

                    row.Add(head);
                    row.Add(barContainer);
                    relationsRows.Add(row);
                }
            }
        }

        private string RelationshipStatusText(RelationshipTier tier, bool sharing, RoomState room)
        {
            string status;
            switch (tier)
            {
                case RelationshipTier.Love:
                    status = Localization.T("ui.relations.love");
                    break;
                case RelationshipTier.Friendship:
                    status = Localization.T("ui.relations.friends");
                    break;
                case RelationshipTier.Rivalry:
                    status = Localization.T("ui.relations.rivals");
                    break;
                case RelationshipTier.Enemies:
                    status = Localization.T("ui.relations.enemies");
                    break;
                case RelationshipTier.Neutral:
                default:
                    status = Localization.T("ui.relations.neutral");
                    break;
            }

            if (sharing)
            {
                status += Localization.T("ui.relations.sharing");
                if (room != null && (room.Definition.type == RoomType.Kitchen || room.Definition.type == RoomType.Workshop))
                {
                    if (tier == RelationshipTier.Love)
                        status += " (+25% prod.)";
                    else if (tier == RelationshipTier.Friendship)
                        status += " (+15% prod.)";
                    else if (tier == RelationshipTier.Rivalry)
                        status += " (-15% prod.)";
                    else if (tier == RelationshipTier.Enemies)
                        status += " (-30% prod.)";
                }
            }

            return status;
        }

        private string RelationshipStatusClass(RelationshipTier tier)
        {
            switch (tier)
            {
                case RelationshipTier.Love:
                    return "is-love";
                case RelationshipTier.Friendship:
                    return "is-friends";
                case RelationshipTier.Rivalry:
                    return "is-rivals";
                case RelationshipTier.Enemies:
                    return "is-enemies";
                case RelationshipTier.Neutral:
                default:
                    return "is-neutral";
            }
        }

        private string RelationshipIndicatorClass(RelationshipTier tier)
        {
            switch (tier)
            {
                case RelationshipTier.Love:
                    return "indicator-love";
                case RelationshipTier.Friendship:
                    return "indicator-friend";
                case RelationshipTier.Rivalry:
                    return "indicator-rival";
                case RelationshipTier.Enemies:
                    return "indicator-enemy";
                case RelationshipTier.Neutral:
                default:
                    return "indicator-neutral";
            }
        }

        private string RelationshipStatusText(float affinity, bool sharing)
        {
            CrewRelationship dummy = new CrewRelationship(null, null) { Affinity = affinity };
            RelationshipTier tier = dummy.GetTier(controller.State != null ? controller.State.Config : null);
            return RelationshipStatusText(tier, sharing, null);
        }

        private string RelationshipStatusClass(float affinity)
        {
            CrewRelationship dummy = new CrewRelationship(null, null) { Affinity = affinity };
            RelationshipTier tier = dummy.GetTier(controller.State != null ? controller.State.Config : null);
            return RelationshipStatusClass(tier);
        }

        private string BuildBondSummary(CrewMember crew)
        {
            if (controller.State == null || crew == null)
                return Localization.T("ui.carnet.no_bonds");

            CrewMember best = null;
            CrewMember worst = null;
            float bestValue = float.MinValue;
            float worstValue = float.MaxValue;
            int others = 0;

            foreach (CrewMember other in controller.State.Crew)
            {
                if (other == null || other == crew || !other.IsAlive)
                    continue;

                others++;
                float affinity = RelationshipSystem.GetAffinity(controller.State, crew, other);
                if (affinity > bestValue)
                {
                    bestValue = affinity;
                    best = other;
                }

                if (affinity < worstValue)
                {
                    worstValue = affinity;
                    worst = other;
                }
            }

            if (others == 0 || best == null)
                return Localization.T("ui.carnet.no_bonds");

            if (Mathf.Abs(bestValue) < 1f && Mathf.Abs(worstValue) < 1f)
                return Localization.T("ui.carnet.no_bonds");

            StringBuilder builder = new StringBuilder();
            builder.Append(best.FirstName).Append(' ').Append(bestValue.ToString("+0;-0;0"));

            if (worst != null && worst != best && Mathf.Abs(worstValue) >= 1f)
                builder.Append(" · ").Append(worst.FirstName).Append(' ').Append(worstValue.ToString("+0;-0;0"));

            return builder.ToString();
        }
    }
}
