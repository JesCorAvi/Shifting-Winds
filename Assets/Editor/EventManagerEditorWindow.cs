using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Panel de Control y Gestor Centralizado de Eventos de Shifting Winds.
    /// Permite crear, visualizar, filtrar, editar y eliminar todos los eventos del juego
    /// (Relaciones, Nave, Producción, Mundo, Saqueo y Peligro), redactando los textos
    /// directamente en inglés y español sin depender de tablas externas, así como
    /// forzarlos y probarlos en tiempo real durante Play Mode.
    /// </summary>
    public class EventManagerEditorWindow : EditorWindow
    {
        private const string EventsPath = "Assets/Data/Events";
        private const string DatabaseAssetPath = "Assets/Data/GameDatabase.asset";
        private const string LocalizationAssetPath = "Assets/Data/Localization.asset";

        [MenuItem("Shifting Winds/Gestor Central de Eventos %#e", priority = 3)]
        public static void Open()
        {
            EventManagerEditorWindow window = GetWindow<EventManagerEditorWindow>("Gestor de Eventos", true);
            window.minSize = new Vector2(980f, 680f);
            window.Show();
        }

        private GameDatabase database;
        private LocalizationDatabase localizationDb;
        private List<EventDefinition> allEvents = new List<EventDefinition>();
        private List<EventDefinition> filteredEvents = new List<EventDefinition>();

        private int selectedIndex = -1;
        private int categoryFilter = 0; // 0 = Todos
        private string searchQuery = string.Empty;
        private bool showAdvancedKeys = false;
        private bool foldoutResourceReqs = true;
        private bool foldoutNavReqs = true;
        private bool foldoutCrewReqs = true;

        private Vector2 listScroll;
        private Vector2 detailScroll;

        // Play Mode Debug
        private int debugCrewIndexA = 0;
        private int debugCrewIndexB = 1;

        private readonly string[] categoryLabels = new string[]
        {
            "Todos",
            "Relaciones",
            "Nave (Ship)",
            "Producción",
            "Mundo",
            "Saqueo (Loot)",
            "Peligro (Danger)"
        };

        private void OnEnable()
        {
            LoadDatabase();
            RefreshEventList();
        }

        private void LoadDatabase()
        {
            database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabaseAssetPath);
            if (database != null && database.localization != null)
                localizationDb = database.localization;
            else
                localizationDb = AssetDatabase.LoadAssetAtPath<LocalizationDatabase>(LocalizationAssetPath);
        }

        private void RefreshEventList()
        {
            allEvents.Clear();

            string[] guids = AssetDatabase.FindAssets("t:EventDefinition", new[] { EventsPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                EventDefinition evt = AssetDatabase.LoadAssetAtPath<EventDefinition>(path);
                if (evt != null && !allEvents.Contains(evt))
                    allEvents.Add(evt);
            }

            // Si hay eventos en la base de datos que no estaban en la carpeta, incluirlos también
            if (database != null && database.events != null)
            {
                foreach (EventDefinition evt in database.events)
                {
                    if (evt != null && !allEvents.Contains(evt))
                        allEvents.Add(evt);
                }
            }

            allEvents.Sort((a, b) =>
            {
                int catComp = a.category.CompareTo(b.category);
                return catComp != 0 ? catComp : string.Compare(a.eventId, b.eventId, StringComparison.OrdinalIgnoreCase);
            });

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            filteredEvents.Clear();
            foreach (EventDefinition evt in allEvents)
            {
                if (evt == null) continue;

                if (categoryFilter > 0)
                {
                    EventCategory targetCat = CategoryFromFilterIndex(categoryFilter);
                    if (evt.category != targetCat)
                        continue;
                }

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    string q = searchQuery.ToLowerInvariant();
                    bool matchesId = evt.eventId != null && evt.eventId.ToLowerInvariant().Contains(q);
                    bool matchesTitleEn = evt.titleEnglish != null && evt.titleEnglish.ToLowerInvariant().Contains(q);
                    bool matchesTitleEs = evt.titleSpanish != null && evt.titleSpanish.ToLowerInvariant().Contains(q);
                    bool matchesDescEn = evt.descriptionEnglish != null && evt.descriptionEnglish.ToLowerInvariant().Contains(q);
                    bool matchesDescEs = evt.descriptionSpanish != null && evt.descriptionSpanish.ToLowerInvariant().Contains(q);
                    string locTitle = Localization.T(evt.titleKey).ToLowerInvariant();

                    if (!matchesId && !matchesTitleEn && !matchesTitleEs && !matchesDescEn && !matchesDescEs && !locTitle.Contains(q))
                        continue;
                }

                filteredEvents.Add(evt);
            }

            if (selectedIndex >= filteredEvents.Count)
                selectedIndex = filteredEvents.Count - 1;
        }

        private EventCategory CategoryFromFilterIndex(int filterIdx)
        {
            switch (filterIdx)
            {
                case 1: return EventCategory.Relationship;
                case 2: return EventCategory.Ship;
                case 3: return EventCategory.Production;
                case 4: return EventCategory.World;
                case 5: return EventCategory.Loot;
                case 6: return EventCategory.Danger;
                default: return EventCategory.Ship;
            }
        }

        private void OnGUI()
        {
            DrawToolbar();

            EditorGUILayout.BeginHorizontal();

            // Panel Izquierdo: Lista de eventos y filtros
            DrawLeftPanel();

            // Panel Derecho: Detalles, edición bilingüe y debug
            DrawRightPanel();

            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            GUILayout.Label("Categoría:", GUILayout.Width(65));
            int newFilter = EditorGUILayout.Popup(categoryFilter, categoryLabels, EditorStyles.toolbarPopup, GUILayout.Width(130));
            if (newFilter != categoryFilter)
            {
                categoryFilter = newFilter;
                ApplyFilter();
            }

            GUILayout.Space(10);
            GUILayout.Label("Buscar:", GUILayout.Width(50));
            string newSearch = EditorGUILayout.TextField(searchQuery, EditorStyles.toolbarSearchField, GUILayout.Width(220));
            if (newSearch != searchQuery)
            {
                searchQuery = newSearch;
                ApplyFilter();
            }

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("🔄 Recargar", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                LoadDatabase();
                RefreshEventList();
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawLeftPanel()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(310));

            // Botones de creación rápida
            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = new Color(0.95f, 0.45f, 0.65f);
            if (GUILayout.Button("+ Evento Relación", GUILayout.Height(28)))
            {
                CreateNewRelationshipEvent();
            }

            GUI.backgroundColor = new Color(0.35f, 0.7f, 0.95f);
            if (GUILayout.Button("+ Evento General", GUILayout.Height(28)))
            {
                CreateNewStandardEvent();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField($"Eventos ({filteredEvents.Count}/{allEvents.Count}):", EditorStyles.boldLabel);

            listScroll = EditorGUILayout.BeginScrollView(listScroll);

            for (int i = 0; i < filteredEvents.Count; i++)
            {
                EventDefinition evt = filteredEvents[i];
                if (evt == null) continue;

                bool isSelected = (i == selectedIndex);

                EditorGUILayout.BeginHorizontal(isSelected ? EditorStyles.selectionRect : EditorStyles.helpBox);

                // Badge de color según categoría
                Color catColor = GetCategoryColor(evt.category);
                GUI.backgroundColor = catColor;
                GUILayout.Box(GetCategoryAbbr(evt.category), GUILayout.Width(28), GUILayout.Height(24));
                GUI.backgroundColor = Color.white;

                string displayTitle = !string.IsNullOrEmpty(evt.titleSpanish)
                    ? evt.titleSpanish
                    : (!string.IsNullOrEmpty(evt.titleEnglish)
                        ? evt.titleEnglish
                        : Localization.T(evt.titleKey));

                if (string.IsNullOrEmpty(displayTitle) || displayTitle == evt.titleKey)
                    displayTitle = evt.eventId;

                string buttonLabel = $"{displayTitle}\n({evt.eventId})";
                GUIStyle itemStyle = new GUIStyle(EditorStyles.label)
                {
                    wordWrap = true,
                    fontSize = 11,
                    fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal
                };

                if (GUILayout.Button(buttonLabel, itemStyle))
                {
                    selectedIndex = i;
                    PopulateTextsFromLocalizationIfEmpty(evt);
                    GUI.FocusControl(null);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawRightPanel()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            if (selectedIndex < 0 || selectedIndex >= filteredEvents.Count)
            {
                GUILayout.FlexibleSpace();
                EditorGUILayout.HelpBox("Selecciona un evento de la lista de la izquierda o crea uno nuevo para empezar a editarlo.", MessageType.Info);
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndVertical();
                return;
            }

            EventDefinition evt = filteredEvents[selectedIndex];
            if (evt == null)
            {
                selectedIndex = -1;
                EditorGUILayout.EndVertical();
                return;
            }

            PopulateTextsFromLocalizationIfEmpty(evt);

            // Barra de acción del evento seleccionado
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label($"Editando: {evt.eventId}", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();

            GUI.backgroundColor = new Color(0.35f, 0.8f, 0.45f);
            if (GUILayout.Button("💾 Guardar Asset", EditorStyles.toolbarButton, GUILayout.Width(110)))
            {
                SaveEventAsset(evt);
            }

            GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
            if (GUILayout.Button("🗑️ Eliminar", EditorStyles.toolbarButton, GUILayout.Width(90)))
            {
                if (EditorUtility.DisplayDialog("Eliminar Evento", $"¿Seguro que deseas eliminar permanentemente el asset '{evt.name}'?", "Sí, eliminar", "Cancelar"))
                {
                    DeleteEvent(evt);
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    return;
                }
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            float originalLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 230f;

            detailScroll = EditorGUILayout.BeginScrollView(detailScroll);

            // 1. Datos Generales y Textos Bilingües
            DrawGeneralSettings(evt);

            // 2. Requisitos y Condiciones
            DrawRequirements(evt);

            // 3. Opciones y Consecuencias
            DrawOptionsAndOutcomes(evt);

            // 4. Panel de Debug en Play Mode
            DrawPlayModeDebugSection(evt);

            EditorGUILayout.EndScrollView();

            EditorGUIUtility.labelWidth = originalLabelWidth;
            EditorGUILayout.EndVertical();
        }

        private void DrawGeneralSettings(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("1. DATOS GENERALES Y TEXTOS DEL EVENTO", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();

            EditorGUIUtility.labelWidth = 220f;
            evt.eventId = EditorGUILayout.TextField("ID Único (eventId):", evt.eventId);
            evt.category = (EventCategory)EditorGUILayout.EnumPopup("Categoría:", evt.category);

            EditorGUILayout.Space(6);

            // TEXTOS BILINGÜES EN EL MISMO GESTOR
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("TEXTOS BILINGÜES (INGLÉS Y ESPAÑOL)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Escribe los textos en ambos idiomas directamente aquí. En eventos de relaciones puedes usar {0} y {1} para insertar los nombres de los personajes.", MessageType.None);

            EditorGUILayout.LabelField("Título del Evento:", EditorStyles.miniBoldLabel);
            EditorGUIUtility.labelWidth = 110f;
            evt.titleEnglish = EditorGUILayout.TextField("  Inglés (EN):", evt.titleEnglish);
            evt.titleSpanish = EditorGUILayout.TextField("  Español (ES):", evt.titleSpanish);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Descripción del Evento:", EditorStyles.miniBoldLabel);
            EditorGUILayout.LabelField("  Inglés (EN):", EditorStyles.miniLabel);
            evt.descriptionEnglish = EditorGUILayout.TextArea(evt.descriptionEnglish, GUILayout.MinHeight(48));
            EditorGUILayout.LabelField("  Español (ES):", EditorStyles.miniLabel);
            evt.descriptionSpanish = EditorGUILayout.TextArea(evt.descriptionSpanish, GUILayout.MinHeight(48));

            EditorGUILayout.Space(4);
            showAdvancedKeys = EditorGUILayout.Foldout(showAdvancedKeys, "Claves de Localización Avanzadas (Opcional)");
            if (showAdvancedKeys)
            {
                EditorGUIUtility.labelWidth = 180f;
                evt.titleKey = EditorGUILayout.TextField("Clave Título (titleKey):", evt.titleKey);
                evt.descriptionKey = EditorGUILayout.TextField("Clave Descrip. (descKey):", evt.descriptionKey);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);
            EditorGUIUtility.labelWidth = 230f;
            evt.weight = EditorGUILayout.Slider("Peso / Probabilidad:", evt.weight, 0.05f, 5f);
            evt.cooldownTurns = EditorGUILayout.IntSlider("Turnos de Cooldown:", evt.cooldownTurns, 0, 20);
            evt.isOneShot = EditorGUILayout.ToggleLeft(" 🔒 Evento Único (One-Shot, solo una vez por partida)", evt.isOneShot);
            evt.minTurn = EditorGUILayout.IntSlider("Turno Mínimo de Aparición:", evt.minTurn, 1, 30);
            evt.maxTurn = EditorGUILayout.IntSlider("Turno Máximo (0 = sin límite):", evt.maxTurn, 0, 60);

            if (EditorGUI.EndChangeCheck())
                EditorUtility.SetDirty(evt);

            EditorGUILayout.EndVertical();
        }

        private void DrawRequirements(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("2. CONDICIONES Y REQUISITOS DE ACTIVACIÓN", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();

            // Sub-box 1: Requisitos de Recursos
            foldoutResourceReqs = EditorGUILayout.Foldout(foldoutResourceReqs, "📦 Requisitos de Recursos (Crisis o Abundancia)", true, EditorStyles.foldoutHeader);
            if (foldoutResourceReqs)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                evt.requireLowFood = EditorGUILayout.ToggleLeft(" Requiere Comida Baja (<= umbral)", evt.requireLowFood);
                if (evt.requireLowFood)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.maxFoodThreshold = EditorGUILayout.IntSlider("  Comida Máxima Permitida:", evt.maxFoodThreshold, 0, 15);
                }

                evt.requireHighFood = EditorGUILayout.ToggleLeft(" Requiere Comida Abundante (>= umbral)", evt.requireHighFood);
                if (evt.requireHighFood)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.minFoodThreshold = EditorGUILayout.IntSlider("  Comida Mínima Requerida:", evt.minFoodThreshold, 5, 50);
                }

                evt.requireLowMaterials = EditorGUILayout.ToggleLeft(" Requiere Materiales Bajos (<= umbral)", evt.requireLowMaterials);
                if (evt.requireLowMaterials)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.maxMaterialsThreshold = EditorGUILayout.IntSlider("  Materiales Máximos:", evt.maxMaterialsThreshold, 0, 15);
                }

                evt.requireLowIntegrity = EditorGUILayout.ToggleLeft(" Requiere Casco Dañado (<= umbral)", evt.requireLowIntegrity);
                if (evt.requireLowIntegrity)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.maxIntegrityThreshold = EditorGUILayout.Slider("  Casco Máximo Permitido:", evt.maxIntegrityThreshold, 5f, 90f);
                }
                EditorGUILayout.EndVertical();
                EditorGUI.indentLevel--;
            }

            // Sub-box 2: Requisitos de Entorno y Navegación
            EditorGUILayout.Space(2);
            foldoutNavReqs = EditorGUILayout.Foldout(foldoutNavReqs, "🧭 Requisitos de Entorno y Navegación", true, EditorStyles.foldoutHeader);
            if (foldoutNavReqs)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUIUtility.labelWidth = 200f;
                evt.navigationState = (EventNavigationStateRequirement)EditorGUILayout.EnumPopup("Estado de Navegación:", evt.navigationState);

                evt.requireSpecificBiome = EditorGUILayout.ToggleLeft(" Requiere Bioma Específico", evt.requireSpecificBiome);
                if (evt.requireSpecificBiome)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.requiredBiome = (BiomeCategory)EditorGUILayout.EnumPopup("  Bioma Requerido:", evt.requiredBiome);
                }

                EditorGUIUtility.labelWidth = 230f;
                evt.minThreatTier = EditorGUILayout.IntSlider("Nivel Mínimo de Amenaza (0-4):", evt.minThreatTier, 0, 4);
                evt.maxThreatTier = EditorGUILayout.IntSlider("Nivel Máximo de Amenaza (0=inf):", evt.maxThreatTier, 0, 4);
                EditorGUILayout.EndVertical();
                EditorGUI.indentLevel--;
            }

            // Sub-box 3: Requisitos de Tripulación y Salud
            EditorGUILayout.Space(2);
            foldoutCrewReqs = EditorGUILayout.Foldout(foldoutCrewReqs, "👥 Requisitos de Tripulación y Salud", true, EditorStyles.foldoutHeader);
            if (foldoutCrewReqs)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUIUtility.labelWidth = 230f;
                evt.minLivingCrew = EditorGUILayout.IntSlider("Tripulación Viva Mínima:", evt.minLivingCrew, 1, 6);
                evt.maxLivingCrew = EditorGUILayout.IntSlider("Tripulación Viva Máxima (0=inf):", evt.maxLivingCrew, 0, 6);

                evt.requireInjuredCrew = EditorGUILayout.ToggleLeft(" Requiere al menos un tripulante herido (salud < 40%)", evt.requireInjuredCrew);
                evt.requireHighTraumaCrew = EditorGUILayout.ToggleLeft(" Requiere al menos un tripulante con trauma alto (> 50%)", evt.requireHighTraumaCrew);

                evt.requireTraitInCrew = EditorGUILayout.ToggleLeft(" Requiere que algún tripulante posea un rasgo", evt.requireTraitInCrew);
                if (evt.requireTraitInCrew)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.requiredCrewTrait = (TraitId)EditorGUILayout.EnumPopup("  Rasgo Requerido:", evt.requiredCrewTrait);
                }
                EditorGUILayout.EndVertical();
                EditorGUI.indentLevel--;
            }

            // Sub-box 4: Requisitos de Salas y Relaciones
            EditorGUILayout.Space(2);
            if (evt is RelationshipEventDefinition relEvt)
            {
                EditorGUILayout.HelpBox("Este evento es un Giro de Relaciones y evalúa estados entre dos tripulantes.", MessageType.None);

                relEvt.requireSpecificTier = EditorGUILayout.ToggleLeft(" ¿Requiere Estado Específico?", relEvt.requireSpecificTier, EditorStyles.boldLabel);
                if (relEvt.requireSpecificTier)
                {
                    EditorGUI.indentLevel++;
                    relEvt.allowMultipleTiers = EditorGUILayout.ToggleLeft(" Permitir Varios Estados (múltiples rangos válidos)", relEvt.allowMultipleTiers);
                    if (relEvt.allowMultipleTiers)
                    {
                        EditorGUILayout.LabelField("Estados Permitidos:", EditorStyles.boldLabel);
                        EnsureTierList(relEvt);
                        foreach (RelationshipTier tier in Enum.GetValues(typeof(RelationshipTier)))
                        {
                            bool contains = relEvt.allowedTiers.Contains(tier);
                            bool toggle = EditorGUILayout.ToggleLeft($"  • {tier}", contains);
                            if (toggle && !contains) relEvt.allowedTiers.Add(tier);
                            if (!toggle && contains) relEvt.allowedTiers.Remove(tier);
                        }
                    }
                    else
                    {
                        EditorGUIUtility.labelWidth = 200f;
                        relEvt.requiredTier = (RelationshipTier)EditorGUILayout.EnumPopup("Estado Requerido:", relEvt.requiredTier);
                    }
                    EditorGUI.indentLevel--;
                }

                EditorGUILayout.Space(4);
                relEvt.requiresSharingRoom = EditorGUILayout.ToggleLeft(" Requiere que ambos tripulantes compartan sala", relEvt.requiresSharingRoom);

                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Rasgos que aumentan su probabilidad (Boosting Traits):", EditorStyles.boldLabel);
                DrawBoostingTraitsList(relEvt);

                EditorGUIUtility.labelWidth = 250f;
                relEvt.boostingTraitMultiplier = EditorGUILayout.Slider("Multiplicador por Rasgo Coincidente:", relEvt.boostingTraitMultiplier, 1.1f, 3.0f);
            }
            else
            {
                evt.requiresBuiltRoom = EditorGUILayout.ToggleLeft(" Requiere Sala Construida", evt.requiresBuiltRoom, EditorStyles.boldLabel);
                if (evt.requiresBuiltRoom)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.requiredRoom = (RoomType)EditorGUILayout.EnumPopup("Tipo de Sala Requerida:", evt.requiredRoom);
                }
            }

            if (EditorGUI.EndChangeCheck())
                EditorUtility.SetDirty(evt);

            EditorGUILayout.EndVertical();
        }

        private void DrawBoostingTraitsList(RelationshipEventDefinition relEvt)
        {
            if (relEvt.boostingTraits == null)
                relEvt.boostingTraits = new List<TraitId>();

            for (int i = 0; i < relEvt.boostingTraits.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 140f;
                relEvt.boostingTraits[i] = (TraitId)EditorGUILayout.EnumPopup($"Rasgo #{i + 1}:", relEvt.boostingTraits[i]);
                if (GUILayout.Button("✕", GUILayout.Width(25)))
                {
                    relEvt.boostingTraits.RemoveAt(i);
                    break;
                }
                EditorGUILayout.EndHorizontal();
            }

            if (GUILayout.Button("+ Añadir Rasgo Favorecedor", GUILayout.Width(220)))
                relEvt.boostingTraits.Add(TraitId.Impulsivo);
        }

        private void EnsureTierList(RelationshipEventDefinition relEvt)
        {
            if (relEvt.allowedTiers == null)
                relEvt.allowedTiers = new List<RelationshipTier>();
        }

        private void DrawOptionsAndOutcomes(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("3. OPCIONES Y CONSECUENCIAS (GIROS DRAMÁTICOS)", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("+ Añadir Opción", EditorStyles.miniButton, GUILayout.Width(120)))
            {
                if (evt.options == null) evt.options = new List<EventOption>();
                int optNum = evt.options.Count + 1;
                evt.options.Add(new EventOption
                {
                    labelKey = $"event.{evt.eventId}.opt{optNum}.label",
                    labelEnglish = $"Option {optNum}",
                    labelSpanish = $"Opción {optNum}",
                    defaultOutcome = new EventOutcome
                    {
                        textKey = $"event.{evt.eventId}.opt{optNum}.default",
                        textEnglish = "Outcome resolved.",
                        textSpanish = "Desenlace resuelto."
                    }
                });
                EditorUtility.SetDirty(evt);
            }
            EditorGUILayout.EndHorizontal();

            if (evt.options == null || evt.options.Count == 0)
            {
                EditorGUILayout.HelpBox("Este evento no tiene ninguna opción de respuesta aún.", MessageType.Warning);
                EditorGUILayout.EndVertical();
                return;
            }

            for (int i = 0; i < evt.options.Count; i++)
            {
                EventOption opt = evt.options[i];
                if (opt == null) continue;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"Opción {i + 1}:", EditorStyles.boldLabel, GUILayout.Width(70));
                GUILayout.FlexibleSpace();

                GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
                if (GUILayout.Button("✕ Eliminar Opción", GUILayout.Width(130)))
                {
                    evt.options.RemoveAt(i);
                    EditorUtility.SetDirty(evt);
                    GUI.backgroundColor = Color.white;
                    break;
                }
                GUI.backgroundColor = Color.white;
                EditorGUILayout.EndHorizontal();

                // Botón Bilingüe
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Texto del Botón:", EditorStyles.miniBoldLabel);
                EditorGUIUtility.labelWidth = 110f;
                opt.labelEnglish = EditorGUILayout.TextField("  Inglés (EN):", opt.labelEnglish);
                opt.labelSpanish = EditorGUILayout.TextField("  Español (ES):", opt.labelSpanish);
                if (showAdvancedKeys)
                {
                    EditorGUIUtility.labelWidth = 140f;
                    opt.labelKey = EditorGUILayout.TextField("  Clave (labelKey):", opt.labelKey);
                }
                EditorGUILayout.EndVertical();

                // Requisitos y Costes de la Opción
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Requisitos y Costes para Elegir la Opción:", EditorStyles.miniBoldLabel);
                EditorGUIUtility.labelWidth = 200f;
                opt.requiredTrait = (TraitId)EditorGUILayout.EnumPopup("Rasgo Requerido:", opt.requiredTrait);
                opt.requiresFreeBed = EditorGUILayout.ToggleLeft(" Requiere cama libre para nuevo recluta", opt.requiresFreeBed);

                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 90f;
                opt.requiredFood = EditorGUILayout.IntField("Coste Comida:", opt.requiredFood);
                EditorGUIUtility.labelWidth = 110f;
                opt.requiredMaterials = EditorGUILayout.IntField("Coste Materiales:", opt.requiredMaterials);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 130f;
                opt.requiredStat = (CrewStatType)EditorGUILayout.EnumPopup("Prueba de Atributo:", opt.requiredStat);
                if (opt.requiredStat != CrewStatType.None)
                {
                    EditorGUIUtility.labelWidth = 100f;
                    opt.minStatValue = EditorGUILayout.IntSlider("Valor Mínimo:", opt.minStatValue, 2, 8);
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                // Azar y Probabilidad
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                opt.hasSuccessChance = EditorGUILayout.ToggleLeft(" 🎲 ¿Tiene probabilidad de éxito / fallo?", opt.hasSuccessChance, EditorStyles.boldLabel);
                if (opt.hasSuccessChance)
                {
                    EditorGUIUtility.labelWidth = 180f;
                    opt.successChancePercent = EditorGUILayout.Slider("Probabilidad de Éxito (%):", opt.successChancePercent, 5f, 95f);
                    if (opt.failureOutcome == null) opt.failureOutcome = new EventOutcome { textEnglish = "The attempt failed.", textSpanish = "El intento ha fracasado." };
                    DrawOutcomeFields("Desenlace en caso de Fracaso (Failure Outcome):", opt.failureOutcome);
                }
                EditorGUILayout.EndVertical();

                // Desenlaces principales
                EditorGUILayout.Space(2);
                DrawOutcomeFields("Desenlace por Defecto (Default Outcome):", opt.defaultOutcome);

                if (opt.requiredTrait != TraitId.None)
                {
                    if (opt.traitOutcome == null) opt.traitOutcome = new EventOutcome();
                    DrawOutcomeFields($"Desenlace con Rasgo [{opt.requiredTrait}]:", opt.traitOutcome);
                }

                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawOutcomeFields(string header, EventOutcome outcome)
        {
            if (outcome == null) return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label(header, EditorStyles.miniBoldLabel);

            // Textos Bilingües de Desenlace
            EditorGUILayout.LabelField("Mensaje de Desenlace:", EditorStyles.miniBoldLabel);
            EditorGUILayout.LabelField("  Inglés (EN):", EditorStyles.miniLabel);
            outcome.textEnglish = EditorGUILayout.TextArea(outcome.textEnglish, GUILayout.MinHeight(34));
            EditorGUILayout.LabelField("  Español (ES):", EditorStyles.miniLabel);
            outcome.textSpanish = EditorGUILayout.TextArea(outcome.textSpanish, GUILayout.MinHeight(34));

            if (showAdvancedKeys)
            {
                EditorGUIUtility.labelWidth = 140f;
                outcome.textKey = EditorGUILayout.TextField("  Clave (textKey):", outcome.textKey);
            }

            // Recursos y Casco
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Recursos y Casco del Barco:", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 65f;
            outcome.food = EditorGUILayout.IntField("Comida:", outcome.food);
            EditorGUIUtility.labelWidth = 75f;
            outcome.materials = EditorGUILayout.IntField("Materiales:", outcome.materials);
            EditorGUIUtility.labelWidth = 60f;
            outcome.integrity = EditorGUILayout.FloatField("Casco:", outcome.integrity);
            EditorGUILayout.EndHorizontal();

            // Navegación y Vientos
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Navegación y Vientos:", EditorStyles.miniBoldLabel);
            EditorGUIUtility.labelWidth = 230f;
            outcome.travelTurnsDelta = EditorGUILayout.IntSlider("Turnos de Viaje Restante (+/-):", outcome.travelTurnsDelta, -3, 3);
            outcome.forceWindShift = EditorGUILayout.ToggleLeft(" 💨 Forzar cambio repentino de corriente de viento", outcome.forceWindShift);

            // Daños en Salas
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Daños en Salas del Barco:", EditorStyles.miniBoldLabel);
            outcome.damageRandomRoom = EditorGUILayout.ToggleLeft(" 💥 Dañar e inutilizar una sala construida al azar", outcome.damageRandomRoom);
            outcome.targetRoomDamage = EditorGUILayout.ToggleLeft(" 🛠️ Dañar e inutilizar una sala de tipo específico", outcome.targetRoomDamage);
            if (outcome.targetRoomDamage)
            {
                EditorGUIUtility.labelWidth = 180f;
                outcome.roomToDamage = (RoomType)EditorGUILayout.EnumPopup("  Tipo de Sala a Dañar:", outcome.roomToDamage);
            }

            // Toda la Tripulación
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Toda la Tripulación Viva (Grupo):", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 55f;
            outcome.groupMorale = EditorGUILayout.FloatField("Moral:", outcome.groupMorale);
            EditorGUIUtility.labelWidth = 55f;
            outcome.groupHealth = EditorGUILayout.FloatField("Salud:", outcome.groupHealth);
            EditorGUIUtility.labelWidth = 60f;
            outcome.groupEnergy = EditorGUILayout.FloatField("Energía:", outcome.groupEnergy);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 60f;
            outcome.groupTrauma = EditorGUILayout.FloatField("Trauma:", outcome.groupTrauma);
            EditorGUIUtility.labelWidth = 60f;
            outcome.groupHunger = EditorGUILayout.FloatField("Hambre:", outcome.groupHunger);
            EditorGUIUtility.labelWidth = 100f;
            outcome.lowestPairAffinity = EditorGUILayout.FloatField("Afinidad Pareja:", outcome.lowestPairAffinity);
            EditorGUILayout.EndHorizontal();

            // Tripulante Implicado
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Tripulante Implicado (el que ejecuta la opción):", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 55f;
            outcome.involvedMorale = EditorGUILayout.FloatField("Moral:", outcome.involvedMorale);
            EditorGUIUtility.labelWidth = 55f;
            outcome.involvedHealth = EditorGUILayout.FloatField("Salud:", outcome.involvedHealth);
            EditorGUIUtility.labelWidth = 60f;
            outcome.involvedEnergy = EditorGUILayout.FloatField("Energía:", outcome.involvedEnergy);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 60f;
            outcome.involvedTrauma = EditorGUILayout.FloatField("Trauma:", outcome.involvedTrauma);
            EditorGUIUtility.labelWidth = 60f;
            outcome.involvedHunger = EditorGUILayout.FloatField("Hambre:", outcome.involvedHunger);
            EditorGUILayout.EndHorizontal();

            EditorGUIUtility.labelWidth = 240f;
            outcome.killInvolved = EditorGUILayout.ToggleLeft(" ☠️ El tripulante implicado muere / se pierde para siempre", outcome.killInvolved);

            outcome.grantTraitToInvolved = EditorGUILayout.ToggleLeft(" ⭐ Otorgar un rasgo al tripulante implicado", outcome.grantTraitToInvolved);
            if (outcome.grantTraitToInvolved)
            {
                EditorGUIUtility.labelWidth = 190f;
                outcome.traitToGrant = (TraitId)EditorGUILayout.EnumPopup("  Rasgo a Otorgar:", outcome.traitToGrant);
            }

            outcome.removeTraitFromInvolved = EditorGUILayout.ToggleLeft(" ❌ Eliminar un rasgo del tripulante implicado", outcome.removeTraitFromInvolved);
            if (outcome.removeTraitFromInvolved)
            {
                EditorGUIUtility.labelWidth = 190f;
                outcome.traitToRemove = (TraitId)EditorGUILayout.EnumPopup("  Rasgo a Eliminar:", outcome.traitToRemove);
            }

            // Pareja Implicada y Giros Drásticos
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Pareja de Tripulantes Implicada (Pair A ↔ Pair B):", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 55f;
            outcome.pairMorale = EditorGUILayout.FloatField("Moral:", outcome.pairMorale);
            EditorGUIUtility.labelWidth = 55f;
            outcome.pairHealth = EditorGUILayout.FloatField("Salud:", outcome.pairHealth);
            EditorGUIUtility.labelWidth = 60f;
            outcome.pairEnergy = EditorGUILayout.FloatField("Energía:", outcome.pairEnergy);
            EditorGUILayout.EndHorizontal();

            EditorGUIUtility.labelWidth = 240f;
            outcome.applyDrasticRelationshipChange = EditorGUILayout.ToggleLeft(" 💥 ¿Aplica Giro Drástico de Relación?", outcome.applyDrasticRelationshipChange, EditorStyles.boldLabel);
            if (outcome.applyDrasticRelationshipChange)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.Space(2);
                outcome.forceRelationshipTier = EditorGUILayout.ToggleLeft(" ⚡ Forzar Salto Directo a Estado Objetivo", outcome.forceRelationshipTier, EditorStyles.boldLabel);

                EditorGUIUtility.labelWidth = 230f;
                if (outcome.forceRelationshipTier)
                {
                    outcome.targetRelationshipTier = (RelationshipTier)EditorGUILayout.EnumPopup("Estado Objetivo:", outcome.targetRelationshipTier);
                    outcome.forcedExactAffinity = EditorGUILayout.Slider("Afinidad Exacta (-100 a 100):", outcome.forcedExactAffinity, -100f, 100f);
                }
                else
                {
                    outcome.relationshipAffinityDelta = EditorGUILayout.Slider("Delta de Afinidad (+/-):", outcome.relationshipAffinityDelta, -100f, 100f);
                }
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndVertical();

            // Bajas Generales y Reclutamiento
            EditorGUILayout.Space(2);
            EditorGUIUtility.labelWidth = 240f;
            outcome.recruit = EditorGUILayout.ToggleLeft(" 👤 Reclutar nuevo superviviente", outcome.recruit);
            outcome.killRandomCrew = EditorGUILayout.ToggleLeft(" ☠️ Un tripulante vivo al azar muere en el evento", outcome.killRandomCrew);

            EditorGUILayout.EndVertical();
        }

        private void DrawPlayModeDebugSection(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("4. ⚡ PLAY MODE DEBUG: FORZAR Y PROBAR EVENTO EN VIVO", EditorStyles.boldLabel);

            if (!EditorApplication.isPlaying)
            {
                EditorGUILayout.HelpBox(
                    "Inicia el juego en Play Mode para poder probar este evento inmediatamente entre tripulantes vivos y ver la reacción de la barra en tiempo real.",
                    MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }

            GameController controller = GameController.Instance;
            if (controller == null || controller.State == null || controller.State.Crew == null || controller.State.Crew.Count < 2)
            {
                EditorGUILayout.HelpBox("Esperando a que la partida esté activa con al menos 2 tripulantes vivos...", MessageType.Warning);
                EditorGUILayout.EndVertical();
                return;
            }

            List<CrewMember> living = new List<CrewMember>();
            foreach (var c in controller.State.Crew) if (c != null && c.IsAlive) living.Add(c);

            string[] names = new string[living.Count];
            for (int i = 0; i < living.Count; i++) names[i] = $"{living[i].FirstName} ({living[i].AssignmentLabel})";

            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 85f;
            debugCrewIndexA = EditorGUILayout.Popup("Tripulante A:", debugCrewIndexA, names);
            debugCrewIndexB = EditorGUILayout.Popup("Tripulante B:", debugCrewIndexB, names);
            EditorGUILayout.EndHorizontal();

            if (debugCrewIndexA >= living.Count) debugCrewIndexA = 0;
            if (debugCrewIndexB >= living.Count) debugCrewIndexB = Mathf.Min(1, living.Count - 1);

            CrewMember cA = living[debugCrewIndexA];
            CrewMember cB = living[debugCrewIndexB];

            if (cA != null && cB != null && cA != cB)
            {
                CrewRelationship rel = RelationshipSystem.Find(controller.State, cA, cB);
                float aff = rel != null ? rel.Affinity : 0f;
                RelationshipTier tier = rel != null ? rel.GetTier(controller.State.Config) : RelationshipTier.Neutral;

                EditorGUILayout.LabelField($"Vínculo actual: {cA.FirstName} ↔ {cB.FirstName}: {aff:+0;-0;0} ({tier})", EditorStyles.boldLabel);

                EditorGUILayout.BeginHorizontal();
                GUI.backgroundColor = new Color(0.2f, 0.75f, 0.35f);
                if (GUILayout.Button("⚡ Disparar en Pantalla (Modal In-Game)", GUILayout.Height(34)))
                {
                    controller.TriggerEventForced(evt, cA, cB);
                }

                GUI.backgroundColor = new Color(0.3f, 0.6f, 0.9f);
                if (GUILayout.Button("⚡ Aplicar Opción 1 Directamente", GUILayout.Height(34)))
                {
                    controller.ApplyEventOptionDirectly(evt, 0, cA, cB);
                }
                GUI.backgroundColor = Color.white;
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.HelpBox("Selecciona dos tripulantes diferentes para probar el evento.", MessageType.None);
            }

            EditorGUILayout.EndVertical();
        }

        private void CreateNewRelationshipEvent()
        {
            string id = "rel_event_" + DateTime.Now.ToString("HHmmss");
            RelationshipEventDefinition newAsset = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            newAsset.eventId = id;
            newAsset.category = EventCategory.Relationship;
            newAsset.titleKey = $"event.{id}.title";
            newAsset.titleEnglish = "Bitter Quarrel: {0} & {1}";
            newAsset.titleSpanish = "Amarga Disputa: {0} y {1}";
            newAsset.descriptionKey = $"event.{id}.desc";
            newAsset.descriptionEnglish = "Tension between {0} and {1} boils over into a harsh dispute during the voyage.";
            newAsset.descriptionSpanish = "La tensión entre {0} y {1} estalla en una agria discusión durante la travesía.";
            newAsset.requiredTier = RelationshipTier.Love;
            newAsset.options = new List<EventOption>
            {
                new EventOption
                {
                    labelKey = $"event.{id}.opt1.label",
                    labelEnglish = "Confront each other furiously",
                    labelSpanish = "Enfrentarse con furia",
                    defaultOutcome = new EventOutcome
                    {
                        textKey = $"event.{id}.opt1.default",
                        textEnglish = "{0} and {1} trade harsh insults. Their bond shatters into outright enmity.",
                        textSpanish = "{0} y {1} cruzan duros reproches. Su vínculo se destruye convirtiéndose en enemistad abierta.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Enemies,
                        forcedExactAffinity = -70f
                    }
                }
            };

            SaveAndRegisterEvent(newAsset, id);
        }

        private void CreateNewStandardEvent()
        {
            string id = "ship_event_" + DateTime.Now.ToString("HHmmss");
            EventDefinition newAsset = ScriptableObject.CreateInstance<EventDefinition>();
            newAsset.eventId = id;
            newAsset.category = EventCategory.Ship;
            newAsset.titleKey = $"event.{id}.title";
            newAsset.titleEnglish = "Ration Discovery";
            newAsset.titleSpanish = "Descubrimiento de Provisiones";
            newAsset.descriptionKey = $"event.{id}.desc";
            newAsset.descriptionEnglish = "A sealed crate of edible provisions was found beneath the floorboards.";
            newAsset.descriptionSpanish = "Se ha encontrado un cajón sellado con víveres comestibles bajo las tablas del suelo.";
            newAsset.options = new List<EventOption>
            {
                new EventOption
                {
                    labelKey = $"event.{id}.opt1.label",
                    labelEnglish = "Inspect and distribute food",
                    labelSpanish = "Inspeccionar y repartir comida",
                    defaultOutcome = new EventOutcome
                    {
                        textKey = $"event.{id}.opt1.default",
                        textEnglish = "The supplies are in good condition. The crew enjoys an unexpected meal.",
                        textSpanish = "Las provisiones están en buen estado. La tripulación disfruta de un festín inesperado.",
                        food = 3
                    }
                }
            };

            SaveAndRegisterEvent(newAsset, id);
        }

        private void SaveAndRegisterEvent(EventDefinition asset, string id)
        {
            if (!AssetDatabase.IsValidFolder(EventsPath))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Data"))
                    AssetDatabase.CreateFolder("Assets", "Data");
                AssetDatabase.CreateFolder("Assets/Data", "Events");
            }

            string path = $"{EventsPath}/{id}.asset";
            AssetDatabase.CreateAsset(asset, path);

            if (database != null)
            {
                if (database.events == null) database.events = new List<EventDefinition>();
                if (!database.events.Contains(asset))
                    database.events.Add(asset);
                EditorUtility.SetDirty(database);
            }

            SaveEventAsset(asset);
            AssetDatabase.Refresh();

            RefreshEventList();
            selectedIndex = filteredEvents.IndexOf(asset);
        }

        public void SaveEventAsset(EventDefinition evt)
        {
            if (evt == null) return;

            // Asegurar claves por defecto si están vacías
            if (string.IsNullOrEmpty(evt.titleKey)) evt.titleKey = $"event.{evt.eventId}.title";
            if (string.IsNullOrEmpty(evt.descriptionKey)) evt.descriptionKey = $"event.{evt.eventId}.desc";

            SyncLocalizationEntry(evt.titleKey, evt.titleEnglish, evt.titleSpanish);
            SyncLocalizationEntry(evt.descriptionKey, evt.descriptionEnglish, evt.descriptionSpanish);

            if (evt.options != null)
            {
                for (int i = 0; i < evt.options.Count; i++)
                {
                    EventOption opt = evt.options[i];
                    if (opt == null) continue;

                    if (string.IsNullOrEmpty(opt.labelKey)) opt.labelKey = $"event.{evt.eventId}.opt{i + 1}.label";
                    SyncLocalizationEntry(opt.labelKey, opt.labelEnglish, opt.labelSpanish);

                    if (opt.defaultOutcome != null)
                    {
                        if (string.IsNullOrEmpty(opt.defaultOutcome.textKey)) opt.defaultOutcome.textKey = $"event.{evt.eventId}.opt{i + 1}.default";
                        SyncLocalizationEntry(opt.defaultOutcome.textKey, opt.defaultOutcome.textEnglish, opt.defaultOutcome.textSpanish);
                    }

                    if (opt.traitOutcome != null)
                    {
                        if (string.IsNullOrEmpty(opt.traitOutcome.textKey)) opt.traitOutcome.textKey = $"event.{evt.eventId}.opt{i + 1}.trait";
                        SyncLocalizationEntry(opt.traitOutcome.textKey, opt.traitOutcome.textEnglish, opt.traitOutcome.textSpanish);
                    }

                    if (opt.failureOutcome != null)
                    {
                        if (string.IsNullOrEmpty(opt.failureOutcome.textKey)) opt.failureOutcome.textKey = $"event.{evt.eventId}.opt{i + 1}.fail";
                        SyncLocalizationEntry(opt.failureOutcome.textKey, opt.failureOutcome.textEnglish, opt.failureOutcome.textSpanish);
                    }
                }
            }

            EditorUtility.SetDirty(evt);
            if (localizationDb != null)
                EditorUtility.SetDirty(localizationDb);

            AssetDatabase.SaveAssets();
            ShowNotification(new GUIContent("¡Evento y textos (EN / ES) guardados con éxito!"));
        }

        private void SyncLocalizationEntry(string key, string en, string es)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (string.IsNullOrEmpty(en) && string.IsNullOrEmpty(es)) return;

            if (localizationDb != null)
            {
                if (localizationDb.entries == null)
                    localizationDb.entries = new List<LocalizationEntry>();

                LocalizationEntry entry = localizationDb.entries.Find(e => e != null && e.key == key);
                if (entry != null)
                {
                    entry.english = en ?? string.Empty;
                    entry.spanish = es ?? string.Empty;
                }
                else
                {
                    localizationDb.entries.Add(new LocalizationEntry
                    {
                        key = key,
                        english = en ?? string.Empty,
                        spanish = es ?? string.Empty
                    });
                }
                EditorUtility.SetDirty(localizationDb);
            }

            Localization.SetEntry(key, en ?? string.Empty, es ?? string.Empty);
        }

        public void PopulateTextsFromLocalizationIfEmpty(EventDefinition evt)
        {
            if (evt == null) return;
            if (localizationDb == null) LoadDatabase();

            if (string.IsNullOrEmpty(evt.titleEnglish) && string.IsNullOrEmpty(evt.titleSpanish) && !string.IsNullOrEmpty(evt.titleKey))
            {
                if (TryGetLocalization(evt.titleKey, out string en, out string es))
                {
                    evt.titleEnglish = en;
                    evt.titleSpanish = es;
                }
            }

            if (string.IsNullOrEmpty(evt.descriptionEnglish) && string.IsNullOrEmpty(evt.descriptionSpanish) && !string.IsNullOrEmpty(evt.descriptionKey))
            {
                if (TryGetLocalization(evt.descriptionKey, out string en, out string es))
                {
                    evt.descriptionEnglish = en;
                    evt.descriptionSpanish = es;
                }
            }

            if (evt.options != null)
            {
                for (int i = 0; i < evt.options.Count; i++)
                {
                    EventOption opt = evt.options[i];
                    if (opt == null) continue;

                    if (string.IsNullOrEmpty(opt.labelEnglish) && string.IsNullOrEmpty(opt.labelSpanish) && !string.IsNullOrEmpty(opt.labelKey))
                    {
                        if (TryGetLocalization(opt.labelKey, out string en, out string es))
                        {
                            opt.labelEnglish = en;
                            opt.labelSpanish = es;
                        }
                    }

                    if (opt.defaultOutcome != null && string.IsNullOrEmpty(opt.defaultOutcome.textEnglish) && string.IsNullOrEmpty(opt.defaultOutcome.textSpanish) && !string.IsNullOrEmpty(opt.defaultOutcome.textKey))
                    {
                        if (TryGetLocalization(opt.defaultOutcome.textKey, out string en, out string es))
                        {
                            opt.defaultOutcome.textEnglish = en;
                            opt.defaultOutcome.textSpanish = es;
                        }
                    }

                    if (opt.traitOutcome != null && string.IsNullOrEmpty(opt.traitOutcome.textEnglish) && string.IsNullOrEmpty(opt.traitOutcome.textSpanish) && !string.IsNullOrEmpty(opt.traitOutcome.textKey))
                    {
                        if (TryGetLocalization(opt.traitOutcome.textKey, out string en, out string es))
                        {
                            opt.traitOutcome.textEnglish = en;
                            opt.traitOutcome.textSpanish = es;
                        }
                    }

                    if (opt.failureOutcome != null && string.IsNullOrEmpty(opt.failureOutcome.textEnglish) && string.IsNullOrEmpty(opt.failureOutcome.textSpanish) && !string.IsNullOrEmpty(opt.failureOutcome.textKey))
                    {
                        if (TryGetLocalization(opt.failureOutcome.textKey, out string en, out string es))
                        {
                            opt.failureOutcome.textEnglish = en;
                            opt.failureOutcome.textSpanish = es;
                        }
                    }
                }
            }
        }

        private bool TryGetLocalization(string key, out string en, out string es)
        {
            en = string.Empty;
            es = string.Empty;
            if (string.IsNullOrEmpty(key)) return false;

            if (localizationDb != null && localizationDb.entries != null)
            {
                LocalizationEntry entry = localizationDb.entries.Find(e => e != null && e.key == key);
                if (entry != null)
                {
                    en = entry.english;
                    es = entry.spanish;
                    return true;
                }
            }

            return Localization.TryGetEntry(key, out en, out es);
        }

        private void DeleteEvent(EventDefinition evt)
        {
            if (evt == null) return;

            if (database != null && database.events != null)
            {
                database.events.Remove(evt);
                EditorUtility.SetDirty(database);
            }

            string path = AssetDatabase.GetAssetPath(evt);
            if (!string.IsNullOrEmpty(path))
                AssetDatabase.DeleteAsset(path);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            RefreshEventList();
        }

        private Color GetCategoryColor(EventCategory cat)
        {
            switch (cat)
            {
                case EventCategory.Relationship: return new Color(0.95f, 0.35f, 0.6f);
                case EventCategory.Ship: return new Color(0.35f, 0.65f, 0.95f);
                case EventCategory.Production: return new Color(0.95f, 0.65f, 0.2f);
                case EventCategory.World: return new Color(0.2f, 0.8f, 0.85f);
                case EventCategory.Loot: return new Color(0.9f, 0.85f, 0.3f);
                case EventCategory.Danger: return new Color(0.9f, 0.25f, 0.25f);
                default: return Color.gray;
            }
        }

        private string GetCategoryAbbr(EventCategory cat)
        {
            switch (cat)
            {
                case EventCategory.Relationship: return "REL";
                case EventCategory.Ship: return "SHP";
                case EventCategory.Production: return "PRD";
                case EventCategory.World: return "WLD";
                case EventCategory.Loot: return "LOT";
                case EventCategory.Danger: return "DNG";
                default: return "EVT";
            }
        }
    }
}
