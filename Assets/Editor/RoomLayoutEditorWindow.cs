using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Ventana de editor para colocar manualmente las 8 bahías interiores sobre el
    /// casco del barco. Permite arrastrar cada bahía, fijar coordenadas exactas,
    /// ajustar a rejilla / otras bahías / guías de las celdas del arte, y aplicar
    /// reglas de alineación y distribución. Los cambios se guardan en ShipLayout.asset.
    /// </summary>
    public partial class RoomLayoutEditorWindow : EditorWindow
    {
        private const string LayoutAssetPath = "Assets/Data/ShipLayout.asset";
        private const string HullSpritePath = "Assets/Sprites/Barco/barco_sprite_v3.png";
        private const string RoomsFolder = "Assets/Sprites/Rooms";

        private const int SlotCount = 8;
        private const int ColumnCount = 4;
        private const float SidePanelWidth = 340f;
        private const float MinZoom = 0.25f;
        private const float MaxZoom = 2.5f;
        private const float DefaultGridStep = 20f;

        // Rectángulo del contenedor de arte del casco dentro del elemento Ship (GameUI.uss).
        private static readonly Rect HullArtRect = new Rect(-553.5f, -105.1f, 2003.34f, 1001.67f);
        private static readonly Vector2 FallbackShipSize = new Vector2(1200f, 892f);
        private static readonly Vector2 FallbackRoomSize = new Vector2(149f, 77f);

        private ShipLayout layout;
        private Sprite hullSprite;
        private Sprite[] previewSprites = new Sprite[SlotCount];

        private int selectedSlot;
        private int dragSlot = -1;
        private Vector2 dragOffsetLocal;
        private bool dragging;
        private bool panning;
        private Vector2 panStartMouse;
        private Vector2 panStartValue;
        private Rect previewRect;
        private float zoom = 1f;
        private Vector2 panOffset;

        private bool showGrid = true;
        private float gridStep = DefaultGridStep;
        private bool snapToGrid = true;
        private bool snapToBays = true;
        private bool snapToArtGuides = true;
        private float snapScreenPixels = 6f;
        private bool showArtGuides = true;
        private bool showRoomPreview = true;
        private bool showBuildPill = true;
        private bool showRulers = true;

        private Vector2 artGuideOrigin = new Vector2(307.4f, 664.6f);
        private float artGuidePitchX = 166.4f;
        private float artGuidePitchY = 90f;
        private Vector2 artGuideSize = new Vector2(149f, 77f);

        private float rowSpacingUi = 90f;
        private Vector2 sideScroll;
        private string status;
        private float statusUntil;
        private bool statusVisibleThisFrame;

        private GUIStyle slotLabelStyle;
        private GUIStyle pillLabelStyle;
        private GUIStyle rulerStyle;

        [MenuItem("Shifting Winds/Editor de Bahías (Salas)")]
        private static void OpenWindow()
        {
            RoomLayoutEditorWindow window = GetWindow<RoomLayoutEditorWindow>("Bahías del Barco");
            window.minSize = new Vector2(1100f, 700f);
            window.Show();
        }

        private void OnEnable()
        {
            LoadAssets();
        }

        private void LoadAssets()
        {
            layout = AssetDatabase.LoadAssetAtPath<ShipLayout>(LayoutAssetPath);
            hullSprite = AssetDatabase.LoadAssetAtPath<Sprite>(HullSpritePath);
            if (previewSprites[0] == null)
                previewSprites[0] = LoadRoomSprite("Room_Workshop.png");
            if (previewSprites[1] == null)
                previewSprites[1] = LoadRoomSprite("Room_Bunks.png");
            if (previewSprites[2] == null)
                previewSprites[2] = LoadRoomSprite("Room_Kitchen.png");
            EnsureStyles();
        }

        private static Sprite LoadRoomSprite(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{RoomsFolder}/{fileName}");
        }

        private void EnsureStyles()
        {
            if (slotLabelStyle == null)
            {
                slotLabelStyle = new GUIStyle(EditorStyles.miniBoldLabel)
                {
                    alignment = TextAnchor.UpperLeft,
                    fontSize = 10
                };
                slotLabelStyle.normal.textColor = Color.white;
            }
            if (pillLabelStyle == null)
            {
                pillLabelStyle = new GUIStyle(EditorStyles.miniBoldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 9
                };
                pillLabelStyle.normal.textColor = new Color(0.20f, 0.14f, 0.06f);
            }
            if (rulerStyle == null)
            {
                rulerStyle = new GUIStyle(EditorStyles.miniLabel) { fontSize = 9 };
                rulerStyle.normal.textColor = new Color(0.65f, 0.72f, 0.82f);
            }
        }

        private void OnGUI()
        {
            if (layout == null)
                LoadAssets();

            if (layout == null)
            {
                EditorGUILayout.HelpBox(
                    $"No se encontró {LayoutAssetPath}. Comprueba que el asset existe.",
                    MessageType.Error);
                return;
            }

            EnsureStyles();
            DrawToolbar();

            float headerHeight = 24f + (statusVisibleThisFrame ? 38f : 0f);
            Rect contentRect = new Rect(
                4f,
                headerHeight,
                Mathf.Max(400f, position.width - 8f),
                Mathf.Max(240f, position.height - headerHeight - 6f));
            float previewWidth = Mathf.Max(320f, contentRect.width - SidePanelWidth - 6f);
            previewRect = new Rect(contentRect.x, contentRect.y, previewWidth, contentRect.height);
            Rect sideRect = new Rect(
                previewRect.xMax + 6f,
                contentRect.y,
                SidePanelWidth,
                contentRect.height);

            GUILayout.BeginArea(previewRect);
            DrawPreviewArea();
            GUILayout.EndArea();

            GUILayout.BeginArea(sideRect);
            DrawSidePanel();
            GUILayout.EndArea();

            HandlePreviewEvents(Event.current);

            if (!string.IsNullOrEmpty(status) && Time.realtimeSinceStartup < statusUntil)
                Repaint();
        }

        private void DrawToolbar()
        {
            statusVisibleThisFrame = !string.IsNullOrEmpty(status) && Time.realtimeSinceStartup < statusUntil;

            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Guardar", EditorStyles.toolbarButton, GUILayout.Width(72f)))
                SaveLayout();
            if (GUILayout.Button("Recargar", EditorStyles.toolbarButton, GUILayout.Width(72f)))
                ReloadLayout();
            if (Application.isPlaying &&
                GUILayout.Button("Aplicar al juego", EditorStyles.toolbarButton, GUILayout.Width(110f)))
            {
                RefreshGame();
                SetStatus("Posiciones aplicadas al juego en ejecución.");
            }

            if (GUILayout.Button("Enfocar bahías", EditorStyles.toolbarButton, GUILayout.Width(100f)))
                FocusRoomArea();
            if (GUILayout.Button("Vista completa", EditorStyles.toolbarButton, GUILayout.Width(96f)))
                ResetView();

            GUILayout.FlexibleSpace();
            GUILayout.Label("Ctrl+Z deshace · Guarda para persistir", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            if (statusVisibleThisFrame)
                EditorGUILayout.HelpBox(status, MessageType.Info);
        }

        private void DrawSidePanel()
        {
            GUILayout.BeginVertical();
            sideScroll = EditorGUILayout.BeginScrollView(sideScroll);

            EditorGUILayout.LabelField("Bahías interiores", EditorStyles.boldLabel);
            DrawSlotSelector();
            EditorGUILayout.Space(6f);

            DrawSelectedSlotSection();
            EditorGUILayout.Space(6f);
            DrawSnappingSection();
            EditorGUILayout.Space(6f);
            DrawArtGuideSection();
            EditorGUILayout.Space(6f);
            DrawAlignmentRules();
            EditorGUILayout.Space(6f);
            DrawActions();

            EditorGUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        private void DrawSlotSelector()
        {
            for (int row = 0; row < 2; row++)
            {
                GUILayout.BeginHorizontal();
                for (int col = 0; col < ColumnCount; col++)
                {
                    int slot = row * ColumnCount + col;
                    Color previous = GUI.backgroundColor;
                    if (slot == selectedSlot)
                        GUI.backgroundColor = new Color(1f, 0.82f, 0.35f);
                    if (GUILayout.Button($"B{slot + 1}\n{(row == 0 ? "Sup." : "Inf.")} {col + 1}", GUILayout.Height(36f)))
                    {
                        selectedSlot = slot;
                        Repaint();
                    }
                    GUI.backgroundColor = previous;
                }
                GUILayout.EndHorizontal();
            }
        }

        private void DrawSelectedSlotSection()
        {
            EditorGUILayout.LabelField($"Bahía {selectedSlot + 1}", EditorStyles.boldLabel);
            if (layout.slotPositions == null || selectedSlot >= layout.slotPositions.Count)
            {
                EditorGUILayout.HelpBox("La lista de posiciones no tiene 8 entradas.", MessageType.Error);
                if (GUILayout.Button("Inicializar 8 posiciones con las guías"))
                    InitializeSlotsFromGuides();
                return;
            }

            Vector2 shipCenter = CanvasToShip(layout.slotPositions[selectedSlot]);
            Vector2 newCenter = EditorGUILayout.Vector2Field("Centro (UI del barco)", shipCenter);
            if (newCenter != shipCenter)
                SetSlotFromShipCenter(selectedSlot, newCenter);

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.Vector2Field("Canvas (asset)", layout.slotPositions[selectedSlot]);
                EditorGUILayout.Vector2Field("Tamaño de bahía", GetRoomSize());
            }

            EditorGUILayout.LabelField(
                $"Fila {(selectedSlot / ColumnCount == 0 ? "superior" : "inferior")} · Columna {selectedSlot % ColumnCount + 1}",
                EditorStyles.miniLabel);

            Sprite preview = previewSprites[selectedSlot];
            Sprite newPreview = (Sprite)EditorGUILayout.ObjectField("Sala de previsualización", preview, typeof(Sprite), false);
            if (newPreview != preview)
                previewSprites[selectedSlot] = newPreview;
        }

        private void DrawSnappingSection()
        {
            EditorGUILayout.LabelField("Imán y rejilla", EditorStyles.boldLabel);
            showGrid = EditorGUILayout.Toggle("Mostrar rejilla", showGrid);
            using (new EditorGUI.DisabledScope(!showGrid))
                gridStep = Mathf.Max(1f, EditorGUILayout.FloatField("Paso de rejilla (px UI)", gridStep));

            snapToGrid = EditorGUILayout.Toggle("Ajustar a rejilla", snapToGrid);
            snapToBays = EditorGUILayout.Toggle("Ajustar a otras bahías", snapToBays);
            snapToArtGuides = EditorGUILayout.Toggle("Ajustar a guías del arte", snapToArtGuides);
            using (new EditorGUI.DisabledScope(!(snapToGrid || snapToBays || snapToArtGuides)))
                snapScreenPixels = EditorGUILayout.Slider("Umbral del imán (px pantalla)", snapScreenPixels, 2f, 20f);

            showRulers = EditorGUILayout.Toggle("Mostrar coordenadas en el lienzo", showRulers);
            showRoomPreview = EditorGUILayout.Toggle("Mostrar arte de salas", showRoomPreview);
            showBuildPill = EditorGUILayout.Toggle("Mostrar botón CONSTRUIR", showBuildPill);
        }

        private void DrawArtGuideSection()
        {
            EditorGUILayout.LabelField("Guías de bahías del arte (2×4)", EditorStyles.boldLabel);
            showArtGuides = EditorGUILayout.Toggle("Mostrar guías", showArtGuides);
            using (new EditorGUI.DisabledScope(!showArtGuides))
            {
                artGuideOrigin = EditorGUILayout.Vector2Field("Centro bahía 1", artGuideOrigin);
                artGuidePitchX = EditorGUILayout.FloatField("Paso horizontal", artGuidePitchX);
                artGuidePitchY = EditorGUILayout.FloatField("Paso vertical", artGuidePitchY);
                artGuideSize = EditorGUILayout.Vector2Field("Tamaño de celda", artGuideSize);
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Capturar desde las bahías"))
                CaptureGuidesFromSlots();
            if (GUILayout.Button("Aplicar guías a las 8"))
                ApplyGuidesToSlots();
            GUILayout.EndHorizontal();
        }

        private void DrawAlignmentRules()
        {
            EditorGUILayout.LabelField("Reglas de alineación", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Fila superior: igualar Y"))
                AlignRow(0);
            if (GUILayout.Button("Fila inferior: igualar Y"))
                AlignRow(1);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Igualar columna de la bahía"))
                AlignColumn();
            if (GUILayout.Button("Distribuir 4 columnas"))
                DistributeColumns();
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Centrar columnas en la guía del arte"))
                CenterColumnsOnGuide();

            rowSpacingUi = EditorGUILayout.FloatField("Separación entre filas (UI)", rowSpacingUi);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Aplicar separación"))
                ApplyRowSpacing();
            if (GUILayout.Button("Capturar separación actual"))
                CaptureRowSpacing();
            GUILayout.EndHorizontal();
        }

        private void DrawActions()
        {
            EditorGUILayout.LabelField("Acciones", EditorStyles.boldLabel);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Guardar en ShipLayout"))
                SaveLayout();
            if (GUILayout.Button("Recargar desde disco"))
                ReloadLayout();
            GUILayout.EndHorizontal();

            if (Application.isPlaying && GUILayout.Button("Aplicar al juego (Play)"))
            {
                RefreshGame();
                SetStatus("Posiciones aplicadas al juego en ejecución.");
            }

            EditorGUILayout.HelpBox(
                "Arrastra con clic izquierdo. Las bahías se guardan en coordenadas canvas; " +
                "aquí se editan en píxeles de la UI del barco. Los cambios se pueden deshacer con Ctrl+Z.",
                MessageType.None);
        }

        private void SetSlotFromShipCenter(int slot, Vector2 shipCenter)
        {
            Undo.RecordObject(layout, "Editar coordenada de bahía");
            layout.slotPositions[slot] = ShipToCanvas(shipCenter);
            MarkDirty();
        }

        private void MarkDirty()
        {
            EditorUtility.SetDirty(layout);
            RefreshGame();
            Repaint();
        }

        private void SaveLayout()
        {
            EditorUtility.SetDirty(layout);
            AssetDatabase.SaveAssets();
            SetStatus("ShipLayout guardado.");
        }

        private void ReloadLayout()
        {
            if (!EditorUtility.DisplayDialog("Recargar layout",
                    "Se perderán los cambios no guardados de la ventana. ¿Continuar?", "Recargar", "Cancelar"))
                return;
            AssetDatabase.ImportAsset(LayoutAssetPath, ImportAssetOptions.ForceUpdate);
            LoadAssets();
            SetStatus("Layout recargado desde disco.");
            Repaint();
        }

        private void RefreshGame()
        {
            if (!Application.isPlaying)
                return;
            ShiftingWinds.GameUIController ui = Object.FindFirstObjectByType<ShiftingWinds.GameUIController>();
            if (ui != null)
                ui.RefreshRoomLayout();
        }

        private void SetStatus(string message)
        {
            status = message;
            statusUntil = Time.realtimeSinceStartup + 4f;
            Repaint();
        }
    }
}
