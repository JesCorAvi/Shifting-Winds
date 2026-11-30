using System;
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
        [MenuItem("Shifting Winds/Shifting Winds Studio (Centro de Control) %#w", priority = 0)]
        public static void Open()
        {
            MapVisualEditorWindow window = GetWindow<MapVisualEditorWindow>("Shifting Winds Studio", true);
            window.minSize = new Vector2(1050f, 680f);
            window.Show();
        }

        [MenuItem("Shifting Winds/Shifting Winds Studio (Acceso a Assets) %#a", priority = 1)]
        public static void OpenAssetManager()
        {
            MapVisualEditorWindow window = GetWindow<MapVisualEditorWindow>("Shifting Winds Studio", true);
            window.minSize = new Vector2(1050f, 680f);
            window.activeTab = 2; // Pestaña del Gestor Global de Assets
            window.Show();
        }

        private int activeTab = 0;
        private readonly string[] tabLabels = new string[]
        {
            "Canvas del Mapa (Drag & Drop)",
            "Vientos y Rutas",
            "Gestor Global de Assets",
            "Economía y Balance",
            "Traducciones (EN / ES)"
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
            "Nave y Fondos",
            "Fauna y Pesca",
            "Partes de Personajes",
            "Salas del Barco",
            "Biomas y Paisajes",
            "Nodos del Mapa",
            "Eventos y Encuentros",
            "Rasgos de Personajes"
        };
        private Vector2 assetMasterScroll;
        private Vector2 assetDetailScroll;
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
            "Peinados",
            "Ojos",
            "Cejas",
            "Ropa Arriba",
            "Ropa Abajo",
            "Cuerpo Base",
            "Paletas y Nombres"
        };
        private Vector2 charScroll;
        private CrewAppearance editorPreviewApp = new CrewAppearance();
        private int charPreviewMode = 0;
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
                PrototypeSetup.SetupPrototype();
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
                    PrototypeSetup.SetupPrototype();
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
                    DrawEconomyTab();
                    break;
                case 4:
                    DrawLocalizationTab();
                    break;
            }
        }

        private void DrawHeaderToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            activeTab = GUILayout.Toolbar(activeTab, tabLabels, EditorStyles.toolbarButton, GUILayout.Height(26));

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Guardar Todo", EditorStyles.toolbarButton))
            {
                SaveAll();
            }

            if (GUILayout.Button("Recargar", EditorStyles.toolbarButton))
            {
                LoadAssets();
            }

            EditorGUILayout.EndHorizontal();
        }
private void DrawMapCanvasTab()
        {
            EditorGUILayout.BeginHorizontal();

            // Lado Izquierdo: Canvas interactivo del mapa
            Rect leftArea = EditorGUILayout.BeginVertical(GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            DrawMapCanvasControls();
            DrawInteractiveCanvas(leftArea);
            EditorGUILayout.EndVertical();

            // Separador vertical
            GUILayout.Box("", GUILayout.Width(2), GUILayout.ExpandHeight(true));

            // Lado Derecho: Inspector del nodo seleccionado
            EditorGUILayout.BeginVertical(GUILayout.Width(360f), GUILayout.ExpandHeight(true));
            DrawNodeInspectorPanel();
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawMapCanvasControls()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

            GUILayout.Label("Patrón de viento visible:", EditorStyles.boldLabel, GUILayout.Width(170));
            if (database.windPatterns != null && database.windPatterns.Count > 0)
            {
                string[] patternNames = database.windPatterns
                    .Select((p, idx) => p != null ? $"[{idx + 1}] {p.patternName}" : $"[{idx + 1}] Sin asignar")
                    .ToArray();
                activePatternIndex = EditorGUILayout.Popup(activePatternIndex, patternNames, GUILayout.Width(260));
            }

            GUILayout.Space(15);
            snapToGrid = GUILayout.Toggle(snapToGrid, "Ajustar a cuadrícula (10px)", GUILayout.Width(200));

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("+ Crear Nodo", GUILayout.Width(110)))
            {
                CreateNewNode(Vector2.zero);
            }

            if (GUILayout.Button("Centrar Nodos", GUILayout.Width(110)))
            {
                selectedNodeIndex = -1;
                Repaint();
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawInteractiveCanvas(Rect containerRect)
        {
            Rect canvasRect = GUILayoutUtility.GetRect(
                InGameCanvasWidth + CanvasPadding * 2f,
                InGameCanvasHeight + CanvasPadding * 2f,
                GUILayout.ExpandWidth(true),
                GUILayout.ExpandHeight(true));

            // Fondo del canvas táctico
            EditorGUI.DrawRect(canvasRect, new Color(0.06f, 0.09f, 0.13f, 1f));

            // Centro del canvas
            Vector2 canvasCenter = canvasRect.center;

            // Marco del área jugable exacta (820x500)
            Rect playableBounds = new Rect(
                canvasCenter.x - InGameCanvasWidth * 0.5f,
                canvasCenter.y - InGameCanvasHeight * 0.5f,
                InGameCanvasWidth,
                InGameCanvasHeight);

            Handles.DrawSolidRectangleWithOutline(
                playableBounds,
                new Color(0.08f, 0.12f, 0.17f, 0.85f),
                new Color(0.35f, 0.55f, 0.75f, 0.4f));

            // Ejes coordenados (0,0)
            Handles.color = new Color(0.3f, 0.45f, 0.6f, 0.25f);
            Handles.DrawLine(new Vector3(playableBounds.xMin, canvasCenter.y, 0), new Vector3(playableBounds.xMax, canvasCenter.y, 0));
            Handles.DrawLine(new Vector3(canvasCenter.x, playableBounds.yMin, 0), new Vector3(canvasCenter.x, playableBounds.yMax, 0));

            // Dibujar rejilla suave
            DrawCanvasGrid(canvasCenter, playableBounds);

            // 1. Dibujar líneas de conexión del viento activo con galones
            DrawWindConnectionsOnCanvas(canvasCenter);

            // 2. Dibujar nodos interactivos
            DrawNodesOnCanvas(canvasCenter);

            // 3. Procesar eventos de ratón (Click y Drag and Drop)
            HandleCanvasMouseEvents(canvasRect, canvasCenter);
        }

        private void DrawCanvasGrid(Vector2 center, Rect bounds)
        {
            Handles.color = new Color(0.2f, 0.3f, 0.4f, 0.15f);
            const float step = 50f;

            for (float x = center.x + step; x < bounds.xMax; x += step)
                Handles.DrawLine(new Vector3(x, bounds.yMin, 0), new Vector3(x, bounds.yMax, 0));
            for (float x = center.x - step; x > bounds.xMin; x -= step)
                Handles.DrawLine(new Vector3(x, bounds.yMin, 0), new Vector3(x, bounds.yMax, 0));

            for (float y = center.y + step; y < bounds.yMax; y += step)
                Handles.DrawLine(new Vector3(bounds.xMin, y, 0), new Vector3(bounds.xMax, y, 0));
            for (float y = center.y - step; y > bounds.yMin; y -= step)
                Handles.DrawLine(new Vector3(bounds.xMin, y, 0), new Vector3(bounds.xMax, y, 0));
        }

        private Vector2 NodeToCanvasPos(Vector2 nodeMapPos, Vector2 canvasCenter)
        {
            // En el juego: X va a la derecha (+), Y va hacia arriba (+)
            // En GUI: Y va hacia abajo (+)
            return new Vector2(
                canvasCenter.x + nodeMapPos.x,
                canvasCenter.y - nodeMapPos.y);
        }

        private Vector2 CanvasToNodePos(Vector2 canvasPos, Vector2 canvasCenter)
        {
            return new Vector2(
                canvasPos.x - canvasCenter.x,
                canvasCenter.y - canvasPos.y);
        }

        private void DrawWindConnectionsOnCanvas(Vector2 canvasCenter)
        {
            if (database.windPatterns == null || activePatternIndex < 0 || activePatternIndex >= database.windPatterns.Count)
                return;

            WindPatternDefinition pattern = database.windPatterns[activePatternIndex];
            if (pattern == null || pattern.connections == null)
                return;

            List<MapNodeDefinition> nodes = database.mapNodes;
            if (nodes == null)
                return;

            foreach (WindConnection conn in pattern.connections)
            {
                if (conn == null || conn.fromNodeIndex < 0 || conn.fromNodeIndex >= nodes.Count ||
                    conn.toNodeIndex < 0 || conn.toNodeIndex >= nodes.Count)
                    continue;

                MapNodeDefinition fromNode = nodes[conn.fromNodeIndex];
                MapNodeDefinition toNode = nodes[conn.toNodeIndex];
                if (fromNode == null || toNode == null)
                    continue;

                Vector2 pFrom = NodeToCanvasPos(fromNode.mapPosition, canvasCenter);
                Vector2 pTo = NodeToCanvasPos(toNode.mapPosition, canvasCenter);
                Vector2 delta = pTo - pFrom;
                float dist = delta.magnitude;
                if (dist < 10f)
                    continue;

                Vector2 dir = delta.normalized;
                Vector2 normal = new Vector2(-dir.y, dir.x);

                Color lineColor = conn.isFavorable
                    ? new Color(0.95f, 0.72f, 0.20f, 0.85f) // Favorable: oro
                    : (conn.turnsModifier > 0
                        ? new Color(0.85f, 0.35f, 0.35f, 0.85f) // Lento / Desfavorable
                        : new Color(0.45f, 0.70f, 0.90f, 0.70f)); // Normal: cian

                // Línea principal
                Handles.color = lineColor;
                Handles.DrawAAPolyLine(3.5f, new Vector3(pFrom.x, pFrom.y, 0), new Vector3(pTo.x, pTo.y, 0));

                // Dibujar galones / flechas a lo largo de la línea según la distancia
                int chevronCount = dist > 180f ? 3 : (dist > 90f ? 2 : 1);
                for (int c = 1; c <= chevronCount; c++)
                {
                    float t = (float)c / (chevronCount + 1);
                    Vector2 tip = pFrom + delta * t;
                    const float chSize = 9f;
                    Vector2 arm1 = tip - dir * chSize + normal * (chSize * 0.7f);
                    Vector2 arm2 = tip - dir * chSize - normal * (chSize * 0.7f);

                    Handles.color = lineColor;
                    Handles.DrawAAPolyLine(3.5f, new Vector3(arm1.x, arm1.y, 0), new Vector3(tip.x, tip.y, 0), new Vector3(arm2.x, arm2.y, 0));
                }
            }
        }

        private void DrawNodesOnCanvas(Vector2 canvasCenter)
        {
            List<MapNodeDefinition> nodes = database.mapNodes;
            if (nodes == null)
                return;

            const float radius = 22f;

            for (int i = 0; i < nodes.Count; i++)
            {
                MapNodeDefinition node = nodes[i];
                if (node == null)
                    continue;

                Vector2 pos = NodeToCanvasPos(node.mapPosition, canvasCenter);
                bool isSelected = (i == selectedNodeIndex);
                Color nodeColor = node.EffectiveColor;

                // Anillo de selección
                if (isSelected)
                {
                    Handles.color = new Color(0.35f, 0.85f, 1f, 0.9f);
                    Handles.DrawWireDisc(pos, Vector3.forward, radius + 5f, 3.5f);
                }

                // Círculo del nodo
                Handles.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
                Handles.DrawSolidDisc(pos, Vector3.forward, radius);

                Handles.color = isSelected ? Color.white : nodeColor;
                Handles.DrawWireDisc(pos, Vector3.forward, radius, 2.5f);

                // Dibujar sprite o símbolo en el centro
                Sprite icon = node.EffectiveIcon;
                if (icon != null && icon.texture != null)
                {
                    Rect iconRect = new Rect(pos.x - 13f, pos.y - 13f, 26f, 26f);
                    EditorGUI.DrawTextureTransparent(iconRect, icon.texture, ScaleMode.ScaleToFit);
                }
                else
                {
                    string symbol = GameUIController.GetBiomeSymbol(node.biome);
                    GUIStyle symbolStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        fontSize = 16,
                        normal = { textColor = Color.white }
                    };
                    GUI.Label(new Rect(pos.x - 14f, pos.y - 12f, 28f, 24f), symbol, symbolStyle);
                }

                // Chapa con número de nodo
                Rect badgeRect = new Rect(pos.x + 8f, pos.y + 6f, 18f, 18f);
                Handles.color = new Color(0.12f, 0.18f, 0.26f, 1f);
                Handles.DrawSolidDisc(badgeRect.center, Vector3.forward, 9f);
                Handles.color = new Color(1f, 1f, 1f, 0.6f);
                Handles.DrawWireDisc(badgeRect.center, Vector3.forward, 9f, 1.2f);

                GUIStyle badgeStyle = new GUIStyle(EditorStyles.miniBoldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 10,
                    normal = { textColor = Color.white }
                };
                GUI.Label(badgeRect, i.ToString(), badgeStyle);

                // Etiqueta con el nombre debajo
                GUIStyle nameStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.UpperCenter,
                    normal = { textColor = isSelected ? Color.yellow : new Color(0.85f, 0.9f, 0.95f, 0.9f) },
                    fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal
                };
                string displayName = string.IsNullOrEmpty(node.displayName) ? node.nodeId : node.displayName;
                GUI.Label(new Rect(pos.x - 70f, pos.y + radius + 4f, 140f, 18f), displayName, nameStyle);
            }
        }

        private void HandleCanvasMouseEvents(Rect canvasRect, Vector2 canvasCenter)
        {
            Event evt = Event.current;
            Vector2 mousePos = evt.mousePosition;

            if (!canvasRect.Contains(mousePos))
                return;

            List<MapNodeDefinition> nodes = database.mapNodes;
            if (nodes == null)
                return;

            const float clickRadius = 24f;

            switch (evt.type)
            {
                case EventType.MouseDown:
                    if (evt.button == 0) // Click izquierdo
                    {
                        int clickedIndex = -1;
                        for (int i = nodes.Count - 1; i >= 0; i--)
                        {
                            if (nodes[i] == null) continue;
                            Vector2 nodeCanvasPos = NodeToCanvasPos(nodes[i].mapPosition, canvasCenter);
                            if (Vector2.Distance(mousePos, nodeCanvasPos) <= clickRadius)
                            {
                                clickedIndex = i;
                                break;
                            }
                        }

                        if (clickedIndex >= 0)
                        {
                            selectedNodeIndex = clickedIndex;
                            isDraggingNode = true;
                            dragStartMousePos = mousePos;
                            dragStartNodePos = nodes[clickedIndex].mapPosition;
                            Undo.RecordObject(nodes[clickedIndex], "Mover Nodo");
                            evt.Use();
                            GUI.FocusControl(null);
                        }
                        else
                        {
                            selectedNodeIndex = -1;
                            evt.Use();
                            GUI.FocusControl(null);
                        }
                    }
                    else if (evt.button == 1) // Click derecho: Menú contextual
                    {
                        int rightClickedNode = -1;
                        for (int i = nodes.Count - 1; i >= 0; i--)
                        {
                            if (nodes[i] == null) continue;
                            Vector2 nodeCanvasPos = NodeToCanvasPos(nodes[i].mapPosition, canvasCenter);
                            if (Vector2.Distance(mousePos, nodeCanvasPos) <= clickRadius)
                            {
                                rightClickedNode = i;
                                break;
                            }
                        }

                        Vector2 worldMapCoord = CanvasToNodePos(mousePos, canvasCenter);
                        GenericMenu menu = new GenericMenu();

                        if (rightClickedNode >= 0)
                        {
                            selectedNodeIndex = rightClickedNode;
                            MapNodeDefinition targetNode = nodes[rightClickedNode];
                            menu.AddItem(new GUIContent($"Nodo #{rightClickedNode}: {targetNode.displayName}"), false, () => { });
                            menu.AddSeparator("");
                            menu.AddItem(new GUIContent("Centrar posición a (0,0)"), false, () =>
                            {
                                Undo.RecordObject(targetNode, "Centrar Nodo");
                                targetNode.mapPosition = Vector2.zero;
                                EditorUtility.SetDirty(targetNode);
                            });
                            menu.AddItem(new GUIContent("Eliminar este nodo"), false, () => DeleteNode(rightClickedNode));
                        }
                        else
                        {
                            menu.AddItem(new GUIContent("+ Crear nuevo nodo aquí"), false, () => CreateNewNode(worldMapCoord));
                        }

                        menu.ShowAsContext();
                        evt.Use();
                    }
                    break;

                case EventType.MouseDrag:
                    if (isDraggingNode && selectedNodeIndex >= 0 && selectedNodeIndex < nodes.Count && evt.button == 0)
                    {
                        MapNodeDefinition draggingNode = nodes[selectedNodeIndex];
                        if (draggingNode != null)
                        {
                            Vector2 currentWorldPos = CanvasToNodePos(mousePos, canvasCenter);
                            if (snapToGrid)
                            {
                                currentWorldPos.x = Mathf.Round(currentWorldPos.x / 10f) * 10f;
                                currentWorldPos.y = Mathf.Round(currentWorldPos.y / 10f) * 10f;
                            }

                            // Limitar a los límites jugables con margen
                            currentWorldPos.x = Mathf.Clamp(currentWorldPos.x, -InGameCanvasWidth * 0.5f + 25f, InGameCanvasWidth * 0.5f - 25f);
                            currentWorldPos.y = Mathf.Clamp(currentWorldPos.y, -InGameCanvasHeight * 0.5f + 25f, InGameCanvasHeight * 0.5f - 25f);

                            draggingNode.mapPosition = currentWorldPos;
                            EditorUtility.SetDirty(draggingNode);
                            Repaint();
                        }
                        evt.Use();
                    }
                    break;

                case EventType.MouseUp:
                    if (isDraggingNode && evt.button == 0)
                    {
                        isDraggingNode = false;
                        evt.Use();
                    }
                    break;
            }
        }

        // =========================================================================
        // INSPECTOR LATERAL DEL NODO
        // =========================================================================
        private void DrawNodeInspectorPanel()
        {
            EditorGUILayout.LabelField("Inspector de Nodo", EditorStyles.boldLabel);
            EditorGUILayout.Space(2);

            List<MapNodeDefinition> nodes = database.mapNodes;
            if (nodes == null || selectedNodeIndex < 0 || selectedNodeIndex >= nodes.Count)
            {
                EditorGUILayout.HelpBox(
                    "Selecciona un nodo en el canvas haciendo clic sobre él, o pulsa '+ Crear Nodo'.\n\n" +
                    "• Haz clic y arrastra con el ratón para mover cualquier nodo libremente.\n" +
                    "• Clic derecho en el canvas para abrir el menú contextual.",
                    MessageType.Info);
                return;
            }

            MapNodeDefinition node = nodes[selectedNodeIndex];
            if (node == null)
            {
                EditorGUILayout.HelpBox("El nodo seleccionado es nulo o fue eliminado.", MessageType.Warning);
                return;
            }

            Undo.RecordObject(node, "Modificar Nodo");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Cabecera del nodo con badge de color
            EditorGUILayout.BeginHorizontal();
            Color prevColor = GUI.color;
            GUI.color = node.EffectiveColor;
            GUILayout.Box("", GUILayout.Width(22), GUILayout.Height(22));
            GUI.color = prevColor;
            EditorGUILayout.LabelField($"Nodo #{selectedNodeIndex}: {node.displayName}", EditorStyles.boldLabel);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6);

            // Identidad
            node.nodeId = EditorGUILayout.TextField("ID Interno", node.nodeId);
            node.displayName = EditorGUILayout.TextField("Nombre Visible", node.displayName);
            EditorGUILayout.LabelField("Descripción narrativa:");
            node.description = EditorGUILayout.TextArea(node.description, GUILayout.Height(46));

            EditorGUILayout.Space(6);

            // Bioma asociado
            EditorGUILayout.LabelField("Bioma y Atmósfera", EditorStyles.boldLabel);
            node.biome = (BiomeDefinition)EditorGUILayout.ObjectField("Bioma", node.biome, typeof(BiomeDefinition), false);

            if (node.biome != null)
            {
                EditorGUILayout.HelpBox($"Bioma actual: {node.biome.displayName} ({node.biome.category})\nExpedición base: {node.biome.defaultExpeditionTurns} turnos | Peligro: {node.biome.dangerChance * 100f:F0}%", MessageType.None);
            }

            EditorGUILayout.Space(6);

            // Coordenadas
            EditorGUILayout.LabelField("Posición en el Mapa (Canvas)", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            node.mapPosition.x = EditorGUILayout.FloatField("X", node.mapPosition.x);
            node.mapPosition.y = EditorGUILayout.FloatField("Y", node.mapPosition.y);
            EditorGUILayout.EndHorizontal();

            node.mapPosition.x = EditorGUILayout.Slider("Deslizador X", node.mapPosition.x, -InGameCanvasWidth * 0.5f + 25f, InGameCanvasWidth * 0.5f - 25f);
            node.mapPosition.y = EditorGUILayout.Slider("Deslizador Y", node.mapPosition.y, -InGameCanvasHeight * 0.5f + 25f, InGameCanvasHeight * 0.5f - 25f);

            EditorGUILayout.Space(6);

            // Botín y expedición
            EditorGUILayout.LabelField("Botín e Incursión (0 = usa bioma)", EditorStyles.boldLabel);
            node.lootFood = EditorGUILayout.IntSlider("Comida extra", node.lootFood, 0, 30);
            node.lootMaterials = EditorGUILayout.IntSlider("Materiales extra", node.lootMaterials, 0, 30);
            node.maxLootCharges = EditorGUILayout.IntSlider("Cargas de botín", node.maxLootCharges, 0, 5);
            node.replenishTurns = EditorGUILayout.IntSlider("Turnos de recarga", node.replenishTurns, 1, 15);
            node.customExpeditionTurns = EditorGUILayout.IntSlider("Turnos expedición (0=bioma)", node.customExpeditionTurns, 0, 5);

            EditorGUILayout.Space(6);

            // Arte y sustituciones
            EditorGUILayout.LabelField("Arte Sustituible (Artistas)", EditorStyles.boldLabel);
            node.icon = (Sprite)EditorGUILayout.ObjectField("Icono exclusivo", node.icon, typeof(Sprite), false);
            node.uniqueArtworkOverride = (Sprite)EditorGUILayout.ObjectField("Fondo/Arte exclusivo", node.uniqueArtworkOverride, typeof(Sprite), false);
            node.placeholderColor = EditorGUILayout.ColorField("Color placeholder", node.placeholderColor);

            EditorGUILayout.Space(10);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Ping Asset"))
            {
                Selection.activeObject = node;
                EditorGUIUtility.PingObject(node);
            }

            GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
            if (GUILayout.Button("Eliminar Nodo"))
            {
                if (EditorUtility.DisplayDialog("Eliminar Nodo", $"¿Estás seguro de eliminar el nodo #{selectedNodeIndex} ({node.displayName})?", "Sí, eliminar", "Cancelar"))
                {
                    DeleteNode(selectedNodeIndex);
                }
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(node);
            }
        }

        // =========================================================================
        // PESTAÑA 1: DISEÑADOR DE VIENTOS Y CONEXIONES
        // =========================================================================
        private void DrawWindPatternsTab()
        {
            if (database.windPatterns == null || database.windPatterns.Count == 0)
            {
                EditorGUILayout.HelpBox("No hay patrones de viento definidos.", MessageType.Warning);
                return;
            }

            EditorGUILayout.BeginHorizontal();

            // Selector de patrón
            string[] patternNames = database.windPatterns
                .Select((p, idx) => p != null ? $"Patrón {idx + 1}: {p.patternName}" : $"Patrón {idx + 1}")
                .ToArray();
            activePatternIndex = EditorGUILayout.Popup("Patrón de viento activo:", activePatternIndex, patternNames);

            if (GUILayout.Button("+ Nuevo Patrón", GUILayout.Width(130)))
            {
                CreateNewWindPattern();
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(6);

            WindPatternDefinition pattern = database.windPatterns[activePatternIndex];
            if (pattern == null)
                return;

            Undo.RecordObject(pattern, "Modificar Patrón de Viento");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            pattern.patternId = EditorGUILayout.TextField("ID del Patrón", pattern.patternId);
            pattern.patternName = EditorGUILayout.TextField("Nombre del Patrón", pattern.patternName);
            pattern.dramaticSubtitle = EditorGUILayout.TextField("Subtítulo Épico", pattern.dramaticSubtitle);
            pattern.visualWindAngle = EditorGUILayout.Slider("Ángulo visual del viento (°)", pattern.visualWindAngle, 0f, 360f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            // Herramienta de nueva conexión
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("+ Añadir Conexión Direccional", EditorStyles.boldLabel);

            List<MapNodeDefinition> nodes = database.mapNodes;
            if (nodes != null && nodes.Count > 1)
            {
                string[] nodeLabels = nodes
                    .Select((n, idx) => n != null ? $"[{idx}] {n.displayName}" : $"[{idx}] Vacío")
                    .ToArray();

                EditorGUILayout.BeginHorizontal();
                newConnFromIndex = EditorGUILayout.Popup("Desde (Origen)", newConnFromIndex, nodeLabels);
                newConnToIndex = EditorGUILayout.Popup("Hacia (Destino)", newConnToIndex, nodeLabels);
                EditorGUILayout.EndHorizontal();

                string[] favOptions = new string[] { "Viento Cruzado / Lento (+1 turno)", "Viento Normal (0 turnos)", "Viento a Favor / Rápido (-1 turno)" };
                int currentFavChoice = newConnFavorability == -1 ? 2 : (newConnFavorability == 1 ? 0 : 1);
                int newFavChoice = EditorGUILayout.Popup("Favorabilidad", currentFavChoice, favOptions);
                newConnFavorability = newFavChoice == 2 ? -1 : (newFavChoice == 0 ? 1 : 0);
                bool isFav = newFavChoice == 2;

                if (GUILayout.Button("Conectar Nodos con Flecha Direccional", GUILayout.Height(28)))
                {
                    if (newConnFromIndex != newConnToIndex)
                    {
                        if (pattern.connections == null)
                            pattern.connections = new List<WindConnection>();

                        pattern.connections.Add(new WindConnection(newConnFromIndex, newConnToIndex, isFav, newConnFavorability));
                        EditorUtility.SetDirty(pattern);
                    }
                }
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            // Lista interactiva de conexiones existentes
            EditorGUILayout.LabelField($"Conexiones del patrón ({pattern.connections?.Count ?? 0} corrientes activas):", EditorStyles.boldLabel);

            windScroll = EditorGUILayout.BeginScrollView(windScroll);
            if (pattern.connections != null)
            {
                for (int i = pattern.connections.Count - 1; i >= 0; i--)
                {
                    WindConnection conn = pattern.connections[i];
                    if (conn == null) continue;

                    string fromName = (nodes != null && conn.fromNodeIndex >= 0 && conn.fromNodeIndex < nodes.Count && nodes[conn.fromNodeIndex] != null)
                        ? nodes[conn.fromNodeIndex].displayName
                        : $"Nodo #{conn.fromNodeIndex}";

                    string toName = (nodes != null && conn.toNodeIndex >= 0 && conn.toNodeIndex < nodes.Count && nodes[conn.toNodeIndex] != null)
                        ? nodes[conn.toNodeIndex].displayName
                        : $"Nodo #{conn.toNodeIndex}";

                    EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

                    string favSymbol = conn.isFavorable ? "[A Favor]" : (conn.turnsModifier > 0 ? "[Lento]" : "[Normal]");
                    EditorGUILayout.LabelField($"#{i + 1}:  {fromName}   ──▶   {toName}    {favSymbol}", EditorStyles.boldLabel);

                    if (GUILayout.Button("⇄ Invertir", GUILayout.Width(75)))
                    {
                        int temp = conn.fromNodeIndex;
                        conn.fromNodeIndex = conn.toNodeIndex;
                        conn.toNodeIndex = temp;
                        EditorUtility.SetDirty(pattern);
                    }

                    GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
                    if (GUILayout.Button("Quitar", GUILayout.Width(65)))
                    {
                        pattern.connections.RemoveAt(i);
                        EditorUtility.SetDirty(pattern);
                    }
                    GUI.backgroundColor = Color.white;

                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndScrollView();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(pattern);
            }
        }

        // =========================================================================
        // PESTAÑA 2: PALETA DE BIOMAS Y ARTE (ARTISTAS)
        // =========================================================================
        
        // =========================================================================
        // PESTAÑA 2: GESTOR GLOBAL DE ASSETS (TODOS LOS ASSETS DEL JUEGO)
        // =========================================================================
        private void DrawGlobalAssetManagerTab()
        {
            EditorGUILayout.BeginVertical();

            EditorGUILayout.HelpBox(
                "GESTOR GLOBAL DE ASSETS: Visualiza, sustituye y configura en un solo lugar TODOS los assets del juego.\n" +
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
                    DrawFaunaAndFishingTab();
                    break;
                case 2:
                    DrawCharacterCustomizationTab();
                    break;
                case 3:
                    DrawRoomAssets();
                    break;
                case 4:
                    DrawBiomeAssets();
                    break;
                case 5:
                    DrawMapNodeAssets();
                    break;
                case 6:
                    DrawEventAssets();
                    break;
                case 7:
                    DrawTraitAssets();
                    break;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawSpriteThumbnail(Sprite sprite, float width = 64, float height = 64)
        {
            Rect r = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            EditorGUI.DrawRect(r, new Color(0.10f, 0.14f, 0.18f, 1f));

            if (sprite == null)
            {
                GUI.Label(r, "Sin Sprite", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            Texture2D preview = AssetPreview.GetAssetPreview(sprite);
            if (preview != null)
            {
                EditorGUI.DrawTextureTransparent(r, preview, ScaleMode.ScaleToFit);
            }
            else
            {
                // Si el preview aún se está generando de forma asíncrona, solicitamos repaint
                if (AssetPreview.IsLoadingAssetPreview(sprite.GetInstanceID()))
                {
                    Repaint();
                }

                // Fallback directo con coordenadas UV corregidas
                if (sprite.texture != null)
                {
                    Texture2D tex = sprite.texture;
                    Rect tr = sprite.rect;
                    Rect uv = new Rect(
                        tr.x / Mathf.Max(1f, tex.width),
                        tr.y / Mathf.Max(1f, tex.height),
                        tr.width / Mathf.Max(1f, tex.width),
                        tr.height / Mathf.Max(1f, tex.height)
                    );
                    GUI.DrawTextureWithTexCoords(r, tex, uv, true);
                }
                else
                {
                    Texture2D mini = AssetPreview.GetMiniThumbnail(sprite);
                    if (mini != null)
                    {
                        GUI.DrawTexture(r, mini, ScaleMode.ScaleToFit);
                    }
                    else
                    {
                        GUI.Label(r, "Cargando...", EditorStyles.centeredGreyMiniLabel);
                    }
                }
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
                EditorGUILayout.LabelField($"Textura: {spriteRef.rect.width:F0}x{spriteRef.rect.height:F0} px | Formato: {spriteRef.texture.format}", EditorStyles.miniLabel);
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(180)))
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
            EditorGUILayout.LabelField("Visuales Principales de la Nave y Entorno General", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Sustituye aquí el arte de la nave voladora, cielo, efectos visuales y fanfarrias de audio de todo el juego.", MessageType.None);
            EditorGUILayout.Space(4);

            Undo.RecordObject(database, "Modificar Assets de Nave y Entorno");

            // 1. Barco volador (En vuelo - Corte Interior)
            DrawAssetCard("Casco del Barco Volador (Corte Interior / En Vuelo)",
                "Sprite principal de la nave cuando surca los cielos y los tripulantes caminan por sus salas interiores.",
                ref database.shipHullSprite, 180, 80);

            // 1b. Casco exterior en perspectiva con cubierta ovalada (Zoom Máximo)
            DrawAssetCard("Casco Exterior con Cubierta Ovalada (Zoom Máximo / Perspectiva)",
                "Sprite del casco exterior cerrado visto en perspectiva mostrando la cubierta superior plana ovalada (según boceto de zoom alejado).",
                ref database.shipPerspectiveHullSprite, 180, 80);

            // 1c. Mástiles y soportes en perspectiva (Zoom Máximo)
            DrawAssetCard("Mástiles y Soportes en Perspectiva (Zoom Máximo)",
                "Sprite de los soportes y mástiles en perspectiva que conectan la cubierta ovalada con la estructura superior.",
                ref database.shipPerspectiveMastsSprite, 180, 80);

            // 1d. Cubierta exterior clásica de navegación (Modo exterior sin rayos X)
            DrawAssetCard("Casco Exterior Clásico (Modo Lateral Plano)",
                "Sprite alternativo del casco exterior plano con ojos de buey que cubre las salas cuando el jugador aleja la cámara.",
                ref database.shipExteriorCoverSprite, 180, 80);

            // 1e. Capas de perspectiva 2.5D desacopladas (Globo y Casco Interior)
            DrawAssetCard("Globo Superior del Dirigible (Ajuste de Perspectiva)",
                "Sprite del globo superior aislado para permitir el descenso en perspectiva picada (tilt down) al ver la cubierta.",
                ref database.shipBalloonSprite, 180, 80);

            DrawAssetCard("Casco Interior en Corte (Compresión 3D)",
                "Sprite del corte interior que se comprime verticalmente simulando giro tridimensional antes de ocultarse.",
                ref database.shipInteriorHullSprite, 180, 80);

            // 1f. Suelo en Vuelo Exterior y Sombra a Gran Altitud
            DrawAssetCard("Terreno Aéreo en Vuelo (Scrolling Ground)",
                "Textura panorámica de suelo vista desde las alturas que entra desde abajo con movimiento continuo en Exterior Flight Mode.",
                ref database.flightGroundAerialSprite, 180, 80);

            DrawAssetCard("Sombra Proyectada del Dirigible en Tierra",
                "Sombra suave y difusa del dirigible proyectada sobre el suelo en movimiento, con balanceo según altitud.",
                ref database.shipGroundShadowSprite, 180, 80);

            // 2. Barco volador (Aterrizado / Fondeado)
            DrawAssetCard("Casco del Barco Aterrizado (En Tierra / Fondeado)",
                "Sprite del barco posado en el suelo con anclas y apoyos desplegados cuando llega a un asentamiento o ruina.",
                ref database.shipLandedSprite, 180, 80);

            // 3. Cielo general (Fondo Cielo Diurno)
            DrawAssetCard("Cielo Diurno Panorámico (Cielo)",
                "Textura de la bóveda celeste diurna (fondo_cielo_dia_2083x1000_v02).",
                ref database.skyDaySprite, 180, 80);

            // 3a. Astros y Bóveda Celeste (Sol, Luna y Estrellas)
            DrawAssetCard("Sol (Astro Diurno)",
                "Sprite del Sol con halo cálido. Si está vacío, se genera procedimentalmente en memoria.",
                ref database.sunSprite, 100, 100);

            DrawAssetCard("Luna (Astro Nocturno)",
                "Sprite de la Luna creciente con halo plateado. Si está vacío, se genera procedimentalmente en memoria.",
                ref database.moonSprite, 100, 100);

            DrawAssetCard("Fondo de Estrellas (Bóveda Nocturna)",
                "Fondo estrellado con estrellas de magnitud variable. Si está vacío, se genera procedimentalmente en memoria.",
                ref database.starfieldSprite, 180, 80);

            // 3b. Fondo Trasero (Océano, Montañas, Neblina)
            DrawAssetCard("Océano (Horizonte)",
                "Franja del mar al horizonte (oceano_v01).",
                ref database.oceanSprite, 180, 80);

            DrawAssetCard("Montaña 1 (Derecha)",
                "Relieve montañoso derecho (montaña_v01).",
                ref database.mountain1Sprite, 180, 80);

            DrawAssetCard("Montaña 2 (Centro)",
                "Relieve montañoso central (montaña_v02).",
                ref database.mountain2Sprite, 180, 80);

            DrawAssetCard("Montaña 3 (Izquierda)",
                "Relieve montañoso izquierdo (montaña_v03).",
                ref database.mountain3Sprite, 180, 80);

            DrawAssetCard("Neblina (Base)",
                "Capa de neblina suave en la base de las montañas (neblina_v01).",
                ref database.mistSprite, 180, 80);

            // 3c. Fondo Frontal (Pradera)
            DrawAssetCard("Pradera / Hierba y Arbustos (Frente)",
                "Capa de pradera en primer plano con parallax más rápido (fondo_tierra_lateral_hierba_v02).",
                ref database.groundPrairieSprite, 180, 80);

            DrawAssetCard("Sombra de Nubes en Suelo",
                "Sprite de sombra difusa achatada proyectada en la pradera.",
                ref database.cloudGroundShadowSprite, 180, 80);

            // 3d. Colección de Nubes Vivas y Tasas de Spawneo
            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("☁️ Sistema de Nubes Vivas y Tasas de Spawneo", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Controla aquí todas las categorías de nubes reales (Grandes, Medianas, Pequeñas, Débiles), sus sprites asignados y sus tasas relativas de spawneo.", MessageType.None);
            EditorGUILayout.Space(2);

            database.maxActiveClouds = EditorGUILayout.IntSlider("Nubes Activas Máximas (Cielo):", database.maxActiveClouds, 4, 30);
            database.maxActiveLowClouds = EditorGUILayout.IntSlider("Nubes Bajas (Modo Exterior):", database.maxActiveLowClouds, 2, 16);

            if (database.cloudCategories == null) database.cloudCategories = new List<CloudCategory>();

            EditorGUILayout.Space(4);
            for (int c = 0; c < database.cloudCategories.Count; c++)
            {
                CloudCategory cat = database.cloudCategories[c];
                if (cat == null) continue;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                cat.displayName = EditorGUILayout.TextField(cat.displayName, EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                EditorGUILayout.LabelField($"ID: {cat.categoryId}", EditorStyles.miniLabel, GUILayout.Width(80));
                EditorGUILayout.EndHorizontal();

                cat.spawnWeight = EditorGUILayout.Slider("Tasa de Spawneo:", cat.spawnWeight, 0.05f, 1f);

                EditorGUILayout.BeginHorizontal();
                cat.minSpeed = EditorGUILayout.FloatField("Vel Mín:", cat.minSpeed);
                cat.maxSpeed = EditorGUILayout.FloatField("Vel Máx:", cat.maxSpeed);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                cat.minScale = EditorGUILayout.FloatField("Escala Mín:", cat.minScale);
                cat.maxScale = EditorGUILayout.FloatField("Escala Máx:", cat.maxScale);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                cat.minAltitude = EditorGUILayout.FloatField("Altitud Mín:", cat.minAltitude);
                cat.maxAltitude = EditorGUILayout.FloatField("Altitud Máx:", cat.maxAltitude);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                cat.minOpacity = EditorGUILayout.Slider("Opacidad Mín:", cat.minOpacity, 0.1f, 1f);
                cat.maxOpacity = EditorGUILayout.Slider("Opacidad Máx:", cat.maxOpacity, 0.1f, 1f);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                cat.parallaxMult = EditorGUILayout.Slider("Parallax:", cat.parallaxMult, 0.05f, 1f);
                cat.isForeground = EditorGUILayout.Toggle("Primer Plano:", cat.isForeground);
                cat.allowInLowLayer = EditorGUILayout.Toggle("Apta Capa Baja:", cat.allowInLowLayer);
                EditorGUILayout.EndHorizontal();

                // Galería de sprites de esta categoría
                if (cat.sprites == null) cat.sprites = new List<Sprite>();
                EditorGUILayout.LabelField($"Sprites ({cat.sprites.Count}):", EditorStyles.miniBoldLabel);
                EditorGUILayout.BeginHorizontal();
                for (int s = 0; s < cat.sprites.Count; s++)
                {
                    EditorGUILayout.BeginVertical(GUILayout.Width(64));
                    DrawSpriteThumbnail(cat.sprites[s], 58, 32);
                    cat.sprites[s] = (Sprite)EditorGUILayout.ObjectField(cat.sprites[s], typeof(Sprite), false, GUILayout.Width(58));
                    if (GUILayout.Button("X", GUILayout.Width(20)))
                    {
                        cat.sprites.RemoveAt(s);
                        break;
                    }
                    EditorGUILayout.EndVertical();
                }
                if (GUILayout.Button("+", GUILayout.Width(30), GUILayout.Height(30)))
                {
                    cat.sprites.Add(null);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(2);
            }

            if (GUILayout.Button("Recargar Sprites de Assets/Sprites/World/Nubes"))
            {
                RebindWorldClouds(database);
            }
            EditorGUILayout.EndVertical();

            // 4. Banner de alerta de cambio de vientos
            DrawAssetCard("Banner de Alerta de Cambio de Viento",
                "Ilustración desplegable para la notificación de cambio de corrientes climáticas.",
                ref database.windShiftBannerSprite, 180, 50);

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Iconos de Estado, Averías y Navegación (Sustituibles)", EditorStyles.boldLabel);

            DrawAssetCard("Overlay de Sala Averiada",
                "Overlay visual que cubre una sala cuando sufre una avería localizada.",
                ref database.brokenRoomOverlaySprite, 100, 70);

            DrawAssetCard("Icono de Reparación Activa",
                "Icono o indicador cuando un operario del Taller está reparando una avería.",
                ref database.repairingRoomIconSprite, 80, 80);

            DrawAssetCard("Icono Fe Baja / Crítica (Rebeldía)",
                "Indicador visual de desobediencia o rebeldía en el tripulante.",
                ref database.faithLowIconSprite, 80, 80);

            DrawAssetCard("Icono Trauma Alto / Severo (Bloqueo)",
                "Indicador visual de colapso por trauma o encierro en cama.",
                ref database.traumaHighIconSprite, 80, 80);

            DrawAssetCard("Icono Prisionero / Cárcel",
                "Indicador de tripulante encarcelado en la celda de contención.",
                ref database.imprisonedIconSprite, 80, 80);

            DrawAssetCard("Icono Sesión de Orientación",
                "Indicador de tripulante recibiendo o dando orientación psicológica.",
                ref database.counselingIconSprite, 80, 80);

            DrawAssetCard("Icono Duelo por Pérdida",
                "Indicador de tripulante en duelo tras la muerte de un allegado.",
                ref database.mourningIconSprite, 80, 80);

            DrawAssetCard("Icono Caída de Fe por Hambre",
                "Indicador que advierte de la pérdida de Fe debido a la inanición.",
                ref database.faithDropHungerIconSprite, 80, 80);

            DrawAssetCard("Icono Caída de Fe por Barco Dañado",
                "Indicador que advierte de la pérdida de Fe por daños en el casco o salas rotas.",
                ref database.faithDropShipDamageIconSprite, 80, 80);

            DrawAssetCard("Icono Pelea entre Rivales",
                "Icono visual mostrado durante un altercado físico en una sala.",
                ref database.rivalFightIconSprite, 80, 80);

            DrawAssetCard("Icono Sinergia entre Amigos",
                "Icono visual de bonificación de trabajo y ánimo al compartir sala.",
                ref database.friendSynergyIconSprite, 80, 80);

            DrawAssetCard("Flecha de Predicción de Viento",
                "Indicador de rumbo anticipado en el mapa gracias al Cartógrafo.",
                ref database.windPredictionArrowSprite, 80, 80);

            // 5. Audio de cambio de viento
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Fanfarria de Audio (Cambio de Vientos):", EditorStyles.boldLabel);
            database.windShiftAudio = (AudioClip)EditorGUILayout.ObjectField("Clip de Audio", database.windShiftAudio, typeof(AudioClip), false);
            EditorGUILayout.EndVertical();

            // 6. Configuración de salas físicas
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Disposición Física de Habitáculos (ShipLayout):", EditorStyles.boldLabel);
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
        // 2. FAUNA Y PESCA DE CUBIERTA
        // -------------------------------------------------------------------------
        private void DrawFaunaAndFishingTab()
        {
            assetMasterScroll = EditorGUILayout.BeginScrollView(assetMasterScroll);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Fauna Voladora y Pesca desde Cubierta", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Bestias celestes y equipo de pesca de cubierta. El cocinero sube periódicamente a pescar presas voladoras para abastecer la cocina del dirigible.", MessageType.Info);
            EditorGUILayout.Space(6);

            Undo.RecordObject(database, "Modificar Assets de Pesca y Fauna");

            // 1. Caña de pescar
            DrawAssetCard("Caña de Pescar del Cocinero",
                "Sprite de la caña sostenida por el cocinero en cubierta durante la animación de lance y recogida.",
                ref database.fishingRodSprite, 180, 70);

            // 2. Cebo / Anzuelo / Flotador
            DrawAssetCard("Cebo, Anzuelo y Flotador de Pesca",
                "Sprite opcional para el cebo o flotador en la punta del sedal (si se deja vacío, se usa el flotador redondo estándar).",
                ref database.fishingBaitSprite, 180, 70);

            // 3. Bestia voladora principal
            DrawAssetCard("Bestia Voladora Principal (Default)",
                "Sprite principal provisional o final de la bestia voladora que sobrevuela el cielo y pica en el anzuelo.",
                ref database.defaultFlyingBeastSprite, 180, 70);

            EditorGUILayout.Space(8);

            // 4. Catálogo de variantes de bestias
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Catálogo de Variantes de Bestias Voladoras y Aves (Caza Aleatoria):", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Lista de especies celestes que pueden picar aleatoriamente cuando el cocinero pesca.", MessageType.None);
            EditorGUILayout.Space(4);

            if (database.flyingBeastSprites == null)
                database.flyingBeastSprites = new List<Sprite>();

            for (int fb = 0; fb < database.flyingBeastSprites.Count; fb++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Bestia #{fb + 1}", GUILayout.Width(70));
                DrawSpriteThumbnail(database.flyingBeastSprites[fb], 48, 48);
                database.flyingBeastSprites[fb] = (Sprite)EditorGUILayout.ObjectField(database.flyingBeastSprites[fb], typeof(Sprite), false, GUILayout.Width(220));
                if (GUILayout.Button("✕", GUILayout.Width(26), GUILayout.Height(20)))
                {
                    database.flyingBeastSprites.RemoveAt(fb);
                    break;
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(2);
            }

            if (GUILayout.Button("+ Añadir Variante de Bestia Voladora", GUILayout.Height(26)))
            {
                database.flyingBeastSprites.Add(null);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(database);
            }
        }

        private void RebindWorldClouds(GameDatabase db)
        {
            if (db == null) return;
            Undo.RecordObject(db, "Recargar Nubes del Mundo");

            db.skyDaySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Cielo/fondo_cielo_dia_2083x1000_v02.png");
            db.oceanSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Océano/oceano_v01.png");
            db.mountain1Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v01.png");
            db.mountain2Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v02.png");
            db.mountain3Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v03.png");
            db.mistSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Neblina/neblina_v01.png");
            db.groundPrairieSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/fondo tierra lateral hierba/fondo_tierra_lateral_hierba_v02.png");
            db.cloudGroundShadowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipGroundShadow.png");

            if (db.cloudCategories == null) db.cloudCategories = new List<CloudCategory>();
            db.cloudCategories.Clear();

            // Grande
            CloudCategory catG = new CloudCategory
            {
                categoryId = "grande",
                displayName = "Cúmulos Grandes (Hero Clouds)",
                spawnWeight = 0.20f,
                minSpeed = 20f,
                maxSpeed = 38f,
                minScale = 1.0f,
                maxScale = 1.35f,
                minAltitude = 60f,
                maxAltitude = 450f,
                minOpacity = 0.75f,
                maxOpacity = 0.95f,
                parallaxMult = 0.18f,
                sprites = new List<Sprite> { AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_grande/nube_grande_01.png") }
            };
            db.cloudCategories.Add(catG);

            // Mediana
            CloudCategory catM = new CloudCategory
            {
                categoryId = "mediana",
                displayName = "Cúmulos Medianos (Cuerpo Principal)",
                spawnWeight = 0.40f,
                minSpeed = 35f,
                maxSpeed = 65f,
                minScale = 0.85f,
                maxScale = 1.20f,
                minAltitude = 100f,
                maxAltitude = 580f,
                minOpacity = 0.70f,
                maxOpacity = 0.90f,
                parallaxMult = 0.25f,
                sprites = new List<Sprite>
                {
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_mediana/nube_mediana_01.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_mediana/nube_mediana_02.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_mediana/nube_mediana_03.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_mediana/nube_mediana_04.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_mediana/nube_mediana_05.png")
                }
            };
            db.cloudCategories.Add(catM);

            // Pequeña
            CloudCategory catP = new CloudCategory
            {
                categoryId = "pequeña",
                displayName = "Jirones Rápidos y Pequeños",
                spawnWeight = 0.20f,
                minSpeed = 65f,
                maxSpeed = 110f,
                minScale = 0.75f,
                maxScale = 1.10f,
                minAltitude = 150f,
                maxAltitude = 650f,
                minOpacity = 0.55f,
                maxOpacity = 0.80f,
                parallaxMult = 0.35f,
                isForeground = true,
                allowInLowLayer = true,
                sprites = new List<Sprite>
                {
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_pequeña/nube_pequeña_01.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_pequeña/nube_pequeña_02.png")
                }
            };
            db.cloudCategories.Add(catP);

            // Débil
            CloudCategory catD = new CloudCategory
            {
                categoryId = "debil",
                displayName = "Estratos Tenues y Velo Atmosférico",
                spawnWeight = 0.25f,
                minSpeed = 15f,
                maxSpeed = 32f,
                minScale = 1.10f,
                maxScale = 1.55f,
                minAltitude = 30f,
                maxAltitude = 350f,
                minOpacity = 0.30f,
                maxOpacity = 0.60f,
                parallaxMult = 0.12f,
                allowInLowLayer = true,
                sprites = new List<Sprite>
                {
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_debil/nube_debil_01.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_debil/nube_debil_02.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_debil/nube_debil_03.png"),
                    AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Nubes/nube_debil/nube_debil_04.png")
                }
            };
            db.cloudCategories.Add(catD);

            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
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
            if (GUILayout.Button("+ Añadir Nueva Sala", GUILayout.Height(28)))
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
                EditorGUILayout.LabelField($"Sala: {room.displayName} ({room.type})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = room;
                    EditorGUIUtility.PingObject(room);
                }
                if (GUILayout.Button("Eliminar", GUILayout.Width(80)))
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
                EditorGUILayout.LabelField("Arte Sustituible de la Sala (Artistas):", EditorStyles.boldLabel);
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
                EditorGUILayout.LabelField("Parámetros de Juego y Reglas:", EditorStyles.boldLabel);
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
            if (GUILayout.Button("+ Añadir Nuevo Bioma", GUILayout.Height(30)))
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
                EditorGUILayout.LabelField($"Bioma: {biome.displayName} ({biome.category})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = biome;
                    EditorGUIUtility.PingObject(biome);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Arte Sustituible (Artistas):", EditorStyles.boldLabel);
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
                EditorGUILayout.BeginVertical(GUILayout.Width(130));
                EditorGUILayout.LabelField("Icono Pin Mapa:", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(biome.mapPinIcon, 48, 48);
                biome.mapPinIcon = (Sprite)EditorGUILayout.ObjectField(biome.mapPinIcon, typeof(Sprite), false, GUILayout.Width(120));
                EditorGUILayout.HelpBox("Sustituible por arte de artista.", MessageType.None);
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
                EditorGUILayout.LabelField("Identidad y Textos:", EditorStyles.boldLabel);
                biome.displayName = EditorGUILayout.TextField("Nombre Visible", biome.displayName);
                biome.biomeId = EditorGUILayout.TextField("ID Interno", biome.biomeId);
                biome.category = (BiomeCategory)EditorGUILayout.EnumPopup("Categoría", biome.category);
                biome.description = EditorGUILayout.TextField("Descripción", biome.description);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Balance y Botín
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Balance y Botín Base (Diseñadores):", EditorStyles.boldLabel);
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
                EditorGUILayout.LabelField($"Nodo #{selectedNodeAssetIndex}: {node.displayName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Centrar en Canvas", GUILayout.Width(140)))
                {
                    selectedNodeIndex = selectedNodeAssetIndex;
                    activeTab = 0;
                }
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = node;
                    EditorGUIUtility.PingObject(node);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Arte Sustituible del Nodo (Artistas):", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();

                // Icono
                EditorGUILayout.BeginVertical(GUILayout.Width(130));
                EditorGUILayout.LabelField("Icono Exclusivo (Pin):", EditorStyles.miniBoldLabel);
                DrawSpriteThumbnail(node.EffectiveIcon, 48, 48);
                node.icon = (Sprite)EditorGUILayout.ObjectField(node.icon, typeof(Sprite), false, GUILayout.Width(120));
                EditorGUILayout.HelpBox(node.icon != null ? "Usa icono exclusivo." : $"Hereda de bioma ({(node.biome != null ? node.biome.displayName : "Sin bioma")}).", MessageType.None);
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
                EditorGUILayout.LabelField("Identidad y Bioma:", EditorStyles.boldLabel);
                node.displayName = EditorGUILayout.TextField("Nombre Visible", node.displayName);
                node.nodeId = EditorGUILayout.TextField("ID Nodo", node.nodeId);
                node.description = EditorGUILayout.TextField("Descripción", node.description);
                node.biome = (BiomeDefinition)EditorGUILayout.ObjectField("Bioma Asociado", node.biome, typeof(BiomeDefinition), false);
                node.mapPosition = EditorGUILayout.Vector2Field("Coordenadas en Canvas (X, Y)", node.mapPosition);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Botín
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Botín Personalizado (0 = Usa el del Bioma):", EditorStyles.boldLabel);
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
            if (GUILayout.Button("Gestor Central de Eventos", GUILayout.Height(28)))
            {
                EventManagerEditorWindow.Open();
            }
            eventCategoryFilter = GUILayout.Toolbar(eventCategoryFilter, new string[] { "Todos", "Ship", "Loot", "Danger" });

            if (GUILayout.Button("+ Añadir Nuevo Evento", GUILayout.Height(28)))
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
                EditorGUILayout.LabelField($"Evento: {evt.eventId} ({evt.category})", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = evt;
                    EditorGUIUtility.PingObject(evt);
                }
                if (GUILayout.Button("Eliminar", GUILayout.Width(80)))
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
                EditorGUILayout.LabelField("Identidad y Claves de Localización:", EditorStyles.boldLabel);
                evt.eventId = EditorGUILayout.TextField("ID Evento", evt.eventId);
                evt.category = (EventCategory)EditorGUILayout.EnumPopup("Categoría", evt.category);
                evt.titleKey = EditorGUILayout.TextField("Clave Título", evt.titleKey);
                evt.descriptionKey = EditorGUILayout.TextField("Clave Descripción", evt.descriptionKey);
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space(4);

                // Reglas de Aparición
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Condiciones de Aparición:", EditorStyles.boldLabel);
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
                if (GUILayout.Button("+ Añadir Opción", GUILayout.Width(130)))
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
                    if (GUILayout.Button("Quitar", GUILayout.Width(65)))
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
            if (GUILayout.Button("+ Añadir Nuevo Rasgo", GUILayout.Height(26)))
            {
                CreateNewTraitDefinition();
            }
            if (GUILayout.Button("⚖️ Matriz de Afinidad de Rasgos", GUILayout.Height(26)))
            {
                TraitAffinityEditorWindow.Open();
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
                EditorGUILayout.LabelField($"Rasgo: {trait.displayName}", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Seleccionar en Proyecto", GUILayout.Width(170)))
                {
                    Selection.activeObject = trait;
                    EditorGUIUtility.PingObject(trait);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(4);

                // Arte visual (Sprites)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Arte Sustituible (Artistas):", EditorStyles.boldLabel);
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
                EditorGUILayout.LabelField("Identidad y Textos:", EditorStyles.boldLabel);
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
            EditorGUILayout.LabelField("Catálogo de Arte Modular de Personajes", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Diseñado para que los artistas sustituyan el arte procedural por sprites finales 2D sin tocar código.\n" +
                "Arrastra los sprites directamente a los slots de 'Retrato' (128x128) y 'Cuerpo Completo' (64x76). Si un slot está vacío, el juego genera arte procedural estilizado.",
                MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Guardar Cambios en Asset", GUILayout.Height(30)))
            {
                EditorUtility.SetDirty(charLib);
                AssetDatabase.SaveAssets();
                CharacterSpriteGenerator.ClearCache();
                ShowNotification(new GUIContent("¡Librería de personajes guardada!"));
            }
            if (GUILayout.Button("Probar Aleatorización de Personaje", GUILayout.Height(30)))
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
                    DrawPartList("Ojos Disponibles", charLib.eyes, "custom.eyes.");
                    break;
                case 2:
                    DrawPartList("Cejas Disponibles", charLib.eyebrows, "custom.eyebrows.");
                    break;
                case 3:
                    DrawPartList("Ropa Arriba", charLib.topOutfits, "custom.top.");
                    break;
                case 4:
                    DrawPartList("Ropa Abajo", charLib.bottomOutfits, "custom.bottom.");
                    break;
                case 5:
                    DrawPartList("Cuerpo Base", charLib.bodyTypes, "custom.body.");
                    break;
                case 6:
                    DrawColorsAndNames();
                    break;
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            // Columna Derecha: Previsualizador interactivo
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.Width(280));
            EditorGUILayout.LabelField("Previsualización en Vivo", EditorStyles.boldLabel);

            charPreviewMode = GUILayout.Toolbar(charPreviewMode, new string[] { "Retrato (Busto)", "Cuerpo Entero" });
            EditorGUILayout.Space(4);

            Sprite previewSprite = charPreviewMode == 0
                ? CharacterSpriteGenerator.GeneratePortrait(editorPreviewApp, charLib, 256)
                : CharacterSpriteGenerator.GenerateCharacterToken(editorPreviewApp, charLib, 64, 76);

            if (previewSprite != null && previewSprite.texture != null)
            {
                Rect r = GUILayoutUtility.GetRect(160, 160, GUILayout.ExpandWidth(false));
                r.x += (260 - 160) * 0.5f;

                EditorGUI.DrawTextureTransparent(r, Texture2D.blackTexture, ScaleMode.StretchToFill);

                Texture2D tex = previewSprite.texture;
                EditorGUI.DrawTextureTransparent(r, tex, ScaleMode.ScaleToFit);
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

                EditorGUILayout.BeginHorizontal();
                item.tintWithColor = EditorGUILayout.ToggleLeft("Teñir con paleta de color (Piel / Pelo / Ropa)", item.tintWithColor);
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
private void DrawEconomyTab()
        {
            if (config == null)
            {
                EditorGUILayout.HelpBox("GameConfig no encontrado.", MessageType.Warning);
                return;
            }

            Undo.RecordObject(config, "Modificar Configuración");

            EditorGUILayout.HelpBox("Variables globales de economía, consumo, desgaste del casco y progresión de presión.", MessageType.Info);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Generación Procedural y Rejugabilidad", EditorStyles.boldLabel);
            config.randomizeNodesOnNewRun = EditorGUILayout.Toggle("Aleatorizar nodos en cada partida", config.randomizeNodesOnNewRun);
            config.randomizeStartingWind = EditorGUILayout.Toggle("Aleatorizar viento inicial al empezar", config.randomizeStartingWind);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Recursos Iniciales", EditorStyles.boldLabel);
            config.startingFood = EditorGUILayout.IntSlider("Comida inicial", config.startingFood, 0, 50);
            config.startingMaterials = EditorGUILayout.IntSlider("Materiales iniciales", config.startingMaterials, 0, 50);
            config.startingIntegrity = EditorGUILayout.Slider("Integridad inicial", config.startingIntegrity, 1f, 100f);
            config.maxIntegrity = EditorGUILayout.Slider("Integridad máxima", config.maxIntegrity, 10f, 100f);
            config.healthLossNoFood = EditorGUILayout.Slider("Daño por inanición", config.healthLossNoFood, 1f, 30f);
            config.foodPerCrewPerTurn = EditorGUILayout.IntSlider("Consumo comida por tripulante", config.foodPerCrewPerTurn, 1, 5);
            config.integrityWearPerTurn = EditorGUILayout.Slider("Desgaste casco por turno", config.integrityWearPerTurn, 0f, 5f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Progresión de Dificultad (Presión)", EditorStyles.boldLabel);
            config.difficultyTierTurns = EditorGUILayout.IntSlider("Turnos por nivel de dificultad", config.difficultyTierTurns, 2, 20);
            config.difficultyMaxTier = EditorGUILayout.IntSlider("Nivel máximo de dificultad", config.difficultyMaxTier, 1, 10);
            config.difficultyHullWearPerTier = EditorGUILayout.Slider("Desgaste extra de casco por nivel", config.difficultyHullWearPerTier, 0f, 3f);
            config.difficultyEventChancePerTier = EditorGUILayout.Slider("Prob. evento extra por nivel", config.difficultyEventChancePerTier, 0f, 0.2f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Vientos y Navegación", EditorStyles.boldLabel);
            config.windCycleTurns = EditorGUILayout.IntSlider("Turnos base de rotación de viento", config.windCycleTurns, 1, 10);
            config.lootMaxParty = EditorGUILayout.IntSlider("Máximo tripulantes por expedición", config.lootMaxParty, 1, 5);
            config.landedDangerChance = EditorGUILayout.Slider("Peligro base al saquear", config.landedDangerChance, 0f, 1f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Almacenamiento y Capacidad", EditorStyles.boldLabel);
            config.baseMaxFood = EditorGUILayout.IntSlider("Comida máxima base", config.baseMaxFood, 10, 200);
            config.baseMaxMaterials = EditorGUILayout.IntSlider("Materiales máximos base", config.baseMaxMaterials, 10, 200);
            config.storageFoodBonus = EditorGUILayout.IntSlider("Bonus Comida por Almacenamiento", config.storageFoodBonus, 5, 100);
            config.storageMaterialsBonus = EditorGUILayout.IntSlider("Bonus Materiales por Almacenamiento", config.storageMaterialsBonus, 5, 100);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Entrenamiento SHIFT (Biblioteca y Gimnasio)", EditorStyles.boldLabel);
            config.libraryStudySecondsPerPoint = EditorGUILayout.Slider("Segundos estudio para +1 Inteligencia", config.libraryStudySecondsPerPoint, 5f, 120f);
            config.gymTrainSecondsPerPoint = EditorGUILayout.Slider("Segundos entrenamiento para +1 Fuerza", config.gymTrainSecondsPerPoint, 5f, 120f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Cartógrafo y Predicción de Viento", EditorStyles.boldLabel);
            config.cartographerTravelSpeedBonusPerInt = EditorGUILayout.Slider("Bonus velocidad viaje por Inteligencia", config.cartographerTravelSpeedBonusPerInt, 0.01f, 0.15f);
            config.cartographerWindPredictionThreshold = EditorGUILayout.IntSlider("Inteligencia mínima predicción", config.cartographerWindPredictionThreshold, 1, 10);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Estados Psicológicos (Fe y Trauma)", EditorStyles.boldLabel);
            config.faithModerateThreshold = EditorGUILayout.Slider("Umbral Fe moderada (desobediencia)", config.faithModerateThreshold, 10f, 60f);
            config.faithCriticalThreshold = EditorGUILayout.Slider("Umbral Fe crítica (rebeldía total)", config.faithCriticalThreshold, 5f, 30f);
            config.faithDisobeyChance = EditorGUILayout.Slider("Probabilidad desobedecer (Fe moderada)", config.faithDisobeyChance, 0f, 1f);
            config.traumaModerateThreshold = EditorGUILayout.Slider("Umbral Trauma moderado (cansancio)", config.traumaModerateThreshold, 30f, 80f);
            config.traumaSevereThreshold = EditorGUILayout.Slider("Umbral Trauma severo (cama)", config.traumaSevereThreshold, 60f, 95f);
            config.traumaEnergyDrainMultiplier = EditorGUILayout.Slider("Multiplicador cansancio por trauma", config.traumaEnergyDrainMultiplier, 1.1f, 3f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Tasas de Recuperación y Orientador", EditorStyles.boldLabel);
            config.faithCriticalRecoveryRate = EditorGUILayout.Slider("Recuperación natural Fe crítica (/s)", config.faithCriticalRecoveryRate, 0.01f, 0.5f);
            config.traumaSevereRecoveryRate = EditorGUILayout.Slider("Recuperación natural Trauma severo (/s)", config.traumaSevereRecoveryRate, 0.01f, 0.5f);
            config.counselorFaithRecoveryRate = EditorGUILayout.Slider("Orientador: recuperación Fe (/s)", config.counselorFaithRecoveryRate, 0.1f, 2f);
            config.counselorTraumaRecoveryRate = EditorGUILayout.Slider("Orientador: recuperación Trauma (/s)", config.counselorTraumaRecoveryRate, 0.1f, 2f);
            config.faithPassiveRecoveryRate = EditorGUILayout.Slider("Recuperación pasiva Fe moderada (/s)", config.faithPassiveRecoveryRate, 0.05f, 1f);
            config.traumaPassiveRecoveryRate = EditorGUILayout.Slider("Recuperación pasiva Trauma moderado (/s)", config.traumaPassiveRecoveryRate, 0.05f, 1f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Duelo por Muerte de un Allegado", EditorStyles.boldLabel);
            config.bereavementBaseTrauma = EditorGUILayout.Slider("Trauma base por fallecimiento", config.bereavementBaseTrauma, 5f, 50f);
            config.bereavementPartnerMultiplier = EditorGUILayout.Slider("Multiplicador Pareja/Amor", config.bereavementPartnerMultiplier, 1f, 4f);
            config.bereavementFriendMultiplier = EditorGUILayout.Slider("Multiplicador Amigo", config.bereavementFriendMultiplier, 0.5f, 2f);
            config.bereavementNeutralMultiplier = EditorGUILayout.Slider("Multiplicador Neutral", config.bereavementNeutralMultiplier, 0f, 1f);
            config.bereavementRivalMultiplier = EditorGUILayout.Slider("Multiplicador Rival", config.bereavementRivalMultiplier, 0f, 1f);
            config.bereavementMaxTrauma = EditorGUILayout.Slider("Tope máximo de trauma por duelo", config.bereavementMaxTrauma, 10f, 100f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Decaimiento de Fe (Hambre y Barco Dañado)", EditorStyles.boldLabel);
            config.foodShortageThreshold = EditorGUILayout.IntSlider("Umbral escasez de comida", config.foodShortageThreshold, 0, 15);
            config.integrityDamageThreshold = EditorGUILayout.Slider("Umbral integridad dañada", config.integrityDamageThreshold, 10f, 80f);
            config.faithDecayRateHunger = EditorGUILayout.Slider("Caída de Fe por hambre (/s)", config.faithDecayRateHunger, 0.05f, 1f);
            config.faithDecayRateShipDamage = EditorGUILayout.Slider("Caída de Fe por barco dañado (/s)", config.faithDecayRateShipDamage, 0.05f, 1f);
            config.faithDecayRatePerBrokenRoom = EditorGUILayout.Slider("Caída extra por sala averiada (/s)", config.faithDecayRatePerBrokenRoom, 0.01f, 0.5f);
            config.faithDecayMaxPerTick = EditorGUILayout.Slider("Tope máximo de caída Fe por segundo", config.faithDecayMaxPerTick, 0.1f, 2f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Sinergias de Amigos y Peleas de Rivales", EditorStyles.boldLabel);
            config.friendSynergyBonus = EditorGUILayout.Slider("Bonus eficiencia amigos (+)", config.friendSynergyBonus, 0.05f, 0.5f);
            config.friendSynergyMoraleRecovery = EditorGUILayout.Slider("Recuperación Moral amigos (/s)", config.friendSynergyMoraleRecovery, 0.01f, 0.5f);
            config.rivalEfficiencyPenalty = EditorGUILayout.Slider("Penalización rivales (-)", config.rivalEfficiencyPenalty, 0.05f, 0.5f);
            config.rivalFightInterval = EditorGUILayout.Slider("Intervalo chequeo pelea (s)", config.rivalFightInterval, 5f, 60f);
            config.rivalFightChance = EditorGUILayout.Slider("Probabilidad de pelea", config.rivalFightChance, 0.05f, 1f);
            config.rivalFightDuration = EditorGUILayout.Slider("Duración pelea (s)", config.rivalFightDuration, 2f, 20f);
            config.rivalFightDamagePerSecond = EditorGUILayout.Slider("Daño Salud por segundo de pelea", config.rivalFightDamagePerSecond, 0.5f, 10f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Averías Localizadas y Reparación", EditorStyles.boldLabel);
            config.roomBreakdownChancePerCycle = EditorGUILayout.Slider("Probabilidad avería por ciclo", config.roomBreakdownChancePerCycle, 0.01f, 0.5f);
            config.roomBreakdownIntegrityDrainPerSecond = EditorGUILayout.Slider("Drenaje integridad por sala averiada (/s)", config.roomBreakdownIntegrityDrainPerSecond, 0.05f, 1f);
            config.roomBreakdownRepairDuration = EditorGUILayout.Slider("Tiempo reparación en persona (s)", config.roomBreakdownRepairDuration, 2f, 30f);
            config.roomBreakdownMaterialCost = EditorGUILayout.IntSlider("Coste Materiales por reparación", config.roomBreakdownMaterialCost, 1, 15);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Ciclo Solar y Tintes Atmosféricos (4 Capas)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Colores de tinte independientes por capa (Cielo, Nubes, Montañas/Fondo, Casco/Salas) interpolados suavemente con el reloj circadiano de 24h.", MessageType.None);

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Capa 1 — Cielo (Base Blanca / Luminancia)", EditorStyles.miniBoldLabel);
            config.skyTintDawn = EditorGUILayout.ColorField("Amanecer (Dawn)", config.skyTintDawn);
            config.skyTintDay = EditorGUILayout.ColorField("Día (Day)", config.skyTintDay);
            config.skyTintDusk = EditorGUILayout.ColorField("Atardecer (Dusk)", config.skyTintDusk);
            config.skyTintNight = EditorGUILayout.ColorField("Noche (Night)", config.skyTintNight);

            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Capa 2 — Nubes", EditorStyles.miniBoldLabel);
            config.cloudsTintDawn = EditorGUILayout.ColorField("Amanecer (Dawn)", config.cloudsTintDawn);
            config.cloudsTintDay = EditorGUILayout.ColorField("Día (Day)", config.cloudsTintDay);
            config.cloudsTintDusk = EditorGUILayout.ColorField("Atardecer (Dusk)", config.cloudsTintDusk);
            config.cloudsTintNight = EditorGUILayout.ColorField("Noche (Night)", config.cloudsTintNight);

            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Capa 3 — Montañas y Paisaje", EditorStyles.miniBoldLabel);
            config.mountainsTintDawn = EditorGUILayout.ColorField("Amanecer (Dawn)", config.mountainsTintDawn);
            config.mountainsTintDay = EditorGUILayout.ColorField("Día (Day)", config.mountainsTintDay);
            config.mountainsTintDusk = EditorGUILayout.ColorField("Atardecer (Dusk)", config.mountainsTintDusk);
            config.mountainsTintNight = EditorGUILayout.ColorField("Noche (Night)", config.mountainsTintNight);

            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Capa 4 — Casco Exterior, Globo y Cubierta", EditorStyles.miniBoldLabel);
            config.shipHullTintDawn = EditorGUILayout.ColorField("Amanecer (Dawn)", config.shipHullTintDawn);
            config.shipHullTintDay = EditorGUILayout.ColorField("Día (Day)", config.shipHullTintDay);
            config.shipHullTintDusk = EditorGUILayout.ColorField("Atardecer (Dusk)", config.shipHullTintDusk);
            config.shipHullTintNight = EditorGUILayout.ColorField("Noche (Night)", config.shipHullTintNight);

            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Contraste Interior / Exterior en Noche", EditorStyles.miniBoldLabel);
            config.builtRoomNightTint = EditorGUILayout.ColorField("Salas Construidas (Luz Interior)", config.builtRoomNightTint);
            config.unbuiltRoomNightTint = EditorGUILayout.ColorField("Bahías Vacías (Oscuro)", config.unbuiltRoomNightTint);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Degradados Ricos del Cielo (3 Paradas: Cenit / Medio / Horizonte)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Gradiente vertical no lineal en memoria (horizonte cálido 38% inferior, cenit 62% superior).", MessageType.None);

            EditorGUILayout.LabelField("Amanecer (Dawn) — Cenit / Medio / Horizonte", EditorStyles.miniBoldLabel);
            config.skyDawnTop = EditorGUILayout.ColorField("Dawn Cenit (Violeta)", config.skyDawnTop);
            config.skyDawnMid = EditorGUILayout.ColorField("Dawn Medio (Rosa/Magenta)", config.skyDawnMid);
            config.skyDawnHorizon = EditorGUILayout.ColorField("Dawn Horizonte (Oro)", config.skyDawnHorizon);

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Día (Day) — Cenit / Medio / Horizonte", EditorStyles.miniBoldLabel);
            config.skyDayTop = EditorGUILayout.ColorField("Day Cenit (Azul Intenso)", config.skyDayTop);
            config.skyDayMid = EditorGUILayout.ColorField("Day Medio (Azul Celeste)", config.skyDayMid);
            config.skyDayHorizon = EditorGUILayout.ColorField("Day Horizonte (Claro)", config.skyDayHorizon);

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Atardecer (Dusk) — Cenit / Medio / Horizonte", EditorStyles.miniBoldLabel);
            config.skyDuskTop = EditorGUILayout.ColorField("Dusk Cenit (Azul-Púrpura)", config.skyDuskTop);
            config.skyDuskMid = EditorGUILayout.ColorField("Dusk Medio (Fucsia/Magenta)", config.skyDuskMid);
            config.skyDuskHorizon = EditorGUILayout.ColorField("Dusk Horizonte (Naranja/Oro)", config.skyDuskHorizon);

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Noche (Night) — Cenit / Medio / Horizonte", EditorStyles.miniBoldLabel);
            config.skyNightTop = EditorGUILayout.ColorField("Night Cenit (Negro Espacial)", config.skyNightTop);
            config.skyNightMid = EditorGUILayout.ColorField("Night Medio (Azul Noche)", config.skyNightMid);
            config.skyNightHorizon = EditorGUILayout.ColorField("Night Horizonte (Azul Suave)", config.skyNightHorizon);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Astros en Órbita y Efectos Ópticos (Sol, Luna, Rayos, Rim Lighting)", EditorStyles.boldLabel);
            config.sunScale = EditorGUILayout.Slider("Escala del Sol", config.sunScale, 0.4f, 2.5f);
            config.moonScale = EditorGUILayout.Slider("Escala de la Luna", config.moonScale, 0.4f, 2.5f);
            config.orbitZenithY = EditorGUILayout.Slider("Altura Órbita Cenit (Y px)", config.orbitZenithY, -50f, 300f);
            config.orbitHorizonY = EditorGUILayout.Slider("Altura Órbita Horizonte (Y px)", config.orbitHorizonY, 350f, 850f);
            config.rimLightIntensity = EditorGUILayout.Slider("Intensidad Rim Lighting (Bordes)", config.rimLightIntensity, 0f, 2.5f);
            config.godRaysIntensity = EditorGUILayout.Slider("Intensidad God-Rays (Crepúsculo)", config.godRaysIntensity, 0f, 2.0f);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Previsualización Rápida en Vivo (PlayMode)", EditorStyles.miniBoldLabel);
            if (Application.isPlaying)
            {
                GameController ctrl = UnityEngine.Object.FindFirstObjectByType<GameController>();
                if (ctrl != null && ctrl.State != null)
                {
                    float currentH = ctrl.State.InGameHour;
                    EditorGUI.BeginChangeCheck();
                    float newH = EditorGUILayout.Slider($"Hora en Vivo: {ctrl.State.FormattedTime} ({currentH:F1}h)", currentH, 0f, 24f);
                    if (EditorGUI.EndChangeCheck())
                    {
                        ctrl.State.DayTimeNormalized = (newH % 24f) / 24f;
                    }
                }
            }
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Amanecer (06:30)"))
            {
                SetStudioPreviewHour(6.5f);
            }
            if (GUILayout.Button("Día (12:00)"))
            {
                SetStudioPreviewHour(12.0f);
            }
            if (GUILayout.Button("Atardecer (19:30)"))
            {
                SetStudioPreviewHour(19.5f);
            }
            if (GUILayout.Button("Noche (01:00)"))
            {
                SetStudioPreviewHour(1.0f);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(config);
            }
        }

        private void SetStudioPreviewHour(float hour)
        {
            if (Application.isPlaying)
            {
                GameController ctrl = UnityEngine.Object.FindFirstObjectByType<GameController>();
                if (ctrl != null && ctrl.State != null)
                {
                    ctrl.State.DayTimeNormalized = (hour % 24f) / 24f;
                }
            }
        }

        // =========================================================================
        // PESTAÑA 4: TRADUCCIONES EN VIVO (EN / ES)
        // =========================================================================
        private void DrawLocalizationTab()
        {
            if (localization == null)
            {
                EditorGUILayout.HelpBox("LocalizationDatabase no encontrado.", MessageType.Warning);
                return;
            }

            Undo.RecordObject(localization, "Modificar Traducciones");

            EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
            locSearchFilter = EditorGUILayout.TextField("Filtrar por clave o texto:", locSearchFilter);
            if (GUILayout.Button("Limpiar", GUILayout.Width(70)))
                locSearchFilter = "";
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);

            // Añadir nueva clave
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("+ Añadir Nueva Traducción", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            newLocKey = EditorGUILayout.TextField("Clave (key)", newLocKey);
            newLocEn = EditorGUILayout.TextField("Inglés (EN)", newLocEn);
            newLocEs = EditorGUILayout.TextField("Español (ES)", newLocEs);
            if (GUILayout.Button("Añadir", GUILayout.Width(70)))
            {
                if (!string.IsNullOrEmpty(newLocKey))
                {
                    localization.entries.Add(new LocalizationEntry { key = newLocKey, english = newLocEn, spanish = newLocEs });
                    newLocKey = "";
                    newLocEn = "";
                    newLocEs = "";
                    EditorUtility.SetDirty(localization);
                }
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(4);

            // Lista de traducciones
            locScroll = EditorGUILayout.BeginScrollView(locScroll);

            for (int i = 0; i < localization.entries.Count; i++)
            {
                LocalizationEntry entry = localization.entries[i];
                if (entry == null) continue;

                if (!string.IsNullOrEmpty(locSearchFilter))
                {
                    bool match = (entry.key != null && entry.key.IndexOf(locSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                              || (entry.english != null && entry.english.IndexOf(locSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                              || (entry.spanish != null && entry.spanish.IndexOf(locSearchFilter, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (!match) continue;
                }

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                EditorGUILayout.LabelField(entry.key, EditorStyles.boldLabel, GUILayout.Width(220));
                entry.english = EditorGUILayout.TextField(entry.english, GUILayout.MinWidth(200));
                entry.spanish = EditorGUILayout.TextField(entry.spanish, GUILayout.MinWidth(200));

                GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
                if (GUILayout.Button("X", GUILayout.Width(25)))
                {
                    localization.entries.RemoveAt(i);
                    EditorUtility.SetDirty(localization);
                    break;
                }
                GUI.backgroundColor = Color.white;

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(localization);
            }
        }

        // =========================================================================
        // ACCIONES AUXILIARES
        // =========================================================================
        private void CreateNewNode(Vector2 spawnMapPos)
        {
            const string folder = "Assets/Data/Map";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Data", "Map");

            int nextNum = database.mapNodes != null ? database.mapNodes.Count : 0;
            string assetPath = $"{folder}/MapNode_{nextNum}.asset";

            MapNodeDefinition newNode = ScriptableObject.CreateInstance<MapNodeDefinition>();
            newNode.nodeId = $"node_{nextNum}";
            newNode.displayName = $"Nuevo Punto {nextNum}";
            newNode.description = "Nuevo enclave explorado por la nave.";
            newNode.mapPosition = spawnMapPos;
            newNode.maxLootCharges = 2;
            newNode.replenishTurns = 6;
            newNode.customExpeditionTurns = 1;
            newNode.placeholderColor = new Color(0.4f, 0.55f, 0.65f, 1f);

            if (database.biomes != null && database.biomes.Count > 0)
                newNode.biome = database.biomes[0];

            AssetDatabase.CreateAsset(newNode, assetPath);
            AssetDatabase.SaveAssets();

            if (database.mapNodes == null)
                database.mapNodes = new List<MapNodeDefinition>();

            database.mapNodes.Add(newNode);
            EditorUtility.SetDirty(database);

            selectedNodeIndex = database.mapNodes.Count - 1;
            Repaint();
        }

        private void DeleteNode(int index)
        {
            if (database.mapNodes == null || index < 0 || index >= database.mapNodes.Count)
                return;

            MapNodeDefinition nodeToDelete = database.mapNodes[index];
            database.mapNodes.RemoveAt(index);
            EditorUtility.SetDirty(database);

            // Eliminar conexiones de viento que hagan referencia a este nodo
            if (database.windPatterns != null)
            {
                foreach (WindPatternDefinition pattern in database.windPatterns)
                {
                    if (pattern == null || pattern.connections == null) continue;
                    pattern.connections.RemoveAll(c => c.fromNodeIndex == index || c.toNodeIndex == index);

                    // Reajustar índices mayores
                    foreach (WindConnection c in pattern.connections)
                    {
                        if (c.fromNodeIndex > index) c.fromNodeIndex--;
                        if (c.toNodeIndex > index) c.toNodeIndex--;
                    }
                    EditorUtility.SetDirty(pattern);
                }
            }

            if (nodeToDelete != null)
            {
                string path = AssetDatabase.GetAssetPath(nodeToDelete);
                if (!string.IsNullOrEmpty(path))
                    AssetDatabase.DeleteAsset(path);
            }

            selectedNodeIndex = -1;
            SaveAll();
            Repaint();
        }

        private void CreateNewWindPattern()
        {
            const string folder = "Assets/Data/Winds";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Data", "Winds");

            int nextNum = database.windPatterns != null ? database.windPatterns.Count + 1 : 1;
            string assetPath = $"{folder}/WindPattern_{nextNum}.asset";

            WindPatternDefinition newPattern = ScriptableObject.CreateInstance<WindPatternDefinition>();
            newPattern.patternId = $"pattern_{nextNum}";
            newPattern.patternName = $"Patrón {nextNum}: Nuevo Viento";
            newPattern.dramaticSubtitle = "Corrientes inexploradas azotan la región.";
            newPattern.visualWindAngle = 45f;
            newPattern.connections = new List<WindConnection>();

            AssetDatabase.CreateAsset(newPattern, assetPath);
            AssetDatabase.SaveAssets();

            if (database.windPatterns == null)
                database.windPatterns = new List<WindPatternDefinition>();

            database.windPatterns.Add(newPattern);
            EditorUtility.SetDirty(database);

            activePatternIndex = database.windPatterns.Count - 1;
            Repaint();
        }

        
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

    }
}
