using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Controlador principal de la interfaz UI Toolkit en tiempo real.
    /// Gestiona HUD, tripulantes, salas, mapa de vientos, eventos y modales de juego.
    /// </summary>
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, null, null, "Phase1UIController")]
    public partial class GameUIController : MonoBehaviour
    {
        [Header("Referencias UI Toolkit")]
        public UIDocument document;
        public VisualTreeAsset roomSlotTemplate;
        public VisualTreeAsset crewCardTemplate;
        public VisualTreeAsset crewTokenTemplate;
        public VisualTreeAsset buildRowTemplate;

        private GameController controller;
        private GameDatabase database;
        private GameBootstrap bootstrap;
        private ShipLayout layout;
        private VisualElement root;

        private Button advanceButton;
        private Button restButton;
        private Button unassignButton;
        private Button debugButton;
        private Button carnetButton;
        private Button relationsButton;
        private Button mapButton;
        private Button helpButton;

        private VisualElement shipElement;
        private VisualElement roomLayer;
        private VisualElement crewDeck;
        private VisualElement crewBehindSails;
        private VisualElement crewCardsContainer;
        private VisualElement buildRowsContainer;

        private Button carnetCustomizeButton;

        private VisualElement skyElement;
        private VisualElement skyBgTrack;
        private VisualElement skyBgTile0;
        private VisualElement skyBgTile1;
        private VisualElement skyDeepTrack;
        private VisualElement skyDeepTile0;
        private VisualElement skyDeepTile1;
        private VisualElement skyForeTrack;
        private VisualElement skyForeTile0;
        private VisualElement skyForeTile1;
        private float skyBgScrollX = 0f;
        private float skyDeepScrollX = 0f;
        private float skyForeScrollX = 0f;
        private VisualElement cloudShadowsContainer;
        private VisualElement oceanTile0;
        private VisualElement oceanTile1;
        private VisualElement midPrairieTile0;
        private VisualElement midPrairieTile1;
        private VisualElement mountain3Tile0;
        private VisualElement mountain3Tile1;
        private VisualElement mountain2Tile0;
        private VisualElement mountain2Tile1;
        private VisualElement mountain1Tile0;
        private VisualElement mountain1Tile1;
        private VisualElement mistTile0;
        private VisualElement mistTile1;
        private VisualElement groundElement;
        private VisualElement windShiftModal;
        private Label windShiftEyebrow;
        private Label windShiftTitle;
        private Label windShiftName;
        private Label windShiftDesc;
        private Button windShiftClose;


        private bool initialized;
        private int lastObservedLivingCrew = -1;
        private GameState subscribedCrewState;

        private const int RoomCount = 8;
        private const int CrewCardCount = 5;
        private const int BuildRoomCount = 10;
        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;
        private const float MapCanvasWidth = 820f;
        private const float MapCanvasHeight = 500f;
        private const float MapNodeWidth = 48f;
        private const float MapNodeHeight = 48f;
        private const string OnboardingPrefsKey = "ShiftingWinds.OnboardingSeen.v1";

        public void Initialize(GameController gameController, GameDatabase gameDatabase, GameBootstrap gameBootstrap)
        {
            controller = gameController;
            database = gameDatabase;
            if (database != null && database.characterLibrary != null)
                CharacterSpriteGenerator.DefaultLibrary = database.characterLibrary;
            bootstrap = gameBootstrap;
            layout = database.shipLayout;
            PrepareRuntimePanelSettings();

            root = document != null ? document.rootVisualElement : null;
            if (root == null)
            {
                Debug.LogError("[GameUI] UIDocument sin rootVisualElement. Revisa el UIDocument y el PanelSettings.");
                return;
            }

            Localization.Initialize(database.localization);
            ApplySavedLanguagePreference();
            AudioManager.EnsureInstance();
            CacheStaticElements();
            BuildDynamicElements();
            RegisterStaticCallbacks();
            ApplyBackgroundArt();
            ApplyLocalization();
            InitializeCookFishing();
            InitializeTutorialUI();
            InitializeAmbientFauna();

            controller.StateChanged += Refresh;
            Localization.LanguageChanged += OnLanguageChanged;
            SaveSystem.OnGameSaved += OnGameSavedHandler;
            initialized = true;

            // Iniciar en la Pantalla de Inicio cinemática con vista exterior de la nave y tripulación patrullando
            isMainMenuActive = true;
            root.AddToClassList("in-main-menu");
            ShowMainMenuOverlay();

            targetElevation = 0f;
            cameraElevation = 0f;
            exteriorHullOpacity = 0f;
            ApplyMainMenuFraming(true);
            currentPanOffset = targetPanOffset;

            Refresh();
            InitializeExpeditionRopes();
            RefreshMainMenu();
            CheckFirstLaunchLanguageModal();

            EnsureCrewRecruitedSubscription();
        }

        private void EnsureCrewRecruitedSubscription()
        {
            GameState current = controller != null ? controller.State : null;
            if (current == subscribedCrewState)
                return;

            if (subscribedCrewState != null)
                subscribedCrewState.OnCrewRecruited -= OnCrewRecruitedHandler;

            subscribedCrewState = current;
            if (subscribedCrewState != null)
                subscribedCrewState.OnCrewRecruited += OnCrewRecruitedHandler;
        }

        private void OnDestroy()
        {
            if (controller != null)
                controller.StateChanged -= Refresh;

            if (subscribedCrewState != null)
            {
                subscribedCrewState.OnCrewRecruited -= OnCrewRecruitedHandler;
                subscribedCrewState = null;
            }

            Localization.LanguageChanged -= OnLanguageChanged;
            SaveSystem.OnGameSaved -= OnGameSavedHandler;
            CloudSpriteGenerator.ClearCache();
            CleanupCharacterCustomizationVisuals();
            HideAllFishingVisuals();
            DisposeTutorialUI();
            CleanupTopBarHUD();
            CleanupAmbientFauna();
            CleanupExpeditionCinematicVisuals();
            CleanupFurledSails();
        }

        private void OnLanguageChanged()
        {
            ApplyLocalization();
            if (IsOpen(mapModal))
                RefreshMap();
            Refresh();
        }

        private void Update()
        {
            if (!initialized)
                return;

            float dt = Time.deltaTime;
            float simSpeed = (controller != null && !isMainMenuActive) ? controller.SpeedMultiplier : 1f;
            float simDt = dt * simSpeed;
            TickTooltipSuppression();
            bool isTransitionPaused = controller != null && controller.SimulationTime != null
                && (controller.SimulationTime.IsPausedByModal || controller.SimulationTime.CurrentSpeed == SimulationSpeed.Paused);
            UpdateTravelTransitions(isTransitionPaused ? 0f : dt);
            AnimateEnvironment(simDt, dt);
            UpdateSailsAnimation(simDt, dt);
            CheckShipArtInspectorUpdate();
            AnimateTokens(simDt);
            UpdateExpeditionRopes(simDt > 0f ? simDt : dt);
            UpdateExpeditionCinematic(dt);
            UpdateTutorialHighlighterPulse(dt);
            UpdateAmbientFauna(simDt, dt);
            UpdateCreditsRoll(Time.unscaledDeltaTime);

            MusicTrack desiredTrack = isMainMenuActive
                ? MusicTrack.MainMenu
                : (IsExpeditionCinematicActive ? MusicTrack.Expedition : MusicTrack.Gameplay);
            AudioManager.SetMusicTrack(desiredTrack);

            if (!isMainMenuActive && controller != null && controller.State != null)
            {
                if (Time.unscaledTime - lastTopBarFrameUpdate >= 0.25f)
                {
                    lastTopBarFrameUpdate = Time.unscaledTime;
                    UpdateTopBarHUD(controller.State);
                }

                // Progreso de reparación en tiempo real: el operario camina hasta la sala,
                // se queda allí y la barra de avería avanza mientras trabaja.
                if (roomSlots != null && Time.unscaledTime - lastRepairVisualsFrameUpdate >= 0.25f)
                {
                    lastRepairVisualsFrameUpdate = Time.unscaledTime;
                    for (int i = 0; i < roomSlots.Count; i++)
                        roomSlots[i]?.RefreshRepairVisuals(controller.State);
                }
                if (controller.HasPendingEvent && !IsOpen(eventModal) && !IsRopeAscentActive() && !IsExpeditionCinematicActive)
                {
                    UpdateEventModal(controller.State);
                }
                if (IsOpen(mapModal) && controller.State.Map != null)
                {
                    if (controller.State.Map.Travel != null)
                    {
                        // Reconstruir el mapa entero cada segundo durante el viaje genera
                        // cientos de elementos UI y churn de memoria en WebGL. La cuenta
                        // atrás solo necesita actualizar los textos de estado.
                        int travelSec = Mathf.CeilToInt(Mathf.Max(0f, controller.State.Map.Travel.RemainingSeconds));
                        if (travelSec != lastMapTravelCountdownSec)
                        {
                            lastMapTravelCountdownSec = travelSec;
                            RefreshMapStatusOnly(controller.State);
                        }
                    }
                    else
                    {
                        lastMapTravelCountdownSec = -1;
                        if (controller.State.Map.Expedition != null)
                        {
                            int expSec = Mathf.CeilToInt(controller.State.Map.Expedition.RemainingSeconds);
                            if (expSec != lastMapExpeditionCountdownSec)
                            {
                                lastMapExpeditionCountdownSec = expSec;
                                RefreshMapStatusOnly(controller.State);
                            }
                        }
                    }
                }
                if (controller.SelectedCrew != null && crewInspectorDrawer != null && !crewInspectorDrawer.ClassListContains("hidden") &&
                    Time.unscaledTime - lastCrewInspectorFrameUpdate >= 0.25f)
                {
                    lastCrewInspectorFrameUpdate = Time.unscaledTime;
                    UpdateCrewInspector(controller.SelectedCrew, true);
                }
            }

            if (pauseToastTimer > 0f)
            {
                pauseToastTimer -= dt;
                if (pauseToastTimer <= 0f && pauseToast != null)
                {
                    pauseToast.AddToClassList("hidden");
                }
            }

            if (autosaveToastTimer > 0f)
            {
                autosaveToastTimer -= dt;
                if (autosaveToastTimer <= 0f && autosaveToast != null)
                {
                    autosaveToast.AddToClassList("hidden");
                    autosaveToast.style.display = DisplayStyle.None;
                }
            }

            if (slotsToastTimer > 0f)
            {
                slotsToastTimer -= dt;
                if (slotsToastTimer <= 0f && slotsFeedbackToast != null)
                {
                    slotsFeedbackToast.AddToClassList("hidden");
                }
            }

            if (logToastTimer > 0f)
            {
                logToastTimer -= dt;
                if (logToastTimer <= 0f && logToast != null)
                {
                    logToast.AddToClassList("hidden");
                }
            }

            if (isMainMenuActive)
            {
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    if (IsOpen(slotsModal))
                        HideSlotsModal();
                    else if (IsOpen(settingsModal))
                        HideSettingsModal();
                }
                return;
            }

            if (Keyboard.current == null)
                return;

            // Mientras hay un evento pendiente o la cinemática de expedición activa, el modal manda:
            // no se abren otras ventanas ni se avanza el turno con atajos.
            if (IsExpeditionCinematicActive || ropePhase == ExpeditionRopePhase.Descending)
                return;

            if (controller != null && controller.HasPendingEvent)
                return;

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                if (controller.State != null && !controller.State.IsGameOver)
                    ToggleDebug();
            }

            bool isTyping = root != null && root.focusController != null && root.focusController.focusedElement is TextField;

            if (!isTyping && Keyboard.current.pKey.wasPressedThisFrame)
            {
                if (IsOpen(pauseModal))
                    HidePauseMenu();
                else if (!IsAnyModalOpen() && !IsOpen(embarkModal) && !IsOpen(gameOverModal))
                    TogglePauseMenu();
            }

            if (!IsAnyModalOpen() && !isTyping)
            {
                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    controller.ToggleSimulationPause();
                    NotifyTutorialSpeedChanged();
                }
                else if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame)
                {
                    controller.SetSimulationSpeed(SimulationSpeed.Normal);
                    NotifyTutorialSpeedChanged();
                }
                else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame)
                {
                    controller.SetSimulationSpeed(SimulationSpeed.Fast);
                    NotifyTutorialSpeedChanged();
                }
                else if (Keyboard.current.numpadPlusKey.wasPressedThisFrame || Keyboard.current.pageUpKey.wasPressedThisFrame)
                    AdjustZoom(0.12f);
                else if (Keyboard.current.numpadMinusKey.wasPressedThisFrame || Keyboard.current.pageDownKey.wasPressedThisFrame)
                    AdjustZoom(-0.12f);
                else if (Keyboard.current.numpad0Key.wasPressedThisFrame || Keyboard.current.digit0Key.wasPressedThisFrame)
                    ResetCameraView();
                else if (Keyboard.current.xKey.wasPressedThisFrame)
                    ToggleViewMode();
                else if (Keyboard.current.bKey.wasPressedThisFrame)
                {
                    isBuildModeActive = !isBuildModeActive;
                    roomLayer?.EnableInClassList("build-mode-active", isBuildModeActive);
                }

                // Panning con teclado (WASD o Flechas de dirección)
                Vector2 keyPan = Vector2.zero;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                    keyPan.x += 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                    keyPan.x -= 1f;
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                    keyPan.y += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                    keyPan.y -= 1f;

                if (keyPan.sqrMagnitude > 0.001f)
                {
                    float panSpeed = 650f * dt / Mathf.Max(0.5f, currentZoom);
                    targetPanOffset += keyPan * panSpeed;
                    targetPanOffset.x = Mathf.Clamp(targetPanOffset.x, -MaxPanX, MaxPanX);
                    targetPanOffset.y = Mathf.Clamp(targetPanOffset.y, -MaxPanY, MaxPanY);
                    NotifyTutorialCameraMoved();
                }
            }

#if UNITY_EDITOR
            if (!isMainMenuActive && Keyboard.current.f9Key.wasPressedThisFrame)
            {
                controller?.ForceDefeatDebug();
            }
#endif

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (IsOpen(creditsOverlay))
                    CloseCreditsOverlay();
                else if (IsOpen(settingsModal))
                    HideSettingsModal();
                else if (IsOpen(helpModal))
                    HideHelp();
                else if (IsOpen(lootModal))
                    CancelLoot();
                else if (IsOpen(mapModal))
                    HideMap();
                else if (IsOpen(relationsModal))
                    HideRelations();
                else if (IsOpen(masteryModal))
                    HideMastery();
                else if (IsOpen(carnetModal))
                    HideCarnet();
                else if (IsOpen(buildModal))
                    HideBuild();
                else if (IsOpen(characterEditorModal))
                    CancelCharacterEditor();
                else if (IsOpen(customPromptModal))
                    SkipCustomPrompt();
                else if (IsOpen(debugModal))
                    HideDebug();
            }
        }

        private void Refresh()
        {
            if (!initialized || controller == null || controller.State == null)
                return;

            EnsureCrewRecruitedSubscription();
            GameState state = controller.State;

            if (lastObservedLivingCrew >= 0 && state.LivingCrewCount < lastObservedLivingCrew)
                AudioManager.PlayCrewDeath();
            lastObservedLivingCrew = state.LivingCrewCount;

            UpdateTopBarHUD(state);

            for (int i = 0; i < crewCards.Count; i++)
            {
                CrewMember crew = i < state.Crew.Count ? state.Crew[i] : null;
                crewCards[i].SetCrew(crew, crew != null && crew == controller.SelectedCrew);
            }

            UpdateCrewTokens(state);

            for (int i = 0; i < roomSlots.Count; i++)
            {
                RoomState room = state.Rooms[roomSlots[i].SlotIndex];
                roomSlots[i].SetRoom(room, state);
            }

            if (stationHelmCap != null && state.ExteriorHelm != null)
            {
                stationHelmCap.text = FormatCapacityDots(state.ExteriorHelm.Workers.Count, state.ExteriorHelm.Capacity);
                stationHelmBadge?.EnableInClassList("full", state.ExteriorHelm.IsFull);
            }
            if (stationMastCap != null && state.MastStation != null)
            {
                stationMastCap.text = FormatCapacityDots(state.MastStation.Workers.Count, state.MastStation.Capacity);
                stationMastBadge?.EnableInClassList("full", state.MastStation.IsFull);
            }
            if (stationVigiaCap != null && state.CrowNestStation != null)
            {
                stationVigiaCap.text = FormatCapacityDots(state.CrowNestStation.Workers.Count, state.CrowNestStation.Capacity);
                stationVigiaBadge?.EnableInClassList("full", state.CrowNestStation.IsFull);
            }

            bool gameOver = state.IsGameOver;
            bool pendingEvent = controller.HasPendingEvent;
            bool interactable = !gameOver && !pendingEvent && !IsExpeditionCinematicActive && ropePhase != ExpeditionRopePhase.Descending;
            bool hasSelection = controller.SelectedCrew != null && interactable;

            advanceButton.SetEnabled(interactable);
            restButton.SetEnabled(hasSelection);
            unassignButton.SetEnabled(hasSelection && controller.SelectedCrew.AssignedRoom != null);
            debugButton.SetEnabled(interactable);
            carnetButton.SetEnabled(hasSelection);
            relationsButton.SetEnabled(interactable);
            mapButton.SetEnabled(interactable);
            helpButton.SetEnabled(interactable);

            UpdateCrewInspector(controller.SelectedCrew, hasSelection);

            UpdateLog();
            UpdateEventModal(state);
            UpdateGameOver(state);
            UpdateEnvironment(state);
            CheckWindShiftModal(state);
            UpdateTutorialStepUI();

            if (IsOpen(buildModal))
                RefreshBuildModal();

            if (IsOpen(carnetModal))
                RefreshCarnet();

            if (IsOpen(relationsModal))
                RefreshRelations();

            if (IsOpen(masteryModal))
                RefreshMastery();

            if (IsOpen(mapModal))
                RefreshMapIfStructureChanged(state);

            if (IsOpen(lootModal))
                RefreshLootModal();

            if (!isMainMenuActive && !IsOpen(embarkModal) && !IsOpen(eventModal) && !IsExpeditionCinematicActive && !IsRopeAscentActive())
                CheckPendingCustomization();
        }

        public static string FormatCapacityDots(int current, int max)
        {
            if (max <= 0) return string.Empty;
            StringBuilder sb = new StringBuilder(max);
            for (int i = 0; i < max; i++)
            {
                sb.Append(i < current ? '●' : '○');
            }
            return sb.ToString();
        }

        private Vector2 ShipSize => layout != null && layout.shipUiSize.x > 1f && layout.shipUiSize.y > 1f
            ? layout.shipUiSize
            : new Vector2(1200f, 892f);

        private Vector2 RoomSize => layout != null && layout.roomUiSize.x > 1f && layout.roomUiSize.y > 1f
            ? layout.roomUiSize
            : new Vector2(149f, 77f);

        private Vector2 TokenSize => layout != null && layout.crewTokenUiSize.x > 1f && layout.crewTokenUiSize.y > 1f
            ? layout.crewTokenUiSize
            : new Vector2(27f, 46f);

        private static VisualElement InstantiateRoot(VisualTreeAsset asset, string expectedClass)
        {
            if (asset == null)
            {
                Debug.LogError("[GameUI] Falta una plantilla UXML en GameUIController.");
                return new VisualElement();
            }

            VisualElement instance = asset.Instantiate();
            if (instance.ClassListContains(expectedClass))
                return instance;

            if (instance.childCount > 0 && instance[0].ClassListContains(expectedClass))
                return instance[0];

            return instance;
        }

        private static void Show(VisualElement modal)
        {
            if (modal != null)
                modal.RemoveFromClassList("hidden");
        }

        private static void Hide(VisualElement modal)
        {
            if (modal != null)
                modal.AddToClassList("hidden");
        }

        private static bool IsOpen(VisualElement modal)
        {
            return modal != null && !modal.ClassListContains("hidden");
        }

        internal static void SetBar(VisualElement fill, Label valueLabel, float value)
        {
            if (fill != null)
            {
                fill.style.width = Length.Percent(Mathf.Clamp(value, 0f, 100f));
                if (value < 25f)
                    fill.AddToClassList("low");
                else
                    fill.RemoveFromClassList("low");
            }

            if (valueLabel != null)
                valueLabel.text = value.ToString("0");
        }

        internal static Color GetContrastColor(Color background)
        {
            float luminance = 0.299f * background.r + 0.587f * background.g + 0.114f * background.b;
            return luminance > 0.55f ? new Color(0.10f, 0.10f, 0.10f, 1f) : Color.white;
        }

        internal static void SetChildrenPickingIgnore(VisualElement element)
        {
            foreach (VisualElement child in element.Children())
            {
                child.pickingMode = PickingMode.Ignore;
                SetChildrenPickingIgnore(child);
            }
        }

        #region Universal Tooltips

        internal static string GetRoomIcon(RoomType type)
        {
            return string.Empty;
        }

        #endregion
    }

    /// <summary>
    /// Alias de compatibilidad retroactiva para scripts o referencias legacy a Phase1UIController.
    /// </summary>
    [Obsolete("Utiliza GameUIController en su lugar.")]
    public class Phase1UIController : GameUIController { }
}
