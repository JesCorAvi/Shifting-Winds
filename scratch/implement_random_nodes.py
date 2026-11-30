# 1. Update GameConfig.cs
config_path = 'Assets/Scripts/Data/GameConfig.cs'
with open(config_path, 'r', encoding='utf-8') as f:
    config_text = f.read()

target_config = '''        [Header("Dificultad infinita (Fase 4)")]'''

new_config_fields = '''        [Header("Generación Procedural y Rejugabilidad")]
        [Tooltip("Si es true, en cada inicio de partida los biomas y tipos de cada nodo exterior se asignan de forma aleatoria.")]
        public bool randomizeNodesOnNewRun = true;
        [Tooltip("Si es true, el patrón de viento con el que arranca la partida se elige al azar entre los disponibles.")]
        public bool randomizeStartingWind = true;

        [Header("Dificultad infinita (Fase 4)")]'''

if target_config in config_text:
    config_text = config_text.replace(target_config, new_config_fields, 1)
    with open(config_path, 'w', encoding='utf-8') as f:
        f.write(config_text)
    print("GameConfig.cs updated with procedural settings!")
else:
    print("Warning: target_config not found!")

# 2. Update MapSystem.cs
mapsys_path = 'Assets/Scripts/Systems/MapSystem.cs'
with open(mapsys_path, 'r', encoding='utf-8') as f:
    mapsys_text = f.read()

# Add RandomizeMapNodes method and randomizeStartingWind in InitializeMap
old_init_map = '''        public static void InitializeMap(GameState state)
        {
            if (state == null)
                return;

            state.Map = new MapState
            {
                CurrentNodeIndex = 0,
                IsLanded = false,
                Travel = null,
                WindPatternIndex = 0,
                TurnsUntilWindShift = Random.Range(3, 6),
                Expedition = null
            };'''

new_init_map = '''        public static void InitializeMap(GameState state)
        {
            if (state == null)
                return;

            int startingPattern = 0;
            if (state.Database != null && state.Database.config != null && state.Database.config.randomizeStartingWind)
            {
                int totalPatterns = state.Database.windPatterns != null && state.Database.windPatterns.Count > 0
                    ? state.Database.windPatterns.Count
                    : 4;
                startingPattern = Random.Range(0, totalPatterns);
            }

            state.Map = new MapState
            {
                CurrentNodeIndex = 0,
                IsLanded = false,
                Travel = null,
                WindPatternIndex = startingPattern,
                TurnsUntilWindShift = Random.Range(3, 6),
                Expedition = null
            };'''

if old_init_map in mapsys_text:
    mapsys_text = mapsys_text.replace(old_init_map, new_init_map, 1)
    print("MapSystem.InitializeMap updated!")
else:
    print("Warning: old_init_map not found!")

# Append RandomizeMapNodes at the bottom of MapSystem
randomize_nodes_code = '''
        /// <summary>
        /// Generación procedural de cada inicio de partida:
        /// Conserva la posición del canvas de cada nodo (la red geográfica y las rutas de viento),
        /// pero aleatoriza el bioma, botín, nombre e identidad de todos los nodos exteriores (1..N).
        /// El nodo 0 permanece siempre como el Hub central de inicio (Pueblo Central).
        /// </summary>
        public static void RandomizeMapNodes(GameState state, GameDatabase database)
        {
            if (state == null || state.MapNodes == null || state.MapNodes.Count <= 1)
                return;

            // 1. Instanciar copias en memoria para no mutar los assets en disco
            for (int i = 0; i < state.MapNodes.Count; i++)
            {
                if (state.MapNodes[i] != null)
                    state.MapNodes[i] = Object.Instantiate(state.MapNodes[i]);
            }

            List<BiomeDefinition> biomes = new List<BiomeDefinition>();
            if (database != null && database.biomes != null && database.biomes.Count > 0)
            {
                foreach (BiomeDefinition b in database.biomes)
                {
                    if (b != null && b.category != BiomeCategory.CentralHub)
                        biomes.Add(b);
                }
            }

            if (biomes.Count == 0)
            {
                foreach (BiomeDefinition b in MapLibrary.CreateDefaultBiomes())
                {
                    if (b != null && b.category != BiomeCategory.CentralHub)
                        biomes.Add(b);
                }
            }

            if (biomes.Count == 0)
                return;

            // 2. Barajamos las 18 identidades temáticas por defecto para variedad y balance
            List<MapNodeDefinition> templates = MapLibrary.CreateDefaultNodes(biomes);
            List<MapNodeDefinition> outerTemplates = new List<MapNodeDefinition>();
            for (int i = 1; i < templates.Count; i++)
            {
                if (templates[i] != null)
                    outerTemplates.Add(templates[i]);
            }

            // Barajar templates
            for (int i = outerTemplates.Count - 1; i > 0; i--)
            {
                int r = Random.Range(0, i + 1);
                MapNodeDefinition tmp = outerTemplates[i];
                outerTemplates[i] = outerTemplates[r];
                outerTemplates[r] = tmp;
            }

            // 3. Asignar a cada nodo exterior (1..N) conservando su mapPosition original
            for (int i = 1; i < state.MapNodes.Count; i++)
            {
                MapNodeDefinition node = state.MapNodes[i];
                if (node == null) continue;

                Vector2 originalPos = node.mapPosition;

                if (i - 1 < outerTemplates.Count)
                {
                    MapNodeDefinition template = outerTemplates[i - 1];
                    node.nodeId = template.nodeId;
                    node.displayName = template.displayName;
                    node.description = template.description;
                    node.biome = template.biome;
                    node.lootFood = template.lootFood;
                    node.lootMaterials = template.lootMaterials;
                    node.maxLootCharges = template.maxLootCharges;
                    node.replenishTurns = template.replenishTurns;
                    node.customExpeditionTurns = template.customExpeditionTurns;
                    node.icon = template.icon;
                    node.uniqueArtworkOverride = template.uniqueArtworkOverride;
                    node.placeholderColor = template.placeholderColor;
                }
                else
                {
                    BiomeDefinition rolledBiome = biomes[Random.Range(0, biomes.Count)];
                    node.biome = rolledBiome;
                    node.nodeId = $"node_{i}_{rolledBiome.biomeId}";
                    node.displayName = Localization.BiomeName(rolledBiome);
                    node.description = Localization.BiomeDescription(rolledBiome);
                    node.lootFood = 0;
                    node.lootMaterials = 0;
                    node.maxLootCharges = rolledBiome.defaultLootCharges;
                    node.replenishTurns = rolledBiome.replenishTurns;
                    node.customExpeditionTurns = rolledBiome.defaultExpeditionTurns;
                    node.placeholderColor = rolledBiome.ambientColor;
                    node.icon = rolledBiome.mapPinIcon;
                }

                node.mapPosition = originalPos;
            }
        }
    }
}
'''

# Replace the last closing braces of MapSystem.cs
idx_last_brace = mapsys_text.rfind('    }')
if idx_last_brace != -1:
    mapsys_text = mapsys_text[:idx_last_brace] + randomize_nodes_code
    with open(mapsys_path, 'w', encoding='utf-8') as f:
        f.write(mapsys_text)
    print("MapSystem.cs updated with RandomizeMapNodes!")
else:
    print("Warning: closing brace not found in MapSystem.cs!")

# 3. Update GameState.cs
gamestate_path = 'Assets/Scripts/Core/GameState.cs'
with open(gamestate_path, 'r', encoding='utf-8') as f:
    gamestate_text = f.read()

old_state_init = '''            // El prototipo funciona sin setup: usa los 6 nodos integrados.
            if (MapNodes.Count == 0)
                MapNodes.AddRange(MapLibrary.CreateDefaultNodes());

            MapSystem.InitializeMap(this);'''

new_state_init = '''            // El prototipo funciona sin setup: usa los 19 nodos integrados.
            if (MapNodes.Count == 0)
                MapNodes.AddRange(MapLibrary.CreateDefaultNodes());

            // En cada inicio de partida, aleatorizar lo que es cada nodo si está activo en la config
            bool shouldRandomize = database != null && database.config != null
                ? database.config.randomizeNodesOnNewRun
                : true;

            if (shouldRandomize)
            {
                MapSystem.RandomizeMapNodes(this, database);
            }

            MapSystem.InitializeMap(this);'''

if old_state_init in gamestate_text:
    gamestate_text = gamestate_text.replace(old_state_init, new_state_init, 1)
    with open(gamestate_path, 'w', encoding='utf-8') as f:
        f.write(gamestate_text)
    print("GameState.cs updated with procedural node initialization!")
else:
    print("Warning: old_state_init not found in GameState.cs!")

# 4. Update MapVisualEditorWindow.cs to include the toggles in Economy Tab
editor_path = 'Assets/Editor/MapVisualEditorWindow.cs'
with open(editor_path, 'r', encoding='utf-8') as f:
    editor_text = f.read()

target_editor = '''            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📦 Recursos Iniciales", EditorStyles.boldLabel);'''

new_editor_block = '''            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("🎲 Generación Procedural y Rejugabilidad", EditorStyles.boldLabel);
            config.randomizeNodesOnNewRun = EditorGUILayout.Toggle("Aleatorizar nodos en cada partida", config.randomizeNodesOnNewRun);
            config.randomizeStartingWind = EditorGUILayout.Toggle("Aleatorizar viento inicial al empezar", config.randomizeStartingWind);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📦 Recursos Iniciales", EditorStyles.boldLabel);'''

if target_editor in editor_text:
    editor_text = editor_text.replace(target_editor, new_editor_block, 1)
    with open(editor_path, 'w', encoding='utf-8') as f:
        f.write(editor_text)
    print("MapVisualEditorWindow.cs updated with procedural toggles!")
else:
    print("Warning: target_editor not found in MapVisualEditorWindow.cs!")
