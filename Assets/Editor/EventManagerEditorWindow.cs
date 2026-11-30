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

        public enum EditorViewMode
        {
            Wizard,     // Asistente Paso a Paso (Recomendado)
            Advanced    // Vista Completa de Parámetros
        }

        private EditorViewMode currentViewMode = EditorViewMode.Wizard;
        private int wizardStep = 0; // 0 = Concepto, 1 = Condiciones, 2 = Opciones, 3 = Consecuencias, 4 = Resumen & Test
        private int wizardSelectedOptionIndex = 0;
        private int wizardSelectedOutcomeType = 0; // 0 = Default, 1 = Failure, 2 = Trait

        // Módulos de consecuencias activas en el Asistente
        private bool showEffectResources = false;
        private bool showEffectCrew = false;
        private bool showEffectRelationship = false;
        private bool showEffectRooms = false;
        private bool showEffectWinds = false;
        private bool showEffectCasualties = false;
        private bool showEffectTraits = false;
        private EventOutcome lastInspectedOutcome = null;

        private readonly string[] wizardStepTitles = new string[]
        {
            "1. Concepto & Textos",
            "2. ¿Cuándo ocurre?",
            "3. Decisiones / Opciones",
            "4. Consecuencias",
            "5. Resumen & Probar"
        };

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

            if (GUILayout.Button("Recargar", EditorStyles.toolbarButton, GUILayout.Width(80)))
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
            if (GUILayout.Button("+ Relación", GUILayout.Height(26)))
            {
                CreateNewRelationshipEvent();
            }

            GUI.backgroundColor = new Color(0.35f, 0.7f, 0.95f);
            if (GUILayout.Button("+ General", GUILayout.Height(26)))
            {
                CreateNewStandardEvent();
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            // Preset rápido de creación
            EditorGUILayout.Space(2);
            GUI.backgroundColor = new Color(0.95f, 0.82f, 0.35f);
            if (GUILayout.Button("Crear con Plantilla Rápida...", EditorStyles.miniButton, GUILayout.Height(22)))
            {
                GenericMenu menu = new GenericMenu();
                menu.AddItem(new GUIContent("Relaciones: Ruptura de Pareja (Amor -> Enemigos)"), false, () => CreateEventFromPreset(0));
                menu.AddItem(new GUIContent("Relaciones: Del Odio al Amor (Enemigos -> Amor)"), false, () => CreateEventFromPreset(1));
                menu.AddItem(new GUIContent("Barco: Crisis de Raciones (Dilema Moral)"), false, () => CreateEventFromPreset(2));
                menu.AddItem(new GUIContent("Peligro: Cortocircuito en Taller (Avería Sala)"), false, () => CreateEventFromPreset(3));
                menu.AddItem(new GUIContent("Saqueo: Expedición a Ruinas (Loot & Stat Check)"), false, () => CreateEventFromPreset(4));
                menu.ShowAsContext();
            }
            GUI.backgroundColor = Color.white;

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
            if (GUILayout.Button("Guardar Asset", EditorStyles.toolbarButton, GUILayout.Width(110)))
            {
                SaveEventAsset(evt);
            }

            GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
            if (GUILayout.Button("Eliminar", EditorStyles.toolbarButton, GUILayout.Width(90)))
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

            // Selector de Modo: Asistente Guiado vs Vista Completa
            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = currentViewMode == EditorViewMode.Wizard ? new Color(0.35f, 0.75f, 1f) : Color.white;
            if (GUILayout.Button("Modo Asistente Guiado (Paso a Paso)", EditorStyles.miniButtonLeft, GUILayout.Height(26)))
            {
                currentViewMode = EditorViewMode.Wizard;
            }
            GUI.backgroundColor = currentViewMode == EditorViewMode.Advanced ? new Color(0.35f, 0.75f, 1f) : Color.white;
            if (GUILayout.Button("Vista Completa de Parámetros (Avanzado)", EditorStyles.miniButtonRight, GUILayout.Height(26)))
            {
                currentViewMode = EditorViewMode.Advanced;
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            float originalLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 230f;

            detailScroll = EditorGUILayout.BeginScrollView(detailScroll);

            if (currentViewMode == EditorViewMode.Wizard)
            {
                DrawWizardView(evt);
            }
            else
            {
                // 1. Datos Generales y Textos Bilingües
                DrawGeneralSettings(evt);

                // 2. Requisitos y Condiciones
                DrawRequirements(evt);

                // 3. Opciones y Consecuencias
                DrawOptionsAndOutcomes(evt);

                // 4. Panel de Debug en Play Mode
                DrawPlayModeDebugSection(evt);
            }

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
            evt.isOneShot = EditorGUILayout.ToggleLeft(" Evento Único (One-Shot, solo una vez por partida)", evt.isOneShot);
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
            foldoutResourceReqs = EditorGUILayout.Foldout(foldoutResourceReqs, "Requisitos de Recursos (Crisis o Abundancia)", true, EditorStyles.foldoutHeader);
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
            foldoutNavReqs = EditorGUILayout.Foldout(foldoutNavReqs, "Requisitos de Entorno y Navegación", true, EditorStyles.foldoutHeader);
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
            foldoutCrewReqs = EditorGUILayout.Foldout(foldoutCrewReqs, "Requisitos de Tripulación y Salud", true, EditorStyles.foldoutHeader);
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
                if (opt.requiredTrait != TraitId.None)
                    opt.requiresTraitPresent = EditorGUILayout.ToggleLeft(" Bloquear si nadie elegible tiene el rasgo", opt.requiresTraitPresent);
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
                opt.hasSuccessChance = EditorGUILayout.ToggleLeft(" ¿Tiene probabilidad de éxito / fallo?", opt.hasSuccessChance, EditorStyles.boldLabel);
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
            outcome.replenishCurrentNodeLoot = EditorGUILayout.ToggleLeft(" Reponer +1 carga de saqueo en el nodo actual", outcome.replenishCurrentNodeLoot);

            // Navegación y Vientos
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Navegación y Vientos:", EditorStyles.miniBoldLabel);
            EditorGUIUtility.labelWidth = 230f;
            outcome.travelTurnsDelta = EditorGUILayout.IntSlider("Turnos de Viaje Restante (+/-):", outcome.travelTurnsDelta, -3, 3);
            outcome.forceWindShift = EditorGUILayout.ToggleLeft(" Forzar cambio repentino de corriente de viento", outcome.forceWindShift);

            // Daños en Salas
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Daños en Salas del Barco:", EditorStyles.miniBoldLabel);
            outcome.damageRandomRoom = EditorGUILayout.ToggleLeft(" Dañar e inutilizar una sala construida al azar", outcome.damageRandomRoom);
            outcome.targetRoomDamage = EditorGUILayout.ToggleLeft(" Dañar e inutilizar una sala de tipo específico", outcome.targetRoomDamage);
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
            EditorGUIUtility.labelWidth = 45f;
            outcome.groupFaith = EditorGUILayout.FloatField("Fe:", outcome.groupFaith);
            EditorGUIUtility.labelWidth = 100f;
            outcome.lowestPairAffinity = EditorGUILayout.FloatField("Afinidad Pareja:", outcome.lowestPairAffinity);
            EditorGUILayout.EndHorizontal();

            // Partida de Expedición / Tierra
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Partida de Expedición / Tierra (Exploradores):", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 55f;
            outcome.partyMorale = EditorGUILayout.FloatField("Moral:", outcome.partyMorale);
            EditorGUIUtility.labelWidth = 55f;
            outcome.partyHealth = EditorGUILayout.FloatField("Salud:", outcome.partyHealth);
            EditorGUIUtility.labelWidth = 60f;
            outcome.partyEnergy = EditorGUILayout.FloatField("Energía:", outcome.partyEnergy);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUIUtility.labelWidth = 60f;
            outcome.partyTrauma = EditorGUILayout.FloatField("Trauma:", outcome.partyTrauma);
            EditorGUIUtility.labelWidth = 45f;
            outcome.partyFaith = EditorGUILayout.FloatField("Fe:", outcome.partyFaith);
            EditorGUIUtility.labelWidth = 60f;
            outcome.partyStrength = EditorGUILayout.IntField("Fuerza:", outcome.partyStrength);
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
            EditorGUIUtility.labelWidth = 45f;
            outcome.involvedFaith = EditorGUILayout.FloatField("Fe:", outcome.involvedFaith);
            EditorGUIUtility.labelWidth = 60f;
            outcome.involvedStrength = EditorGUILayout.IntField("Fuerza:", outcome.involvedStrength);
            EditorGUILayout.EndHorizontal();

            EditorGUIUtility.labelWidth = 240f;
            outcome.killInvolved = EditorGUILayout.ToggleLeft(" El tripulante implicado muere / se pierde para siempre", outcome.killInvolved);

            outcome.grantTraitToInvolved = EditorGUILayout.ToggleLeft(" ⭐ Otorgar un rasgo al tripulante implicado", outcome.grantTraitToInvolved);
            if (outcome.grantTraitToInvolved)
            {
                EditorGUIUtility.labelWidth = 190f;
                outcome.traitToGrant = (TraitId)EditorGUILayout.EnumPopup("  Rasgo a Otorgar:", outcome.traitToGrant);
            }

            outcome.removeTraitFromInvolved = EditorGUILayout.ToggleLeft(" Eliminar un rasgo del tripulante implicado", outcome.removeTraitFromInvolved);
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
            outcome.applyDrasticRelationshipChange = EditorGUILayout.ToggleLeft(" ¿Aplica Giro Drástico de Relación?", outcome.applyDrasticRelationshipChange, EditorStyles.boldLabel);
            if (outcome.applyDrasticRelationshipChange)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.Space(2);
                outcome.forceRelationshipTier = EditorGUILayout.ToggleLeft(" Forzar Salto Directo a Estado Objetivo", outcome.forceRelationshipTier, EditorStyles.boldLabel);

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
            outcome.recruit = EditorGUILayout.ToggleLeft(" Reclutar nuevo superviviente", outcome.recruit);
            outcome.killRandomCrew = EditorGUILayout.ToggleLeft(" Un tripulante vivo al azar muere en el evento", outcome.killRandomCrew);

            EditorGUILayout.EndVertical();
        }

        private void DrawPlayModeDebugSection(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("4. PLAY MODE DEBUG: FORZAR Y PROBAR EVENTO EN VIVO", EditorStyles.boldLabel);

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
                if (GUILayout.Button("Disparar en Pantalla (Modal In-Game)", GUILayout.Height(34)))
                {
                    controller.TriggerEventForced(evt, cA, cB);
                }

                GUI.backgroundColor = new Color(0.3f, 0.6f, 0.9f);
                if (GUILayout.Button("Aplicar Opción 1 Directamente", GUILayout.Height(34)))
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

        #region Asistente Guiado (Wizard Mode)

        private void DrawWizardView(EventDefinition evt)
        {
            EnsureEventHasValidOption(evt);

            DrawWizardStepper();
            EditorGUILayout.Space(6);

            EditorGUI.BeginChangeCheck();

            switch (wizardStep)
            {
                case 0:
                    DrawWizardStep0_Concept(evt);
                    break;
                case 1:
                    DrawWizardStep1_Conditions(evt);
                    break;
                case 2:
                    DrawWizardStep2_Options(evt);
                    break;
                case 3:
                    DrawWizardStep3_Outcomes(evt);
                    break;
                case 4:
                    DrawWizardStep4_SummaryAndTest(evt);
                    break;
            }

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(evt);
            }

            EditorGUILayout.Space(10);
            DrawWizardNavigationFooter(evt);
        }

        private void EnsureEventHasValidOption(EventDefinition evt)
        {
            if (evt.options == null)
                evt.options = new List<EventOption>();

            if (evt.options.Count == 0)
            {
                evt.options.Add(new EventOption
                {
                    labelSpanish = "Continuar travesía",
                    labelEnglish = "Continue journey",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "El incidente concluye y la nave sigue su curso.",
                        textEnglish = "The incident concludes and the ship continues its course."
                    }
                });
            }

            if (wizardSelectedOptionIndex >= evt.options.Count)
                wizardSelectedOptionIndex = evt.options.Count - 1;
            if (wizardSelectedOptionIndex < 0)
                wizardSelectedOptionIndex = 0;
        }

        private void DrawWizardStepper()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();

            for (int i = 0; i < wizardStepTitles.Length; i++)
            {
                bool isCurrent = (wizardStep == i);
                bool isPast = (i < wizardStep);

                Color prevColor = GUI.backgroundColor;
                if (isCurrent)
                    GUI.backgroundColor = new Color(0.25f, 0.65f, 1f);
                else if (isPast)
                    GUI.backgroundColor = new Color(0.7f, 0.95f, 0.7f);
                else
                    GUI.backgroundColor = new Color(0.9f, 0.9f, 0.9f);

                GUIStyle stepStyle = new GUIStyle(EditorStyles.toolbarButton)
                {
                    fontSize = 11,
                    fontStyle = isCurrent ? FontStyle.Bold : FontStyle.Normal,
                    fixedHeight = 28
                };

                if (GUILayout.Button(wizardStepTitles[i], stepStyle))
                {
                    wizardStep = i;
                    GUI.FocusControl(null);
                }

                GUI.backgroundColor = prevColor;
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);
            string guidance = "";
            switch (wizardStep)
            {
                case 0:
                    guidance = "Paso 1 de 5: Dale un nombre al evento, elige su categoría y escribe los textos en español e inglés. ¡O parte de una plantilla rápida!";
                    break;
                case 1:
                    guidance = "Paso 2 de 5: ¿Cuándo y dónde puede ocurrir este evento? (Si no marcas restricciones, saldrá de forma aleatoria general).";
                    break;
                case 2:
                    guidance = "Paso 3 de 5: Configura los botones de respuesta que tendrá el jugador, si cuestan recursos o si requieren pruebas de atributo.";
                    break;
                case 3:
                    guidance = "Paso 4 de 5: Consecuencias al elegir cada opción. Activa solo los módulos que quieras modificar (recursos, tripulación, relaciones...).";
                    break;
                case 4:
                    guidance = "Paso 5 de 5: Ficha resumen del evento. Comprueba que todo encaja, guarda el asset y pruébalo en tiempo real si estás en Play Mode.";
                    break;
            }
            EditorGUILayout.LabelField(guidance, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawWizardStep0_Concept(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("1. IDENTIDAD Y NARRATIVA DEL EVENTO", EditorStyles.boldLabel);

            // Plantillas rápidas
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Plantillas Rápidas (Carga un arquetipo listo para usar en 1 clic):", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();

            GUI.backgroundColor = new Color(0.95f, 0.65f, 0.65f);
            if (GUILayout.Button("Ruptura Pareja", EditorStyles.miniButton))
            {
                if (EditorUtility.DisplayDialog("Aplicar Plantilla", "¿Deseas aplicar la plantilla 'Ruptura de Pareja' a este evento?", "Sí, aplicar", "Cancelar"))
                    ApplyPreset(evt, 0);
            }

            GUI.backgroundColor = new Color(0.95f, 0.75f, 0.85f);
            if (GUILayout.Button("Odio al Amor", EditorStyles.miniButton))
            {
                if (EditorUtility.DisplayDialog("Aplicar Plantilla", "¿Deseas aplicar la plantilla 'Del Odio al Amor' a este evento?", "Sí, aplicar", "Cancelar"))
                    ApplyPreset(evt, 1);
            }

            GUI.backgroundColor = new Color(0.95f, 0.85f, 0.55f);
            if (GUILayout.Button("Crisis Raciones", EditorStyles.miniButton))
            {
                if (EditorUtility.DisplayDialog("Aplicar Plantilla", "¿Deseas aplicar la plantilla 'Crisis de Raciones' a este evento?", "Sí, aplicar", "Cancelar"))
                    ApplyPreset(evt, 2);
            }

            GUI.backgroundColor = new Color(0.95f, 0.55f, 0.45f);
            if (GUILayout.Button("Avería Sala", EditorStyles.miniButton))
            {
                if (EditorUtility.DisplayDialog("Aplicar Plantilla", "¿Deseas aplicar la plantilla 'Avería en Sala' a este evento?", "Sí, aplicar", "Cancelar"))
                    ApplyPreset(evt, 3);
            }

            GUI.backgroundColor = new Color(0.55f, 0.85f, 0.95f);
            if (GUILayout.Button("Saqueo / Loot", EditorStyles.miniButton))
            {
                if (EditorUtility.DisplayDialog("Aplicar Plantilla", "¿Deseas aplicar la plantilla 'Expedición de Saqueo' a este evento?", "Sí, aplicar", "Cancelar"))
                    ApplyPreset(evt, 4);
            }

            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(4);

            EditorGUIUtility.labelWidth = 200f;
            evt.eventId = EditorGUILayout.TextField("ID Técnico (eventId):", evt.eventId);
            evt.category = (EventCategory)EditorGUILayout.EnumPopup("Categoría:", evt.category);

            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Textos Bilingües que se mostrarán al jugador:", EditorStyles.boldLabel);

            if (evt is RelationshipEventDefinition)
            {
                EditorGUILayout.HelpBox("Puedes usar {0} y {1} en el título y la descripción para insertar los nombres de los dos personajes implicados.", MessageType.Info);
            }

            EditorGUILayout.LabelField("Título del Evento:", EditorStyles.miniBoldLabel);
            EditorGUIUtility.labelWidth = 100f;
            evt.titleSpanish = EditorGUILayout.TextField("  Español (ES):", evt.titleSpanish);
            evt.titleEnglish = EditorGUILayout.TextField("  Inglés (EN):", evt.titleEnglish);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Descripción Narrativa:", EditorStyles.miniBoldLabel);
            EditorGUILayout.LabelField("  Español (ES):", EditorStyles.miniLabel);
            evt.descriptionSpanish = EditorGUILayout.TextArea(evt.descriptionSpanish, GUILayout.MinHeight(44));
            EditorGUILayout.LabelField("  Inglés (EN):", EditorStyles.miniLabel);
            evt.descriptionEnglish = EditorGUILayout.TextArea(evt.descriptionEnglish, GUILayout.MinHeight(44));
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Frecuencia y Momento de Aparición:", EditorStyles.boldLabel);
            evt.isOneShot = EditorGUILayout.ToggleLeft(" Evento Único (One-Shot, solo una vez por partida)", evt.isOneShot);

            EditorGUIUtility.labelWidth = 230f;
            evt.weight = EditorGUILayout.Slider("Probabilidad / Peso (0.2 raro, 1 normal):", evt.weight, 0.1f, 4.0f);
            evt.minTurn = EditorGUILayout.IntSlider("Turno Mínimo de Aparición:", evt.minTurn, 1, 30);
            evt.maxTurn = EditorGUILayout.IntSlider("Turno Máximo (0 = sin límite):", evt.maxTurn, 0, 60);
            evt.cooldownTurns = EditorGUILayout.IntSlider("Turnos de Enfriamiento (Cooldown):", evt.cooldownTurns, 0, 20);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndVertical();
        }

        private void DrawWizardStep1_Conditions(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("2. ¿CUÁNDO Y DÓNDE PUEDE OCURRIR ESTE EVENTO?", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Indica qué requisitos deben cumplirse en la partida para que este evento pueda seleccionarse. Si no marcas nada, el evento podrá saltar libremente en cualquier momento.", MessageType.None);

            // Requisitos de Relaciones
            if (evt is RelationshipEventDefinition relEvt)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Requisitos de Relaciones entre Personajes:", EditorStyles.boldLabel);

                relEvt.requireSpecificTier = EditorGUILayout.ToggleLeft(" ¿Requiere que la pareja esté en un estado de relación específico?", relEvt.requireSpecificTier, EditorStyles.boldLabel);
                if (relEvt.requireSpecificTier)
                {
                    EditorGUI.indentLevel++;
                    relEvt.allowMultipleTiers = EditorGUILayout.ToggleLeft(" Permitir varios estados válidos", relEvt.allowMultipleTiers);
                    if (relEvt.allowMultipleTiers)
                    {
                        EnsureTierList(relEvt);
                        EditorGUILayout.BeginHorizontal();
                        foreach (RelationshipTier tier in Enum.GetValues(typeof(RelationshipTier)))
                        {
                            bool contains = relEvt.allowedTiers.Contains(tier);
                            bool toggle = EditorGUILayout.ToggleLeft($" {tier}", contains, GUILayout.Width(100));
                            if (toggle && !contains) relEvt.allowedTiers.Add(tier);
                            if (!toggle && contains) relEvt.allowedTiers.Remove(tier);
                        }
                        EditorGUILayout.EndHorizontal();
                    }
                    else
                    {
                        EditorGUIUtility.labelWidth = 200f;
                        relEvt.requiredTier = (RelationshipTier)EditorGUILayout.EnumPopup("Estado Requerido:", relEvt.requiredTier);
                    }
                    EditorGUI.indentLevel--;
                }

                EditorGUILayout.Space(2);
                relEvt.requiresSharingRoom = EditorGUILayout.ToggleLeft(" Requiere que ambos tripulantes compartan la misma sala", relEvt.requiresSharingRoom);

                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Rasgos que aumentan su probabilidad (Boosting Traits):", EditorStyles.miniBoldLabel);
                DrawBoostingTraitsList(relEvt);

                EditorGUIUtility.labelWidth = 250f;
                relEvt.boostingTraitMultiplier = EditorGUILayout.Slider("Multiplicador por Rasgo Coincidente:", relEvt.boostingTraitMultiplier, 1.1f, 3.0f);
                EditorGUILayout.EndVertical();
            }
            else
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                evt.requiresBuiltRoom = EditorGUILayout.ToggleLeft(" Requiere que exista una Sala Construida específica", evt.requiresBuiltRoom, EditorStyles.boldLabel);
                if (evt.requiresBuiltRoom)
                {
                    EditorGUIUtility.labelWidth = 200f;
                    evt.requiredRoom = (RoomType)EditorGUILayout.EnumPopup("Tipo de Sala Requerida:", evt.requiredRoom);
                }
                EditorGUILayout.EndVertical();
            }

            // Recursos
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Situación de Recursos (Crisis o Abundancia):", EditorStyles.boldLabel);

            evt.requireLowFood = EditorGUILayout.ToggleLeft(" Requiere Comida Baja (escasez de alimentos)", evt.requireLowFood);
            if (evt.requireLowFood)
            {
                EditorGUIUtility.labelWidth = 200f;
                evt.maxFoodThreshold = EditorGUILayout.IntSlider("  Comida Máxima Permitida:", evt.maxFoodThreshold, 0, 15);
            }

            evt.requireHighFood = EditorGUILayout.ToggleLeft(" Requiere Comida Abundante (banquetes o celebración)", evt.requireHighFood);
            if (evt.requireHighFood)
            {
                EditorGUIUtility.labelWidth = 200f;
                evt.minFoodThreshold = EditorGUILayout.IntSlider("  Comida Mínima Requerida:", evt.minFoodThreshold, 5, 50);
            }

            evt.requireLowMaterials = EditorGUILayout.ToggleLeft(" Requiere Materiales Bajos", evt.requireLowMaterials);
            if (evt.requireLowMaterials)
            {
                EditorGUIUtility.labelWidth = 200f;
                evt.maxMaterialsThreshold = EditorGUILayout.IntSlider("  Materiales Máximos:", evt.maxMaterialsThreshold, 0, 15);
            }

            evt.requireLowIntegrity = EditorGUILayout.ToggleLeft(" Requiere Casco Dañado", evt.requireLowIntegrity);
            if (evt.requireLowIntegrity)
            {
                EditorGUIUtility.labelWidth = 200f;
                evt.maxIntegrityThreshold = EditorGUILayout.Slider("  Casco Máximo Permitido (%):", evt.maxIntegrityThreshold, 5f, 90f);
            }
            EditorGUILayout.EndVertical();

            // Navegación
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Entorno y Navegación:", EditorStyles.boldLabel);

            EditorGUIUtility.labelWidth = 200f;
            evt.navigationState = (EventNavigationStateRequirement)EditorGUILayout.EnumPopup("Estado del Barco:", evt.navigationState);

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

            // Tripulación
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Estado de la Tripulación:", EditorStyles.boldLabel);

            evt.requireInjuredCrew = EditorGUILayout.ToggleLeft(" Requiere al menos un tripulante herido (salud < 40%)", evt.requireInjuredCrew);
            evt.requireHighTraumaCrew = EditorGUILayout.ToggleLeft(" Requiere al menos un tripulante con trauma alto (> 50%)", evt.requireHighTraumaCrew);

            evt.requireTraitInCrew = EditorGUILayout.ToggleLeft(" Requiere que algún tripulante posea un rasgo", evt.requireTraitInCrew);
            if (evt.requireTraitInCrew)
            {
                EditorGUIUtility.labelWidth = 200f;
                evt.requiredCrewTrait = (TraitId)EditorGUILayout.EnumPopup("  Rasgo Requerido:", evt.requiredCrewTrait);
            }

            EditorGUIUtility.labelWidth = 230f;
            evt.minLivingCrew = EditorGUILayout.IntSlider("Tripulación Viva Mínima:", evt.minLivingCrew, 1, 6);
            evt.maxLivingCrew = EditorGUILayout.IntSlider("Tripulación Viva Máxima (0=inf):", evt.maxLivingCrew, 0, 6);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndVertical();
        }

        private void DrawWizardStep2_Options(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("3. OPCIONES Y DECISIONES DEL JUGADOR", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Configura qué opciones tendrá el jugador en pantalla para responder a este evento.", MessageType.None);

            // Barra de pestañas de opciones
            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < evt.options.Count; i++)
            {
                bool isSel = (i == wizardSelectedOptionIndex);
                GUI.backgroundColor = isSel ? new Color(0.35f, 0.75f, 1f) : Color.white;
                string optTitle = !string.IsNullOrEmpty(evt.options[i].labelSpanish) ? evt.options[i].labelSpanish : $"Opción {i + 1}";
                if (optTitle.Length > 24) optTitle = optTitle.Substring(0, 22) + "...";

                if (GUILayout.Button($"Opción {i + 1}: {optTitle}", EditorStyles.toolbarButton, GUILayout.Height(26)))
                {
                    wizardSelectedOptionIndex = i;
                    lastInspectedOutcome = null;
                    GUI.FocusControl(null);
                }
            }

            GUI.backgroundColor = new Color(0.4f, 0.85f, 0.45f);
            if (GUILayout.Button("+ Añadir Opción", EditorStyles.toolbarButton, GUILayout.Width(120), GUILayout.Height(26)))
            {
                evt.options.Add(new EventOption
                {
                    labelSpanish = $"Nueva Opción {evt.options.Count + 1}",
                    labelEnglish = $"New Option {evt.options.Count + 1}",
                    defaultOutcome = new EventOutcome { textSpanish = "Desenlace resuelto.", textEnglish = "Outcome resolved." }
                });
                wizardSelectedOptionIndex = evt.options.Count - 1;
                lastInspectedOutcome = null;
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            if (wizardSelectedOptionIndex >= evt.options.Count)
                wizardSelectedOptionIndex = evt.options.Count - 1;

            EventOption opt = evt.options[wizardSelectedOptionIndex];

            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Configurando Opción #{wizardSelectedOptionIndex + 1}:", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (evt.options.Count > 1)
            {
                GUI.backgroundColor = new Color(0.9f, 0.35f, 0.35f);
                if (GUILayout.Button("✕ Eliminar Opción", GUILayout.Width(130)))
                {
                    evt.options.RemoveAt(wizardSelectedOptionIndex);
                    wizardSelectedOptionIndex = Mathf.Max(0, wizardSelectedOptionIndex - 1);
                    lastInspectedOutcome = null;
                    GUI.backgroundColor = Color.white;
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.EndVertical();
                    return;
                }
                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.EndHorizontal();

            // Textos del botón
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Texto del Botón:", EditorStyles.miniBoldLabel);
            EditorGUIUtility.labelWidth = 100f;
            opt.labelSpanish = EditorGUILayout.TextField("  Español (ES):", opt.labelSpanish);
            opt.labelEnglish = EditorGUILayout.TextField("  Inglés (EN):", opt.labelEnglish);

            // Requisitos y costes
            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Requisitos y Costes para poder pulsar el botón:", EditorStyles.miniBoldLabel);

            EditorGUIUtility.labelWidth = 200f;
            opt.requiredTrait = (TraitId)EditorGUILayout.EnumPopup("Rasgo Exclusivo:", opt.requiredTrait);
            if (opt.requiredTrait != TraitId.None)
                opt.requiresTraitPresent = EditorGUILayout.ToggleLeft(" Bloquear opción si nadie elegible tiene el rasgo", opt.requiresTraitPresent);
            opt.requiresFreeBed = EditorGUILayout.ToggleLeft(" Requiere tener al menos una cama libre en la nave", opt.requiresFreeBed);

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

            // Tirada de Azar
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            opt.hasSuccessChance = EditorGUILayout.ToggleLeft(" ¿Tiene probabilidad de éxito o fallo? (Risk vs Reward)", opt.hasSuccessChance, EditorStyles.boldLabel);
            if (opt.hasSuccessChance)
            {
                EditorGUIUtility.labelWidth = 180f;
                opt.successChancePercent = EditorGUILayout.Slider("Probabilidad de Éxito (%):", opt.successChancePercent, 5f, 95f);
                EditorGUILayout.HelpBox("Si tiene éxito se aplicará el Desenlace Principal. Si falla, se aplicará el Desenlace de Fracaso (puedes redactarlo en el Paso 4).", MessageType.Info);
                if (opt.failureOutcome == null)
                {
                    opt.failureOutcome = new EventOutcome
                    {
                        textSpanish = "El intento ha fracasado con consecuencias imprevistas.",
                        textEnglish = "The attempt failed with unforeseen consequences."
                    };
                }
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }

        private void DrawWizardStep3_Outcomes(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("4. CONSECUENCIAS Y DESENLACES", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Elige qué ocurre cuando el jugador selecciona cada opción. Puedes redactar los textos narrativos y activar solo los módulos que quieras modificar.", MessageType.None);

            // Selector de Opción
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Opción a Configurar:", GUILayout.Width(130));
            for (int i = 0; i < evt.options.Count; i++)
            {
                bool isSel = (i == wizardSelectedOptionIndex);
                GUI.backgroundColor = isSel ? new Color(0.35f, 0.75f, 1f) : Color.white;
                string optTitle = !string.IsNullOrEmpty(evt.options[i].labelSpanish) ? evt.options[i].labelSpanish : $"Opción {i + 1}";
                if (optTitle.Length > 20) optTitle = optTitle.Substring(0, 18) + "...";
                if (GUILayout.Button(optTitle, EditorStyles.toolbarButton))
                {
                    wizardSelectedOptionIndex = i;
                    lastInspectedOutcome = null;
                    GUI.FocusControl(null);
                }
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            EventOption opt = evt.options[wizardSelectedOptionIndex];

            // Selector de Tipo de Desenlace (Éxito vs Fracaso vs Rasgo)
            EditorGUILayout.Space(4);
            EditorGUILayout.BeginHorizontal();
            GUI.backgroundColor = wizardSelectedOutcomeType == 0 ? new Color(0.4f, 0.85f, 0.5f) : Color.white;
            if (GUILayout.Button("Desenlace Principal (Éxito)", EditorStyles.miniButtonLeft, GUILayout.Height(26)))
            {
                wizardSelectedOutcomeType = 0;
            }

            if (opt.hasSuccessChance)
            {
                GUI.backgroundColor = wizardSelectedOutcomeType == 1 ? new Color(0.95f, 0.5f, 0.5f) : Color.white;
                if (GUILayout.Button("Desenlace de Fracaso", EditorStyles.miniButtonMid, GUILayout.Height(26)))
                {
                    wizardSelectedOutcomeType = 1;
                }
            }

            if (opt.requiredTrait != TraitId.None)
            {
                GUI.backgroundColor = wizardSelectedOutcomeType == 2 ? new Color(0.95f, 0.8f, 0.3f) : Color.white;
                if (GUILayout.Button($"Con Rasgo [{opt.requiredTrait}]", EditorStyles.miniButtonRight, GUILayout.Height(26)))
                {
                    wizardSelectedOutcomeType = 2;
                }
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            EventOutcome currentOutcome = opt.defaultOutcome;
            string outcomeHeader = "Desenlace Principal / Éxito";
            if (wizardSelectedOutcomeType == 1 && opt.hasSuccessChance)
            {
                if (opt.failureOutcome == null) opt.failureOutcome = new EventOutcome();
                currentOutcome = opt.failureOutcome;
                outcomeHeader = "Desenlace en caso de Fracaso";
            }
            else if (wizardSelectedOutcomeType == 2 && opt.requiredTrait != TraitId.None)
            {
                if (opt.traitOutcome == null) opt.traitOutcome = new EventOutcome();
                currentOutcome = opt.traitOutcome;
                outcomeHeader = $"Desenlace Especial con Rasgo [{opt.requiredTrait}]";
            }

            if (lastInspectedOutcome != currentOutcome)
            {
                SyncOutcomeModuleFlags(currentOutcome);
                lastInspectedOutcome = currentOutcome;
            }

            // Mensajes narrativos
            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"Texto Narrativo ({outcomeHeader}):", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("  Español (ES):", EditorStyles.miniLabel);
            currentOutcome.textSpanish = EditorGUILayout.TextArea(currentOutcome.textSpanish, GUILayout.MinHeight(38));
            EditorGUILayout.LabelField("  Inglés (EN):", EditorStyles.miniLabel);
            currentOutcome.textEnglish = EditorGUILayout.TextArea(currentOutcome.textEnglish, GUILayout.MinHeight(38));
            EditorGUILayout.EndVertical();

            // Módulos de Consecuencias (Progressive Disclosure)
            EditorGUILayout.Space(6);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Módulos de Efectos Activos (Pulsa para activar o desactivar campos):", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            showEffectResources = DrawModuleToggleChip("Recursos", showEffectResources);
            showEffectCrew = DrawModuleToggleChip("Tripulación", showEffectCrew);
            showEffectRelationship = DrawModuleToggleChip("Relaciones", showEffectRelationship);
            showEffectRooms = DrawModuleToggleChip("Avería Sala", showEffectRooms);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            showEffectWinds = DrawModuleToggleChip("Navegación/Viento", showEffectWinds);
            showEffectCasualties = DrawModuleToggleChip("Bajas/Recluta", showEffectCasualties);
            showEffectTraits = DrawModuleToggleChip("⭐ Rasgos", showEffectTraits);
            EditorGUILayout.EndHorizontal();

            // Módulo: Recursos
            if (showEffectResources)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Recursos y Casco de la Nave:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectResources = false;
                    currentOutcome.food = 0;
                    currentOutcome.materials = 0;
                    currentOutcome.integrity = 0f;
                    currentOutcome.replenishCurrentNodeLoot = false;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 65f;
                currentOutcome.food = EditorGUILayout.IntField("Comida:", currentOutcome.food);
                EditorGUIUtility.labelWidth = 75f;
                currentOutcome.materials = EditorGUILayout.IntField("Materiales:", currentOutcome.materials);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.integrity = EditorGUILayout.FloatField("Casco:", currentOutcome.integrity);
                EditorGUILayout.EndHorizontal();
                currentOutcome.replenishCurrentNodeLoot = EditorGUILayout.ToggleLeft(" Reponer +1 carga de saqueo en el nodo actual", currentOutcome.replenishCurrentNodeLoot);
                EditorGUILayout.EndVertical();
            }

            // Módulo: Tripulación
            if (showEffectCrew)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Estado de la Tripulación (Moral, Salud, Hambre, Trauma):", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectCrew = false;
                    currentOutcome.groupMorale = 0f;
                    currentOutcome.groupHealth = 0f;
                    currentOutcome.groupEnergy = 0f;
                    currentOutcome.groupTrauma = 0f;
                    currentOutcome.groupHunger = 0f;
                    currentOutcome.groupFaith = 0f;
                    currentOutcome.partyMorale = 0f;
                    currentOutcome.partyHealth = 0f;
                    currentOutcome.partyEnergy = 0f;
                    currentOutcome.partyTrauma = 0f;
                    currentOutcome.partyFaith = 0f;
                    currentOutcome.partyStrength = 0;
                    currentOutcome.involvedMorale = 0f;
                    currentOutcome.involvedHealth = 0f;
                    currentOutcome.involvedEnergy = 0f;
                    currentOutcome.involvedTrauma = 0f;
                    currentOutcome.involvedHunger = 0f;
                    currentOutcome.involvedFaith = 0f;
                    currentOutcome.involvedStrength = 0;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.LabelField("Toda la Tripulación Viva (Grupo):", EditorStyles.miniBoldLabel);
                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.groupMorale = EditorGUILayout.FloatField("Moral:", currentOutcome.groupMorale);
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.groupHealth = EditorGUILayout.FloatField("Salud:", currentOutcome.groupHealth);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.groupEnergy = EditorGUILayout.FloatField("Energía:", currentOutcome.groupEnergy);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.groupTrauma = EditorGUILayout.FloatField("Trauma:", currentOutcome.groupTrauma);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.groupHunger = EditorGUILayout.FloatField("Hambre:", currentOutcome.groupHunger);
                EditorGUIUtility.labelWidth = 40f;
                currentOutcome.groupFaith = EditorGUILayout.FloatField("Fe:", currentOutcome.groupFaith);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField("Partida de Expedición / Tierra (Exploradores):", EditorStyles.miniBoldLabel);
                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.partyMorale = EditorGUILayout.FloatField("Moral:", currentOutcome.partyMorale);
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.partyHealth = EditorGUILayout.FloatField("Salud:", currentOutcome.partyHealth);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.partyEnergy = EditorGUILayout.FloatField("Energía:", currentOutcome.partyEnergy);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.partyTrauma = EditorGUILayout.FloatField("Trauma:", currentOutcome.partyTrauma);
                EditorGUIUtility.labelWidth = 45f;
                currentOutcome.partyFaith = EditorGUILayout.FloatField("Fe:", currentOutcome.partyFaith);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.partyStrength = EditorGUILayout.IntField("Fuerza:", currentOutcome.partyStrength);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField("Tripulante Implicado (el que ejecuta la opción):", EditorStyles.miniBoldLabel);
                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.involvedMorale = EditorGUILayout.FloatField("Moral:", currentOutcome.involvedMorale);
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.involvedHealth = EditorGUILayout.FloatField("Salud:", currentOutcome.involvedHealth);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.involvedEnergy = EditorGUILayout.FloatField("Energía:", currentOutcome.involvedEnergy);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.involvedTrauma = EditorGUILayout.FloatField("Trauma:", currentOutcome.involvedTrauma);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.involvedHunger = EditorGUILayout.FloatField("Hambre:", currentOutcome.involvedHunger);
                EditorGUIUtility.labelWidth = 45f;
                currentOutcome.involvedFaith = EditorGUILayout.FloatField("Fe:", currentOutcome.involvedFaith);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.involvedStrength = EditorGUILayout.IntField("Fuerza:", currentOutcome.involvedStrength);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
            }

            // Módulo: Relaciones
            if (showEffectRelationship)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Relaciones entre Personajes y Pareja Implicada:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectRelationship = false;
                    currentOutcome.applyDrasticRelationshipChange = false;
                    currentOutcome.forceRelationshipTier = false;
                    currentOutcome.relationshipAffinityDelta = 0f;
                    currentOutcome.forcedExactAffinity = 0f;
                    currentOutcome.lowestPairAffinity = 0f;
                    currentOutcome.pairMorale = 0f;
                    currentOutcome.pairHealth = 0f;
                    currentOutcome.pairEnergy = 0f;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.LabelField("Pareja de Personajes Implicada:", EditorStyles.miniBoldLabel);
                EditorGUILayout.BeginHorizontal();
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.pairMorale = EditorGUILayout.FloatField("Moral:", currentOutcome.pairMorale);
                EditorGUIUtility.labelWidth = 55f;
                currentOutcome.pairHealth = EditorGUILayout.FloatField("Salud:", currentOutcome.pairHealth);
                EditorGUIUtility.labelWidth = 60f;
                currentOutcome.pairEnergy = EditorGUILayout.FloatField("Energía:", currentOutcome.pairEnergy);
                EditorGUILayout.EndHorizontal();

                EditorGUIUtility.labelWidth = 240f;
                currentOutcome.applyDrasticRelationshipChange = EditorGUILayout.ToggleLeft(" ¿Aplica Giro Drástico de Relación?", currentOutcome.applyDrasticRelationshipChange, EditorStyles.boldLabel);
                if (currentOutcome.applyDrasticRelationshipChange)
                {
                    EditorGUI.indentLevel++;
                    currentOutcome.forceRelationshipTier = EditorGUILayout.ToggleLeft(" Forzar Salto Directo a Estado Objetivo", currentOutcome.forceRelationshipTier, EditorStyles.boldLabel);
                    EditorGUIUtility.labelWidth = 230f;
                    if (currentOutcome.forceRelationshipTier)
                    {
                        currentOutcome.targetRelationshipTier = (RelationshipTier)EditorGUILayout.EnumPopup("Estado Objetivo:", currentOutcome.targetRelationshipTier);
                        currentOutcome.forcedExactAffinity = EditorGUILayout.Slider("Afinidad Exacta (-100 a 100):", currentOutcome.forcedExactAffinity, -100f, 100f);
                    }
                    else
                    {
                        currentOutcome.relationshipAffinityDelta = EditorGUILayout.Slider("Delta de Afinidad (+/-):", currentOutcome.relationshipAffinityDelta, -100f, 100f);
                    }
                    EditorGUI.indentLevel--;
                }

                EditorGUIUtility.labelWidth = 230f;
                currentOutcome.lowestPairAffinity = EditorGUILayout.FloatField("Delta en la Peor Pareja de la Nave:", currentOutcome.lowestPairAffinity);
                EditorGUILayout.EndVertical();
            }

            // Módulo: Avería en Salas
            if (showEffectRooms)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Daños y Averías en Salas del Barco:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectRooms = false;
                    currentOutcome.damageRandomRoom = false;
                    currentOutcome.targetRoomDamage = false;
                }
                EditorGUILayout.EndHorizontal();

                currentOutcome.damageRandomRoom = EditorGUILayout.ToggleLeft(" Dañar e inutilizar una sala construida al azar", currentOutcome.damageRandomRoom);
                currentOutcome.targetRoomDamage = EditorGUILayout.ToggleLeft(" Dañar e inutilizar una sala de tipo específico", currentOutcome.targetRoomDamage);
                if (currentOutcome.targetRoomDamage)
                {
                    EditorGUIUtility.labelWidth = 190f;
                    currentOutcome.roomToDamage = (RoomType)EditorGUILayout.EnumPopup("  Tipo de Sala a Dañar:", currentOutcome.roomToDamage);
                }
                EditorGUILayout.EndVertical();
            }

            // Módulo: Navegación y Vientos
            if (showEffectWinds)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Navegación y Vientos:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectWinds = false;
                    currentOutcome.travelTurnsDelta = 0;
                    currentOutcome.forceWindShift = false;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUIUtility.labelWidth = 230f;
                currentOutcome.travelTurnsDelta = EditorGUILayout.IntSlider("Turnos de Viaje Restante (+/-):", currentOutcome.travelTurnsDelta, -3, 3);
                currentOutcome.forceWindShift = EditorGUILayout.ToggleLeft(" Forzar cambio repentino de corriente de viento", currentOutcome.forceWindShift);
                EditorGUILayout.EndVertical();
            }

            // Módulo: Bajas y Reclutas
            if (showEffectCasualties)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Bajas, Muertes y Supervivientes:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectCasualties = false;
                    currentOutcome.killInvolved = false;
                    currentOutcome.killRandomCrew = false;
                    currentOutcome.recruit = false;
                }
                EditorGUILayout.EndHorizontal();

                currentOutcome.recruit = EditorGUILayout.ToggleLeft(" Reclutar nuevo superviviente (si hay cama disponible)", currentOutcome.recruit);
                currentOutcome.killInvolved = EditorGUILayout.ToggleLeft(" El tripulante implicado muere / se pierde en el evento", currentOutcome.killInvolved);
                currentOutcome.killRandomCrew = EditorGUILayout.ToggleLeft(" Un tripulante vivo al azar muere en el evento", currentOutcome.killRandomCrew);
                EditorGUILayout.EndVertical();
            }

            // Módulo: Rasgos
            if (showEffectTraits)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("⭐ Rasgos de Personalidad:", EditorStyles.boldLabel);
                if (GUILayout.Button("✕ Quitar", GUILayout.Width(65)))
                {
                    showEffectTraits = false;
                    currentOutcome.grantTraitToInvolved = false;
                    currentOutcome.removeTraitFromInvolved = false;
                }
                EditorGUILayout.EndHorizontal();

                currentOutcome.grantTraitToInvolved = EditorGUILayout.ToggleLeft(" ⭐ Otorgar un rasgo al tripulante implicado", currentOutcome.grantTraitToInvolved);
                if (currentOutcome.grantTraitToInvolved)
                {
                    EditorGUIUtility.labelWidth = 190f;
                    currentOutcome.traitToGrant = (TraitId)EditorGUILayout.EnumPopup("  Rasgo a Otorgar:", currentOutcome.traitToGrant);
                }

                currentOutcome.removeTraitFromInvolved = EditorGUILayout.ToggleLeft(" Eliminar un rasgo del tripulante implicado", currentOutcome.removeTraitFromInvolved);
                if (currentOutcome.removeTraitFromInvolved)
                {
                    EditorGUIUtility.labelWidth = 190f;
                    currentOutcome.traitToRemove = (TraitId)EditorGUILayout.EnumPopup("  Rasgo a Eliminar:", currentOutcome.traitToRemove);
                }
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }

        private void DrawWizardStep4_SummaryAndTest(EventDefinition evt)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("5. FICHA RESUMEN Y PRUEBAS EN VIVO", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Comprueba la estructura completa de tu evento tal y como se experimentará en partida.", MessageType.None);

            // Cabecera Ficha
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            Color catColor = GetCategoryColor(evt.category);
            GUI.backgroundColor = catColor;
            GUILayout.Box(GetCategoryAbbr(evt.category), GUILayout.Width(32), GUILayout.Height(28));
            GUI.backgroundColor = Color.white;

            EditorGUILayout.BeginVertical();
            string title = !string.IsNullOrEmpty(evt.titleSpanish) ? evt.titleSpanish : evt.eventId;
            EditorGUILayout.LabelField($"{title} ({evt.category})", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"ID: {evt.eventId} | Peso: {evt.weight:F1} | Cooldown: {evt.cooldownTurns}t | Turnos: {evt.minTurn}-{ (evt.maxTurn == 0 ? "inf" : evt.maxTurn.ToString()) }", EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Descripción Narrativa:", EditorStyles.miniBoldLabel);
            EditorGUILayout.LabelField(!string.IsNullOrEmpty(evt.descriptionSpanish) ? evt.descriptionSpanish : "(Sin descripción en español)", EditorStyles.wordWrappedLabel);

            // Requisitos
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Condiciones de Activación:", EditorStyles.miniBoldLabel);
            List<string> reqs = new List<string>();
            if (evt is RelationshipEventDefinition r)
            {
                if (r.requireSpecificTier)
                    reqs.Add("Estado pareja: " + (r.allowMultipleTiers ? string.Join(", ", r.allowedTiers) : r.requiredTier.ToString()));
                if (r.requiresSharingRoom)
                    reqs.Add("Ambos en la misma sala");
            }
            if (evt.requiresBuiltRoom) reqs.Add($"Sala construida: {evt.requiredRoom}");
            if (evt.requireLowFood) reqs.Add($"Comida escasa (<= {evt.maxFoodThreshold})");
            if (evt.requireHighFood) reqs.Add($"Comida abundante (>= {evt.minFoodThreshold})");
            if (evt.requireLowMaterials) reqs.Add($"Materiales escasos (<= {evt.maxMaterialsThreshold})");
            if (evt.requireLowIntegrity) reqs.Add($"Casco dañado (<= {evt.maxIntegrityThreshold}%)");
            if (evt.navigationState != EventNavigationStateRequirement.Any) reqs.Add($"Navegación: {evt.navigationState}");
            if (evt.requireSpecificBiome) reqs.Add($"Bioma: {evt.requiredBiome}");
            if (evt.requireInjuredCrew) reqs.Add("Al menos un tripulante herido");
            if (evt.requireHighTraumaCrew) reqs.Add("Al menos un tripulante con trauma alto");
            if (evt.requireTraitInCrew) reqs.Add($"Tripulante con rasgo '{evt.requiredCrewTrait}'");

            if (reqs.Count == 0)
                EditorGUILayout.LabelField("  • Puede saltar en cualquier momento durante la partida (sin restricciones especiales).");
            else
            {
                foreach (string rStr in reqs)
                    EditorGUILayout.LabelField($"  • {rStr}");
            }

            // Opciones y Efectos
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Opciones y Decisiones del Jugador:", EditorStyles.miniBoldLabel);
            if (evt.options != null)
            {
                for (int i = 0; i < evt.options.Count; i++)
                {
                    EventOption opt = evt.options[i];
                    string optLabel = !string.IsNullOrEmpty(opt.labelSpanish) ? opt.labelSpanish : $"Opción {i + 1}";

                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.LabelField($"Opción {i + 1}: \"{optLabel}\"", EditorStyles.boldLabel);

                    List<string> costs = new List<string>();
                    if (opt.requiredFood > 0) costs.Add($"{opt.requiredFood} Comida");
                    if (opt.requiredMaterials > 0) costs.Add($"{opt.requiredMaterials} Materiales");
                    if (opt.requiredStat != CrewStatType.None) costs.Add($"Prueba: {opt.requiredStat} >= {opt.minStatValue}");
                    if (opt.requiredTrait != TraitId.None) costs.Add(opt.requiresTraitPresent ? $"Rasgo obligatorio: {opt.requiredTrait}" : $"Rasgo requerido: {opt.requiredTrait}");
                    if (opt.requiresFreeBed) costs.Add("Cama libre");

                    if (costs.Count > 0)
                        EditorGUILayout.LabelField($"   Requisitos/Costes: {string.Join(" | ", costs)}", EditorStyles.miniLabel);

                    if (opt.hasSuccessChance)
                        EditorGUILayout.LabelField($"   Probabilidad de Éxito: {opt.successChancePercent:F0}%", EditorStyles.miniLabel);

                    if (opt.defaultOutcome != null)
                    {
                        string descEffects = EventSystem.DescribeEffects(opt.defaultOutcome);
                        EditorGUILayout.LabelField($"   Desenlace: \"{opt.defaultOutcome.textSpanish}\"", EditorStyles.miniLabel);
                        if (!string.IsNullOrEmpty(descEffects))
                            EditorGUILayout.LabelField($"   Impacto: {descEffects}", EditorStyles.miniBoldLabel);
                    }
                    EditorGUILayout.EndVertical();
                }
            }

            EditorGUILayout.EndVertical();

            // Botón de guardado
            EditorGUILayout.Space(6);
            GUI.backgroundColor = new Color(0.35f, 0.85f, 0.45f);
            if (GUILayout.Button("Guardar Asset del Evento", GUILayout.Height(32)))
            {
                SaveEventAsset(evt);
            }
            GUI.backgroundColor = Color.white;

            // Panel de Play Mode Debug
            EditorGUILayout.Space(8);
            DrawPlayModeDebugSection(evt);

            EditorGUILayout.EndVertical();
        }

        private void DrawWizardNavigationFooter(EventDefinition evt)
        {
            EditorGUILayout.BeginHorizontal();

            if (wizardStep > 0)
            {
                if (GUILayout.Button("← Paso Anterior", GUILayout.Height(30), GUILayout.Width(140)))
                {
                    wizardStep--;
                    GUI.FocusControl(null);
                }
            }
            else
            {
                GUILayout.Space(140);
            }

            GUILayout.FlexibleSpace();

            GUI.backgroundColor = new Color(0.35f, 0.8f, 0.45f);
            if (GUILayout.Button("Guardar Asset", GUILayout.Height(30), GUILayout.Width(130)))
            {
                SaveEventAsset(evt);
            }
            GUI.backgroundColor = Color.white;

            if (wizardStep < wizardStepTitles.Length - 1)
            {
                GUI.backgroundColor = new Color(0.3f, 0.75f, 1f);
                if (GUILayout.Button("Paso Siguiente →", GUILayout.Height(30), GUILayout.Width(140)))
                {
                    wizardStep++;
                    GUI.FocusControl(null);
                }
                GUI.backgroundColor = Color.white;
            }
            else
            {
                GUI.backgroundColor = new Color(0.95f, 0.75f, 0.2f);
                if (GUILayout.Button("Finalizar Asistente", GUILayout.Height(30), GUILayout.Width(140)))
                {
                    SaveEventAsset(evt);
                    EditorUtility.DisplayDialog("Evento Guardado", $"El evento '{evt.eventId}' ha sido configurado y guardado correctamente.", "Aceptar");
                }
                GUI.backgroundColor = Color.white;
            }

            EditorGUILayout.EndHorizontal();
        }

        private bool DrawModuleToggleChip(string label, bool isActive)
        {
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = isActive ? new Color(0.35f, 0.85f, 0.45f) : new Color(0.85f, 0.85f, 0.85f);
            bool pressed = GUILayout.Button(label, EditorStyles.miniButton, GUILayout.Height(24));
            GUI.backgroundColor = prev;
            return pressed ? !isActive : isActive;
        }

        private void SyncOutcomeModuleFlags(EventOutcome outcome)
        {
            if (outcome == null) return;
            showEffectResources = outcome.food != 0 || outcome.materials != 0 || Mathf.Abs(outcome.integrity) > 0.01f ||
                                  outcome.replenishCurrentNodeLoot;
            showEffectCrew = Mathf.Abs(outcome.groupMorale) > 0.01f || Mathf.Abs(outcome.groupHealth) > 0.01f ||
                             Mathf.Abs(outcome.groupEnergy) > 0.01f || Mathf.Abs(outcome.groupTrauma) > 0.01f ||
                             Mathf.Abs(outcome.groupHunger) > 0.01f || Mathf.Abs(outcome.groupFaith) > 0.01f ||
                             Mathf.Abs(outcome.partyMorale) > 0.01f || Mathf.Abs(outcome.partyHealth) > 0.01f ||
                             Mathf.Abs(outcome.partyEnergy) > 0.01f || Mathf.Abs(outcome.partyTrauma) > 0.01f ||
                             Mathf.Abs(outcome.partyFaith) > 0.01f || outcome.partyStrength != 0 ||
                             Mathf.Abs(outcome.involvedMorale) > 0.01f || Mathf.Abs(outcome.involvedHealth) > 0.01f ||
                             Mathf.Abs(outcome.involvedEnergy) > 0.01f || Mathf.Abs(outcome.involvedTrauma) > 0.01f ||
                             Mathf.Abs(outcome.involvedHunger) > 0.01f || Mathf.Abs(outcome.involvedFaith) > 0.01f ||
                             outcome.involvedStrength != 0;
            showEffectRelationship = outcome.applyDrasticRelationshipChange || Mathf.Abs(outcome.relationshipAffinityDelta) > 0.01f ||
                                     outcome.forceRelationshipTier || Mathf.Abs(outcome.lowestPairAffinity) > 0.01f ||
                                     Mathf.Abs(outcome.pairMorale) > 0.01f || Mathf.Abs(outcome.pairHealth) > 0.01f ||
                                     Mathf.Abs(outcome.pairEnergy) > 0.01f;
            showEffectRooms = outcome.damageRandomRoom || outcome.targetRoomDamage;
            showEffectWinds = outcome.travelTurnsDelta != 0 || outcome.forceWindShift;
            showEffectCasualties = outcome.killInvolved || outcome.killRandomCrew || outcome.recruit;
            showEffectTraits = outcome.grantTraitToInvolved || outcome.removeTraitFromInvolved;
        }

        #endregion

        #region Plantillas Rápidas (Presets)

        private void CreateEventFromPreset(int presetIndex)
        {
            string id = "event_" + DateTime.Now.ToString("HHmmss");
            EventDefinition newAsset;
            if (presetIndex == 0 || presetIndex == 1)
                newAsset = ScriptableObject.CreateInstance<RelationshipEventDefinition>();
            else
                newAsset = ScriptableObject.CreateInstance<EventDefinition>();

            newAsset.eventId = id;
            ApplyPreset(newAsset, presetIndex);
            SaveAndRegisterEvent(newAsset, id);
            currentViewMode = EditorViewMode.Wizard;
            wizardStep = 0;
        }

        public void ApplyPreset(EventDefinition evt, int presetIndex)
        {
            if (evt == null) return;
            switch (presetIndex)
            {
                case 0:
                    ApplyPreset_Breakup(evt);
                    break;
                case 1:
                    ApplyPreset_HateToLove(evt);
                    break;
                case 2:
                    ApplyPreset_FoodCrisis(evt);
                    break;
                case 3:
                    ApplyPreset_RoomBreakdown(evt);
                    break;
                case 4:
                    ApplyPreset_RiskyExpedition(evt);
                    break;
            }
            EditorUtility.SetDirty(evt);
            PopulateTextsFromLocalizationIfEmpty(evt);
        }

        private void ApplyPreset_Breakup(EventDefinition evt)
        {
            evt.category = EventCategory.Relationship;
            if (string.IsNullOrEmpty(evt.eventId) || evt.eventId.StartsWith("event_"))
                evt.eventId = "relationship_breakup";

            evt.titleSpanish = "Distanciamiento Amargo: {0} y {1}";
            evt.titleEnglish = "Bitter Estrangement: {0} & {1}";
            evt.descriptionSpanish = "La tensión entre {0} y {1} llega a un punto crítico durante sus labores. Se dicen cosas hirientes que no se pueden retirar.";
            evt.descriptionEnglish = "Tension between {0} and {1} reaches a boiling point over shared duties. Words are exchanged that cannot be taken back.";

            if (evt is RelationshipEventDefinition rel)
            {
                rel.requireSpecificTier = true;
                rel.allowMultipleTiers = true;
                rel.allowedTiers = new List<RelationshipTier> { RelationshipTier.Love, RelationshipTier.Friendship };
            }

            evt.options = new List<EventOption>
            {
                new EventOption
                {
                    labelSpanish = "Aceptar el distanciamiento y separarse",
                    labelEnglish = "Accept the distance and part ways",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Deciden mantener la distancia. El vínculo que una vez los unió se enfría hasta convertirse en enemistad.",
                        textEnglish = "They decide to keep their distance. The warmth that once bonded them turns into enmity.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Enemies,
                        forcedExactAffinity = -75f,
                        pairMorale = -20f
                    }
                },
                new EventOption
                {
                    labelSpanish = "Intentar mediar para calmar los ánimos",
                    labelEnglish = "Try to intervene and de-escalate",
                    requiredStat = CrewStatType.Intelligence,
                    minStatValue = 4,
                    hasSuccessChance = true,
                    successChancePercent = 65f,
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Una intervención sosegada evita el desastre. Acuerdan discrepar, retrocediendo a una tensa rivalidad.",
                        textEnglish = "A calm intervention prevents disaster. They agree to disagree, stepping back into tense rivalry.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Rivalry,
                        forcedExactAffinity = -30f
                    },
                    failureOutcome = new EventOutcome
                    {
                        textSpanish = "El intento de mediar empeora todo drásticamente. Vuelan acusaciones y nace un profundo resentimiento.",
                        textEnglish = "The attempt to mediate backfires horribly. Accusations fly and deep resentment takes root.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Enemies,
                        forcedExactAffinity = -95f,
                        groupTrauma = 15f
                    }
                }
            };
        }

        private void ApplyPreset_HateToLove(EventDefinition evt)
        {
            evt.category = EventCategory.Relationship;
            if (string.IsNullOrEmpty(evt.eventId) || evt.eventId.StartsWith("event_"))
                evt.eventId = "hate_to_love_spark";

            evt.titleSpanish = "Una Chispa Inesperada: {0} y {1}";
            evt.titleEnglish = "An Unexpected Spark: {0} & {1}";
            evt.descriptionSpanish = "Trabajando bajo duras condiciones, {0} y {1} descubren una faceta inesperada del otro. El hielo comienza a derretirse.";
            evt.descriptionEnglish = "While working under harsh conditions, {0} and {1} unexpectedly see a different side of each other. The frost begins to melt.";

            if (evt is RelationshipEventDefinition rel)
            {
                rel.requireSpecificTier = true;
                rel.allowMultipleTiers = true;
                rel.allowedTiers = new List<RelationshipTier> { RelationshipTier.Enemies, RelationshipTier.Rivalry };
            }

            evt.options = new List<EventOption>
            {
                new EventOption
                {
                    labelSpanish = "Reconocer la conexión y perdonar",
                    labelEnglish = "Acknowledge the connection and forgive",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Contra todo pronóstico, viejos rencores se desvanecen en una intensa ola de afecto sincero.",
                        textEnglish = "Against all odds, old grudges wash away in an intense surge of affection.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Love,
                        forcedExactAffinity = 80f,
                        pairMorale = 25f
                    }
                },
                new EventOption
                {
                    labelSpanish = "Pactar una tregua neutral",
                    labelEnglish = "Call a temporary truce",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Se dan la mano y acuerdan dejar a un lado la animadversión por el bien del barco.",
                        textEnglish = "They shake hands and agree to put animosity aside for the ship's survival.",
                        applyDrasticRelationshipChange = true,
                        forceRelationshipTier = true,
                        targetRelationshipTier = RelationshipTier.Neutral,
                        forcedExactAffinity = 0f
                    }
                }
            };
        }

        private void ApplyPreset_FoodCrisis(EventDefinition evt)
        {
            evt.category = EventCategory.Ship;
            if (string.IsNullOrEmpty(evt.eventId) || evt.eventId.StartsWith("event_"))
                evt.eventId = "rations_dilemma";

            evt.titleSpanish = "Dilema de Racionamiento";
            evt.titleEnglish = "Dwindling Rations";
            evt.descriptionSpanish = "Las reservas de víveres están peligrosamente bajas. La tripulación se congrega en la despensa exigiendo un plan de contingencia.";
            evt.descriptionEnglish = "Food stores are dangerously low. The crew gathers around the pantry, demanding a plan before bellies begin to ache.";
            evt.requireLowFood = true;
            evt.maxFoodThreshold = 4;

            evt.options = new List<EventOption>
            {
                new EventOption
                {
                    labelSpanish = "Imponer medias raciones a todos",
                    labelEnglish = "Enforce half rations for everyone",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Todos se aprietan el cinturón. El hambre aprieta y decae el ánimo, pero se preserva la comida restante.",
                        textEnglish = "Everyone tightens their belts. Hunger rises and tempers fray, but precious food is preserved.",
                        groupHunger = 25f,
                        groupMorale = -12f,
                        food = 1
                    }
                },
                new EventOption
                {
                    labelSpanish = "Cocinar un buen banquete para levantar la moral",
                    labelEnglish = "Cook a warm feast to boost spirits",
                    requiredFood = 2,
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "El delicioso olor a comida caliente llena la nave. La moral se dispara, olvidando por un día las penurias de mañana.",
                        textEnglish = "The delicious smell of hot food fills the ship. Spirits soar, forgetting tomorrow's hardships.",
                        groupMorale = 25f,
                        groupHunger = -30f
                    }
                }
            };
        }

        private void ApplyPreset_RoomBreakdown(EventDefinition evt)
        {
            evt.category = EventCategory.Danger;
            if (string.IsNullOrEmpty(evt.eventId) || evt.eventId.StartsWith("event_"))
                evt.eventId = "workshop_shortcircuit";

            evt.titleSpanish = "Cortocircuito en el Taller";
            evt.titleEnglish = "Power Surge in the Workshop";
            evt.descriptionSpanish = "Humo negro y chispas brotan sin control de los paneles. ¡El taller corre riesgo de incendio y colapso total!";
            evt.descriptionEnglish = "Acrid black smoke and sparks erupt from the machinery. The workshop is at risk of complete burnout!";
            evt.requiresBuiltRoom = true;
            evt.requiredRoom = RoomType.Workshop;

            evt.options = new List<EventOption>
            {
                new EventOption
                {
                    labelSpanish = "Afrontar las chispas y reparar los disyuntores",
                    labelEnglish = "Brave the sparks and rewire the breakers",
                    requiredMaterials = 1,
                    requiredStat = CrewStatType.Intelligence,
                    minStatValue = 4,
                    hasSuccessChance = true,
                    successChancePercent = 70f,
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "¡Una rápida intervención estabiliza la red eléctrica antes de daños mayores!",
                        textEnglish = "A swift intervention stabilizes the grid before critical damage occurs!",
                        integrity = 5f,
                        groupMorale = 10f
                    },
                    failureOutcome = new EventOutcome
                    {
                        textSpanish = "Una llamarada abrasa al tripulante y quema los delicados engranajes del taller.",
                        textEnglish = "A burst of flame scorches the technician and burns through the delicate mechanisms.",
                        damageRandomRoom = true,
                        involvedHealth = -25f,
                        integrity = -10f
                    }
                },
                new EventOption
                {
                    labelSpanish = "Evacuar y sellar los mamparos",
                    labelEnglish = "Evacuate and seal the bulkheads",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "La sala queda aislada. El fuego se apaga por falta de oxígeno, pero la sala queda totalmente inutilizada.",
                        textEnglish = "The room is isolated. The fire dies of suffocation, but the workshop will need rebuilding.",
                        damageRandomRoom = true,
                        materials = -1
                    }
                }
            };
        }

        private void ApplyPreset_RiskyExpedition(EventDefinition evt)
        {
            evt.category = EventCategory.Loot;
            if (string.IsNullOrEmpty(evt.eventId) || evt.eventId.StartsWith("event_"))
                evt.eventId = "ancient_ruins_cache";

            evt.titleSpanish = "Alijo en Ruinas Flotantes";
            evt.titleEnglish = "Sunken Sky-Cache";
            evt.descriptionSpanish = "Los sensores detectan un contenedor antiguo encajado en un pilar en ruinas a punto de derrumbarse.";
            evt.descriptionEnglish = "Sensors detect an ancient container lodged precariously on a crumbling sky-pillar.";
            evt.navigationState = EventNavigationStateRequirement.OnlyWhileFlying;

            evt.options = new List<EventOption>
            {
                new EventOption
                {
                    labelSpanish = "Enviar a un escalador audaz a recuperarlo",
                    labelEnglish = "Send a daring climber to salvage it",
                    requiredStat = CrewStatType.Strength,
                    minStatValue = 4,
                    hasSuccessChance = true,
                    successChancePercent = 70f,
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "¡Con gran agilidad, la caja es subida a bordo intacta! Un rico botín de materiales y provisiones.",
                        textEnglish = "With impressive agility, the crate is hauled aboard intact! A rich haul of materials and rations.",
                        materials = 4,
                        food = 3,
                        involvedMorale = 15f
                    },
                    failureOutcome = new EventOutcome
                    {
                        textSpanish = "¡El pilar de piedra se desploma! El tripulante se golpea contra el casco, magullado y con las manos vacías.",
                        textEnglish = "The stone pillar collapses! The climber falls back on the safety rope, battered and empty-handed.",
                        involvedHealth = -25f,
                        involvedTrauma = 15f,
                        integrity = -5f
                    }
                },
                new EventOption
                {
                    labelSpanish = "Demasiado arriesgado - continuar el rumbo",
                    labelEnglish = "Too risky - keep sailing forward",
                    defaultOutcome = new EventOutcome
                    {
                        textSpanish = "Prevalece la prudencia. Las ruinas se desvanecen en la niebla a popa del barco.",
                        textEnglish = "Caution prevails. The sky-pillar fades into the fog behind the ship.",
                        travelTurnsDelta = -1
                    }
                }
            };
        }

        #endregion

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
            currentViewMode = EditorViewMode.Wizard;
            wizardStep = 0;
            PopulateTextsFromLocalizationIfEmpty(asset);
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
