import os

code = '''using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Suite Integral y Gestor Global de Assets de Shifting Winds.
    /// Permite editar interactivamente la distribución de nodos arrastrándolos con el ratón
    /// en un canvas 2D, conectar rutas de viento con flechas direccionales, ajustar biomas,
    /// cambiar y asignar TODOS los assets del juego (nave, fondos, tripulantes, salas,
    /// biomas, nodos, eventos, rasgos), y calibrar la economía y traducciones en un solo lugar.
    /// </summary>
    public class MapVisualEditorWindow : EditorWindow
    {
        [MenuItem("Shifting Winds/Editor Visual de Nodos y Vientos %#w", priority = 0)]
        public static void Open()
        {
            MapVisualEditorWindow window = GetWindow<MapVisualEditorWindow>("Editor Integral", true);
            window.minSize = new Vector2(1050f, 680f);
            window.Show();
        }

        [MenuItem("Shifting Winds/Gestor Global de Assets (Todos los Assets) %#a", priority = 1)]
        public static void OpenAssetManager()
        {
            MapVisualEditorWindow window = GetWindow<MapVisualEditorWindow>("Editor Integral", true);
            window.minSize = new Vector2(1050f, 680f);
            window.activeTab = 2; // Pestaña de Gestor Global de Assets
            window.Show();
        }

        private int activeTab = 0;
        private readonly string[] tabLabels = new string[]
        {
            "🗺 Canvas del Mapa (Drag & Drop)",
            "🍃 Vientos y Rutas",
            "🎨 Gestor Global de Assets",
            "👤 Personajes y Arte Modular",
            "⚖ Economía y Balance",
            "🌐 Traducciones (EN / ES)"
        };

        // Cache de base de datos
        private GameDatabase database;
        private GameConfig config;
        private LocalizationDatabase localization;

        // Estado del Canvas 2D
        private int selectedNodeIndex = -1;
        private bool isDraggingNode = false;
        private Vector2 dragStartMousePos;
        private Vector2 dragStartNodePos;
        private bool snapToGrid = false;
        private int activePatternIndex = 0;

        // Estado de sub-pestañas
        private Vector2 biomesScroll;
        private Vector2 windScroll;
        private Vector2 locScroll;
        private string locSearchFilter = "";
        private string newLocKey = "";
        private string newLocEn = "";
        private string newLocEs = "";

        // Estado del Gestor Global de Assets
        private int assetCategoryTab = 0;
        private readonly string[] assetCategoryLabels = new string[]
        {
            "🚢 Nave y Fondos",
            "👥 Tripulantes",
            "🚪 Salas del Barco",
            "🌲 Biomas y Paisajes",
            "🗺 Nodos del Mapa",
            "⚡ Eventos y Encuentros",
            "🧬 Rasgos de Personajes"
        };
        private Vector2 assetMasterScroll;
        private Vector2 assetDetailScroll;
        private int selectedCrewIndex = 0;
        private int roomSubCategoryTab = 0; // 0: Iniciales, 1: Construibles
        private int selectedRoomIndex = 0;
        private int selectedBiomeAssetIndex = 0;
        private int selectedNodeAssetIndex = 0;
        private int eventCategoryFilter = 0; // 0: Todos, 1: Ship, 2: Loot, 3: Danger
        private int selectedEventIndex = 0;
        private int selectedTraitAssetIndex = 0;
        private string assetSearchFilter = "";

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
        private Texture2D cachedEditorPreviewToken;

        // Nueva conexión
        private int newConnFromIndex = 0;
        private int newConnToIndex = 1;
        private int newConnFavorability = 0;

        private const float InGameCanvasWidth = 820f;
        private const float InGameCanvasHeight = 500f;
        private const float CanvasPadding = 40f;

        private void OnEnable()
        {
            LoadAssets();
        }

        private void LoadAssets()
        {
            database = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/Data/GameDatabase.asset");
            config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/Data/GameConfig.asset");
            localization = AssetDatabase.LoadAssetAtPath<LocalizationDatabase>("Assets/Data/Localization.asset");

            if (database == null || config == null || localization == null)
            {
                Phase1Setup.SetupPhase1();
                database = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/Data/GameDatabase.asset");
                config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/Data/GameConfig.asset");
                localization = AssetDatabase.LoadAssetAtPath<LocalizationDatabase>("Assets/Data/Localization.asset");
            }
        }

        private void OnGUI()
        {
            if (database == null)
            {
                EditorGUILayout.HelpBox("Base de datos no encontrada. Pulsa el botón para inicializar los datos del proyecto.", MessageType.Warning);
                if (GUILayout.Button("Inicializar Base de Datos", GUILayout.Height(35)))
                {
                    Phase1Setup.SetupPhase1();
                    LoadAssets();
                }
                return;
            }

            DrawHeaderToolbar();

            EditorGUILayout.Space(4);

            switch (activeTab)
            {
                case 0:
                    DrawMapCanvasTab();
                    break;
                case 1:
                    DrawWindPatternsTab();
                    break;
                case 2:
                    DrawGlobalAssetManagerTab();
                    break;
                case 3:
                    DrawCharacterCustomizationTab();
                    break;
                case 4:
                    DrawEconomyTab();
                    break;
                case 5:
                    DrawLocalizationTab();
                    break;
            }
        }

        private void DrawHeaderToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            activeTab = GUILayout.Toolbar(activeTab, tabLabels, EditorStyles.toolbarButton, GUILayout.Height(26));

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("💾 Guardar Todo", EditorStyles.toolbarButton))
            {
                SaveAll();
            }

            if (GUILayout.Button("🔄 Recargar", EditorStyles.toolbarButton))
            {
                LoadAssets();
            }

            EditorGUILayout.EndHorizontal();
        }
'''

print("Code snippet ready, will assemble with the rest of MapVisualEditorWindow.")
