using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        #region Dynamic Collections Fields

        private readonly List<RoomSlotUI> roomSlots = new List<RoomSlotUI>();
        private readonly List<CrewCardUI> crewCards = new List<CrewCardUI>();
        private readonly List<CrewTokenUI> crewTokens = new List<CrewTokenUI>();
        private readonly List<BuildRowUI> buildRows = new List<BuildRowUI>();

        #endregion

        #region Dynamic Elements & Callbacks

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

            crewBehindSails?.Clear();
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
            buildRows.Clear();
            int roomCount = (database != null && database.buildableRooms != null && database.buildableRooms.Count > 0) ? database.buildableRooms.Count : BuildRoomCount;
            for (int i = 0; i < roomCount; i++)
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
                    {
                        controller.SelectCrew(card.Crew);
                        NotifyTutorialCrewSelected();
                    }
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

            // Steppers de apariencia modular
            if (charEditorEyesPrev != null) charEditorEyesPrev.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.eyesIndex, -1, GetEyesOptions()); };
            if (charEditorEyesNext != null) charEditorEyesNext.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.eyesIndex, 1, GetEyesOptions()); };

            if (charEditorEyebrowsPrev != null) charEditorEyebrowsPrev.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.eyebrowsIndex, -1, GetEyebrowsOptions()); };
            if (charEditorEyebrowsNext != null) charEditorEyebrowsNext.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.eyebrowsIndex, 1, GetEyebrowsOptions()); };

            if (charEditorHairPrev != null) charEditorHairPrev.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.hairStyleIndex, -1, GetHairOptions()); };
            if (charEditorHairNext != null) charEditorHairNext.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.hairStyleIndex, 1, GetHairOptions()); };

            if (charEditorTopPrev != null) charEditorTopPrev.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.topIndex, -1, GetTopOptions()); };
            if (charEditorTopNext != null) charEditorTopNext.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.topIndex, 1, GetTopOptions()); };

            if (charEditorBottomPrev != null) charEditorBottomPrev.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.bottomIndex, -1, GetBottomOptions()); };
            if (charEditorBottomNext != null) charEditorBottomNext.clicked += () => { if (workingAppearance != null) StepOptionIndex(ref workingAppearance.bottomIndex, 1, GetBottomOptions()); };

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

            if (embarkEyesPrev != null) embarkEyesPrev.clicked += () => StepEmbarkEyes(-1);
            if (embarkEyesNext != null) embarkEyesNext.clicked += () => StepEmbarkEyes(1);

            if (embarkEyebrowsPrev != null) embarkEyebrowsPrev.clicked += () => StepEmbarkEyebrows(-1);
            if (embarkEyebrowsNext != null) embarkEyebrowsNext.clicked += () => StepEmbarkEyebrows(1);

            if (embarkHairPrev != null) embarkHairPrev.clicked += () => StepEmbarkHair(-1);
            if (embarkHairNext != null) embarkHairNext.clicked += () => StepEmbarkHair(1);

            if (embarkTopPrev != null) embarkTopPrev.clicked += () => StepEmbarkTop(-1);
            if (embarkTopNext != null) embarkTopNext.clicked += () => StepEmbarkTop(1);

            if (embarkBottomPrev != null) embarkBottomPrev.clicked += () => StepEmbarkBottom(-1);
            if (embarkBottomNext != null) embarkBottomNext.clicked += () => StepEmbarkBottom(1);
            debugClose.clicked += HideDebug;
            eventContinue.clicked += controller.DismissEvent;
            relationsClose.clicked += HideRelations;
            relationsCloseBottom.clicked += HideRelations;
            if (masteryButton != null) masteryButton.clicked += OpenMasteryForSelectedCrew;
            if (masteryClose != null) masteryClose.clicked += HideMastery;
            if (masteryCloseBottom != null) masteryCloseBottom.clicked += HideMastery;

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

            if (gameOverMenuButton != null)
            {
                gameOverMenuButton.clicked += () =>
                {
                    Hide(gameOverModal);
                    ReturnToMainMenu();
                };
            }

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
            if (menuBtnCredits != null) menuBtnCredits.clicked += OpenCreditsOverlay;
            if (creditsBackBtn != null) creditsBackBtn.clicked += CloseCreditsOverlay;
            if (creditsPauseBtn != null) creditsPauseBtn.clicked += ToggleCreditsPause;
            if (creditsSpeedBtn != null) creditsSpeedBtn.clicked += ToggleCreditsSpeed;
            if (menuBtnQuit != null) menuBtnQuit.clicked += OnQuitClicked;
            if (menuBtnQuickLang != null) menuBtnQuickLang.clicked += ToggleQuickLanguage;

            // Enlazar Modal de Ajustes (Settings)
            if (settingsClose != null) settingsClose.clicked += HideSettingsModal;
            if (settingsCloseBottom != null) settingsCloseBottom.clicked += HideSettingsModal;
            if (settingsLangEs != null) settingsLangEs.clicked += () => SetLanguage(GameLanguage.Spanish);
            if (settingsLangEn != null) settingsLangEn.clicked += () => SetLanguage(GameLanguage.English);

            if (firstLangEnBtn != null) firstLangEnBtn.clicked += () => SelectFirstLaunchLanguage(GameLanguage.English);
            if (firstLangEsBtn != null) firstLangEsBtn.clicked += () => SelectFirstLaunchLanguage(GameLanguage.Spanish);
            if (firstLangConfirmBtn != null) firstLangConfirmBtn.clicked += ConfirmFirstLaunchLanguage;

            AudioManager audioMgr = AudioManager.EnsureInstance();
            root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0)
                    return;

                VisualElement target = evt.target as VisualElement;
                Button btn = target as Button ?? target?.GetFirstAncestorOfType<Button>();
                if (btn != null && btn.enabledInHierarchy)
                    AudioManager.PlayUiClick();
            }, TrickleDown.TrickleDown);

            if (firstLangSliderUiScale != null)
            {
                float uiScale = LoadUiScalePreference();
                firstLangSliderUiScale.value = uiScale;
                if (firstLangValUiScale != null)
                    firstLangValUiScale.text = $"{Mathf.RoundToInt(uiScale * 100f)}%";
                firstLangSliderUiScale.RegisterValueChangedCallback(evt => ApplyUiScale(evt.newValue, true));
            }

            if (settingsSliderUiScale != null)
            {
                float uiScale = LoadUiScalePreference();
                settingsSliderUiScale.value = uiScale;
                if (settingsValUiScale != null)
                    settingsValUiScale.text = $"{Mathf.RoundToInt(uiScale * 100f)}%";
                settingsSliderUiScale.RegisterValueChangedCallback(evt => ApplyUiScale(evt.newValue, true));
            }

            if (settingsSliderMaster != null)
            {
                float masterVal = PlayerPrefs.GetFloat(AudioManager.MasterPrefKey, 0.8f);
                settingsSliderMaster.value = masterVal;
                if (settingsValMaster != null) settingsValMaster.text = $"{Mathf.RoundToInt(masterVal * 100f)}%";
                audioMgr.SetMasterVolume(masterVal);
                settingsSliderMaster.RegisterValueChangedCallback(evt =>
                {
                    AudioManager.EnsureInstance().SetMasterVolume(evt.newValue);
                    if (settingsValMaster != null) settingsValMaster.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                });
            }

            if (settingsSliderMusic != null)
            {
                float musicVal = PlayerPrefs.GetFloat(AudioManager.MusicPrefKey, 0.7f);
                settingsSliderMusic.value = musicVal;
                if (settingsValMusic != null) settingsValMusic.text = $"{Mathf.RoundToInt(musicVal * 100f)}%";
                audioMgr.SetMusicVolume(musicVal);
                settingsSliderMusic.RegisterValueChangedCallback(evt =>
                {
                    AudioManager.EnsureInstance().SetMusicVolume(evt.newValue);
                    if (settingsValMusic != null) settingsValMusic.text = $"{Mathf.RoundToInt(evt.newValue * 100f)}%";
                });
            }

            if (settingsSliderSfx != null)
            {
                float sfxVal = PlayerPrefs.GetFloat(AudioManager.SfxPrefKey, 0.9f);
                settingsSliderSfx.value = sfxVal;
                if (settingsValSfx != null) settingsValSfx.text = $"{Mathf.RoundToInt(sfxVal * 100f)}%";
                audioMgr.SetSfxVolume(sfxVal);
                settingsSliderSfx.RegisterValueChangedCallback(evt =>
                {
                    AudioManager.EnsureInstance().SetSfxVolume(evt.newValue);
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

        #endregion
    }
}