using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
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
        private Label charEditorLblSkinTone;
        private VisualElement charEditorSkinTones;

        private Label charEditorSecFace;
        private Label charEditorLblEyes;
        private Button charEditorEyesPrev;
        private Label charEditorEyesLabel;
        private Button charEditorEyesNext;
        private Label charEditorLblEyebrows;
        private Button charEditorEyebrowsPrev;
        private Label charEditorEyebrowsLabel;
        private Button charEditorEyebrowsNext;

        private Label charEditorSecHair;
        private Label charEditorLblHairStyle;
        private Button charEditorHairPrev;
        private Label charEditorHairLabel;
        private Button charEditorHairNext;
        private Label charEditorLblHairColor;
        private VisualElement charEditorHairColors;

        private Label charEditorSecOutfit;
        private Label charEditorLblTop;
        private Button charEditorTopPrev;
        private Label charEditorTopLabel;
        private Button charEditorTopNext;
        private Label charEditorLblCloth1;
        private VisualElement charEditorCloth1;
        private Label charEditorLblBottom;
        private Button charEditorBottomPrev;
        private Label charEditorBottomLabel;
        private Button charEditorBottomNext;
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

        private readonly CrewColorPickerGroup editorColorPickers = new CrewColorPickerGroup();
        private CrewColorPickerUI editorSkinPicker;
        private CrewColorPickerUI editorHairPicker;
        private CrewColorPickerUI editorTopColorPicker;
        private CrewColorPickerUI editorBottomColorPicker;

        private Texture2D liveEditorPortraitTex;
        private Sprite liveEditorPortraitSprite;
        private Texture2D liveEditorTokenTex;
        private Sprite liveEditorTokenSprite;

        private CharacterCustomizationLibrary fallbackDefaultLibrary;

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

            if (IsExpeditionCinematicActive || IsRopeAscentActive())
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

            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (crew.Appearance != null)
                workingAppearance = crew.Appearance.Clone();
            else
                workingAppearance = CrewAppearance.CreateRandom(lib);

            workingAppearance.EnsureValidParts(lib);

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
            editorColorPickers.CollapseOthers(null);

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
                CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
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
            editorColorPickers.CollapseOthers(null);
            Hide(characterEditorModal);
            editingCrew = null;

            if (isEditingFromPrompt)
                CheckPendingCustomization();
        }

        private void RandomizeAllInEditor()
        {
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (workingAppearance == null)
                workingAppearance = new CrewAppearance();

            workingAppearance.Randomize(lib);
            workingAppearance.EnsureValidParts(lib);

            if (lib != null)
            {
                var names = lib.GenerateRandomName();
                if (charEditorFirstName != null) charEditorFirstName.value = names.firstName;
                if (charEditorSurname != null) charEditorSurname.value = names.surname;
            }

            UpdateEditorControls();
            SyncEditorPickerColors();
            UpdateEditorPreview();
        }

        private void RandomizeNameInEditor()
        {
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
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
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (editingCrew != null)
            {
                if (editingCrew.Appearance != null)
                    workingAppearance = editingCrew.Appearance.Clone();
                else
                    workingAppearance = new CrewAppearance();

                workingAppearance.EnsureValidParts(lib);

                if (charEditorFirstName != null) charEditorFirstName.value = editingCrew.FirstName;
                if (charEditorSurname != null) charEditorSurname.value = editingCrew.Surname;
            }

            UpdateEditorControls();
            SyncEditorPickerColors();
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

            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            if (charEditorPortrait != null && workingAppearance != null)
            {
                charEditorPortrait.sprite = CharacterSpriteGenerator.RenderPortraitLive(
                    ref liveEditorPortraitTex, ref liveEditorPortraitSprite, workingAppearance, lib);
                charEditorPortrait.MarkDirtyRepaint();
            }

            if (charEditorToken != null && workingAppearance != null)
            {
                charEditorToken.sprite = CharacterSpriteGenerator.RenderTokenLive(
                    ref liveEditorTokenTex, ref liveEditorTokenSprite, workingAppearance, lib);
                charEditorToken.MarkDirtyRepaint();
            }

            if (charEditorPreviewRole != null && editingCrew != null)
            {
                charEditorPreviewRole.text = editingCrew.AssignmentLabel;
            }
        }

        private void UpdateEditorControls()
        {
            if (workingAppearance == null) return;

            SyncPartLabel(charEditorEyesLabel, GetEyesOptions(), ref workingAppearance.eyesIndex, ref workingAppearance.eyesId);
            SyncPartLabel(charEditorEyebrowsLabel, GetEyebrowsOptions(), ref workingAppearance.eyebrowsIndex, ref workingAppearance.eyebrowsId);
            SyncPartLabel(charEditorHairLabel, GetHairOptions(), ref workingAppearance.hairStyleIndex, ref workingAppearance.hairStyleId);
            SyncPartLabel(charEditorTopLabel, GetTopOptions(), ref workingAppearance.topIndex, ref workingAppearance.topId);
            SyncPartLabel(charEditorBottomLabel, GetBottomOptions(), ref workingAppearance.bottomIndex, ref workingAppearance.bottomId);
        }

        private static void SyncPartLabel(Label label, List<CustomizationPartOption> opts, ref int index, ref string id)
        {
            if (opts == null || opts.Count == 0)
            {
                if (label != null) label.text = "-";
                return;
            }

            string targetId = id;
            if (!string.IsNullOrEmpty(targetId))
            {
                int found = opts.FindIndex(o => o != null && o.id == targetId);
                if (found >= 0) index = found;
            }

            index = Mathf.Clamp(index, 0, opts.Count - 1);
            id = opts[index].id;
            if (label != null)
                label.text = Localization.T(opts[index].displayNameKey);
        }

        private void StepOptionIndex(ref int currentIndex, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0 || workingAppearance == null) return;
            currentIndex = (currentIndex + dir + list.Count) % list.Count;

            if (ReferenceEquals(list, GetEyesOptions()))
                workingAppearance.eyesId = list[currentIndex].id;
            else if (ReferenceEquals(list, GetEyebrowsOptions()))
                workingAppearance.eyebrowsId = list[currentIndex].id;
            else if (ReferenceEquals(list, GetHairOptions()))
                workingAppearance.hairStyleId = list[currentIndex].id;
            else if (ReferenceEquals(list, GetTopOptions()))
                workingAppearance.topId = list[currentIndex].id;
            else if (ReferenceEquals(list, GetBottomOptions()))
                workingAppearance.bottomId = list[currentIndex].id;

            UpdateEditorControls();
            UpdateEditorPreview();
        }

        private void BuildEditorPalettes()
        {
            if (workingAppearance == null) return;
            CharacterCustomizationLibrary lib = ResolveCustomizationLibrary();
            Color[] skinTones = lib != null && lib.skinTones != null && lib.skinTones.Length > 0 ? lib.skinTones : CrewAppearance.DefaultSkinTones;
            Color[] hairColors = lib != null && lib.hairColors != null && lib.hairColors.Length > 0 ? lib.hairColors : CrewAppearance.DefaultHairColors;
            Color[] clothColors = lib != null && lib.clothingColors != null && lib.clothingColors.Length > 0 ? lib.clothingColors : DefaultClothingPresets;

            editorColorPickers.Clear();

            editorSkinPicker = new CrewColorPickerUI(charEditorSkinTones, skinTones, workingAppearance.skinColor, col =>
            {
                workingAppearance.skinColor = col;
                UpdateEditorPreview();
            }, editorColorPickers);

            editorHairPicker = new CrewColorPickerUI(charEditorHairColors, hairColors, workingAppearance.hairColor, col =>
            {
                workingAppearance.hairColor = col;
                UpdateEditorPreview();
            }, editorColorPickers);

            editorTopColorPicker = new CrewColorPickerUI(charEditorCloth1, clothColors, workingAppearance.outfitPrimaryColor, col =>
            {
                workingAppearance.outfitPrimaryColor = col;
                UpdateEditorPreview();
            }, editorColorPickers);

            editorBottomColorPicker = new CrewColorPickerUI(charEditorCloth2, clothColors, workingAppearance.outfitSecondaryColor, col =>
            {
                workingAppearance.outfitSecondaryColor = col;
                UpdateEditorPreview();
            }, editorColorPickers);
        }

        private void SyncEditorPickerColors()
        {
            if (workingAppearance == null) return;
            editorSkinPicker?.SetColor(workingAppearance.skinColor);
            editorHairPicker?.SetColor(workingAppearance.hairColor);
            editorTopColorPicker?.SetColor(workingAppearance.outfitPrimaryColor);
            editorBottomColorPicker?.SetColor(workingAppearance.outfitSecondaryColor);
        }

        private void CleanupCharacterCustomizationVisuals()
        {
            editorColorPickers.Clear();
            embarkColorPickers.Clear();
            embarkPalettesBuilt = false;
            embarkSkinPicker = null;
            embarkHairPicker = null;
            embarkTopColorPicker = null;
            embarkBottomColorPicker = null;

            if (liveEditorPortraitSprite != null) Object.DestroyImmediate(liveEditorPortraitSprite);
            if (liveEditorPortraitTex != null) Object.DestroyImmediate(liveEditorPortraitTex);
            if (liveEditorTokenSprite != null) Object.DestroyImmediate(liveEditorTokenSprite);
            if (liveEditorTokenTex != null) Object.DestroyImmediate(liveEditorTokenTex);

            if (liveEmbarkPortraitSprite != null) Object.DestroyImmediate(liveEmbarkPortraitSprite);
            if (liveEmbarkPortraitTex != null) Object.DestroyImmediate(liveEmbarkPortraitTex);
            if (liveEmbarkTokenSprite != null) Object.DestroyImmediate(liveEmbarkTokenSprite);
            if (liveEmbarkTokenTex != null) Object.DestroyImmediate(liveEmbarkTokenTex);

            if (fallbackDefaultLibrary != null)
            {
                Object.DestroyImmediate(fallbackDefaultLibrary);
                fallbackDefaultLibrary = null;
            }
        }

        private CharacterCustomizationLibrary ResolveCustomizationLibrary()
        {
            if (database != null && database.characterLibrary != null)
                return database.characterLibrary;
            if (fallbackDefaultLibrary == null)
                fallbackDefaultLibrary = CharacterCustomizationLibrary.CreateDefault();
            return fallbackDefaultLibrary;
        }

        private static readonly Color[] DefaultClothingPresets = new Color[]
        {
            new Color(0.24f, 0.38f, 0.48f, 1f),
            new Color(0.55f, 0.28f, 0.22f, 1f),
            new Color(0.35f, 0.45f, 0.30f, 1f),
            new Color(0.70f, 0.55f, 0.35f, 1f),
            new Color(0.30f, 0.30f, 0.32f, 1f),
            new Color(0.58f, 0.48f, 0.62f, 1f),
            new Color(0.78f, 0.68f, 0.52f, 1f),
            new Color(0.20f, 0.20f, 0.22f, 1f)
        };

        private List<CustomizationPartOption> GetEyesOptions()
        {
            var lib = ResolveCustomizationLibrary();
            return lib != null && lib.eyes != null ? lib.eyes : new List<CustomizationPartOption>();
        }

        private List<CustomizationPartOption> GetEyebrowsOptions()
        {
            var lib = ResolveCustomizationLibrary();
            return lib != null && lib.eyebrows != null ? lib.eyebrows : new List<CustomizationPartOption>();
        }

        private List<CustomizationPartOption> GetHairOptions()
        {
            var lib = ResolveCustomizationLibrary();
            return lib != null && lib.hairStyles != null ? lib.hairStyles : new List<CustomizationPartOption>();
        }

        private List<CustomizationPartOption> GetTopOptions()
        {
            var lib = ResolveCustomizationLibrary();
            return lib != null && lib.topOutfits != null ? lib.topOutfits : new List<CustomizationPartOption>();
        }

        private List<CustomizationPartOption> GetBottomOptions()
        {
            var lib = ResolveCustomizationLibrary();
            return lib != null && lib.bottomOutfits != null ? lib.bottomOutfits : new List<CustomizationPartOption>();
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
