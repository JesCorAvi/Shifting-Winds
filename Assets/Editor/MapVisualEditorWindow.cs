using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Suite de herramientas visuales para desarrolladores y diseñadores de Shifting Winds.
    /// Permite editar interactivamente la distribución de nodos arrastrándolos con el ratón
    /// en un canvas 2D, conectar rutas de viento con flechas direccionales, ajustar biomas,
    /// asignar assets de artistas y calibrar la economía y las traducciones sin tocar código.
    /// </summary>
    public class MapVisualEditorWindow : EditorWindow
    {
        [MenuItem("Shifting Winds/Editor Visual de Nodos y Vientos %#w", priority = 0)]
        public static void Open()
        {
            MapVisualEditorWindow window = GetWindow<MapVisualEditorWindow>("Mapa y Vientos", true);
            window.minSize = new Vector2(980f, 650f);
            window.Show();
        }

        private int activeTab = 0;
        private readonly string[] tabLabels = new string[]
        {
            "🗺 Canvas del Mapa (Drag & Drop)",
            "🍃 Vientos y Rutas",
            "🌲 Biomas y Assets de Artistas",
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
                    DrawBiomesTab();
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

        // =========================================================================
        // PESTAÑA 0: CANVAS 2D INTERACTIVO (DRAG & DROP DE NODOS)
        // =========================================================================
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

            GUILayout.Label("🍃 Patrón de viento visible:", EditorStyles.boldLabel, GUILayout.Width(170));
            if (database.windPatterns != null && database.windPatterns.Count > 0)
            {
                string[] patternNames = database.windPatterns
                    .Select((p, idx) => p != null ? $"[{idx + 1}] {p.patternName}" : $"[{idx + 1}] Sin asignar")
                    .ToArray();
                activePatternIndex = EditorGUILayout.Popup(activePatternIndex, patternNames, GUILayout.Width(260));
            }

            GUILayout.Space(15);
            snapToGrid = GUILayout.Toggle(snapToGrid, "📐 Ajustar a cuadrícula (10px)", GUILayout.Width(200));

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("➕ Crear Nodo", GUILayout.Width(110)))
            {
                CreateNewNode(Vector2.zero);
            }

            if (GUILayout.Button("🎯 Centrar Nodos", GUILayout.Width(110)))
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
                    Rect iconRect = new Rect(pos.x - 12f, pos.y - 12f, 24f, 24f);
                    GUI.DrawTexture(iconRect, icon.texture, ScaleMode.ScaleToFit);
                }
                else
                {
                    string symbol = Phase1UIController.GetBiomeSymbol(node.biome);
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
                            menu.AddItem(new GUIContent("🎯 Centrar posición a (0,0)"), false, () =>
                            {
                                Undo.RecordObject(targetNode, "Centrar Nodo");
                                targetNode.mapPosition = Vector2.zero;
                                EditorUtility.SetDirty(targetNode);
                            });
                            menu.AddItem(new GUIContent("🗑 Eliminar este nodo"), false, () => DeleteNode(rightClickedNode));
                        }
                        else
                        {
                            menu.AddItem(new GUIContent("➕ Crear nuevo nodo aquí"), false, () => CreateNewNode(worldMapCoord));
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
                    "Selecciona un nodo en el canvas haciendo clic sobre él, o pulsa '➕ Crear Nodo'.\n\n" +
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
            if (GUILayout.Button("🔍 Ping Asset"))
            {
                Selection.activeObject = node;
                EditorGUIUtility.PingObject(node);
            }

            GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
            if (GUILayout.Button("🗑 Eliminar Nodo"))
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

            if (GUILayout.Button("➕ Nuevo Patrón", GUILayout.Width(130)))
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
            EditorGUILayout.LabelField("➕ Añadir Conexión Direccional", EditorStyles.boldLabel);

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

                    string favSymbol = conn.isFavorable ? "⚡ [A Favor]" : (conn.turnsModifier > 0 ? "🌪 [Lento]" : "💨 [Normal]");
                    EditorGUILayout.LabelField($"#{i + 1}:  {fromName}   ──▶   {toName}    {favSymbol}", EditorStyles.boldLabel);

                    if (GUILayout.Button("⇄ Invertir", GUILayout.Width(75)))
                    {
                        int temp = conn.fromNodeIndex;
                        conn.fromNodeIndex = conn.toNodeIndex;
                        conn.toNodeIndex = temp;
                        EditorUtility.SetDirty(pattern);
                    }

                    GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
                    if (GUILayout.Button("🗑 Quitar", GUILayout.Width(65)))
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
        private void DrawBiomesTab()
        {
            if (database.biomes == null || database.biomes.Count == 0)
            {
                EditorGUILayout.HelpBox("No hay biomas definidos en la base de datos.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(
                "Configuración visual y de balance de los 10 Biomas + Hub.\n" +
                "Los artistas pueden arrastrar aquí directamente los sprites de cielo, paisaje de suelo e icono de pin.",
                MessageType.Info);

            biomesScroll = EditorGUILayout.BeginScrollView(biomesScroll);

            for (int i = 0; i < database.biomes.Count; i++)
            {
                BiomeDefinition biome = database.biomes[i];
                if (biome == null) continue;

                Undo.RecordObject(biome, "Modificar Bioma");

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                // Cabecera con swatch de color
                EditorGUILayout.BeginHorizontal();
                Color prevC = GUI.color;
                GUI.color = biome.ambientColor;
                GUILayout.Box("", GUILayout.Width(24), GUILayout.Height(24));
                GUI.color = prevC;
                EditorGUILayout.LabelField($"{biome.displayName} ({biome.category})", EditorStyles.boldLabel);
                EditorGUILayout.EndHorizontal();

                biome.displayName = EditorGUILayout.TextField("Nombre Visible", biome.displayName);
                biome.description = EditorGUILayout.TextField("Descripción", biome.description);

                EditorGUILayout.BeginHorizontal();
                // Arte
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("🎨 Slots de Arte (Artistas):", EditorStyles.boldLabel);
                biome.backgroundSky = (Sprite)EditorGUILayout.ObjectField("Cielo de fondo", biome.backgroundSky, typeof(Sprite), false);
                biome.groundLandscape = (Sprite)EditorGUILayout.ObjectField("Paisaje de suelo", biome.groundLandscape, typeof(Sprite), false);
                biome.mapPinIcon = (Sprite)EditorGUILayout.ObjectField("Icono del mapa (Pin)", biome.mapPinIcon, typeof(Sprite), false);
                biome.ambientColor = EditorGUILayout.ColorField("Color ambiental", biome.ambientColor);
                biome.groundColor = EditorGUILayout.ColorField("Color del suelo", biome.groundColor);
                EditorGUILayout.EndVertical();

                // Balance
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField("⚖ Parámetros Base (Diseño):", EditorStyles.boldLabel);
                biome.defaultFood = EditorGUILayout.IntSlider("Comida base", biome.defaultFood, 0, 30);
                biome.defaultMaterials = EditorGUILayout.IntSlider("Materiales base", biome.defaultMaterials, 0, 30);
                biome.defaultLootCharges = EditorGUILayout.IntSlider("Cargas de botín", biome.defaultLootCharges, 0, 5);
                biome.replenishTurns = EditorGUILayout.IntSlider("Turnos recarga", biome.replenishTurns, 1, 15);
                biome.defaultExpeditionTurns = EditorGUILayout.IntSlider("Turnos expedición", biome.defaultExpeditionTurns, 1, 5);
                biome.dangerChance = EditorGUILayout.Slider("Prob. Peligro", biome.dangerChance, 0f, 1f);
                biome.favoredTrait = (TraitId)EditorGUILayout.EnumPopup("Rasgo favorecido", biome.favoredTrait);
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(4);

                if (GUI.changed)
                {
                    EditorUtility.SetDirty(biome);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        // =========================================================================
        // PESTAÑA 3: ECONOMÍA Y BALANCE GLOBAL
        // =========================================================================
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
            EditorGUILayout.LabelField("🎲 Generación Procedural y Rejugabilidad", EditorStyles.boldLabel);
            config.randomizeNodesOnNewRun = EditorGUILayout.Toggle("Aleatorizar nodos en cada partida", config.randomizeNodesOnNewRun);
            config.randomizeStartingWind = EditorGUILayout.Toggle("Aleatorizar viento inicial al empezar", config.randomizeStartingWind);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📦 Recursos Iniciales", EditorStyles.boldLabel);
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
            EditorGUILayout.LabelField("📈 Progresión de Dificultad (Presión)", EditorStyles.boldLabel);
            config.difficultyTierTurns = EditorGUILayout.IntSlider("Turnos por nivel de dificultad", config.difficultyTierTurns, 2, 20);
            config.difficultyMaxTier = EditorGUILayout.IntSlider("Nivel máximo de dificultad", config.difficultyMaxTier, 1, 10);
            config.difficultyHullWearPerTier = EditorGUILayout.Slider("Desgaste extra de casco por nivel", config.difficultyHullWearPerTier, 0f, 3f);
            config.difficultyEventChancePerTier = EditorGUILayout.Slider("Prob. evento extra por nivel", config.difficultyEventChancePerTier, 0f, 0.2f);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("💨 Vientos y Navegación", EditorStyles.boldLabel);
            config.windCycleTurns = EditorGUILayout.IntSlider("Turnos base de rotación de viento", config.windCycleTurns, 1, 10);
            config.lootMaxParty = EditorGUILayout.IntSlider("Máximo tripulantes por expedición", config.lootMaxParty, 1, 5);
            config.landedDangerChance = EditorGUILayout.Slider("Peligro base al saquear", config.landedDangerChance, 0f, 1f);
            EditorGUILayout.EndVertical();

            if (GUI.changed)
            {
                EditorUtility.SetDirty(config);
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
            locSearchFilter = EditorGUILayout.TextField("🔍 Filtrar por clave o texto:", locSearchFilter);
            if (GUILayout.Button("Limpiar", GUILayout.Width(70)))
                locSearchFilter = "";
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);

            // Añadir nueva clave
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("➕ Añadir Nueva Traducción", EditorStyles.boldLabel);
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
                if (GUILayout.Button("✕", GUILayout.Width(25)))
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
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ShiftingWinds] Todos los cambios guardados correctamente en los assets.");
        }
    }
}
