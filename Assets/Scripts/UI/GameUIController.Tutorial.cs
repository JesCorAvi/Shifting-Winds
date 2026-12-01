using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        #region Tutorial Visual Elements & Fields

        // Modal de Bienvenida al Zarpar
        private VisualElement tutorialWelcomeModal;
        private Label tutorialWelcomeTitle;
        private Label tutorialWelcomeSubtitle;
        private Label tutorialWelcomeDesc;
        private Button tutorialWelcomeBtnStart;
        private Button tutorialWelcomeBtnSkip;

        // Panel Guía Flotante (Non-blocking Guide Card)
        private VisualElement tutorialGuideCard;
        private Label tutorialStepBadge;
        private Label tutorialStepTitle;
        private Label tutorialStepDesc;
        private VisualElement tutorialObjBox;
        private Label tutorialObjText;
        private Button tutorialBtnSkip;
        private Button tutorialBtnNext;

        // Resaltador de Interfaz (Spotlight / Highlighting Box)
        private VisualElement tutorialHighlighter;

        private VisualElement currentHighlightedElement;
        private float tutorialPulseTimer = 0f;
        private float lastTutorialPulseUpdate = 0f;

        #endregion

        #region Tutorial Initialization & Lifecycle

        public void InitializeTutorialUI()
        {
            if (root == null) return;

            VisualElement container = root.Q<VisualElement>("app") ?? root;

            // 1. Construir Resaltador de Elementos (Spotlight Box)
            if (tutorialHighlighter == null)
            {
                tutorialHighlighter = new VisualElement();
                tutorialHighlighter.name = "tutorial-highlighter";
                tutorialHighlighter.pickingMode = PickingMode.Ignore;
                tutorialHighlighter.style.position = Position.Absolute;
                tutorialHighlighter.style.borderLeftWidth = 3f;
                tutorialHighlighter.style.borderRightWidth = 3f;
                tutorialHighlighter.style.borderTopWidth = 3f;
                tutorialHighlighter.style.borderBottomWidth = 3f;
                tutorialHighlighter.style.borderLeftColor = new Color(0.98f, 0.78f, 0.25f, 0.95f);
                tutorialHighlighter.style.borderRightColor = new Color(0.98f, 0.78f, 0.25f, 0.95f);
                tutorialHighlighter.style.borderTopColor = new Color(0.98f, 0.78f, 0.25f, 0.95f);
                tutorialHighlighter.style.borderBottomColor = new Color(0.98f, 0.78f, 0.25f, 0.95f);
                tutorialHighlighter.style.borderTopLeftRadius = 8f;
                tutorialHighlighter.style.borderTopRightRadius = 8f;
                tutorialHighlighter.style.borderBottomLeftRadius = 8f;
                tutorialHighlighter.style.borderBottomRightRadius = 8f;
                tutorialHighlighter.style.backgroundColor = new Color(0.98f, 0.78f, 0.25f, 0.08f);
                tutorialHighlighter.style.display = DisplayStyle.None;
                container.Add(tutorialHighlighter);
            }

            // 2. Construir Panel Guía Flotante
            if (tutorialGuideCard == null)
            {
                tutorialGuideCard = new VisualElement();
                tutorialGuideCard.name = "tutorial-guide-card";
                tutorialGuideCard.pickingMode = PickingMode.Position;
                tutorialGuideCard.style.position = Position.Absolute;
                tutorialGuideCard.style.bottom = 24f;
                tutorialGuideCard.style.left = new Length(50f, LengthUnit.Percent);
                tutorialGuideCard.style.marginLeft = -280f;
                tutorialGuideCard.style.width = 560f;
                tutorialGuideCard.style.minHeight = 160f;
                tutorialGuideCard.AddToClassList("tutorial-guide-card");
                tutorialGuideCard.style.backgroundColor = new Color(0.95f, 0.90f, 0.78f, 0.98f);
                tutorialGuideCard.style.borderLeftWidth = 2.5f;
                tutorialGuideCard.style.borderRightWidth = 2.5f;
                tutorialGuideCard.style.borderTopWidth = 2.5f;
                tutorialGuideCard.style.borderBottomWidth = 2.5f;
                tutorialGuideCard.style.borderLeftColor = new Color(0.16f, 0.11f, 0.07f, 0.95f);
                tutorialGuideCard.style.borderRightColor = new Color(0.16f, 0.11f, 0.07f, 0.95f);
                tutorialGuideCard.style.borderTopColor = new Color(0.16f, 0.11f, 0.07f, 0.95f);
                tutorialGuideCard.style.borderBottomColor = new Color(0.16f, 0.11f, 0.07f, 0.95f);
                tutorialGuideCard.style.borderTopLeftRadius = 4f;
                tutorialGuideCard.style.borderTopRightRadius = 4f;
                tutorialGuideCard.style.borderBottomLeftRadius = 4f;
                tutorialGuideCard.style.borderBottomRightRadius = 4f;
                tutorialGuideCard.style.paddingLeft = 18f;
                tutorialGuideCard.style.paddingRight = 18f;
                tutorialGuideCard.style.paddingTop = 14f;
                tutorialGuideCard.style.paddingBottom = 14f;
                tutorialGuideCard.AddToClassList("hidden");
                tutorialGuideCard.style.display = DisplayStyle.None;

                // Cabecera: Badge de Paso + Título
                VisualElement headerRow = new VisualElement();
                headerRow.style.flexDirection = FlexDirection.Row;
                headerRow.style.alignItems = Align.Center;
                headerRow.style.marginBottom = 6f;

                tutorialStepBadge = new Label("PASO 1/7");
                tutorialStepBadge.style.fontSize = 11f;
                tutorialStepBadge.style.color = new Color(0.97f, 0.92f, 0.82f, 1f);
                tutorialStepBadge.style.backgroundColor = new Color(0.22f, 0.14f, 0.09f, 1f);
                tutorialStepBadge.style.paddingLeft = 8f;
                tutorialStepBadge.style.paddingRight = 8f;
                tutorialStepBadge.style.paddingTop = 2f;
                tutorialStepBadge.style.paddingBottom = 2f;
                tutorialStepBadge.style.borderTopLeftRadius = 3f;
                tutorialStepBadge.style.borderTopRightRadius = 3f;
                tutorialStepBadge.style.borderBottomLeftRadius = 3f;
                tutorialStepBadge.style.borderBottomRightRadius = 3f;
                tutorialStepBadge.style.marginRight = 10f;
                headerRow.Add(tutorialStepBadge);

                tutorialStepTitle = new Label("Título del Paso");
                tutorialStepTitle.style.fontSize = 16f;
                tutorialStepTitle.style.unityFontStyleAndWeight = FontStyle.Bold;
                tutorialStepTitle.style.color = new Color(0.12f, 0.08f, 0.05f, 1f);
                headerRow.Add(tutorialStepTitle);
                tutorialGuideCard.Add(headerRow);

                // Explicación detallada
                tutorialStepDesc = new Label("Descripción detallada...");
                tutorialStepDesc.style.fontSize = 13f;
                tutorialStepDesc.style.color = new Color(0.26f, 0.19f, 0.13f, 1f);
                tutorialStepDesc.style.whiteSpace = WhiteSpace.Normal;
                tutorialStepDesc.style.marginBottom = 10f;
                tutorialGuideCard.Add(tutorialStepDesc);

                // Caja de Objetivo interactivo
                tutorialObjBox = new VisualElement();
                tutorialObjBox.style.flexDirection = FlexDirection.Row;
                tutorialObjBox.style.alignItems = Align.Center;
                tutorialObjBox.style.backgroundColor = new Color(0.89f, 0.81f, 0.65f, 0.95f);
                tutorialObjBox.style.borderLeftWidth = 3f;
                tutorialObjBox.style.borderLeftColor = new Color(0.62f, 0.35f, 0.11f, 1f);
                tutorialObjBox.style.paddingLeft = 10f;
                tutorialObjBox.style.paddingRight = 10f;
                tutorialObjBox.style.paddingTop = 6f;
                tutorialObjBox.style.paddingBottom = 6f;
                tutorialObjBox.style.marginBottom = 12f;
                tutorialObjBox.style.borderTopRightRadius = 3f;
                tutorialObjBox.style.borderBottomRightRadius = 3f;

                Image objIcon = new Image();
                objIcon.sprite = GameIconGenerator.ObjectiveIcon;
                objIcon.scaleMode = ScaleMode.ScaleToFit;
                objIcon.style.width = 16f;
                objIcon.style.height = 16f;
                objIcon.style.marginRight = 8f;
                tutorialObjBox.Add(objIcon);

                tutorialObjText = new Label("Objetivo interactivo");
                tutorialObjText.style.fontSize = 12f;
                tutorialObjText.style.unityFontStyleAndWeight = FontStyle.Bold;
                tutorialObjText.style.color = new Color(0.45f, 0.24f, 0.07f, 1f);
                tutorialObjText.style.whiteSpace = WhiteSpace.Normal;
                tutorialObjBox.Add(tutorialObjText);
                tutorialGuideCard.Add(tutorialObjBox);

                // Fila de Botones: Saltar (izq) y Siguiente (der)
                VisualElement btnRow = new VisualElement();
                btnRow.style.flexDirection = FlexDirection.Row;
                btnRow.style.justifyContent = Justify.SpaceBetween;
                btnRow.style.alignItems = Align.Center;

                tutorialBtnSkip = new Button(OnTutorialSkipClicked);
                tutorialBtnSkip.AddToClassList("btn");
                tutorialBtnSkip.AddToClassList("secondary");
                tutorialBtnSkip.style.fontSize = 11f;
                tutorialBtnSkip.style.height = 28f;
                btnRow.Add(tutorialBtnSkip);

                tutorialBtnNext = new Button(OnTutorialNextClicked);
                tutorialBtnNext.AddToClassList("btn");
                tutorialBtnNext.AddToClassList("primary");
                tutorialBtnNext.style.fontSize = 12f;
                tutorialBtnNext.style.height = 32f;
                tutorialBtnNext.style.paddingLeft = 18f;
                tutorialBtnNext.style.paddingRight = 18f;
                btnRow.Add(tutorialBtnNext);

                tutorialGuideCard.Add(btnRow);
                container.Add(tutorialGuideCard);
            }

            // 3. Construir Modal de Bienvenida al Zarpar
            if (tutorialWelcomeModal == null)
            {
                tutorialWelcomeModal = new VisualElement();
                tutorialWelcomeModal.name = "tutorial-welcome-modal";
                tutorialWelcomeModal.AddToClassList("modal-overlay");
                tutorialWelcomeModal.AddToClassList("hidden");

                VisualElement welcomePanel = new VisualElement();
                welcomePanel.AddToClassList("modal-panel");
                welcomePanel.style.width = 560f;
                welcomePanel.style.paddingLeft = 24f;
                welcomePanel.style.paddingRight = 24f;
                welcomePanel.style.paddingTop = 22f;
                welcomePanel.style.paddingBottom = 22f;

                // Título y Subtítulo
                tutorialWelcomeTitle = new Label("ENTRENAMIENTO DE VUELO");
                tutorialWelcomeTitle.AddToClassList("modal-title");
                tutorialWelcomeTitle.style.fontSize = 24f;
                tutorialWelcomeTitle.style.color = new Color(0.12f, 0.08f, 0.05f, 1f);
                tutorialWelcomeTitle.style.marginBottom = 6f;
                welcomePanel.Add(tutorialWelcomeTitle);

                tutorialWelcomeSubtitle = new Label("¡Bienvenido a bordo del Céfiro Errante!");
                tutorialWelcomeSubtitle.style.fontSize = 15f;
                tutorialWelcomeSubtitle.style.unityFontStyleAndWeight = FontStyle.Bold;
                tutorialWelcomeSubtitle.style.color = new Color(0.45f, 0.25f, 0.09f, 1f);
                tutorialWelcomeSubtitle.style.marginBottom = 12f;
                welcomePanel.Add(tutorialWelcomeSubtitle);

                // Explicación
                tutorialWelcomeDesc = new Label("¿Deseas realizar un recorrido interactivo guiado por los sistemas del dirigible?");
                tutorialWelcomeDesc.style.fontSize = 14f;
                tutorialWelcomeDesc.style.color = new Color(0.24f, 0.17f, 0.11f, 1f);
                tutorialWelcomeDesc.style.whiteSpace = WhiteSpace.Normal;
                tutorialWelcomeDesc.style.marginBottom = 20f;
                welcomePanel.Add(tutorialWelcomeDesc);

                // Fila de botones
                VisualElement welcomeBtns = new VisualElement();
                welcomeBtns.style.flexDirection = FlexDirection.Row;
                welcomeBtns.style.justifyContent = Justify.FlexEnd;

                tutorialWelcomeBtnSkip = new Button(OnTutorialWelcomeSkipClicked);
                tutorialWelcomeBtnSkip.AddToClassList("btn");
                tutorialWelcomeBtnSkip.AddToClassList("secondary");
                tutorialWelcomeBtnSkip.style.marginRight = 12f;
                welcomeBtns.Add(tutorialWelcomeBtnSkip);

                tutorialWelcomeBtnStart = new Button(OnTutorialWelcomeStartClicked);
                tutorialWelcomeBtnStart.AddToClassList("btn");
                tutorialWelcomeBtnStart.AddToClassList("primary");
                tutorialWelcomeBtnStart.style.paddingLeft = 20f;
                tutorialWelcomeBtnStart.style.paddingRight = 20f;
                welcomeBtns.Add(tutorialWelcomeBtnStart);

                welcomePanel.Add(welcomeBtns);
                tutorialWelcomeModal.Add(welcomePanel);
                container.Add(tutorialWelcomeModal);
            }

            // 4. Inyectar botón de Reiniciar Tutorial en el Modal de Ayuda
            Button helpCloseBtn = root.Q<Button>("help-close-bottom");
            if (helpCloseBtn != null && helpCloseBtn.parent != null && root.Q<Button>("help-btn-tutorial") == null)
            {
                Button helpBtnTutorial = new Button(() =>
                {
                    HideHelp();
                    if (controller != null && controller.State != null)
                    {
                        TutorialSystem.RestartTutorial(controller.State);
                        UpdateTutorialStepUI();
                    }
                });
                helpBtnTutorial.name = "help-btn-tutorial";
                helpBtnTutorial.AddToClassList("btn");
                helpBtnTutorial.AddToClassList("secondary");
                helpBtnTutorial.text = Localization.T("tutorial.menu.restart");
                helpBtnTutorial.style.marginRight = 10f;
                helpCloseBtn.parent.Insert(0, helpBtnTutorial);
            }

            TutorialSystem.OnStepChanged -= OnTutorialStepChangedHandler;
            TutorialSystem.OnStepChanged += OnTutorialStepChangedHandler;

            UpdateTutorialLocalization();
        }

        public void DisposeTutorialUI()
        {
            TutorialSystem.OnStepChanged -= OnTutorialStepChangedHandler;
        }

        #endregion

        #region Step Change & UI Refresh

        private void OnTutorialStepChangedHandler(TutorialStepId oldStep, TutorialStepId newStep)
        {
            UpdateTutorialStepUI();
        }

        public void CheckTutorialOnEmbarkationFinished()
        {
            if (controller == null || controller.State == null) return;
            GameState state = controller.State;

            if (!state.TutorialCompleted && state.CurrentTutorialStep == TutorialStepId.None)
            {
                UpdateTutorialLocalization();
                TutorialSystem.ShowWelcomePrompt(state);
            }
        }

        public void UpdateTutorialStepUI()
        {
            if (controller == null || controller.State == null || isMainMenuActive)
            {
                HideTutorialAll();
                return;
            }

            GameState state = controller.State;

            // Partidas nuevas guardadas en el embarque: si el tutorial aún no se ha
            // completado ni iniciado, se ofrece al cargar la partida.
            if (!state.TutorialCompleted && state.CurrentTutorialStep == TutorialStepId.None && !state.IsInitialEmbarkationPending)
            {
                UpdateTutorialLocalization();
                TutorialSystem.ShowWelcomePrompt(state);
            }

            EvaluateTutorialObjective(state);

            // 1. Modal de Bienvenida
            if (state.CurrentTutorialStep == TutorialStepId.WelcomePrompt && !state.TutorialCompleted)
            {
                controller.SimulationTime?.SetPausedByModal(true);
                if (tutorialWelcomeSubtitle != null)
                    tutorialWelcomeSubtitle.text = Localization.T("tutorial.welcome.subtitle", state.ShipName);
                if (tutorialWelcomeModal != null)
                {
                    tutorialWelcomeModal.style.display = DisplayStyle.Flex;
                    Show(tutorialWelcomeModal);
                    tutorialWelcomeModal.BringToFront();
                }
                if (tutorialGuideCard != null)
                {
                    Hide(tutorialGuideCard);
                    tutorialGuideCard.style.display = DisplayStyle.None;
                }
                HideHighlighter();
                return;
            }
            else
            {
                if (tutorialWelcomeModal != null)
                {
                    Hide(tutorialWelcomeModal);
                    tutorialWelcomeModal.style.display = DisplayStyle.None;
                }
            }

            // 2. Si no está activo el tutorial interactivo
            if (!state.IsTutorialActive)
            {
                HideTutorialAll();
                return;
            }

            // Durante eventos y cinemáticas la tarjeta se oculta para no tapar la acción;
            // el objetivo se sigue evaluando en el siguiente Refresh.
            if (controller.HasPendingEvent || IsExpeditionCinematicActive || IsRopeAscentActive()
                || IsOpen(mapModal) || IsOpen(lootModal) || IsOpen(buildModal) || IsOpen(bedsUpgradeModal))
            {
                HideTutorialAll();
                return;
            }

            // 3. Actualizar textos y elementos del Panel Guía
            if (tutorialGuideCard != null)
            {
                tutorialGuideCard.style.display = DisplayStyle.Flex;
                tutorialGuideCard.RemoveFromClassList("hidden");
                tutorialGuideCard.BringToFront();
                UpdateTutorialStepContent(state.CurrentTutorialStep);
            }

            // 4. Actualizar Resaltador (Spotlight)
            UpdateTutorialHighlighter(state.CurrentTutorialStep);
        }

        private void UpdateTutorialStepContent(TutorialStepId step)
        {
            int stepNum = ((int)step - (int)TutorialStepId.TopBarAndClock + 1);
            if (tutorialStepBadge != null)
                tutorialStepBadge.text = Localization.T("tutorial.step_badge", stepNum);

            if (tutorialBtnSkip != null)
                tutorialBtnSkip.text = Localization.T("tutorial.btn.skip");

            if (tutorialBtnNext != null)
            {
                bool isLast = (step == TutorialStepId.ExpeditionsAndEvents);
                tutorialBtnNext.text = Localization.T(isLast ? "tutorial.btn.finish" : "tutorial.btn.next");

                bool canAdvance = TutorialSystem.CanAdvanceFromObjective(controller != null ? controller.State : null);
                tutorialBtnNext.SetEnabled(canAdvance);
                tutorialBtnNext.style.opacity = canAdvance ? 1f : 0.45f;
            }

            string titleKey = "tutorial.topbar.title";
            string descKey = "tutorial.topbar.desc";
            string objKey = "tutorial.topbar.obj";

            switch (step)
            {
                case TutorialStepId.TopBarAndClock:
                    titleKey = "tutorial.topbar.title";
                    descKey = "tutorial.topbar.desc";
                    objKey = "tutorial.topbar.obj";
                    break;
                case TutorialStepId.CameraAndViews:
                    titleKey = "tutorial.camera.title";
                    descKey = "tutorial.camera.desc";
                    objKey = "tutorial.camera.obj";
                    break;
                case TutorialStepId.CrewAndShiftStats:
                    titleKey = "tutorial.crew.title";
                    descKey = "tutorial.crew.desc";
                    objKey = "tutorial.crew.obj";
                    break;
                case TutorialStepId.AutonomousJobQueue:
                    titleKey = "tutorial.jobs.title";
                    descKey = "tutorial.jobs.desc";
                    objKey = "tutorial.jobs.obj";
                    break;
                case TutorialStepId.RoomsAndBreakdowns:
                    titleKey = "tutorial.rooms.title";
                    descKey = "tutorial.rooms.desc";
                    objKey = "tutorial.rooms.obj";
                    break;
                case TutorialStepId.MapAndWinds:
                    titleKey = "tutorial.map.title";
                    descKey = "tutorial.map.desc";
                    objKey = "tutorial.map.obj";
                    break;
                case TutorialStepId.ExpeditionsAndEvents:
                    titleKey = "tutorial.expeditions.title";
                    descKey = "tutorial.expeditions.desc";
                    objKey = "tutorial.expeditions.obj";
                    break;
            }

            if (tutorialStepTitle != null) tutorialStepTitle.text = Localization.T(titleKey);
            if (tutorialStepDesc != null) tutorialStepDesc.text = Localization.T(descKey);

            bool completed = controller != null && controller.State != null && controller.State.TutorialObjectiveCompleted;
            if (tutorialObjText != null)
            {
                tutorialObjText.text = completed
                    ? Localization.T("tutorial.objective_complete")
                    : Localization.T(objKey);
                tutorialObjText.style.color = completed
                    ? new Color(0.18f, 0.38f, 0.10f, 1f)
                    : new Color(0.45f, 0.24f, 0.07f, 1f);
            }

            if (tutorialObjBox != null)
            {
                tutorialObjBox.style.backgroundColor = completed
                    ? new Color(0.76f, 0.86f, 0.62f, 0.95f)
                    : new Color(0.89f, 0.81f, 0.65f, 0.95f);
                tutorialObjBox.style.borderLeftColor = completed
                    ? new Color(0.30f, 0.52f, 0.18f, 1f)
                    : new Color(0.62f, 0.35f, 0.11f, 1f);
            }
        }

        private void UpdateTutorialHighlighter(TutorialStepId step)
        {
            if (tutorialHighlighter == null || root == null) return;

            VisualElement target = null;

            switch (step)
            {
                case TutorialStepId.TopBarAndClock:
                    target = root.Q<VisualElement>("top-left-pill") ?? root.Q<VisualElement>("top-bar") ?? foodLabel?.parent;
                    break;
                case TutorialStepId.CameraAndViews:
                    target = root.Q<VisualElement>("ship-container") ?? shipElement;
                    break;
                case TutorialStepId.CrewAndShiftStats:
                    target = crewTokens != null && crewTokens.Count > 0 ? crewTokens[0].Root : null;
                    if (target == null || target.style.display == DisplayStyle.None)
                        target = root.Q<VisualElement>("crew-cards") ?? root.Q<VisualElement>("carnet-modal") ?? carnetButton;
                    break;
                case TutorialStepId.AutonomousJobQueue:
                    target = root.Q<VisualElement>("crew-jobs-modal") ?? root.Q<VisualElement>("inspector-jobs");
                    if (target == null || target.style.display == DisplayStyle.None)
                        target = root.Q<Button>("carnet-button");
                    break;
                case TutorialStepId.RoomsAndBreakdowns:
                    if (roomSlots != null)
                    {
                        for (int i = 0; i < roomSlots.Count; i++)
                        {
                            RoomSlotUI slot = roomSlots[i];
                            if (slot != null && (slot.CurrentRoom == null || !slot.CurrentRoom.IsBuilt))
                            {
                                target = slot.Root;
                                break;
                            }
                        }

                        if (target == null && roomSlots.Count > 0)
                            target = roomSlots[0].Root;
                    }
                    break;
                case TutorialStepId.MapAndWinds:
                    target = mapButton ?? root.Q<Button>("map-button");
                    break;
                case TutorialStepId.ExpeditionsAndEvents:
                    target = mapButton ?? root.Q<Button>("map-button");
                    break;
            }

            currentHighlightedElement = target;

            if (target != null && target.resolvedStyle.width > 10f)
            {
                Rect b = target.worldBound;
                tutorialHighlighter.style.left = b.x - 4f;
                tutorialHighlighter.style.top = b.y - 4f;
                tutorialHighlighter.style.width = b.width + 8f;
                tutorialHighlighter.style.height = b.height + 8f;
                tutorialHighlighter.style.display = DisplayStyle.Flex;
                tutorialHighlighter.BringToFront();
            }
            else
            {
                HideHighlighter();
            }
        }

        private void HideHighlighter()
        {
            if (tutorialHighlighter != null)
                tutorialHighlighter.style.display = DisplayStyle.None;
            currentHighlightedElement = null;
        }

        public void UpdateTutorialHighlighterPulse(float dt)
        {
            if (tutorialHighlighter == null || currentHighlightedElement == null)
                return;

            tutorialPulseTimer += dt;
            if (Time.unscaledTime - lastTutorialPulseUpdate < 0.1f)
                return;
            lastTutorialPulseUpdate = Time.unscaledTime;

            float alpha = 0.55f + 0.45f * (0.5f + 0.5f * Mathf.Sin(tutorialPulseTimer * 5f));
            Color c = new Color(0.98f, 0.78f, 0.25f, alpha);
            tutorialHighlighter.style.borderLeftColor = c;
            tutorialHighlighter.style.borderRightColor = c;
            tutorialHighlighter.style.borderTopColor = c;
            tutorialHighlighter.style.borderBottomColor = c;
            tutorialHighlighter.style.backgroundColor = new Color(0.98f, 0.78f, 0.25f, alpha * 0.12f);

            if (currentHighlightedElement.resolvedStyle.width > 10f)
            {
                Rect b = currentHighlightedElement.worldBound;
                tutorialHighlighter.style.left = b.x - 4f;
                tutorialHighlighter.style.top = b.y - 4f;
                tutorialHighlighter.style.width = b.width + 8f;
                tutorialHighlighter.style.height = b.height + 8f;
                if (tutorialHighlighter.style.display != DisplayStyle.Flex)
                {
                    tutorialHighlighter.style.display = DisplayStyle.Flex;
                    tutorialHighlighter.BringToFront();
                }
            }
            else
            {
                tutorialHighlighter.style.display = DisplayStyle.None;
            }
        }

        private void HideTutorialAll()
        {
            if (tutorialWelcomeModal != null)
            {
                Hide(tutorialWelcomeModal);
                tutorialWelcomeModal.style.display = DisplayStyle.None;
            }
            if (tutorialGuideCard != null)
            {
                Hide(tutorialGuideCard);
                tutorialGuideCard.style.display = DisplayStyle.None;
            }
            HideHighlighter();
        }

        public void UpdateTutorialLocalization()
        {
            if (tutorialWelcomeTitle != null) tutorialWelcomeTitle.text = Localization.T("tutorial.welcome.title");
            if (tutorialWelcomeSubtitle != null)
            {
                string shipName = controller != null && controller.State != null && !string.IsNullOrEmpty(controller.State.ShipName)
                    ? controller.State.ShipName
                    : Localization.T("ui.ship_default_name");
                tutorialWelcomeSubtitle.text = Localization.T("tutorial.welcome.subtitle", shipName);
            }
            if (tutorialWelcomeDesc != null) tutorialWelcomeDesc.text = Localization.T("tutorial.welcome.desc");
            if (tutorialWelcomeBtnStart != null) tutorialWelcomeBtnStart.text = Localization.T("tutorial.welcome.start");
            if (tutorialWelcomeBtnSkip != null) tutorialWelcomeBtnSkip.text = Localization.T("tutorial.welcome.skip");

            Button helpBtnTutorial = root != null ? root.Q<Button>("help-btn-tutorial") : null;
            if (helpBtnTutorial != null) helpBtnTutorial.text = Localization.T("tutorial.menu.restart");

            if (controller != null && controller.State != null && controller.State.IsTutorialActive)
            {
                UpdateTutorialStepContent(controller.State.CurrentTutorialStep);
            }
        }

        #endregion

        #region User Actions & Reactive Hooks

        private void OnTutorialWelcomeStartClicked()
        {
            if (controller == null || controller.State == null) return;
            controller.SimulationTime?.SetPausedByModal(false);
            Hide(tutorialWelcomeModal);
            if (tutorialWelcomeModal != null)
                tutorialWelcomeModal.style.display = DisplayStyle.None;
            TutorialSystem.StartTutorial(controller.State);
            controller.AddLog(Localization.T("tutorial.welcome.title"));
            Refresh();
        }

        private void OnTutorialWelcomeSkipClicked()
        {
            if (controller == null || controller.State == null) return;
            controller.SimulationTime?.SetPausedByModal(false);
            Hide(tutorialWelcomeModal);
            if (tutorialWelcomeModal != null)
                tutorialWelcomeModal.style.display = DisplayStyle.None;
            TutorialSystem.SkipTutorial(controller.State);
            Refresh();
        }

        private void OnTutorialNextClicked()
        {
            if (controller == null || controller.State == null) return;
            if (!TutorialSystem.CanAdvanceFromObjective(controller.State))
                return;

            TutorialStepId next = TutorialSystem.NextStep(controller.State);
            if (next == TutorialStepId.Completed)
            {
                controller.AddLog(Localization.T("tutorial.completed.toast"));
            }
            Refresh();
        }

        private void OnTutorialSkipClicked()
        {
            if (controller == null || controller.State == null) return;
            TutorialSystem.SkipTutorial(controller.State);
            Refresh();
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador cambia la velocidad del reloj o pausa.
        /// </summary>
        public void NotifyTutorialSpeedChanged()
        {
            if (controller == null || controller.State == null) return;
            if (TutorialSystem.TryTriggerReactiveAction(controller.State, TutorialStepId.TopBarAndClock))
            {
                Refresh();
            }
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador interactúa con la cámara (zoom o pan).
        /// </summary>
        public void NotifyTutorialCameraMoved()
        {
            if (controller == null || controller.State == null) return;
            if (TutorialSystem.TryTriggerReactiveAction(controller.State, TutorialStepId.CameraAndViews))
            {
                Refresh();
            }
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador selecciona un tripulante en cubierta o abre su ficha.
        /// </summary>
        public void NotifyTutorialCrewSelected()
        {
            if (controller == null || controller.State == null) return;
            if (TutorialSystem.TryTriggerReactiveAction(controller.State, TutorialStepId.CrewAndShiftStats))
            {
                Refresh();
            }
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador interactúa con la cola de prioridades autónomas.
        /// </summary>
        public void NotifyTutorialJobsAction()
        {
            if (controller == null || controller.State == null) return;
            Refresh();
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador examina o interactúa con una sala de la nave.
        /// </summary>
        public void NotifyTutorialRoomInspected()
        {
            if (controller == null || controller.State == null) return;
            Refresh();
        }

        /// <summary>
        /// Disparador reactivo cuando el jugador abre la carta náutica (mapa).
        /// </summary>
        public void NotifyTutorialMapOpened()
        {
            if (controller == null || controller.State == null) return;
            if (TutorialSystem.TryTriggerReactiveAction(controller.State, TutorialStepId.MapAndWinds))
            {
                Refresh();
            }
        }

        #endregion
    }
}
