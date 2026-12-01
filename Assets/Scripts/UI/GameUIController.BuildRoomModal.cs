using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Campos principales del modal de construcción
        private VisualElement buildModal;
        private Label buildTitle;
        private Label buildSubtitle;
        private Button buildClose;

        private bool isBuildModeActive = false;
        private int pendingBuildSlot = -1;

        // Controles de cabecera
        private Label buildBaySubtitle;
        private VisualElement buildMaterialsPill;
        private VisualElement buildMaterialsIcon;
        private Label buildMaterialsBalance;

        // Filtros y Tarjetas
        private VisualElement buildCategoriesBar;
        private ScrollView buildCardsScroll;
        private readonly List<Button> categoryChips = new List<Button>();
        private readonly List<RoomCardElement> roomCards = new List<RoomCardElement>();
        private RoomCategory currentCategory = RoomCategory.All;
        private RoomCardElement selectedCard;

        // Ficha de detalle (Columna derecha)
        private VisualElement buildRightCol;
        private VisualElement buildPreviewFrame;
        private Image buildPreviewImage;
        private Label buildPreviewBadge;
        private Label buildDetailName;
        private Label buildDetailDesc;
        private Label buildLblProvides;
        private VisualElement buildStatsList;
        private VisualElement buildSectionBestWith;
        private Label buildLblBestWith;
        private VisualElement buildBestWithList;
        private Label buildLblCost;
        private Label buildCostMatLbl;
        private Label buildCostMatVal;
        private Label buildCostRemLbl;
        private Label buildCostRemVal;
        private VisualElement buildMatMiniIcon;
        private Label buildBlockReason;
        private Button buildConfirmButton;

        public void InitializeBuildRoomModal()
        {
            if (root == null)
                return;

            buildModal = root.Q<VisualElement>("build-modal");
            buildTitle = root.Q<Label>("build-title");
            buildBaySubtitle = root.Q<Label>("build-bay-subtitle");
            buildClose = root.Q<Button>("build-close");

            buildMaterialsPill = root.Q<VisualElement>("build-materials-pill");
            buildMaterialsIcon = root.Q<VisualElement>("build-materials-icon");
            buildMaterialsBalance = root.Q<Label>("build-materials-balance");

            if (buildMaterialsIcon != null && GameIconGenerator.MaterialIcon != null)
                buildMaterialsIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.MaterialIcon);

            buildCategoriesBar = root.Q<VisualElement>("build-categories-bar");
            buildCardsScroll = root.Q<ScrollView>("build-cards-scroll");

            buildRightCol = root.Q<VisualElement>("build-right-col");
            buildPreviewFrame = root.Q<VisualElement>("build-preview-frame");
            buildPreviewImage = root.Q<Image>("build-preview-image");
            buildPreviewBadge = root.Q<Label>("build-preview-badge");

            buildDetailName = root.Q<Label>("build-detail-name");
            buildDetailDesc = root.Q<Label>("build-detail-desc");

            buildLblProvides = root.Q<Label>("build-lbl-provides");
            buildStatsList = root.Q<VisualElement>("build-stats-list");

            buildSectionBestWith = root.Q<VisualElement>("build-section-best-with");
            buildLblBestWith = root.Q<Label>("build-lbl-best-with");
            buildBestWithList = root.Q<VisualElement>("build-best-with-list");

            buildLblCost = root.Q<Label>("build-lbl-cost");
            buildCostMatLbl = root.Q<Label>("build-cost-mat-lbl");
            buildCostMatVal = root.Q<Label>("build-cost-mat-val");
            buildCostRemLbl = root.Q<Label>("build-cost-rem-lbl");
            buildCostRemVal = root.Q<Label>("build-cost-rem-val");
            buildMatMiniIcon = root.Q<VisualElement>("build-mat-mini-icon");
            buildBlockReason = root.Q<Label>("build-block-reason");
            buildConfirmButton = root.Q<Button>("build-confirm-button");

            if (buildMatMiniIcon != null && GameIconGenerator.MaterialIcon != null)
                buildMatMiniIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.MaterialIcon);

            // Elementos de compatibilidad
            buildSubtitle = root.Q<Label>("build-subtitle");
            buildRowsContainer = root.Q<VisualElement>("build-rows");

            // Registro de callbacks
            if (buildConfirmButton != null)
                buildConfirmButton.clicked += TryBuildSelected;

            SetupCategoryChips();
            SetupRoomCards();

            if (buildModal != null)
            {
                buildModal.focusable = true;
                buildModal.RegisterCallback<KeyDownEvent>(OnBuildModalKeyDown, TrickleDown.TrickleDown);
            }
        }

        public void OpenBuild(int slotIndex)
        {
            if (controller == null || controller.State == null || controller.State.IsGameOver)
                return;

            // Bloquear apertura del modal de construcción en modo navegación exterior
            if (cameraElevation > 0.15f || targetElevation > 0.5f)
                return;

            // Limpiar highlight previo si existiera
            if (pendingBuildSlot >= 0 && roomSlots != null && pendingBuildSlot < roomSlots.Count)
                roomSlots[pendingBuildSlot]?.Root?.RemoveFromClassList("build-target-bay-pulse");

            pendingBuildSlot = slotIndex;

            // Resaltar suavemente la bahía seleccionada en el dirigible
            if (pendingBuildSlot >= 0 && roomSlots != null && pendingBuildSlot < roomSlots.Count)
                roomSlots[pendingBuildSlot]?.Root?.AddToClassList("build-target-bay-pulse");

            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();

            if (roomCards.Count == 0)
                SetupRoomCards();

            Show(buildModal);
            RefreshBuildModal();

            // Preseleccionar la primera sala construible o la primera visible
            PreselectDefaultRoom();

            if (buildModal != null)
                buildModal.Focus();

            UpdateTutorialStepUI();
        }

        public void HideBuild()
        {
            if (pendingBuildSlot >= 0 && roomSlots != null && pendingBuildSlot < roomSlots.Count)
                roomSlots[pendingBuildSlot]?.Root?.RemoveFromClassList("build-target-bay-pulse");

            Hide(buildModal);
            pendingBuildSlot = -1;

            // La tarjeta guía se ocultó mientras el modal estaba abierto; al cerrar
            // hay que reevaluar para que vuelva a mostrarse.
            UpdateTutorialStepUI();
        }

        public void RefreshBuildModal()
        {
            if (controller == null || controller.State == null || pendingBuildSlot < 0)
                return;

            GameState state = controller.State;

            if (buildTitle != null)
                buildTitle.text = Localization.T("ui.build.title");

            if (buildBaySubtitle != null)
                buildBaySubtitle.text = Localization.T("ui.build.bay_subtitle", pendingBuildSlot + 1);

            if (buildMaterialsBalance != null)
                buildMaterialsBalance.text = $"{state.Materials} / {state.MaxMaterials}";

            if (buildSubtitle != null)
                buildSubtitle.text = Localization.T("ui.build.subtitle", pendingBuildSlot + 1, state.Materials);

            // Refrescar estado y etiquetas de todas las tarjetas
            bool tutorialPick = IsTutorialFirstBuildStep();
            for (int i = 0; i < roomCards.Count; i++)
            {
                roomCards[i].SetTutorialRecommended(tutorialPick && IsTutorialPickRoom(roomCards[i].Definition));
                roomCards[i].RefreshState(state);
            }

            // Filtrar y actualizar tarjeta seleccionada
            FilterRoomCards();

            if (selectedCard != null)
                UpdateRoomDetailView(selectedCard);
        }

        public void RefreshBuildModalLocalization()
        {
            if (controller == null || controller.State == null)
                return;

            if (buildTitle != null)
                buildTitle.text = Localization.T("ui.build.title");

            if (buildBaySubtitle != null && pendingBuildSlot >= 0)
                buildBaySubtitle.text = Localization.T("ui.build.bay_subtitle", pendingBuildSlot + 1);

            if (buildMaterialsBalance != null)
                buildMaterialsBalance.text = $"{controller.State.Materials} / {controller.State.MaxMaterials}";

            if (buildLblProvides != null)
                buildLblProvides.text = Localization.T("ui.build.sec_provides");

            if (buildLblBestWith != null)
                buildLblBestWith.text = Localization.T("ui.build.sec_best_with");

            if (buildLblCost != null)
                buildLblCost.text = Localization.T("ui.build.sec_cost");

            if (buildCostMatLbl != null)
                buildCostMatLbl.text = Localization.T("ui.build.cost_materials", "");

            if (buildConfirmButton != null)
                buildConfirmButton.text = Localization.T("ui.build.button_confirm");

            for (int i = 0; i < categoryChips.Count; i++)
            {
                Button chip = categoryChips[i];
                RoomCategory cat = (RoomCategory)chip.userData;
                chip.text = Localization.T(RoomInfoProvider.GetCategoryKey(cat));
            }

            for (int i = 0; i < roomCards.Count; i++)
                roomCards[i].RefreshState(controller.State);

            if (selectedCard != null)
                UpdateRoomDetailView(selectedCard);
        }

        private void SetupCategoryChips()
        {
            if (buildCategoriesBar == null)
                return;

            buildCategoriesBar.Clear();
            categoryChips.Clear();

            RoomCategory[] categories = new[]
            {
                RoomCategory.All,
                RoomCategory.Living,
                RoomCategory.Production,
                RoomCategory.Mind,
                RoomCategory.Order,
                RoomCategory.Navigation
            };

            for (int i = 0; i < categories.Length; i++)
            {
                RoomCategory cat = categories[i];
                Button chip = new Button();
                chip.AddToClassList("build-category-chip");
                chip.text = Localization.T(RoomInfoProvider.GetCategoryKey(cat));
                chip.userData = cat;
                chip.focusable = true;

                if (cat == currentCategory)
                    chip.AddToClassList("active");

                chip.clicked += () => SetBuildCategory(cat);
                buildCategoriesBar.Add(chip);
                categoryChips.Add(chip);
            }
        }

        private void SetBuildCategory(RoomCategory category)
        {
            currentCategory = category;
            for (int i = 0; i < categoryChips.Count; i++)
            {
                Button chip = categoryChips[i];
                RoomCategory cat = (RoomCategory)chip.userData;
                chip.EnableInClassList("active", cat == currentCategory);
            }

            FilterRoomCards();
        }

        private bool IsTutorialFirstBuildStep()
        {
            return controller != null && controller.State != null
                && controller.State.IsTutorialActive
                && controller.State.CurrentTutorialStep == TutorialStepId.RoomsAndBreakdowns;
        }

        private static bool IsTutorialPickRoom(RoomDefinition definition)
        {
            return definition != null
                && (definition.type == RoomType.Gym || definition.type == RoomType.Recreation);
        }

        private void SetupRoomCards()
        {
            if (buildCardsScroll == null)
                return;

            buildCardsScroll.Clear();
            roomCards.Clear();

            List<RoomDefinition> availableRooms = (database != null && database.buildableRooms != null && database.buildableRooms.Count > 0)
                ? database.buildableRooms
                : null;

            if (availableRooms == null)
                return;

            GameConfig cfg = (controller != null && controller.State != null)
                ? controller.State.Config
                : (database != null ? database.config : null);

            for (int i = 0; i < availableRooms.Count; i++)
            {
                RoomDefinition def = availableRooms[i];
                if (def == null)
                    continue;

                RoomInfoModel info = RoomInfoProvider.GetRoomInfo(def.type, cfg, def);
                RoomCardElement card = new RoomCardElement(def, info);
                card.SetTutorialRecommended(IsTutorialFirstBuildStep() && IsTutorialPickRoom(def));
                card.Clicked += OnRoomCardClicked;
                card.DoubleClicked += OnRoomCardDoubleClicked;

                roomCards.Add(card);
                buildCardsScroll.Add(card);
            }
        }

        private void FilterRoomCards()
        {
            RoomCardElement firstVisible = null;
            bool selectedStillVisible = false;

            for (int i = 0; i < roomCards.Count; i++)
            {
                RoomCardElement card = roomCards[i];
                bool visible = (currentCategory == RoomCategory.All) || (card.Info.Category == currentCategory);
                card.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

                if (visible)
                {
                    if (firstVisible == null)
                        firstVisible = card;

                    if (card == selectedCard)
                        selectedStillVisible = true;
                }
            }

            if (!selectedStillVisible && firstVisible != null)
                SelectRoomCard(firstVisible);
        }

        private void PreselectDefaultRoom()
        {
            if (roomCards == null || roomCards.Count == 0)
                return;

            // En el paso de construcción del tutorial, preseleccionar una de las
            // salas recomendadas si el jugador puede pagarla.
            if (IsTutorialFirstBuildStep())
            {
                for (int i = 0; i < roomCards.Count; i++)
                {
                    RoomCardElement recommended = roomCards[i];
                    if (recommended.style.display != DisplayStyle.None
                        && IsTutorialPickRoom(recommended.Definition)
                        && !recommended.IsBlocked)
                    {
                        SelectRoomCard(recommended);
                        return;
                    }
                }
            }

            // Intentar seleccionar la primera sala construible que el jugador pueda pagar
            RoomCardElement candidate = null;
            for (int i = 0; i < roomCards.Count; i++)
            {
                RoomCardElement card = roomCards[i];
                if (card.style.display != DisplayStyle.None && !card.IsBlocked)
                {
                    candidate = card;
                    break;
                }
            }

            if (candidate == null)
            {
                // Fallback a la primera visible
                for (int i = 0; i < roomCards.Count; i++)
                {
                    if (roomCards[i].style.display != DisplayStyle.None)
                    {
                        candidate = roomCards[i];
                        break;
                    }
                }
            }

            if (candidate != null)
                SelectRoomCard(candidate);
        }

        private void OnRoomCardClicked(RoomCardElement card)
        {
            SelectRoomCard(card);
        }

        private void OnRoomCardDoubleClicked(RoomCardElement card)
        {
            SelectRoomCard(card);
            TryBuildSelected();
        }

        public void SelectRoomCard(RoomCardElement card)
        {
            if (card == null)
                return;

            selectedCard = card;

            for (int i = 0; i < roomCards.Count; i++)
                roomCards[i].SetSelected(roomCards[i] == card);

            UpdateRoomDetailView(card);
        }

        private void UpdateRoomDetailView(RoomCardElement card)
        {
            if (card == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            RoomDefinition def = card.Definition;
            RoomInfoModel info = card.Info;

            // Nombre y Categoría
            if (buildDetailName != null)
                buildDetailName.text = Localization.RoomName(def.type);

            if (buildDetailDesc != null)
                buildDetailDesc.text = Localization.RoomDescription(def.type);

            if (buildPreviewBadge != null)
                buildPreviewBadge.text = Localization.T(info.CategoryKey).ToUpperInvariant();

            // Preview del Sprite con transición de fade
            if (buildPreviewImage != null)
            {
                Sprite bgSprite = def.backgroundSprite != null ? def.backgroundSprite : GameIconGenerator.GetRoomBackground(def.type);
                buildPreviewImage.style.opacity = 0.25f;
                buildPreviewImage.schedule.Execute(() =>
                {
                    buildPreviewImage.image = bgSprite != null ? bgSprite.texture : null;
                    buildPreviewImage.style.opacity = 1f;
                }).StartingIn(40);
            }

            // Sección Qué aporta (Stats)
            if (buildStatsList != null)
            {
                buildStatsList.Clear();
                for (int i = 0; i < info.Stats.Count; i++)
                {
                    RoomStatLine stat = info.Stats[i];
                    VisualElement row = new VisualElement();
                    row.AddToClassList("build-stat-row");

                    Label lbl = new Label(Localization.T(stat.LabelKey));
                    lbl.AddToClassList("build-stat-label");
                    row.Add(lbl);

                    Label val = new Label(stat.ValueText);
                    val.AddToClassList("build-stat-val");
                    row.Add(val);

                    buildStatsList.Add(row);
                }
            }

            // Sección Mejor con (Rasgos/Atributos)
            if (buildSectionBestWith != null)
            {
                if (info.BestWithKeys.Count > 0)
                {
                    buildSectionBestWith.style.display = DisplayStyle.Flex;
                    if (buildBestWithList != null)
                    {
                        buildBestWithList.Clear();
                        for (int i = 0; i < info.BestWithKeys.Count; i++)
                        {
                            Label tag = new Label(Localization.T(info.BestWithKeys[i]));
                            tag.AddToClassList("build-best-with-tag");
                            buildBestWithList.Add(tag);
                        }
                    }
                }
                else
                {
                    buildSectionBestWith.style.display = DisplayStyle.None;
                }
            }

            // Sección de Coste y Balance
            int cost = def.buildCost;
            int currentMaterials = state.Materials;
            bool canAfford = currentMaterials >= cost;
            bool isAlreadyBuilt = def.unique && state.HasBuiltRoom(def.type);

            if (buildCostMatVal != null)
                buildCostMatVal.text = cost.ToString();

            if (buildCostRemVal != null && buildCostRemLbl != null)
            {
                if (canAfford)
                {
                    int remaining = currentMaterials - cost;
                    buildCostRemLbl.text = Localization.T("ui.build.cost_remaining", remaining);
                    buildCostRemVal.text = remaining.ToString();
                    buildCostRemVal.ClearClassList();
                    buildCostRemVal.AddToClassList("build-cost-row-val");
                    buildCostRemVal.AddToClassList("success");
                }
                else
                {
                    int missing = cost - currentMaterials;
                    buildCostRemLbl.text = Localization.T("ui.build.cost_missing", missing);
                    buildCostRemVal.text = missing.ToString();
                    buildCostRemVal.ClearClassList();
                    buildCostRemVal.AddToClassList("build-cost-row-val");
                    buildCostRemVal.AddToClassList("warning");
                }
            }

            // Estado del botón y razones de bloqueo
            if (buildConfirmButton != null)
            {
                bool canBuild = canAfford && !isAlreadyBuilt;
                buildConfirmButton.SetEnabled(canBuild);
                buildConfirmButton.text = Localization.T("ui.build.button_confirm");
            }

            if (buildBlockReason != null)
            {
                if (isAlreadyBuilt)
                {
                    buildBlockReason.style.display = DisplayStyle.Flex;
                    buildBlockReason.text = Localization.T("ui.build.reason_unique_built");
                }
                else if (!canAfford)
                {
                    buildBlockReason.style.display = DisplayStyle.Flex;
                    buildBlockReason.text = Localization.T("ui.build.reason_no_mats", cost);
                }
                else
                {
                    buildBlockReason.style.display = DisplayStyle.None;
                }
            }
        }

        public void TryBuildSelected()
        {
            if (selectedCard == null || selectedCard.Definition == null || pendingBuildSlot < 0)
                return;

            if (controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            RoomDefinition def = selectedCard.Definition;

            if (def.unique && state.HasBuiltRoom(def.type))
            {
                PlayBuildShakeAnimation();
                controller.AddLog(Localization.T("log.build_unique"));
                return;
            }

            if (state.Materials < def.buildCost)
            {
                PlayBuildShakeAnimation();
                controller.AddLog(Localization.T("log.build_no_material", def.buildCost, state.Materials));
                return;
            }

            TryBuild(def);
        }

        private void TryBuild(RoomDefinition definition)
        {
            if (pendingBuildSlot < 0 || definition == null)
                return;

            if (controller.BuildRoom(pendingBuildSlot, definition))
            {
                HideBuild();
            }
            else
            {
                RefreshBuildModal();
            }
        }

        private void PlayBuildShakeAnimation()
        {
            if (buildConfirmButton == null)
                return;

            buildConfirmButton.AddToClassList("btn-shake");
            buildConfirmButton.schedule.Execute(() =>
            {
                buildConfirmButton.RemoveFromClassList("btn-shake");
            }).StartingIn(160);
        }

        private void OnBuildModalKeyDown(KeyDownEvent evt)
        {
            if (!IsOpen(buildModal))
                return;

            if (evt.keyCode == KeyCode.Escape)
            {
                HideBuild();
                evt.StopPropagation();
                return;
            }

            if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
            {
                TryBuildSelected();
                evt.StopPropagation();
                return;
            }

            if (evt.keyCode == KeyCode.Tab)
            {
                CycleCategoryFilter(!evt.shiftKey);
                evt.StopPropagation();
                return;
            }

            if (evt.keyCode == KeyCode.LeftArrow || evt.keyCode == KeyCode.RightArrow ||
                evt.keyCode == KeyCode.UpArrow || evt.keyCode == KeyCode.DownArrow)
            {
                NavigateCardsWithKeyboard(evt.keyCode);
                evt.StopPropagation();
                return;
            }
        }

        private void CycleCategoryFilter(bool forward)
        {
            int total = categoryChips.Count;
            if (total == 0)
                return;

            int currentIndex = -1;
            for (int i = 0; i < total; i++)
            {
                if ((RoomCategory)categoryChips[i].userData == currentCategory)
                {
                    currentIndex = i;
                    break;
                }
            }

            int nextIndex = forward ? (currentIndex + 1) % total : (currentIndex - 1 + total) % total;
            SetBuildCategory((RoomCategory)categoryChips[nextIndex].userData);
        }

        private void NavigateCardsWithKeyboard(KeyCode code)
        {
            List<RoomCardElement> visibleCards = new List<RoomCardElement>();
            for (int i = 0; i < roomCards.Count; i++)
            {
                if (roomCards[i].style.display != DisplayStyle.None)
                    visibleCards.Add(roomCards[i]);
            }

            if (visibleCards.Count == 0)
                return;

            int index = visibleCards.IndexOf(selectedCard);
            if (index < 0)
            {
                SelectRoomCard(visibleCards[0]);
                visibleCards[0].Focus();
                return;
            }

            int cols = 2;
            int targetIndex = index;

            switch (code)
            {
                case KeyCode.LeftArrow:
                    targetIndex = Mathf.Max(0, index - 1);
                    break;
                case KeyCode.RightArrow:
                    targetIndex = Mathf.Min(visibleCards.Count - 1, index + 1);
                    break;
                case KeyCode.UpArrow:
                    targetIndex = Mathf.Max(0, index - cols);
                    break;
                case KeyCode.DownArrow:
                    targetIndex = Mathf.Min(visibleCards.Count - 1, index + cols);
                    break;
            }

            if (targetIndex != index)
            {
                SelectRoomCard(visibleCards[targetIndex]);
                visibleCards[targetIndex].Focus();
            }
        }
    }
}
