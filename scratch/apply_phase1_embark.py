# -*- coding: utf-8 -*-
with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add fields
target_fields = "private bool isEditingFromPrompt;"
new_fields = """private bool isEditingFromPrompt;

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

        // Estado de la Expedición Inicial
        private int currentEmbarkIndex = 0;
        private CrewAppearance[] embarkAppearances = new CrewAppearance[3];
        private string[] embarkFirstNames = new string[3];
        private string[] embarkSurnames = new string[3];
        private List<TraitDefinition>[] embarkTraits = new List<TraitDefinition>[3];

        private static readonly string[] RandomShipNames = new string[]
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
        };"""

if target_fields not in text:
    raise RuntimeError("target_fields not found!")
text = text.replace(target_fields, new_fields, 1)

# 2. Update Initialize()
init_target = """            if (controller != null && controller.State != null)
            {
                controller.State.OnCrewRecruited += OnCrewRecruitedHandler;
                CheckPendingCustomization();
            }"""

init_replacement = """            if (controller != null && controller.State != null)
            {
                controller.State.OnCrewRecruited += OnCrewRecruitedHandler;
                if (controller.State.IsInitialEmbarkationPending)
                {
                    OpenEmbarkationModal();
                }
                else
                {
                    CheckPendingCustomization();
                }
            }"""

if init_target not in text:
    raise RuntimeError("init_target not found!")
text = text.replace(init_target, init_replacement, 1)

# 3. Cache static elements
cache_target = """            if (carnetPortrait != null)
                carnetPortrait.scaleMode = ScaleMode.ScaleToFit;"""

cache_to_add = """            if (carnetPortrait != null)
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

            embarkLaunchBtn = root.Q<Button>("embark-launch-btn");"""

if cache_target not in text:
    raise RuntimeError("cache_target not found!")
text = text.replace(cache_target, cache_to_add, 1)

# 4. RegisterStaticCallbacks
cb_target = """            if (charEditorOutfitPrev != null) charEditorOutfitPrev.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, -1, GetOutfitOptions());
            if (charEditorOutfitNext != null) charEditorOutfitNext.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, 1, GetOutfitOptions());"""

cb_to_add = """            if (charEditorOutfitPrev != null) charEditorOutfitPrev.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, -1, GetOutfitOptions());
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

            if (embarkBodyPrev != null) embarkBodyPrev.clicked += () => StepEmbarkOption(ref embarkAppearances[currentEmbarkIndex].bodyTypeId, -1, GetBodyOptions());
            if (embarkBodyNext != null) embarkBodyNext.clicked += () => StepEmbarkOption(ref embarkAppearances[currentEmbarkIndex].bodyTypeId, 1, GetBodyOptions());

            if (embarkHairPrev != null) embarkHairPrev.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].hairStyleIndex, -1, GetHairOptions());
            if (embarkHairNext != null) embarkHairNext.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].hairStyleIndex, 1, GetHairOptions());

            if (embarkBeardPrev != null) embarkBeardPrev.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].facialHairIndex, -1, GetBeardOptions());
            if (embarkBeardNext != null) embarkBeardNext.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].facialHairIndex, 1, GetBeardOptions());

            if (embarkDetailPrev != null) embarkDetailPrev.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].faceDetailIndex, -1, GetDetailOptions());
            if (embarkDetailNext != null) embarkDetailNext.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].faceDetailIndex, 1, GetDetailOptions());

            if (embarkOutfitPrev != null) embarkOutfitPrev.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].outfitIndex, -1, GetOutfitOptions());
            if (embarkOutfitNext != null) embarkOutfitNext.clicked += () => StepEmbarkIndex(ref embarkAppearances[currentEmbarkIndex].outfitIndex, 1, GetOutfitOptions());"""

if cb_target not in text:
    raise RuntimeError("cb_target not found!")
text = text.replace(cb_target, cb_to_add, 1)

# 5. ApplyLocalization
loc_target = "if (charEditorLblCloth2 != null) charEditorLblCloth2.text = Localization.T(\"custom.editor.cloth_secondary\");"
loc_to_add = """if (charEditorLblCloth2 != null) charEditorLblCloth2.text = Localization.T("custom.editor.cloth_secondary");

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
            if (embarkLaunchBtn != null) embarkLaunchBtn.text = Localization.T("embark.launch");"""

if loc_target not in text:
    raise RuntimeError("loc_target not found!")
text = text.replace(loc_target, loc_to_add, 1)

# 6. Add Embarkation Methods Region before closing of Phase1UIController class
# Find the last closing brace pair
last_brace = text.rfind("    }\n}")
if last_brace < 0:
    last_brace = text.rfind("    }\r\n}")
if last_brace < 0:
    raise RuntimeError("last_brace not found!")

methods_region = """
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

                embarkFirstNames[i] = c.FirstName;
                embarkSurnames[i] = c.Surname;
                embarkTraits[i] = new List<TraitDefinition>(c.Traits);
            }

            currentEmbarkIndex = 0;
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
                chip.text = Localization.TraitName(trait.trait);
                chip.tooltip = Localization.TraitDesc(trait.trait);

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

        private void StepEmbarkOption(ref string currentId, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            int idx = list.FindIndex(o => o.id == currentId);
            if (idx < 0) idx = 0;
            idx = (idx + dir + list.Count) % list.Count;
            currentId = list[idx].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void StepEmbarkIndex(ref int currentIndex, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            currentIndex = (currentIndex + dir + list.Count) % list.Count;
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
                        if (t != null) names.Add(Localization.TraitName(t.trait));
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
                            if (t != null) names.Add(Localization.TraitName(t.trait));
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
            string newName = RandomShipNames[Random.Range(0, RandomShipNames.Length)];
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
                int count = Random.Range(1, 3);
                for (int i = 0; i < count && pool.Count > 0; i++)
                {
                    int idx = Random.Range(0, pool.Count);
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

                crew.CustomFirstName = string.IsNullOrWhiteSpace(fn) ? $"{Localization.T("embark.tab_prefix")} {i + 1}" : fn.Trim();
                crew.CustomSurname = sn != null ? sn.Trim() : "";

                if (crew.Appearance == null)
                    crew.Appearance = new CrewAppearance();

                crew.Appearance.CopyFrom(embarkAppearances[i]);
                crew.CustomTraits = new List<TraitDefinition>(embarkTraits[i]);
                crew.InvalidateSpriteCache(lib);
            }

            state.IsInitialEmbarkationPending = false;
            state.AddLog(Localization.T("log.embark_success", state.ShipName));

            Hide(embarkModal);
            Refresh();
        }

        #endregion
"""

text = text[:last_brace] + methods_region + text[last_brace:]

with open('Assets/Scripts/UI/Phase1UIController.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Phase1UIController.cs successfully updated with Embarkation system!")
