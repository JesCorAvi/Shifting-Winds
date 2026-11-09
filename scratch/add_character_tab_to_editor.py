with open('Assets/Editor/MapVisualEditorWindow.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Update tabLabels
old_tabs = """"🌐 Traducciones (EN / ES)"
        };"""

new_tabs = """"🌐 Traducciones (EN / ES)",
            "👤 Personajes y Arte Modular"
        };"""

text = text.replace(old_tabs, new_tabs, 1)

# 2. Add fields
fields_target = "private string newLocEs = \"\";"
fields_to_add = """private string newLocEs = "";

        // Estado de Pestaña de Personajes y Arte Modular
        private CharacterCustomizationLibrary charLib;
        private int charCategoryTab = 0;
        private readonly string[] charCategoryLabels = new string[]
        {
            "💇 Peinados",
            "🧔 Vello Facial / Barbas",
            "🩹 Cicatrices y Accesorios",
            "🥋 Atuendos y Ropas",
            "🧍 Tipos de Cuerpo",
            "🎨 Paletas y Nombres"
        };
        private Vector2 charScroll;
        private CrewAppearance editorPreviewApp = new CrewAppearance();
        private Texture2D cachedEditorPreviewPortrait;
        private Texture2D cachedEditorPreviewToken;"""

text = text.replace(fields_target, fields_to_add, 1)

# 3. Add to switch(activeTab)
switch_target = """case 4:
                    DrawLocalizationTab();
                    break;"""

switch_replacement = """case 4:
                    DrawLocalizationTab();
                    break;
                case 5:
                    DrawCharacterCustomizationTab();
                    break;"""

text = text.replace(switch_target, switch_replacement, 1)

# 4. Add DrawCharacterCustomizationTab implementation
tab_impl = """
        // =========================================================================
        // PESTAÑA 5: PERSONAJES Y ARTE MODULAR (ESTILO KENSHI / ARTISTAS)
        // =========================================================================

        private void DrawCharacterCustomizationTab()
        {
            if (charLib == null)
            {
                if (database != null && database.characterLibrary != null)
                    charLib = database.characterLibrary;
                else
                    charLib = AssetDatabase.LoadAssetAtPath<CharacterCustomizationLibrary>("Assets/Data/CharacterCustomizationLibrary.asset");
            }

            if (charLib == null)
            {
                EditorGUILayout.HelpBox("No se encontró CharacterCustomizationLibrary.asset.", MessageType.Warning);
                if (GUILayout.Button("Crear o Cargar Librería de Personajes"))
                {
                    charLib = CharacterCustomizationLibrary.CreateDefault();
                    AssetDatabase.CreateAsset(charLib, "Assets/Data/CharacterCustomizationLibrary.asset");
                    if (database != null) database.characterLibrary = charLib;
                    AssetDatabase.SaveAssets();
                }
                return;
            }

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("👤 Catálogo de Arte Modular de Personajes (Estilo Kenshi)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Diseñado para que los artistas sustituyan el arte procedural por sprites finales 2D sin tocar código.\\n" +
                "Arrastra los sprites directamente a los slots de 'Retrato' (128x128) y 'Cuerpo Completo' (48x64). Si un slot está vacío, el juego genera arte procedural estilizado.",
                MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("💾 Guardar Cambios en Asset", GUILayout.Height(30)))
            {
                EditorUtility.SetDirty(charLib);
                AssetDatabase.SaveAssets();
                CharacterSpriteGenerator.ClearCache();
                ShowNotification(new GUIContent("¡Librería de personajes guardada!"));
            }
            if (GUILayout.Button("🎲 Probar Aleatorización de Personaje", GUILayout.Height(30)))
            {
                editorPreviewApp.Randomize(charLib);
                CharacterSpriteGenerator.ClearCache();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            // Selector de categorías
            charCategoryTab = GUILayout.Toolbar(charCategoryTab, charCategoryLabels, GUILayout.Height(28));
            EditorGUILayout.Space(8);

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Lista de partes de la categoría actual
            EditorGUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            charScroll = EditorGUILayout.BeginScrollView(charScroll);

            switch (charCategoryTab)
            {
                case 0:
                    DrawPartList("Peinados Disponibles", charLib.hairStyles, "custom.hair.");
                    break;
                case 1:
                    DrawPartList("Vello Facial y Barbas", charLib.facialHairs, "custom.facial.");
                    break;
                case 2:
                    DrawPartList("Detalles, Cicatrices y Accesorios", charLib.faceDetails, "custom.detail.");
                    break;
                case 3:
                    DrawPartList("Atuendos y Vestimentas", charLib.outfits, "custom.outfit.");
                    break;
                case 4:
                    DrawPartList("Tipos de Cuerpo", charLib.bodyTypes, "custom.body.");
                    break;
                case 5:
                    DrawColorsAndNames();
                    break;
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Previsualizador interactivo
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(280));
            EditorGUILayout.LabelField("Previsualización en Vivo", EditorStyles.boldLabel);

            Sprite previewPortrait = CharacterSpriteGenerator.GeneratePortrait(editorPreviewApp, charLib, 128);
            if (previewPortrait != null && previewPortrait.texture != null)
            {
                Rect r = GUILayoutUtility.GetRect(160, 160, GUILayout.ExpandWidth(false));
                r.x += (260 - 160) * 0.5f;
                EditorGUI.DrawTextureTransparent(r, previewPortrait.texture, ScaleMode.ScaleToFit);
            }

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField($"Piel: {ColorUtility.ToHtmlStringRGBA(editorPreviewApp.skinColor)}", EditorStyles.miniLabel);
            editorPreviewApp.skinColor = EditorGUILayout.ColorField("Color Piel", editorPreviewApp.skinColor);
            editorPreviewApp.hairColor = EditorGUILayout.ColorField("Color Pelo", editorPreviewApp.hairColor);
            editorPreviewApp.outfitPrimaryColor = EditorGUILayout.ColorField("Color Ropa 1", editorPreviewApp.outfitPrimaryColor);
            editorPreviewApp.outfitSecondaryColor = EditorGUILayout.ColorField("Color Ropa 2", editorPreviewApp.outfitSecondaryColor);
            editorPreviewApp.bodyScale = EditorGUILayout.Slider("Escala Cuerpo", editorPreviewApp.bodyScale, 0.85f, 1.15f);

            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawPartList(string title, List<CustomizationPartOption> list, string keyPrefix)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"{title} ({list.Count})", EditorStyles.boldLabel);
            if (GUILayout.Button("+ Añadir Opción", GUILayout.Width(130)))
            {
                list.Add(new CustomizationPartOption($"part_{list.Count + 1}", $"{keyPrefix}new_{list.Count + 1}", list.Count));
                EditorUtility.SetDirty(charLib);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);

            for (int i = 0; i < list.Count; i++)
            {
                CustomizationPartOption item = list[i];
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"#{i + 1}: {item.id}", EditorStyles.boldLabel, GUILayout.Width(180));
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("X", GUILayout.Width(26)))
                {
                    list.RemoveAt(i);
                    EditorUtility.SetDirty(charLib);
                    break;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("ID:", GUILayout.Width(50));
                item.id = EditorGUILayout.TextField(item.id, GUILayout.Width(140));

                EditorGUILayout.LabelField("Clave Localizada:", GUILayout.Width(110));
                item.displayNameKey = EditorGUILayout.TextField(item.displayNameKey);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Retrato (128x128):", GUILayout.Width(130));
                item.portraitSprite = (Sprite)EditorGUILayout.ObjectField(item.portraitSprite, typeof(Sprite), false, GUILayout.Width(140));

                EditorGUILayout.LabelField("Cuerpo Entero:", GUILayout.Width(100));
                item.fullBodySprite = (Sprite)EditorGUILayout.ObjectField(item.fullBodySprite, typeof(Sprite), false);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(2);
            }
        }

        private void DrawColorsAndNames()
        {
            EditorGUILayout.LabelField("Paletas de Colores de Piel, Pelo y Tejidos", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Las paletas definen los botones seleccionables en el menú de creación de personajes del juego.", MessageType.Info);

            SerializedObject so = new SerializedObject(charLib);
            SerializedProperty skinProp = so.FindProperty("skinTones");
            SerializedProperty hairProp = so.FindProperty("hairColors");
            SerializedProperty clothProp = so.FindProperty("clothingColors");
            SerializedProperty firstNamesProp = so.FindProperty("randomFirstNames");
            SerializedProperty surnamesProp = so.FindProperty("randomSurnames");

            so.Update();
            EditorGUILayout.PropertyField(skinProp, true);
            EditorGUILayout.PropertyField(hairProp, true);
            EditorGUILayout.PropertyField(clothProp, true);
            EditorGUILayout.PropertyField(firstNamesProp, true);
            EditorGUILayout.PropertyField(surnamesProp, true);
            so.ApplyModifiedProperties();
        }
"""

last_brace = text.rfind("    }\n}")
if last_brace == -1:
    last_brace = text.rfind("    }\r\n}")

text = text[:last_brace] + tab_impl + "\n    }\n}"

with open('Assets/Editor/MapVisualEditorWindow.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Added character customization tab to MapVisualEditorWindow.cs")
