using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Herramienta de Gestor Central de Assets y Sprites de Shifting Winds.
    /// Permite a artistas y diseñadores sustituir cualquier sprite del juego (bestias voladoras,
    /// caña, casco, globos, terrenos y atmósfera) directamente sin navegar carpetas de proyecto.
    /// </summary>
    public class AssetManagerEditorWindow : EditorWindow
    {
        private const string DatabasePath = "Assets/Data/GameDatabase.asset";
        private GameDatabase database;
        private Vector2 scrollPos;
        private int selectedTab = 0;
        private readonly string[] tabNames = new string[] { "Fauna Voladora y Pesca", "Nave y Cubierta", "Atmósfera y Terreno" };

        [MenuItem("Shifting Winds/Gestor Central de Assets y Sprites %#a", priority = 4)]
        public static void OpenWindow()
        {
            AssetManagerEditorWindow window = GetWindow<AssetManagerEditorWindow>("Gestor de Assets", true);
            window.minSize = new Vector2(580, 520);
            window.Show();
        }

        private void OnEnable()
        {
            LoadDatabase();
        }

        private void LoadDatabase()
        {
            database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
        }

        private void OnGUI()
        {
            if (database == null)
            {
                LoadDatabase();
                if (database == null)
                {
                    EditorGUILayout.HelpBox("No se encontró GameDatabase.asset en Assets/Data/. Ejecuta 'Shifting Winds -> Resetear o Regenerar Prototipo'.", MessageType.Warning);
                    return;
                }
            }

            DrawToolbar();

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            EditorGUILayout.Space(8);

            switch (selectedTab)
            {
                case 0:
                    DrawFaunaAndFishingTab();
                    break;
                case 1:
                    DrawShipTab();
                    break;
                case 2:
                    DrawWorldTab();
                    break;
            }

            EditorGUILayout.Space(20);
            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            selectedTab = GUILayout.Toolbar(selectedTab, tabNames, EditorStyles.toolbarButton, GUILayout.Width(380));
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("💾 Guardar Cambios", EditorStyles.toolbarButton, GUILayout.Width(130)))
            {
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssets();
                ShowNotification(new GUIContent("¡Assets guardados con éxito!"));
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawFaunaAndFishingTab()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("🦅 Fauna Voladora y Pesca desde Cubierta", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Estas bestias voladoras sobrevuelan el cielo del dirigible. El cocinero sube periódicamente a la cubierta, saca su caña y las pesca para cocinarlas en la cocina.", MessageType.Info);
            EditorGUILayout.Space(6);

            EditorGUI.BeginChangeCheck();

            // Bestia voladora por defecto
            EditorGUILayout.LabelField("Bestia Voladora Principal (Default):", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            database.defaultFlyingBeastSprite = (Sprite)EditorGUILayout.ObjectField(database.defaultFlyingBeastSprite, typeof(Sprite), false, GUILayout.Width(240), GUILayout.Height(18));
            DrawSpritePreview(database.defaultFlyingBeastSprite, 54);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(12);

            // Caña de pescar
            EditorGUILayout.LabelField("Caña de Pescar del Cocinero:", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            database.fishingRodSprite = (Sprite)EditorGUILayout.ObjectField(database.fishingRodSprite, typeof(Sprite), false, GUILayout.Width(240), GUILayout.Height(18));
            DrawSpritePreview(database.fishingRodSprite, 54);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(12);

            // Lista de variantes de bestias voladoras
            EditorGUILayout.LabelField("Variantes de Bestias y Aves Voladoras (Lista Aleatoria de Caza):", EditorStyles.boldLabel);
            if (database.flyingBeastSprites == null)
                database.flyingBeastSprites = new List<Sprite>();

            for (int i = 0; i < database.flyingBeastSprites.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Bestia #{i + 1}", GUILayout.Width(70));
                database.flyingBeastSprites[i] = (Sprite)EditorGUILayout.ObjectField(database.flyingBeastSprites[i], typeof(Sprite), false, GUILayout.Width(220), GUILayout.Height(18));
                DrawSpritePreview(database.flyingBeastSprites[i], 42);

                if (GUILayout.Button("✕", GUILayout.Width(24)))
                {
                    database.flyingBeastSprites.RemoveAt(i);
                    GUIUtility.ExitGUI();
                    break;
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(2);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ Añadir Nueva Bestia Voladora", GUILayout.Height(26)))
            {
                database.flyingBeastSprites.Add(null);
            }
            EditorGUILayout.EndHorizontal();

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(database);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawShipTab()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("⚓ Sprites del Dirigible y Estructura", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Sprites que definen el aspecto visual del dirigible Céfiro Errante en vista interior (corte lateral) y exterior (cubierta 2.5D).", MessageType.Info);
            EditorGUILayout.Space(6);

            EditorGUI.BeginChangeCheck();

            DrawSpriteRow("Casco Exterior Completo:", ref database.shipHullSprite);
            DrawSpriteRow("Cubierta Exterior Cerrada (Tapa):", ref database.shipExteriorCoverSprite);
            DrawSpriteRow("Casco en Perspectiva 45º (Cubierta):", ref database.shipPerspectiveHullSprite);
            DrawSpriteRow("Mástiles en Perspectiva:", ref database.shipPerspectiveMastsSprite);
            DrawSpriteRow("Globo Aerostático Superior:", ref database.shipBalloonSprite);
            DrawSpriteRow("Corte Interior del Casco:", ref database.shipInteriorHullSprite);
            DrawSpriteRow("Sombra del Dirigible en Tierra:", ref database.shipGroundShadowSprite);

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(database);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawWorldTab()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("🌤️ Atmósfera, Cielo y Terreno", EditorStyles.boldLabel);
            EditorGUILayout.Space(6);

            EditorGUI.BeginChangeCheck();

            DrawSpriteRow("Cielo Lejano de Día:", ref database.skyDaySprite);
            DrawSpriteRow("Terreno Lejano Profundo:", ref database.terrainDeepSprite);
            DrawSpriteRow("Terreno Cercano Frontal:", ref database.terrainForeSprite);
            DrawSpriteRow("Terreno en Altitud (Exterior):", ref database.flightGroundAerialSprite);

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(database);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawSpriteRow(string label, ref Sprite sprite)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(220));
            sprite = (Sprite)EditorGUILayout.ObjectField(sprite, typeof(Sprite), false, GUILayout.Width(220), GUILayout.Height(18));
            DrawSpritePreview(sprite, 36);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(3);
        }

        private void DrawSpritePreview(Sprite sprite, int size)
        {
            if (sprite != null && sprite.texture != null)
            {
                Rect r = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
                GUI.DrawTexture(r, sprite.texture, ScaleMode.ScaleToFit);
            }
            else
            {
                GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
            }
        }
    }
}
