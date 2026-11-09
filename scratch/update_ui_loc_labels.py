with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add fields
fields_target = "private Label charEditorPreviewRole;"
fields_to_add = """private Label charEditorPreviewRole;
        private Label charEditorTokenHint;
        private Label charEditorSecIdentity;
        private Label charEditorLblFirstName;
        private Label charEditorLblSurname;
        private Label charEditorSecBody;
        private Label charEditorLblBody;
        private Label charEditorLblSkinTone;
        private Label charEditorSecHair;
        private Label charEditorLblHairStyle;
        private Label charEditorLblHairColor;
        private Label charEditorLblFacialHair;
        private Label charEditorSecFace;
        private Label charEditorLblFaceDetail;
        private Label charEditorSecOutfit;
        private Label charEditorLblOutfit;
        private Label charEditorLblCloth1;
        private Label charEditorLblCloth2;"""

if "private Label charEditorTokenHint;" not in text:
    text = text.replace(fields_target, fields_to_add, 1)

# 2. Cache in CacheStaticElements()
cache_target = "charEditorPreviewRole = root.Q<Label>(\"char-editor-preview-role\");"
cache_to_add = """charEditorPreviewRole = root.Q<Label>("char-editor-preview-role");
            charEditorTokenHint = root.Q<Label>("char-editor-token-hint");
            charEditorSecIdentity = root.Q<Label>("char-editor-sec-identity");
            charEditorLblFirstName = root.Q<Label>("char-editor-lbl-firstname");
            charEditorLblSurname = root.Q<Label>("char-editor-lbl-surname");
            charEditorSecBody = root.Q<Label>("char-editor-sec-body");
            charEditorLblBody = root.Q<Label>("char-editor-lbl-body");
            charEditorLblSkinTone = root.Q<Label>("char-editor-lbl-skintone");
            charEditorSecHair = root.Q<Label>("char-editor-sec-hair");
            charEditorLblHairStyle = root.Q<Label>("char-editor-lbl-hairstyle");
            charEditorLblHairColor = root.Q<Label>("char-editor-lbl-haircolor");
            charEditorLblFacialHair = root.Q<Label>("char-editor-lbl-facialhair");
            charEditorSecFace = root.Q<Label>("char-editor-sec-face");
            charEditorLblFaceDetail = root.Q<Label>("char-editor-lbl-facedetail");
            charEditorSecOutfit = root.Q<Label>("char-editor-sec-outfit");
            charEditorLblOutfit = root.Q<Label>("char-editor-lbl-outfit");
            charEditorLblCloth1 = root.Q<Label>("char-editor-lbl-cloth1");
            charEditorLblCloth2 = root.Q<Label>("char-editor-lbl-cloth2");"""

if "charEditorTokenHint = root.Q<Label>(\"char-editor-token-hint\");" not in text:
    text = text.replace(cache_target, cache_to_add, 1)

# 3. ApplyLocalization
apply_target = "if (charEditorReset != null) charEditorReset.text = Localization.T(\"custom.editor.reset\");"
apply_to_add = """if (charEditorReset != null) charEditorReset.text = Localization.T("custom.editor.reset");
            if (charEditorTokenHint != null) charEditorTokenHint.text = Localization.T("custom.editor.token_hint");
            if (charEditorSecIdentity != null) charEditorSecIdentity.text = Localization.T("custom.editor.identity");
            if (charEditorLblFirstName != null) charEditorLblFirstName.text = Localization.T("custom.editor.firstname");
            if (charEditorLblSurname != null) charEditorLblSurname.text = Localization.T("custom.editor.surname");
            if (charEditorSecBody != null) charEditorSecBody.text = Localization.T("custom.editor.body_section");
            if (charEditorLblBody != null) charEditorLblBody.text = Localization.T("custom.editor.body_type");
            if (charEditorLblSkinTone != null) charEditorLblSkinTone.text = Localization.T("custom.editor.skin_tone");
            if (charEditorSecHair != null) charEditorSecHair.text = Localization.T("custom.editor.hair_section");
            if (charEditorLblHairStyle != null) charEditorLblHairStyle.text = Localization.T("custom.editor.hair_style");
            if (charEditorLblHairColor != null) charEditorLblHairColor.text = Localization.T("custom.editor.hair_color");
            if (charEditorLblFacialHair != null) charEditorLblFacialHair.text = Localization.T("custom.editor.facial_hair");
            if (charEditorSecFace != null) charEditorSecFace.text = Localization.T("custom.editor.face_section");
            if (charEditorLblFaceDetail != null) charEditorLblFaceDetail.text = Localization.T("custom.editor.face_detail");
            if (charEditorSecOutfit != null) charEditorSecOutfit.text = Localization.T("custom.editor.outfit_section");
            if (charEditorLblOutfit != null) charEditorLblOutfit.text = Localization.T("custom.editor.outfit");
            if (charEditorLblCloth1 != null) charEditorLblCloth1.text = Localization.T("custom.editor.cloth_primary");
            if (charEditorLblCloth2 != null) charEditorLblCloth2.text = Localization.T("custom.editor.cloth_secondary");"""

if "if (charEditorTokenHint != null)" not in text:
    text = text.replace(apply_target, apply_to_add, 1)

# 4. OnLanguageChanged
lang_target = "if (IsOpen(mapModal))\n                RefreshMap();\n            Refresh();"
lang_replacement = """if (IsOpen(mapModal))
                RefreshMap();
            if (IsOpen(characterEditorModal))
                UpdateEditorControls();
            Refresh();"""

if "UpdateEditorControls();" not in text:
    text = text.replace(lang_target, lang_replacement, 1)

with open('Assets/Scripts/UI/Phase1UIController.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated Phase1UIController.cs with full localized labels")
