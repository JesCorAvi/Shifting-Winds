using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class Phase1UIController
    {
        #region Character Editor Fields

        // Modal de Aviso de Personalización Pendiente
        private VisualElement customPromptModal;
        private VisualElement customPromptAvatarBox;
        private Image customPromptAvatar;
        private Label customPromptTitle;
        private Label customPromptName;
        private Label customPromptSubtitle;
        private Button customPromptSkip;
        private Button customPromptEdit;
        private CrewMember currentPromptCrew;

        // Modal de Personalización de Personaje
        private VisualElement characterEditorModal;
        private Label charEditorTitle;
        private Button charEditorClose;
        private VisualElement charEditorPortraitBox;
        private Image charEditorPortrait;
        private Image charEditorToken;
        private Label charEditorPreviewName;
        private Label charEditorPreviewRole;
        private Label charEditorTokenHint;

        private Label charEditorSecIdentity;
        private Label charEditorLblFirstName;
        private TextField charEditorFirstName;
        private Label charEditorLblSurname;
        private TextField charEditorSurname;

        private Label charEditorSecBody;
        private Label charEditorLblBody;
        private Button charEditorBodyPrev;
        private Label charEditorBodyLabel;
        private Button charEditorBodyNext;
        private Label charEditorLblSkinTone;
        private VisualElement charEditorSkinTones;

        private Label charEditorSecHair;
        private Label charEditorLblHairStyle;
        private Button charEditorHairPrev;
        private Label charEditorHairLabel;
        private Button charEditorHairNext;
        private Label charEditorLblHairColor;
        private VisualElement charEditorHairColors;
        private Label charEditorLblFacialHair;
        private Button charEditorBeardPrev;
        private Label charEditorBeardLabel;
        private Button charEditorBeardNext;

        private Label charEditorSecFace;
        private Label charEditorLblFaceDetail;
        private Button charEditorDetailPrev;
        private Label charEditorDetailLabel;
        private Button charEditorDetailNext;

        private Label charEditorSecOutfit;
        private Label charEditorLblOutfit;
        private Button charEditorOutfitPrev;
        private Label charEditorOutfitLabel;
        private Button charEditorOutfitNext;
        private Label charEditorLblCloth1;
        private VisualElement charEditorCloth1;
        private Label charEditorLblCloth2;
        private VisualElement charEditorCloth2;

        private Button charEditorRandomAll;
        private Button charEditorRandomName;
        private Button charEditorReset;
        private Button charEditorCancel;
        private Button charEditorSave;

        private CrewMember editingCrew;
        private CrewAppearance workingAppearance;
        private bool isEditingFromPrompt;

        #endregion

        #region Character Editor Logic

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
            string targetId = currentId;
            int idx = list.FindIndex(o => o.id == targetId);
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

        private static string BuildTraits(CrewMember crew)
        {
            StringBuilder traits = new StringBuilder();
            for (int i = 0; i < crew.Traits.Count; i++)
            {
                if (crew.Traits[i] == null)
                    continue;
                if (traits.Length > 0)
                    traits.Append(" · ");
                traits.Append(Localization.TraitName(crew.Traits[i]));
            }

            return traits.ToString();
        }

        #endregion
    }
}
