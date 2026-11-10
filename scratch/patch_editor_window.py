path = 'Assets/Editor/MapVisualEditorWindow.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

text = text.replace('private CrewAppearance editorPreviewApp = new CrewAppearance();', 'private CrewAppearance editorPreviewApp = new CrewAppearance();\n        private int charPreviewMode = 0;')

old_preview = """            Sprite previewPortrait = CharacterSpriteGenerator.GeneratePortrait(editorPreviewApp, charLib, 128);
            if (previewPortrait != null && previewPortrait.texture != null)
            {
                Rect r = GUILayoutUtility.GetRect(160, 160, GUILayout.ExpandWidth(false));
                r.x += (260 - 160) * 0.5f;
                EditorGUI.DrawTextureTransparent(r, previewPortrait.texture, ScaleMode.ScaleToFit);
            }"""

new_preview = """            charPreviewMode = GUILayout.Toolbar(charPreviewMode, new string[] { "Retrato (Busto)", "Cuerpo Entero" });
            EditorGUILayout.Space(4);

            Sprite previewSprite = charPreviewMode == 0
                ? CharacterSpriteGenerator.GeneratePortrait(editorPreviewApp, charLib, 256)
                : CharacterSpriteGenerator.GenerateCharacterToken(editorPreviewApp, charLib, 64, 76);

            if (previewSprite != null && previewSprite.texture != null)
            {
                Rect r = GUILayoutUtility.GetRect(160, 160, GUILayout.ExpandWidth(false));
                r.x += (260 - 160) * 0.5f;
                EditorGUI.DrawTextureTransparent(r, previewSprite.texture, ScaleMode.ScaleToFit);
            }"""

if old_preview in text:
    text = text.replace(old_preview, new_preview)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(text)
    print('MapVisualEditorWindow patched successfully')
else:
    print('old_preview not found')
