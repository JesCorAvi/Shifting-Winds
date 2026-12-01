using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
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
            foodChip = root.Q<VisualElement>("food-chip");
            materialChip = root.Q<VisualElement>("material-chip");
            peopleChip = root.Q<VisualElement>("people-chip");
            moraleChip = root.Q<VisualElement>("morale-chip");
            integrityChip = root.Q<VisualElement>("integrity-chip");
            threatChip = root.Q<VisualElement>("threat-chip");
            BindTopBarTooltips();
            foodValue = root.Q<Label>("food-value");
            materialValue = root.Q<Label>("material-value");
            peopleValue = root.Q<Label>("people-value");
            peopleUpgradeButton = root.Q<Button>("people-upgrade-btn");
            if (peopleUpgradeButton != null)
            {
                peopleUpgradeButton.focusable = false;
                peopleUpgradeButton.clicked += OpenBedsUpgradeConfirmation;
                peopleUpgradeButton.RegisterCallback<PointerEnterEvent>(evt =>
                {
                    evt.StopPropagation();
                    ShowBedsUpgradeTooltip(evt);
                });
                peopleUpgradeButton.RegisterCallback<PointerMoveEvent>(evt =>
                {
                    evt.StopPropagation();
                    MoveTooltip(evt);
                });
            }
            BindBedsUpgradeModal();
            moraleValue = root.Q<Label>("morale-value");
            integrityValue = root.Q<Label>("integrity-value");
            foodRateLabel = root.Q<Label>("food-rate");
            materialRateLabel = root.Q<Label>("material-rate");
            if (materialRateLabel != null)
                materialRateLabel.style.display = DisplayStyle.None;
            moraleRateLabel = root.Q<Label>("morale-rate");
            integrityRateLabel = root.Q<Label>("integrity-rate");
            locationLabel = root.Q<Label>("location-label");
            locationValue = root.Q<Label>("location-value");
            threatLabel = root.Q<Label>("threat-label");
            threatValue = root.Q<Label>("threat-value");
            logText = root.Q<Label>("log-text");
            helpText = root.Q<Label>("help-text");

            advanceButton = root.Q<Button>("advance-button");
            BindSpeedControls(root);
            restButton = root.Q<Button>("rest-button");
            unassignButton = root.Q<Button>("unassign-button");
            debugButton = root.Q<Button>("debug-button");
            carnetButton = root.Q<Button>("carnet-button");
            relationsButton = root.Q<Button>("relations-button");
            masteryButton = root.Q<Button>("mastery-button");
            mapButton = root.Q<Button>("map-button");
            helpButton = root.Q<Button>("help-button");

            // Inspector de Tripulante Flotante
            crewInspectorDrawer = root.Q<VisualElement>("crew-inspector-drawer");
            inspectorPortraitBox = root.Q<VisualElement>("inspector-portrait-box");
            inspectorPortrait = root.Q<Image>("inspector-portrait");
            inspectorInitials = root.Q<Label>("inspector-initials");
            inspectorName = root.Q<Label>("inspector-name");
            inspectorAssignment = root.Q<Label>("inspector-assignment");
            BindJobsUI(root);
            inspectorClose = root.Q<Button>("inspector-close");
            if (inspectorClose != null)
                inspectorClose.clicked += () => controller.SelectCrew(null);

            inspectorStatS = root.Q<Label>("inspector-stat-s");
            inspectorStatH = root.Q<Label>("inspector-stat-h");
            inspectorStatI = root.Q<Label>("inspector-stat-i");
            inspectorStatF = root.Q<Label>("inspector-stat-f");
            inspectorStatT = root.Q<Label>("inspector-stat-t");
            BindCrewStatTooltips(root);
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

            shipArtContainer = root.Q<VisualElement>("ship-art-container");
            shipHullLayer = root.Q<VisualElement>("ship-hull-layer");
            if (shipHullLayer != null)
            {
                shipHullLayer.pickingMode = PickingMode.Ignore;
                if (database != null && database.shipHullSprite != null)
                    shipHullLayer.style.backgroundImage = new StyleBackground(database.shipHullSprite);
            }
            ApplyShipArtTransform();

            shipSailsLayer = root.Q<VisualElement>("ship-sails-layer");
            shipSail3 = root.Q<VisualElement>("ship-sail-3");
            shipSail2 = root.Q<VisualElement>("ship-sail-2");
            shipSail1 = root.Q<VisualElement>("ship-sail-1");
            InitShipSails();

            propFlatMast = root.Q<VisualElement>("prop-mast");
            crewBehindSails = root.Q<VisualElement>("crew-behind-sails");
            if (crewBehindSails != null)
                crewBehindSails.pickingMode = PickingMode.Ignore;
            crewDeck = root.Q<VisualElement>("crew-deck");

            cloudShadowsContainer = root.Q<VisualElement>("cloud-shadows-container");
            oceanTile0 = root.Q<VisualElement>("ocean-tile-0");
            oceanTile1 = root.Q<VisualElement>("ocean-tile-1");
            midPrairieTile0 = root.Q<VisualElement>("mid-prairie-tile-0");
            midPrairieTile1 = root.Q<VisualElement>("mid-prairie-tile-1");
            mountain3Tile0 = root.Q<VisualElement>("mountain3-tile-0");
            mountain3Tile1 = root.Q<VisualElement>("mountain3-tile-1");
            mountain2Tile0 = root.Q<VisualElement>("mountain2-tile-0");
            mountain2Tile1 = root.Q<VisualElement>("mountain2-tile-1");
            mountain1Tile0 = root.Q<VisualElement>("mountain1-tile-0");
            mountain1Tile1 = root.Q<VisualElement>("mountain1-tile-1");
            mistTile0 = root.Q<VisualElement>("mist-tile-0");
            mistTile1 = root.Q<VisualElement>("mist-tile-1");



            shipGroundShadow = root.Q<VisualElement>("ship-ground-shadow");
            lowCloudsContainer = root.Q<VisualElement>("low-clouds-container");

            if (shipGroundShadow != null && database != null && database.CloudGroundShadow != null)
            {
                shipGroundShadow.style.backgroundImage = new StyleBackground(database.CloudGroundShadow);
            }
            cloudsContainer = root.Q<VisualElement>("clouds-container");
            foreWindContainer = root.Q<VisualElement>("fore-wind-container");
            if (cloudsContainer != null) cloudsContainer.pickingMode = PickingMode.Ignore;
            if (foreWindContainer != null) foreWindContainer.pickingMode = PickingMode.Ignore;
            if (cloudShadowsContainer != null) cloudShadowsContainer.pickingMode = PickingMode.Ignore;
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
                tooltipLowerRow = gameTooltip.Q<VisualElement>("tooltip-row-lower");
                tooltipLblLower = gameTooltip.Q<Label>("tooltip-lbl-lower");
                tooltipLower = gameTooltip.Q<Label>("tooltip-lower");
            }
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

            InitializeBuildRoomModal();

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
            carnetTraitsRow = root.Q<VisualElement>("carnet-traits-row");
            inspectorTraitsRow = root.Q<VisualElement>("inspector-traits-row");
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

            masteryModal = root.Q<VisualElement>("mastery-modal");
            masteryTitle = root.Q<Label>("mastery-title");
            masterySubtitle = root.Q<Label>("mastery-subtitle");
            masteryRows = root.Q<ScrollView>("mastery-rows");
            masteryClose = root.Q<Button>("mastery-close");
            masteryCloseBottom = root.Q<Button>("mastery-close-bottom");

            mapModal = root.Q<VisualElement>("map-modal");
            mapTitle = root.Q<Label>("map-title");
            mapSubtitle = root.Q<Label>("map-subtitle");
            mapStatus = root.Q<Label>("map-status");
            mapCanvas = root.Q<VisualElement>("map-canvas");
            if (mapCanvas != null)
            {
                mapCanvas.style.backgroundImage = new StyleBackground(ParchmentTextureUtility.GetOrCreateParchmentSprite());
            }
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
            lootPartySummary = root.Q<VisualElement>("loot-party-summary");
            lootSummaryTitle = root.Q<Label>("loot-summary-title");
            lootSummaryStats = root.Q<Label>("loot-summary-stats");
            lootSummaryTraits = root.Q<Label>("loot-summary-traits");

            helpModal = root.Q<VisualElement>("help-modal");
            helpTitle = root.Q<Label>("help-title");
            helpSubtitle = root.Q<Label>("help-subtitle");
            helpBody = root.Q<Label>("help-body");
            helpClose = root.Q<Button>("help-close");
            helpCloseBottom = root.Q<Button>("help-close-bottom");

            gameOverModal = root.Q<VisualElement>("game-over");
            gameOverEyebrow = root.Q<Label>("game-over-eyebrow");
            gameOverTitle = root.Q<Label>("game-over-title");
            gameOverReason = root.Q<Label>("game-over-reason");
            gameOverTurns = root.Q<Label>("game-over-turns");
            gameOverDaysLabel = root.Q<Label>("game-over-days-lbl");
            gameOverDaysValue = root.Q<Label>("game-over-days-val");
            gameOverScoreLabel = root.Q<Label>("game-over-score-lbl");
            gameOverSummaryTitle = root.Q<Label>("game-over-summary-title");
            gameOverScore = root.Q<Label>("game-over-score");
            gameOverRecord = root.Q<Label>("game-over-record");
            gameOverStatNodesLbl = root.Q<Label>("game-over-stat-nodes-lbl");
            gameOverStatNodesVal = root.Q<Label>("game-over-stat-nodes-val");
            gameOverStatEventsLbl = root.Q<Label>("game-over-stat-events-lbl");
            gameOverStatEventsVal = root.Q<Label>("game-over-stat-events-val");
            gameOverStatLootLbl = root.Q<Label>("game-over-stat-loot-lbl");
            gameOverStatLootVal = root.Q<Label>("game-over-stat-loot-val");
            gameOverStatRecruitedLbl = root.Q<Label>("game-over-stat-recruited-lbl");
            gameOverStatRecruitedVal = root.Q<Label>("game-over-stat-recruited-val");
            gameOverStatLostLbl = root.Q<Label>("game-over-stat-lost-lbl");
            gameOverStatLostVal = root.Q<Label>("game-over-stat-lost-val");
            gameOverStatPressureLbl = root.Q<Label>("game-over-stat-pressure-lbl");
            gameOverStatPressureVal = root.Q<Label>("game-over-stat-pressure-val");
            restartButton = root.Q<Button>("restart-button");
            gameOverMenuButton = root.Q<Button>("gameover-menu-button");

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
            celestialContainer = root.Q<VisualElement>("celestial-container");
            sunElement = root.Q<VisualElement>("sun");
            moonElement = root.Q<VisualElement>("moon");
            starfieldElement = root.Q<VisualElement>("starfield");
            godRaysElement = root.Q<VisualElement>("god-rays");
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
            charEditorLblSkinTone = root.Q<Label>("char-editor-lbl-skintone");
            charEditorSkinTones = root.Q<VisualElement>("char-editor-skintones");

            charEditorSecFace = root.Q<Label>("char-editor-sec-face");
            charEditorLblEyes = root.Q<Label>("char-editor-lbl-eyes");
            charEditorEyesPrev = root.Q<Button>("char-editor-eyes-prev");
            charEditorEyesNext = root.Q<Button>("char-editor-eyes-next");
            charEditorEyesLabel = root.Q<Label>("char-editor-eyes-label");
            charEditorLblEyebrows = root.Q<Label>("char-editor-lbl-eyebrows");
            charEditorEyebrowsPrev = root.Q<Button>("char-editor-eyebrows-prev");
            charEditorEyebrowsNext = root.Q<Button>("char-editor-eyebrows-next");
            charEditorEyebrowsLabel = root.Q<Label>("char-editor-eyebrows-label");

            charEditorSecHair = root.Q<Label>("char-editor-sec-hair");
            charEditorLblHairStyle = root.Q<Label>("char-editor-lbl-hairstyle");
            charEditorHairPrev = root.Q<Button>("char-editor-hair-prev");
            charEditorHairNext = root.Q<Button>("char-editor-hair-next");
            charEditorHairLabel = root.Q<Label>("char-editor-hair-label");
            charEditorLblHairColor = root.Q<Label>("char-editor-lbl-haircolor");
            charEditorHairColors = root.Q<VisualElement>("char-editor-haircolors");

            charEditorSecOutfit = root.Q<Label>("char-editor-sec-outfit");
            charEditorLblTop = root.Q<Label>("char-editor-lbl-top");
            charEditorTopPrev = root.Q<Button>("char-editor-top-prev");
            charEditorTopNext = root.Q<Button>("char-editor-top-next");
            charEditorTopLabel = root.Q<Label>("char-editor-top-label");
            charEditorLblCloth1 = root.Q<Label>("char-editor-lbl-cloth1");
            charEditorCloth1 = root.Q<VisualElement>("char-editor-cloth1");
            charEditorLblBottom = root.Q<Label>("char-editor-lbl-bottom");
            charEditorBottomPrev = root.Q<Button>("char-editor-bottom-prev");
            charEditorBottomNext = root.Q<Button>("char-editor-bottom-next");
            charEditorBottomLabel = root.Q<Label>("char-editor-bottom-label");
            charEditorLblCloth2 = root.Q<Label>("char-editor-lbl-cloth2");
            charEditorCloth2 = root.Q<VisualElement>("char-editor-cloth2");

            charEditorRandomAll = root.Q<Button>("char-editor-random-all");
            charEditorRandomName = root.Q<Button>("char-editor-random-name");
            charEditorReset = root.Q<Button>("char-editor-reset");
            charEditorFirstName = root.Q<TextField>("char-editor-firstname");
            charEditorSurname = root.Q<TextField>("char-editor-surname");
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
            embarkLblSkinTone = root.Q<Label>("embark-lbl-skintone");
            embarkSkinTones = root.Q<VisualElement>("embark-skintones");

            embarkSecFace = root.Q<Label>("embark-sec-face");
            embarkLblEyes = root.Q<Label>("embark-lbl-eyes");
            embarkEyesPrev = root.Q<Button>("embark-eyes-prev");
            embarkEyesLabel = root.Q<Label>("embark-eyes-label");
            embarkEyesNext = root.Q<Button>("embark-eyes-next");
            embarkLblEyebrows = root.Q<Label>("embark-lbl-eyebrows");
            embarkEyebrowsPrev = root.Q<Button>("embark-eyebrows-prev");
            embarkEyebrowsLabel = root.Q<Label>("embark-eyebrows-label");
            embarkEyebrowsNext = root.Q<Button>("embark-eyebrows-next");

            embarkSecHair = root.Q<Label>("embark-sec-hair");
            embarkLblHairStyle = root.Q<Label>("embark-lbl-hairstyle");
            embarkHairPrev = root.Q<Button>("embark-hair-prev");
            embarkHairLabel = root.Q<Label>("embark-hair-label");
            embarkHairNext = root.Q<Button>("embark-hair-next");
            embarkLblHairColor = root.Q<Label>("embark-lbl-haircolor");
            embarkHairColors = root.Q<VisualElement>("embark-haircolors");

            embarkSecOutfit = root.Q<Label>("embark-sec-outfit");
            embarkLblTop = root.Q<Label>("embark-lbl-top");
            embarkTopPrev = root.Q<Button>("embark-top-prev");
            embarkTopLabel = root.Q<Label>("embark-top-label");
            embarkTopNext = root.Q<Button>("embark-top-next");
            embarkLblCloth1 = root.Q<Label>("embark-lbl-cloth1");
            embarkCloth1 = root.Q<VisualElement>("embark-cloth1");
            embarkLblBottom = root.Q<Label>("embark-lbl-bottom");
            embarkBottomPrev = root.Q<Button>("embark-bottom-prev");
            embarkBottomLabel = root.Q<Label>("embark-bottom-label");
            embarkBottomNext = root.Q<Button>("embark-bottom-next");
            embarkLblCloth2 = root.Q<Label>("embark-lbl-cloth2");
            embarkCloth2 = root.Q<VisualElement>("embark-cloth2");

            embarkLaunchBtn = root.Q<Button>("embark-launch-btn");

            // Main Menu
            mainMenuOverlay = root.Q<VisualElement>("main-menu-overlay");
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
            menuBtnCredits = root.Q<Button>("menu-btn-credits");
            menuBtnCreditsText = root.Q<Label>("menu-btn-credits-text");
            menuBtnCreditsSub = root.Q<Label>("menu-btn-credits-sub");
            creditsOverlay = root.Q<VisualElement>("credits-overlay");
            creditsEyebrow = root.Q<Label>("credits-eyebrow");
            creditsTitle = root.Q<Label>("credits-title");
            creditsViewport = root.Q<VisualElement>("credits-viewport");
            creditsScrollTrack = root.Q<VisualElement>("credits-scroll-track");
            creditsPauseBtn = root.Q<Button>("credits-pause-btn");
            creditsSpeedBtn = root.Q<Button>("credits-speed-btn");
            creditsBackBtn = root.Q<Button>("credits-back-btn");
            menuBtnQuit = root.Q<Button>("menu-btn-quit");
            menuBtnQuitText = root.Q<Label>("menu-btn-quit-text");
            menuBtnQuitSub = root.Q<Label>("menu-btn-quit-sub");
            menuBtnQuickLang = root.Q<Button>("menu-btn-quick-lang");

            // Settings Modal
            settingsModal = root.Q<VisualElement>("settings-modal");
            settingsTitle = root.Q<Label>("settings-title");
            settingsClose = root.Q<Button>("settings-close");
            settingsCloseBottom = root.Q<Button>("settings-close-bottom");
            settingsLblLanguage = root.Q<Label>("settings-lbl-language");
            settingsLangEs = root.Q<Button>("settings-lang-es");
            settingsLangEn = root.Q<Button>("settings-lang-en");
            settingsLblUiScale = root.Q<Label>("settings-lbl-ui-scale");
            settingsSliderUiScale = root.Q<Slider>("settings-slider-ui-scale");
            settingsValUiScale = root.Q<Label>("settings-val-ui-scale");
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

            firstLangModal = root.Q<VisualElement>("first-lang-modal");
            firstLangEnBtn = root.Q<Button>("first-lang-en-btn");
            firstLangEsBtn = root.Q<Button>("first-lang-es-btn");
            firstLangSelectionNote = root.Q<Label>("first-lang-selection-note");
            firstLangConfirmBtn = root.Q<Button>("first-lang-confirm-btn");
            firstLangUiScaleLabel = root.Q<Label>("first-lang-ui-scale-label");
            firstLangSliderUiScale = root.Q<Slider>("first-lang-slider-ui-scale");
            firstLangValUiScale = root.Q<Label>("first-lang-val-ui-scale");
            firstLangUiScaleHint = root.Q<Label>("first-lang-ui-scale-hint");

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

            BindExpeditionCinematic(root);
        }
    }
}
