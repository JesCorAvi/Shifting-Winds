import os

# Read clean HEAD
with open("scratch/head_editor.cs", "r", encoding="utf-16") as f:
    text = f.read()

# Normalize line endings
text = text.replace("\r\n", "\n")

# Find section positions in clean HEAD:
idx_canvas = text.find("private void DrawMapCanvasTab()")
idx_wind = text.find("private void DrawWindPatternsTab()")
idx_biomes = text.find("private void DrawBiomesTab()")
idx_economy = text.find("private void DrawEconomyTab()")
idx_loc = text.find("private void DrawLocalizationTab()")
idx_create_node = text.find("private void CreateNewNode(Vector2 spawnMapPos)")
idx_save_all = text.find("private void SaveAll()")

canvas_code = text[idx_canvas:idx_wind]
wind_code = text[idx_wind:idx_biomes]
economy_code = text[idx_economy:idx_loc]
loc_code = text[idx_loc:idx_create_node]
helpers_code = text[idx_create_node:idx_save_all]

header_code = """using System;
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
            window.activeTab = 2; // Pestaña del Gestor Global de Assets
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
"""

asset_manager_impl = """
        // =========================================================================
        // PESTAÑA 2: GESTOR GLOBAL DE ASSETS (TODOS LOS ASSETS DEL JUEGO)
        // =========================================================================
        private void DrawGlobalAssetManagerTab()
        {
            EditorGUILayout.BeginVertical();

            EditorGUILayout.HelpBox(
                "🎨 GESTOR GLOBAL DE ASSETS: Visualiza, sustituye y configura en un solo lugar TODOS los assets del juego.\\n" +
                "Arrastra sprites o audios directamente desde la ventana de proyecto a cada ranura. Pulsa 'Guardar Todo' para guardar los cambios en disco.",
                MessageType.Info);

            EditorGUILayout.Space(2);

            assetCategoryTab = GUILayout.Toolbar(assetCategoryTab, assetCategoryLabels, GUILayout.Height(30));

            EditorGUILayout.Space(6);

            switch (assetCategoryTab)
            {
                case 0:
                    DrawShipAndWorldAssets();
                    break;
                case 1:
                    DrawCrewAssets();
                    break;
                case 2:
                    DrawRoomAssets();
                    break;
                case 3:
                    DrawBiomeAssets();
                    break;
                case 4:
                    DrawMapNodeAssets();
                    break;
                case 5:
                    DrawEventAssets();
                    break;
                case 6:
                    DrawTraitAssets();
                    break;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawSpriteThumbnail(Sprite sprite, float width = 64, float height = 64)
        {
            Rect r = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            EditorGUI.DrawRect(r, new Color(0.10f, 0.14f, 0.18f, 1f));
            if (sprite != null && sprite.texture != null)
            {
                Texture2D tex = sprite.texture;
                Rect tr = sprite.rect;
                Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
                GUI.DrawTextureWithTexCoords(r, tex, uv);
            }
            else
            {
                GUI.Label(r, "Sin Sprite", EditorStyles.centeredGreyMiniLabel);
            }
        }

        private void DrawAssetCard(string title, string description, ref Sprite spriteRef, float thumbW = 140, float thumbH = 70)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(description, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space(2);

            EditorGUILayout.BeginHorizontal();
            DrawSpriteThumbnail(spriteRef, thumbW, thumbH);

            EditorGUILayout.BeginVertical();
            spriteRef = (Sprite)EditorGUILayout.ObjectField("Sprite Asignado:", spriteRef, typeof(Sprite), false);
            if (spriteRef != null)
            {
                EditorGUILayout.LabelField($"Textura: {spriteRef.rect.width}x{spriteRef.rect.height} px | Formato: {spriteRef.texture.format}", EditorStyles.miniLabel);
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(180)))
                {
                    Selection.activeObject = spriteRef;
                    EditorGUIUtility.PingObject(spriteRef);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Sin sprite asignado (usa placeholder de color). Arrastra un Sprite/PNG aquí.", MessageType.Warning);
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(3);
        }

        // -------------------------------------------------------------------------
        // 1. NAVE Y FONDOS
        // -------------------------------------------------------------------------
        private void DrawShipAndWorldAssets()
        {
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("🚢 Visuales Principales de la Nave y Entorno General", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Sustituye aquí el arte de la nave voladora, cielo, efectos visuales y fanfarrias de audio de todo el juego.", MessageType.None);
            EditorGUILayout.Space(4);

            Undo.RecordObject(database, "Modificar Assets de Nave y Entorno");

            // 1. Barco volador (En vuelo)
            DrawAssetCard("Casco del Barco Volador (En Vuelo)",
                "Sprite principal de la nave cuando surca los cielos y los tripulantes caminan por su cubierta.",
                ref database.shipHullSprite, 180, 80);

            // 2. Barco volador (Aterrizado / Fondeado)
            DrawAssetCard("Casco del Barco Aterrizado (En Tierra / Fondeado)",
                "Sprite del barco posado en el suelo con anclas y apoyos desplegados cuando llega a un asentamiento o ruina.",
                ref database.shipLandedSprite, 180, 80);

            // 3. Cielo general
            DrawAssetCard("Cielo / Atmósfera General (Fondo)",
                "Fondo de cielo con nubes que se dibuja tras el barco en la vista de navegación general.",
                ref database.skySprite, 180, 80);

            // 4. Banner de alerta de cambio de vientos
            DrawAssetCard("Banner de Alerta de Cambio de Viento",
                "Ilustración desplegable para la notificación de cambio de corrientes climáticas.",
                ref database.windShiftBannerSprite, 180, 50);

            // 5. Audio de cambio de viento
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("🎵 Fanfarria de Audio (Cambio de Vientos):", EditorStyles.boldLabel);
            database.windShiftAudio = (AudioClip)EditorGUILayout.ObjectField("Clip de Audio", database.windShiftAudio, typeof(AudioClip), false);
            EditorGUILayout.EndVertical();

            // 6. Configuración de salas físicas
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📐 Disposición Física de Habitáculos (ShipLayout):", EditorStyles.boldLabel);
            database.shipLayout = (ShipLayout)EditorGUILayout.ObjectField("Asset ShipLayout", database.shipLayout, typeof(ShipLayout), false);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(database);
            }
        }

        // -------------------------------------------------------------------------
        // 2. TRIPULANTES (CREW)
        // -------------------------------------------------------------------------
        private void DrawCrewAssets()
        {
            if (database.crew == null) database.crew = new List<CrewDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Lista de Tripulantes
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            if (GUILayout.Button("➕ Añadir Nuevo Tripulante", GUILayout.Height(30)))
            {
                CreateNewCrewMember();
            }

            EditorGUILayout.Space(2);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < database.crew.Count; i++)
            {
                CrewDefinition crew = database.crew[i];
                if (crew == null) continue;

                bool isSelected = (i == selectedCrewIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                DrawSpriteThumbnail(crew.portrait, 24, 24);
                if (GUILayout.Button($"{crew.FullName}", EditorStyles.label))
                {
                    selectedCrewIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector del Tripulante Seleccionado
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedCrewIndex >= 0 && selectedCrewIndex < database.crew.Count && database.crew[selectedCrewIndex] != null)
            {
                CrewDefinition crew = database.crew[selectedCrewIndex];
                Undo.RecordObject(crew, "Modificar Tripulante");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"👤 Tripulante: {crew.FullName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = crew;
                    EditorGUIUtility.PingObject(crew);
                }
                if (database.crew.Count > 1 && GUILayout.Button("🗑 Eliminar", GUILayout.Width(80)))
                {
                    if (EditorUtility.DisplayDialog("Eliminar Tripulante", $"¿Eliminar a {crew.FullName} de la lista de tripulación?", "Sí, Eliminar", "Cancelar"))
                    {
                        database.crew.RemoveAt(selectedCrewIndex);
                        selectedCrewIndex = Mathf.Clamp(selectedCrewIndex, 0, database.crew.Count - 1);
                        EditorUtility.SetDirty(database);
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.EndScrollView();
                        EditorGUILayout.EndVertical();
                        EditorGUILayout.EndHorizontal();
                        return;
                    }
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎨 Arte Sustituible (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                // Retrato
                EditorGUILayout.BeginVertical(GUILayout.Width(140));
                EditorGUILayout.LabelField("Retrato (128x128):", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(crew.portrait, 80, 80);
                crew.portrait = (Sprite)EditorGUILayout.ObjectField(crew.portrait, typeof(Sprite), false, GUILayout.Width(130));
                EditorGUILayout.EndVertical();

                // Sprite nave
                EditorGUILayout.BeginVertical(GUILayout.Width(140));
                EditorGUILayout.LabelField("Cuerpo en Nave (64x96):", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(crew.characterSprite, 64, 96);
                crew.characterSprite = (Sprite)EditorGUILayout.ObjectField(crew.characterSprite, typeof(Sprite), false, GUILayout.Width(130));
                EditorGUILayout.EndVertical();

                // Color placeholder
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Color de Silueta (Fallback):", EditorStyles.miniBoldLabel);
                crew.placeholderColor = EditorGUILayout.ColorField(crew.placeholderColor);
                EditorGUILayout.HelpBox("Si no hay sprite dibujado, la silueta se tiñe con este color identificativo.", MessageType.None);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Datos de Identidad
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("📋 Identidad y Nombre:", EditorStyles.boldLabel);
                crew.crewName = EditorGUILayout.TextField("Nombre", crew.crewName);
                crew.surname = EditorGUILayout.TextField("Apellido", crew.surname);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Atributos y Estadísticas
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("⚔ Atributos y Estado Base:", EditorStyles.boldLabel);
                crew.strength = EditorGUILayout.IntSlider("Fuerza (Trabajo / Daño)", crew.strength, 1, 10);
                crew.intelligence = EditorGUILayout.IntSlider("Inteligencia (Navegación / Reparación)", crew.intelligence, 1, 10);
                crew.faith = EditorGUILayout.IntSlider("Fe (Moral / Eventos)", crew.faith, 1, 10);
                crew.maxHealth = EditorGUILayout.IntField("Salud Máxima", crew.maxHealth);
                crew.startingTrauma = EditorGUILayout.IntSlider("Trauma Inicial", crew.startingTrauma, 0, 100);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Rasgos
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🧬 Rasgos de Personalidad Iniciales:", EditorStyles.boldLabel);
                if (crew.traits == null) crew.traits = new List<TraitDefinition>();

                for (int t = 0; t < crew.traits.Count; t++)
                {
                    EditorGUILayout.BeginHorizontal();
                    if (crew.traits[t] != null)
                    {
                        DrawSpriteThumbnail(crew.traits[t].icon, 18, 18);
                        EditorGUILayout.LabelField(crew.traits[t].displayName, EditorStyles.boldLabel, GUILayout.Width(140));
                    }
                    else
                    {
                        EditorGUILayout.LabelField("Rasgo nulo", GUILayout.Width(140));
                    }
                    if (GUILayout.Button("✕ Quitar", GUILayout.Width(70)))
                    {
                        crew.traits.RemoveAt(t);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();
                }

                if (database.traits != null && database.traits.Count > 0)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Añadir Rasgo:", GUILayout.Width(100));
                    if (GUILayout.Button("+ Seleccionar Rasgo Disponible"))
                    {
                        GenericMenu menu = new GenericMenu();
                        foreach (var tr in database.traits)
                        {
                            if (tr != null && !crew.traits.Contains(tr))
                            {
                                menu.AddItem(new GUIContent(tr.displayName), false, () => {
                                    crew.traits.Add(tr);
                                    EditorUtility.SetDirty(crew);
                                });
                            }
                        }
                        menu.ShowAsContext();
                    }
                    EditorGUILayout.EndHorizontal();
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(crew);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona un tripulante en la lista izquierda o pulsa '➕ Añadir Nuevo Tripulante'.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // 3. SALAS DEL BARCO (ROOMS)
        // -------------------------------------------------------------------------
        private void DrawRoomAssets()
        {
            if (database.startingRooms == null) database.startingRooms = new List<RoomDefinition>();
            if (database.buildableRooms == null) database.buildableRooms = new List<RoomDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Selector de lista y salas
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            roomSubCategoryTab = GUILayout.Toolbar(roomSubCategoryTab, new string[] {
                $"Iniciales ({database.startingRooms.Count})",
                $"Construibles ({database.buildableRooms.Count})"
            });

            List<RoomDefinition> activeRoomList = (roomSubCategoryTab == 0) ? database.startingRooms : database.buildableRooms;

            EditorGUILayout.Space(2);
            if (GUILayout.Button("➕ Añadir Nueva Sala", GUILayout.Height(28)))
            {
                CreateNewRoomDefinition(roomSubCategoryTab == 1);
            }

            EditorGUILayout.Space(2);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < activeRoomList.Count; i++)
            {
                RoomDefinition room = activeRoomList[i];
                if (room == null) continue;

                bool isSelected = (i == selectedRoomIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                DrawSpriteThumbnail(room.iconSprite, 22, 22);
                if (GUILayout.Button($"{room.displayName} [{room.type}]", EditorStyles.label))
                {
                    selectedRoomIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector de la Sala Seleccionada
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedRoomIndex >= 0 && selectedRoomIndex < activeRoomList.Count && activeRoomList[selectedRoomIndex] != null)
            {
                RoomDefinition room = activeRoomList[selectedRoomIndex];
                Undo.RecordObject(room, "Modificar Sala");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"🚪 Sala: {room.displayName} ({room.type})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = room;
                    EditorGUIUtility.PingObject(room);
                }
                if (GUILayout.Button("🗑 Eliminar", GUILayout.Width(80)))
                {
                    if (EditorUtility.DisplayDialog("Eliminar Sala", $"¿Eliminar {room.displayName} de esta lista?", "Sí, Eliminar", "Cancelar"))
                    {
                        activeRoomList.RemoveAt(selectedRoomIndex);
                        selectedRoomIndex = Mathf.Clamp(selectedRoomIndex, 0, activeRoomList.Count - 1);
                        EditorUtility.SetDirty(database);
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.EndScrollView();
                        EditorGUILayout.EndVertical();
                        EditorGUILayout.EndHorizontal();
                        return;
                    }
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎨 Arte Sustituible de la Sala (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                // Fondo de sala
                EditorGUILayout.BeginVertical(GUILayout.Width(150));
                EditorGUILayout.LabelField("Fondo / Decoración:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(room.backgroundSprite, 120, 60);
                room.backgroundSprite = (Sprite)EditorGUILayout.ObjectField(room.backgroundSprite, typeof(Sprite), false, GUILayout.Width(140));
                EditorGUILayout.EndVertical();

                // Icono de sala
                EditorGUILayout.BeginVertical(GUILayout.Width(130));
                EditorGUILayout.LabelField("Icono de Sala:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(room.iconSprite, 48, 48);
                room.iconSprite = (Sprite)EditorGUILayout.ObjectField(room.iconSprite, typeof(Sprite), false, GUILayout.Width(120));
                EditorGUILayout.EndVertical();

                // Color placeholder
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Color Placeholder:", EditorStyles.miniBoldLabel);
                room.placeholderColor = EditorGUILayout.ColorField(room.placeholderColor);
                EditorGUILayout.HelpBox("Color de la tarjeta de la sala en caso de no tener sprite de fondo.", MessageType.None);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Identidad y Reglas
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("⚙ Parámetros de Juego y Reglas:", EditorStyles.boldLabel);
                room.displayName = EditorGUILayout.TextField("Nombre Visible", room.displayName);
                room.shortLabel = EditorGUILayout.TextField("Etiqueta Corta (1-2 letras)", room.shortLabel);
                room.description = EditorGUILayout.TextField("Descripción", room.description);
                room.type = (RoomType)EditorGUILayout.EnumPopup("Tipo de Sala", room.type);
                room.workSlots = EditorGUILayout.IntSlider("Ranuras de Trabajo (Tripulantes)", room.workSlots, 1, 5);
                room.bedCapacity = EditorGUILayout.IntSlider("Capacidad de Camas (Descanso)", room.bedCapacity, 0, 10);
                room.buildCost = EditorGUILayout.IntField("Coste de Materiales", room.buildCost);
                room.buildable = EditorGUILayout.Toggle("Construible en Menú", room.buildable);
                room.unique = EditorGUILayout.Toggle("Única en la Nave", room.unique);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(room);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona una sala en la lista izquierda o crea una nueva.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // 4. BIOMAS Y PAISAJES (BIOMES)
        // -------------------------------------------------------------------------
        private void DrawBiomeAssets()
        {
            if (database.biomes == null) database.biomes = new List<BiomeDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Lista de Biomas
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            if (GUILayout.Button("➕ Añadir Nuevo Bioma", GUILayout.Height(30)))
            {
                CreateNewBiomeDefinition();
            }

            EditorGUILayout.Space(2);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < database.biomes.Count; i++)
            {
                BiomeDefinition biome = database.biomes[i];
                if (biome == null) continue;

                bool isSelected = (i == selectedBiomeAssetIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                Color prevC = GUI.color;
                GUI.color = biome.ambientColor;
                GUILayout.Box("", GUILayout.Width(18), GUILayout.Height(18));
                GUI.color = prevC;
                if (GUILayout.Button($"{biome.displayName} ({biome.category})", EditorStyles.label))
                {
                    selectedBiomeAssetIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector del Bioma Seleccionado
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedBiomeAssetIndex >= 0 && selectedBiomeAssetIndex < database.biomes.Count && database.biomes[selectedBiomeAssetIndex] != null)
            {
                BiomeDefinition biome = database.biomes[selectedBiomeAssetIndex];
                Undo.RecordObject(biome, "Modificar Bioma");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"🌲 Bioma: {biome.displayName} ({biome.category})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = biome;
                    EditorGUIUtility.PingObject(biome);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎨 Arte Sustituible (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                // Cielo
                EditorGUILayout.BeginVertical(GUILayout.Width(140));
                EditorGUILayout.LabelField("Cielo de Fondo:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(biome.backgroundSky, 120, 60);
                biome.backgroundSky = (Sprite)EditorGUILayout.ObjectField(biome.backgroundSky, typeof(Sprite), false, GUILayout.Width(130));
                EditorGUILayout.EndVertical();

                // Paisaje suelo
                EditorGUILayout.BeginVertical(GUILayout.Width(140));
                EditorGUILayout.LabelField("Paisaje de Suelo:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(biome.groundLandscape, 120, 60);
                biome.groundLandscape = (Sprite)EditorGUILayout.ObjectField(biome.groundLandscape, typeof(Sprite), false, GUILayout.Width(130));
                EditorGUILayout.EndVertical();

                // Pin mapa
                EditorGUILayout.BeginVertical(GUILayout.Width(110));
                EditorGUILayout.LabelField("Icono Pin Mapa:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(biome.mapPinIcon, 48, 48);
                biome.mapPinIcon = (Sprite)EditorGUILayout.ObjectField(biome.mapPinIcon, typeof(Sprite), false, GUILayout.Width(100));
                EditorGUILayout.EndVertical();

                // Colores atmósfera
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Colores Atmosféricos:", EditorStyles.miniBoldLabel);
                biome.ambientColor = EditorGUILayout.ColorField("Color Ambiental", biome.ambientColor);
                biome.groundColor = EditorGUILayout.ColorField("Color del Suelo", biome.groundColor);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Identidad
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("📋 Identidad y Textos:", EditorStyles.boldLabel);
                biome.displayName = EditorGUILayout.TextField("Nombre Visible", biome.displayName);
                biome.biomeId = EditorGUILayout.TextField("ID Interno", biome.biomeId);
                biome.category = (BiomeCategory)EditorGUILayout.EnumPopup("Categoría", biome.category);
                biome.description = EditorGUILayout.TextField("Descripción", biome.description);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Balance y Botín
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("⚖ Balance y Botín Base (Diseñadores):", EditorStyles.boldLabel);
                biome.defaultFood = EditorGUILayout.IntSlider("Comida Base", biome.defaultFood, 0, 30);
                biome.defaultMaterials = EditorGUILayout.IntSlider("Materiales Base", biome.defaultMaterials, 0, 30);
                biome.defaultLootCharges = EditorGUILayout.IntSlider("Cargas de Botín", biome.defaultLootCharges, 0, 5);
                biome.replenishTurns = EditorGUILayout.IntSlider("Turnos Recarga", biome.replenishTurns, 1, 15);
                biome.defaultExpeditionTurns = EditorGUILayout.IntSlider("Turnos Expedición", biome.defaultExpeditionTurns, 1, 5);
                biome.dangerChance = EditorGUILayout.Slider("Probabilidad de Peligro", biome.dangerChance, 0f, 1f);
                biome.favoredTrait = (TraitId)EditorGUILayout.EnumPopup("Rasgo Favorecido", biome.favoredTrait);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(biome);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona un bioma en la lista.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // 5. NODOS DEL MAPA (MAP NODES)
        // -------------------------------------------------------------------------
        private void DrawMapNodeAssets()
        {
            if (database.mapNodes == null) database.mapNodes = new List<MapNodeDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Lista de Nodos
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            assetSearchFilter = EditorGUILayout.TextField("Buscar Nodo", assetSearchFilter);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < database.mapNodes.Count; i++)
            {
                MapNodeDefinition node = database.mapNodes[i];
                if (node == null) continue;

                if (!string.IsNullOrEmpty(assetSearchFilter) &&
                    !node.displayName.ToLower().Contains(assetSearchFilter.ToLower()) &&
                    !node.nodeId.ToLower().Contains(assetSearchFilter.ToLower()))
                {
                    continue;
                }

                bool isSelected = (i == selectedNodeAssetIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                DrawSpriteThumbnail(node.EffectiveIcon, 20, 20);
                if (GUILayout.Button($"#{i} {node.displayName}", EditorStyles.label))
                {
                    selectedNodeAssetIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector del Nodo Seleccionado
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedNodeAssetIndex >= 0 && selectedNodeAssetIndex < database.mapNodes.Count && database.mapNodes[selectedNodeAssetIndex] != null)
            {
                MapNodeDefinition node = database.mapNodes[selectedNodeAssetIndex];
                Undo.RecordObject(node, "Modificar Nodo");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"🗺 Nodo #{selectedNodeAssetIndex}: {node.displayName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("📍 Centrar en Canvas", GUILayout.Width(140)))
                {
                    selectedNodeIndex = selectedNodeAssetIndex;
                    activeTab = 0;
                }
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = node;
                    EditorGUIUtility.PingObject(node);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎨 Arte Sustituible del Nodo (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                // Icono
                EditorGUILayout.BeginVertical(GUILayout.Width(130));
                EditorGUILayout.LabelField("Icono Exclusivo (Pin):", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(node.icon, 48, 48);
                node.icon = (Sprite)EditorGUILayout.ObjectField(node.icon, typeof(Sprite), false, GUILayout.Width(120));
                EditorGUILayout.HelpBox("Si está vacío, usa el del bioma.", MessageType.None);
                EditorGUILayout.EndVertical();

                // Arte exclusivo
                EditorGUILayout.BeginVertical(GUILayout.Width(160));
                EditorGUILayout.LabelField("Ilustración Exclusiva:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(node.uniqueArtworkOverride, 140, 70);
                node.uniqueArtworkOverride = (Sprite)EditorGUILayout.ObjectField(node.uniqueArtworkOverride, typeof(Sprite), false, GUILayout.Width(150));
                EditorGUILayout.EndVertical();

                // Color placeholder
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Color Placeholder:", EditorStyles.miniBoldLabel);
                node.placeholderColor = EditorGUILayout.ColorField(node.placeholderColor);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Identidad y Bioma
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("📋 Identidad y Bioma:", EditorStyles.boldLabel);
                node.displayName = EditorGUILayout.TextField("Nombre Visible", node.displayName);
                node.nodeId = EditorGUILayout.TextField("ID Nodo", node.nodeId);
                node.description = EditorGUILayout.TextField("Descripción", node.description);
                node.biome = (BiomeDefinition)EditorGUILayout.ObjectField("Bioma Asociado", node.biome, typeof(BiomeDefinition), false);
                node.mapPosition = EditorGUILayout.Vector2Field("Coordenadas en Canvas (X, Y)", node.mapPosition);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Botín
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("⚖ Botín Personalizado (0 = Usa el del Bioma):", EditorStyles.boldLabel);
                node.lootFood = EditorGUILayout.IntSlider("Comida Override", node.lootFood, 0, 30);
                node.lootMaterials = EditorGUILayout.IntSlider("Materiales Override", node.lootMaterials, 0, 30);
                node.maxLootCharges = EditorGUILayout.IntSlider("Cargas Máximas", node.maxLootCharges, 0, 5);
                node.replenishTurns = EditorGUILayout.IntSlider("Turnos Recarga", node.replenishTurns, 0, 15);
                node.customExpeditionTurns = EditorGUILayout.IntSlider("Turnos Expedición Override", node.customExpeditionTurns, 0, 5);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(node);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona un nodo de la lista.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // 6. EVENTOS Y ENCUENTROS (EVENTS)
        // -------------------------------------------------------------------------
        private void DrawEventAssets()
        {
            if (database.events == null) database.events = new List<EventDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Filtro y Lista de Eventos
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            eventCategoryFilter = GUILayout.Toolbar(eventCategoryFilter, new string[] { "Todos", "Ship", "Loot", "Danger" });

            if (GUILayout.Button("➕ Añadir Nuevo Evento", GUILayout.Height(28)))
            {
                CreateNewEventDefinition();
            }

            EditorGUILayout.Space(2);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < database.events.Count; i++)
            {
                EventDefinition evt = database.events[i];
                if (evt == null) continue;

                if (eventCategoryFilter == 1 && evt.category != EventCategory.Ship) continue;
                if (eventCategoryFilter == 2 && evt.category != EventCategory.Loot) continue;
                if (eventCategoryFilter == 3 && evt.category != EventCategory.Danger) continue;

                bool isSelected = (i == selectedEventIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                if (GUILayout.Button($"[{evt.category}] {evt.eventId}", EditorStyles.label))
                {
                    selectedEventIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector del Evento Seleccionado
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedEventIndex >= 0 && selectedEventIndex < database.events.Count && database.events[selectedEventIndex] != null)
            {
                EventDefinition evt = database.events[selectedEventIndex];
                Undo.RecordObject(evt, "Modificar Evento");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"⚡ Evento: {evt.eventId} ({evt.category})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = evt;
                    EditorGUIUtility.PingObject(evt);
                }
                if (GUILayout.Button("🗑 Eliminar", GUILayout.Width(80)))
                {
                    if (EditorUtility.DisplayDialog("Eliminar Evento", $"¿Eliminar evento {evt.eventId}?", "Sí, Eliminar", "Cancelar"))
                    {
                        database.events.RemoveAt(selectedEventIndex);
                        selectedEventIndex = Mathf.Clamp(selectedEventIndex, 0, database.events.Count - 1);
                        EditorUtility.SetDirty(database);
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.EndScrollView();
                        EditorGUILayout.EndVertical();
                        EditorGUILayout.EndHorizontal();
                        return;
                    }
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Identidad
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("📋 Identidad y Claves de Localización:", EditorStyles.boldLabel);
                evt.eventId = EditorGUILayout.TextField("ID Evento", evt.eventId);
                evt.category = (EventCategory)EditorGUILayout.EnumPopup("Categoría", evt.category);
                evt.titleKey = EditorGUILayout.TextField("Clave Título", evt.titleKey);
                evt.descriptionKey = EditorGUILayout.TextField("Clave Descripción", evt.descriptionKey);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Reglas de Aparición
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎲 Condiciones de Aparición:", EditorStyles.boldLabel);
                evt.minTurn = EditorGUILayout.IntSlider("Turno Mínimo", evt.minTurn, 1, 20);
                evt.cooldownTurns = EditorGUILayout.IntSlider("Cooldown (Turnos)", evt.cooldownTurns, 0, 15);
                evt.weight = EditorGUILayout.Slider("Peso / Probabilidad", evt.weight, 0.1f, 5f);
                evt.minLivingCrew = EditorGUILayout.IntSlider("Mínimo Tripulantes Vivos", evt.minLivingCrew, 1, 5);
                evt.requiresBuiltRoom = EditorGUILayout.Toggle("Requiere Sala Construida", evt.requiresBuiltRoom);
                if (evt.requiresBuiltRoom)
                {
                    evt.requiredRoom = (RoomType)EditorGUILayout.EnumPopup("Sala Requerida", evt.requiredRoom);
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Opciones
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Decisiones y Opciones ({evt.options.Count}):", EditorStyles.boldLabel);
                if (GUILayout.Button("➕ Añadir Opción", GUILayout.Width(130)))
                {
                    evt.options.Add(new EventOption { labelKey = $"event.{evt.eventId}.opt{evt.options.Count + 1}.label" });
                }
                EditorGUILayout.EndHorizontal();

                for (int op = 0; op < evt.options.Count; op++)
                {
                    var opt = evt.options[op];
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField($"Opción #{op + 1}: {opt.labelKey}", EditorStyles.boldLabel);
                    if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                    {
                        evt.options.RemoveAt(op);
                        break;
                    }
                    EditorGUILayout.EndHorizontal();

                    opt.labelKey = EditorGUILayout.TextField("Clave Botón", opt.labelKey);
                    opt.requiredTrait = (TraitId)EditorGUILayout.EnumPopup("Rasgo Requerido", opt.requiredTrait);
                    opt.requiresFreeBed = EditorGUILayout.Toggle("Requiere Cama Libre", opt.requiresFreeBed);

                    // Desenlace por defecto
                    EditorGUILayout.LabelField("Efectos de Recursos por Defecto:", EditorStyles.miniBoldLabel);
                    opt.defaultOutcome.food = EditorGUILayout.IntField("Comida", opt.defaultOutcome.food);
                    opt.defaultOutcome.materials = EditorGUILayout.IntField("Materiales", opt.defaultOutcome.materials);
                    opt.defaultOutcome.integrity = EditorGUILayout.FloatField("Integridad", opt.defaultOutcome.integrity);
                    opt.defaultOutcome.groupMorale = EditorGUILayout.FloatField("Moral de Grupo", opt.defaultOutcome.groupMorale);
                    opt.defaultOutcome.recruit = EditorGUILayout.Toggle("Reclutar Superviviente", opt.defaultOutcome.recruit);

                    EditorGUILayout.EndVertical();
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(evt);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona un evento de la lista o crea uno nuevo.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // 7. RASGOS DE PERSONALIDAD (TRAITS)
        // -------------------------------------------------------------------------
        private void DrawTraitAssets()
        {
            if (database.traits == null) database.traits = new List<TraitDefinition>();

            EditorGUILayout.BeginHorizontal();

            // Columna Izquierda: Lista de Rasgos
            EditorGUILayout.BeginVertical(GUILayout.Width(250));
            if (GUILayout.Button("➕ Añadir Nuevo Rasgo", GUILayout.Height(30)))
            {
                CreateNewTraitDefinition();
            }

            EditorGUILayout.Space(2);
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll, GUILayout.Width(250));

            for (int i = 0; i < database.traits.Count; i++)
            {
                TraitDefinition trait = database.traits[i];
                if (trait == null) continue;

                bool isSelected = (i == selectedTraitAssetIndex);
                GUI.backgroundColor = isSelected ? new Color(0.3f, 0.6f, 0.9f, 1f) : Color.white;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                DrawSpriteThumbnail(trait.icon, 20, 20);
                if (GUILayout.Button($"{trait.displayName} ({trait.id})", EditorStyles.label))
                {
                    selectedTraitAssetIndex = i;
                }
                EditorGUILayout.EndHorizontal();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Inspector del Rasgo Seleccionado
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            if (selectedTraitAssetIndex >= 0 && selectedTraitAssetIndex < database.traits.Count && database.traits[selectedTraitAssetIndex] != null)
            {
                TraitDefinition trait = database.traits[selectedTraitAssetIndex];
                Undo.RecordObject(trait, "Modificar Rasgo");

                assetDetailScroll = EditorGUILayout.BeginScrollView(assetDetailScroll);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"🧬 Rasgo: {trait.displayName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("🔍 Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = trait;
                    EditorGUIUtility.PingObject(trait);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("🎨 Arte Sustituible (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(140));
                EditorGUILayout.LabelField("Icono del Rasgo:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(trait.icon, 48, 48);
                trait.icon = (Sprite)EditorGUILayout.ObjectField(trait.icon, typeof(Sprite), false, GUILayout.Width(120));
                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("Color Representativo:", EditorStyles.miniBoldLabel);
                trait.color = EditorGUILayout.ColorField(trait.color);
                EditorGUILayout.HelpBox("Color con el que se destaca este rasgo en carnets y notificaciones.", MessageType.None);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Identidad
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("📋 Identidad y Textos:", EditorStyles.boldLabel);
                trait.displayName = EditorGUILayout.TextField("Nombre Visible", trait.displayName);
                trait.id = (TraitId)EditorGUILayout.EnumPopup("Identificador de Rasgo", trait.id);
                trait.description = EditorGUILayout.TextField("Descripción", trait.description);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndScrollView();

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(trait);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona un rasgo de la lista izquierda.", MessageType.Info);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        // -------------------------------------------------------------------------
        // CREADORES DINÁMICOS DE ASSETS
        // -------------------------------------------------------------------------
        private void CreateNewCrewMember()
        {
            CrewDefinition newCrew = ScriptableObject.CreateInstance<CrewDefinition>();
            newCrew.crewName = "Nuevo";
            newCrew.surname = "Tripulante";
            newCrew.strength = 3;
            newCrew.intelligence = 3;
            newCrew.faith = 3;
            newCrew.maxHealth = 100;
            newCrew.placeholderColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.4f, 0.7f, 0.7f, 0.9f);

            string dir = "Assets/Data/Crew";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/Crew_Nuevo.asset");
            AssetDatabase.CreateAsset(newCrew, path);
            AssetDatabase.SaveAssets();

            database.crew.Add(newCrew);
            selectedCrewIndex = database.crew.Count - 1;
            EditorUtility.SetDirty(database);
            Debug.Log($"[ShiftingWinds] Creado nuevo tripulante en {path}");
        }

        private void CreateNewRoomDefinition(bool buildable)
        {
            RoomDefinition newRoom = ScriptableObject.CreateInstance<RoomDefinition>();
            newRoom.displayName = "Nueva Sala";
            newRoom.shortLabel = "N";
            newRoom.type = RoomType.Workshop;
            newRoom.workSlots = 2;
            newRoom.buildCost = 15;
            newRoom.buildable = buildable;
            newRoom.placeholderColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.4f, 0.6f, 0.6f, 0.8f);

            string dir = "Assets/Data/Rooms";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/Room_Nueva.asset");
            AssetDatabase.CreateAsset(newRoom, path);
            AssetDatabase.SaveAssets();

            if (buildable)
                database.buildableRooms.Add(newRoom);
            else
                database.startingRooms.Add(newRoom);

            selectedRoomIndex = (buildable ? database.buildableRooms.Count : database.startingRooms.Count) - 1;
            EditorUtility.SetDirty(database);
            Debug.Log($"[ShiftingWinds] Creada nueva sala en {path}");
        }

        private void CreateNewBiomeDefinition()
        {
            BiomeDefinition newBiome = ScriptableObject.CreateInstance<BiomeDefinition>();
            newBiome.displayName = "Nuevo Bioma";
            newBiome.biomeId = "nuevo_bioma";
            newBiome.category = BiomeCategory.Forest;
            newBiome.ambientColor = UnityEngine.Random.ColorHSV(0f, 1f, 0.4f, 0.7f, 0.5f, 0.8f);
            newBiome.groundColor = new Color(0.2f, 0.2f, 0.2f, 1f);

            string dir = "Assets/Data/Biomes";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/Biome_Nuevo.asset");
            AssetDatabase.CreateAsset(newBiome, path);
            AssetDatabase.SaveAssets();

            database.biomes.Add(newBiome);
            selectedBiomeAssetIndex = database.biomes.Count - 1;
            EditorUtility.SetDirty(database);
            Debug.Log($"[ShiftingWinds] Creado nuevo bioma en {path}");
        }

        private void CreateNewEventDefinition()
        {
            EventDefinition newEvent = ScriptableObject.CreateInstance<EventDefinition>();
            newEvent.eventId = "nuevo_evento";
            newEvent.category = EventCategory.Ship;
            newEvent.titleKey = "event.nuevo.title";
            newEvent.descriptionKey = "event.nuevo.desc";
            newEvent.minTurn = 1;
            newEvent.cooldownTurns = 4;
            newEvent.weight = 1f;
            newEvent.minLivingCrew = 1;
            newEvent.options = new List<EventOption>
            {
                new EventOption { labelKey = "event.nuevo.opt1.label" }
            };

            string dir = "Assets/Data/Events";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/Event_Nuevo.asset");
            AssetDatabase.CreateAsset(newEvent, path);
            AssetDatabase.SaveAssets();

            database.events.Add(newEvent);
            selectedEventIndex = database.events.Count - 1;
            EditorUtility.SetDirty(database);
            Debug.Log($"[ShiftingWinds] Creado nuevo evento en {path}");
        }

        private void CreateNewTraitDefinition()
        {
            TraitDefinition newTrait = ScriptableObject.CreateInstance<TraitDefinition>();
            newTrait.displayName = "Nuevo Rasgo";
            newTrait.id = TraitId.None;
            newTrait.description = "Descripción del nuevo rasgo.";
            newTrait.color = UnityEngine.Random.ColorHSV(0f, 1f, 0.5f, 0.8f, 0.7f, 0.9f);

            string dir = "Assets/Data/Traits";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/Trait_Nuevo.asset");
            AssetDatabase.CreateAsset(newTrait, path);
            AssetDatabase.SaveAssets();

            database.traits.Add(newTrait);
            selectedTraitAssetIndex = database.traits.Count - 1;
            EditorUtility.SetDirty(database);
            Debug.Log($"[ShiftingWinds] Creado nuevo rasgo en {path}");
        }
"""

char_impl = """
        // =========================================================================
        // PESTAÑA 3: PERSONAJES Y ARTE MODULAR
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
            EditorGUILayout.LabelField("👤 Catálogo de Arte Modular de Personajes", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Diseñado para que los artistas sustituyan el arte procedural por sprites finales 2D sin tocar código.\\n" +
                "Arrastra los sprites directamente a los slots de 'Retrato' (128x128) y 'Cuerpo Completo' (64x96). Si un slot está vacío, el juego genera arte procedural estilizado.",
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

save_all_impl = """
        private void SaveAll()
        {
            if (database != null) EditorUtility.SetDirty(database);
            if (config != null) EditorUtility.SetDirty(config);
            if (localization != null) EditorUtility.SetDirty(localization);
            if (charLib != null) EditorUtility.SetDirty(charLib);

            if (database != null)
            {
                if (database.crew != null)
                    foreach (var c in database.crew) if (c != null) EditorUtility.SetDirty(c);
                if (database.startingRooms != null)
                    foreach (var r in database.startingRooms) if (r != null) EditorUtility.SetDirty(r);
                if (database.buildableRooms != null)
                    foreach (var r in database.buildableRooms) if (r != null) EditorUtility.SetDirty(r);
                if (database.biomes != null)
                    foreach (var b in database.biomes) if (b != null) EditorUtility.SetDirty(b);
                if (database.mapNodes != null)
                    foreach (var n in database.mapNodes) if (n != null) EditorUtility.SetDirty(n);
                if (database.events != null)
                    foreach (var e in database.events) if (e != null) EditorUtility.SetDirty(e);
                if (database.traits != null)
                    foreach (var t in database.traits) if (t != null) EditorUtility.SetDirty(t);
                if (database.windPatterns != null)
                    foreach (var w in database.windPatterns) if (w != null) EditorUtility.SetDirty(w);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ShiftingWinds] Todos los cambios y assets guardados correctamente en disco!");
        }
"""

full_code = (
    header_code +
    canvas_code +
    wind_code +
    asset_manager_impl +
    char_impl +
    economy_code +
    loc_code +
    helpers_code +
    save_all_impl +
    "\n    }\n}\n"
)

with open("Assets/Editor/MapVisualEditorWindow.cs", "w", encoding="utf-8") as f:
    f.write(full_code)

print("Successfully generated complete unified MapVisualEditorWindow.cs!")
