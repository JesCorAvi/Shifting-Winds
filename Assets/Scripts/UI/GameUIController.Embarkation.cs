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
