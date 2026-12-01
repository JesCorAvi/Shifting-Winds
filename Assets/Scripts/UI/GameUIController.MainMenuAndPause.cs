using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        #region Main Menu, Settings, Pause & Slots Fields

        // Pantalla de Inicio (Main Menu Start Screen)
        private bool isMainMenuActive = true;
        private VisualElement mainMenuOverlay;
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
        private Button menuBtnQuickLang;

        // Modal de Ajustes (Settings)
        private VisualElement settingsModal;
        private Label settingsTitle;
        private Button settingsClose;
        private Button settingsCloseBottom;
        private Label settingsLblLanguage;
        private Button settingsLangEs;
        private Button settingsLangEn;
        private Label settingsLblUiScale;
        private Slider settingsSliderUiScale;
        private Label settingsValUiScale;
        private Label firstLangUiScaleLabel;
        private Slider firstLangSliderUiScale;
        private Label firstLangValUiScale;
        private Label firstLangUiScaleHint;
        private PanelSettings runtimePanelSettings;
        private Vector2Int baseUiReferenceResolution = new Vector2Int(1920, 1080);
        private float currentUiScale = 1f;
        private const float MinUiScale = 0.8f;
        private const float MaxUiScale = 1.25f;
        private const string UiScalePrefKey = "ShiftingWinds.UiScale";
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

        // Modal de Selección de Idioma (Primer Arranque)
        private const string LanguagePrefKey = "ShiftingWinds.Language";
        private const string LanguageSelectedPrefKey = "ShiftingWinds.LanguageSelected.v2";
        private VisualElement firstLangModal;
        private Button firstLangEnBtn;
        private Button firstLangEsBtn;
        private Label firstLangSelectionNote;
        private Button firstLangConfirmBtn;
        private GameLanguage pendingFirstLaunchLanguage = GameLanguage.English;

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

        #endregion

        #region Main Menu, Settings, Pause & Slots Logic

        private static void SaveLanguagePreference(GameLanguage lang)
        {
            PlayerPrefs.SetInt(LanguagePrefKey, (int)lang);
            PlayerPrefs.SetInt(LanguageSelectedPrefKey, 1);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Crea una copia en memoria de PanelSettings para no modificar el asset del proyecto
        /// al ajustar el tamaño de la interfaz en tiempo de ejecución.
        /// </summary>
        private void PrepareRuntimePanelSettings()
        {
            if (document == null || runtimePanelSettings != null)
                return;

            PanelSettings source = document.panelSettings;
            if (source == null)
                return;

            baseUiReferenceResolution = source.referenceResolution;
            if (baseUiReferenceResolution.x <= 0 || baseUiReferenceResolution.y <= 0)
                baseUiReferenceResolution = new Vector2Int(1920, 1080);

            runtimePanelSettings = Instantiate(source);
            runtimePanelSettings.name = source.name + " (Runtime)";
            runtimePanelSettings.hideFlags = HideFlags.DontSave;
            document.panelSettings = runtimePanelSettings;

            ApplyUiScale(LoadUiScalePreference(), false);
        }

        private static float LoadUiScalePreference()
        {
            return Mathf.Clamp(PlayerPrefs.GetFloat(UiScalePrefKey, 1f), MinUiScale, MaxUiScale);
        }

        private void ApplyUiScale(float scale, bool savePreference)
        {
            float clamped = Mathf.Clamp(scale, MinUiScale, MaxUiScale);
            currentUiScale = clamped;

            if (runtimePanelSettings != null)
            {
                runtimePanelSettings.referenceResolution = new Vector2Int(
                    Mathf.Max(1, Mathf.RoundToInt(baseUiReferenceResolution.x / clamped)),
                    Mathf.Max(1, Mathf.RoundToInt(baseUiReferenceResolution.y / clamped)));
            }

            if (settingsSliderUiScale != null)
                settingsSliderUiScale.SetValueWithoutNotify(clamped);
            if (firstLangSliderUiScale != null)
                firstLangSliderUiScale.SetValueWithoutNotify(clamped);
            if (settingsValUiScale != null)
                settingsValUiScale.text = $"{Mathf.RoundToInt(clamped * 100f)}%";
            if (firstLangValUiScale != null)
                firstLangValUiScale.text = $"{Mathf.RoundToInt(clamped * 100f)}%";

            if (savePreference)
            {
                PlayerPrefs.SetFloat(UiScalePrefKey, clamped);
                PlayerPrefs.Save();
            }

            if (initialized && isMainMenuActive)
                ApplyMainMenuFraming();
        }

        /// <summary>
        /// Mantiene el barco centrado en la zona derecha del menú y lo aleja
        /// ligeramente cuando la interfaz crece para no invadir el panel.
        /// </summary>
        private void ApplyMainMenuFraming(bool snap = false)
        {
            if (!isMainMenuActive)
                return;

            float t = Mathf.Clamp01(Mathf.InverseLerp(1f, MaxUiScale, currentUiScale));
            SetTargetZoom(Mathf.Lerp(0.85f, 0.70f, t));
            targetPanOffset = new Vector2(
                Mathf.Lerp(170f, 300f, t),
                Mathf.Lerp(15f, -55f, t));

            if (snap)
                currentZoom = targetZoom;
        }

        private void ApplySavedLanguagePreference()
        {
            if (PlayerPrefs.HasKey(LanguagePrefKey))
            {
                int saved = PlayerPrefs.GetInt(LanguagePrefKey, (int)GameLanguage.English);
                GameLanguage lang = saved == (int)GameLanguage.Spanish ? GameLanguage.Spanish : GameLanguage.English;
                Localization.SetLanguage(lang);
            }
        }

        private void CheckFirstLaunchLanguageModal()
        {
            if (firstLangModal == null)
                return;

            if (PlayerPrefs.GetInt(LanguageSelectedPrefKey, 0) == 1)
                return;

            HideMainMenuOverlay();
            firstLangModal.RemoveFromClassList("fade-out");
            firstLangModal.pickingMode = PickingMode.Position;

            SelectFirstLaunchLanguage(Localization.CurrentLanguage);
            Show(firstLangModal);
        }

        private void SelectFirstLaunchLanguage(GameLanguage lang)
        {
            pendingFirstLaunchLanguage = lang;
            Localization.SetLanguage(lang);
            ApplyLocalization();
            RefreshMainMenu();

            firstLangEnBtn?.EnableInClassList("selected", lang == GameLanguage.English);
            firstLangEsBtn?.EnableInClassList("selected", lang == GameLanguage.Spanish);

            if (firstLangSelectionNote != null)
            {
                firstLangSelectionNote.text = lang == GameLanguage.Spanish
                    ? "Idioma seleccionado: Español"
                    : "Selected language: English";
            }

            if (firstLangUiScaleLabel != null)
            {
                firstLangUiScaleLabel.text = lang == GameLanguage.Spanish
                    ? "TAMAÑO DE INTERFAZ Y TEXTO"
                    : "UI & TEXT SIZE";
            }

            if (firstLangUiScaleHint != null)
            {
                firstLangUiScaleHint.text = lang == GameLanguage.Spanish
                    ? "Puedes cambiarlo luego en Ajustes."
                    : "You can change it later in Settings.";
            }

            if (firstLangConfirmBtn != null)
            {
                firstLangConfirmBtn.text = lang == GameLanguage.Spanish
                    ? "CONTINUAR EN ESPAÑOL"
                    : "CONTINUE IN ENGLISH";
            }
        }

        private void ConfirmFirstLaunchLanguage()
        {
            SaveLanguagePreference(pendingFirstLaunchLanguage);
            ShowMainMenuOverlay();
            if (firstLangModal != null)
            {
                firstLangModal.pickingMode = PickingMode.Ignore;
                firstLangModal.AddToClassList("fade-out");
                firstLangModal.schedule.Execute(() =>
                {
                    Hide(firstLangModal);
                    firstLangModal.RemoveFromClassList("fade-out");
                    firstLangModal.pickingMode = PickingMode.Position;
                }).StartingIn(680);
            }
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
            if (menuBtnCreditsText != null) menuBtnCreditsText.text = Localization.T("menu.credits");
            if (menuBtnCreditsSub != null) menuBtnCreditsSub.text = Localization.T("menu.credits_sub");
            if (menuBtnQuitText != null) menuBtnQuitText.text = Localization.T("menu.quit");
            if (menuBtnQuitSub != null) menuBtnQuitSub.text = Localization.T("menu.quit_sub");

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

        private void OnNewGameClicked()
        {
            OpenSlotsModal(SlotModalMode.ChooseNew);
        }

        private void OnContinueClicked()
        {
            OpenSlotsModal(SlotModalMode.Load);
        }

        private void ShowMainMenuOverlay()
        {
            if (mainMenuOverlay == null)
                return;

            mainMenuOverlay.RemoveFromClassList("hidden");
            mainMenuOverlay.style.display = DisplayStyle.Flex;
        }

        private void HideMainMenuOverlay()
        {
            if (mainMenuOverlay == null)
                return;

            mainMenuOverlay.AddToClassList("hidden");
            mainMenuOverlay.style.display = DisplayStyle.None;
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
            if (controller != null && controller.State != null)
            {
                TutorialSystem.RestartTutorial(controller.State);
                Hide(settingsModal);
                Hide(pauseModal);
                UpdateTutorialStepUI();
            }
            if (settingsResetFeedback != null)
            {
                settingsResetFeedback.text = Localization.T("tutorial.menu.restart_done");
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
                            HideMainMenuOverlay();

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
                    HideMainMenuOverlay();

                    SetTargetZoom(1.0f);
                    targetPanOffset = Vector2.zero;

                    if (controller != null)
                    {
                        MemoryTrace.Mark("SlotChoose before Initialize");
                        controller.Initialize(database);
                        MemoryTrace.Mark("SlotChoose after Initialize");
                        OpenEmbarkationModal();
                        MemoryTrace.Mark("SlotChoose after OpenEmbark");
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
            ClearRopes();
            wasExpeditionActiveLastFrame = false;
            ResetTravelTransitionState();
            cachedExpeditionLooters.Clear();

            isMainMenuActive = true;
            root.AddToClassList("in-main-menu");
            ShowMainMenuOverlay();

            targetElevation = 0f;
            cameraElevation = 0f;
            exteriorHullOpacity = 0f;
            ApplyMainMenuFraming();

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

        #endregion
    }
}
