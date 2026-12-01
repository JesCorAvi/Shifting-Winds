using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        #region Embarkation Fields & Data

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
        private Label embarkLblSkinTone;
        private VisualElement embarkSkinTones;

        private Label embarkSecFace;
        private Label embarkLblEyes;
        private Button embarkEyesPrev;
        private Label embarkEyesLabel;
        private Button embarkEyesNext;
        private Label embarkLblEyebrows;
        private Button embarkEyebrowsPrev;
        private Label embarkEyebrowsLabel;
        private Button embarkEyebrowsNext;

        private Label embarkSecHair;
        private Label embarkLblHairStyle;
        private Button embarkHairPrev;
        private Label embarkHairLabel;
        private Button embarkHairNext;
        private Label embarkLblHairColor;
        private VisualElement embarkHairColors;

        private Label embarkSecOutfit;
        private Label embarkLblTop;
        private Button embarkTopPrev;
        private Label embarkTopLabel;
        private Button embarkTopNext;
        private Label embarkLblCloth1;
        private VisualElement embarkCloth1;
        private Label embarkLblBottom;
        private Button embarkBottomPrev;
        private Label embarkBottomLabel;
        private Button embarkBottomNext;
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

        private readonly CrewColorPickerGroup embarkColorPickers = new CrewColorPickerGroup();
        private readonly List<TraitDefinition> embarkTraitButtonDefs = new List<TraitDefinition>();
        private readonly List<Button> embarkTraitButtons = new List<Button>();
        private bool embarkTraitChipsBuilt;
        private bool embarkPalettesBuilt;
        private GameLanguage embarkTraitChipsLanguage;
        private CrewColorPickerUI embarkSkinPicker;
        private CrewColorPickerUI embarkHairPicker;
        private CrewColorPickerUI embarkTopColorPicker;
        private CrewColorPickerUI embarkBottomColorPicker;

        private Texture2D liveEmbarkPortraitTex;
        private Sprite liveEmbarkPortraitSprite;
        private Texture2D liveEmbarkTokenTex;
        private Sprite liveEmbarkTokenSprite;
        private bool embarkPreviewScheduled;
        private float lastEmbarkPreviewRequestTime;
        private const float EmbarkPreviewMinInterval = 0.05f;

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

        #endregion

        #region Embarkation Expedition Setup

        public void OpenEmbarkationModal()
        {
            if (controller == null || controller.State == null)
                return;

            MemoryTrace.Mark("OpenEmbark start");
            GameState state = controller.State;
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            MemoryTrace.Mark("OpenEmbark after library");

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

                embarkAppearances[i].EnsureValidParts(lib);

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
            MemoryTrace.Mark("OpenEmbark before SwitchTab");
            SwitchEmbarkTab(0);
            MemoryTrace.Mark("OpenEmbark after SwitchTab");
            Show(embarkModal);
            MemoryTrace.Mark("OpenEmbark after Show");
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
            UpdateEmbarkTabHeaders();
            UpdateEmbarkPreview();
        }

        private void BuildEmbarkTraitChips()
        {
            if (embarkTraitsContainer == null)
                return;

            List<TraitDefinition> availableTraits = database != null && database.traits != null
                ? database.traits
                : new List<TraitDefinition>();

            List<TraitDefinition> currentTraits = embarkTraits[currentEmbarkIndex];
            if (currentTraits == null)
            {
                currentTraits = new List<TraitDefinition>();
                embarkTraits[currentEmbarkIndex] = currentTraits;
            }

            bool languageChanged = embarkTraitChipsLanguage != Localization.CurrentLanguage;
            bool needsBuild = !embarkTraitChipsBuilt
                              || languageChanged
                              || embarkTraitButtons.Count != availableTraits.Count
                              || embarkTraitsContainer.childCount != availableTraits.Count;

            if (needsBuild)
            {
                embarkTraitChipsLanguage = Localization.CurrentLanguage;
                embarkTraitChipsBuilt = true;
                embarkTraitsContainer.Clear();
                embarkTraitButtonDefs.Clear();
                embarkTraitButtons.Clear();

                for (int i = 0; i < availableTraits.Count; i++)
                {
                    TraitDefinition trait = availableTraits[i];
                    if (trait == null) continue;

                    Button chip = new Button();
                    chip.AddToClassList("embark-trait-chip");
                    chip.text = Localization.TraitName(trait);
                    chip.tooltip = string.Empty;
                    chip.RegisterCallback<PointerEnterEvent>(evt => ShowTraitTooltip(evt, trait));
                    chip.RegisterCallback<PointerMoveEvent>(evt => MoveTooltip(evt));
                    chip.RegisterCallback<PointerLeaveEvent>(_ => HideTooltip());
                    chip.clicked += () => ToggleEmbarkTrait(trait);
                    chip.EnableInClassList("selected", currentTraits.Contains(trait));
                    embarkTraitsContainer.Add(chip);
                    embarkTraitButtonDefs.Add(trait);
                    embarkTraitButtons.Add(chip);
                }
            }
            else
            {
                for (int i = 0; i < embarkTraitButtons.Count && i < embarkTraitButtonDefs.Count; i++)
                {
                    Button chip = embarkTraitButtons[i];
                    TraitDefinition trait = embarkTraitButtonDefs[i];
                    if (chip == null || trait == null) continue;

                    string label = Localization.TraitName(trait);
                    if (chip.text != label)
                        chip.text = label;
                    chip.EnableInClassList("selected", currentTraits.Contains(trait));
                }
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
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;

            SyncPartLabel(embarkEyesLabel, GetEyesOptions(), ref app.eyesIndex, ref app.eyesId);
            SyncPartLabel(embarkEyebrowsLabel, GetEyebrowsOptions(), ref app.eyebrowsIndex, ref app.eyebrowsId);
            SyncPartLabel(embarkHairLabel, GetHairOptions(), ref app.hairStyleIndex, ref app.hairStyleId);
            SyncPartLabel(embarkTopLabel, GetTopOptions(), ref app.topIndex, ref app.topId);
            SyncPartLabel(embarkBottomLabel, GetBottomOptions(), ref app.bottomIndex, ref app.bottomId);
        }

        private void StepEmbarkEyes(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            List<CustomizationPartOption> list = GetEyesOptions();
            if (app == null || list.Count == 0) return;
            app.eyesIndex = (app.eyesIndex + dir + list.Count) % list.Count;
            app.eyesId = list[app.eyesIndex].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
        }

        private void StepEmbarkEyebrows(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            List<CustomizationPartOption> list = GetEyebrowsOptions();
            if (app == null || list.Count == 0) return;
            app.eyebrowsIndex = (app.eyebrowsIndex + dir + list.Count) % list.Count;
            app.eyebrowsId = list[app.eyebrowsIndex].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
        }

        private void StepEmbarkHair(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            List<CustomizationPartOption> list = GetHairOptions();
            if (app == null || list.Count == 0) return;
            app.hairStyleIndex = (app.hairStyleIndex + dir + list.Count) % list.Count;
            app.hairStyleId = list[app.hairStyleIndex].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
        }

        private void StepEmbarkTop(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            List<CustomizationPartOption> list = GetTopOptions();
            if (app == null || list.Count == 0) return;
            app.topIndex = (app.topIndex + dir + list.Count) % list.Count;
            app.topId = list[app.topIndex].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
        }

        private void StepEmbarkBottom(int dir)
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            List<CustomizationPartOption> list = GetBottomOptions();
            if (app == null || list.Count == 0) return;
            app.bottomIndex = (app.bottomIndex + dir + list.Count) % list.Count;
            app.bottomId = list[app.bottomIndex].id;
            UpdateEmbarkControls();
            UpdateEmbarkPreview();
        }

        private void BuildEmbarkPalettes()
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;

            // Los pickers se construyen una sola vez. Antes se destruían y recreaban
            // cuatro árboles completos de UI Toolkit en cada cambio de pestaña; eso
            // dejaba memoria nativa retenida en WebGL aunque los elementos se quitaran.
            if (embarkPalettesBuilt && embarkSkinPicker != null)
            {
                SyncEmbarkPickerColors();
                return;
            }

            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            Color[] skinTones = lib != null && lib.skinTones != null && lib.skinTones.Length > 0 ? lib.skinTones : CrewAppearance.DefaultSkinTones;
            Color[] hairColors = lib != null && lib.hairColors != null && lib.hairColors.Length > 0 ? lib.hairColors : CrewAppearance.DefaultHairColors;
            Color[] clothColors = lib != null && lib.clothingColors != null && lib.clothingColors.Length > 0 ? lib.clothingColors : DefaultClothingPresets;

            embarkColorPickers.Clear();

            embarkSkinPicker = new CrewColorPickerUI(embarkSkinTones, skinTones, app.skinColor, col =>
            {
                CrewAppearance current = embarkAppearances[currentEmbarkIndex];
                if (current != null) current.skinColor = col;
                UpdateEmbarkPreview();
            }, embarkColorPickers);

            embarkHairPicker = new CrewColorPickerUI(embarkHairColors, hairColors, app.hairColor, col =>
            {
                CrewAppearance current = embarkAppearances[currentEmbarkIndex];
                if (current != null) current.hairColor = col;
                UpdateEmbarkPreview();
            }, embarkColorPickers);

            embarkTopColorPicker = new CrewColorPickerUI(embarkCloth1, clothColors, app.outfitPrimaryColor, col =>
            {
                CrewAppearance current = embarkAppearances[currentEmbarkIndex];
                if (current != null) current.outfitPrimaryColor = col;
                UpdateEmbarkPreview();
            }, embarkColorPickers);

            embarkBottomColorPicker = new CrewColorPickerUI(embarkCloth2, clothColors, app.outfitSecondaryColor, col =>
            {
                CrewAppearance current = embarkAppearances[currentEmbarkIndex];
                if (current != null) current.outfitSecondaryColor = col;
                UpdateEmbarkPreview();
            }, embarkColorPickers);

            embarkPalettesBuilt = true;
            SyncEmbarkPickerColors();
        }

        private void SyncEmbarkPickerColors()
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;
            embarkSkinPicker?.SetColor(app.skinColor);
            embarkHairPicker?.SetColor(app.hairColor);
            embarkTopColorPicker?.SetColor(app.outfitPrimaryColor);
            embarkBottomColorPicker?.SetColor(app.outfitSecondaryColor);
        }

        private void UpdateEmbarkPreview()
        {
            if (embarkPreviewPortrait == null)
            {
                UpdateEmbarkPreviewNow();
                return;
            }

            float now = Time.unscaledTime;
            if (now - lastEmbarkPreviewRequestTime >= EmbarkPreviewMinInterval)
            {
                lastEmbarkPreviewRequestTime = now;
                UpdateEmbarkPreviewNow();
                return;
            }

            if (embarkPreviewScheduled)
                return;

            embarkPreviewScheduled = true;
            embarkPreviewPortrait.schedule.Execute(() =>
            {
                embarkPreviewScheduled = false;
                lastEmbarkPreviewRequestTime = Time.unscaledTime;
                UpdateEmbarkPreviewNow();
            }).StartingIn(50);
        }

        private void UpdateEmbarkPreviewNow()
        {
            CrewAppearance app = embarkAppearances[currentEmbarkIndex];
            if (app == null) return;

            MemoryTrace.Mark("EmbarkPreview start");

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
                    embarkPreviewTraits.text = string.Join(" · ", names);
                }
            }

            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (embarkPreviewPortrait != null)
            {
                embarkPreviewPortrait.sprite = CharacterSpriteGenerator.RenderPortraitLive(
                    ref liveEmbarkPortraitTex, ref liveEmbarkPortraitSprite, app, lib);
                embarkPreviewPortrait.MarkDirtyRepaint();
            }

            if (embarkPreviewToken != null)
            {
                embarkPreviewToken.sprite = CharacterSpriteGenerator.RenderTokenLive(
                    ref liveEmbarkTokenTex, ref liveEmbarkTokenSprite, app, lib);
                embarkPreviewToken.MarkDirtyRepaint();
            }

            if (embarkTabImgs[currentEmbarkIndex] != null && embarkPreviewPortrait != null)
            {
                embarkTabImgs[currentEmbarkIndex].sprite = embarkPreviewPortrait.sprite;
                embarkTabImgs[currentEmbarkIndex].MarkDirtyRepaint();
            }
            MemoryTrace.Mark("EmbarkPreview end");
        }

        private void UpdateEmbarkTabHeaders()
        {
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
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
                    if (i == currentEmbarkIndex && embarkPreviewPortrait != null && embarkPreviewPortrait.sprite != null)
                        embarkTabImgs[i].sprite = embarkPreviewPortrait.sprite;
                    else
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
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (embarkAppearances[currentEmbarkIndex] == null)
                embarkAppearances[currentEmbarkIndex] = new CrewAppearance();

            embarkAppearances[currentEmbarkIndex].Randomize(lib);
            embarkAppearances[currentEmbarkIndex].EnsureValidParts(lib);

            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (embarkFirstName != null) embarkFirstName.value = names.firstName;
                if (embarkSurname != null) embarkSurname.value = names.surname;
                embarkFirstNames[currentEmbarkIndex] = names.firstName;
                embarkSurnames[currentEmbarkIndex] = names.surname;
            }

            // Elegir 1-2 rasgos aleatorios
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
            SyncEmbarkPickerColors();
            BuildEmbarkTraitChips();
            UpdateEmbarkPreview();
            UpdateEmbarkTabHeaders();
        }

        private void RandomizeEmbarkCurrentName()
        {
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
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

            embarkColorPickers.CollapseOthers(null);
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

            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();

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
            state.DayTimeNormalized = 0.25f; // Comienza al amanecer (06:00 AM) del Día 1
            controller.AddLog(Localization.T("log.embark_success", state.ShipName));

            // Guardar automáticamente la nueva expedición en la ranura activa
            SaveSystem.Save(state, SaveSystem.ActiveSlotIndex);

            Hide(embarkModal);
            Refresh();

            CheckTutorialOnEmbarkationFinished();
        }

        #endregion
    }
}
