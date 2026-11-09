import sys

with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add fields
fields_target = "private VisualElement groundElement;"
fields_to_add = """// Modal de Pregunta de Personalización (Kenshi)
        private VisualElement customPromptModal;
        private VisualElement customPromptAvatarBox;
        private Image customPromptAvatar;
        private Label customPromptTitle;
        private Label customPromptName;
        private Label customPromptSubtitle;
        private Button customPromptSkip;
        private Button customPromptEdit;
        private CrewMember currentPromptCrew;

        // Editor Completo de Personajes (Kenshi)
        private VisualElement characterEditorModal;
        private Label charEditorTitle;
        private Button charEditorClose;
        private VisualElement charEditorPortraitBox;
        private Image charEditorPortrait;
        private Image charEditorToken;
        private Label charEditorPreviewName;
        private Label charEditorPreviewRole;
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

        """ + fields_target

if "private VisualElement customPromptModal;" not in text:
    text = text.replace(fields_target, fields_to_add, 1)

# 2. Add ESC handling
esc_target = "else if (IsOpen(debugModal))\n                    HideDebug();"
esc_replacement = """else if (IsOpen(characterEditorModal))
                    CancelCharacterEditor();
                else if (IsOpen(customPromptModal))
                    SkipCustomPrompt();
                else if (IsOpen(debugModal))
                    HideDebug();"""
if "else if (IsOpen(characterEditorModal))" not in text:
    text = text.replace(esc_target, esc_replacement, 1)

# 3. Cache static elements in CacheStaticElements()
cache_target = "windShiftClose = root.Q<Button>(\"wind-shift-close\");"
cache_to_add = """windShiftClose = root.Q<Button>("wind-shift-close");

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
            carnetCustomizeButton = root.Q<Button>("carnet-customize");"""

if "customPromptModal = root.Q<VisualElement>(\"custom-prompt-modal\");" not in text:
    text = text.replace(cache_target, cache_to_add, 1)

# 4. Register callbacks in RegisterStaticCallbacks()
callbacks_target = "carnetUnassignButton.clicked += () => controller.UnassignSelectedCrew();"
callbacks_to_add = """carnetUnassignButton.clicked += () => controller.UnassignSelectedCrew();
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
            if (charEditorOutfitNext != null) charEditorOutfitNext.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, 1, GetOutfitOptions());"""

if "if (carnetCustomizeButton != null)" not in text:
    text = text.replace(callbacks_target, callbacks_to_add, 1)

# 5. Connect recruitment event in Initialize()
init_target = "TryShowOnboarding();"
init_replacement = """TryShowOnboarding();

            if (controller != null && controller.State != null)
            {
                controller.State.OnCrewRecruited += OnCrewRecruitedHandler;
                CheckPendingCustomization();
            }"""
if "OnCrewRecruitedHandler" not in text:
    text = text.replace(init_target, init_replacement, 1)

# 6. ApplyLocalization texts
loc_target = "if (carnetUnassignButton != null) carnetUnassignButton.text = Localization.T(\"ui.carnet.unassign\");"
loc_replacement = """if (carnetUnassignButton != null) carnetUnassignButton.text = Localization.T("ui.carnet.unassign");
            if (carnetCustomizeButton != null) carnetCustomizeButton.text = Localization.T("custom.prompt.edit");
            if (customPromptTitle != null) customPromptTitle.text = Localization.T("custom.prompt.title");
            if (customPromptSkip != null) customPromptSkip.text = Localization.T("custom.prompt.skip");
            if (customPromptEdit != null) customPromptEdit.text = Localization.T("custom.prompt.edit");
            if (charEditorTitle != null) charEditorTitle.text = Localization.T("custom.editor.title");
            if (charEditorSave != null) charEditorSave.text = Localization.T("custom.editor.save");
            if (charEditorCancel != null) charEditorCancel.text = Localization.T("custom.editor.cancel");
            if (charEditorRandomAll != null) charEditorRandomAll.text = Localization.T("custom.editor.random_all");
            if (charEditorRandomName != null) charEditorRandomName.text = Localization.T("custom.editor.random_name");
            if (charEditorReset != null) charEditorReset.text = Localization.T("custom.editor.reset");"""

if "if (carnetCustomizeButton != null) carnetCustomizeButton.text" not in text:
    text = text.replace(loc_target, loc_replacement, 1)

# 7. Update Carnet and Card Portraits to use crew.PortraitSprite
carnet_portrait_old = """bool hasPortrait = crew.Definition != null && crew.Definition.portrait != null;

            if (carnetPortraitBox != null)
                carnetPortraitBox.style.backgroundColor = crew.Definition != null ? crew.Definition.placeholderColor : Color.clear;

            if (carnetPortrait != null)
                carnetPortrait.sprite = hasPortrait ? crew.Definition.portrait : null;

            carnetInitials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;"""

carnet_portrait_new = """Sprite portraitSpr = crew.PortraitSprite;
            bool hasPortrait = portraitSpr != null;

            if (carnetPortraitBox != null)
                carnetPortraitBox.style.backgroundColor = hasPortrait ? Color.clear : (crew.Definition != null ? crew.Definition.placeholderColor : Color.clear);

            if (carnetPortrait != null)
                carnetPortrait.sprite = portraitSpr;

            carnetInitials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;"""

text = text.replace(carnet_portrait_old, carnet_portrait_new, 1)

card_portrait_old = """bool hasPortrait = crew.Definition != null && crew.Definition.portrait != null;
            PortraitBox.style.backgroundColor = crew.Definition != null ? crew.Definition.placeholderColor : Color.clear;
            Portrait.sprite = hasPortrait ? crew.Definition.portrait : null;
            Initials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;"""

card_portrait_new = """Sprite portraitSpr = crew.PortraitSprite;
            bool hasPortrait = portraitSpr != null;
            PortraitBox.style.backgroundColor = hasPortrait ? Color.clear : (crew.Definition != null ? crew.Definition.placeholderColor : Color.clear);
            Portrait.sprite = portraitSpr;
            Initials.style.display = hasPortrait ? DisplayStyle.None : DisplayStyle.Flex;"""

text = text.replace(card_portrait_old, card_portrait_new, 1)

token_portrait_old = """Sprite character = crew.Definition != null ? crew.Definition.characterSprite : null;
                if (character == null && crew.Definition != null)
                    character = Resources.Load<Sprite>($"Crew/{crew.Definition.name}");
                if (character == null && crew.Definition != null)
                    character = crew.Definition.portrait;"""

token_portrait_new = """Sprite character = crew.CharacterSprite;"""

text = text.replace(token_portrait_old, token_portrait_new, 1)

# 8. Add all customizer implementation methods before end of class
methods_code = """
        // =========================================================================
        // LÓGICA DEL EDITOR DE PERSONAJES (ESTILO KENSHI)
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
            int idx = list.FindIndex(o => o.id == currentId);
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
    }
}
"""

last_brace_index = text.rfind("    }\n}")
if last_brace_index == -1:
    last_brace_index = text.rfind("    }\r\n}")

if "CheckPendingCustomization" not in text and last_brace_index != -1:
    text = text[:last_brace_index] + methods_code + "\n"
    print("Methods appended successfully")

with open('Assets/Scripts/UI/Phase1UIController.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated Phase1UIController.cs successfully")
