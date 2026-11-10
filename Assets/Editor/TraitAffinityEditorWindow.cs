using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Herramienta visual de Editor para inspeccionar y calibrar la matriz interna
    /// de afinidad oculta entre rasgos y personalidades.
    /// Permite ajustar interactivamente la compatibilidad entre cada par de rasgos
    /// mediante una cuadrícula visual y guardarla en un ScriptableObject.
    /// </summary>
    public class TraitAffinityEditorWindow : EditorWindow
    {
        private const string DefaultAssetPath = "Assets/Data/TraitCompatibilityMatrix.asset";
        private const string DatabaseAssetPath = "Assets/Data/GameDatabase.asset";

        [MenuItem("Shifting Winds/Matriz de Afinidad de Rasgos %#t", priority = 2)]
        public static void Open()
        {
            TraitAffinityEditorWindow window = GetWindow<TraitAffinityEditorWindow>("Afinidad de Rasgos", true);
            window.minSize = new Vector2(850f, 620f);
            window.Show();
        }

        [SerializeField] private TraitCompatibilityMatrix matrix;
        private bool symmetricEditing = true;
        private Vector2 scrollPos;

        // Par seleccionado para ajuste fino
        private int selectedRowIndex = 0;
        private int selectedColIndex = 1;

        // Lista de rasgos editables (excluyendo 'None')
        private readonly List<TraitId> validTraits = new List<TraitId>();

        private void OnEnable()
        {
            PopulateTraits();
            EnsureMatrixLoaded();
        }

        private void PopulateTraits()
        {
            validTraits.Clear();
            foreach (TraitId id in Enum.GetValues(typeof(TraitId)))
            {
                if (id != TraitId.None)
                    validTraits.Add(id);
            }
        }

        private void EnsureMatrixLoaded()
        {
            if (matrix != null)
                return;

            // 1. Intentar cargar desde ruta conocida
            matrix = AssetDatabase.LoadAssetAtPath<TraitCompatibilityMatrix>(DefaultAssetPath);

            // 2. Si no existe, revisar GameDatabase
            if (matrix == null)
            {
                GameDatabase db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabaseAssetPath);
                if (db != null && db.traitCompatibility != null)
                    matrix = db.traitCompatibility;
            }
        }

        private void OnGUI()
        {
            DrawHeader();

            if (matrix == null)
            {
                DrawMissingAssetPanel();
                return;
            }

            DrawToolbar();
            EditorGUILayout.Space(8);

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            DrawCompatibilityGrid();
            EditorGUILayout.Space(12);
            DrawDetailInspector();
            EditorGUILayout.Space(12);
            DrawSimulator();
            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("⚖️ MATRIZ DE COMPATIBILIDAD DE RASGOS", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Ayuda / Cómo funciona", EditorStyles.miniButton, GUILayout.Width(140)))
            {
                EditorUtility.DisplayDialog(
                    "Sistema de Afinidad y Convivencia",
                    "Al compartir sala, los tripulantes realizan una tirada de azar para determinar si su relación mejora o empeora.\n\n" +
                    "La matriz define pesos ocultos para el jugador:\n" +
                    "• Positiva (> 0): Aumenta drásticamente la probabilidad de conectar y subir afinidad.\n" +
                    "• Neutra (= 0): Interacción estándar equilibrada (50% azar).\n" +
                    "• Negativa (< 0): Favorece discusiones y fricción entre los personajes.\n\n" +
                    "Estados de la relación:\n" +
                    "Enemigos (<= -50) | Rivalidad (<= -15) | Neutral | Amistad (>= 15) | Amor (>= 50).\n\n" +
                    "Buffs de Producción:\n" +
                    "Amor (+25%) y Amistad (+15%) mejoran el rendimiento en Cocina y Taller. Rivalidad (-15%) y Enemigos (-30%) lo penalizan.",
                    "Entendido");
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField(
                "Calibra la química interna entre personalidades. Estos valores son ocultos para el jugador y gobiernan el azar ponderado al convivir.",
                EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawMissingAssetPanel()
        {
            EditorGUILayout.Space(20);
            EditorGUILayout.HelpBox("No hay ningún asset de 'TraitCompatibilityMatrix' cargado actualmente.", MessageType.Warning);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Crear Matriz en Assets/Data/TraitCompatibilityMatrix.asset", GUILayout.Height(36)))
            {
                CreateAndAssignMatrixAsset();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);
            matrix = (TraitCompatibilityMatrix)EditorGUILayout.ObjectField("O asignar asset existente:", matrix, typeof(TraitCompatibilityMatrix), false);
        }

        private void CreateAndAssignMatrixAsset()
        {
            TraitCompatibilityMatrix newAsset = ScriptableObject.CreateInstance<TraitCompatibilityMatrix>();
            newAsset.SetDefaultCompatibilities();

            if (!AssetDatabase.IsValidFolder("Assets/Data"))
                AssetDatabase.CreateFolder("Assets", "Data");

            AssetDatabase.CreateAsset(newAsset, DefaultAssetPath);

            GameDatabase db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabaseAssetPath);
            if (db != null)
            {
                db.traitCompatibility = newAsset;
                EditorUtility.SetDirty(db);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            matrix = newAsset;
            EditorUtility.SetDirty(matrix);
            Debug.Log($"[ShiftingWinds] Creado nuevo asset de afinidad en {DefaultAssetPath}");
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            matrix = (TraitCompatibilityMatrix)EditorGUILayout.ObjectField(matrix, typeof(TraitCompatibilityMatrix), false, GUILayout.Width(250));

            symmetricEditing = GUILayout.Toggle(symmetricEditing, "Edición Simétrica (A↔B)", EditorStyles.toolbarButton, GUILayout.Width(160));

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Valores Predeterminados (Presets)", EditorStyles.toolbarButton, GUILayout.Width(190)))
            {
                if (EditorUtility.DisplayDialog("Restablecer Presets", "¿Cargar los valores predeterminados de afinidad entre rasgos?", "Sí, cargar", "Cancelar"))
                {
                    Undo.RecordObject(matrix, "Reset Default Presets");
                    matrix.SetDefaultCompatibilities();
                    EditorUtility.SetDirty(matrix);
                    AssetDatabase.SaveAssets();
                }
            }

            if (GUILayout.Button("Todo Neutro (0)", EditorStyles.toolbarButton, GUILayout.Width(110)))
            {
                if (EditorUtility.DisplayDialog("Limpiar Matriz", "¿Poner a 0 todas las compatibilidades?", "Sí, limpiar", "Cancelar"))
                {
                    Undo.RecordObject(matrix, "Clear Compatibility Matrix");
                    matrix.Clear();
                    EditorUtility.SetDirty(matrix);
                    AssetDatabase.SaveAssets();
                }
            }

            GUI.backgroundColor = new Color(0.3f, 0.75f, 0.4f);
            if (GUILayout.Button("💾 Guardar Asset", EditorStyles.toolbarButton, GUILayout.Width(110)))
            {
                EditorUtility.SetDirty(matrix);
                AssetDatabase.SaveAssets();
                ShowNotification(new GUIContent("¡Asset guardado con éxito!"));
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.EndHorizontal();
        }

        private void DrawCompatibilityGrid()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Leyenda de colores
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Cuadrícula de Afinidades:", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();

            Color oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.2f, 0.7f, 0.3f);
            GUILayout.Box(" Positiva (+1.0) ", GUILayout.Height(18));
            GUI.backgroundColor = new Color(0.4f, 0.45f, 0.5f);
            GUILayout.Box(" Neutra (0.0) ", GUILayout.Height(18));
            GUI.backgroundColor = new Color(0.85f, 0.25f, 0.2f);
            GUILayout.Box(" Negativa (-1.0) ", GUILayout.Height(18));
            GUI.backgroundColor = oldBg;

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(6);

            const float labelWidth = 100f;
            const float cellWidth = 65f;
            const float cellHeight = 28f;

            // Fila de encabezado (columnas)
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(labelWidth);
            for (int j = 0; j < validTraits.Count; j++)
            {
                string colName = validTraits[j].ToString();
                if (colName.Length > 8) colName = colName.Substring(0, 7) + ".";

                GUIStyle colStyle = new GUIStyle(EditorStyles.miniBoldLabel)
                {
                    alignment = TextAnchor.MiddleCenter
                };
                GUILayout.Label(colName, colStyle, GUILayout.Width(cellWidth));
            }
            EditorGUILayout.EndHorizontal();

            // Filas
            for (int i = 0; i < validTraits.Count; i++)
            {
                TraitId traitA = validTraits[i];

                EditorGUILayout.BeginHorizontal();

                // Etiqueta de fila a la izquierda
                GUIStyle rowStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleRight
                };
                GUILayout.Label(traitA.ToString(), rowStyle, GUILayout.Width(labelWidth), GUILayout.Height(cellHeight));

                // Celdas
                for (int j = 0; j < validTraits.Count; j++)
                {
                    TraitId traitB = validTraits[j];
                    float currentVal = matrix.GetCompatibility(traitA, traitB);

                    // Estilo y color de la celda según valor
                    if (currentVal > 0.05f)
                        GUI.backgroundColor = new Color(0.2f, 0.75f, 0.35f);
                    else if (currentVal < -0.05f)
                        GUI.backgroundColor = new Color(0.9f, 0.25f, 0.22f);
                    else
                        GUI.backgroundColor = new Color(0.35f, 0.38f, 0.42f);

                    // Resaltar la celda seleccionada
                    bool isSelected = (i == selectedRowIndex && j == selectedColIndex);
                    if (isSelected)
                        GUI.backgroundColor = Color.Lerp(GUI.backgroundColor, Color.yellow, 0.4f);

                    string cellText = currentVal > 0.05f ? $"+{currentVal:0.#}" : (currentVal < -0.05f ? $"{currentVal:0.#}" : "0");

                    if (GUILayout.Button(cellText, GUILayout.Width(cellWidth), GUILayout.Height(cellHeight)))
                    {
                        selectedRowIndex = i;
                        selectedColIndex = j;

                        // Click cicla: 0 -> +1.0 -> -1.0 -> 0
                        float nextVal = 0f;
                        if (Mathf.Approximately(currentVal, 0f))
                            nextVal = 1.0f;
                        else if (currentVal > 0f)
                            nextVal = -1.0f;
                        else
                            nextVal = 0f;

                        Undo.RecordObject(matrix, $"Change Affinity {traitA}-{traitB}");
                        matrix.SetCompatibility(traitA, traitB, nextVal, symmetricEditing);
                        EditorUtility.SetDirty(matrix);
                    }
                }

                GUI.backgroundColor = oldBg;
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawDetailInspector()
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= validTraits.Count ||
                selectedColIndex < 0 || selectedColIndex >= validTraits.Count)
                return;

            TraitId traitA = validTraits[selectedRowIndex];
            TraitId traitB = validTraits[selectedColIndex];
            float currentVal = matrix.GetCompatibility(traitA, traitB);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"🔬 AJUSTE FINO: {traitA} ↔ {traitB}", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Valor exacto de afinidad (-2.0 a +2.0):", GUILayout.Width(220));

            EditorGUI.BeginChangeCheck();
            float newVal = EditorGUILayout.Slider(currentVal, -2f, 2f);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(matrix, $"Slider Affinity {traitA}-{traitB}");
                matrix.SetCompatibility(traitA, traitB, (float)Math.Round(newVal, 2), symmetricEditing);
                EditorUtility.SetDirty(matrix);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(225);

            Color oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.9f, 0.25f, 0.22f);
            if (GUILayout.Button("− Negativa (-1.0)", GUILayout.Width(130)))
            {
                Undo.RecordObject(matrix, $"Set Negative {traitA}-{traitB}");
                matrix.SetCompatibility(traitA, traitB, -1.0f, symmetricEditing);
                EditorUtility.SetDirty(matrix);
            }

            GUI.backgroundColor = new Color(0.4f, 0.45f, 0.5f);
            if (GUILayout.Button("0 Neutra (0.0)", GUILayout.Width(110)))
            {
                Undo.RecordObject(matrix, $"Set Neutral {traitA}-{traitB}");
                matrix.SetCompatibility(traitA, traitB, 0.0f, symmetricEditing);
                EditorUtility.SetDirty(matrix);
            }

            GUI.backgroundColor = new Color(0.2f, 0.75f, 0.35f);
            if (GUILayout.Button("+ Positiva (+1.0)", GUILayout.Width(130)))
            {
                Undo.RecordObject(matrix, $"Set Positive {traitA}-{traitB}");
                matrix.SetCompatibility(traitA, traitB, 1.0f, symmetricEditing);
                EditorUtility.SetDirty(matrix);
            }

            GUI.backgroundColor = oldBg;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        private void DrawSimulator()
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= validTraits.Count ||
                selectedColIndex < 0 || selectedColIndex >= validTraits.Count)
                return;

            TraitId traitA = validTraits[selectedRowIndex];
            TraitId traitB = validTraits[selectedColIndex];
            float synergy = matrix.GetCompatibility(traitA, traitB);

            // Simulación de tirada
            float baseChance = 0.50f;
            float weight = 0.10f;
            float positiveChance = Mathf.Clamp(baseChance + (synergy * weight), 0.05f, 0.95f) * 100f;
            float negativeChance = 100f - positiveChance;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("🎮 SIMULADOR DE INTERACCIÓN:", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                $"Si un tripulante con [{traitA}] comparte sala con otro de [{traitB}]:\n" +
                $"• Sinergia acumulada: {synergy:+0.00;-0.00;0.00}\n" +
                $"• Probabilidad de interacción positiva: {positiveChance:0.0}%\n" +
                $"• Probabilidad de roce / discusión: {negativeChance:0.0}%\n" +
                $"• Al prosperar a Amistad/Amor: +15% a +25% producción en Cocina/Taller.\n" +
                $"• Si caen en Rivalidad/Enemigos: -15% a -30% producción.",
                MessageType.Info);

            EditorGUILayout.EndVertical();
        }
    }
}
