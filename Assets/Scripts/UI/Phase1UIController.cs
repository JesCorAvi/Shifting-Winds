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
    /// Controlador de la interfaz UI Toolkit. El árbol visual vive en
    /// Assets/UI/Phase1.uxml y los estilos en Phase1.uss; aquí solo se enlazan
    /// datos, eventos, relaciones y referencias de arte sustituibles.
    /// </summary>
    public class Phase1UIController : MonoBehaviour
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

        private Label turnLabel;
        private Label foodLabel;
        private Label materialLabel;
        private Label peopleLabel;
        private Label moraleLabel;
        private Label integrityLabel;
        private Label phaseLabel;
        private Label logTitle;
        private Label foodValue;
        private Label materialValue;
        private Label peopleValue;
        private Label moraleValue;
        private Label integrityValue;
        private Label logText;
        private Label helpText;

        private Button advanceButton;
        private Button restButton;
        private Button unassignButton;
        private Button debugButton;
        private Button carnetButton;
        private Button relationsButton;
        private Button mapButton;
        private Button helpButton;

        private Label locationLabel;
        private Label locationValue;
        private Label threatLabel;
        private Label threatValue;

        private VisualElement shipElement;
        private VisualElement roomLayer;
        private VisualElement crewDeck;
        private VisualElement crewCardsContainer;
        private VisualElement buildRowsContainer;

        private VisualElement buildModal;
        private Label buildTitle;
        private Label buildSubtitle;
        private Button buildClose;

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

        private VisualElement debugModal;
        private Label debugTitle;
        private Label debugNote;
        private Button debugClose;
        private Button debugLanguageButton;

        private VisualElement eventModal;
        private Label eventTitle;
        private Label eventCategory;
        private Label eventDescription;
        private Label eventHint;
        private VisualElement eventOptions;
        private VisualElement eventOutcome;
        private Label eventOutcomeHeading;
        private Label eventOutcomeText;
        private Label eventEffectsHeading;
        private Label eventOutcomeEffects;
        private Button eventContinue;

        private VisualElement relationsModal;
        private Label relationsTitle;
        private Label relationsSubtitle;
        private VisualElement relationsRows;
        private Button relationsClose;
        private Button relationsCloseBottom;

        private VisualElement mapModal;
        private Label mapTitle;
        private Label mapSubtitle;
        private Label mapStatus;
        private VisualElement mapCanvas;
        private Label mapNodeName;
        private Label mapNodeDesc;
        private Label mapNodeInfo;
        private Label mapRoutesTitle;
        private VisualElement mapRoutes;
        private Button mapSail;
        private Button mapLoot;
        private Button mapTakeoff;
        private Button mapClose;
        private Button mapCloseBottom;

        private VisualElement mapTooltip;
        private Label mapTooltipIcon;
        private Image mapTooltipSprite;
        private Label mapTooltipName;
        private Label mapTooltipBiome;
        private Label mapTooltipDesc;
        private Label mapTooltipLoot;
        private Label mapTooltipTravel;

        private VisualElement lootModal;
        private Label lootTitle;
        private Label lootNode;
        private Label lootInfo;
        private Label lootHint;
        private Label lootSelected;
        private VisualElement lootRows;
        private Button lootConfirm;
        private Button lootCancel;
        private Button lootClose;

        private VisualElement helpModal;
        private Label helpTitle;
        private Label helpSubtitle;
        private Label helpBody;
        private Button helpClose;
        private Button helpCloseBottom;

        private VisualElement gameOverModal;
        private Label gameOverTitle;
        private Label gameOverReason;
        private Label gameOverTurns;
        private Label gameOverSummaryTitle;
        private Label gameOverStats;
        private Label gameOverScore;
        private Label gameOverRecord;
        private Button restartButton;

        // Modal de Pregunta de Personalización 
        private VisualElement customPromptModal;
        private VisualElement customPromptAvatarBox;
        private Image customPromptAvatar;
        private Label customPromptTitle;
        private Label customPromptName;
        private Label customPromptSubtitle;
        private Button customPromptSkip;
        private Button customPromptEdit;
        private CrewMember currentPromptCrew;

        // Editor Completo de Personajes 
        private VisualElement characterEditorModal;
        private Label charEditorTitle;
        private Button charEditorClose;
        private VisualElement charEditorPortraitBox;
        private Image charEditorPortrait;
        private Image charEditorToken;
        private Label charEditorPreviewName;
        private Label charEditorPreviewRole;
        private Label charEditorTokenHint;
        private Label charEditorSecIdentity;
        private Label charEditorLblFirstName;
        private Label charEditorLblSurname;
        private Label charEditorSecBody;
        private Label charEditorLblBody;
        private Label charEditorLblSkinTone;
        private Label charEditorSecHair;
        private Label charEditorLblHairStyle;
        private Label charEditorLblHairColor;
        private Label charEditorLblFacialHair;
        private Label charEditorSecFace;
        private Label charEditorLblFaceDetail;
        private Label charEditorSecOutfit;
        private Label charEditorLblOutfit;
        private Label charEditorLblCloth1;
        private Label charEditorLblCloth2;
        private Button charEditorRandomAll;
        private Button charEditorRandomName;
        private Button charEditorReset;
        private TextField charEditorFirstName;
        private TextField charEditorSurname;

        private Button charEditorBodyPrev;
        private Button charEditorBodyNext;
        private Label charEditorBodyLabel;
        private VisualElement charEditorSkinTones;

        private Button charEditorHairPrev;
        private Button charEditorHairNext;
        private Label charEditorHairLabel;
        private VisualElement charEditorHairColors;

        private Button charEditorBeardPrev;
        private Button charEditorBeardNext;
        private Label charEditorBeardLabel;

        private Button charEditorDetailPrev;
        private Button charEditorDetailNext;
        private Label charEditorDetailLabel;

        private Button charEditorOutfitPrev;
        private Button charEditorOutfitNext;
        private Label charEditorOutfitLabel;
        private VisualElement charEditorCloth1;
        private VisualElement charEditorCloth2;

        private Button charEditorCancel;
        private Button charEditorSave;
        private Button carnetCustomizeButton;

        // Estado de edición
        private CrewMember editingCrew;
        private CrewAppearance workingAppearance;
        private bool isEditingFromPrompt;

        // Modal de Expedición Inicial (Preparar Nave y Tripulación Inicial)
        private VisualElement embarkModal;
        private Label embarkTitle;
        private Label embarkSubtitle;
        private Label embarkShipLabel;
        private TextField embarkShipName;
        private Button embarkShipRandom;
        private Button[] embarkTabs = new Button[3];
        private Image[] embarkTabImgs = new Image[3];
        private Label[] embarkTabNames = new Label[3];
        private Label[] embarkTabTraits = new Label[3];

        private Image embarkPreviewPortrait;
        private Image embarkPreviewToken;
        private Label embarkPreviewName;
        private Label embarkPreviewTraits;
        private Label embarkTokenHint;
        private Button embarkRandomAll;
        private Button embarkRandomName;

        private Label embarkSecIdentity;
        private Label embarkLblFirstName;
        private TextField embarkFirstName;
        private Label embarkLblSurname;
        private TextField embarkSurname;

        private Label embarkSecTraits;
        private Label embarkTraitsDesc;
        private VisualElement embarkTraitsContainer;

        private Label embarkSecBody;
        private Label embarkLblBody;
        private Button embarkBodyPrev;
        private Label embarkBodyLabel;
        private Button embarkBodyNext;
        private Label embarkLblSkinTone;
        private VisualElement embarkSkinTones;

        private Label embarkSecHair;
        private Label embarkLblHairStyle;
        private Button embarkHairPrev;
        private Label embarkHairLabel;
        private Button embarkHairNext;
        private Label embarkLblHairColor;
        private VisualElement embarkHairColors;
        private Label embarkLblFacialHair;
        private Button embarkBeardPrev;
        private Label embarkBeardLabel;
        private Button embarkBeardNext;

        private Label embarkSecFace;
        private Label embarkLblFaceDetail;
        private Button embarkDetailPrev;
        private Label embarkDetailLabel;
        private Button embarkDetailNext;

        private Label embarkSecOutfit;
        private Label embarkLblOutfit;
        private Button embarkOutfitPrev;
        private Label embarkOutfitLabel;
        private Button embarkOutfitNext;
        private Label embarkLblCloth1;
        private VisualElement embarkCloth1;
        private Label embarkLblCloth2;
        private VisualElement embarkCloth2;

        private Button embarkLaunchBtn;
        private Label shipNameLabel;

        // Capas y elementos de Ambiente, Nubes y Viento
        private class CloudItem
        {
            public VisualElement Element;
            public float X;
            public float Y;
            public float BaseSpeed;
            public float WavePhase;
            public float WaveAmp;
            public float Width;
            public float Height;
            public float ParallaxMult;
            public float TargetOpacity;
            public bool IsWindStreak;
            public bool IsForeground;
            public CloudCategory Category;
        }

        private VisualElement cloudsContainer;
        private VisualElement foreWindContainer;
        private readonly List<CloudItem> cloudItems = new List<CloudItem>();
        private VisualElement shipPropeller;
        private float propellerAngle = 0f;
        private float currentShipFloatingTop = 80f;
        private float currentShipTilt = 0f;

        // Sistema de Cámara, Elevación y Zoom de la Nave
        private float currentZoom = 1.0f;
        private float targetZoom = 1.0f;
        private const float MinZoom = 0.80f;
        private const float MaxZoom = 1.45f;
        private VisualElement zoomControls;
        private Button zoomInBtn;
        private Button zoomOutBtn;
        private Button zoomResetBtn;
        private Button viewToggleBtn;
        private VisualElement shipExteriorCover;
        private VisualElement shipPerspectiveMasts;
        private VisualElement propFlatMast;
        private VisualElement viewModePill;
        private Label viewModeLabel;
        private float cameraElevation = 0f; // 0 = interior nivel de ojo, 1 = exterior elevado
        private float targetElevation = 0f;
        private float exteriorHullOpacity = 0f;
        private float viewPillHideTime = 0f;
        private bool isCurrentlyExteriorView = false;
        private bool isInteriorTooltipActive = false;

        // Capas de Suelo en Vuelo Exterior y Sombra a Gran Altitud
        private VisualElement flightGroundLayer;
        private VisualElement flightGroundTrack;
        private VisualElement flightGroundTile0;
        private VisualElement flightGroundTile1;
        private VisualElement shipGroundShadow;
        private VisualElement lowCloudsContainer;
        private readonly List<CloudItem> lowCloudItems = new List<CloudItem>();
        private float flightGroundScrollX = 0f;

        // Capas Desacopladas del Dirigible (Perspectiva 2.5D Picada)
        private VisualElement shipBalloon;
        private VisualElement shipInteriorHull;

        // Estaciones Exteriores (Timón, Mástil, Vigía)
        private VisualElement exteriorStationsLayer;
        private VisualElement stationHelm;
        private VisualElement stationMast;
        private VisualElement stationVigia;
        private VisualElement stationHelmBadge;
        private VisualElement stationMastBadge;
        private VisualElement stationVigiaBadge;
        private Label stationHelmCap;
        private Label stationMastCap;
        private Label stationVigiaCap;
        private Label stationHelmTitle;
        private Label stationMastTitle;
        private Label stationVigiaTitle;

        // Tooltip Universal
        private VisualElement gameTooltip;
        private Label tooltipIcon;
        private Label tooltipTitle;
        private Label tooltipTag;
        private Label tooltipDesc;
        private Label tooltipEffect;
        private Label tooltipCrew;
        private Label tooltipHint;
        private Label tooltipLblEffect;
        private Label tooltipLblCrew;
        private Sprite cachedEmptyRoomSprite;

        // Panning y navegación de cámara
        private Vector2 currentPanOffset = Vector2.zero;
        private Vector2 targetPanOffset = Vector2.zero;
        private bool isPanningCamera = false;
        private bool hasMovedPan = false;
        private int panPointerId = -1;
        private Vector2 panPointerStart = Vector2.zero;
        private Vector2 panOffsetStart = Vector2.zero;
        private const float MaxPanX = 750f;
        private const float MaxPanY = 400f;

        // Estado de la Expedición Inicial
        private int currentEmbarkIndex = 0;
        private CrewAppearance[] embarkAppearances = new CrewAppearance[3];
        private string[] embarkFirstNames = new string[3];
        private string[] embarkSurnames = new string[3];
        private List<TraitDefinition>[] embarkTraits = new List<TraitDefinition>[3];

        private static readonly string[] RandomShipNamesEs = new string[]
        {
            "Céfiro Errante",
            "Halcón del Viento",
            "Aurora de las Alturas",
            "Espíritu Austral",
            "Vela Sombría",
            "Alondra Plateada",
            "Bruma Dorada",
            "Navegante Celeste",
            "Relámpago Bravo",
            "Gaviota del Alba",
            "Tempestad Errante",
            "Horizonte Infinito"
        };

        private static readonly string[] RandomShipNamesEn = new string[]
        {
            "Wandering Zephyr",
            "Wind Falcon",
            "Celestial Aurora",
            "Southern Spirit",
            "Shadow Sail",
            "Silver Lark",
            "Golden Mist",
            "Sky Voyager",
            "Thunderbolt",
            "Dawn Seagull",
            "Roaming Tempest",
            "Infinite Horizon"
        };

        private static string[] RandomShipNames =>
            Localization.CurrentLanguage == GameLanguage.English ? RandomShipNamesEn : RandomShipNamesEs;

        // Pantalla de Inicio (Main Menu Start Screen)
        private bool isMainMenuActive = true;
        private VisualElement mainMenuOverlay;
        private Label menuBrandIcon;
        private Label menuTitle;
        private Label menuSubtitle;
        private Label menuTagline;
        private Button menuBtnNewGame;
        private Label menuBtnNewText;
        private Label menuBtnNewSub;
        private Button menuBtnContinue;
        private Label menuBtnContinueText;
        private Label menuBtnSaveMeta;
        private Button menuBtnSettings;
        private Label menuBtnSettingsText;
        private Label menuBtnSettingsSub;
        private Button menuBtnQuit;
        private Label menuBtnQuitText;
        private Label menuBtnQuitSub;
        private Label menuVersion;
        private Button menuBtnQuickLang;

        // Modal de Ajustes (Settings)
        private VisualElement settingsModal;
        private Label settingsTitle;
        private Button settingsClose;
        private Button settingsCloseBottom;
        private Label settingsLblLanguage;
        private Button settingsLangEs;
        private Button settingsLangEn;
        private Label settingsLblMaster;
        private Slider settingsSliderMaster;
        private Label settingsValMaster;
        private Label settingsLblMusic;
        private Slider settingsSliderMusic;
        private Label settingsValMusic;
        private Label settingsLblSfx;
        private Slider settingsSliderSfx;
        private Label settingsValSfx;
        private Label settingsLblFullscreen;
        private Toggle settingsToggleFullscreen;
        private Button settingsBtnResetTutorials;
        private Label settingsResetFeedback;

        // Modal de Pausa en Partida (In-Game Pause Modal)
        private VisualElement pauseModal;
        private Label pauseTitle;
        private Label pauseSubtitle;
        private Label pauseToast;
        private Button pauseBtnResume;
        private Button pauseBtnSave;
        private Button pauseBtnLoad;
        private Button pauseBtnSettings;
        private Button pauseBtnMainMenu;
        private Button pauseBtnQuit;
        private Button menuHudBtn;
        private float pauseToastTimer = 0f;

        public enum SlotModalMode
        {
            Load,
            Save,
            ChooseNew
        }

        private SlotModalMode currentSlotMode = SlotModalMode.Load;

        // Ranuras de Guardado (4 Slots)
        private VisualElement slotsModal;
        private Label slotsTitle;
        private Label slotsSubtitle;
        private Label slotsActiveLabel;
        private Label slotsFeedbackToast;
        private Button slotsBtnCloseX;
        private Button slotsBtnCloseBottom;

        private readonly VisualElement[] slotCards = new VisualElement[4];
        private readonly Label[] slotTitles = new Label[4];
        private readonly Label[] slotBadges = new Label[4];
        private readonly Label[] slotDates = new Label[4];
        private readonly Label[] slotShips = new Label[4];
        private readonly Label[] slotMetas = new Label[4];
        private readonly Button[] slotBtnsPrimary = new Button[4];
        private readonly Button[] slotBtnsDelete = new Button[4];

        // Auto-guardado Feedback
        private VisualElement autosaveToast;
        private Label autosaveText;
        private float autosaveToastTimer = 0f;
        private float slotsToastTimer = 0f;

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
        private VisualElement groundElement;
        private VisualElement windShiftModal;
        private Label windShiftEyebrow;
        private Label windShiftTitle;
        private Label windShiftName;
        private Label windShiftDesc;
        private Button windShiftClose;

        private readonly List<RoomSlotUI> roomSlots = new List<RoomSlotUI>();
        private readonly List<CrewCardUI> crewCards = new List<CrewCardUI>();
        private readonly List<CrewTokenUI> crewTokens = new List<CrewTokenUI>();
        private readonly List<BuildRowUI> buildRows = new List<BuildRowUI>();

        // Inspector de Tripulante Flotante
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

        // Log Toast & Drawer
        private VisualElement logToast;
        private Label logToastText;
        private float logToastTimer = 0f;
        private VisualElement logHistoryDrawer;
        private Button logHistoryBtn;
        private Button logHistoryClose;
        private int lastSeenLogCount = 0;

        // Modo Construcción
        private bool isBuildModeActive = false;

        private CrewMember inspectedCrew;
        private int pendingBuildSlot = -1;
        private bool initialized;
        private int selectedMapNode = -1;
        private readonly List<CrewMember> lootSelection = new List<CrewMember>();

        private const int RoomCount = 8;
        private const int CrewCardCount = 5;
        private const int BuildRoomCount = 4;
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

            root = document != null ? document.rootVisualElement : null;
            if (root == null)
            {
                Debug.LogError("[Phase1UI] UIDocument sin rootVisualElement. Revisa el UIDocument y el PanelSettings.");
                return;
            }

            Localization.Initialize(database.localization);
            CacheStaticElements();
            BuildDynamicElements();
            RegisterStaticCallbacks();
            ApplyBackgroundArt();
            ApplyLocalization();

            controller.StateChanged += Refresh;
            Localization.LanguageChanged += OnLanguageChanged;
            SaveSystem.OnGameSaved += OnGameSavedHandler;
            initialized = true;

            // Iniciar en la Pantalla de Inicio cinemática con vista exterior de la nave y tripulación patrullando
            isMainMenuActive = true;
            root.AddToClassList("in-main-menu");
            if (mainMenuOverlay != null)
                mainMenuOverlay.RemoveFromClassList("hidden");

            targetZoom = 0.85f;
            currentZoom = 0.85f;
            targetElevation = 0f;
            cameraElevation = 0f;
            targetPanOffset = new Vector2(170f, 15f);
            currentPanOffset = targetPanOffset;
            exteriorHullOpacity = 0f;

            Refresh();
            RefreshMainMenu();

            if (controller != null && controller.State != null)
            {
                controller.State.OnCrewRecruited += OnCrewRecruitedHandler;
            }
        }

        private void OnDestroy()
        {
            if (controller != null)
                controller.StateChanged -= Refresh;

            Localization.LanguageChanged -= OnLanguageChanged;
            SaveSystem.OnGameSaved -= OnGameSavedHandler;
            CloudSpriteGenerator.ClearCache();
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
            AnimateEnvironment(dt);
            AnimateTokens(dt);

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

            // Mientras hay un evento pendiente, el modal manda: no se abren
            // otras ventanas ni se avanza el turno con atajos.
            if (controller != null && controller.HasPendingEvent)
                return;

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                if (controller.State != null && !controller.State.IsGameOver)
                    ToggleDebug();
            }

            bool isTyping = root != null && root.focusController != null && root.focusController.focusedElement is TextField;

            if (!IsAnyModalOpen() && !isTyping)
            {
                if (Keyboard.current.numpadPlusKey.wasPressedThisFrame || Keyboard.current.pageUpKey.wasPressedThisFrame)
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
                }
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (IsOpen(settingsModal))
                    HideSettingsModal();
                else if (IsOpen(pauseModal))
                    HidePauseMenu();
                else if (IsOpen(helpModal))
                    HideHelp();
                else if (IsOpen(lootModal))
                    CancelLoot();
                else if (IsOpen(mapModal))
                    HideMap();
                else if (IsOpen(relationsModal))
                    HideRelations();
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
                else if (!IsOpen(embarkModal) && !IsOpen(gameOverModal))
                {
                    TogglePauseMenu();
                }
            }
        }

        private void CacheStaticElements()
        {
            turnLabel = root.Q<Label>("turn-label");
            foodLabel = root.Q<Label>("food-label");
            materialLabel = root.Q<Label>("material-label");
            peopleLabel = root.Q<Label>("people-label");
            moraleLabel = root.Q<Label>("morale-label");
            integrityLabel = root.Q<Label>("integrity-label");
            phaseLabel = root.Q<Label>("phase-label");
            logTitle = root.Q<Label>("log-title");
            foodValue = root.Q<Label>("food-value");
            materialValue = root.Q<Label>("material-value");
            peopleValue = root.Q<Label>("people-value");
            moraleValue = root.Q<Label>("morale-value");
            integrityValue = root.Q<Label>("integrity-value");
            locationLabel = root.Q<Label>("location-label");
            locationValue = root.Q<Label>("location-value");
            threatLabel = root.Q<Label>("threat-label");
            threatValue = root.Q<Label>("threat-value");
            logText = root.Q<Label>("log-text");
            helpText = root.Q<Label>("help-text");

            advanceButton = root.Q<Button>("advance-button");
            restButton = root.Q<Button>("rest-button");
            unassignButton = root.Q<Button>("unassign-button");
            debugButton = root.Q<Button>("debug-button");
            carnetButton = root.Q<Button>("carnet-button");
            relationsButton = root.Q<Button>("relations-button");
            mapButton = root.Q<Button>("map-button");
            helpButton = root.Q<Button>("help-button");

            // Inspector de Tripulante Flotante
            crewInspectorDrawer = root.Q<VisualElement>("crew-inspector-drawer");
            inspectorPortraitBox = root.Q<VisualElement>("inspector-portrait-box");
            inspectorPortrait = root.Q<Image>("inspector-portrait");
            inspectorInitials = root.Q<Label>("inspector-initials");
            inspectorName = root.Q<Label>("inspector-name");
            inspectorAssignment = root.Q<Label>("inspector-assignment");
            inspectorClose = root.Q<Button>("inspector-close");
            if (inspectorClose != null)
                inspectorClose.clicked += () => controller.SelectCrew(null);

            inspectorStatS = root.Q<Label>("inspector-stat-s");
            inspectorStatH = root.Q<Label>("inspector-stat-h");
            inspectorStatI = root.Q<Label>("inspector-stat-i");
            inspectorStatF = root.Q<Label>("inspector-stat-f");
            inspectorStatT = root.Q<Label>("inspector-stat-t");
            inspectorHungerLabel = root.Q<Label>("inspector-hunger-label");
            inspectorEnergyLabel = root.Q<Label>("inspector-energy-label");
            inspectorMoraleLabel = root.Q<Label>("inspector-morale-label");
            inspectorHealthLabel = root.Q<Label>("inspector-health-label");
            inspectorHungerFill = root.Q<VisualElement>("inspector-hunger-fill");
            inspectorEnergyFill = root.Q<VisualElement>("inspector-energy-fill");
            inspectorMoraleFill = root.Q<VisualElement>("inspector-morale-fill");
            inspectorHealthFill = root.Q<VisualElement>("inspector-health-fill");
            inspectorHungerVal = root.Q<Label>("inspector-hunger-val");
            inspectorEnergyVal = root.Q<Label>("inspector-energy-val");
            inspectorMoraleVal = root.Q<Label>("inspector-morale-val");
            inspectorHealthVal = root.Q<Label>("inspector-health-val");

            // Log Toast & History Drawer
            logToast = root.Q<VisualElement>("log-toast");
            logToastText = root.Q<Label>("log-toast-text");
            logHistoryDrawer = root.Q<VisualElement>("log-history-drawer");
            logHistoryBtn = root.Q<Button>("log-history-btn");
            logHistoryClose = root.Q<Button>("log-history-close");

            if (logHistoryBtn != null)
            {
                logHistoryBtn.clicked += () => {
                    if (logHistoryDrawer != null)
                        logHistoryDrawer.ToggleInClassList("hidden");
                };
            }
            if (logHistoryClose != null)
            {
                logHistoryClose.clicked += () => logHistoryDrawer?.AddToClassList("hidden");
            }
            if (logToast != null)
            {
                logToast.RegisterCallback<ClickEvent>(evt => {
                    logToast.AddToClassList("hidden");
                    logHistoryDrawer?.RemoveFromClassList("hidden");
                });
            }

            // Picking Mode seguro en wrappers
            VisualElement topBarEl = root.Q<VisualElement>("top-bar");
            if (topBarEl != null) topBarEl.pickingMode = PickingMode.Ignore;
            VisualElement bottomBarEl = root.Q<VisualElement>("bottom-bar");
            if (bottomBarEl != null) bottomBarEl.pickingMode = PickingMode.Ignore;
            VisualElement crewDockEl = root.Q<VisualElement>("crew-dock");
            if (crewDockEl != null) crewDockEl.pickingMode = PickingMode.Ignore;
            VisualElement navDockEl = root.Q<VisualElement>("nav-dock");
            if (navDockEl != null) navDockEl.pickingMode = PickingMode.Ignore;

            shipElement = root.Q<VisualElement>("ship");
            shipPropeller = root.Q<VisualElement>("ship-propeller");
            if (shipPropeller != null)
            {
                shipPropeller.pickingMode = PickingMode.Ignore;
                shipPropeller.style.backgroundImage = new StyleBackground(CloudSpriteGenerator.Propeller);
            }
            shipBalloon = root.Q<VisualElement>("ship-balloon");
            if (shipBalloon != null)
            {
                shipBalloon.pickingMode = PickingMode.Ignore;
                if (database != null && database.shipBalloonSprite != null)
                    shipBalloon.style.backgroundImage = new StyleBackground(database.shipBalloonSprite);
            }

            shipInteriorHull = root.Q<VisualElement>("ship-interior-hull");
            if (shipInteriorHull != null)
            {
                shipInteriorHull.pickingMode = PickingMode.Ignore;
                if (database != null && database.shipInteriorHullSprite != null)
                    shipInteriorHull.style.backgroundImage = new StyleBackground(database.shipInteriorHullSprite);
            }

            roomLayer = root.Q<VisualElement>("room-layer");
            shipExteriorCover = root.Q<VisualElement>("ship-exterior-cover");
            if (shipExteriorCover != null)
            {
                shipExteriorCover.pickingMode = PickingMode.Ignore;
                Sprite coverSprite = database != null 
                    ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                    : null;
                if (coverSprite != null)
                    shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);
            }

            shipPerspectiveMasts = root.Q<VisualElement>("ship-perspective-masts");
            if (shipPerspectiveMasts != null)
            {
                shipPerspectiveMasts.pickingMode = PickingMode.Ignore;
                if (database != null && database.shipPerspectiveMastsSprite != null)
                    shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);
            }

            propFlatMast = root.Q<VisualElement>("prop-mast");
            crewDeck = root.Q<VisualElement>("crew-deck");

            flightGroundLayer = root.Q<VisualElement>("flight-ground-layer");
            flightGroundTrack = root.Q<VisualElement>("flight-ground-track");
            flightGroundTile0 = root.Q<VisualElement>("flight-ground-tile-0");
            flightGroundTile1 = root.Q<VisualElement>("flight-ground-tile-1");
            shipGroundShadow = root.Q<VisualElement>("ship-ground-shadow");
            lowCloudsContainer = root.Q<VisualElement>("low-clouds-container");

            if (database != null && database.flightGroundAerialSprite != null)
            {
                if (flightGroundTile0 != null) flightGroundTile0.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
                if (flightGroundTile1 != null) flightGroundTile1.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
            }
            if (shipGroundShadow != null && database != null && database.shipGroundShadowSprite != null)
            {
                shipGroundShadow.style.backgroundImage = new StyleBackground(database.shipGroundShadowSprite);
            }

            cloudsContainer = root.Q<VisualElement>("clouds-container");
            foreWindContainer = root.Q<VisualElement>("fore-wind-container");
            if (cloudsContainer != null) cloudsContainer.pickingMode = PickingMode.Ignore;
            if (foreWindContainer != null) foreWindContainer.pickingMode = PickingMode.Ignore;
            InitCloudEnvironment();

            zoomControls = root.Q<VisualElement>("zoom-controls");
            zoomInBtn = root.Q<Button>("zoom-in-btn");
            zoomOutBtn = root.Q<Button>("zoom-out-btn");
            zoomResetBtn = root.Q<Button>("zoom-reset-btn");
            viewToggleBtn = root.Q<Button>("view-toggle-btn");
            if (viewToggleBtn != null)
                viewToggleBtn.clicked += ToggleViewMode;

            viewModePill = root.Q<VisualElement>("view-mode-pill");
            viewModeLabel = root.Q<Label>("view-mode-label");

            gameTooltip = root.Q<VisualElement>("game-tooltip");
            if (gameTooltip != null)
            {
                tooltipIcon = gameTooltip.Q<Label>("tooltip-icon");
            if (tooltipIcon != null) tooltipIcon.style.display = DisplayStyle.None;
                tooltipTitle = gameTooltip.Q<Label>("tooltip-title");
                tooltipTag = gameTooltip.Q<Label>("tooltip-tag");
                tooltipDesc = gameTooltip.Q<Label>("tooltip-desc");
                tooltipEffect = gameTooltip.Q<Label>("tooltip-effect");
                tooltipCrew = gameTooltip.Q<Label>("tooltip-crew");
                tooltipHint = gameTooltip.Q<Label>("tooltip-hint");
                tooltipLblEffect = gameTooltip.Q<Label>("tooltip-lbl-effect");
                tooltipLblCrew = gameTooltip.Q<Label>("tooltip-lbl-crew");
            }
#if UNITY_EDITOR
            cachedEmptyRoomSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Rooms/Room_Empty.png");
#endif

            exteriorStationsLayer = root.Q<VisualElement>("exterior-stations-layer");
            if (exteriorStationsLayer != null)
                exteriorStationsLayer.pickingMode = PickingMode.Ignore;

            stationHelm = root.Q<VisualElement>("station-helm");
            stationMast = root.Q<VisualElement>("station-mast");
            stationVigia = root.Q<VisualElement>("station-vigia");
            if (stationHelm != null)
            {
                stationHelm.userData = 100;
                stationHelmCap = stationHelm.Q<Label>("station-helm-cap");
                stationHelmTitle = stationHelm.Q<Label>("station-helm-title");
                stationHelmBadge = stationHelm.Q<VisualElement>(className: "station-badge");
                stationHelm.RegisterCallback<ClickEvent>(evt => OnStationClicked(100));
                stationHelm.RegisterCallback<PointerEnterEvent>(evt => ShowExteriorStationTooltip(evt, 0));
                stationHelm.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                stationHelm.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
            }
            if (stationMast != null)
            {
                stationMast.userData = 101;
                stationMastCap = stationMast.Q<Label>("station-mast-cap");
                stationMastTitle = stationMast.Q<Label>("station-mast-title");
                stationMastBadge = stationMast.Q<VisualElement>(className: "station-badge");
                stationMast.RegisterCallback<ClickEvent>(evt => OnStationClicked(101));
                stationMast.RegisterCallback<PointerEnterEvent>(evt => ShowExteriorStationTooltip(evt, 1));
                stationMast.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                stationMast.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
            }
            if (stationVigia != null)
            {
                stationVigia.userData = 102;
                stationVigiaCap = stationVigia.Q<Label>("station-vigia-cap");
                stationVigiaTitle = stationVigia.Q<Label>("station-vigia-title");
                stationVigiaBadge = stationVigia.Q<VisualElement>(className: "station-badge");
                stationVigia.RegisterCallback<ClickEvent>(evt => OnStationClicked(102));
                stationVigia.RegisterCallback<PointerEnterEvent>(evt => ShowExteriorStationTooltip(evt, 2));
                stationVigia.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                stationVigia.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
            }

            if (crewDeck != null)
                crewDeck.pickingMode = PickingMode.Ignore;
            crewCardsContainer = root.Q<VisualElement>("crew-cards");
            buildRowsContainer = root.Q<VisualElement>("build-rows");

            buildModal = root.Q<VisualElement>("build-modal");
            buildTitle = root.Q<Label>("build-title");
            buildSubtitle = root.Q<Label>("build-subtitle");
            buildClose = root.Q<Button>("build-close");

            carnetModal = root.Q<VisualElement>("carnet-modal");
            carnetTitle = root.Q<Label>("carnet-title");
            carnetClose = root.Q<Button>("carnet-close");
            carnetCloseBottom = root.Q<Button>("carnet-close-bottom");
            carnetRestButton = root.Q<Button>("carnet-rest");
            carnetUnassignButton = root.Q<Button>("carnet-unassign");
            carnetPortraitBox = root.Q<VisualElement>("carnet-portrait-box");
            carnetPortrait = root.Q<Image>("carnet-portrait");
            carnetInitials = root.Q<Label>("carnet-initials");
            carnetName = root.Q<Label>("carnet-name");
            carnetAssignment = root.Q<Label>("carnet-assignment");
            carnetStatS = root.Q<Label>("carnet-stat-s");
            carnetStatH = root.Q<Label>("carnet-stat-h");
            carnetStatI = root.Q<Label>("carnet-stat-i");
            carnetStatF = root.Q<Label>("carnet-stat-f");
            carnetStatT = root.Q<Label>("carnet-stat-t");
            carnetTraits = root.Q<Label>("carnet-traits");
            carnetRelations = root.Q<Label>("carnet-relations");
            carnetHungerLabel = root.Q<Label>("carnet-hunger-label");
            carnetEnergyLabel = root.Q<Label>("carnet-energy-label");
            carnetMoraleLabel = root.Q<Label>("carnet-morale-label");
            carnetHealthLabel = root.Q<Label>("carnet-health-label");
            carnetHungerFill = root.Q<VisualElement>("carnet-hunger-fill");
            carnetEnergyFill = root.Q<VisualElement>("carnet-energy-fill");
            carnetMoraleFill = root.Q<VisualElement>("carnet-morale-fill");
            carnetHealthFill = root.Q<VisualElement>("carnet-health-fill");
            carnetHungerValue = root.Q<Label>("carnet-hunger-value");
            carnetEnergyValue = root.Q<Label>("carnet-energy-value");
            carnetMoraleValue = root.Q<Label>("carnet-morale-value");
            carnetHealthValue = root.Q<Label>("carnet-health-value");

            debugModal = root.Q<VisualElement>("debug-modal");
            debugTitle = root.Q<Label>("debug-title");
            debugNote = root.Q<Label>("debug-note");
            debugClose = root.Q<Button>("debug-close");
            debugLanguageButton = root.Q<Button>("debug-language");

            eventModal = root.Q<VisualElement>("event-modal");
            eventTitle = root.Q<Label>("event-title");
            eventCategory = root.Q<Label>("event-category");
            eventDescription = root.Q<Label>("event-description");
            eventHint = root.Q<Label>("event-hint");
            eventOptions = root.Q<VisualElement>("event-options");
            eventOutcome = root.Q<VisualElement>("event-outcome");
            eventOutcomeHeading = root.Q<Label>("event-outcome-heading");
            eventOutcomeText = root.Q<Label>("event-outcome-text");
            eventEffectsHeading = root.Q<Label>("event-effects-heading");
            eventOutcomeEffects = root.Q<Label>("event-outcome-effects");
            eventContinue = root.Q<Button>("event-continue");

            relationsModal = root.Q<VisualElement>("relations-modal");
            relationsTitle = root.Q<Label>("relations-title");
            relationsSubtitle = root.Q<Label>("relations-subtitle");
            relationsRows = root.Q<VisualElement>("relations-rows");
            relationsClose = root.Q<Button>("relations-close");
            relationsCloseBottom = root.Q<Button>("relations-close-bottom");

            mapModal = root.Q<VisualElement>("map-modal");
            mapTitle = root.Q<Label>("map-title");
            mapSubtitle = root.Q<Label>("map-subtitle");
            mapStatus = root.Q<Label>("map-status");
            mapCanvas = root.Q<VisualElement>("map-canvas");
            mapNodeName = root.Q<Label>("map-node-name");
            mapNodeDesc = root.Q<Label>("map-node-desc");
            mapNodeInfo = root.Q<Label>("map-node-info");
            mapRoutesTitle = root.Q<Label>("map-routes-title");
            mapRoutes = root.Q<VisualElement>("map-routes");
            mapSail = root.Q<Button>("map-sail");
            mapLoot = root.Q<Button>("map-loot");
            mapTakeoff = root.Q<Button>("map-takeoff");
            mapClose = root.Q<Button>("map-close");
            mapCloseBottom = root.Q<Button>("map-close-bottom");

            mapTooltip = root.Q<VisualElement>("map-tooltip");
            mapTooltipIcon = root.Q<Label>("map-tooltip-icon");
            mapTooltipSprite = root.Q<Image>("map-tooltip-sprite");
            mapTooltipName = root.Q<Label>("map-tooltip-name");
            mapTooltipBiome = root.Q<Label>("map-tooltip-biome");
            mapTooltipDesc = root.Q<Label>("map-tooltip-desc");
            mapTooltipLoot = root.Q<Label>("map-tooltip-loot");
            mapTooltipTravel = root.Q<Label>("map-tooltip-travel");
            if (mapTooltip != null)
                mapTooltip.pickingMode = PickingMode.Ignore;

            lootModal = root.Q<VisualElement>("loot-modal");
            lootTitle = root.Q<Label>("loot-title");
            lootNode = root.Q<Label>("loot-node");
            lootInfo = root.Q<Label>("loot-info");
            lootHint = root.Q<Label>("loot-hint");
            lootSelected = root.Q<Label>("loot-selected");
            lootRows = root.Q<VisualElement>("loot-rows");
            lootConfirm = root.Q<Button>("loot-confirm");
            lootCancel = root.Q<Button>("loot-cancel");
            lootClose = root.Q<Button>("loot-close");

            helpModal = root.Q<VisualElement>("help-modal");
            helpTitle = root.Q<Label>("help-title");
            helpSubtitle = root.Q<Label>("help-subtitle");
            helpBody = root.Q<Label>("help-body");
            helpClose = root.Q<Button>("help-close");
            helpCloseBottom = root.Q<Button>("help-close-bottom");

            gameOverModal = root.Q<VisualElement>("game-over");
            gameOverTitle = root.Q<Label>("game-over-title");
            gameOverReason = root.Q<Label>("game-over-reason");
            gameOverTurns = root.Q<Label>("game-over-turns");
            gameOverSummaryTitle = root.Q<Label>("game-over-summary-title");
            gameOverStats = root.Q<Label>("game-over-stats");
            gameOverScore = root.Q<Label>("game-over-score");
            gameOverRecord = root.Q<Label>("game-over-record");
            restartButton = root.Q<Button>("restart-button");

            skyElement = root.Q<VisualElement>("sky");
            skyBgTrack = root.Q<VisualElement>("sky-bg-track");
            skyBgTile0 = root.Q<VisualElement>("sky-bg-tile-0");
            skyBgTile1 = root.Q<VisualElement>("sky-bg-tile-1");
            skyDeepTrack = root.Q<VisualElement>("sky-deep-track");
            skyDeepTile0 = root.Q<VisualElement>("sky-deep-tile-0");
            skyDeepTile1 = root.Q<VisualElement>("sky-deep-tile-1");
            skyForeTrack = root.Q<VisualElement>("sky-fore-track");
            skyForeTile0 = root.Q<VisualElement>("sky-fore-tile-0");
            skyForeTile1 = root.Q<VisualElement>("sky-fore-tile-1");
            groundElement = root.Q<VisualElement>("ground");
            windShiftModal = root.Q<VisualElement>("wind-shift-modal");
            windShiftEyebrow = root.Q<Label>("wind-shift-eyebrow");
            windShiftTitle = root.Q<Label>("wind-shift-title");
            windShiftName = root.Q<Label>("wind-shift-name");
            windShiftDesc = root.Q<Label>("wind-shift-desc");
            windShiftClose = root.Q<Button>("wind-shift-close");

            // Custom Prompt
            customPromptModal = root.Q<VisualElement>("custom-prompt-modal");
            customPromptAvatarBox = root.Q<VisualElement>("custom-prompt-avatar-box");
            customPromptAvatar = root.Q<Image>("custom-prompt-avatar");
            customPromptTitle = root.Q<Label>("custom-prompt-title");
            customPromptName = root.Q<Label>("custom-prompt-name");
            customPromptSubtitle = root.Q<Label>("custom-prompt-subtitle");
            customPromptSkip = root.Q<Button>("custom-prompt-skip");
            customPromptEdit = root.Q<Button>("custom-prompt-edit");

            // Character Editor
            characterEditorModal = root.Q<VisualElement>("character-editor-modal");
            charEditorTitle = root.Q<Label>("char-editor-title");
            charEditorClose = root.Q<Button>("char-editor-close");
            charEditorPortraitBox = root.Q<VisualElement>("char-editor-portrait-box");
            charEditorPortrait = root.Q<Image>("char-editor-portrait");
            charEditorToken = root.Q<Image>("char-editor-token");
            charEditorPreviewName = root.Q<Label>("char-editor-preview-name");
            charEditorPreviewRole = root.Q<Label>("char-editor-preview-role");
            charEditorTokenHint = root.Q<Label>("char-editor-token-hint");
            charEditorSecIdentity = root.Q<Label>("char-editor-sec-identity");
            charEditorLblFirstName = root.Q<Label>("char-editor-lbl-firstname");
            charEditorLblSurname = root.Q<Label>("char-editor-lbl-surname");
            charEditorSecBody = root.Q<Label>("char-editor-sec-body");
            charEditorLblBody = root.Q<Label>("char-editor-lbl-body");
            charEditorLblSkinTone = root.Q<Label>("char-editor-lbl-skintone");
            charEditorSecHair = root.Q<Label>("char-editor-sec-hair");
            charEditorLblHairStyle = root.Q<Label>("char-editor-lbl-hairstyle");
            charEditorLblHairColor = root.Q<Label>("char-editor-lbl-haircolor");
            charEditorLblFacialHair = root.Q<Label>("char-editor-lbl-facialhair");
            charEditorSecFace = root.Q<Label>("char-editor-sec-face");
            charEditorLblFaceDetail = root.Q<Label>("char-editor-lbl-facedetail");
            charEditorSecOutfit = root.Q<Label>("char-editor-sec-outfit");
            charEditorLblOutfit = root.Q<Label>("char-editor-lbl-outfit");
            charEditorLblCloth1 = root.Q<Label>("char-editor-lbl-cloth1");
            charEditorLblCloth2 = root.Q<Label>("char-editor-lbl-cloth2");
            charEditorRandomAll = root.Q<Button>("char-editor-random-all");
            charEditorRandomName = root.Q<Button>("char-editor-random-name");
            charEditorReset = root.Q<Button>("char-editor-reset");
            charEditorFirstName = root.Q<TextField>("char-editor-firstname");
            charEditorSurname = root.Q<TextField>("char-editor-surname");

            charEditorBodyPrev = root.Q<Button>("char-editor-body-prev");
            charEditorBodyNext = root.Q<Button>("char-editor-body-next");
            charEditorBodyLabel = root.Q<Label>("char-editor-body-label");
            charEditorSkinTones = root.Q<VisualElement>("char-editor-skintones");

            charEditorHairPrev = root.Q<Button>("char-editor-hair-prev");
            charEditorHairNext = root.Q<Button>("char-editor-hair-next");
            charEditorHairLabel = root.Q<Label>("char-editor-hair-label");
            charEditorHairColors = root.Q<VisualElement>("char-editor-haircolors");

            charEditorBeardPrev = root.Q<Button>("char-editor-beard-prev");
            charEditorBeardNext = root.Q<Button>("char-editor-beard-next");
            charEditorBeardLabel = root.Q<Label>("char-editor-beard-label");

            charEditorDetailPrev = root.Q<Button>("char-editor-detail-prev");
            charEditorDetailNext = root.Q<Button>("char-editor-detail-next");
            charEditorDetailLabel = root.Q<Label>("char-editor-detail-label");

            charEditorOutfitPrev = root.Q<Button>("char-editor-outfit-prev");
            charEditorOutfitNext = root.Q<Button>("char-editor-outfit-next");
            charEditorOutfitLabel = root.Q<Label>("char-editor-outfit-label");
            charEditorCloth1 = root.Q<VisualElement>("char-editor-cloth1");
            charEditorCloth2 = root.Q<VisualElement>("char-editor-cloth2");

            charEditorCancel = root.Q<Button>("char-editor-cancel");
            charEditorSave = root.Q<Button>("char-editor-save");
            carnetCustomizeButton = root.Q<Button>("carnet-customize");
            if (windShiftClose != null)
                windShiftClose.clicked += () => Hide(windShiftModal);

            if (carnetPortrait != null)
                carnetPortrait.scaleMode = ScaleMode.ScaleToFit;

            shipNameLabel = root.Q<Label>("ship-name-label");

            embarkModal = root.Q<VisualElement>("embark-modal");
            embarkTitle = root.Q<Label>("embark-title");
            embarkSubtitle = root.Q<Label>("embark-subtitle");
            embarkShipLabel = root.Q<Label>("embark-ship-label");
            embarkShipName = root.Q<TextField>("embark-ship-name");
            embarkShipRandom = root.Q<Button>("embark-ship-random");

            for (int i = 0; i < 3; i++)
            {
                embarkTabs[i] = root.Q<Button>($"embark-tab-{i}");
                embarkTabImgs[i] = root.Q<Image>($"embark-tab-img-{i}");
                if (embarkTabImgs[i] != null) embarkTabImgs[i].scaleMode = ScaleMode.ScaleToFit;
                embarkTabNames[i] = root.Q<Label>($"embark-tab-name-{i}");
                embarkTabTraits[i] = root.Q<Label>($"embark-tab-traits-{i}");
            }

            embarkPreviewPortrait = root.Q<Image>("embark-preview-portrait");
            if (embarkPreviewPortrait != null) embarkPreviewPortrait.scaleMode = ScaleMode.ScaleToFit;
            embarkPreviewToken = root.Q<Image>("embark-preview-token");
            if (embarkPreviewToken != null) embarkPreviewToken.scaleMode = ScaleMode.ScaleToFit;
            embarkPreviewName = root.Q<Label>("embark-preview-name");
            embarkPreviewTraits = root.Q<Label>("embark-preview-traits");
            embarkTokenHint = root.Q<Label>("embark-token-hint");
            embarkRandomAll = root.Q<Button>("embark-random-all");
            embarkRandomName = root.Q<Button>("embark-random-name");

            embarkSecIdentity = root.Q<Label>("embark-sec-identity");
            embarkLblFirstName = root.Q<Label>("embark-lbl-firstname");
            embarkFirstName = root.Q<TextField>("embark-firstname");
            embarkLblSurname = root.Q<Label>("embark-lbl-surname");
            embarkSurname = root.Q<TextField>("embark-surname");

            embarkSecTraits = root.Q<Label>("embark-sec-traits");
            embarkTraitsDesc = root.Q<Label>("embark-traits-desc");
            embarkTraitsContainer = root.Q<VisualElement>("embark-traits-container");

            embarkSecBody = root.Q<Label>("embark-sec-body");
            embarkLblBody = root.Q<Label>("embark-lbl-body");
            embarkBodyPrev = root.Q<Button>("embark-body-prev");
            embarkBodyLabel = root.Q<Label>("embark-body-label");
            embarkBodyNext = root.Q<Button>("embark-body-next");
            embarkLblSkinTone = root.Q<Label>("embark-lbl-skintone");
            embarkSkinTones = root.Q<VisualElement>("embark-skintones");

            embarkSecHair = root.Q<Label>("embark-sec-hair");
            embarkLblHairStyle = root.Q<Label>("embark-lbl-hairstyle");
            embarkHairPrev = root.Q<Button>("embark-hair-prev");
            embarkHairLabel = root.Q<Label>("embark-hair-label");
            embarkHairNext = root.Q<Button>("embark-hair-next");
            embarkLblHairColor = root.Q<Label>("embark-lbl-haircolor");
            embarkHairColors = root.Q<VisualElement>("embark-haircolors");
            embarkLblFacialHair = root.Q<Label>("embark-lbl-facialhair");
            embarkBeardPrev = root.Q<Button>("embark-beard-prev");
            embarkBeardLabel = root.Q<Label>("embark-beard-label");
            embarkBeardNext = root.Q<Button>("embark-beard-next");

            embarkSecFace = root.Q<Label>("embark-sec-face");
            embarkLblFaceDetail = root.Q<Label>("embark-lbl-facedetail");
            embarkDetailPrev = root.Q<Button>("embark-detail-prev");
            embarkDetailLabel = root.Q<Label>("embark-detail-label");
            embarkDetailNext = root.Q<Button>("embark-detail-next");

            embarkSecOutfit = root.Q<Label>("embark-sec-outfit");
            embarkLblOutfit = root.Q<Label>("embark-lbl-outfit");
            embarkOutfitPrev = root.Q<Button>("embark-outfit-prev");
            embarkOutfitLabel = root.Q<Label>("embark-outfit-label");
            embarkOutfitNext = root.Q<Button>("embark-outfit-next");
            embarkLblCloth1 = root.Q<Label>("embark-lbl-cloth1");
            embarkCloth1 = root.Q<VisualElement>("embark-cloth1");
            embarkLblCloth2 = root.Q<Label>("embark-lbl-cloth2");
            embarkCloth2 = root.Q<VisualElement>("embark-cloth2");

            embarkLaunchBtn = root.Q<Button>("embark-launch-btn");

            // Main Menu
            mainMenuOverlay = root.Q<VisualElement>("main-menu-overlay");
            menuBrandIcon = root.Q<Label>("menu-brand-icon");
            menuTitle = root.Q<Label>("menu-title");
            menuSubtitle = root.Q<Label>("menu-subtitle");
            menuTagline = root.Q<Label>("menu-tagline");
            menuBtnNewGame = root.Q<Button>("menu-btn-new-game");
            menuBtnNewText = root.Q<Label>("menu-btn-new-text");
            menuBtnNewSub = root.Q<Label>("menu-btn-new-sub");
            menuBtnContinue = root.Q<Button>("menu-btn-continue");
            menuBtnContinueText = root.Q<Label>("menu-btn-continue-text");
            menuBtnSaveMeta = root.Q<Label>("menu-btn-save-meta");
            menuBtnSettings = root.Q<Button>("menu-btn-settings");
            menuBtnSettingsText = root.Q<Label>("menu-btn-settings-text");
            menuBtnSettingsSub = root.Q<Label>("menu-btn-settings-sub");
            menuBtnQuit = root.Q<Button>("menu-btn-quit");
            menuBtnQuitText = root.Q<Label>("menu-btn-quit-text");
            menuBtnQuitSub = root.Q<Label>("menu-btn-quit-sub");
            menuVersion = root.Q<Label>("menu-version");
            menuBtnQuickLang = root.Q<Button>("menu-btn-quick-lang");

            // Settings Modal
            settingsModal = root.Q<VisualElement>("settings-modal");
            settingsTitle = root.Q<Label>("settings-title");
            settingsClose = root.Q<Button>("settings-close");
            settingsCloseBottom = root.Q<Button>("settings-close-bottom");
            settingsLblLanguage = root.Q<Label>("settings-lbl-language");
            settingsLangEs = root.Q<Button>("settings-lang-es");
            settingsLangEn = root.Q<Button>("settings-lang-en");
            settingsLblMaster = root.Q<Label>("settings-lbl-master");
            settingsSliderMaster = root.Q<Slider>("settings-slider-master");
            settingsValMaster = root.Q<Label>("settings-val-master");
            settingsLblMusic = root.Q<Label>("settings-lbl-music");
            settingsSliderMusic = root.Q<Slider>("settings-slider-music");
            settingsValMusic = root.Q<Label>("settings-val-music");
            settingsLblSfx = root.Q<Label>("settings-lbl-sfx");
            settingsSliderSfx = root.Q<Slider>("settings-slider-sfx");
            settingsValSfx = root.Q<Label>("settings-val-sfx");
            settingsLblFullscreen = root.Q<Label>("settings-lbl-fullscreen");
            settingsToggleFullscreen = root.Q<Toggle>("settings-toggle-fullscreen");
            settingsBtnResetTutorials = root.Q<Button>("settings-btn-reset-tutorials");
            settingsResetFeedback = root.Q<Label>("settings-reset-feedback");

            // Pause Modal & HUD
            pauseModal = root.Q<VisualElement>("pause-modal");
            pauseTitle = root.Q<Label>("pause-title");
            pauseSubtitle = root.Q<Label>("pause-subtitle");
            pauseToast = root.Q<Label>("pause-toast");
            pauseBtnResume = root.Q<Button>("pause-btn-resume");
            pauseBtnSave = root.Q<Button>("pause-btn-save");
            pauseBtnLoad = root.Q<Button>("pause-btn-load");
            pauseBtnSettings = root.Q<Button>("pause-btn-settings");
            pauseBtnMainMenu = root.Q<Button>("pause-btn-main-menu");
            pauseBtnQuit = root.Q<Button>("pause-btn-quit");
            menuHudBtn = root.Q<Button>("menu-hud-btn");

            // Slots Modal (4 Ranuras) & Autosave
            slotsModal = root.Q<VisualElement>("slots-modal");
            slotsTitle = root.Q<Label>("slots-title");
            slotsSubtitle = root.Q<Label>("slots-subtitle");
            slotsActiveLabel = root.Q<Label>("slots-active-label");
            slotsFeedbackToast = root.Q<Label>("slots-feedback-toast");
            slotsBtnCloseX = root.Q<Button>("slots-btn-close-x");
            slotsBtnCloseBottom = root.Q<Button>("slots-btn-close-bottom");

            for (int i = 0; i < 4; i++)
            {
                slotCards[i] = root.Q<VisualElement>($"slot-card-{i}");
                slotTitles[i] = root.Q<Label>($"slot-title-{i}");
                slotBadges[i] = root.Q<Label>($"slot-badge-{i}");
                slotDates[i] = root.Q<Label>($"slot-date-{i}");
                slotShips[i] = root.Q<Label>($"slot-ship-{i}");
                slotMetas[i] = root.Q<Label>($"slot-meta-{i}");
                slotBtnsPrimary[i] = root.Q<Button>($"slot-btn-primary-{i}");
                slotBtnsDelete[i] = root.Q<Button>($"slot-btn-delete-{i}");
            }

            autosaveToast = root.Q<VisualElement>("autosave-toast");
            autosaveText = root.Q<Label>("autosave-text");
        }

        private void BuildDynamicElements()
        {
            roomLayer.Clear();
            for (int i = 0; i < RoomCount; i++)
            {
                VisualElement element = InstantiateRoot(roomSlotTemplate, "room-slot");
                element.name = $"room-slot-{i}";
                element.userData = i;
                roomLayer.Add(element);

                RoomSlotUI room = new RoomSlotUI(element, i);
                roomSlots.Add(room);
                LayoutRoom(room);
            }

            crewCardsContainer.Clear();
            for (int i = 0; i < CrewCardCount; i++)
            {
                VisualElement element = InstantiateRoot(crewCardTemplate, "crew-card");
                element.name = $"crew-card-{i}";
                crewCardsContainer.Add(element);
                CrewCardUI card = new CrewCardUI(element);
                crewCards.Add(card);
            }

            crewDeck.Clear();
            for (int i = 0; i < CrewCardCount; i++)
            {
                VisualElement element = InstantiateRoot(crewTokenTemplate, "crew-token");
                element.name = $"crew-token-{i}";
                crewDeck.Add(element);
                CrewTokenUI token = new CrewTokenUI(element);
                token.Root.style.width = TokenSize.x;
                token.Root.style.height = TokenSize.y;
                crewTokens.Add(token);
            }

            buildRowsContainer.Clear();
            for (int i = 0; i < BuildRoomCount; i++)
            {
                VisualElement element = InstantiateRoot(buildRowTemplate, "build-row");
                element.name = $"build-row-{i}";
                buildRowsContainer.Add(element);
                BuildRowUI row = new BuildRowUI(element);
                buildRows.Add(row);
            }

            RegisterDynamicCallbacks();
        }

        private void RegisterDynamicCallbacks()
        {
            foreach (RoomSlotUI room in roomSlots)
            {
                int slotIndex = room.SlotIndex;
                room.Hit.focusable = false;
                room.Hit.clicked += () => OnRoomClicked(slotIndex);
                room.Action.clicked += () => OnRoomAction(slotIndex);
                room.Hit.RegisterCallback<PointerEnterEvent>(evt => ShowRoomTooltip(evt, room));
                room.Hit.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                room.Hit.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
                room.Action.RegisterCallback<PointerEnterEvent>(evt => ShowRoomTooltip(evt, room));
                room.Action.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                room.Action.RegisterCallback<PointerLeaveEvent>(evt => HideTooltip());
            }

            foreach (CrewCardUI card in crewCards)
            {
                card.Hit.focusable = false;
                card.Hit.clicked += () =>
                {
                    if (card.Crew != null)
                        controller.SelectCrew(card.Crew);
                };
            }

            foreach (CrewTokenUI token in crewTokens)
            {
                token.Root.focusable = false;
                token.Root.RegisterCallback<PointerDownEvent>(evt => OnTokenPointerDown(evt, token));
                token.Root.RegisterCallback<PointerMoveEvent>(evt => OnTokenPointerMove(evt, token));
                token.Root.RegisterCallback<PointerUpEvent>(evt => OnTokenPointerUp(evt, token));
                token.Root.RegisterCallback<PointerCaptureOutEvent>(evt => OnTokenCaptureOut(evt, token));
            }

            foreach (BuildRowUI row in buildRows)
            {
                row.BuildButton.clicked += () => TryBuild(row.Definition);
            }
        }

        private void RegisterStaticCallbacks()
        {
            advanceButton.clicked += controller.AdvanceTurn;
            restButton.clicked += () => controller.RestSelectedCrew();
            unassignButton.clicked += () => controller.UnassignSelectedCrew();
            debugButton.clicked += ToggleDebug;
            carnetButton.clicked += () =>
            {
                if (controller.SelectedCrew != null)
                    OpenCarnet(controller.SelectedCrew);
            };
            relationsButton.clicked += ToggleRelations;
            mapButton.clicked += ToggleMap;
            helpButton.clicked += ToggleHelp;

            buildClose.clicked += HideBuild;
            carnetClose.clicked += HideCarnet;
            carnetCloseBottom.clicked += HideCarnet;
            carnetRestButton.clicked += () => controller.RestSelectedCrew();
            carnetUnassignButton.clicked += () => controller.UnassignSelectedCrew();
            if (carnetCustomizeButton != null)
                carnetCustomizeButton.clicked += () => { if (inspectedCrew != null) OpenCharacterEditor(inspectedCrew, false); };

            if (customPromptSkip != null)
                customPromptSkip.clicked += SkipCustomPrompt;
            if (customPromptEdit != null)
                customPromptEdit.clicked += AcceptCustomPrompt;

            if (charEditorClose != null)
                charEditorClose.clicked += CancelCharacterEditor;
            if (charEditorCancel != null)
                charEditorCancel.clicked += CancelCharacterEditor;
            if (charEditorSave != null)
                charEditorSave.clicked += SaveCharacterEditor;

            if (charEditorRandomAll != null)
                charEditorRandomAll.clicked += RandomizeAllInEditor;
            if (charEditorRandomName != null)
                charEditorRandomName.clicked += RandomizeNameInEditor;
            if (charEditorReset != null)
                charEditorReset.clicked += ResetEditorValues;

            if (charEditorFirstName != null)
                charEditorFirstName.RegisterValueChangedCallback(evt => UpdateEditorPreviewText());
            if (charEditorSurname != null)
                charEditorSurname.RegisterValueChangedCallback(evt => UpdateEditorPreviewText());

            // Steppers
            if (charEditorBodyPrev != null) charEditorBodyPrev.clicked += () => StepOption(ref workingAppearance.bodyTypeId, -1, GetBodyOptions());
            if (charEditorBodyNext != null) charEditorBodyNext.clicked += () => StepOption(ref workingAppearance.bodyTypeId, 1, GetBodyOptions());

            if (charEditorHairPrev != null) charEditorHairPrev.clicked += () => StepOptionIndex(ref workingAppearance.hairStyleIndex, -1, GetHairOptions());
            if (charEditorHairNext != null) charEditorHairNext.clicked += () => StepOptionIndex(ref workingAppearance.hairStyleIndex, 1, GetHairOptions());

            if (charEditorBeardPrev != null) charEditorBeardPrev.clicked += () => StepOptionIndex(ref workingAppearance.facialHairIndex, -1, GetBeardOptions());
            if (charEditorBeardNext != null) charEditorBeardNext.clicked += () => StepOptionIndex(ref workingAppearance.facialHairIndex, 1, GetBeardOptions());

            if (charEditorDetailPrev != null) charEditorDetailPrev.clicked += () => StepOptionIndex(ref workingAppearance.faceDetailIndex, -1, GetDetailOptions());
            if (charEditorDetailNext != null) charEditorDetailNext.clicked += () => StepOptionIndex(ref workingAppearance.faceDetailIndex, 1, GetDetailOptions());

            if (charEditorOutfitPrev != null) charEditorOutfitPrev.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, -1, GetOutfitOptions());
            if (charEditorOutfitNext != null) charEditorOutfitNext.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, 1, GetOutfitOptions());

            if (embarkShipRandom != null)
                embarkShipRandom.clicked += RandomizeShipName;

            if (embarkShipName != null)
            {
                embarkShipName.RegisterValueChangedCallback(evt =>
                {
                    if (controller != null && controller.State != null)
                    {
                        controller.State.ShipName = evt.newValue;
                        if (shipNameLabel != null) shipNameLabel.text = evt.newValue;
                    }
                });
            }

            for (int i = 0; i < 3; i++)
            {
                int tabIdx = i;
                if (embarkTabs[i] != null)
                    embarkTabs[i].clicked += () => SwitchEmbarkTab(tabIdx);
            }

            if (embarkLaunchBtn != null)
                embarkLaunchBtn.clicked += LaunchEmbarkation;

            if (embarkRandomAll != null)
                embarkRandomAll.clicked += RandomizeEmbarkCurrentCharacter;
            if (embarkRandomName != null)
                embarkRandomName.clicked += RandomizeEmbarkCurrentName;

            if (embarkFirstName != null)
                embarkFirstName.RegisterValueChangedCallback(evt => OnEmbarkNameInputChanged());
            if (embarkSurname != null)
                embarkSurname.RegisterValueChangedCallback(evt => OnEmbarkNameInputChanged());

            if (embarkBodyPrev != null) embarkBodyPrev.clicked += () => StepEmbarkBody(-1);
            if (embarkBodyNext != null) embarkBodyNext.clicked += () => StepEmbarkBody(1);

            if (embarkHairPrev != null) embarkHairPrev.clicked += () => StepEmbarkHair(-1);
            if (embarkHairNext != null) embarkHairNext.clicked += () => StepEmbarkHair(1);

            if (embarkBeardPrev != null) embarkBeardPrev.clicked += () => StepEmbarkBeard(-1);
            if (embarkBeardNext != null) embarkBeardNext.clicked += () => StepEmbarkBeard(1);

            if (embarkDetailPrev != null) embarkDetailPrev.clicked += () => StepEmbarkDetail(-1);
            if (embarkDetailNext != null) embarkDetailNext.clicked += () => StepEmbarkDetail(1);

            if (embarkOutfitPrev != null) embarkOutfitPrev.clicked += () => StepEmbarkOutfit(-1);
            if (embarkOutfitNext != null) embarkOutfitNext.clicked += () => StepEmbarkOutfit(1);
            debugClose.clicked += HideDebug;
            eventContinue.clicked += controller.DismissEvent;
            relationsClose.clicked += HideRelations;
            relationsCloseBottom.clicked += HideRelations;

            mapClose.clicked += HideMap;
            mapCloseBottom.clicked += HideMap;
            mapSail.clicked += OnSetSailClicked;
            mapLoot.clicked += OpenLoot;
            mapTakeoff.clicked += OnTakeOffClicked;

            lootClose.clicked += CancelLoot;
            lootCancel.clicked += CancelLoot;
            lootConfirm.clicked += OnConfirmLoot;

            helpClose.clicked += HideHelp;
            helpCloseBottom.clicked += HideHelp;

            restartButton.clicked += () =>
            {
                ResetCameraView();
                HideBuild();
                HideCarnet();
                HideDebug();
                HideRelations();
                HideMap();
                HideLoot();
                HideHelp();
                Hide(eventModal);
                bootstrap.RestartGame();
            };

            root.Q<Button>("debug-food").clicked += () => controller.AddFoodDebug(10);
            root.Q<Button>("debug-material").clicked += () => controller.AddMaterialsDebug(20);
            root.Q<Button>("debug-recruit").clicked += controller.RecruitDebug;
            root.Q<Button>("debug-heal").clicked += controller.HealAllDebug;
            root.Q<Button>("debug-damage").clicked += () => controller.DamageHullDebug(20f);
            root.Q<Button>("debug-repair").clicked += () => controller.RepairHullDebug(20f);
            root.Q<Button>("debug-kill").clicked += controller.KillSelectedDebug;
            root.Q<Button>("debug-defeat").clicked += controller.ForceDefeatDebug;
            root.Q<Button>("debug-event").clicked += controller.TriggerEventDebug;
            if (debugLanguageButton != null)
                debugLanguageButton.clicked += ToggleLanguage;

            if (zoomInBtn != null) zoomInBtn.clicked += () => AdjustZoom(0.12f);
            if (zoomOutBtn != null) zoomOutBtn.clicked += () => AdjustZoom(-0.12f);
            if (zoomResetBtn != null) zoomResetBtn.clicked += ResetCameraView;

            // Enlazar Botones de Pantalla de Inicio
            if (menuBtnNewGame != null) menuBtnNewGame.clicked += () => OpenSlotsModal(SlotModalMode.ChooseNew);
            if (menuBtnContinue != null) menuBtnContinue.clicked += () => OpenSlotsModal(SlotModalMode.Load);
            if (menuBtnSettings != null) menuBtnSettings.clicked += OpenSettingsModal;
            if (menuBtnQuit != null) menuBtnQuit.clicked += OnQuitClicked;
            if (menuBtnQuickLang != null) menuBtnQuickLang.clicked += ToggleQuickLanguage;

            // Enlazar Modal de Ajustes (Settings)
            if (settingsClose != null) settingsClose.clicked += HideSettingsModal;
            if (settingsCloseBottom != null) settingsCloseBottom.clicked += HideSettingsModal;
            if (settingsLangEs != null) settingsLangEs.clicked += () => SetLanguage(GameLanguage.Spanish);
            if (settingsLangEn != null) settingsLangEn.clicked += () => SetLanguage(GameLanguage.English);

            if (settingsSliderMaster != null)
            {
                float masterVal = PlayerPrefs.GetFloat("Settings.Volume.Master", 0.8f);
                settingsSliderMaster.value = masterVal;
                if (settingsValMaster != null) settingsValMaster.text = $"{Mathf.RoundToInt(masterVal * 100f)}%";
                AudioListener.volume = masterVal;
                settingsSliderMaster.RegisterValueChangedCallback(evt =>
                {
                    AudioListener.volume = evt.newValue;
                    PlayerPrefs.SetFloat("Settings.Volume.Master", evt.newValue);
                    if (settingsValMaster != null) settingsValMaster.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                });
            }

            if (settingsSliderMusic != null)
            {
                float musicVal = PlayerPrefs.GetFloat("Settings.Volume.Music", 0.7f);
                settingsSliderMusic.value = musicVal;
                if (settingsValMusic != null) settingsValMusic.text = $"{Mathf.RoundToInt(musicVal * 100f)}%";
                settingsSliderMusic.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat("Settings.Volume.Music", evt.newValue);
                    if (settingsValMusic != null) settingsValMusic.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                });
            }

            if (settingsSliderSfx != null)
            {
                float sfxVal = PlayerPrefs.GetFloat("Settings.Volume.SFX", 0.9f);
                settingsSliderSfx.value = sfxVal;
                if (settingsValSfx != null) settingsValSfx.text = $"{Mathf.RoundToInt(sfxVal * 100f)}%";
                settingsSliderSfx.RegisterValueChangedCallback(evt =>
                {
                    PlayerPrefs.SetFloat("Settings.Volume.SFX", evt.newValue);
                    if (settingsValSfx != null) settingsValSfx.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                });
            }

            if (settingsToggleFullscreen != null)
            {
                settingsToggleFullscreen.value = Screen.fullScreen;
                settingsToggleFullscreen.RegisterValueChangedCallback(evt =>
                {
                    Screen.fullScreen = evt.newValue;
                });
            }

            if (settingsBtnResetTutorials != null)
                settingsBtnResetTutorials.clicked += ResetTutorials;

            // Enlazar Modal de Pausa en Partida & HUD
            if (menuHudBtn != null) menuHudBtn.clicked += TogglePauseMenu;
            if (pauseBtnResume != null) pauseBtnResume.clicked += HidePauseMenu;
            if (pauseBtnSave != null) pauseBtnSave.clicked += () => OpenSlotsModal(SlotModalMode.Save);
            if (pauseBtnLoad != null) pauseBtnLoad.clicked += () => OpenSlotsModal(SlotModalMode.Load);

            // Enlazar Modal de Ranuras de Guardado (4 Slots)
            if (slotsBtnCloseX != null) slotsBtnCloseX.clicked += HideSlotsModal;
            if (slotsBtnCloseBottom != null) slotsBtnCloseBottom.clicked += HideSlotsModal;

            for (int i = 0; i < 4; i++)
            {
                int slotIdx = i;
                if (slotBtnsPrimary[i] != null) slotBtnsPrimary[i].clicked += () => OnSlotPrimaryClicked(slotIdx);
                if (slotBtnsDelete[i] != null) slotBtnsDelete[i].clicked += () => OnSlotDeleteClicked(slotIdx);
            }
            if (pauseBtnSettings != null) pauseBtnSettings.clicked += OpenSettingsModal;
            if (pauseBtnMainMenu != null) pauseBtnMainMenu.clicked += ReturnToMainMenu;
            if (pauseBtnQuit != null) pauseBtnQuit.clicked += OnQuitClicked;

            root.RegisterCallback<WheelEvent>(OnRootWheel);
            root.RegisterCallback<PointerDownEvent>(OnRootPointerDown);
            root.RegisterCallback<PointerMoveEvent>(OnRootPointerMove);
            root.RegisterCallback<PointerUpEvent>(OnRootPointerUp);
            root.RegisterCallback<PointerCaptureOutEvent>(OnRootPointerCaptureOut);
        }

        private void OnRootWheel(WheelEvent evt)
        {
            if (isMainMenuActive || IsAnyModalOpen())
                return;

            if (evt.delta.y < -0.1f)
                AdjustZoom(0.08f);
            else if (evt.delta.y > 0.1f)
                AdjustZoom(-0.08f);

            evt.StopPropagation();
        }

        private void AdjustZoom(float delta)
        {
            if (delta < 0f) // Alejar rueda / subir cámara hacia cubierta exterior
            {
                if (targetZoom > 1.02f)
                {
                    SetTargetZoom(targetZoom + delta);
                }
                else
                {
                    // Si ya estamos en escala natural, subimos la cámara a la cubierta exterior sin empequeñecer la nave
                    targetElevation = Mathf.Clamp01(targetElevation + 0.50f);
                    UpdateViewButtonsState();
                }
            }
            else // Acercar rueda / descender cámara al interior de la nave
            {
                if (targetElevation > 0.05f)
                {
                    // Descendemos la cámara al interior antes de acercar salas
                    targetElevation = Mathf.Clamp01(targetElevation - 0.50f);
                    UpdateViewButtonsState();
                }
                else
                {
                    // Estando en el interior, nos acercamos con zoom in a las salas
                    SetTargetZoom(targetZoom + delta);
                }
            }
        }

        private void ResetCameraView()
        {
            SetTargetZoom(1.0f);
            targetElevation = 0f;
            targetPanOffset = Vector2.zero;
            UpdateViewButtonsState();
        }

        private void ToggleViewMode()
        {
            if (targetElevation > 0.5f)
            {
                // Bajar al interior
                targetElevation = 0f;
            }
            else
            {
                // Elevar cámara a cubierta exterior
                targetElevation = 1f;
            }
            UpdateViewButtonsState();
        }

        private void SetTargetZoom(float zoom)
        {
            targetZoom = Mathf.Clamp(zoom, MinZoom, MaxZoom);
            UpdateViewButtonsState();
        }

        private void UpdateViewButtonsState()
        {
            if (zoomResetBtn != null)
                zoomResetBtn.text = $"{Mathf.RoundToInt(targetZoom * 100f)}%";
            if (viewToggleBtn != null)
            {
                viewToggleBtn.text = (targetElevation > 0.5f) ? "▼ INT" : "▲ EXT";
                viewToggleBtn.tooltip = (targetElevation > 0.5f) 
                    ? Localization.T("view.toggle_to_interior", "Bajar cámara al interior [X]") 
                    : Localization.T("view.toggle_to_exterior", "Elevar cámara a la cubierta superior [X]");
            }
        }

        private void ShowViewModeNotification(bool exterior)
        {
            if (viewModePill == null || viewModeLabel == null)
                return;

            viewModeLabel.text = exterior
                ? Localization.T("view.mode_exterior", "VISTA ELEVADA: CUBIERTA SUPERIOR")
                : Localization.T("view.mode_xray", "VISTA EN CORTE: SALAS INTERIORES");

            viewModePill.RemoveFromClassList("hidden");
            viewModePill.style.display = DisplayStyle.Flex;
            viewModePill.style.opacity = 1f;
            viewPillHideTime = Time.time + 1.8f;
        }

        private void ApplyLocalization()
        {
            if (foodLabel != null) foodLabel.text = Localization.T("ui.food.abbr");
            if (materialLabel != null) materialLabel.text = Localization.T("ui.material.abbr");
            if (peopleLabel != null) peopleLabel.text = Localization.T("ui.people.abbr");
            if (moraleLabel != null) moraleLabel.text = Localization.T("ui.morale.abbr");
            if (integrityLabel != null) integrityLabel.text = Localization.T("ui.integrity.abbr");
            if (phaseLabel != null) phaseLabel.text = Localization.T("ui.phase");
            if (logTitle != null) logTitle.text = Localization.T("ui.log.history_title");
            if (helpText != null) helpText.text = Localization.T("ui.help");

            if (inspectorHungerLabel != null) inspectorHungerLabel.text = Localization.T("ui.carnet.hunger");
            if (inspectorEnergyLabel != null) inspectorEnergyLabel.text = Localization.T("ui.carnet.energy");
            if (inspectorMoraleLabel != null) inspectorMoraleLabel.text = Localization.T("ui.carnet.morale");
            if (inspectorHealthLabel != null) inspectorHealthLabel.text = Localization.T("ui.carnet.health");

            if (advanceButton != null) advanceButton.text = Localization.T("ui.advance");
            if (restButton != null) restButton.text = Localization.T("ui.rest");
            if (unassignButton != null) unassignButton.text = Localization.T("ui.unassign");
            if (debugButton != null) debugButton.text = Localization.T("ui.debug");
            if (carnetButton != null) carnetButton.text = Localization.T("ui.carnet");
            if (relationsButton != null) relationsButton.text = Localization.T("ui.relations");
            if (mapButton != null) mapButton.text = Localization.T("ui.map");
            if (helpButton != null) helpButton.text = Localization.T("ui.help.button");
            if (locationLabel != null) locationLabel.text = Localization.T("ui.location");
            if (threatLabel != null) threatLabel.text = Localization.T("ui.threat");

            if (buildTitle != null) buildTitle.text = Localization.T("ui.build.title");
            if (carnetTitle != null) carnetTitle.text = Localization.T("ui.carnet.title");
            if (carnetRestButton != null) carnetRestButton.text = Localization.T("ui.carnet.rest");
            if (carnetUnassignButton != null) carnetUnassignButton.text = Localization.T("ui.carnet.unassign");
            if (carnetCustomizeButton != null) carnetCustomizeButton.text = Localization.T("custom.prompt.edit");
            if (customPromptTitle != null) customPromptTitle.text = Localization.T("custom.prompt.title");
            if (customPromptSubtitle != null)
            {
                if (currentPromptCrew != null)
                    customPromptSubtitle.text = Localization.T("custom.prompt.subtitle", currentPromptCrew.FirstName);
                else
                    customPromptSubtitle.text = Localization.T("custom.prompt.subtitle");
            }
            if (customPromptSkip != null) customPromptSkip.text = Localization.T("custom.prompt.skip");
            if (customPromptEdit != null) customPromptEdit.text = Localization.T("custom.prompt.edit");
            if (charEditorTitle != null) charEditorTitle.text = Localization.T("custom.editor.title");
            if (charEditorSave != null) charEditorSave.text = Localization.T("custom.editor.save");
            if (charEditorCancel != null) charEditorCancel.text = Localization.T("custom.editor.cancel");
            if (charEditorRandomAll != null) charEditorRandomAll.text = Localization.T("custom.editor.random_all");
            if (charEditorRandomName != null) charEditorRandomName.text = Localization.T("custom.editor.random_name");
            if (charEditorReset != null) charEditorReset.text = Localization.T("custom.editor.reset");
            if (charEditorTokenHint != null) charEditorTokenHint.text = Localization.T("custom.editor.token_hint");
            if (charEditorSecIdentity != null) charEditorSecIdentity.text = Localization.T("custom.editor.identity");
            if (charEditorLblFirstName != null) charEditorLblFirstName.text = Localization.T("custom.editor.firstname");
            if (charEditorLblSurname != null) charEditorLblSurname.text = Localization.T("custom.editor.surname");
            if (charEditorSecBody != null) charEditorSecBody.text = Localization.T("custom.editor.body_section");
            if (charEditorLblBody != null) charEditorLblBody.text = Localization.T("custom.editor.body_type");
            if (charEditorLblSkinTone != null) charEditorLblSkinTone.text = Localization.T("custom.editor.skin_tone");
            if (charEditorSecHair != null) charEditorSecHair.text = Localization.T("custom.editor.hair_section");
            if (charEditorLblHairStyle != null) charEditorLblHairStyle.text = Localization.T("custom.editor.hair_style");
            if (charEditorLblHairColor != null) charEditorLblHairColor.text = Localization.T("custom.editor.hair_color");
            if (charEditorLblFacialHair != null) charEditorLblFacialHair.text = Localization.T("custom.editor.facial_hair");
            if (charEditorSecFace != null) charEditorSecFace.text = Localization.T("custom.editor.face_section");
            if (charEditorLblFaceDetail != null) charEditorLblFaceDetail.text = Localization.T("custom.editor.face_detail");
            if (charEditorSecOutfit != null) charEditorSecOutfit.text = Localization.T("custom.editor.outfit_section");
            if (charEditorLblOutfit != null) charEditorLblOutfit.text = Localization.T("custom.editor.outfit");
            if (charEditorLblCloth1 != null) charEditorLblCloth1.text = Localization.T("custom.editor.cloth_primary");
            if (charEditorLblCloth2 != null) charEditorLblCloth2.text = Localization.T("custom.editor.cloth_secondary");

            // Localización Modal Expedición Inicial
            if (shipNameLabel != null && controller != null && controller.State != null)
                shipNameLabel.text = controller.State.ShipName;

            if (embarkTitle != null) embarkTitle.text = Localization.T("embark.title");
            if (embarkSubtitle != null) embarkSubtitle.text = Localization.T("embark.subtitle");
            if (embarkShipLabel != null) embarkShipLabel.text = Localization.T("embark.ship_label");
            if (embarkTokenHint != null) embarkTokenHint.text = Localization.T("custom.editor.token_hint");
            if (embarkRandomAll != null) embarkRandomAll.text = Localization.T("custom.editor.random_all");
            if (embarkRandomName != null) embarkRandomName.text = Localization.T("custom.editor.random_name");
            if (embarkSecIdentity != null) embarkSecIdentity.text = Localization.T("custom.editor.identity");
            if (embarkLblFirstName != null) embarkLblFirstName.text = Localization.T("custom.editor.firstname");
            if (embarkLblSurname != null) embarkLblSurname.text = Localization.T("custom.editor.surname");
            if (embarkSecTraits != null) embarkSecTraits.text = Localization.T("embark.traits_section");
            if (embarkTraitsDesc != null) embarkTraitsDesc.text = Localization.T("embark.traits_hint");
            if (embarkSecBody != null) embarkSecBody.text = Localization.T("custom.editor.body_section");
            if (embarkLblBody != null) embarkLblBody.text = Localization.T("custom.editor.body_type");
            if (embarkLblSkinTone != null) embarkLblSkinTone.text = Localization.T("custom.editor.skin_tone");
            if (embarkSecHair != null) embarkSecHair.text = Localization.T("custom.editor.hair_section");
            if (embarkLblHairStyle != null) embarkLblHairStyle.text = Localization.T("custom.editor.hair_style");
            if (embarkLblHairColor != null) embarkLblHairColor.text = Localization.T("custom.editor.hair_color");
            if (embarkLblFacialHair != null) embarkLblFacialHair.text = Localization.T("custom.editor.facial_hair");
            if (embarkSecFace != null) embarkSecFace.text = Localization.T("custom.editor.face_section");
            if (embarkLblFaceDetail != null) embarkLblFaceDetail.text = Localization.T("custom.editor.face_detail");
            if (embarkSecOutfit != null) embarkSecOutfit.text = Localization.T("custom.editor.outfit_section");
            if (embarkLblOutfit != null) embarkLblOutfit.text = Localization.T("custom.editor.outfit");
            if (embarkLblCloth1 != null) embarkLblCloth1.text = Localization.T("custom.editor.cloth_primary");
            if (embarkLblCloth2 != null) embarkLblCloth2.text = Localization.T("custom.editor.cloth_secondary");
            if (embarkLaunchBtn != null) embarkLaunchBtn.text = Localization.T("embark.launch");
            if (carnetCloseBottom != null) carnetCloseBottom.text = Localization.T("ui.carnet.close");
            if (carnetHungerLabel != null) carnetHungerLabel.text = Localization.T("ui.carnet.hunger");
            if (carnetEnergyLabel != null) carnetEnergyLabel.text = Localization.T("ui.carnet.energy");
            if (carnetMoraleLabel != null) carnetMoraleLabel.text = Localization.T("ui.carnet.morale");
            if (carnetHealthLabel != null) carnetHealthLabel.text = Localization.T("ui.carnet.health");

            if (eventHint != null) eventHint.text = Localization.T("ui.event.hint");
            if (eventOutcomeHeading != null) eventOutcomeHeading.text = Localization.T("ui.event.outcome");
            if (eventEffectsHeading != null) eventEffectsHeading.text = Localization.T("ui.event.effects");
            if (eventContinue != null) eventContinue.text = Localization.T("ui.event.continue");

            if (relationsTitle != null) relationsTitle.text = Localization.T("ui.relations.title");
            if (relationsSubtitle != null) relationsSubtitle.text = Localization.T("ui.relations.subtitle");
            if (relationsCloseBottom != null) relationsCloseBottom.text = Localization.T("ui.relations.close");

            if (mapTitle != null) mapTitle.text = Localization.T("ui.map.title");
            if (mapSubtitle != null)
                mapSubtitle.text = Localization.T("ui.map.subtitle", database.config != null ? database.config.windCycleTurns : 3);
            if (mapRoutesTitle != null) mapRoutesTitle.text = Localization.T("ui.map.routes");
            if (mapSail != null) mapSail.text = Localization.T("ui.map.sail");
            if (mapLoot != null) mapLoot.text = Localization.T("ui.map.loot");
            if (mapTakeoff != null) mapTakeoff.text = Localization.T("ui.map.takeoff");
            if (mapCloseBottom != null) mapCloseBottom.text = Localization.T("ui.map.close");

            if (lootTitle != null) lootTitle.text = Localization.T("ui.loot.title");
            if (lootConfirm != null) lootConfirm.text = Localization.T("ui.loot.confirm");
            if (lootCancel != null) lootCancel.text = Localization.T("ui.loot.cancel");

            if (helpTitle != null) helpTitle.text = Localization.T("ui.help.title");
            if (helpSubtitle != null) helpSubtitle.text = Localization.T("ui.help.subtitle");
            if (helpBody != null)
                helpBody.text = Localization.T(
                    "ui.help.body",
                    database.config != null ? database.config.difficultyTierTurns : 8);
            if (helpCloseBottom != null) helpCloseBottom.text = Localization.T("ui.help.close");

            if (debugTitle != null) debugTitle.text = Localization.T("ui.debug.title");
            SetButtonText("debug-food", "ui.debug.food");
            SetButtonText("debug-material", "ui.debug.material");
            SetButtonText("debug-recruit", "ui.debug.recruit");
            SetButtonText("debug-heal", "ui.debug.heal");
            SetButtonText("debug-damage", "ui.debug.damage");
            SetButtonText("debug-repair", "ui.debug.repair");
            SetButtonText("debug-kill", "ui.debug.kill");
            SetButtonText("debug-defeat", "ui.debug.defeat");
            SetButtonText("debug-event", "ui.debug.event");
            if (debugLanguageButton != null)
                debugLanguageButton.text = Localization.T("ui.debug.language", Localization.LanguageLabel(Localization.CurrentLanguage));
            if (debugNote != null) debugNote.text = Localization.T("ui.debug.note");

            if (gameOverTitle != null) gameOverTitle.text = Localization.T("ui.gameover.title");
            if (gameOverSummaryTitle != null) gameOverSummaryTitle.text = Localization.T("ui.gameover.summary");
            if (windShiftEyebrow != null) windShiftEyebrow.text = Localization.T("ui.wind_shift.eyebrow");
            if (windShiftTitle != null) windShiftTitle.text = Localization.T("ui.wind_shift.title");
            if (windShiftClose != null) windShiftClose.text = Localization.T("ui.wind_shift.close");
            if (restartButton != null) restartButton.text = Localization.T("ui.gameover.restart");

            if (stationHelmTitle != null) stationHelmTitle.text = Localization.T("station.helm");
            if (stationMastTitle != null) stationMastTitle.text = Localization.T("station.mast");
            if (stationVigiaTitle != null) stationVigiaTitle.text = Localization.T("station.crow_nest");
            if (tooltipLblEffect != null) tooltipLblEffect.text = Localization.T("ui.tooltip.lbl_effect");
            if (tooltipLblCrew != null) tooltipLblCrew.text = Localization.T("ui.tooltip.lbl_crew");
            if (viewModeLabel != null) viewModeLabel.text = isCurrentlyExteriorView ? Localization.T("view.mode_exterior") : Localization.T("view.mode_xray");
            if (menuHudBtn != null) menuHudBtn.text = Localization.T("ui.menu_button");

            // Localización del Menú Principal (Pantalla de Inicio)
            RefreshMainMenu();

            // Localización de Modal de Ajustes
            if (settingsTitle != null) settingsTitle.text = Localization.T("settings.title");
            if (settingsLblLanguage != null) settingsLblLanguage.text = Localization.T("settings.language");
            if (settingsLblMaster != null) settingsLblMaster.text = Localization.T("settings.master_volume");
            if (settingsLblMusic != null) settingsLblMusic.text = Localization.T("settings.music_volume");
            if (settingsLblSfx != null) settingsLblSfx.text = Localization.T("settings.sfx_volume");
            if (settingsLblFullscreen != null) settingsLblFullscreen.text = Localization.T("settings.fullscreen");
            if (settingsBtnResetTutorials != null) settingsBtnResetTutorials.text = Localization.T("settings.reset_tutorials");
            if (settingsCloseBottom != null) settingsCloseBottom.text = Localization.T("settings.close");

            if (settingsLangEs != null)
            {
                if (Localization.CurrentLanguage == GameLanguage.Spanish)
                    settingsLangEs.AddToClassList("active");
                else
                    settingsLangEs.RemoveFromClassList("active");
            }
            if (settingsLangEn != null)
            {
                if (Localization.CurrentLanguage == GameLanguage.English)
                    settingsLangEn.AddToClassList("active");
                else
                    settingsLangEn.RemoveFromClassList("active");
            }

            // Localización de Modal de Pausa
            if (pauseTitle != null) pauseTitle.text = Localization.T("pause.title");
            if (pauseBtnResume != null) pauseBtnResume.text = Localization.T("pause.resume");
            if (pauseBtnSave != null) pauseBtnSave.text = Localization.T("pause.save");
            if (pauseBtnLoad != null) pauseBtnLoad.text = Localization.T("pause.load");
            if (pauseBtnSettings != null) pauseBtnSettings.text = Localization.T("pause.settings");
            if (pauseBtnMainMenu != null) pauseBtnMainMenu.text = Localization.T("pause.main_menu");
            if (pauseBtnQuit != null) pauseBtnQuit.text = Localization.T("pause.quit");

            // Localización de Modal de Ranuras de Guardado
            if (slotsBtnCloseBottom != null) slotsBtnCloseBottom.text = Localization.T("slots.close");
            if (slotsActiveLabel != null) slotsActiveLabel.text = Localization.T("slots.active_indicator", SaveSystem.ActiveSlotIndex + 1);
            if (IsOpen(slotsModal)) PopulateSlots();

            Label charEditorPreviewRole = root != null ? root.Q<Label>("char-editor-preview-role") : null;
            if (charEditorPreviewRole != null) charEditorPreviewRole.text = Localization.T("custom.editor.role_default");

            Button embarkRandomBtn = root != null ? root.Q<Button>("embark-ship-random") : null;
            if (embarkRandomBtn != null) embarkRandomBtn.text = Localization.T("embark.random");
        }

        private void SetButtonText(string elementName, string key)
        {
            Button button = root.Q<Button>(elementName);
            if (button != null)
                button.text = Localization.T(key);
        }

        private void ToggleLanguage()
        {
            Localization.SetLanguage(Localization.CurrentLanguage == GameLanguage.English
                ? GameLanguage.Spanish
                : GameLanguage.English);
        }

        private void RefreshMainMenu()
        {
            if (menuTitle != null) menuTitle.text = Localization.T("menu.title");
            if (menuSubtitle != null) menuSubtitle.text = Localization.T("menu.subtitle");
            if (menuTagline != null) menuTagline.text = Localization.T("menu.tagline");

            if (menuBtnNewText != null) menuBtnNewText.text = Localization.T("menu.new_game");
            if (menuBtnNewSub != null) menuBtnNewSub.text = Localization.T("menu.new_game_sub");
            if (menuBtnContinueText != null) menuBtnContinueText.text = Localization.T("menu.continue");
            if (menuBtnSettingsText != null) menuBtnSettingsText.text = Localization.T("menu.settings");
            if (menuBtnSettingsSub != null) menuBtnSettingsSub.text = Localization.T("menu.settings_sub");
            if (menuBtnQuitText != null) menuBtnQuitText.text = Localization.T("menu.quit");
            if (menuBtnQuitSub != null) menuBtnQuitSub.text = Localization.T("menu.quit_sub");

            if (menuVersion != null) menuVersion.text = Localization.T("menu.version");
            if (menuBtnQuickLang != null)
                menuBtnQuickLang.text = Localization.CurrentLanguage == GameLanguage.Spanish ? "ES" : "EN";

            // Verificar si hay alguna partida guardada en cualquiera de las 4 ranuras
            bool hasSave = SaveSystem.HasAnySave();
            if (menuBtnContinue != null)
            {
                menuBtnContinue.SetEnabled(hasSave);
                if (hasSave)
                {
                    int recentSlot = SaveSystem.GetMostRecentSlotIndex();
                    SaveHeaderInfo header = SaveSystem.GetSaveHeader(recentSlot);
                    if (menuBtnSaveMeta != null)
                        menuBtnSaveMeta.text = Localization.T("slots.slot_format", recentSlot + 1, header.FormattedSummary);
                }
                else
                {
                    if (menuBtnSaveMeta != null)
                        menuBtnSaveMeta.text = Localization.T("menu.no_save");
                }
            }
        }

        private void ToggleQuickLanguage()
        {
            SetLanguage(Localization.CurrentLanguage == GameLanguage.Spanish ? GameLanguage.English : GameLanguage.Spanish);
        }

        private void SetLanguage(GameLanguage lang)
        {
            Localization.SetLanguage(lang);
            ApplyLocalization();
        }

        private void OnNewGameClicked()
        {
            OpenSlotsModal(SlotModalMode.ChooseNew);
        }

        private void OnContinueClicked()
        {
            OpenSlotsModal(SlotModalMode.Load);
        }

        private void OpenSettingsModal()
        {
            if (settingsModal == null)
                return;

            if (settingsResetFeedback != null)
                settingsResetFeedback.AddToClassList("hidden");

            settingsModal.RemoveFromClassList("hidden");
            settingsModal.style.display = DisplayStyle.Flex;
        }

        private void HideSettingsModal()
        {
            if (settingsModal != null)
            {
                settingsModal.AddToClassList("hidden");
                settingsModal.style.display = DisplayStyle.None;
            }
        }

        private void ResetTutorials()
        {
            PlayerPrefs.DeleteKey(OnboardingPrefsKey);
            if (settingsResetFeedback != null)
            {
                settingsResetFeedback.text = Localization.T("settings.reset_tutorials_done");
                settingsResetFeedback.RemoveFromClassList("hidden");
            }
        }

        private void TogglePauseMenu()
        {
            if (pauseModal == null)
                return;

            if (IsOpen(pauseModal))
            {
                HidePauseMenu();
            }
            else
            {
                if (pauseSubtitle != null && controller != null && controller.State != null)
                {
                    pauseSubtitle.text = $"{controller.State.ShipName} • {Localization.T("ui.turn", controller.State.Turn)}";
                }

                if (pauseToast != null)
                    pauseToast.AddToClassList("hidden");

                if (pauseBtnLoad != null)
                    pauseBtnLoad.SetEnabled(SaveSystem.HasAnySave());

                pauseModal.RemoveFromClassList("hidden");
                pauseModal.style.display = DisplayStyle.Flex;
            }
        }

        private void HidePauseMenu()
        {
            if (pauseModal != null)
            {
                pauseModal.AddToClassList("hidden");
                pauseModal.style.display = DisplayStyle.None;
            }
        }

        public void OpenSlotsModal(SlotModalMode mode)
        {
            currentSlotMode = mode;

            if (slotsTitle != null)
            {
                switch (mode)
                {
                    case SlotModalMode.Load:
                        slotsTitle.text = Localization.T("slots.title_load", "CARGAR PARTIDA");
                        if (slotsSubtitle != null) slotsSubtitle.text = Localization.T("slots.subtitle_load", "Selecciona una ranura para reanudar tu travesía.");
                        break;
                    case SlotModalMode.Save:
                        slotsTitle.text = Localization.T("slots.title_save", "GUARDAR PARTIDA");
                        if (slotsSubtitle != null) slotsSubtitle.text = Localization.T("slots.subtitle_save", "Selecciona una ranura donde registrar tu progreso.");
                        break;
                    case SlotModalMode.ChooseNew:
                        slotsTitle.text = Localization.T("slots.title_new", "ELEGIR RANURA DE PARTIDA");
                        if (slotsSubtitle != null) slotsSubtitle.text = Localization.T("slots.subtitle_new", "Selecciona una ranura para comenzar tu nueva expedición.");
                        break;
                }
            }

            if (slotsActiveLabel != null)
            {
                slotsActiveLabel.text = Localization.T("slots.active_indicator", SaveSystem.ActiveSlotIndex + 1);
            }

            if (slotsFeedbackToast != null)
                slotsFeedbackToast.AddToClassList("hidden");

            PopulateSlots();

            if (slotsModal != null)
            {
                slotsModal.RemoveFromClassList("hidden");
                slotsModal.style.display = DisplayStyle.Flex;
            }
        }

        public void HideSlotsModal()
        {
            if (slotsModal != null)
            {
                slotsModal.AddToClassList("hidden");
                slotsModal.style.display = DisplayStyle.None;
            }
        }

        private void PopulateSlots()
        {
            List<SaveHeaderInfo> headers = SaveSystem.GetAllSlotHeaders();
            int activeSlot = SaveSystem.ActiveSlotIndex;

            if (slotsActiveLabel != null)
                slotsActiveLabel.text = Localization.T("slots.active_indicator", activeSlot + 1);

            for (int i = 0; i < 4; i++)
            {
                SaveHeaderInfo h = headers[i];
                VisualElement card = slotCards[i];
                if (card == null) continue;

                bool isActive = (i == activeSlot);
                if (isActive)
                    card.AddToClassList("is-active");
                else
                    card.RemoveFromClassList("is-active");

                if (h.Exists)
                    card.RemoveFromClassList("is-empty");
                else
                    card.AddToClassList("is-empty");

                if (slotTitles[i] != null)
                    slotTitles[i].text = Localization.T("slots.slot_header", i + 1);

                if (slotBadges[i] != null)
                {
                    if (isActive)
                    {
                        slotBadges[i].RemoveFromClassList("hidden");
                        slotBadges[i].text = Localization.T("slots.active_badge", "ACTIVA");
                    }
                    else
                    {
                        slotBadges[i].AddToClassList("hidden");
                    }
                }

                if (slotDates[i] != null)
                    slotDates[i].text = h.Exists ? h.SavedAt : string.Empty;

                if (slotShips[i] != null)
                    slotShips[i].text = h.Exists ? h.AirshipName : Localization.T("slots.empty", "Ranura Vacía");

                if (slotMetas[i] != null)
                {
                    slotMetas[i].text = h.Exists
                        ? Localization.T("slots.meta_format", h.TurnNumber, h.CrewCount, h.HullIntegrity, h.Food, h.Materials)
                        : Localization.T("slots.empty_desc", "Sin expedición guardada.");
                }

                if (slotBtnsPrimary[i] != null)
                {
                    switch (currentSlotMode)
                    {
                        case SlotModalMode.Load:
                            slotBtnsPrimary[i].text = Localization.T("slots.btn_load", "CARGAR");
                            slotBtnsPrimary[i].SetEnabled(h.Exists);
                            break;
                        case SlotModalMode.Save:
                            slotBtnsPrimary[i].text = h.Exists ? Localization.T("slots.btn_overwrite", "SOBRESCRIBIR") : Localization.T("slots.btn_save", "GUARDAR AQUÍ");
                            slotBtnsPrimary[i].SetEnabled(true);
                            break;
                        case SlotModalMode.ChooseNew:
                            slotBtnsPrimary[i].text = h.Exists ? Localization.T("slots.btn_overwrite", "SOBRESCRIBIR") : Localization.T("slots.btn_new", "NUEVA PARTIDA");
                            slotBtnsPrimary[i].SetEnabled(true);
                            break;
                    }
                }

                if (slotBtnsDelete[i] != null)
                {
                    if (h.Exists)
                    {
                        slotBtnsDelete[i].RemoveFromClassList("hidden");
                        slotBtnsDelete[i].text = Localization.T("slots.btn_delete", "BORRAR");
                    }
                    else
                    {
                        slotBtnsDelete[i].AddToClassList("hidden");
                    }
                }
            }
        }

        private void OnSlotPrimaryClicked(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 4) return;

            switch (currentSlotMode)
            {
                case SlotModalMode.Save:
                    if (controller != null && controller.State != null)
                    {
                        SaveSystem.ActiveSlotIndex = slotIndex;
                        bool saved = SaveSystem.Save(controller.State, slotIndex);
                        if (saved)
                        {
                            ShowSlotsToast(Localization.T("slots.toast_saved", slotIndex + 1));
                            PopulateSlots();
                            RefreshMainMenu();
                        }
                    }
                    break;

                case SlotModalMode.Load:
                    if (SaveSystem.HasSave(slotIndex) && controller != null && controller.State != null)
                    {
                        SaveSystem.ActiveSlotIndex = slotIndex;
                        bool loaded = SaveSystem.Load(controller.State, database, slotIndex);
                        if (loaded)
                        {
                            HideSlotsModal();
                            HidePauseMenu();
                            isMainMenuActive = false;
                            root.RemoveFromClassList("in-main-menu");
                            if (mainMenuOverlay != null)
                                mainMenuOverlay.AddToClassList("hidden");

                            Hide(embarkModal);
                            SetTargetZoom(1.0f);
                            targetPanOffset = Vector2.zero;
                            Refresh();
                        }
                    }
                    break;

                case SlotModalMode.ChooseNew:
                    SaveSystem.ActiveSlotIndex = slotIndex;
                    HideSlotsModal();
                    isMainMenuActive = false;
                    root.RemoveFromClassList("in-main-menu");
                    if (mainMenuOverlay != null)
                        mainMenuOverlay.AddToClassList("hidden");

                    SetTargetZoom(1.0f);
                    targetPanOffset = Vector2.zero;

                    if (controller != null)
                    {
                        controller.Initialize(database);
                        OpenEmbarkationModal();
                        Refresh();
                    }
                    break;
            }
        }

        private void OnSlotDeleteClicked(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 4) return;
            SaveSystem.DeleteSave(slotIndex);
            ShowSlotsToast(Localization.T("slots.toast_deleted", slotIndex + 1));
            PopulateSlots();
            RefreshMainMenu();
        }

        private void ShowSlotsToast(string message)
        {
            if (slotsFeedbackToast != null)
            {
                slotsFeedbackToast.text = message;
                slotsFeedbackToast.RemoveFromClassList("hidden");
                slotsToastTimer = 2.5f;
            }
        }

        private void OnGameSavedHandler(int slotIndex, int turn)
        {
            if (autosaveToast != null && autosaveText != null)
            {
                autosaveText.text = Localization.T("slots.toast_autosave", slotIndex + 1, turn);
                autosaveToast.RemoveFromClassList("hidden");
                autosaveToast.style.display = DisplayStyle.Flex;
                autosaveToastTimer = 2.4f;
            }
        }

        private void OnSaveGameClicked()
        {
            OpenSlotsModal(SlotModalMode.Save);
        }

        private void OnLoadGameClicked()
        {
            OpenSlotsModal(SlotModalMode.Load);
        }

        private void ShowPauseToast(string message)
        {
            if (pauseToast != null)
            {
                pauseToast.text = message;
                pauseToast.RemoveFromClassList("hidden");
                pauseToastTimer = 2.5f;
            }
        }

        private void ReturnToMainMenu()
        {
            HidePauseMenu();
            HideSettingsModal();
            HideSlotsModal();
            Hide(embarkModal);
            HideCarnet();
            HideMap();
            HideRelations();
            HideBuild();
            HideDebug();

            isMainMenuActive = true;
            root.AddToClassList("in-main-menu");
            if (mainMenuOverlay != null)
            {
                mainMenuOverlay.RemoveFromClassList("hidden");
                mainMenuOverlay.style.display = DisplayStyle.Flex;
            }

            SetTargetZoom(0.85f);
            targetElevation = 0f;
            cameraElevation = 0f;
            targetPanOffset = new Vector2(170f, 15f);
            exteriorHullOpacity = 0f;

            RefreshMainMenu();
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ApplyBackgroundArt()
        {
            if (controller != null && controller.State != null)
            {
                UpdateEnvironment(controller.State);
                return;
            }

            Sprite deepSky = (database != null && database.skySprite != null) ? database.skySprite : null;
            Sprite foreSky = (database != null && database.skyForeSprite != null) ? database.skyForeSprite : null;

            if (skyDeepTile0 != null && deepSky != null) skyDeepTile0.style.backgroundImage = new StyleBackground(deepSky);
            if (skyDeepTile1 != null && deepSky != null) skyDeepTile1.style.backgroundImage = new StyleBackground(deepSky);
            if (skyForeTile0 != null && foreSky != null) skyForeTile0.style.backgroundImage = new StyleBackground(foreSky);
            if (skyForeTile1 != null && foreSky != null) skyForeTile1.style.backgroundImage = new StyleBackground(foreSky);

            VisualElement sky = root.Q<VisualElement>("sky");
            if (sky != null) sky.style.backgroundImage = StyleKeyword.None;

            if (shipElement == null)
                return;

            Vector2 shipSize = ShipSize;
            shipElement.style.width = shipSize.x;
            shipElement.style.height = shipSize.y;
            shipElement.style.left = (ReferenceWidth - shipSize.x) * 0.5f;
            // shipElement.style.top gestionado fluidamente por AnimateEnvironment

            if (database != null && database.shipBalloonSprite != null && database.shipInteriorHullSprite != null)
            {
                shipElement.style.backgroundImage = StyleKeyword.None;
                if (shipBalloon != null) shipBalloon.style.backgroundImage = new StyleBackground(database.shipBalloonSprite);
                if (shipInteriorHull != null) shipInteriorHull.style.backgroundImage = new StyleBackground(database.shipInteriorHullSprite);
            }
            else if (database != null && database.shipHullSprite != null)
            {
                shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);
            }

            if (database != null && database.flightGroundAerialSprite != null)
            {
                if (flightGroundTile0 != null) flightGroundTile0.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
                if (flightGroundTile1 != null) flightGroundTile1.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
            }
            if (shipGroundShadow != null && database != null && database.shipGroundShadowSprite != null)
            {
                shipGroundShadow.style.backgroundImage = new StyleBackground(database.shipGroundShadowSprite);
            }

            Sprite coverSprite = database != null 
                ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                : null;

            if (shipExteriorCover != null && coverSprite != null)
                shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);
        }

        private void UpdateEnvironment(GameState state)
        {
            VisualElement sky = root.Q<VisualElement>("sky");
            if (sky == null || shipElement == null)
                return;

            Sprite coverSprite = database != null 
                ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                : null;

            if (shipExteriorCover != null && coverSprite != null)
                shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);

            Vector2 shipSize = ShipSize;
            shipElement.style.width = shipSize.x;
            shipElement.style.height = shipSize.y;
            shipElement.style.left = (ReferenceWidth - shipSize.x) * 0.5f;

            bool isLanded = state != null && state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            Sprite deepSky = null;
            Sprite foreSky = null;

            if (isLanded)
            {
                // shipElement.style.top gestionado fluidamente por AnimateEnvironment
                if (database.shipLandedSprite != null)
                    shipElement.style.backgroundImage = new StyleBackground(database.shipLandedSprite);
                else if (database.shipHullSprite != null)
                    shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);

                MapNodeDefinition currentNode = MapSystem.GetNodeDefinition(state, state.Map.CurrentNodeIndex);
                BiomeDefinition biome = currentNode != null ? currentNode.biome : null;

                if (biome != null)
                {
                    if (biome.backgroundSky != null)
                    {
                        deepSky = biome.backgroundSky;
                        foreSky = null;
                    }
                    else
                    {
                        sky.style.backgroundColor = biome.ambientColor;
                    }

                    if (groundElement != null)
                    {
                        groundElement.AddToClassList("is-visible");
                        if (biome.groundLandscape != null)
                        {
                            groundElement.style.backgroundImage = new StyleBackground(biome.groundLandscape);
                        }
                        else
                        {
                            groundElement.style.backgroundImage = StyleKeyword.None;
                            groundElement.style.backgroundColor = biome.groundColor;
                        }
                    }
                }
            }
            else
            {
                shipElement.style.top = 80f;
                if (database != null && database.shipBalloonSprite != null && database.shipInteriorHullSprite != null)
                {
                    shipElement.style.backgroundImage = StyleKeyword.None;
                    if (shipBalloon != null) shipBalloon.style.backgroundImage = new StyleBackground(database.shipBalloonSprite);
                    if (shipInteriorHull != null) shipInteriorHull.style.backgroundImage = new StyleBackground(database.shipInteriorHullSprite);
                }
                else if (database != null && database.shipHullSprite != null)
                {
                    shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);
                }

                if (database != null)
                {
                    deepSky = database.TerrainDeep;
                    foreSky = database.TerrainFore;
                }
                else
                {
                    sky.style.backgroundColor = new Color(0.66f, 0.71f, 0.96f, 1f);
                }

                if (groundElement != null)
                    groundElement.RemoveFromClassList("is-visible");
            }

            Sprite skyDay = (database != null) ? database.SkyDay : null;
            if (skyDay != null)
            {
                if (skyBgTile0 != null) skyBgTile0.style.backgroundImage = new StyleBackground(skyDay);
                if (skyBgTile1 != null) skyBgTile1.style.backgroundImage = new StyleBackground(skyDay);
            }
            else
            {
                if (skyBgTile0 != null) skyBgTile0.style.backgroundImage = StyleKeyword.None;
                if (skyBgTile1 != null) skyBgTile1.style.backgroundImage = StyleKeyword.None;
            }

            if (deepSky != null)
            {
                if (skyDeepTile0 != null) skyDeepTile0.style.backgroundImage = new StyleBackground(deepSky);
                if (skyDeepTile1 != null) skyDeepTile1.style.backgroundImage = new StyleBackground(deepSky);
            }
            else
            {
                if (skyDeepTile0 != null) skyDeepTile0.style.backgroundImage = StyleKeyword.None;
                if (skyDeepTile1 != null) skyDeepTile1.style.backgroundImage = StyleKeyword.None;
            }

            if (foreSky != null)
            {
                if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = new StyleBackground(foreSky);
                if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = new StyleBackground(foreSky);
            }
            else
            {
                if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = StyleKeyword.None;
                if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = StyleKeyword.None;
            }

            sky.style.backgroundImage = StyleKeyword.None;
        }

        private void CheckWindShiftModal(GameState state)
        {
            if (state == null || state.Map == null || windShiftModal == null)
                return;

            if (state.Map.WindShiftOccurredThisTurn)
            {
                state.Map.WindShiftOccurredThisTurn = false;
                if (windShiftName != null)
                    windShiftName.text = state.Map.LastShiftPatternName;
                if (windShiftDesc != null)
                    windShiftDesc.text = state.Map.LastShiftSubtitle;

                Show(windShiftModal);
            }
        }

        private void LayoutRoom(RoomSlotUI room)
        {
            Vector2 position = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
            Vector2 size = RoomSize;
            room.Root.style.width = size.x;
            room.Root.style.height = size.y;
            room.Root.style.left = position.x - size.x * 0.5f;
            room.Root.style.top = position.y - size.y * 0.5f;
        }

        private void Refresh()
        {
            if (!initialized || controller == null || controller.State == null)
                return;

            GameState state = controller.State;

            turnLabel.text = Localization.T("ui.turn", state.Turn);
            foodValue.text = state.Food.ToString();
            materialValue.text = state.Materials.ToString();
            peopleValue.text = $"{state.LivingCrewCount}/{state.CrewCapacity}";
            moraleValue.text = $"{state.AverageMorale:0}";
            integrityValue.text = $"{state.Integrity:0}%";

            SetValueState(foodValue, state.Food, 3f, 0f);
            SetValueState(materialValue, state.Materials, 10f, 0f);
            SetValueState(moraleValue, state.AverageMorale, 60f, 30f);
            SetValueState(integrityValue, state.Integrity, 60f, 30f);

            for (int i = 0; i < crewCards.Count; i++)
            {
                CrewMember crew = i < state.Crew.Count ? state.Crew[i] : null;
                crewCards[i].SetCrew(crew, crew != null && crew == controller.SelectedCrew);
            }

            UpdateCrewTokens(state);

            for (int i = 0; i < roomSlots.Count; i++)
            {
                RoomState room = state.Rooms[roomSlots[i].SlotIndex];
                roomSlots[i].SetRoom(room, state, cachedEmptyRoomSprite);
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
            bool interactable = !gameOver && !pendingEvent;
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

            UpdateLocationChip(state);
            UpdateMapButton(state);
            UpdateThreatChip(state);
            UpdateLog();
            UpdateEventModal(state);
            UpdateGameOver(state);
            UpdateEnvironment(state);
            CheckWindShiftModal(state);

            if (IsOpen(buildModal))
                RefreshBuildModal();

            if (IsOpen(carnetModal))
                RefreshCarnet();

            if (IsOpen(relationsModal))
                RefreshRelations();

            if (IsOpen(mapModal))
                RefreshMap();

            if (IsOpen(lootModal))
                RefreshLootModal();
        }

        private void UpdateCrewTokens(GameState state)
        {
            int crewCount = Mathf.Min(state.Crew.Count, crewTokens.Count);
            Vector2 tokenSize = TokenSize;
            Vector2[] centers = new Vector2[crewTokens.Count];
            float centerX = 0f;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                centers[i] = CanvasToShipUi(GetDeckCanvasPosition(i));
                if (i < crewCount)
                    centerX += centers[i].x;
            }

            if (crewCount > 0)
                centerX /= crewCount;

            float shipCenterX = ShipSize.x * 0.5f;
            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewMember crew = i < state.Crew.Count ? state.Crew[i] : null;
                CrewTokenUI token = crewTokens[i];
                float left = centers[i].x - centerX + shipCenterX - tokenSize.x * 0.5f;
                float top = centers[i].y - tokenSize.y * 0.5f;
                token.DeckLeft = left;
                token.DeckTop = top;

                if (!token.MotionInitialized)
                {
                    token.MotionInitialized = true;
                    token.CurrentLeft = left;
                    token.CurrentTop = top;
                    token.TargetLeft = left;
                    token.TargetTop = top;
                    token.NextWanderTime = Time.time + UnityEngine.Random.Range(0.4f, 2f) + i * 0.25f;
                    token.Root.style.left = left;
                    token.Root.style.top = top;
                }

                token.SetCrew(crew, crew != null && crew == controller.SelectedCrew);
            }
        }

        #region Animaciones de Ambiente y Personajes

        private void InitCloudEnvironment()
        {
            if (cloudsContainer == null) return;
            cloudsContainer.Clear();
            if (foreWindContainer != null) foreWindContainer.Clear();
            cloudItems.Clear();

            int cloudCount = (database != null && database.maxActiveClouds > 0) ? database.maxActiveClouds : 14;

            // 1. Capa de Nubes Vivas del Cielo
            for (int i = 0; i < cloudCount; i++)
            {
                CloudCategory cat = null;
                Sprite sp = (database != null) ? database.GetRandomCloudSprite(out cat) : null;
                if (sp == null) continue;

                VisualElement el = new VisualElement();
                el.AddToClassList("cloud-element");
                el.pickingMode = PickingMode.Ignore;
                el.style.backgroundImage = new StyleBackground(sp);

                float scale = (cat != null) ? UnityEngine.Random.Range(cat.minScale, cat.maxScale) : 1f;
                float baseWidth = 950f;
                if (cat != null)
                {
                    if (cat.categoryId == "grande") baseWidth = 1250f;
                    else if (cat.categoryId == "mediana") baseWidth = 950f;
                    else if (cat.categoryId == "pequeña") baseWidth = 720f;
                    else if (cat.categoryId == "debil") baseWidth = 1450f;
                }

                float w = baseWidth * scale;
                float h = w / 2.083f; // aspect ratio 2083x1000
                el.style.width = w;
                el.style.height = h;

                float minOp = (cat != null) ? cat.minOpacity : 0.6f;
                float maxOp = (cat != null) ? cat.maxOpacity : 0.9f;
                float targetOp = UnityEngine.Random.Range(minOp, maxOp);
                el.style.opacity = targetOp;

                float startX = (ReferenceWidth / (float)cloudCount) * i + UnityEngine.Random.Range(-90f, 90f);
                float minY = (cat != null) ? cat.minAltitude : 50f;
                float maxY = (cat != null) ? cat.maxAltitude : 600f;
                float startY = UnityEngine.Random.Range(minY, maxY);

                float minSpd = (cat != null) ? cat.minSpeed : 30f;
                float maxSpd = (cat != null) ? cat.maxSpeed : 60f;
                float speed = UnityEngine.Random.Range(minSpd, maxSpd);
                float pMult = (cat != null) ? cat.parallaxMult : 0.25f;

                cloudsContainer.Add(el);
                cloudItems.Add(new CloudItem
                {
                    Element = el,
                    X = startX,
                    Y = startY,
                    Width = w,
                    Height = h,
                    BaseSpeed = speed,
                    WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                    WaveAmp = UnityEngine.Random.Range(3f, 10f),
                    ParallaxMult = pMult,
                    TargetOpacity = targetOp,
                    IsWindStreak = false,
                    IsForeground = (cat != null && cat.isForeground),
                    Category = cat
                });
            }

            // 2. Estelas de Viento en Primer Plano
            if (foreWindContainer != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    VisualElement el = new VisualElement();
                    el.AddToClassList("cloud-element");
                    el.pickingMode = PickingMode.Ignore;
                    Sprite sp = CloudSpriteGenerator.WindStreak;
                    el.style.backgroundImage = new StyleBackground(sp);
                    float w = sp.rect.width * UnityEngine.Random.Range(1.0f, 1.8f);
                    float h = sp.rect.height * UnityEngine.Random.Range(1.0f, 1.5f);
                    el.style.width = w;
                    el.style.height = h;
                    el.style.opacity = UnityEngine.Random.Range(0.45f, 0.70f);

                    float startX = (ReferenceWidth / 4f) * i + UnityEngine.Random.Range(-60f, 60f);
                    float startY = UnityEngine.Random.Range(120f, 680f);

                    foreWindContainer.Add(el);
                    cloudItems.Add(new CloudItem
                    {
                        Element = el,
                        X = startX,
                        Y = startY,
                        Width = w,
                        Height = h,
                        BaseSpeed = UnityEngine.Random.Range(140f, 220f),
                        WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                        WaveAmp = UnityEngine.Random.Range(2f, 5f),
                        ParallaxMult = 0.45f,
                        TargetOpacity = 0.65f,
                        IsWindStreak = true,
                        IsForeground = true
                    });
                }
            }

            // 3. Capa de Nubes Bajas en Profundidad (debajo del casco pero sobre el suelo en Exterior Flight Mode)
            if (lowCloudsContainer != null)
            {
                lowCloudsContainer.Clear();
                lowCloudItems.Clear();
                int lowCount = (database != null && database.maxActiveLowClouds > 0) ? database.maxActiveLowClouds : 6;

                for (int i = 0; i < lowCount; i++)
                {
                    CloudCategory cat = null;
                    Sprite sp = (database != null) ? database.GetRandomCloudSprite(out cat, lowLayerOnly: true) : null;
                    if (sp == null) continue;

                    VisualElement el = new VisualElement();
                    el.AddToClassList("cloud-element");
                    el.pickingMode = PickingMode.Ignore;
                    el.style.backgroundImage = new StyleBackground(sp);

                    float scale = (cat != null) ? UnityEngine.Random.Range(cat.minScale, cat.maxScale) : 1f;
                    float baseWidth = (cat != null && cat.categoryId == "debil") ? 1400f : 850f;
                    float w = baseWidth * scale;
                    float h = w / 2.083f;
                    el.style.width = w;
                    el.style.height = h;
                    el.style.opacity = 0f;

                    float startX = (ReferenceWidth / (float)lowCount) * i + UnityEngine.Random.Range(-80f, 80f);
                    float startY = UnityEngine.Random.Range(420f, 760f);

                    float minSpd = (cat != null) ? cat.minSpeed : 25f;
                    float maxSpd = (cat != null) ? cat.maxSpeed : 55f;

                    lowCloudsContainer.Add(el);
                    lowCloudItems.Add(new CloudItem
                    {
                        Element = el,
                        X = startX,
                        Y = startY,
                        Width = w,
                        Height = h,
                        BaseSpeed = UnityEngine.Random.Range(minSpd, maxSpd),
                        WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                        WaveAmp = UnityEngine.Random.Range(3f, 8f),
                        ParallaxMult = 0.22f,
                        TargetOpacity = (cat != null) ? cat.maxOpacity : 0.65f,
                        IsWindStreak = false,
                        IsForeground = false,
                        Category = cat
                    });
                }
            }
        }

        private void AnimateEnvironment(float dt)
        {
            if (shipElement == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool isLanded = state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            bool isTraveling = state.Map != null && state.Map.Travel != null;

            float speedMult = isTraveling ? 2.6f : (isLanded ? 0.25f : 1.0f);
            float now = Time.time;

            // Suavizado dinámico del paneo de cámara
            currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, dt * 14f);

            // Actualizar nubes y corrientes de viento con efecto parallax al panear
            for (int i = 0; i < cloudItems.Count; i++)
            {
                CloudItem item = cloudItems[i];
                item.X -= item.BaseSpeed * speedMult * dt;
                float wave = Mathf.Sin(now * 0.9f + item.WavePhase) * item.WaveAmp;

                if (isLanded && item.IsWindStreak)
                {
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, 0f, dt * 4f);
                }
                else
                {
                    float targetOp = item.TargetOpacity;
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, targetOp, dt * 4f);
                }

                if (item.X < -item.Width - 60f)
                {
                    item.X = ReferenceWidth + UnityEngine.Random.Range(30f, 160f);
                    if (item.IsWindStreak)
                    {
                        item.Y = UnityEngine.Random.Range(100f, 700f);
                    }
                    else if (database != null)
                    {
                        CloudCategory newCat;
                        Sprite newSp = database.GetRandomCloudSprite(out newCat);
                        if (newSp != null && newCat != null)
                        {
                            item.Category = newCat;
                            item.Element.style.backgroundImage = new StyleBackground(newSp);
                            float scale = UnityEngine.Random.Range(newCat.minScale, newCat.maxScale);
                            float baseWidth = (newCat.categoryId == "grande") ? 1250f : ((newCat.categoryId == "mediana") ? 950f : ((newCat.categoryId == "pequeña") ? 720f : 1450f));
                            item.Width = baseWidth * scale;
                            item.Height = item.Width / 2.083f;
                            item.Element.style.width = item.Width;
                            item.Element.style.height = item.Height;
                            item.BaseSpeed = UnityEngine.Random.Range(newCat.minSpeed, newCat.maxSpeed);
                            item.TargetOpacity = UnityEngine.Random.Range(newCat.minOpacity, newCat.maxOpacity);
                            item.ParallaxMult = newCat.parallaxMult;
                            item.IsForeground = newCat.isForeground;
                            item.Y = UnityEngine.Random.Range(newCat.minAltitude, newCat.maxAltitude);
                        }
                    }
                }

                float parallaxMult = item.ParallaxMult;
                // Parallax vertical cinemático: al elevarse la cámara, las nubes descienden sutilmente
                float cloudElevationShift = cameraElevation * (item.IsForeground ? 55f : 30f);
                item.Element.style.left = item.X + currentPanOffset.x * parallaxMult;
                item.Element.style.top = item.Y + wave + currentPanOffset.y * parallaxMult + cloudElevationShift;
            }

            // Actualizar nubes bajas en profundidad (por debajo del casco pero sobre el suelo)
            for (int i = 0; i < lowCloudItems.Count; i++)
            {
                CloudItem item = lowCloudItems[i];
                item.X -= item.BaseSpeed * speedMult * 1.35f * dt;
                float wave = Mathf.Sin(now * 0.85f + item.WavePhase) * item.WaveAmp;

                if (item.X < -item.Width - 60f)
                {
                    item.X = ReferenceWidth + UnityEngine.Random.Range(30f, 150f);
                    if (database != null)
                    {
                        CloudCategory lowCat;
                        Sprite lowSp = database.GetRandomCloudSprite(out lowCat, lowLayerOnly: true);
                        if (lowSp != null && lowCat != null)
                        {
                            item.Category = lowCat;
                            item.Element.style.backgroundImage = new StyleBackground(lowSp);
                            float scale = UnityEngine.Random.Range(lowCat.minScale, lowCat.maxScale);
                            float baseWidth = (lowCat.categoryId == "debil") ? 1400f : 850f;
                            item.Width = baseWidth * scale;
                            item.Height = item.Width / 2.083f;
                            item.Element.style.width = item.Width;
                            item.Element.style.height = item.Height;
                            item.BaseSpeed = UnityEngine.Random.Range(lowCat.minSpeed, lowCat.maxSpeed);
                            item.TargetOpacity = UnityEngine.Random.Range(lowCat.minOpacity, lowCat.maxOpacity);
                        }
                    }
                    item.Y = UnityEngine.Random.Range(420f, 750f);
                }

                item.Element.style.left = item.X + currentPanOffset.x * 0.25f;
                item.Element.style.top = item.Y + wave + currentPanOffset.y * 0.25f + (cameraElevation * 45f);
                item.Element.style.opacity = cameraElevation * item.TargetOpacity;
            }

            // Física y flotación suave del barco volador
            float targetTop;
            float targetTilt;

            if (isLanded)
            {
                targetTop = 145f;
                targetTilt = 0f;
            }
            else
            {
                float heave = Mathf.Sin(now * 1.3f) * 6.5f;
                float pitch = Mathf.Sin(now * 0.85f) * 0.75f;

                if (isTraveling)
                {
                    float engineVibe = Mathf.Sin(now * 32f) * 1.2f;
                    targetTop = 80f + heave + engineVibe;
                    targetTilt = pitch - 1.2f; // Inclinación aerodinámica hacia adelante al navegar rápido
                }
                else
                {
                    float windBob = Mathf.Sin(now * 2.7f) * 1.8f;
                    targetTop = 80f + heave + windBob;
                    targetTilt = pitch;
                }
            }

            currentShipFloatingTop = Mathf.Lerp(currentShipFloatingTop, targetTop, dt * 8f);
            currentShipTilt = Mathf.Lerp(currentShipTilt, targetTilt, dt * 8f);

            // Interpolación suave de la elevación de cámara (crane move upwards & tilt down)
            cameraElevation = Mathf.Lerp(cameraElevation, isMainMenuActive ? 0f : targetElevation, dt * 8.5f);
            float smoothElevation = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
            exteriorHullOpacity = smoothElevation;

            // Inclinación de la cámara (tilt down a 45º): el cielo se desplaza físicamente hacia arriba saliendo del plano
            if (skyElement != null)
            {
                skyElement.style.top = Mathf.Lerp(0f, -680f, smoothElevation);
            }

            // Desplazamiento continuo horizontal cíclico y efecto Parallax multícapa:
            // 0. Capa de Cielo Diurno Panorámico (fondo_cielo_dia_2083x1000_v01): desplazamiento atmosférico sereno
            float baseBgSpeed = isTraveling ? 35f : (isLanded ? 0f : 12f);
            float bgScrollSpeed = baseBgSpeed * (isLanded ? 1f : speedMult);
            skyBgScrollX -= bgScrollSpeed * dt;
            if (skyBgScrollX <= -4000f)
                skyBgScrollX += 4000f;
            else if (skyBgScrollX > 0f)
                skyBgScrollX -= 4000f;

            if (skyBgTrack != null)
            {
                skyBgTrack.style.left = skyBgScrollX + currentPanOffset.x * 0.02f;
            }

            // 1. Capa Lejana / Profunda (fondo_fondo): movimiento suave y majestuoso
            float baseDeepSpeed = isTraveling ? 75f : (isLanded ? 0f : 26f);
            float deepScrollSpeed = baseDeepSpeed * (isLanded ? 1f : speedMult);
            skyDeepScrollX -= deepScrollSpeed * dt;
            if (skyDeepScrollX <= -4000f)
                skyDeepScrollX += 4000f;
            else if (skyDeepScrollX > 0f)
                skyDeepScrollX -= 4000f;

            if (skyDeepTrack != null)
            {
                skyDeepTrack.style.left = skyDeepScrollX + currentPanOffset.x * 0.04f;
            }

            // 2. Capa Cercana / Relieve (fondo_frente): desplazamiento más veloz y balanceo atmosférico desfasado
            float baseForeSpeed = isTraveling ? 180f : (isLanded ? 0f : 68f);
            float foreScrollSpeed = baseForeSpeed * (isLanded ? 1f : speedMult);
            skyForeScrollX -= foreScrollSpeed * dt;
            if (skyForeScrollX <= -4000f)
                skyForeScrollX += 4000f;
            else if (skyForeScrollX > 0f)
                skyForeScrollX -= 4000f;

            if (skyForeTrack != null)
            {
                float foreWave = Mathf.Sin(now * 0.65f) * 1.5f;
                skyForeTrack.style.left = skyForeScrollX + currentPanOffset.x * 0.12f;
                skyForeTrack.style.top = foreWave;
            }

            // Capa de Suelo en Vuelo Exterior con scrolling continuo y sombra del dirigible
            if (flightGroundLayer != null && !isLanded)
            {
                // Entra desde abajo físicamente hasta ocupar ~78% de la pantalla (cámara picada a 45º)
                float groundTargetTop = Mathf.Lerp(1080f, 220f, smoothElevation);
                flightGroundLayer.style.top = groundTargetTop + currentPanOffset.y * 0.15f;
                flightGroundLayer.style.opacity = 1.0f; // Opacidad constante y sólida una vez entra en encuadre

                // Desplazamiento continuo horizontal (de derecha a izquierda, opuesto al avance)
                float scrollSpeed = (isTraveling ? 340f : 170f) * speedMult;
                flightGroundScrollX -= scrollSpeed * dt;
                if (flightGroundScrollX <= -2048f)
                    flightGroundScrollX += 2048f;

                if (flightGroundTrack != null)
                {
                    flightGroundTrack.style.left = flightGroundScrollX + currentPanOffset.x * 0.15f;
                }

                // Sombra suave proyectada sobre el suelo en perspectiva 45º
                if (shipGroundShadow != null)
                {
                    float shadowX = (ReferenceWidth - 580f) * 0.5f + (currentPanOffset.x * 0.85f);
                    float shadowY = 320f + (currentShipFloatingTop - 80f) * 0.45f + (currentPanOffset.y * 0.15f);
                    float shadowSway = 1.0f + Mathf.Sin(now * 1.3f) * 0.04f;
                    shipGroundShadow.style.left = shadowX;
                    shipGroundShadow.style.top = shadowY;
                    shipGroundShadow.style.scale = new Scale(new Vector2(shadowSway * 1.15f, shadowSway * 0.95f));
                    shipGroundShadow.style.rotate = new Rotate(Angle.Degrees(currentShipTilt * 0.6f));
                    shipGroundShadow.style.opacity = smoothElevation * 0.72f;
                }
            }
            else if (flightGroundLayer != null)
            {
                flightGroundLayer.style.opacity = 0f;
            }

            // Transición vertical fluida: al elevarse la cámara, la nave se desplaza hacia abajo en el encuadre
            float elevationVerticalShift = Mathf.Lerp(0f, 120f, smoothElevation);
            float elevationTilt = Mathf.Lerp(0f, -2.0f, smoothElevation);

            float baseLeft = (ReferenceWidth - ShipSize.x) * 0.5f;
            shipElement.style.left = baseLeft + currentPanOffset.x;
            shipElement.style.top = currentShipFloatingTop + currentPanOffset.y + elevationVerticalShift;
            shipElement.style.rotate = new Rotate(Angle.Degrees(currentShipTilt + elevationTilt));

            // Escala imponente sin alejarse: la nave conserva su tamaño completo (~1.0x)
            currentZoom = Mathf.Lerp(currentZoom, targetZoom, dt * 10f);
            float displayScale = currentZoom * Mathf.Lerp(1.0f, 0.96f, smoothElevation);
            shipElement.style.scale = new Scale(new Vector2(displayScale, displayScale));

            // Pivote ajustado a perspectiva 2.5D al elevar la cámara
            float originY = Mathf.Lerp(55f, 40f, smoothElevation);
            shipElement.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(originY));

            // Globo superior: en vista picada 45º se eleva (-60px) para despejar toda la superficie ampliada de la cubierta
            if (shipBalloon != null)
            {
                float balloonYOffset = Mathf.Lerp(0f, -60f, smoothElevation);
                shipBalloon.style.top = balloonYOffset;
            }

            // Casco interior y salas: compresión vertical 3D y repliegue mecánico al desvanecerse
            float interiorFade = Mathf.SmoothStep(1f, 0f, smoothElevation);
            float interiorCompY = Mathf.Lerp(1.0f, 0.90f, smoothElevation);
            float interiorCompX = Mathf.Lerp(1.0f, 0.98f, smoothElevation);
            if (shipInteriorHull != null)
            {
                shipInteriorHull.style.opacity = interiorFade;
                shipInteriorHull.style.scale = new Scale(new Vector2(interiorCompX, interiorCompY));
                shipInteriorHull.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
            }

            // Bloqueo estricto de interacción/raycast para habitaciones interiores en Modo Exterior
            bool isExteriorMode = cameraElevation > 0.15f || targetElevation > 0.5f;
            PickingMode roomPickMode = isExteriorMode ? PickingMode.Ignore : PickingMode.Position;

            if (roomLayer != null)
            {
                roomLayer.style.opacity = interiorFade;
                roomLayer.style.scale = new Scale(new Vector2(interiorCompX, interiorCompY));
                roomLayer.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
                if (roomLayer.pickingMode != roomPickMode)
                    roomLayer.pickingMode = roomPickMode;
            }

            for (int i = 0; i < roomSlots.Count; i++)
            {
                RoomSlotUI slot = roomSlots[i];
                if (slot != null)
                {
                    if (slot.Root != null && slot.Root.pickingMode != roomPickMode)
                        slot.Root.pickingMode = roomPickMode;
                    if (slot.Hit != null && slot.Hit.pickingMode != roomPickMode)
                        slot.Hit.pickingMode = roomPickMode;
                    if (slot.Action != null && slot.Action.pickingMode != roomPickMode)
                        slot.Action.pickingMode = roomPickMode;
                }
            }

            if (isExteriorMode && isInteriorTooltipActive)
            {
                HideTooltip();
                isInteriorTooltipActive = false;
            }

            // Casco exterior con cubierta ovalada amplia (60% cubierta / 40% casco): despliegue vertical desde la línea de cubierta
            if (shipExteriorCover != null)
            {
                float hullAlpha = Mathf.SmoothStep(0f, 1f, smoothElevation);
                shipExteriorCover.style.opacity = hullAlpha;
                float exteriorUnfoldY = Mathf.Lerp(0.78f, 1.0f, smoothElevation);
                float exteriorUnfoldX = Mathf.Lerp(1.02f, 1.0f, smoothElevation);
                shipExteriorCover.style.scale = new Scale(new Vector2(exteriorUnfoldX, exteriorUnfoldY));
                shipExteriorCover.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
            }

            if (shipPerspectiveMasts != null)
            {
                shipPerspectiveMasts.style.opacity = smoothElevation;
            }

            if (propFlatMast != null)
            {
                // El mástil 2D plano se desvanece suavemente para dar paso a los mástiles en perspectiva
                propFlatMast.style.opacity = 1f - smoothElevation;
            }

            // Las estaciones de cubierta (timón, mástil, vigía) se sitúan en el eje central de la nueva cubierta 45º
            float deckElevationShift = Mathf.Lerp(0f, 48f, smoothElevation);
            if (exteriorStationsLayer != null)
            {
                exteriorStationsLayer.style.top = deckElevationShift;
            }
            if (stationVigia != null)
            {
                // Mantener el puesto de vigía alineado sobre la cofa alta del mástil
                stationVigia.style.top = 45f - deckElevationShift * 0.55f;
            }

            if (crewDeck != null)
            {
                // La tripulación en cubierta permanece visible con total nitidez
                crewDeck.style.opacity = 1.0f;
            }

            // Detección de cambio de modo para notificación HUD elegante
            bool nowExterior = exteriorHullOpacity > 0.50f;
            if (nowExterior != isCurrentlyExteriorView)
            {
                isCurrentlyExteriorView = nowExterior;
                ShowViewModeNotification(isCurrentlyExteriorView);
                UpdateViewButtonsState();
            }

            if (viewModePill != null && Time.time > viewPillHideTime && viewModePill.style.display == DisplayStyle.Flex)
            {
                viewModePill.AddToClassList("hidden");
                viewModePill.style.display = DisplayStyle.None;
            }

            // Rotación suave continua de la hélice según la velocidad de propulsión
            if (shipPropeller != null)
            {
                float spinSpeed = isTraveling ? 2800f : (isLanded ? 100f : 1400f);
                propellerAngle = (propellerAngle + spinSpeed * dt) % 360f;
                shipPropeller.style.rotate = new Rotate(Angle.Degrees(propellerAngle));
            }
        }

        private void AnimateTokens(float dt)
        {
            if (!initialized || controller == null || controller.State == null
                || controller.State.IsGameOver || controller.HasPendingEvent)
            {
                return;
            }

            float now = Time.time;
            Vector2 tokenSize = TokenSize;
            float shipCenter = ShipSize.x * 0.5f;
            float deckY = CanvasToShipUi(GetDeckCanvasPosition(0)).y;
            float smoothElevation = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
            float deckElevationShift = Mathf.Lerp(0f, 48f, smoothElevation);

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token.Crew == null || token.Crew.IsOnExpedition)
                {
                    token.Root.style.display = DisplayStyle.None;
                    continue;
                }

                token.Root.style.display = DisplayStyle.Flex;

                if (token.Pressed)
                {
                    token.Root.style.opacity = 1f;
                    if (token.StatusIcon != null) token.StatusIcon.text = "";
                    token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(now * 9f) * 8f));
                    token.Character.style.scale = new Scale(new Vector2(1.12f, 1.12f));
                    continue;
                }

                Vector2 target;
                bool isAssigned = token.Crew.AssignedRoom != null && token.Crew.AssignedRoom.IsBuilt;
                bool isExteriorStation = isAssigned && (token.Crew.AssignedRoom.Type == RoomType.ExteriorHelm 
                                                    || token.Crew.AssignedRoom.Type == RoomType.Mast 
                                                    || token.Crew.AssignedRoom.Type == RoomType.CrowNest);

                if (isMainMenuActive)
                {
                    token.Root.style.opacity = 1f;
                    Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                    Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);

                    if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 4f)
                    {
                        // Repartir a la tripulación por la amplia cubierta superior en ángulo 45º
                        // 0: Timón exterior (372, 226 + 48)
                        // 1: Cubierta media con profundidad (590, 226 + 48 +- 18)
                        // 2: Mástil con profundidad (830, 226 + 48 +- 14)
                        // 3: Proa hacia el viento (980, 226 + 48)
                        // 4: Vigía alto en cofa (848, 52 + 22)
                        int spot = (i + UnityEngine.Random.Range(0, 4)) % 5;
                        switch (spot)
                        {
                            case 0:
                                token.TargetLeft = 372f + UnityEngine.Random.Range(-15f, 15f);
                                token.TargetTop = 226f;
                                break;
                            case 1:
                                token.TargetLeft = 590f + UnityEngine.Random.Range(-35f, 35f);
                                token.TargetTop = 226f + (i % 2 == 0 ? -18f : 18f);
                                break;
                            case 2:
                                token.TargetLeft = 830f + UnityEngine.Random.Range(-20f, 20f);
                                token.TargetTop = 226f + (i % 2 == 0 ? -14f : 14f);
                                break;
                            case 3:
                                token.TargetLeft = 980f + UnityEngine.Random.Range(-15f, 15f);
                                token.TargetTop = 226f;
                                break;
                            case 4:
                                if (i == 2)
                                {
                                    token.TargetLeft = 848f;
                                    token.TargetTop = 52f;
                                }
                                else
                                {
                                    token.TargetLeft = 700f + UnityEngine.Random.Range(-25f, 25f);
                                    token.TargetTop = 226f + (i % 2 == 0 ? -16f : 16f);
                                }
                                break;
                        }
                        token.NextWanderTime = now + UnityEngine.Random.Range(4f, 8f);
                    }
                    float spotShift = (token.TargetTop <= 60f) ? (deckElevationShift * 0.45f) : deckElevationShift;
                    target = new Vector2(token.TargetLeft, token.TargetTop + spotShift);
                }
                else
                {
                    // En modo navegación exterior, los tripulantes dentro de las salas quedan ocultos tras el casco,
                    // pero los que están en cubierta o estaciones exteriores permanecen siempre visibles.
                    if (isAssigned && !isExteriorStation)
                    {
                        token.Root.style.opacity = Mathf.Clamp01(1f - exteriorHullOpacity);
                    }
                    else
                    {
                        token.Root.style.opacity = 1f;
                    }

                    if (isAssigned)
                    {
                        RoomState room = token.Crew.AssignedRoom;
                        int workerIndex = room.Workers.IndexOf(token.Crew);
                        if (workerIndex < 0)
                            workerIndex = 0;

                        if (room.Type == RoomType.ExteriorHelm)
                        {
                            // Puesto 0: Timón en cubierta (centrado en el eje de la amplia cubierta 45º)
                            target = new Vector2(372f, 226f + deckElevationShift + 2f);
                        }
                        else if (room.Type == RoomType.Mast)
                        {
                            // Puesto 1: Mástil en cubierta (distribución 2.5D con profundidad alrededor del mástil)
                            float mastX = (workerIndex == 0 ? 836f : 872f);
                            float mastY = (workerIndex == 0 ? 226f + deckElevationShift - 12f : 226f + deckElevationShift + 16f);
                            target = new Vector2(mastX, mastY);
                        }
                        else if (room.Type == RoomType.CrowNest)
                        {
                            // Puesto 2: Vigía en la cofia alta del mástil
                            target = new Vector2(848f, 52f + deckElevationShift * 0.45f);
                        }
                        else
                        {
                            Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
                            float offsetX = (workerIndex - (room.Workers.Count - 1) * 0.5f) * 26f;
                            float centerX = roomCenter.x + offsetX;
                            float targetY = roomCenter.y + RoomSize.y * 0.5f - tokenSize.y - 4f;
                            target = new Vector2(centerX - tokenSize.x * 0.5f, targetY);
                        }
                    }
                    else
                    {
                        Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                        Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);
                        float deckFloorY = 320f;
                        if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 4f)
                        {
                            token.TargetLeft = UnityEngine.Random.Range(410f, 1020f) - tokenSize.x * 0.5f;
                            // Variación en profundidad Y para aprovechar la amplia cubierta de 45º (+-24px)
                            float depthSpread = ((i % 3) - 1) * 20f + UnityEngine.Random.Range(-8f, 8f);
                            token.TargetTop = 226f + depthSpread;
                            token.NextWanderTime = now + UnityEngine.Random.Range(3f, 6.5f);
                        }

                        // Interpolación fluida entre la cota plana interior (deckFloorY) y la cubierta ancha 45º
                        float baseStandingY = Mathf.Lerp(deckFloorY - tokenSize.y, token.TargetTop + deckElevationShift, smoothElevation);
                        target = new Vector2(token.TargetLeft, baseStandingY);
                    }
                }

                Vector2 from = new Vector2(token.CurrentLeft, token.CurrentTop);
                float hSpeed = 110f;
                float vSpeed = (isExteriorStation || !isAssigned || isMainMenuActive) ? Mathf.Max(110f, Mathf.Abs(target.y - from.y) * 14f) : 110f;
                Vector2 next = new Vector2(
                    Vector2.MoveTowards(new Vector2(from.x, 0), new Vector2(target.x, 0), hSpeed * dt).x,
                    Vector2.MoveTowards(new Vector2(0, from.y), new Vector2(0, target.y), vSpeed * dt).y
                );
                bool moving = (next - from).sqrMagnitude > 0.0001f;
                token.CurrentLeft = next.x;
                token.CurrentTop = next.y;

                if (moving)
                {
                    float diffX = next.x - from.x;
                    if (Mathf.Abs(diffX) > 0.01f)
                        token.FacingDirection = Mathf.Sign(diffX);

                    if (token.StatusIcon != null) token.StatusIcon.text = "";
                    float walkBob = Mathf.Sin(now * 12f) * 2.8f;
                    float walkTilt = Mathf.Sin(now * 12f) * 3.5f * token.FacingDirection;

                    token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(walkTilt));
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop + walkBob;
                }
                else
                {
                    // En pantalla de inicio, la tripulación respira y contempla el horizonte sobre la cubierta
                    if (isMainMenuActive)
                    {
                        float breathe = Mathf.Sin(now * 3f + i * 1.6f) * 1.2f;
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop + breathe;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        if (token.StatusIcon != null) token.StatusIcon.text = "";
                    }
                    else if (isAssigned)
                    {
                        RoomType type = token.Crew.AssignedRoom.Definition.type;
                        switch (type)
                        {
                            case RoomType.Beds:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -18f + Mathf.Sin(now * 2.2f + i) * 3f;
                                }
                                float breath = Mathf.Sin(now * 1.5f + i) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(-82f));
                                token.Root.style.left = token.CurrentLeft + 8f;
                                token.Root.style.top = token.CurrentTop + 18f + breath;
                                break;

                            case RoomType.Kitchen:
                                float chopHop = Mathf.Abs(Mathf.Sin(now * 7f + i)) * 2.8f;
                                float chopTilt = Mathf.Sin(now * 7f + i) * 3f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f - chopHop;
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(chopTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop - chopHop;
                                break;

                            case RoomType.Workshop:
                                float cycle = (now * 2.2f + i * 0.4f) % 1f;
                                float strikeBob = cycle < 0.7f ? -cycle * 3f : (cycle - 0.7f) * 8f;
                                float strikeTilt = cycle < 0.7f ? -cycle * 4.5f : (cycle - 0.7f) * 6f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f + (cycle >= 0.7f ? 2f : 0f);
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(strikeTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + strikeBob;
                                break;

                            case RoomType.Recreation:
                                float recHop = Mathf.Max(0f, Mathf.Sin(now * 3f + i)) * 2.5f;
                                float recTilt = Mathf.Sin(now * 2.5f + i) * 3.5f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f - recHop;
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(recTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop - recHop;
                                break;

                            case RoomType.ExteriorHelm:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float extHelmSway = Mathf.Sin(now * 1.8f) * 4f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(extHelmSway));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Sin(now * 1.8f) * 1.2f;
                                break;

                            case RoomType.Mast:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float pullCycle = Mathf.Sin(now * 3.4f + i * 1.6f);
                                float pullHop = Mathf.Abs(pullCycle) * 3f;
                                float pullTilt = pullCycle * 6f;
                                float mastFacing = (i % 2 == 0) ? 1f : -1f;
                                token.Character.style.scale = new Scale(new Vector2(mastFacing, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(pullTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + pullHop;
                                break;

                            case RoomType.CrowNest:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float scanCycle = Mathf.Sin(now * 1.1f);
                                float lookTilt = scanCycle * 3.5f;
                                float scanFacing = scanCycle >= 0f ? 1f : -1f;
                                token.Character.style.scale = new Scale(new Vector2(scanFacing, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(lookTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Cos(now * 1.1f) * 1.2f;
                                break;

                            default:
                                if (token.StatusIcon != null) token.StatusIcon.text = "";
                                float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + idleB;
                                break;
                        }
                    }
                    else
                    {
                        // En cubierta / paseando (idle)
                        if (token.StatusIcon != null) token.StatusIcon.text = "";
                        float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop + idleB;
                    }
                }
            }
        }

        #endregion

        private void UpdateLog()
        {
            IReadOnlyList<string> lines = controller.LogLines;
            if (lines.Count > lastSeenLogCount && lines.Count > 0)
            {
                string latest = lines[lines.Count - 1];
                if (logToastText != null)
                {
                    logToastText.text = latest;
                    logToastTimer = 4.5f;
                    logToast?.RemoveFromClassList("hidden");
                }
                lastSeenLogCount = lines.Count;
            }

            int start = Mathf.Max(0, lines.Count - 25);
            StringBuilder builder = new StringBuilder();
            for (int i = start; i < lines.Count; i++)
            {
                if (builder.Length > 0)
                    builder.Append('\n');
                builder.Append(lines[i]);
            }

            if (logText != null)
                logText.text = builder.Length > 0 ? builder.ToString() : Localization.T("ui.log.empty");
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
        }

        private void UpdateGameOver(GameState state)
        {
            if (state.IsGameOver)
            {
                HideBuild();
                HideCarnet();
                HideDebug();
                HideRelations();
                HideMap();
                HideLoot();
                HideHelp();
                Hide(eventModal);
                Show(gameOverModal);
                gameOverReason.text = state.GameOverReason;
                gameOverTurns.text = Localization.T("ui.gameover.turns", Mathf.Max(0, state.Turn - 1));

                RunStats stats = controller.Stats;
                int nodes = stats != null ? stats.NodesVisited : 0;
                int events = stats != null ? stats.EventsResolved : 0;
                int lootRuns = stats != null ? stats.LootRuns : 0;
                int recruited = stats != null ? stats.CrewRecruited : 0;
                int lost = stats != null ? stats.CrewLost : 0;
                string threat = DifficultySystem.GetTierName(DifficultySystem.GetTier(state));

                gameOverStats.text = Localization.T(
                    "ui.gameover.stats",
                    nodes,
                    events,
                    lootRuns,
                    recruited,
                    lost,
                    threat);

                gameOverScore.text = Localization.T("ui.gameover.score", controller.RunScore);

                if (controller.IsNewBest)
                {
                    gameOverRecord.text = Localization.T("ui.gameover.new_best", controller.BestScore);
                    gameOverRecord.AddToClassList("is-new-best");
                }
                else
                {
                    gameOverRecord.text = Localization.T("ui.gameover.best", controller.BestScore);
                    gameOverRecord.RemoveFromClassList("is-new-best");
                }
            }
            else
            {
                Hide(gameOverModal);
            }
        }

        private void UpdateEventModal(GameState state)
        {
            if (controller.PendingEvent == null)
            {
                Hide(eventModal);
                return;
            }

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(eventModal);

            EventDefinition evt = controller.PendingEvent;
            string pairA = controller.ActiveEventPairA != null ? controller.ActiveEventPairA.FirstName : "";
            string pairB = controller.ActiveEventPairB != null ? controller.ActiveEventPairB.FirstName : "";
            eventTitle.text = evt.GetTitle(pairA, pairB);
            SetEventCategory(evt.category);
            eventDescription.text = evt.GetDescription(pairA, pairB);

            EventSystem.EventResolution resolution = controller.LastEventResolution;
            bool resolved = resolution != null;

            if (eventHint != null)
                eventHint.style.display = resolved ? DisplayStyle.None : DisplayStyle.Flex;
            if (eventOptions != null)
                eventOptions.style.display = resolved ? DisplayStyle.None : DisplayStyle.Flex;

            if (!resolved)
            {
                Hide(eventOutcome);
                BuildEventOptions(evt, state);
                return;
            }

            Show(eventOutcome);
            eventOutcomeText.text = resolution.Outcome.GetText(
                resolution.Involved != null ? resolution.Involved.FirstName : string.Empty);

            string effects = EventSystem.DescribeEffects(resolution.Outcome, resolution.Involved, controller.ActiveEventPairA, controller.ActiveEventPairB);

            if (controller.HasLootResult)
            {
                string loot = controller.LootWasLost
                    ? Localization.T("loot.result_lost")
                    : Localization.T("loot.result", controller.LootFoodGained, controller.LootMaterialsGained);

                effects = string.IsNullOrEmpty(effects) ? loot : effects + "  ·  " + loot;
            }

            eventOutcomeEffects.text = effects;
            if (eventEffectsHeading != null)
                eventEffectsHeading.style.display = string.IsNullOrEmpty(effects) ? DisplayStyle.None : DisplayStyle.Flex;
            if (eventOutcomeEffects != null)
                eventOutcomeEffects.style.display = string.IsNullOrEmpty(effects) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void BuildEventOptions(EventDefinition evt, GameState state)
        {
            if (eventOptions == null)
                return;

            eventOptions.Clear();
            if (evt.options == null)
                return;

            for (int i = 0; i < evt.options.Count; i++)
            {
                EventOption option = evt.options[i];
                if (option == null)
                    continue;

                int optionIndex = i;
                bool canChoose = EventSystem.CanChooseOption(state, option);
                IReadOnlyList<CrewMember> candidates = controller.PendingEvent != null
                                                       && controller.PendingEvent.category == EventCategory.Loot
                    ? controller.PendingLooters
                    : null;
                CrewMember involved = EventSystem.FindInvolvedCrew(state, option, candidates);

                VisualElement row = new VisualElement();
                row.AddToClassList("event-option");
                if (!canChoose)
                    row.AddToClassList("is-disabled");

                Label label = new Label(option.GetLabel());
                label.AddToClassList("event-option-label");

                Label hint = new Label(BuildEventOptionHint(evt.category, option, involved, canChoose));
                hint.AddToClassList("event-option-hint");

                Button hit = new Button(() => controller.ChooseEventOption(optionIndex));
                hit.AddToClassList("event-option-hit");
                hit.focusable = false;
                hit.SetEnabled(canChoose);

                row.Add(label);
                row.Add(hint);
                row.Add(hit);
                eventOptions.Add(row);
            }
        }

        private string BuildEventOptionHint(
            EventCategory category,
            EventOption option,
            CrewMember involved,
            bool canChoose)
        {
            List<string> tags = new List<string>();

            if (option.requiredTrait != TraitId.None)
            {
                string traitName = Localization.TraitName(option.requiredTrait);
                if (involved != null)
                    tags.Add(Localization.T("ui.event.trait_ready", traitName, involved.FirstName));
                else
                    tags.Add(Localization.T(category == EventCategory.Loot ? "ui.event.trait_missing_party" : "ui.event.trait_missing", traitName));
            }
            else
            {
                tags.Add(Localization.T("ui.event.plain"));
            }

            if (option.requiredFood > 0)
                tags.Add(Localization.T("event.effect.cost_food", option.requiredFood));

            if (option.requiredMaterials > 0)
                tags.Add(Localization.T("event.effect.cost_materials", option.requiredMaterials));

            if (option.requiredStat != CrewStatType.None)
            {
                string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                tags.Add(Localization.T("event.effect.stat_check", statName, option.minStatValue));
            }

            if (option.hasSuccessChance)
                tags.Add(Localization.T("event.effect.chance", Mathf.RoundToInt(option.successChancePercent)));

            string mainHint = string.Join(" · ", tags);

            if (canChoose)
                return mainHint;

            List<string> blockers = new List<string>();
            if (option.requiresFreeBed && controller.State != null)
            {
                if (controller.State.LivingCrewCount >= controller.State.CrewCapacity)
                    blockers.Add(Localization.T("ui.event.no_bed"));
                else if (!controller.State.HasRecruitAvailable)
                    blockers.Add(Localization.T("ui.event.no_survivors"));
            }

            if (controller.State != null)
            {
                if (option.requiredFood > 0 && controller.State.Food < option.requiredFood)
                    blockers.Add(Localization.T("ui.event.no_food"));
                if (option.requiredMaterials > 0 && controller.State.Materials < option.requiredMaterials)
                    blockers.Add(Localization.T("ui.event.no_materials"));
                if (option.requiredStat != CrewStatType.None)
                {
                    string statName = Localization.T($"event.stat.{option.requiredStat.ToString().ToLower()}");
                    blockers.Add(Localization.T("ui.event.no_stat", statName, option.minStatValue));
                }
            }

            string blockedText = blockers.Count > 0 ? string.Join(" · ", blockers) : Localization.T("ui.event.blocked");
            return blockedText + " · " + mainHint;
        }

        private void SetEventCategory(EventCategory category)
        {
            if (eventCategory == null)
                return;

            eventCategory.RemoveFromClassList("category-ship");
            eventCategory.RemoveFromClassList("category-loot");
            eventCategory.RemoveFromClassList("category-danger");
            eventCategory.RemoveFromClassList("category-relationship");
            eventCategory.RemoveFromClassList("category-production");
            eventCategory.RemoveFromClassList("category-world");

            switch (category)
            {
                case EventCategory.Loot:
                    eventCategory.text = Localization.T("ui.event.category.loot");
                    eventCategory.AddToClassList("category-loot");
                    break;
                case EventCategory.Danger:
                    eventCategory.text = Localization.T("ui.event.category.danger");
                    eventCategory.AddToClassList("category-danger");
                    break;
                case EventCategory.Relationship:
                    eventCategory.text = Localization.T("ui.event.category.relationship");
                    eventCategory.AddToClassList("category-relationship");
                    break;
                case EventCategory.Production:
                    eventCategory.text = Localization.T("ui.event.category.production");
                    eventCategory.AddToClassList("category-production");
                    break;
                case EventCategory.World:
                    eventCategory.text = Localization.T("ui.event.category.world");
                    eventCategory.AddToClassList("category-world");
                    break;
                default:
                    eventCategory.text = Localization.T("ui.event.category.ship");
                    eventCategory.AddToClassList("category-ship");
                    break;
            }
        }

        private void UpdateLocationChip(GameState state)
        {
            if (locationValue == null || state.Map == null)
                return;

            if (state.Map.Travel != null)
            {
                locationValue.text = Localization.T(
                    "ui.location.traveling",
                    MapSystem.GetTravelDestinationName(state),
                    state.Map.Travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                locationValue.text = $"{MapSystem.GetCurrentNodeName(state)} [EXP]";
            }
            else if (state.Map.IsLanded)
            {
                locationValue.text = Localization.T("ui.location.landed", MapSystem.GetCurrentNodeName(state));
            }
            else
            {
                locationValue.text = MapSystem.GetCurrentNodeName(state);
            }
        }

        private void UpdateMapButton(GameState state)
        {
            if (mapButton == null || state.Map == null)
                return;

            if (state.Map.Travel != null)
            {
                mapButton.text = Localization.T("ui.map.traveling", state.Map.Travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                mapButton.text = Localization.T("ui.button.expedition", state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                mapButton.text = Localization.T("ui.map.landed");
            }
            else
            {
                mapButton.text = Localization.T("ui.map");
            }
        }

        private void UpdateThreatChip(GameState state)
        {
            if (threatValue == null || state == null)
                return;

            int tier = DifficultySystem.GetTier(state);
            threatValue.text = DifficultySystem.GetTierName(tier);
            threatValue.RemoveFromClassList("value-warn");
            threatValue.RemoveFromClassList("value-danger");

            if (tier >= 3)
                threatValue.AddToClassList("value-danger");
            else if (tier >= 1)
                threatValue.AddToClassList("value-warn");
        }

        private void ToggleHelp()
        {
            if (IsOpen(helpModal))
            {
                HideHelp();
                return;
            }

            OpenHelp();
        }

        private void OpenHelp()
        {
            if (helpModal == null || controller.State == null
                || controller.State.IsGameOver || controller.HasPendingEvent)
            {
                return;
            }

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            Show(helpModal);
        }

        private void HideHelp()
        {
            Hide(helpModal);
        }

        private void TryShowOnboarding()
        {
            if (PlayerPrefs.GetInt(OnboardingPrefsKey, 0) != 0)
                return;

            PlayerPrefs.SetInt(OnboardingPrefsKey, 1);
            PlayerPrefs.Save();
            OpenHelp();
        }

        private void ToggleMap()
        {
            if (IsOpen(mapModal))
            {
                HideMap();
                return;
            }

            OpenMap();
        }

        private void OpenMap()
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideLoot();
            HideHelp();
            Show(mapModal);

            selectedMapNode = controller.State.Map != null && controller.State.Map.Travel != null
                ? controller.State.Map.Travel.ToNodeIndex
                : controller.State.Map != null ? controller.State.Map.CurrentNodeIndex : -1;

            RefreshMap();
        }

        private void HideMap()
        {
            Hide(mapModal);
            HideMapTooltip();
            selectedMapNode = -1;
        }

        private void RefreshMap()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || mapCanvas == null)
                return;

            mapCanvas.Clear();
            if (mapTooltip != null)
            {
                mapCanvas.Add(mapTooltip);
                Hide(mapTooltip);
            }

            mapRoutes.Clear();
            WindPatternDefinition currentPattern = WindSystem.GetActivePattern(state);
            mapSubtitle.text = currentPattern != null
                ? $"{Localization.WindPatternName(currentPattern)} · {Localization.WindPatternSubtitle(currentPattern)}"
                : Localization.T("ui.map.subtitle", WindSystem.GetTurnsUntilShift(state));

            if (state.Map.Travel != null)
            {
                mapStatus.text = Localization.T(
                    "ui.map.status.traveling",
                    MapSystem.GetTravelDestinationName(state),
                    state.Map.Travel.TurnsRemaining);
            }
            else if (state.Map.IsExpeditionActive)
            {
                mapStatus.text = Localization.T("ui.map.status.expedition", MapSystem.GetCurrentNodeName(state), state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                mapStatus.text = Localization.T("ui.map.status.landed", MapSystem.GetCurrentNodeName(state));
            }
            else
            {
                mapStatus.text = Localization.T(
                    "ui.map.status.anchored",
                    MapSystem.GetCurrentNodeName(state),
                    WindSystem.GetTurnsUntilShift(state));
            }

            List<WindRoute> routes = WindSystem.GetActiveRoutes(state);
            foreach (WindRoute route in routes)
                AddMapRouteLine(state, route);

            if (state.Map.Travel != null)
            {
                int travelFrom = state.Map.Travel.FromNodeIndex;
                int travelTo = state.Map.Travel.ToNodeIndex;
                bool routeExists = routes.Exists(r =>
                    (r.fromNode == travelFrom && r.toNode == travelTo) ||
                    (r.fromNode == travelTo && r.toNode == travelFrom));

                if (!routeExists && travelFrom >= 0 && travelFrom < state.MapNodes.Count && travelTo >= 0 && travelTo < state.MapNodes.Count)
                {
                    AddMapRouteLine(state, new WindRoute(travelFrom, travelTo, state.Map.Travel.TotalTurns, false));
                }
            }

            for (int i = 0; i < state.MapNodes.Count; i++)
                AddMapNode(state, i);

            if (mapTooltip != null)
                mapTooltip.BringToFront();

            RefreshMapSide(state);
        }

        private void AddMapRouteLine(GameState state, WindRoute route)
        {
            if (route == null
                || route.fromNode < 0 || route.fromNode >= state.MapNodes.Count
                || route.toNode < 0 || route.toNode >= state.MapNodes.Count)
            {
                return;
            }

            Vector2 from = MapNodeUiPosition(state.MapNodes[route.fromNode]);
            Vector2 to = MapNodeUiPosition(state.MapNodes[route.toNode]);
            Vector2 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 1f)
                return;

            Vector2 middle = (from + to) * 0.5f;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            VisualElement line = new VisualElement();
            line.AddToClassList("map-route-line");

            bool isTravelRoute = false;
            if (state.Map.Travel != null)
            {
                int travelFrom = state.Map.Travel.FromNodeIndex;
                int travelTo = state.Map.Travel.ToNodeIndex;
                isTravelRoute = (route.fromNode == travelFrom && route.toNode == travelTo)
                             || (route.fromNode == travelTo && route.toNode == travelFrom);
            }

            if (isTravelRoute)
            {
                line.AddToClassList("is-traveling-route");
            }
            else if (state.Map.Travel == null && route.fromNode == state.Map.CurrentNodeIndex)
            {
                line.AddToClassList("is-from-current");
            }

            line.pickingMode = PickingMode.Ignore;
            line.style.left = middle.x - distance * 0.5f;
            line.style.top = middle.y - 2f;
            line.style.width = distance;
            line.style.rotate = new Rotate(new Angle(angle, AngleUnit.Degree));

            // Flechas/galones destacados a lo largo de la línea según distancia (estilo >--->--->)
            int chevronCount = distance > 170f ? 3 : (distance > 80f ? 2 : 1);
            for (int i = 1; i <= chevronCount; i++)
            {
                float t = (float)i / (chevronCount + 1);
                VisualElement chevron = new VisualElement();
                chevron.AddToClassList("map-route-chevron");
                chevron.pickingMode = PickingMode.Ignore;
                chevron.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
                chevron.style.left = distance * t - 6f;
                line.Add(chevron);
            }

            mapCanvas.Add(line);
        }

        public static string GetBiomeSymbol(BiomeDefinition biome)
        {
            return string.Empty;
        }

        private void AddMapNode(GameState state, int index)
        {
            if (index < 0 || index >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[index];
            if (definition == null)
                return;

            Vector2 center = MapNodeUiPosition(definition);
            bool current = index == state.Map.CurrentNodeIndex;
            bool isTravelDestination = state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex;
            bool selected = index == selectedMapNode || isTravelDestination;
            bool reachable = state.Map.Travel == null
                             && !state.Map.IsLanded
                             && WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index) != null;
            int charges = MapSystem.GetLootCharges(state, index);
            bool depleted = definition.maxLootCharges > 0 && charges <= 0;

            VisualElement node = new VisualElement();
            node.AddToClassList("map-node");
            node.style.left = Mathf.Clamp(
                center.x - MapNodeWidth * 0.5f,
                0f,
                MapCanvasWidth - MapNodeWidth);
            node.style.top = Mathf.Clamp(
                center.y - MapNodeHeight * 0.5f,
                0f,
                MapCanvasHeight - MapNodeHeight);

            node.style.borderTopColor = definition.EffectiveColor;
            node.style.borderRightColor = definition.EffectiveColor;
            node.style.borderBottomColor = definition.EffectiveColor;
            node.style.borderLeftColor = definition.EffectiveColor;

            if (current)
                node.AddToClassList("is-current");
            if (selected)
                node.AddToClassList("is-selected");
            if (reachable)
                node.AddToClassList("is-reachable");
            if (depleted)
                node.AddToClassList("is-depleted");

            Sprite pinIcon = definition.EffectiveIcon;
            if (pinIcon != null)
            {
                Image icon = new Image();
                icon.sprite = pinIcon;
                icon.scaleMode = ScaleMode.ScaleToFit;
                icon.AddToClassList("map-node-icon");
                icon.pickingMode = PickingMode.Ignore;
                node.Add(icon);
            }
            else
            {
                Label symbol = new Label(GetBiomeSymbol(definition.biome));
                symbol.AddToClassList("map-node-symbol");
                symbol.pickingMode = PickingMode.Ignore;
                node.Add(symbol);
            }

            // Badge con los turnos que tarda en llegar a este nodo (perfectamente centrado)
            if (!current)
            {
                int travelTurns;
                bool isFavorable = false;

                if (state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex)
                {
                    travelTurns = state.Map.Travel.TurnsRemaining;
                }
                else
                {
                    travelTurns = WindSystem.CalculateTravelTurns(state, state.Map.CurrentNodeIndex, index, out isFavorable);
                }

                VisualElement badge = new VisualElement();
                badge.AddToClassList("map-node-badge");
                if (isFavorable)
                    badge.AddToClassList("is-favorable");
                badge.pickingMode = PickingMode.Ignore;

                Label badgeText = new Label(travelTurns.ToString());
                badgeText.AddToClassList("map-node-badge-text");
                badgeText.pickingMode = PickingMode.Ignore;
                badgeText.style.unityTextAlign = TextAnchor.MiddleCenter;
                badgeText.style.marginLeft = 0;
                badgeText.style.marginRight = 0;
                badgeText.style.marginTop = 0;
                badgeText.style.marginBottom = 0;
                badgeText.style.paddingLeft = 0;
                badgeText.style.paddingRight = 0;
                badgeText.style.paddingTop = 0;
                badgeText.style.paddingBottom = 0;

                badge.Add(badgeText);
                node.Add(badge);
            }

            Button hit = new Button(() => SelectMapNode(index));
            hit.AddToClassList("map-node-hit");
            hit.focusable = false;
            hit.RegisterCallback<PointerEnterEvent>(evt => ShowMapTooltip(state, index));
            hit.RegisterCallback<PointerLeaveEvent>(evt => HideMapTooltip());

            node.Add(hit);
            mapCanvas.Add(node);
        }

        private void ShowMapTooltip(GameState state, int index)
        {
            if (mapTooltip == null || state == null || index < 0 || index >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[index];
            if (definition == null)
                return;

            if (mapTooltipIcon != null)
                mapTooltipIcon.text = string.Empty;

            if (mapTooltipSprite != null)
            {
                Sprite pinSprite = definition.EffectiveIcon;
                if (pinSprite != null)
                {
                    mapTooltipSprite.sprite = pinSprite;
                    mapTooltipSprite.style.display = DisplayStyle.Flex;
                }
                else
                {
                    mapTooltipSprite.style.display = DisplayStyle.None;
                }
            }

            if (mapTooltipName != null)
                mapTooltipName.text = Localization.MapNodeName(definition);

            if (mapTooltipBiome != null)
            {
                string biomeName = definition.biome != null ? Localization.BiomeName(definition.biome) : Localization.T("ui.unknown");
                mapTooltipBiome.text = biomeName.ToUpperInvariant();
            }

            if (mapTooltipDesc != null)
                mapTooltipDesc.text = Localization.MapNodeDescription(definition);

            if (mapTooltipLoot != null)
            {
                int charges = MapSystem.GetLootCharges(state, index);
                int maxCharges = definition.EffectiveLootCharges;
                int turnsExpedition = definition.EffectiveExpeditionTurns;
                if (maxCharges > 0)
                {
                    mapTooltipLoot.text = Localization.T("ui.map.tooltip.loot", charges, maxCharges, definition.EffectiveFood, definition.EffectiveMaterials, turnsExpedition);
                }
                else
                {
                    mapTooltipLoot.text = Localization.T("ui.map.tooltip.no_loot");
                }
            }

            if (mapTooltipTravel != null)
            {
                if (index == state.Map.CurrentNodeIndex)
                {
                    mapTooltipTravel.text = Localization.T(state.Map.IsLanded ? "ui.map.tooltip.here_landed" : "ui.map.tooltip.here_anchored");
                }
                else if (state.Map.Travel != null)
                {
                    mapTooltipTravel.text = Localization.T("ui.map.tooltip.in_flight", MapSystem.GetTravelDestinationName(state), state.Map.Travel.TurnsRemaining);
                }
                else
                {
                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        string favText = route.isFavorable ? Localization.T("wind.favorable") : Localization.T("wind.unfavorable");
                        string turnWord = route.travelTurns == 1 ? Localization.T("ui.map.turn") : Localization.T("ui.map.turns");
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.route", route.travelTurns, turnWord, favText);
                    }
                    else
                    {
                        mapTooltipTravel.text = Localization.T("ui.map.tooltip.no_current");
                    }
                }
            }

            Vector2 center = MapNodeUiPosition(definition);
            const float tooltipWidth = 270f;
            const float tooltipHeight = 150f;

            float x = center.x + MapNodeWidth * 0.5f + 10f;
            if (x + tooltipWidth > MapCanvasWidth - 10f)
                x = center.x - MapNodeWidth * 0.5f - tooltipWidth - 10f;

            float y = Mathf.Clamp(center.y - 45f, 10f, MapCanvasHeight - tooltipHeight - 10f);

            mapTooltip.style.left = x;
            mapTooltip.style.top = y;

            Show(mapTooltip);
            mapTooltip.BringToFront();
        }

        private void HideMapTooltip()
        {
            Hide(mapTooltip);
        }

        private void RefreshMapSide(GameState state)
        {
            int displayIndex = selectedMapNode >= 0 && selectedMapNode < state.MapNodes.Count
                ? selectedMapNode
                : state.Map.CurrentNodeIndex;

            MapNodeDefinition definition = state.MapNodes[displayIndex];
            mapNodeName.text = Localization.MapNodeName(definition);
            mapNodeDesc.text = Localization.MapNodeDescription(definition);

            int charges = MapSystem.GetLootCharges(state, displayIndex);
            string info = definition.maxLootCharges > 0
                ? Localization.T("ui.map.node_info", charges, definition.maxLootCharges, definition.lootFood, definition.lootMaterials)
                : Localization.T("ui.map.no_salvage");

            if (state.Map.Travel != null)
            {
                info += "\n" + Localization.T("ui.map.traveling_hint");
            }
            else if (state.Map.IsExpeditionActive)
            {
                info += "\n" + Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining);
            }
            else if (state.Map.IsLanded)
            {
                info += "\n" + Localization.T("ui.map.landed_hint");
            }
            else if (displayIndex != state.Map.CurrentNodeIndex)
            {
                WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, displayIndex);
                info += "\n" + (route != null
                    ? Localization.T("ui.map.node_travel", route.travelTurns)
                    : Localization.T("ui.map.no_route"));
            }

            mapNodeInfo.text = info;
            mapRoutes.Clear();

            if (state.Map.Travel != null)
            {
                AddMapRoutesHint(Localization.T("ui.map.traveling_hint"));
            }
            else if (state.Map.IsExpeditionActive)
            {
                AddMapRoutesHint(Localization.T("ui.map.expedition_active", state.Map.Expedition.TurnsRemaining));
            }
            else if (state.Map.IsLanded)
            {
                AddMapRoutesHint(Localization.T("ui.map.landed_hint"));
            }
            else
            {
                List<WindRoute> routes = WindSystem.GetRoutesFrom(state, state.Map.CurrentNodeIndex);
                if (routes.Count == 0)
                {
                    AddMapRoutesHint(Localization.T("ui.map.no_route"));
                }
                else
                {
                    foreach (WindRoute route in routes)
                    {
                        int destination = route.toNode;
                        Button routeButton = new Button(() => SelectMapNode(destination));
                        routeButton.AddToClassList("btn");
                        routeButton.AddToClassList("secondary");
                        routeButton.AddToClassList("map-route");
                        if (destination == selectedMapNode)
                            routeButton.AddToClassList("selected");
                        routeButton.text = Localization.T(
                            "ui.map.route",
                            MapSystem.GetNodeName(state, destination),
                            route.travelTurns);
                        mapRoutes.Add(routeButton);
                    }
                }
            }

            bool traveling = state.Map.Travel != null;
            bool landed = state.Map.IsLanded;

            mapSail.style.display = !traveling && !landed ? DisplayStyle.Flex : DisplayStyle.None;
            mapLoot.style.display = landed ? DisplayStyle.Flex : DisplayStyle.None;
            mapTakeoff.style.display = landed ? DisplayStyle.Flex : DisplayStyle.None;

            if (!traveling && !landed)
            {
                WindRoute selectedRoute = displayIndex != state.Map.CurrentNodeIndex
                    ? WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, displayIndex)
                    : null;
                mapSail.SetEnabled(selectedRoute != null);
            }

            if (landed)
            {
                mapLoot.SetEnabled(MapSystem.CanLoot(state));
                mapTakeoff.SetEnabled(true);
            }
        }

        private void AddMapRoutesHint(string text)
        {
            Label hint = new Label(text);
            hint.AddToClassList("map-node-info");
            mapRoutes.Add(hint);
        }

        private void SelectMapNode(int index)
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (index < 0 || index >= controller.State.MapNodes.Count)
                return;

            selectedMapNode = index;
            RefreshMap();
        }

        private void OnSetSailClicked()
        {
            if (selectedMapNode >= 0)
                controller.SetSail(selectedMapNode);
        }

        private void OnTakeOffClicked()
        {
            controller.TakeOff();
        }

        private static Vector2 MapNodeUiPosition(MapNodeDefinition node)
        {
            Vector2 position = node != null ? node.mapPosition : Vector2.zero;
            return new Vector2(
                MapCanvasWidth * 0.5f + position.x,
                MapCanvasHeight * 0.5f - position.y);
        }

        private void OpenLoot()
        {
            if (controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (!MapSystem.CanLoot(controller.State))
                return;

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideHelp();
            lootSelection.Clear();
            Show(lootModal);
            RefreshLootModal();
        }

        private void HideLoot()
        {
            Hide(lootModal);
            lootSelection.Clear();
        }

        private void CancelLoot()
        {
            HideLoot();
            OpenMap();
        }

        private void RefreshLootModal()
        {
            GameState state = controller.State;
            if (state == null || state.Map == null || !state.Map.IsLanded)
            {
                HideLoot();
                return;
            }

            int nodeIndex = state.Map.CurrentNodeIndex;
            if (nodeIndex < 0 || nodeIndex >= state.MapNodes.Count)
                return;

            MapNodeDefinition definition = state.MapNodes[nodeIndex];
            int charges = MapSystem.GetLootCharges(state, nodeIndex);
            int maxCharges = definition != null ? definition.maxLootCharges : 0;

            LootSystem.EstimateBaseLoot(
                definition,
                Mathf.Max(1, lootSelection.Count),
                state.Config,
                out int food,
                out int materials);

            lootNode.text = Localization.T("ui.loot.node", Localization.MapNodeName(definition));
            lootInfo.text = Localization.T("ui.loot.info", charges, maxCharges, food, materials);
            lootHint.text = charges > 0
                ? Localization.T("ui.loot.hint", state.Config.lootMaxParty)
                : Localization.T("ui.loot.no_charges");

            lootSelection.RemoveAll(crew => crew == null || !crew.IsAlive || !state.Crew.Contains(crew));
            lootRows.Clear();

            foreach (CrewMember crew in state.Crew)
            {
                if (crew == null || !crew.IsAlive)
                    continue;

                bool selected = lootSelection.Contains(crew);
                VisualElement row = new VisualElement();
                row.AddToClassList("loot-row");
                if (selected)
                    row.AddToClassList("is-selected");

                Label name = new Label(crew.FullName);
                name.AddToClassList("loot-row-name");
                name.pickingMode = PickingMode.Ignore;

                Label meta = new Label(Localization.T(
                    "ui.loot.row_meta",
                    crew.AssignmentLabel,
                    crew.Health.ToString("0")));
                meta.AddToClassList("loot-row-meta");
                meta.pickingMode = PickingMode.Ignore;

                Button hit = new Button(() => ToggleLootSelection(crew));
                hit.AddToClassList("loot-row-hit");
                hit.focusable = false;

                row.Add(name);
                row.Add(meta);
                row.Add(hit);
                lootRows.Add(row);
            }

            lootSelected.text = Localization.T(
                "ui.loot.selected",
                lootSelection.Count,
                state.Config.lootMaxParty);
            lootConfirm.SetEnabled(charges > 0 && lootSelection.Count > 0);
            lootConfirm.text = Localization.T("ui.loot.confirm");
        }

        private void ToggleLootSelection(CrewMember crew)
        {
            if (crew == null || controller.State == null || controller.State.IsGameOver || controller.HasPendingEvent)
                return;

            if (lootSelection.Contains(crew))
            {
                lootSelection.Remove(crew);
            }
            else if (lootSelection.Count < controller.State.Config.lootMaxParty)
            {
                lootSelection.Add(crew);
            }
            else
            {
                return;
            }

            RefreshLootModal();
        }

        private void OnConfirmLoot()
        {
            if (lootSelection.Count == 0)
                return;

            if (controller.StartLoot(new List<CrewMember>(lootSelection)))
                HideLoot();
            else
                RefreshLootModal();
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

                    // Aguja / rombo indicador al estilo medidor de Karma/Honor de RDR2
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

        private void SetValueState(Label label, float value, float warnBelow, float dangerBelow)
        {
            if (label == null)
                return;

            label.RemoveFromClassList("value-warn");
            label.RemoveFromClassList("value-danger");

            if (value <= dangerBelow)
                label.AddToClassList("value-danger");
            else if (value < warnBelow)
                label.AddToClassList("value-warn");
        }

        private void OnRoomClicked(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear clics en salas interiores durante el modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            RoomState room = controller.State.Rooms[slotIndex];
            if (room == null || !room.IsBuilt)
            {
                OpenBuild(slotIndex);
                return;
            }

            controller.AssignSelectedCrew(room);
        }

        private void OnStationClicked(int stationIndex)
        {
            if (controller == null || controller.State == null || controller.State.IsGameOver)
                return;

            int extIndex = stationIndex - 100;
            if (extIndex < 0 || extIndex >= controller.State.ExteriorStations.Count)
                return;

            RoomState station = controller.State.ExteriorStations[extIndex];
            if (controller.SelectedCrew != null)
            {
                controller.AssignSelectedCrew(station);
            }
            else if (station.Workers.Count > 0)
            {
                controller.SelectCrew(station.Workers[0]);
            }
            else
            {
                controller.AddLog(station.DisplayName + ": " + Localization.RoomDescription(station.Type));
            }
        }

        private void OnRoomAction(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear acciones de salas interiores durante el modo exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            RoomState room = controller.State.Rooms[slotIndex];
            if (room == null || !room.IsBuilt)
            {
                OpenBuild(slotIndex);
                return;
            }

            if (room.Definition.type == RoomType.Workshop)
                controller.RepairHull();
        }

        private void OpenBuild(int slotIndex)
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear apertura del modal de construcción en modo exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            pendingBuildSlot = slotIndex;
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(buildModal);
            RefreshBuildModal();
        }

        private void HideBuild()
        {
            Hide(buildModal);
            pendingBuildSlot = -1;
        }

        private void RefreshBuildModal()
        {
            if (controller.State == null || pendingBuildSlot < 0)
                return;

            buildSubtitle.text = Localization.T("ui.build.subtitle", pendingBuildSlot + 1, controller.State.Materials);
            for (int i = 0; i < buildRows.Count; i++)
            {
                RoomDefinition definition = i < database.buildableRooms.Count ? database.buildableRooms[i] : null;
                buildRows[i].SetDefinition(definition, controller.State.Materials);
            }
        }

        private void TryBuild(RoomDefinition definition)
        {
            if (pendingBuildSlot < 0 || definition == null)
                return;

            if (controller.BuildRoom(pendingBuildSlot, definition))
                HideBuild();
            else
                RefreshBuildModal();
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

            carnetRestButton.SetEnabled(true);
            carnetUnassignButton.SetEnabled(crew.AssignedRoom != null);
        }

        private void ToggleDebug()
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            if (IsOpen(debugModal))
            {
                HideDebug();
                return;
            }

            HideBuild();
            HideCarnet();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(debugModal);
        }

        private void HideDebug()
        {
            Hide(debugModal);
        }

        private void OnTokenPointerDown(PointerDownEvent evt, CrewTokenUI token)
        {
            if (evt.button != 0 || token.Crew == null)
                return;

            token.Pressed = true;
            token.Moved = false;
            token.PointerId = evt.pointerId;
            token.StartPointer = evt.position;
            token.StartLeft = token.CurrentLeft;
            token.StartTop = token.CurrentTop;
            token.Root.CapturePointer(evt.pointerId);
            token.Root.BringToFront();
            evt.StopPropagation();
        }

        private void OnTokenPointerMove(PointerMoveEvent evt, CrewTokenUI token)
        {
            if (!token.Pressed || !token.Root.HasPointerCapture(token.PointerId))
                return;

            Vector2 pointer = evt.position;
            Vector2 delta = (pointer - token.StartPointer) / (currentZoom > 0.05f ? currentZoom : 1f);
            if (!token.Moved && delta.sqrMagnitude < 36f)
                return;

            token.Moved = true;
            token.CurrentLeft = token.StartLeft + delta.x;
            token.CurrentTop = token.StartTop + delta.y;
            token.Root.pickingMode = PickingMode.Ignore;
            token.Root.AddToClassList("dragging");
            token.Root.style.left = token.CurrentLeft;
            token.Root.style.top = token.CurrentTop;
            evt.StopPropagation();
        }

        private void OnTokenPointerUp(PointerUpEvent evt, CrewTokenUI token)
        {
            if (!token.Pressed)
                return;

            token.Pressed = false;
            token.Root.RemoveFromClassList("dragging");
            if (token.Root.HasPointerCapture(token.PointerId))
                token.Root.ReleasePointer(token.PointerId);

            if (token.Moved)
            {
                int slotIndex = FindRoomSlotUnder(evt.position);
                token.Root.pickingMode = PickingMode.Position;

                if (slotIndex >= 0 && controller.State != null && token.Crew != null)
                {
                    controller.SelectCrew(token.Crew);
                    if (slotIndex >= 100)
                    {
                        int extIndex = slotIndex - 100;
                        if (extIndex >= 0 && extIndex < controller.State.ExteriorStations.Count)
                            controller.AssignSelectedCrew(controller.State.ExteriorStations[extIndex]);
                    }
                    else if (slotIndex < controller.State.Rooms.Count)
                    {
                        controller.AssignSelectedCrew(controller.State.Rooms[slotIndex]);
                    }
                }
                else
                {
                    token.CurrentLeft = token.DeckLeft;
                    token.CurrentTop = token.DeckTop;
                    token.TargetLeft = token.DeckLeft;
                    token.TargetTop = token.DeckTop;
                    token.NextWanderTime = Time.time + 1f;
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop;
                }
            }
            else
            {
                token.Root.pickingMode = PickingMode.Position;
                if (token.Crew != null)
                {
                    controller.SelectCrew(token.Crew);
                    OpenCarnet(token.Crew);
                }
            }

            token.Moved = false;
            evt.StopPropagation();
        }

        private void OnTokenCaptureOut(PointerCaptureOutEvent evt, CrewTokenUI token)
        {
            token.Pressed = false;
            token.Moved = false;
            token.Root.pickingMode = PickingMode.Position;
            token.Root.RemoveFromClassList("dragging");
            if (!token.MotionInitialized)
            {
                token.CurrentLeft = token.DeckLeft;
                token.CurrentTop = token.DeckTop;
            }
            token.Root.style.left = token.CurrentLeft;
            token.Root.style.top = token.CurrentTop;
        }

        #region Screen Drag & Camera Panning

        private bool IsAnyModalOpen()
        {
            return IsOpen(embarkModal)
                || IsOpen(carnetModal)
                || IsOpen(characterEditorModal)
                || IsOpen(helpModal)
                || IsOpen(mapModal)
                || IsOpen(lootModal)
                || IsOpen(relationsModal)
                || IsOpen(buildModal)
                || IsOpen(debugModal)
                || IsOpen(eventModal)
                || IsOpen(gameOverModal)
                || IsOpen(customPromptModal)
                || IsOpen(windShiftModal)
                || IsOpen(settingsModal)
                || IsOpen(pauseModal)
                || IsOpen(slotsModal);
        }

        private bool IsInteractiveElement(VisualElement el)
        {
            while (el != null && el != root)
            {
                if (el is Button || el is TextField || el is Slider || el is Toggle || el is ScrollView)
                    return true;

                if (el.ClassListContains("top-bar") || el.ClassListContains("bottom-bar") ||
                    el.ClassListContains("zoom-controls") || el.ClassListContains("log-panel") ||
                    el.ClassListContains("modal") || el.ClassListContains("crew-token"))
                {
                    return true;
                }

                el = el.parent;
            }
            return false;
        }

        private void OnRootPointerDown(PointerDownEvent evt)
        {
            if (isMainMenuActive || IsAnyModalOpen() || isPanningCamera)
                return;

            // Admitir arrastre con clic izquierdo (0), clic derecho (1) o botón central (2)
            if (evt.button != 0 && evt.button != 1 && evt.button != 2)
                return;

            // Si es clic izquierdo, evitar arrastrar si se hizo clic en un control interactivo (botones, inputs, barras fijas)
            if (evt.button == 0 && IsInteractiveElement(evt.target as VisualElement))
                return;

            isPanningCamera = true;
            panPointerId = evt.pointerId;
            panPointerStart = (Vector2)evt.position;
            panOffsetStart = targetPanOffset;
            hasMovedPan = false;
            root.CapturePointer(evt.pointerId);
            root.AddToClassList("is-panning");
        }

        private void OnRootPointerMove(PointerMoveEvent evt)
        {
            if (!isPanningCamera || evt.pointerId != panPointerId || !root.HasPointerCapture(panPointerId))
                return;

            Vector2 pointer = evt.position;
            Vector2 delta = pointer - panPointerStart;
            if (!hasMovedPan && delta.sqrMagnitude < 9f)
                return;

            hasMovedPan = true;
            targetPanOffset = new Vector2(
                Mathf.Clamp(panOffsetStart.x + delta.x, -MaxPanX, MaxPanX),
                Mathf.Clamp(panOffsetStart.y + delta.y, -MaxPanY, MaxPanY)
            );
            evt.StopPropagation();
        }

        private void OnRootPointerUp(PointerUpEvent evt)
        {
            if (isPanningCamera && evt.pointerId == panPointerId)
            {
                isPanningCamera = false;
                panPointerId = -1;
                if (root.HasPointerCapture(evt.pointerId))
                    root.ReleasePointer(evt.pointerId);
                root.RemoveFromClassList("is-panning");
                if (hasMovedPan)
                    evt.StopPropagation();
            }
        }

        private void OnRootPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            if (isPanningCamera && evt.pointerId == panPointerId)
            {
                isPanningCamera = false;
                panPointerId = -1;
                root.RemoveFromClassList("is-panning");
            }
        }

        #endregion

        private int FindRoomSlotUnder(Vector2 panelPosition)
        {
            if (root == null || root.panel == null)
                return -1;

            bool isExterior = cameraElevation > 0.15f || targetElevation > 0.5f;
            VisualElement picked = root.panel.Pick(panelPosition);
            VisualElement current = picked;
            while (current != null)
            {
                if (current.userData is int slot)
                {
                    // En modo navegación exterior, ignorar completamente las salas interiores
                    // Solo las estaciones exteriores en cubierta (>= 100) son seleccionables
                    if (isExterior && slot < 100)
                        return -1;

                    return slot;
                }
                current = current.parent;
            }

            return -1;
        }

        private Vector2 GetSlotCanvasPosition(int index)
        {
            if (layout != null)
                return layout.GetPosition(index, FallbackSlotPosition(index));

            return FallbackSlotPosition(index);
        }

        private Vector2 GetDeckCanvasPosition(int index)
        {
            if (layout != null)
                return layout.GetCrewDeckPosition(index, FallbackDeckPosition(index));

            return FallbackDeckPosition(index);
        }

        private static Vector2 FallbackSlotPosition(int index)
        {
            switch (index)
            {
                case 0: return new Vector2(-623f, -40f);
                case 1: return new Vector2(-235f, -40f);
                case 2: return new Vector2(154f, -40f);
                case 3: return new Vector2(543f, -40f);
                case 4: return new Vector2(-623f, -242f);
                case 5: return new Vector2(-235f, -242f);
                case 6: return new Vector2(154f, -242f);
                default: return new Vector2(543f, -242f);
            }
        }

        private static Vector2 FallbackDeckPosition(int index)
        {
            switch (index)
            {
                case 0: return new Vector2(-484f, 150f);
                case 1: return new Vector2(-279f, 150f);
                case 2: return new Vector2(-73f, 150f);
                case 3: return new Vector2(132f, 150f);
                default: return new Vector2(337f, 150f);
            }
        }

        private Vector2 CanvasToShipUi(Vector2 canvasPosition)
        {
            Vector2 worldSize = layout != null && layout.hullWorldSize.x > 0.01f && layout.hullWorldSize.y > 0.01f
                ? layout.hullWorldSize
                : new Vector2(22f, 11f);
            Vector2 shipSize = ShipSize;
            float canvasScale = layout != null && layout.canvasScale > 0.0001f ? layout.canvasScale : 0.01f;

            float worldX = canvasPosition.x * canvasScale;
            float worldY = canvasPosition.y * canvasScale;
            float u = (worldX + worldSize.x * 0.5f) / worldSize.x;
            float v = (worldSize.y * 0.5f - worldY) / worldSize.y;
            return new Vector2(u * shipSize.x, v * shipSize.y);
        }

        private Vector2 ShipSize => layout != null && layout.shipUiSize.x > 1f && layout.shipUiSize.y > 1f
            ? layout.shipUiSize
            : new Vector2(1500f, 750f);

        private Vector2 RoomSize => layout != null && layout.roomUiSize.x > 1f && layout.roomUiSize.y > 1f
            ? layout.roomUiSize
            : new Vector2(250f, 128f);

        private Vector2 TokenSize => layout != null && layout.crewTokenUiSize.x > 1f && layout.crewTokenUiSize.y > 1f
            ? layout.crewTokenUiSize
            : new Vector2(64f, 94f);

        private static VisualElement InstantiateRoot(VisualTreeAsset asset, string expectedClass)
        {
            if (asset == null)
            {
                Debug.LogError("[Phase1UI] Falta una plantilla UXML en Phase1UIController.");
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

        private static void SetBar(VisualElement fill, Label valueLabel, float value)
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

        private static Color GetContrastColor(Color background)
        {
            float luminance = 0.299f * background.r + 0.587f * background.g + 0.114f * background.b;
            return luminance > 0.55f ? new Color(0.10f, 0.10f, 0.10f, 1f) : Color.white;
        }

        private static void SetChildrenPickingIgnore(VisualElement element)
        {
            foreach (VisualElement child in element.Children())
            {
                child.pickingMode = PickingMode.Ignore;
                SetChildrenPickingIgnore(child);
            }
        }

        private class RoomSlotUI
        {
            public readonly VisualElement Root;
            public readonly int SlotIndex;
            public readonly VisualElement Badge;
            public readonly Label BadgeIcon;
            public readonly Label BadgeName;
            public readonly Label BadgeCount;
            public readonly Button Hit;
            public readonly Button Action;
            public RoomState CurrentRoom { get; private set; }

            public RoomSlotUI(VisualElement root, int slotIndex)
            {
                Root = root;
                SlotIndex = slotIndex;
                Badge = root.Q<VisualElement>("room-badge");
                BadgeIcon = root.Q<Label>("room-badge-icon");
                BadgeName = root.Q<Label>("room-badge-name");
                BadgeCount = root.Q<Label>("room-badge-count");
                Hit = root.Q<Button>("room-hit");
                Action = root.Q<Button>("room-action");
            }

            public void SetRoom(RoomState room, GameState state, Sprite emptyRoomSprite)
            {
                CurrentRoom = room;
                if (room == null || !room.IsBuilt)
                {
                    Root.AddToClassList("empty");
                    if (emptyRoomSprite != null)
                        Root.style.backgroundImage = new StyleBackground(emptyRoomSprite);
                    else
                        Root.style.backgroundColor = new Color(0.12f, 0.09f, 0.07f, 1f);

                    if (Badge != null)
                        Badge.style.display = DisplayStyle.None;

                    Action.style.display = DisplayStyle.Flex;
                    Action.SetEnabled(true);
                    Action.text = Localization.T("ui.room.build");
                    return;
                }

                RoomDefinition definition = room.Definition;
                Root.RemoveFromClassList("empty");
                if (definition.backgroundSprite != null)
                    Root.style.backgroundImage = new StyleBackground(definition.backgroundSprite);
                else
                    Root.style.backgroundColor = definition.placeholderColor;

                Action.style.display = DisplayStyle.None;

                if (Badge != null)
                {
                    Badge.style.display = DisplayStyle.Flex;
                    if (BadgeIcon != null)
                        BadgeIcon.text = GetRoomIcon(definition.type);
                    if (BadgeName != null)
                        BadgeName.text = Localization.RoomName(definition.type).ToUpperInvariant();
                    if (BadgeCount != null)
                        BadgeCount.text = FormatCapacityDots(room.Workers.Count, room.Capacity);

                    Badge.EnableInClassList("full", room.IsFull);
                }
            }

            public static string BuildStatus(RoomState room, GameState state)
            {
                if (room == null || !room.IsBuilt)
                    return string.Empty;

                switch (room.Definition.type)
                {
                    case RoomType.Kitchen:
                    {
                        float food = RoomSystem.EstimateFoodProduction(room, state);
                        return food > 0.01f
                            ? Localization.T("ui.room.food_status", food.ToString("0.#"))
                            : Localization.T("ui.room.no_cook");
                    }
                    case RoomType.Workshop:
                    {
                        float repair = IntegritySystem.EstimateWorkshopRepair(room, state);
                        return repair > 0.01f
                            ? Localization.T("ui.room.repair_status", repair.ToString("0.#"))
                            : Localization.T("ui.room.no_mechanic");
                    }
                    case RoomType.Beds:
                        return Localization.T("ui.room.beds_status", room.Workers.Count, room.Definition.bedCapacity, state.Config.energyRestGain.ToString("0"));
                    case RoomType.Recreation:
                        return room.Workers.Count > 0
                            ? Localization.T(
                                "ui.room.recreation_status",
                                state.Config.recreationMoraleGain.ToString("0"),
                                state.Config.traumaRecoveryRecreation.ToString("0"))
                            : Localization.T("ui.room.no_staff");
                    case RoomType.ExteriorHelm:
                        if (room.Workers.Count > 0)
                            return Localization.T("ui.room.helm_pilot", ((1f - state.Config.pilotWearMultiplier) * 100f).ToString("0"));
                        return Localization.T("ui.room.no_pilot");
                    default:
                        return Localization.RoomDescription(room.Definition.type);
                }
            }
        }

        #region Universal Tooltips

        private static string GetRoomIcon(RoomType type)
        {
            return string.Empty;
        }

        private void ShowRoomTooltip(PointerEnterEvent evt, RoomSlotUI roomSlot)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            // Bloquear tooltips interiores en modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
            {
                HideTooltip();
                isInteriorTooltipActive = false;
                return;
            }

            isInteriorTooltipActive = true;
            GameState state = controller.State;
            RoomState room = roomSlot.CurrentRoom;

            if (room == null || !room.IsBuilt)
            {
                if (tooltipIcon != null) tooltipIcon.text = string.Empty;
                if (tooltipTitle != null) tooltipTitle.text = Localization.T("ui.room.empty_title");
                if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.bay");
                if (tooltipDesc != null) tooltipDesc.text = Localization.T("ui.tooltip.bay_desc");
                if (tooltipEffect != null) tooltipEffect.text = Localization.T("ui.tooltip.bay_effect", state.Materials);
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.bay_crew");
                if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.bay_hint");
            }
            else
            {
                RoomDefinition def = room.Definition;
                if (tooltipIcon != null) tooltipIcon.text = GetRoomIcon(def.type);
                if (tooltipTitle != null) tooltipTitle.text = room.DisplayName.ToUpperInvariant();
                if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.interior");
                if (tooltipDesc != null) tooltipDesc.text = Localization.RoomDescription(def.type);
                if (tooltipEffect != null) tooltipEffect.text = RoomSlotUI.BuildStatus(room, state);

                if (room.Workers.Count == 0)
                {
                    if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_empty", room.Capacity);
                }
                else
                {
                    string names = string.Join(" · ", room.Workers.Where(w => w != null).Select(w => w.FirstName));
                    if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_count", room.Workers.Count, room.Capacity, names);
                }

                if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.hint_room");
            }

            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void ShowExteriorStationTooltip(PointerEnterEvent evt, int extIndex)
        {
            if (gameTooltip == null || controller == null || controller.State == null)
                return;

            isInteriorTooltipActive = false;
            GameState state = controller.State;
            if (extIndex < 0 || extIndex >= state.ExteriorStations.Count)
                return;

            RoomState station = state.ExteriorStations[extIndex];
            if (tooltipIcon != null) tooltipIcon.text = GetRoomIcon(station.Type);
            if (tooltipTitle != null) tooltipTitle.text = station.DisplayName.ToUpperInvariant();
            if (tooltipTag != null) tooltipTag.text = Localization.T("ui.tooltip.tag.deck");
            if (tooltipDesc != null) tooltipDesc.text = Localization.RoomDescription(station.Type);

            switch (station.Type)
            {
                case RoomType.ExteriorHelm:
                    bool hasPilot = station.Workers.Any(w => w.IsAlive);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = hasPilot
                            ? Localization.T("ui.tooltip.helm_effect_on", ((1f - state.Config.pilotWearMultiplier) * 100f).ToString("0"))
                            : Localization.T("ui.tooltip.helm_effect_off");
                    }
                    break;

                case RoomType.Mast:
                    int sailors = station.Workers.Count(w => w.IsAlive && !w.IsOnExpedition);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = sailors >= 2
                            ? Localization.T("ui.tooltip.mast_effect_full")
                            : (sailors == 1 ? Localization.T("ui.tooltip.mast_effect_partial") : Localization.T("ui.tooltip.mast_effect_off"));
                    }
                    break;

                case RoomType.CrowNest:
                    bool hasLookout = station.Workers.Any(w => w.IsAlive && !w.IsOnExpedition);
                    if (tooltipEffect != null)
                    {
                        tooltipEffect.text = hasLookout
                            ? Localization.T("ui.tooltip.crows_effect_on")
                            : Localization.T("ui.tooltip.crows_effect_off");
                    }
                    break;
            }

            if (station.Workers.Count == 0)
            {
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_empty", station.Capacity);
            }
            else
            {
                string names = string.Join(" · ", station.Workers.Where(w => w != null).Select(w => w.FirstName));
                if (tooltipCrew != null) tooltipCrew.text = Localization.T("ui.tooltip.crew_count", station.Workers.Count, station.Capacity, names);
            }

            if (tooltipHint != null) tooltipHint.text = Localization.T("ui.tooltip.hint_station");
            gameTooltip.RemoveFromClassList("hidden");
            PositionTooltip(evt.position);
        }

        private void MoveTooltip(PointerMoveEvent evt)
        {
            PositionTooltip(evt.position);
        }

        private void HideTooltip()
        {
            isInteriorTooltipActive = false;
            if (gameTooltip != null)
                gameTooltip.AddToClassList("hidden");
        }

        private void PositionTooltip(Vector2 mousePosition)
        {
            if (gameTooltip == null || root == null)
                return;

            float tooltipWidth = gameTooltip.resolvedStyle.width > 0 ? gameTooltip.resolvedStyle.width : 290f;
            float tooltipHeight = gameTooltip.resolvedStyle.height > 0 ? gameTooltip.resolvedStyle.height : 175f;
            float screenWidth = root.resolvedStyle.width > 0 ? root.resolvedStyle.width : 1920f;
            float screenHeight = root.resolvedStyle.height > 0 ? root.resolvedStyle.height : 1080f;

            float targetX = mousePosition.x + 16f;
            float targetY = mousePosition.y + 16f;

            if (targetX + tooltipWidth > screenWidth - 12f)
                targetX = mousePosition.x - tooltipWidth - 16f;

            if (targetY + tooltipHeight > screenHeight - 12f)
                targetY = mousePosition.y - tooltipHeight - 16f;

            gameTooltip.style.left = Mathf.Max(12f, targetX);
            gameTooltip.style.top = Mathf.Max(12f, targetY);
        }

        #endregion

        private class CrewCardUI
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

                bool hasPortrait = crew.Definition != null && crew.Definition.portrait != null;
                if (PortraitBox != null)
                    PortraitBox.style.backgroundColor = crew.Definition != null ? crew.Definition.placeholderColor : Color.clear;
                if (Portrait != null)
                    Portrait.sprite = hasPortrait ? crew.Definition.portrait : null;
                if (Initials != null)
                {
                    Initials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;
                    Initials.text = crew.Definition != null ? crew.Definition.Initials : "?";
                    Initials.style.color = GetContrastColor(crew.Definition != null ? crew.Definition.placeholderColor : Color.white);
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

                if (StatS != null) StatS.text = crew.Strength.ToString();
                if (StatH != null) StatH.text = crew.Health.ToString("0");
                if (StatI != null) StatI.text = crew.Intelligence.ToString();
                if (StatF != null) StatF.text = crew.Faith.ToString();
                if (StatT != null) StatT.text = crew.Trauma.ToString("0");

                if (HungerLabel != null) HungerLabel.text = Localization.T("ui.carnet.hunger");
                if (EnergyLabel != null) EnergyLabel.text = Localization.T("ui.carnet.energy");
                if (MoraleLabel != null) MoraleLabel.text = Localization.T("ui.carnet.morale");
                if (HealthLabel != null) HealthLabel.text = Localization.T("ui.carnet.health");

                if (HungerFill != null) SetBar(HungerFill, HungerValue, crew.Hunger);
                if (EnergyFill != null) SetBar(EnergyFill, EnergyValue, crew.Energy);
                if (MoraleFill != null) SetBar(MoraleFill, MoraleValue, crew.Morale);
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

        private class CrewTokenUI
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

                SetChildrenPickingIgnore(root);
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

        private class BuildRowUI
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

        // =========================================================================
        // LÓGICA DEL EDITOR DE PERSONAJES 
        // =========================================================================

        private void OnCrewRecruitedHandler(CrewMember member)
        {
            CheckPendingCustomization();
        }

        public void CheckPendingCustomization()
        {
            if (controller == null || controller.State == null || controller.State.IsGameOver)
                return;

            if (IsOpen(customPromptModal) || IsOpen(characterEditorModal))
                return;

            if (controller.State.PendingCustomizationCrew.Count > 0)
            {
                currentPromptCrew = controller.State.PendingCustomizationCrew.Dequeue();
                if (currentPromptCrew != null && currentPromptCrew.IsAlive)
                {
                    if (customPromptName != null)
                        customPromptName.text = currentPromptCrew.FullName;

                    if (customPromptSubtitle != null)
                        customPromptSubtitle.text = Localization.T("custom.prompt.subtitle", currentPromptCrew.FirstName);

                    if (customPromptAvatar != null)
                        customPromptAvatar.sprite = currentPromptCrew.PortraitSprite;

                    Show(customPromptModal);
                }
            }
        }

        private void SkipCustomPrompt()
        {
            Hide(customPromptModal);
            currentPromptCrew = null;
            CheckPendingCustomization();
        }

        private void AcceptCustomPrompt()
        {
            CrewMember target = currentPromptCrew;
            Hide(customPromptModal);
            currentPromptCrew = null;
            if (target != null)
                OpenCharacterEditor(target, fromPrompt: true);
        }

        public void OpenCharacterEditor(CrewMember crew, bool fromPrompt = false)
        {
            if (crew == null)
                return;

            editingCrew = crew;
            isEditingFromPrompt = fromPrompt;

            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (crew.Appearance != null)
                workingAppearance = crew.Appearance.Clone();
            else
                workingAppearance = CrewAppearance.CreateRandom(lib);

            if (charEditorFirstName != null)
                charEditorFirstName.value = crew.FirstName;
            if (charEditorSurname != null)
                charEditorSurname.value = crew.Surname;

            BuildEditorPalettes();
            UpdateEditorControls();
            UpdateEditorPreview();

            Show(characterEditorModal);
        }

        private void SaveCharacterEditor()
        {
            if (editingCrew != null)
            {
                if (charEditorFirstName != null)
                    editingCrew.CustomFirstName = charEditorFirstName.value.Trim();
                if (charEditorSurname != null)
                    editingCrew.CustomSurname = charEditorSurname.value.Trim();

                if (string.IsNullOrEmpty(editingCrew.CustomFirstName))
                    editingCrew.CustomFirstName = "Tripulante";

                if (editingCrew.Appearance == null)
                    editingCrew.Appearance = new CrewAppearance();

                editingCrew.Appearance.CopyFrom(workingAppearance);
                CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
                editingCrew.InvalidateSpriteCache(lib);
            }

            Hide(characterEditorModal);
            editingCrew = null;
            Refresh();

            if (isEditingFromPrompt)
                CheckPendingCustomization();
        }

        private void CancelCharacterEditor()
        {
            Hide(characterEditorModal);
            editingCrew = null;

            if (isEditingFromPrompt)
                CheckPendingCustomization();
        }

        private void RandomizeAllInEditor()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (workingAppearance == null)
                workingAppearance = new CrewAppearance();

            workingAppearance.Randomize(lib);

            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (charEditorFirstName != null) charEditorFirstName.value = names.firstName;
                if (charEditorSurname != null) charEditorSurname.value = names.surname;
            }

            UpdateEditorControls();
            BuildEditorPalettes();
            UpdateEditorPreview();
        }

        private void RandomizeNameInEditor()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (charEditorFirstName != null) charEditorFirstName.value = names.firstName;
                if (charEditorSurname != null) charEditorSurname.value = names.surname;
            }
            UpdateEditorPreviewText();
        }

        private void ResetEditorValues()
        {
            if (editingCrew != null)
            {
                if (editingCrew.Appearance != null)
                    workingAppearance = editingCrew.Appearance.Clone();
                else
                    workingAppearance = new CrewAppearance();

                if (charEditorFirstName != null) charEditorFirstName.value = editingCrew.FirstName;
                if (charEditorSurname != null) charEditorSurname.value = editingCrew.Surname;
            }

            UpdateEditorControls();
            BuildEditorPalettes();
            UpdateEditorPreview();
        }

        private void UpdateEditorPreviewText()
        {
            if (charEditorPreviewName != null)
            {
                string fn = charEditorFirstName != null ? charEditorFirstName.value : "";
                string sn = charEditorSurname != null ? charEditorSurname.value : "";
                charEditorPreviewName.text = $"{fn} {sn}".Trim();
            }
        }

        private void UpdateEditorPreview()
        {
            UpdateEditorPreviewText();

            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (charEditorPortrait != null && workingAppearance != null)
            {
                Sprite portrait = CharacterSpriteGenerator.GeneratePortrait(workingAppearance, lib);
                charEditorPortrait.sprite = portrait;
            }

            if (charEditorToken != null && workingAppearance != null)
            {
                Sprite token = CharacterSpriteGenerator.GenerateCharacterToken(workingAppearance, lib);
                charEditorToken.sprite = token;
            }

            if (charEditorPreviewRole != null && editingCrew != null)
            {
                charEditorPreviewRole.text = editingCrew.AssignmentLabel;
            }
        }

        private void UpdateEditorControls()
        {
            if (workingAppearance == null) return;

            // Labels de los steppers
            var bodyOpts = GetBodyOptions();
            if (charEditorBodyLabel != null)
            {
                int bIdx = bodyOpts.FindIndex(o => o.id == workingAppearance.bodyTypeId);
                string key = bIdx >= 0 ? bodyOpts[bIdx].displayNameKey : "custom.body.standard";
                charEditorBodyLabel.text = Localization.T(key);
            }

            var hairOpts = GetHairOptions();
            if (charEditorHairLabel != null)
            {
                workingAppearance.hairStyleIndex = Mathf.Clamp(workingAppearance.hairStyleIndex, 0, hairOpts.Count - 1);
                charEditorHairLabel.text = Localization.T(hairOpts[workingAppearance.hairStyleIndex].displayNameKey);
                workingAppearance.hairStyleId = hairOpts[workingAppearance.hairStyleIndex].id;
            }

            var beardOpts = GetBeardOptions();
            if (charEditorBeardLabel != null)
            {
                workingAppearance.facialHairIndex = Mathf.Clamp(workingAppearance.facialHairIndex, 0, beardOpts.Count - 1);
                charEditorBeardLabel.text = Localization.T(beardOpts[workingAppearance.facialHairIndex].displayNameKey);
                workingAppearance.facialHairId = beardOpts[workingAppearance.facialHairIndex].id;
            }

            var detailOpts = GetDetailOptions();
            if (charEditorDetailLabel != null)
            {
                workingAppearance.faceDetailIndex = Mathf.Clamp(workingAppearance.faceDetailIndex, 0, detailOpts.Count - 1);
                charEditorDetailLabel.text = Localization.T(detailOpts[workingAppearance.faceDetailIndex].displayNameKey);
                workingAppearance.faceDetailId = detailOpts[workingAppearance.faceDetailIndex].id;
            }

            var outfitOpts = GetOutfitOptions();
            if (charEditorOutfitLabel != null)
            {
                workingAppearance.outfitIndex = Mathf.Clamp(workingAppearance.outfitIndex, 0, outfitOpts.Count - 1);
                charEditorOutfitLabel.text = Localization.T(outfitOpts[workingAppearance.outfitIndex].displayNameKey);
                workingAppearance.outfitId = outfitOpts[workingAppearance.outfitIndex].id;
            }
        }

        private void StepOption(ref string currentId, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            string targetId = currentId;
            int idx = list.FindIndex(o => o.id == targetId);
            if (idx < 0) idx = 0;
            idx = (idx + dir + list.Count) % list.Count;
            currentId = list[idx].id;
            UpdateEditorControls();
            UpdateEditorPreview();
        }

        private void StepOptionIndex(ref int currentIndex, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            currentIndex = (currentIndex + dir + list.Count) % list.Count;
            UpdateEditorControls();
            UpdateEditorPreview();
        }

        private void BuildEditorPalettes()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            Color[] skinTones = lib != null && lib.skinTones != null && lib.skinTones.Length > 0 ? lib.skinTones : CrewAppearance.DefaultSkinTones;
            Color[] hairColors = lib != null && lib.hairColors != null && lib.hairColors.Length > 0 ? lib.hairColors : CrewAppearance.DefaultHairColors;
            Color[] clothColors = lib != null && lib.clothingColors != null && lib.clothingColors.Length > 0 ? lib.clothingColors : new Color[] { Color.blue, Color.red, Color.green, Color.gray };

            BuildPaletteRow(charEditorSkinTones, skinTones, workingAppearance.skinColor, col => {
                workingAppearance.skinColor = col;
                UpdateEditorPreview();
            });

            BuildPaletteRow(charEditorHairColors, hairColors, workingAppearance.hairColor, col => {
                workingAppearance.hairColor = col;
                UpdateEditorPreview();
            });

            BuildPaletteRow(charEditorCloth1, clothColors, workingAppearance.outfitPrimaryColor, col => {
                workingAppearance.outfitPrimaryColor = col;
                UpdateEditorPreview();
            });

            BuildPaletteRow(charEditorCloth2, clothColors, workingAppearance.outfitSecondaryColor, col => {
                workingAppearance.outfitSecondaryColor = col;
                UpdateEditorPreview();
            });
        }

        private void BuildPaletteRow(VisualElement container, Color[] palette, Color selectedCol, System.Action<Color> onSelect)
        {
            if (container == null) return;
            container.Clear();

            for (int i = 0; i < palette.Length; i++)
            {
                Color c = palette[i];
                Button swatch = new Button();
                swatch.AddToClassList("char-editor-color-swatch");
                swatch.style.backgroundColor = c;

                bool isSelected = Vector4.Distance(c, selectedCol) < 0.05f;
                if (isSelected)
                    swatch.AddToClassList("selected");

                swatch.clicked += () => {
                    foreach (VisualElement child in container.Children())
                        child.RemoveFromClassList("selected");
                    swatch.AddToClassList("selected");
                    onSelect?.Invoke(c);
                };

                container.Add(swatch);
            }
        }

        private List<CustomizationPartOption> GetBodyOptions()
        {
            if (database != null && database.characterLibrary != null && database.characterLibrary.bodyTypes.Count > 0)
                return database.characterLibrary.bodyTypes;
            return CharacterCustomizationLibrary.CreateDefault().bodyTypes;
        }

        private List<CustomizationPartOption> GetHairOptions()
        {
            if (database != null && database.characterLibrary != null && database.characterLibrary.hairStyles.Count > 0)
                return database.characterLibrary.hairStyles;
            return CharacterCustomizationLibrary.CreateDefault().hairStyles;
        }

        private List<CustomizationPartOption> GetBeardOptions()
        {
            if (database != null && database.characterLibrary != null && database.characterLibrary.facialHairs.Count > 0)
                return database.characterLibrary.facialHairs;
            return CharacterCustomizationLibrary.CreateDefault().facialHairs;
        }

        private List<CustomizationPartOption> GetDetailOptions()
        {
            if (database != null && database.characterLibrary != null && database.characterLibrary.faceDetails.Count > 0)
                return database.characterLibrary.faceDetails;
            return CharacterCustomizationLibrary.CreateDefault().faceDetails;
        }

        private List<CustomizationPartOption> GetOutfitOptions()
        {
            if (database != null && database.characterLibrary != null && database.characterLibrary.outfits.Count > 0)
                return database.characterLibrary.outfits;
            return CharacterCustomizationLibrary.CreateDefault().outfits;
        }

        private static string BuildTraits(CrewMember crew)
        {
            StringBuilder traits = new StringBuilder();
            for (int i = 0; i < crew.Traits.Count; i++)
            {
                if (crew.Traits[i] == null)
                    continue;
                if (traits.Length > 0)
                    traits.Append(" · ");
                traits.Append(Localization.TraitName(crew.Traits[i]));
            }

            return traits.ToString();
        }

        #region Embarkation Expedition Setup

        public void OpenEmbarkationModal()
        {
            if (controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;

            while (state.Crew.Count < 3)
            {
                state.AddRandomCrew(enqueueForPrompt: false);
            }

            if (string.IsNullOrEmpty(state.ShipName))
                state.ShipName = "Céfiro Errante";

            if (embarkShipName != null)
                embarkShipName.value = state.ShipName;

            if (shipNameLabel != null)
                shipNameLabel.text = state.ShipName;

            for (int i = 0; i < 3; i++)
            {
                CrewMember c = state.Crew[i];
                if (c.Appearance != null)
                    embarkAppearances[i] = c.Appearance.Clone();
                else
                    embarkAppearances[i] = CrewAppearance.CreateRandom(lib);

                var generatedName = lib != null ? lib.GenerateRandomName() : (firstName: "Tripulante", surname: "");
                string fName = !string.IsNullOrWhiteSpace(c.CustomFirstName) && c.CustomFirstName != "Tripulante"
                    ? c.CustomFirstName
                    : (!string.IsNullOrWhiteSpace(c.Definition != null ? c.Definition.crewName : null) ? c.Definition.crewName : generatedName.firstName);
                string sName = !string.IsNullOrWhiteSpace(c.CustomSurname)
                    ? c.CustomSurname
                    : (!string.IsNullOrWhiteSpace(c.Definition != null ? c.Definition.surname : null) ? c.Definition.surname : generatedName.surname);

                embarkFirstNames[i] = fName;
                embarkSurnames[i] = sName;
                embarkTraits[i] = new List<TraitDefinition>(c.Traits);
            }

            currentEmbarkIndex = -1;
            SwitchEmbarkTab(0);
            Show(embarkModal);
        }

        private void SwitchEmbarkTab(int newIndex)
        {
            if (currentEmbarkIndex >= 0 && currentEmbarkIndex < 3)
            {
                if (embarkFirstName != null)
                    embarkFirstNames[currentEmbarkIndex] = embarkFirstName.value;
                if (embarkSurname != null)
                    embarkSurnames[currentEmbarkIndex] = embarkSurname.value;
            }

            currentEmbarkIndex = Mathf.Clamp(newIndex, 0, 2);

            for (int i = 0; i < 3; i++)
            {
                if (embarkTabs[i] != null)
                {
                    if (i == currentEmbarkIndex)
                        embarkTabs[i].AddToClassList("selected");
                    else
                        embarkTabs[i].RemoveFromClassList("selected");
                }
            }

            if (embarkFirstName != null)
                embarkFirstName.value = embarkFirstNames[currentEmbarkIndex];
            if (embarkSurname != null)
                embarkSurname.value = embarkSurnames[currentEmbarkIndex];

            BuildEmbarkPalettes();
            BuildEmbarkTraitChips();
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void BuildEmbarkTraitChips()
        {
            if (embarkTraitsContainer == null)
                return;

            embarkTraitsContainer.Clear();

            List<TraitDefinition> availableTraits = database != null && database.traits != null
                ? database.traits
                : new List<TraitDefinition>();

            List<TraitDefinition> currentTraits = embarkTraits[currentEmbarkIndex];
            if (currentTraits == null)
            {
                currentTraits = new List<TraitDefinition>();
                embarkTraits[currentEmbarkIndex] = currentTraits;
            }

            foreach (TraitDefinition t in availableTraits)
            {
                if (t == null) continue;
                TraitDefinition trait = t;
                Button chip = new Button();
                chip.AddToClassList("embark-trait-chip");
                chip.text = Localization.TraitName(trait);
                chip.tooltip = Localization.TraitDescription(trait);

                if (currentTraits.Contains(trait))
                    chip.AddToClassList("selected");

                chip.clicked += () => ToggleEmbarkTrait(trait);
                embarkTraitsContainer.Add(chip);
            }
        }

        private void ToggleEmbarkTrait(TraitDefinition trait)
        {
            if (trait == null) return;
            List<TraitDefinition> current = embarkTraits[currentEmbarkIndex];
            if (current == null)
            {
                current = new List<TraitDefinition>();
                embarkTraits[currentEmbarkIndex] = current;
            }

            if (current.Contains(trait))
            {
                current.Remove(trait);
            }
            else
            {
                if (current.Count >= 2)
                    current.RemoveAt(0);
                current.Add(trait);
            }

            BuildEmbarkTraitChips();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void UpdateEmbarkControls()
        {
            if (embarkAppearances[currentEmbarkIndex] == null) return;
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];

            var bodyOpts = GetBodyOptions();
            if (embarkBodyLabel != null)
            {
                int bIdx = bodyOpts.FindIndex(o => o.id == app.bodyTypeId);
                string key = bIdx >= 0 ? bodyOpts[bIdx].displayNameKey : "custom.body.standard";
                embarkBodyLabel.text = Localization.T(key);
            }

            var hairOpts = GetHairOptions();
            if (embarkHairLabel != null)
            {
                app.hairStyleIndex = Mathf.Clamp(app.hairStyleIndex, 0, hairOpts.Count - 1);
                embarkHairLabel.text = Localization.T(hairOpts[app.hairStyleIndex].displayNameKey);
                app.hairStyleId = hairOpts[app.hairStyleIndex].id;
            }

            var beardOpts = GetBeardOptions();
            if (embarkBeardLabel != null)
            {
                app.facialHairIndex = Mathf.Clamp(app.facialHairIndex, 0, beardOpts.Count - 1);
                embarkBeardLabel.text = Localization.T(beardOpts[app.facialHairIndex].displayNameKey);
                app.facialHairId = beardOpts[app.facialHairIndex].id;
            }

            var detailOpts = GetDetailOptions();
            if (embarkDetailLabel != null)
            {
                app.faceDetailIndex = Mathf.Clamp(app.faceDetailIndex, 0, detailOpts.Count - 1);
                embarkDetailLabel.text = Localization.T(detailOpts[app.faceDetailIndex].displayNameKey);
                app.faceDetailId = detailOpts[app.faceDetailIndex].id;
            }

            var outfitOpts = GetOutfitOptions();
            if (embarkOutfitLabel != null)
            {
                app.outfitIndex = Mathf.Clamp(app.outfitIndex, 0, outfitOpts.Count - 1);
                embarkOutfitLabel.text = Localization.T(outfitOpts[app.outfitIndex].displayNameKey);
                app.outfitId = outfitOpts[app.outfitIndex].id;
            }
        }

        private void StepEmbarkBody(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            List<CustomizationPartOption> list = GetBodyOptions();
            if (list == null || list.Count == 0) return;
            int idx = list.FindIndex(o => o.id == app.bodyTypeId);
            if (idx < 0) idx = 0;
            idx = (idx + dir + list.Count) % list.Count;
            app.bodyTypeId = list[idx].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void StepEmbarkHair(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            List<CustomizationPartOption> list = GetHairOptions();
            if (list == null || list.Count == 0) return;
            app.hairStyleIndex = (app.hairStyleIndex + dir + list.Count) % list.Count;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void StepEmbarkBeard(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            List<CustomizationPartOption> list = GetBeardOptions();
            if (list == null || list.Count == 0) return;
            app.facialHairIndex = (app.facialHairIndex + dir + list.Count) % list.Count;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void StepEmbarkDetail(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            List<CustomizationPartOption> list = GetDetailOptions();
            if (list == null || list.Count == 0) return;
            app.faceDetailIndex = (app.faceDetailIndex + dir + list.Count) % list.Count;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void StepEmbarkOutfit(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            List<CustomizationPartOption> list = GetOutfitOptions();
            if (list == null || list.Count == 0) return;
            app.outfitIndex = (app.outfitIndex + dir + list.Count) % list.Count;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void BuildEmbarkPalettes()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            Color[] skinTones = lib != null && lib.skinTones != null && lib.skinTones.Length > 0 ? lib.skinTones : CrewAppearance.DefaultSkinTones;
            Color[] hairColors = lib != null && lib.hairColors != null && lib.hairColors.Length > 0 ? lib.hairColors : CrewAppearance.DefaultHairColors;
            Color[] clothColors = lib != null && lib.clothingColors != null && lib.clothingColors.Length > 0 ? lib.clothingColors : new Color[] { Color.blue, Color.red, Color.green, Color.gray };

            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;

            BuildPaletteRow(embarkSkinTones, skinTones, app.skinColor, col => {
                app.skinColor = col;
                UpdateEmbarkPreview();
                UpdateEmbarkTabHeaders();
            });

            BuildPaletteRow(embarkHairColors, hairColors, app.hairColor, col => {
                app.hairColor = col;
                UpdateEmbarkPreview();
                UpdateEmbarkTabHeaders();
            });

            BuildPaletteRow(embarkCloth1, clothColors, app.outfitPrimaryColor, col => {
                app.outfitPrimaryColor = col;
                UpdateEmbarkPreview();
            });

            BuildPaletteRow(embarkCloth2, clothColors, app.outfitSecondaryColor, col => {
                app.outfitSecondaryColor = col;
                UpdateEmbarkPreview();
            });
        }

        private void UpdateEmbarkPreview()
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;

            string fn = embarkFirstName != null ? embarkFirstName.value : "";
            string sn = embarkSurname != null ? embarkSurname.value : "";
            if (embarkPreviewName != null)
                embarkPreviewName.text = $"{fn} {sn}".Trim();

            List<TraitDefinition> traits = embarkTraits[currentEmbarkIndex];
            if (embarkPreviewTraits != null)
            {
                if (traits == null || traits.Count == 0)
                {
                    embarkPreviewTraits.text = Localization.T("embark.traits_none");
                }
                else
                {
                    List<string> names = new List<string>();
                    foreach (var t in traits)
                    {
                        if (t != null) names.Add(Localization.TraitName(t));
                    }
                    embarkPreviewTraits.text = string.Join(" • ", names);
                }
            }

            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (embarkPreviewPortrait != null)
                embarkPreviewPortrait.sprite = CharacterSpriteGenerator.GeneratePortrait(app, lib);

            if (embarkPreviewToken != null)
                embarkPreviewToken.sprite = CharacterSpriteGenerator.GenerateCharacterToken(app, lib);

            if (embarkTabImgs[currentEmbarkIndex] != null)
                embarkTabImgs[currentEmbarkIndex].sprite = embarkPreviewPortrait != null ? embarkPreviewPortrait.sprite : null;
        }

        private void UpdateEmbarkTabHeaders()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            for (int i = 0; i < 3; i++)
            {
                string fn = embarkFirstNames[i];
                if (embarkTabNames[i] != null)
                {
                    embarkTabNames[i].text = string.IsNullOrWhiteSpace(fn)
                        ? $"{Localization.T("embark.tab_prefix")} {i + 1}"
                        : fn;
                }

                if (embarkTabTraits[i] != null)
                {
                    List<TraitDefinition> list = embarkTraits[i];
                    if (list == null || list.Count == 0)
                    {
                        embarkTabTraits[i].text = Localization.T("embark.traits_none");
                    }
                    else
                    {
                        List<string> names = new List<string>();
                        foreach (var t in list)
                        {
                            if (t != null) names.Add(Localization.TraitName(t));
                        }
                        embarkTabTraits[i].text = string.Join(", ", names);
                    }
                }

                if (embarkTabImgs[i] != null && embarkAppearances[i] != null)
                {
                    embarkTabImgs[i].sprite = CharacterSpriteGenerator.GeneratePortrait(embarkAppearances[i], lib);
                }
            }
        }

        private void RandomizeShipName()
        {
            if (RandomShipNames.Length == 0) return;
            string newName = RandomShipNames[UnityEngine.Random.Range(0, RandomShipNames.Length)];
            if (embarkShipName != null) embarkShipName.value = newName;
            if (controller != null && controller.State != null)
            {
                controller.State.ShipName = newName;
                if (shipNameLabel != null) shipNameLabel.text = newName;
            }
        }

        private void RandomizeEmbarkCurrentCharacter()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (embarkAppearances[currentEmbarkIndex] == null)
                embarkAppearances[currentEmbarkIndex] = new CrewAppearance();

            embarkAppearances[currentEmbarkIndex].Randomize(lib);

            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (embarkFirstName != null) embarkFirstName.value = names.firstName;
                if (embarkSurname != null) embarkSurname.value = names.surname;
                embarkFirstNames[currentEmbarkIndex] = names.firstName;
                embarkSurnames[currentEmbarkIndex] = names.surname;
            }

            // Pick 1-2 random traits
            if (database != null && database.traits != null && database.traits.Count > 0)
            {
                List<TraitDefinition> pool = new List<TraitDefinition>(database.traits);
                List<TraitDefinition> picked = new List<TraitDefinition>();
                int count = UnityEngine.Random.Range(1, 3);
                for (int i = 0; i < count && pool.Count > 0; i++)
                {
                    int idx = UnityEngine.Random.Range(0, pool.Count);
                    picked.Add(pool[idx]);
                    pool.RemoveAt(idx);
                }
                embarkTraits[currentEmbarkIndex] = picked;
            }

            UpdateEmbarkControls();
            BuildEmbarkPalettes();
            BuildEmbarkTraitChips();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void RandomizeEmbarkCurrentName()
        {
            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;
            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (embarkFirstName != null) embarkFirstName.value = names.firstName;
                if (embarkSurname != null) embarkSurname.value = names.surname;
                embarkFirstNames[currentEmbarkIndex] = names.firstName;
                embarkSurnames[currentEmbarkIndex] = names.surname;
            }
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void OnEmbarkNameInputChanged()
        {
            if (currentEmbarkIndex >= 0 && currentEmbarkIndex < 3)
            {
                embarkFirstNames[currentEmbarkIndex] = embarkFirstName != null ? embarkFirstName.value : "";
                embarkSurnames[currentEmbarkIndex] = embarkSurname != null ? embarkSurname.value : "";
                UpdateEmbarkPreview();
                UpdateEmbarkTabHeaders();
            }
        }

        private void LaunchEmbarkation()
        {
            if (controller == null || controller.State == null)
                return;

            GameState state = controller.State;

            if (currentEmbarkIndex >= 0 && currentEmbarkIndex < 3)
            {
                if (embarkFirstName != null) embarkFirstNames[currentEmbarkIndex] = embarkFirstName.value;
                if (embarkSurname != null) embarkSurnames[currentEmbarkIndex] = embarkSurname.value;
            }

            if (embarkShipName != null && !string.IsNullOrWhiteSpace(embarkShipName.value))
            {
                state.ShipName = embarkShipName.value.Trim();
                if (shipNameLabel != null) shipNameLabel.text = state.ShipName;
            }

            CharacterCustomizationLibrary lib = database != null ? database.characterLibrary : null;

            for (int i = 0; i < 3 && i < state.Crew.Count; i++)
            {
                CrewMember crew = state.Crew[i];
                string fn = embarkFirstNames[i];
                string sn = embarkSurnames[i];

                if (string.IsNullOrWhiteSpace(fn))
                {
                    var fallbackNames = lib != null ? lib.GenerateRandomName() : (firstName: "Tripulante", surname: "");
                    fn = fallbackNames.firstName;
                    if (string.IsNullOrWhiteSpace(sn)) sn = fallbackNames.surname;
                }

                crew.CustomFirstName = fn.Trim();
                crew.CustomSurname = sn != null ? sn.Trim() : "";

                if (crew.Appearance == null)
                    crew.Appearance = new CrewAppearance();

                crew.Appearance.CopyFrom(embarkAppearances[i]);
                crew.CustomTraits = new List<TraitDefinition>(embarkTraits[i]);
                crew.InvalidateSpriteCache(lib);
            }

            state.IsInitialEmbarkationPending = false;
            controller.AddLog(Localization.T("log.embark_success", state.ShipName));

            // Guardar automáticamente la nueva expedición en la ranura activa
            SaveSystem.Save(state, SaveSystem.ActiveSlotIndex);

            Hide(embarkModal);
            Refresh();
        }

        #endregion
    }
}
