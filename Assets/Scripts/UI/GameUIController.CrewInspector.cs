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
        private VisualElement carnetTraitsRow;
        private VisualElement inspectorTraitsRow;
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

        private float lastCrewInspectorFrameUpdate;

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

            Sprite portraitSpr = crew.PortraitSprite;
            bool hasPortrait = portraitSpr != null;
            if (inspectorPortraitBox != null)
                inspectorPortraitBox.style.backgroundColor = hasPortrait ? Color.clear : (crew.Definition != null ? crew.Definition.placeholderColor : Color.clear);
            if (inspectorPortrait != null && inspectorPortrait.sprite != portraitSpr)
                inspectorPortrait.sprite = portraitSpr;
            if (inspectorInitials != null)
            {
                inspectorInitials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;
                inspectorInitials.text = crew.Initials;
                inspectorInitials.style.color = GetContrastColor(crew.Definition != null ? crew.Definition.placeholderColor : Color.white);
            }

            if (inspectorStatS != null) inspectorStatS.text = Mathf.RoundToInt(crew.Strength).ToString();
            if (inspectorStatH != null) inspectorStatH.text = Mathf.RoundToInt(crew.Health).ToString();
            if (inspectorStatI != null) inspectorStatI.text = Mathf.RoundToInt(crew.Intelligence).ToString();
            if (inspectorStatF != null) inspectorStatF.text = Mathf.RoundToInt(crew.Faith).ToString();
            if (inspectorStatT != null) inspectorStatT.text = Mathf.RoundToInt(crew.Trauma).ToString();
            PopulateCrewTraitChips(inspectorTraitsRow, crew);

            SetBar(inspectorHungerFill, inspectorHungerVal, crew.Hunger);
            SetBar(inspectorEnergyFill, inspectorEnergyVal, crew.Energy);
            SetBar(inspectorMoraleFill, inspectorMoraleVal, crew.Morale);
            SetBar(inspectorHealthFill, inspectorHealthVal, crew.Health);
            UpdateCrewJobsUI(crew);
            UpdateBrigButtonAndStatus(crewInspectorDrawer, crew);
        }

        private void PopulateCrewTraitChips(VisualElement container, CrewMember crew)
        {
            if (container == null)
                return;

            // Esta función se llamaba cada frame desde UpdateCrewInspector. Borrar y
            // recrear Labels (con sus callbacks) cada frame genera churn nativo en UI
            // Toolkit que en WebGL no se libera de inmediato y acababa agotando el heap.
            string signature = BuildTraitChipsSignature(crew);
            if (container.userData is string cachedSignature && cachedSignature == signature)
                return;
            container.userData = signature;

            container.Clear();
            if (crew == null || crew.Traits == null || crew.Traits.Count == 0)
            {
                container.style.display = DisplayStyle.None;
                return;
            }

            container.style.display = DisplayStyle.Flex;
            for (int i = 0; i < crew.Traits.Count; i++)
            {
                TraitDefinition trait = crew.Traits[i];
                if (trait == null) continue;

                Label chip = new Label(Localization.TraitName(trait));
                chip.AddToClassList("crew-trait-chip");
                chip.pickingMode = PickingMode.Position;
                chip.RegisterCallback<PointerEnterEvent>(evt => ShowTraitTooltip(evt, trait));
                chip.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                chip.RegisterCallback<PointerLeaveEvent>(_ => HideTooltip());
                container.Add(chip);
            }
        }

        private static string BuildTraitChipsSignature(CrewMember crew)
        {
            if (crew == null)
                return "none";

            var sb = new System.Text.StringBuilder(64);
            sb.Append((int)Localization.CurrentLanguage).Append(':');
            sb.Append(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(crew));
            if (crew.Traits != null)
            {
                for (int i = 0; i < crew.Traits.Count; i++)
                {
                    TraitDefinition trait = crew.Traits[i];
                    sb.Append('|').Append(trait != null ? trait.GetInstanceID() : 0);
                }
            }
            return sb.ToString();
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
            NotifyTutorialCrewSelected();
        }

        public void HideCarnet()
        {
            Hide(carnetModal);
            HideTooltip();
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
            carnetStatS.text = Mathf.RoundToInt(crew.Strength).ToString();
            carnetStatH.text = Mathf.RoundToInt(crew.Health).ToString();
            carnetStatI.text = Mathf.RoundToInt(crew.Intelligence).ToString();
            carnetStatF.text = Mathf.RoundToInt(crew.Faith).ToString();
            carnetStatT.text = Mathf.RoundToInt(crew.Trauma).ToString();

            string traits = BuildTraits(crew);
            if (carnetTraitsRow != null)
            {
                bool hasTraits = crew.Traits != null && crew.Traits.Count > 0;
                carnetTraits.style.display = hasTraits ? DisplayStyle.None : DisplayStyle.Flex;
                carnetTraits.text = hasTraits ? string.Empty : Localization.T("ui.carnet.no_traits");
                PopulateCrewTraitChips(carnetTraitsRow, crew);
            }
            else
            {
                carnetTraits.text = string.IsNullOrEmpty(traits)
                    ? Localization.T("ui.carnet.no_traits")
                    : Localization.T("ui.carnet.traits", traits);
            }

            if (carnetRelations != null)
                carnetRelations.text = Localization.T("ui.carnet.relations", BuildBondSummary(crew));

            SetBar(carnetHungerFill, carnetHungerValue, crew.Hunger);
            SetBar(carnetEnergyFill, carnetEnergyValue, crew.Energy);
            SetBar(carnetMoraleFill, carnetMoraleValue, crew.Morale);
            SetBar(carnetHealthFill, carnetHealthValue, crew.Health);
            UpdateCrewJobsUI(crew);
            UpdateBrigButtonAndStatus(carnetModal, crew);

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

        private void UpdateBrigButtonAndStatus(VisualElement container, CrewMember crew)
        {
            if (container == null || crew == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            GameConfig config = state.Config;

            // 1. Botón Cárcel (Enviar a la Cárcel / Liberar)
            Button brigBtn = container.Q<Button>("brig-action-btn");
            if (brigBtn == null)
            {
                brigBtn = new Button();
                brigBtn.name = "brig-action-btn";
                brigBtn.AddToClassList("btn");
                brigBtn.AddToClassList("secondary");
                brigBtn.AddToClassList("brig-action-btn");
                var targetSlot = container.Q<VisualElement>("inspector-action-slot")
                    ?? container.Q<VisualElement>(className: "carnet-actions")
                    ?? container;
                targetSlot.Add(brigBtn);
            }

            bool isImprisoned = crew.IsImprisoned;
            bool canImprison = !isImprisoned && state.HasBrigSpace && state.GetFirstBrigWithSpace() != null;
            string brigCacheKey = $"{isImprisoned}_{canImprison}_{Localization.CurrentLanguage}";
            if (!(brigBtn.userData is string prevBrigKey) || prevBrigKey != brigCacheKey)
            {
                brigBtn.userData = brigCacheKey;
                if (isImprisoned)
                {
                    brigBtn.text = Localization.T("brig.btn_release");
                    brigBtn.SetEnabled(true);
                    brigBtn.tooltip = Localization.T("brig.tooltip_release");
                    brigBtn.clicked -= OnImprisonClicked;
                    brigBtn.clicked -= OnReleaseClicked;
                    brigBtn.clicked += OnReleaseClicked;
                }
                else
                {
                    brigBtn.text = Localization.T("brig.btn_imprison");
                    brigBtn.SetEnabled(canImprison);
                    brigBtn.tooltip = canImprison ? Localization.T("brig.tooltip_imprison") : Localization.T("brig.tooltip_no_space");
                    brigBtn.clicked -= OnReleaseClicked;
                    brigBtn.clicked -= OnImprisonClicked;
                    brigBtn.clicked += OnImprisonClicked;
                }
            }

            // 2. Contenedor de Badges e Iconos de Estado Psicológico
            VisualElement badges = container.Q<VisualElement>("status-badges-container");
            if (badges == null)
            {
                badges = new VisualElement();
                badges.name = "status-badges-container";
                badges.style.flexDirection = FlexDirection.Row;
                badges.style.flexWrap = Wrap.Wrap;
                badges.style.marginTop = 4;
                var targetSlot = container.Q<VisualElement>("inspector-badges-slot")
                    ?? container.Q<VisualElement>(className: "carnet-info")
                    ?? container;
                targetSlot.Add(badges);
            }

            bool faithCrit = crew.IsFaithCritical(config);
            bool faithMod = !faithCrit && crew.IsFaithModerate(config);
            bool traumaSev = crew.IsTraumaSevere(config);
            bool traumaMod = !traumaSev && crew.IsTraumaModerate(config);
            bool counseling = crew.ActivityState == CrewActivityState.Counseling || crew.ActivityState == CrewActivityState.BeingCounseled;
            bool mourning = crew.Trauma > 20f && state.ProcessedBereavementDeaths.Count > 0;
            bool faithHunger = crew.FaithDroppingFromHunger;
            bool faithDamage = crew.FaithDroppingFromShipDamage;
            bool hullFaithDamage = crew.FaithDroppingFromHullDamage;
            bool breakdownFaithDamage = !hullFaithDamage && crew.FaithDroppingFromBrokenRooms;
            bool fighting = crew.IsFighting;
            bool friendSynergy = RoomSynergyAndFightsSystem.HasFriendSynergy(state, crew);

            int badgeMask = (isImprisoned ? 1 : 0)
                | (faithCrit ? 2 : 0)
                | (faithMod ? 4 : 0)
                | (traumaSev ? 8 : 0)
                | (traumaMod ? 16 : 0)
                | (counseling ? 32 : 0)
                | (mourning ? 64 : 0)
                | (faithHunger ? 128 : 0)
                | (faithDamage ? 256 : 0)
                | (fighting ? 512 : 0)
                | (friendSynergy ? 1024 : 0)
                | (hullFaithDamage ? 2048 : 0)
                | (breakdownFaithDamage ? 4096 : 0);

            string badgesCacheKey = $"{crew.GetHashCode()}_{badgeMask}_{Localization.CurrentLanguage}";
            if (badges.userData is string prevBadgesKey && prevBadgesKey == badgesCacheKey)
                return;

            badges.userData = badgesCacheKey;
            badges.Clear();

            if (isImprisoned)
                AddStatusBadge(badges, GameIconGenerator.Imprisoned, Localization.T("status.imprisoned"), Localization.T("status.imprisoned_desc"), new Color(0.4f, 0.4f, 0.45f));

            if (faithCrit)
                AddStatusBadge(badges, GameIconGenerator.FaithLow, Localization.T("status.faith_critical"), Localization.T("status.faith_critical_desc"), new Color(0.9f, 0.2f, 0.2f));
            else if (faithMod)
                AddStatusBadge(badges, GameIconGenerator.FaithLow, Localization.T("status.faith_moderate"), Localization.T("status.faith_moderate_desc"), new Color(0.9f, 0.6f, 0.2f));

            if (traumaSev)
                AddStatusBadge(badges, GameIconGenerator.TraumaHigh, Localization.T("status.trauma_severe"), Localization.T("status.trauma_severe_desc"), new Color(0.7f, 0.15f, 0.2f));
            else if (traumaMod)
                AddStatusBadge(badges, GameIconGenerator.WarningIcon, Localization.T("status.trauma_moderate"), Localization.T("status.trauma_moderate_desc"), new Color(0.85f, 0.5f, 0.15f));

            if (counseling)
                AddStatusBadge(badges, GameIconGenerator.Counseling, Localization.T("status.counseling"), Localization.T("status.counseling_desc"), new Color(0.2f, 0.7f, 0.6f));

            if (mourning)
                AddStatusBadge(badges, GameIconGenerator.Mourning, Localization.T("status.mourning"), Localization.T("status.mourning_desc"), new Color(0.25f, 0.2f, 0.3f));

            if (faithHunger)
                AddStatusBadge(badges, GameIconGenerator.FaithDropHunger, Localization.T("status.faith_drop_hunger"), Localization.T("status.faith_drop_hunger_desc"), new Color(0.85f, 0.45f, 0.15f));

            if (hullFaithDamage || (faithDamage && !breakdownFaithDamage))
                AddStatusBadge(badges, GameIconGenerator.FaithDropShipDamage, Localization.T("status.faith_drop_damage"), Localization.T("status.faith_drop_damage_desc"), new Color(0.85f, 0.25f, 0.2f));
            else if (breakdownFaithDamage)
                AddStatusBadge(badges, GameIconGenerator.FaithDropShipDamage, Localization.T("status.faith_drop_breakdown"), Localization.T("status.faith_drop_breakdown_desc"), new Color(0.9f, 0.55f, 0.2f));

            if (fighting)
                AddStatusBadge(badges, GameIconGenerator.RivalFight, Localization.T("status.fighting"), Localization.T("status.fighting_desc"), new Color(0.95f, 0.2f, 0.2f));

            if (friendSynergy)
                AddStatusBadge(badges, GameIconGenerator.FriendSynergy, Localization.T("status.friend_synergy"), Localization.T("status.friend_synergy_desc"), new Color(0.2f, 0.8f, 0.4f));
        }

        private void OnImprisonClicked()
        {
            CrewMember crew = inspectedCrew ?? controller.SelectedCrew;
            if (crew == null || controller.State == null) return;
            if (controller.State.TryImprisonCrew(crew, out string msg))
            {
                controller.AddLog(msg);
                Refresh();
            }
        }

        private void OnReleaseClicked()
        {
            CrewMember crew = inspectedCrew ?? controller.SelectedCrew;
            if (crew == null || controller.State == null) return;
            controller.State.ReleaseCrew(crew);
            controller.AddLog(Localization.T("brig.released", crew.FullName));
            Refresh();
        }

        private static void AddStatusBadge(VisualElement parent, Sprite icon, string label, string tooltipText, Color bgColor)
        {
            VisualElement badge = new VisualElement();
            badge.style.flexDirection = FlexDirection.Row;
            badge.style.alignItems = Align.Center;
            badge.style.backgroundColor = bgColor;
            badge.style.paddingLeft = 5;
            badge.style.paddingRight = 6;
            badge.style.paddingTop = 2;
            badge.style.paddingBottom = 2;
            badge.style.marginRight = 3;
            badge.style.marginBottom = 3;
            badge.style.borderTopLeftRadius = 3;
            badge.style.borderTopRightRadius = 3;
            badge.style.borderBottomLeftRadius = 3;
            badge.style.borderBottomRightRadius = 3;
            badge.tooltip = tooltipText;

            if (icon != null)
            {
                Image iconImg = new Image();
                iconImg.sprite = icon;
                iconImg.scaleMode = ScaleMode.ScaleToFit;
                iconImg.style.width = 13f;
                iconImg.style.height = 13f;
                iconImg.style.marginRight = 4f;
                badge.Add(iconImg);
            }

            Label txt = new Label(label);
            txt.style.fontSize = 10;
            txt.style.color = Color.white;
            txt.style.unityFontStyleAndWeight = FontStyle.Bold;
            badge.Add(txt);

            parent.Add(badge);
        }
    }
}
