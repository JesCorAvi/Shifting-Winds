import re

with open("Assets/Scripts/UI/Phase1UIController.cs", "r", encoding="utf-8") as f:
    text = f.read()

# 1. Add fields
fields_target = "private bool isEditingFromPrompt;"
fields_to_add = """private bool isEditingFromPrompt;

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

text = text.replace(fields_target, fields_to_add, 1)

# 2. Update Initialize to check IsInitialEmbarkationPending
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

text = text.replace(init_target, init_replacement, 1)

# 3. Cache static elements
cache_target = """            if (carnetPortrait != null)
                carnetPortrait.scaleMode = ScaleMode.ScaleToFit;"""

cache_to_add = """            if (carnetPortrait != null)
                carnetPortrait.scaleMode = ScaleMode.ScaleToFit;

            shipNameLabel = root.Q<Label>("ship-name-label");

            // Elementos del Modal de Expedición Inicial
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
                embarkTabNames[i] = root.Q<Label>($"embark-tab-name-{i}");
                embarkTabTraits[i] = root.Q<Label>($"embark-tab-traits-{i}");
            }

            embarkPreviewPortrait = root.Q<Image>("embark-preview-portrait");
            embarkPreviewToken = root.Q<Image>("embark-preview-token");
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

text = text.replace(cache_target, cache_to_add, 1)

# 4. Register static callbacks
cb_target = "if (charEditorOutfitNext != null) charEditorOutfitNext.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, 1, GetOutfitOptions());"
cb_to_add = """if (charEditorOutfitNext != null) charEditorOutfitNext.clicked += () => StepOptionIndex(ref workingAppearance.outfitIndex, 1, GetOutfitOptions());

            // Callbacks del Modal de Expedición Inicial
            if (embarkShipRandom != null) embarkShipRandom.clicked += RandomizeShipName;
            if (embarkLaunchBtn != null) embarkLaunchBtn.clicked += LaunchEmbarkation;
            if (embarkRandomAll != null) embarkRandomAll.clicked += RandomizeEmbarkCurrentCharacter;
            if (embarkRandomName != null) embarkRandomName.clicked += RandomizeEmbarkCurrentName;

            if (embarkTabs[0] != null) embarkTabs[0].clicked += () => SwitchEmbarkTab(0);
            if (embarkTabs[1] != null) embarkTabs[1].clicked += () => SwitchEmbarkTab(1);
            if (embarkTabs[2] != null) embarkTabs[2].clicked += () => SwitchEmbarkTab(2);

            if (embarkFirstName != null) embarkFirstName.RegisterValueChangedCallback(evt => OnEmbarkNameInputChanged());
            if (embarkSurname != null) embarkSurname.RegisterValueChangedCallback(evt => OnEmbarkNameInputChanged());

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

text = text.replace(loc_target, loc_to_add, 1)

with open("Assets/Scripts/UI/Phase1UIController.cs", "w", encoding="utf-8") as f:
    f.write(text)

print("Part 1: Injected fields, cache, callbacks, and localization into Phase1UIController.cs")
