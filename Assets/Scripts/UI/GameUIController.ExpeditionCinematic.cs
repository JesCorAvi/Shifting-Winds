using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private enum ExpeditionCinematicPhase
        {
            None,
            FadeToBlack,
            FadeInScene,
            VignetteArrival,
            VignetteExploreTransition,
            VignetteEncounterChoice,
            VignetteEncounterOutcome,
            VignetteDangerChoice,
            VignetteDangerOutcome,
            VignetteSummary,
            FadeOutToShip,
            FadeInShip
        }

        private struct CrewMetricSnapshot
        {
            public CrewMember Crew;
            public float Health;
            public float Morale;
            public float Energy;
            public float Faith;
            public float Trauma;
            public int Strength;
            public bool WasAlive;
        }

        private ExpeditionCinematicPhase cinematicPhase = ExpeditionCinematicPhase.None;
        private float cinematicPhaseTimer;
        private float fadeToBlackStartAlpha;
        private readonly List<CrewMember> cinematicParty = new List<CrewMember>();
        private readonly List<CrewMetricSnapshot> initialPartySnapshots = new List<CrewMetricSnapshot>();
        private readonly List<CrewMetricSnapshot> preChoiceSnapshots = new List<CrewMetricSnapshot>();
        private MapNodeDefinition cinematicNode;

        private int expStartFood;
        private int expStartMaterials;
        private float expStartIntegrity;
        private int expStartLivingCrew;
        private int expGrossFoodGained;
        private int expGrossFoodSpent;
        private int expGrossMatsGained;
        private int expGrossMatsSpent;
        private int expReportedLootFood;
        private int expReportedLootMats;
        private bool expLootWasLost;
        private bool expReplenishedNode;

        private bool pendingOptionsReveal;
        private bool pendingContinueReveal;
        private bool pendingOutcomePresentation;
        private bool pendingOutcomeIsDanger;
        private EventSystem.EventResolution pendingOutcomeResolution;
        private int pendingSpentFoodOpt;
        private int pendingSpentMatsOpt;

        private string typewriterFullText = string.Empty;
        private float typewriterCharIndex;
        private bool typewriterComplete = true;
        private const float TypewriterCharsPerSecond = 62f;

        private float summaryCounterTimer;
        private int summaryTargetFood;
        private int summaryTargetMats;
        private const float SummaryCounterDuration = 0.55f;
        private const float FadeToBlackDuration = 0.30f;
        private const float FadeInSceneDuration = 0.50f;
        private const float FadeOutShipDuration = 0.45f;
        private const float FadeInShipDuration = 0.48f;

        public bool IsExpeditionCinematicActive => cinematicPhase != ExpeditionCinematicPhase.None;

        public bool BeginExpeditionCinematicFromDescent()
        {
            if (IsExpeditionCinematicActive || controller == null || controller.State == null)
                return false;

            GameState state = controller.State;
            if (state.Map == null || state.Map.Expedition == null)
                return false;

            cinematicParty.Clear();
            for (int i = 0; i < state.Map.Expedition.Looters.Count; i++)
            {
                CrewMember member = state.Map.Expedition.Looters[i];
                if (member != null)
                    cinematicParty.Add(member);
            }

            if (cinematicParty.Count == 0 && cachedExpeditionLooters.Count > 0)
                cinematicParty.AddRange(cachedExpeditionLooters);

            cinematicNode = MapSystem.GetNodeDefinition(state, state.Map.Expedition.NodeIndex);

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot(true);
            HideHelp();
            HideTooltip();
            controller.SelectCrew(null);

            CaptureInitialExpeditionSnapshots(state);

            controller.SimulationTime?.SetPausedByModal(true);
            cinematicPhase = ExpeditionCinematicPhase.FadeToBlack;
            cinematicPhaseTimer = 0f;
            fadeToBlackStartAlpha = expeditionFadeOverlay != null
                ? Mathf.Clamp01(expeditionFadeOverlay.resolvedStyle.opacity)
                : 0f;

            if (expeditionFadeOverlay != null)
            {
                Show(expeditionFadeOverlay);
                expeditionFadeOverlay.style.opacity = fadeToBlackStartAlpha;
            }

            return true;
        }

        private void CaptureInitialExpeditionSnapshots(GameState state)
        {
            initialPartySnapshots.Clear();
            for (int i = 0; i < cinematicParty.Count; i++)
                initialPartySnapshots.Add(SnapshotCrew(cinematicParty[i]));

            expStartFood = state.Food;
            expStartMaterials = state.Materials;
            expStartIntegrity = state.Integrity;
            expStartLivingCrew = state.LivingCrewCount;
            expGrossFoodGained = 0;
            expGrossFoodSpent = 0;
            expGrossMatsGained = 0;
            expGrossMatsSpent = 0;
            expReportedLootFood = 0;
            expReportedLootMats = 0;
            expLootWasLost = false;
            expReplenishedNode = false;
            ClearPendingRevealState();
        }

        private void CapturePreChoiceSnapshots()
        {
            preChoiceSnapshots.Clear();
            for (int i = 0; i < cinematicParty.Count; i++)
                preChoiceSnapshots.Add(SnapshotCrew(cinematicParty[i]));
        }

        private void ClearPendingRevealState()
        {
            pendingOptionsReveal = false;
            pendingContinueReveal = false;
            pendingOutcomePresentation = false;
            pendingOutcomeIsDanger = false;
            pendingOutcomeResolution = null;
            pendingSpentFoodOpt = 0;
            pendingSpentMatsOpt = 0;
        }

        private static CrewMetricSnapshot SnapshotCrew(CrewMember c)
        {
            return new CrewMetricSnapshot
            {
                Crew = c,
                Health = c != null ? c.Health : 0f,
                Morale = c != null ? c.Morale : 0f,
                Energy = c != null ? c.Energy : 0f,
                Faith = c != null ? c.Faith : 0f,
                Trauma = c != null ? c.Trauma : 0f,
                Strength = c != null ? c.Strength : 0,
                WasAlive = c != null && c.IsAlive
            };
        }

        private void UpdateExpeditionCinematic(float dt)
        {
            if (cinematicPhase == ExpeditionCinematicPhase.None)
                return;

            UpdateCinematicStageAnimation(dt);

            if (cinematicPhase == ExpeditionCinematicPhase.FadeToBlack)
            {
                cinematicPhaseTimer += dt / FadeToBlackDuration;
                float t = Mathf.Clamp01(cinematicPhaseTimer);
                if (expeditionFadeOverlay != null)
                    expeditionFadeOverlay.style.opacity = Mathf.Lerp(fadeToBlackStartAlpha, 1f, Mathf.SmoothStep(0f, 1f, t));

                if (t >= 1f)
                    MountSceneBehindCurtain();
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.FadeInScene)
            {
                cinematicPhaseTimer += dt / FadeInSceneDuration;
                float t = Mathf.Clamp01(cinematicPhaseTimer);
                if (expeditionFadeOverlay != null)
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(1f, 0f, t);

                if (t >= 1f)
                {
                    Hide(expeditionFadeOverlay);
                    cinematicPhase = ExpeditionCinematicPhase.VignetteArrival;
                }
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.FadeOutToShip)
            {
                cinematicPhaseTimer += dt / FadeOutShipDuration;
                float t = Mathf.Clamp01(cinematicPhaseTimer);
                if (expeditionFadeOverlay != null)
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(0f, 1f, t);

                if (t >= 1f)
                    RestoreShipAndStartAscent();
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.FadeInShip)
            {
                cinematicPhaseTimer += dt / FadeInShipDuration;
                float t = Mathf.Clamp01(cinematicPhaseTimer);
                if (expeditionFadeOverlay != null)
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(1f, 0f, t);

                if (t >= 1f)
                {
                    Hide(expeditionFadeOverlay);
                    FinishExpeditionCinematic();
                }
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.VignetteExploreTransition)
            {
                UpdateExploreTransition(dt);
                HandleCinematicKeyboardInput();
                return;
            }

            UpdateTypewriter(dt);
            UpdateSummaryCounter(dt);
            HandleCinematicKeyboardInput();
        }

        private void MountSceneBehindCurtain()
        {
            controller.CompleteExpeditionForCinematic();
            EventDefinition evt = controller.PendingEvent;

            if (controller.HasLootResult && controller.PendingEvent == null)
            {
                if (!controller.LootWasLost)
                {
                    expGrossFoodGained += Mathf.Max(0, controller.LootFoodGained);
                    expGrossMatsGained += Mathf.Max(0, controller.LootMaterialsGained);
                }
                expReportedLootFood += controller.LootFoodGained;
                expReportedLootMats += controller.LootMaterialsGained;
                expLootWasLost = controller.LootWasLost;
            }

            if (expeditionCinematicOverlay != null)
                Show(expeditionCinematicOverlay);
            if (expeditionSummaryBackdrop != null)
                Hide(expeditionSummaryBackdrop);
            if (expeditionPortraitsColumn != null)
                Show(expeditionPortraitsColumn);
            if (expeditionChroniclePanel != null)
                Show(expeditionChroniclePanel);

            // Mostrar siempre el splash art del Bioma principal al aterrizar (sin adelantar Búnker ni overrides de evento)
            BuildCinematicStageVisuals(null, cinematicNode, cinematicParty);
            ShowArrivalVignette(evt);

            cinematicPhase = ExpeditionCinematicPhase.FadeInScene;
            cinematicPhaseTimer = 0f;
        }

        private void ShowArrivalVignette(EventDefinition evt)
        {
            ClearPendingRevealState();
            BiomeCategory biome = cinematicNode != null && cinematicNode.biome != null
                ? cinematicNode.biome.category
                : (evt != null && evt.requireSpecificBiome ? evt.requiredBiome : BiomeCategory.Forest);

            string arrivalText = ExpeditionArrivalLibrary.GetArrivalText(biome, null, cinematicNode, cinematicParty);
            string placeName = cinematicNode != null ? Localization.MapNodeName(cinematicNode) : string.Empty;

            SetDangerTint(false);
            expeditionChroniclePanel?.RemoveFromClassList("is-outcome");
            if (expeditionPhaseBadge != null)
            {
                expeditionPhaseBadge.RemoveFromClassList("is-outcome");
                expeditionPhaseBadge.text = Localization.T("ui.exp_cinematic.badge_arrival");
            }
            if (expeditionNarrativeTitle != null)
                expeditionNarrativeTitle.text = placeName;

            Hide(expeditionOptionsScroll);
            Hide(expeditionOutcomeEffectsBox);
            Hide(expeditionContinueBtn);
            Hide(expeditionIntroModeBtn);
            pendingContinueReveal = true;
            if (expeditionContinueBtn != null)
            {
                bool isModeB = GetActiveExpeditionIntroMode() == ExpeditionBiomeIntroMode.OptionB_ScatterAndForage;
                expeditionContinueBtn.text = Localization.T(isModeB ? "ui.exp_cinematic.explore_b" : "ui.exp_cinematic.explore_a");
            }
            if (expeditionNarrativeHint != null)
            {
                Show(expeditionNarrativeHint);
                expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.skip_hint");
            }

            StartTypewriter(arrivalText);
            UpdateSpeakerHighlightFromText(arrivalText);
            splashZoomTarget = 1.0f;
        }

        private void ShowEncounterChoiceVignette(bool isDanger)
        {
            ClearPendingRevealState();
            EventDefinition evt = controller.PendingEvent;
            if (evt == null)
            {
                ShowSummaryVignette();
                return;
            }

            cinematicPhase = isDanger
                ? ExpeditionCinematicPhase.VignetteDangerChoice
                : ExpeditionCinematicPhase.VignetteEncounterChoice;

            SetDangerTint(isDanger);
            expeditionChroniclePanel?.RemoveFromClassList("is-outcome");
            splashZoomTarget = isDanger ? 1.06f : 1.04f;

            string pairA = controller.ActiveEventPairA != null ? controller.ActiveEventPairA.FirstName : string.Empty;
            string pairB = controller.ActiveEventPairB != null ? controller.ActiveEventPairB.FirstName : string.Empty;

            if (expeditionPhaseBadge != null)
            {
                expeditionPhaseBadge.RemoveFromClassList("is-outcome");
                expeditionPhaseBadge.text = Localization.T(isDanger ? "ui.exp_cinematic.badge_danger" : "ui.exp_cinematic.badge_encounter");
            }
            if (expeditionNarrativeTitle != null)
                expeditionNarrativeTitle.text = evt.GetTitle(pairA, pairB);

            Hide(expeditionContinueBtn);
            Hide(expeditionIntroModeBtn);
            Hide(expeditionOutcomeEffectsBox);

            BuildCinematicEventOptions(evt, controller.State);
            if (expeditionOptionsScroll != null)
            {
                Show(expeditionOptionsScroll);
                expeditionOptionsScroll.SetEnabled(false);
                expeditionOptionsScroll.style.opacity = 0.22f;
            }
            pendingOptionsReveal = true;

            if (expeditionNarrativeHint != null)
            {
                Show(expeditionNarrativeHint);
                expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.skip_hint");
            }

            string desc = evt.GetDescription(pairA, pairB);
            StartTypewriter(desc);
            UpdateSpeakerHighlightFromText(desc);
        }

        private void OnChooseCinematicOption(int optionIndex)
        {
            if (!typewriterComplete)
                return;

            if (cinematicPhase != ExpeditionCinematicPhase.VignetteEncounterChoice
                && cinematicPhase != ExpeditionCinematicPhase.VignetteDangerChoice)
            {
                return;
            }

            EventDefinition pendingEvt = controller.PendingEvent;
            EventOption chosenOpt = pendingEvt != null && pendingEvt.options != null
                && optionIndex >= 0 && optionIndex < pendingEvt.options.Count
                ? pendingEvt.options[optionIndex]
                : null;

            int spentFoodOpt = chosenOpt != null ? Mathf.Max(0, chosenOpt.requiredFood) : 0;
            int spentMatsOpt = chosenOpt != null ? Mathf.Max(0, chosenOpt.requiredMaterials) : 0;

            CapturePreChoiceSnapshots();
            HighlightQualifiedCrewForOption(null, cinematicParty);

            if (!controller.ChooseEventOption(optionIndex))
                return;

            expGrossFoodSpent += spentFoodOpt;
            expGrossMatsSpent += spentMatsOpt;

            EventSystem.EventResolution res = controller.LastEventResolution;
            if (res != null && res.Outcome != null)
            {
                if (res.Outcome.food > 0) expGrossFoodGained += res.Outcome.food;
                else if (res.Outcome.food < 0) expGrossFoodSpent += -res.Outcome.food;

                if (res.Outcome.materials > 0) expGrossMatsGained += res.Outcome.materials;
                else if (res.Outcome.materials < 0) expGrossMatsSpent += -res.Outcome.materials;
            }

            bool isDanger = cinematicPhase == ExpeditionCinematicPhase.VignetteDangerChoice;
            if (controller.HasLootResult && !isDanger && !controller.LootWasLost)
            {
                expGrossFoodGained += Mathf.Max(0, controller.LootFoodGained);
                expGrossMatsGained += Mathf.Max(0, controller.LootMaterialsGained);
            }

            ShowEncounterOutcomeVignette(isDanger, spentFoodOpt, spentMatsOpt);
        }

        private void ShowEncounterOutcomeVignette(bool isDanger, int spentFoodOpt, int spentMatsOpt)
        {
            ClearPendingRevealState();
            EventSystem.EventResolution resolution = controller.LastEventResolution;
            if (resolution == null)
            {
                AdvanceAfterOutcome(isDanger);
                return;
            }

            cinematicPhase = isDanger
                ? ExpeditionCinematicPhase.VignetteDangerOutcome
                : ExpeditionCinematicPhase.VignetteEncounterOutcome;

            if (controller.HasLootResult)
            {
                expReportedLootFood += controller.LootFoodGained;
                expReportedLootMats += controller.LootMaterialsGained;
                expLootWasLost = controller.LootWasLost;
            }
            if (resolution.Outcome != null && resolution.Outcome.replenishCurrentNodeLoot)
                expReplenishedNode = true;

            if (expeditionPhaseBadge != null)
            {
                expeditionPhaseBadge.EnableInClassList("is-outcome", !isDanger);
                expeditionPhaseBadge.text = Localization.T("ui.exp_cinematic.badge_outcome");
            }
            expeditionChroniclePanel?.EnableInClassList("is-outcome", !isDanger);

            // Evitar spoilers durante el typewriter: ocultar opciones, botón continuar, caja de pills y reacciones hasta acabar el texto
            Hide(expeditionOptionsScroll);
            Hide(expeditionOutcomeEffectsBox);
            Hide(expeditionContinueBtn);
            if (expeditionContinueBtn != null)
                expeditionContinueBtn.text = Localization.T("ui.exp_cinematic.continue");
            if (expeditionNarrativeHint != null)
            {
                Show(expeditionNarrativeHint);
                expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.skip_hint");
            }

            pendingContinueReveal = true;
            pendingOutcomePresentation = true;
            pendingOutcomeIsDanger = isDanger;
            pendingOutcomeResolution = resolution;
            pendingSpentFoodOpt = spentFoodOpt;
            pendingSpentMatsOpt = spentMatsOpt;

            string involvedName = resolution.Involved != null ? resolution.Involved.FirstName : string.Empty;
            string outcomeText = resolution.Outcome.GetText(involvedName);
            StartTypewriter(outcomeText);
            UpdateSpeakerHighlightFromText(outcomeText);
        }

        private void ApplyPendingOutcomePresentation()
        {
            if (!pendingOutcomePresentation)
                return;

            EventSystem.EventResolution resolution = pendingOutcomeResolution;
            bool isDanger = pendingOutcomeIsDanger;
            int spentFoodOpt = pendingSpentFoodOpt;
            int spentMatsOpt = pendingSpentMatsOpt;

            pendingOutcomePresentation = false;
            pendingOutcomeResolution = null;
            pendingSpentFoodOpt = 0;
            pendingSpentMatsOpt = 0;

            PopulateOutcomePills(resolution, isDanger, spentFoodOpt, spentMatsOpt);
            ApplyPreChoiceVisualReactions(resolution != null ? resolution.Involved : null);
            RefreshPortraitStates();
            UpdateCinematicTopHud(cinematicNode, showDeltas: true);
        }

        private void AdvanceExpeditionCinematicStep()
        {
            if (cinematicPhase == ExpeditionCinematicPhase.None
                || cinematicPhase == ExpeditionCinematicPhase.FadeToBlack
                || cinematicPhase == ExpeditionCinematicPhase.FadeInScene
                || cinematicPhase == ExpeditionCinematicPhase.FadeOutToShip
                || cinematicPhase == ExpeditionCinematicPhase.FadeInShip)
            {
                return;
            }

            if (!typewriterComplete)
            {
                CompleteTypewriterImmediately();
                return;
            }

            switch (cinematicPhase)
            {
                case ExpeditionCinematicPhase.VignetteArrival:
                    BeginExploreBiomeTransition();
                    break;
                case ExpeditionCinematicPhase.VignetteExploreTransition:
                    if (exploreAnimTimer >= 0.35f)
                        FinishExploreTransition();
                    break;
                case ExpeditionCinematicPhase.VignetteEncounterOutcome:
                    AdvanceAfterOutcome(false);
                    break;
                case ExpeditionCinematicPhase.VignetteDangerOutcome:
                    AdvanceAfterOutcome(true);
                    break;
            }
        }

        private void AdvanceAfterOutcome(bool wasDanger)
        {
            if (controller.PendingEvent != null)
                controller.DismissEvent();

            if (!wasDanger
                && controller.HasPendingEvent
                && controller.PendingEvent != null
                && controller.PendingEvent.category == EventCategory.Danger)
            {
                ShowEncounterChoiceVignette(true);
                return;
            }

            // Mantener la simulación del barco en pausa mientras el jugador revisa el informe final
            controller.SimulationTime?.SetPausedByModal(true);
            ShowSummaryVignette();
        }

        private void BeginReturnToShipFromCinematic()
        {
            if (cinematicPhase != ExpeditionCinematicPhase.VignetteSummary)
                return;

            SuppressTooltipsAfterModalReturn();
            cinematicPhase = ExpeditionCinematicPhase.FadeOutToShip;
            cinematicPhaseTimer = 0f;
            if (expeditionFadeOverlay != null)
            {
                Show(expeditionFadeOverlay);
                expeditionFadeOverlay.style.opacity = 0f;
            }
        }

        private void RestoreShipAndStartAscent()
        {
            Hide(expeditionCinematicOverlay);
            Hide(expeditionSummaryBackdrop);
            SuppressTooltipsAfterModalReturn();
            cinematicParticles.Clear();
            expeditionParticlesLayer?.Clear();
            expeditionStageActors?.Clear();
            expeditionPortraitsColumn?.Clear();
            cinematicActors.Clear();
            cinematicPortraits.Clear();

            List<CrewMember> survivors = new List<CrewMember>();
            GameState state = controller.State;
            for (int i = 0; i < cinematicParty.Count; i++)
            {
                CrewMember member = cinematicParty[i];
                if (member != null && member.IsAlive && state != null && state.Crew.Contains(member))
                    survivors.Add(member);
            }

            if (survivors.Count > 0)
            {
                TriggerRopeAscent(survivors);
            }
            else if (activeRopeLines.Count > 0)
            {
                ropePhase = ExpeditionRopePhase.Retracting;
                ropePhaseProgress = 0f;
            }
            else
            {
                ClearRopes();
            }

            cinematicPhase = ExpeditionCinematicPhase.FadeInShip;
            cinematicPhaseTimer = 0f;
        }

        private void FinishExpeditionCinematic()
        {
            cinematicPhase = ExpeditionCinematicPhase.None;
            cinematicPhaseTimer = 0f;
            ClearPendingRevealState();
            cinematicParty.Clear();
            initialPartySnapshots.Clear();
            preChoiceSnapshots.Clear();
            cinematicNode = null;

            SuppressTooltipsAfterModalReturn();
            controller.SimulationTime?.SetPausedByModal(false);
            Refresh();
            if (!IsRopeAscentActive())
                CheckPendingCustomization();
        }

        private void StartTypewriter(string fullText)
        {
            typewriterFullText = fullText ?? string.Empty;
            typewriterCharIndex = 0f;
            typewriterComplete = string.IsNullOrEmpty(typewriterFullText);
            if (expeditionNarrativeBody != null)
                expeditionNarrativeBody.text = typewriterComplete ? typewriterFullText : string.Empty;
            if (typewriterComplete)
                OnTypewriterCompleted();
        }

        private void CompleteTypewriterImmediately()
        {
            typewriterComplete = true;
            typewriterCharIndex = typewriterFullText.Length;
            if (expeditionNarrativeBody != null)
                expeditionNarrativeBody.text = typewriterFullText;
            OnTypewriterCompleted();
        }

        private void UpdateTypewriter(float dt)
        {
            if (typewriterComplete || expeditionNarrativeBody == null)
                return;

            typewriterCharIndex += dt * TypewriterCharsPerSecond;
            int count = Mathf.Min(typewriterFullText.Length, Mathf.FloorToInt(typewriterCharIndex));
            expeditionNarrativeBody.text = typewriterFullText.Substring(0, count);

            if (count >= typewriterFullText.Length)
            {
                typewriterComplete = true;
                OnTypewriterCompleted();
            }
        }

        private void OnTypewriterCompleted()
        {
            ApplyPendingOutcomePresentation();

            if (pendingOptionsReveal && expeditionOptionsScroll != null)
            {
                pendingOptionsReveal = false;
                expeditionOptionsScroll.SetEnabled(true);
                expeditionOptionsScroll.style.opacity = 1f;
                if (expeditionNarrativeHint != null)
                {
                    Show(expeditionNarrativeHint);
                    expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.choice_hint");
                }
            }

            if (pendingContinueReveal)
            {
                pendingContinueReveal = false;
                Show(expeditionContinueBtn);
                if (cinematicPhase == ExpeditionCinematicPhase.VignetteArrival)
                {
                    Show(expeditionIntroModeBtn);
                    RefreshExpeditionIntroModeButtons();
                }
                else
                {
                    Hide(expeditionIntroModeBtn);
                }
                if (expeditionNarrativeHint != null)
                {
                    Show(expeditionNarrativeHint);
                    expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.click_hint");
                }
            }
        }

        private void OnChroniclePanelClicked(ClickEvent evt)
        {
            if (cinematicPhase == ExpeditionCinematicPhase.None
                || cinematicPhase == ExpeditionCinematicPhase.FadeToBlack
                || cinematicPhase == ExpeditionCinematicPhase.FadeInScene
                || cinematicPhase == ExpeditionCinematicPhase.FadeOutToShip
                || cinematicPhase == ExpeditionCinematicPhase.FadeInShip)
            {
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.VignetteExploreTransition)
            {
                if (exploreAnimTimer >= 0.35f)
                    FinishExploreTransition();
                return;
            }

            if (!typewriterComplete)
            {
                CompleteTypewriterImmediately();
                return;
            }

            if (evt.target is Button || (evt.target is VisualElement ve && ve.ClassListContains("expedition-option-hit")))
                return;

            if (cinematicPhase == ExpeditionCinematicPhase.VignetteArrival
                || cinematicPhase == ExpeditionCinematicPhase.VignetteEncounterOutcome
                || cinematicPhase == ExpeditionCinematicPhase.VignetteDangerOutcome)
            {
                AdvanceExpeditionCinematicStep();
            }
        }

        private void HandleCinematicKeyboardInput()
        {
            if (Keyboard.current == null)
                return;

            bool pressedContinue = Keyboard.current.spaceKey.wasPressedThisFrame
                || Keyboard.current.enterKey.wasPressedThisFrame
                || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
            if (!pressedContinue)
                return;

            if (!typewriterComplete)
            {
                CompleteTypewriterImmediately();
                return;
            }

            if (cinematicPhase == ExpeditionCinematicPhase.VignetteSummary)
                BeginReturnToShipFromCinematic();
            else
                AdvanceExpeditionCinematicStep();
        }

        private void RefreshExpeditionCinematicLocalization()
        {
            if (!IsExpeditionCinematicActive)
                return;

            UpdateCinematicTopHud(cinematicNode, showDeltas: false);
            RefreshExpeditionIntroModeButtons();
            if (cinematicPhase == ExpeditionCinematicPhase.VignetteSummary)
                ShowSummaryVignette();
        }
    }
}
