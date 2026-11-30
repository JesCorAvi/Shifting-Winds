path = 'Assets/Editor/MapVisualEditorWindow.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Fix conn.favorabilityModifier -> conn.turnsModifier / conn.isFavorable
old_line_color = '''                Color lineColor = conn.favorabilityModifier > 0
                    ? new Color(0.95f, 0.72f, 0.20f, 0.85f) // Favorable: oro
                    : (conn.favorabilityModifier < 0
                        ? new Color(0.85f, 0.35f, 0.35f, 0.85f) // Desfavorable: rojo/naranja
                        : new Color(0.45f, 0.70f, 0.90f, 0.70f)); // Normal: cian'''

new_line_color = '''                Color lineColor = conn.isFavorable
                    ? new Color(0.95f, 0.72f, 0.20f, 0.85f) // Favorable: oro
                    : (conn.turnsModifier > 0
                        ? new Color(0.85f, 0.35f, 0.35f, 0.85f) // Lento / Desfavorable
                        : new Color(0.45f, 0.70f, 0.90f, 0.70f)); // Normal: cian'''

text = text.replace(old_line_color, new_line_color, 1)

old_fav_symbol = 'string favSymbol = conn.favorabilityModifier > 0 ? "⚡ [A Favor]" : (conn.favorabilityModifier < 0 ? "🌪 [En Contra]" : "💨 [Normal]");'
new_fav_symbol = 'string favSymbol = conn.isFavorable ? "⚡ [A Favor]" : (conn.turnsModifier > 0 ? "🌪 [Lento]" : "💨 [Normal]");'
text = text.replace(old_fav_symbol, new_fav_symbol, 1)

# 2. Fix new connection creation
old_conn_create = '''                string[] favOptions = new string[] { "Viento en Contra / Lento (-1)", "Viento Cruzado / Normal (0)", "Viento a Favor / Rápido (+1)" };
                int currentFavChoice = newConnFavorability == 1 ? 2 : (newConnFavorability == -1 ? 0 : 1);
                int newFavChoice = EditorGUILayout.Popup("Favorabilidad", currentFavChoice, favOptions);
                newConnFavorability = newFavChoice == 2 ? 1 : (newFavChoice == 0 ? -1 : 0);

                if (GUILayout.Button("Conectar Nodos con Flecha Direccional", GUILayout.Height(28)))
                {
                    if (newConnFromIndex != newConnToIndex)
                    {
                        if (pattern.connections == null)
                            pattern.connections = new List<WindConnection>();

                        pattern.connections.Add(new WindConnection(newConnFromIndex, newConnToIndex, true, newConnFavorability));
                        EditorUtility.SetDirty(pattern);
                    }
                }'''

new_conn_create = '''                string[] favOptions = new string[] { "Viento Cruzado / Lento (+1 turno)", "Viento Normal (0 turnos)", "Viento a Favor / Rápido (-1 turno)" };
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
                }'''

text = text.replace(old_conn_create, new_conn_create, 1)

# 3. Fix GameConfig fields in DrawEconomyTab
old_economy = '''            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📦 Recursos Iniciales", EditorStyles.boldLabel);
            config.initialFood = EditorGUILayout.IntSlider("Comida inicial", config.initialFood, 0, 50);
            config.initialMaterials = EditorGUILayout.IntSlider("Materiales iniciales", config.initialMaterials, 0, 50);
            config.initialIntegrity = EditorGUILayout.IntSlider("Integridad inicial", config.initialIntegrity, 1, 100);
            config.maxIntegrity = EditorGUILayout.IntSlider("Integridad máxima", config.maxIntegrity, 10, 100);
            config.starvationHealthPenalty = EditorGUILayout.IntSlider("Daño por inanición", config.starvationHealthPenalty, 1, 30);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📈 Progresión de Dificultad (Presión)", EditorStyles.boldLabel);
            config.difficultyTierTurns = EditorGUILayout.IntSlider("Turnos por nivel de dificultad", config.difficultyTierTurns, 2, 20);
            config.difficultyMaxTier = EditorGUILayout.IntSlider("Nivel máximo de dificultad", config.difficultyMaxTier, 1, 10);
            config.difficultyHullDamagePerTier = EditorGUILayout.IntSlider("Desgaste extra de casco por nivel", config.difficultyHullDamagePerTier, 0, 5);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("💨 Vientos y Navegación", EditorStyles.boldLabel);
            config.windShiftIntervalMin = EditorGUILayout.IntSlider("Mínimo turnos para cambio de viento", config.windShiftIntervalMin, 1, 10);
            config.windShiftIntervalMax = EditorGUILayout.IntSlider("Máximo turnos para cambio de viento", config.windShiftIntervalMax, 2, 15);
            EditorGUILayout.EndVertical();'''

new_economy = '''            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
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
            EditorGUILayout.EndVertical();'''

text = text.replace(old_economy, new_economy, 1)

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print("MapVisualEditorWindow.cs patched successfully!")
