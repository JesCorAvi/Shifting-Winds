using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private void ApplyLocalization()
        {
            lastEventModalEvent = null;
            if (foodLabel != null) foodLabel.text = string.Empty;
            if (materialLabel != null) materialLabel.text = string.Empty;
            if (peopleLabel != null) peopleLabel.text = string.Empty;
            if (moraleLabel != null) moraleLabel.text = string.Empty;
            if (integrityLabel != null) integrityLabel.text = string.Empty;
            if (foodChip != null) foodChip.tooltip = string.Empty;
            if (materialChip != null) materialChip.tooltip = string.Empty;
            if (peopleLabel != null && peopleLabel.parent != null) peopleLabel.parent.tooltip = string.Empty;
            if (moraleLabel != null && moraleLabel.parent != null) moraleLabel.parent.tooltip = string.Empty;
            if (integrityLabel != null && integrityLabel.parent != null) integrityLabel.parent.tooltip = string.Empty;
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
            if (masteryButton != null) masteryButton.text = Localization.T("ui.mastery");
            if (masteryTitle != null) masteryTitle.text = Localization.T("ui.mastery.title");
            if (masteryCloseBottom != null) masteryCloseBottom.text = Localization.T("ui.mastery.close");
            if (mapButton != null) mapButton.text = Localization.T("ui.map");
            if (helpButton != null) helpButton.text = Localization.T("ui.help.button");
            if (locationLabel != null)
            {
                locationLabel.text = string.Empty;
                if (locationLabel.parent != null) locationLabel.parent.tooltip = Localization.T("ui.location");
            }
            if (threatLabel != null)
            {
                threatLabel.text = string.Empty;
                if (threatLabel.parent != null) threatLabel.parent.tooltip = string.Empty;
            }

            RefreshBuildModalLocalization();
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
            if (charEditorLblSkinTone != null) charEditorLblSkinTone.text = Localization.T("custom.editor.skin_tone");
            if (charEditorSecFace != null) charEditorSecFace.text = Localization.T("custom.editor.face_section");
            if (charEditorLblEyes != null) charEditorLblEyes.text = Localization.T("custom.editor.eyes");
            if (charEditorLblEyebrows != null) charEditorLblEyebrows.text = Localization.T("custom.editor.eyebrows");
            if (charEditorSecHair != null) charEditorSecHair.text = Localization.T("custom.editor.hair_section");
            if (charEditorLblHairStyle != null) charEditorLblHairStyle.text = Localization.T("custom.editor.hair_style");
            if (charEditorLblHairColor != null) charEditorLblHairColor.text = Localization.T("custom.editor.hair_color");
            if (charEditorSecOutfit != null) charEditorSecOutfit.text = Localization.T("custom.editor.outfit_section");
            if (charEditorLblTop != null) charEditorLblTop.text = Localization.T("custom.editor.top_outfit");
            if (charEditorLblCloth1 != null) charEditorLblCloth1.text = Localization.T("custom.editor.cloth_primary");
            if (charEditorLblBottom != null) charEditorLblBottom.text = Localization.T("custom.editor.bottom_outfit");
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
            if (embarkLblSkinTone != null) embarkLblSkinTone.text = Localization.T("custom.editor.skin_tone");
            if (embarkSecFace != null) embarkSecFace.text = Localization.T("custom.editor.face_section");
            if (embarkLblEyes != null) embarkLblEyes.text = Localization.T("custom.editor.eyes");
            if (embarkLblEyebrows != null) embarkLblEyebrows.text = Localization.T("custom.editor.eyebrows");
            if (embarkSecHair != null) embarkSecHair.text = Localization.T("custom.editor.hair_section");
            if (embarkLblHairStyle != null) embarkLblHairStyle.text = Localization.T("custom.editor.hair_style");
            if (embarkLblHairColor != null) embarkLblHairColor.text = Localization.T("custom.editor.hair_color");
            if (embarkSecOutfit != null) embarkSecOutfit.text = Localization.T("custom.editor.outfit_section");
            if (embarkLblTop != null) embarkLblTop.text = Localization.T("custom.editor.top_outfit");
            if (embarkLblCloth1 != null) embarkLblCloth1.text = Localization.T("custom.editor.cloth_primary");
            if (embarkLblBottom != null) embarkLblBottom.text = Localization.T("custom.editor.bottom_outfit");
            if (embarkLblCloth2 != null) embarkLblCloth2.text = Localization.T("custom.editor.cloth_secondary");
            if (embarkLaunchBtn != null) embarkLaunchBtn.text = Localization.T("embark.launch");

            editorSkinPicker?.UpdateLocalization();
            editorHairPicker?.UpdateLocalization();
            editorTopColorPicker?.UpdateLocalization();
            editorBottomColorPicker?.UpdateLocalization();
            embarkSkinPicker?.UpdateLocalization();
            embarkHairPicker?.UpdateLocalization();
            embarkTopColorPicker?.UpdateLocalization();
            embarkBottomColorPicker?.UpdateLocalization();
            if (IsOpen(characterEditorModal)) UpdateEditorControls();
            if (IsOpen(embarkModal)) { UpdateEmbarkControls(); UpdateEmbarkTabHeaders(); }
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
            if (lootSummaryTitle != null) lootSummaryTitle.text = Localization.T("ui.loot.summary_title");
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

            if (gameOverEyebrow != null) gameOverEyebrow.text = Localization.T("ui.gameover.eyebrow");
            if (gameOverTitle != null) gameOverTitle.text = Localization.T("ui.gameover.title");
            if (gameOverDaysLabel != null) gameOverDaysLabel.text = Localization.T("ui.gameover.days_label");
            if (gameOverScoreLabel != null) gameOverScoreLabel.text = Localization.T("ui.gameover.score_label");
            if (gameOverSummaryTitle != null) gameOverSummaryTitle.text = Localization.T("ui.gameover.summary");
            if (gameOverStatNodesLbl != null) gameOverStatNodesLbl.text = Localization.T("ui.gameover.stat_nodes");
            if (gameOverStatEventsLbl != null) gameOverStatEventsLbl.text = Localization.T("ui.gameover.stat_events");
            if (gameOverStatLootLbl != null) gameOverStatLootLbl.text = Localization.T("ui.gameover.stat_loot");
            if (gameOverStatRecruitedLbl != null) gameOverStatRecruitedLbl.text = Localization.T("ui.gameover.stat_recruited");
            if (gameOverStatLostLbl != null) gameOverStatLostLbl.text = Localization.T("ui.gameover.stat_lost");
            if (gameOverStatPressureLbl != null) gameOverStatPressureLbl.text = Localization.T("ui.gameover.stat_pressure");
            if (windShiftEyebrow != null) windShiftEyebrow.text = Localization.T("ui.wind_shift.eyebrow");
            if (windShiftTitle != null) windShiftTitle.text = Localization.T("ui.wind_shift.title");
            if (windShiftClose != null) windShiftClose.text = Localization.T("ui.wind_shift.close");
            if (restartButton != null) restartButton.text = Localization.T("ui.gameover.restart");
            if (gameOverMenuButton != null) gameOverMenuButton.text = Localization.T("ui.gameover.main_menu");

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
            if (settingsLblUiScale != null) settingsLblUiScale.text = Localization.T("settings.ui_scale");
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

            UpdateTutorialLocalization();
            RefreshExpeditionCinematicLocalization();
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

        private void ToggleQuickLanguage()
        {
            SetLanguage(Localization.CurrentLanguage == GameLanguage.Spanish ? GameLanguage.English : GameLanguage.Spanish);
        }

        private void SetLanguage(GameLanguage lang)
        {
            Localization.SetLanguage(lang);
            SaveLanguagePreference(lang);
            ApplyLocalization();
        }
    }
}
