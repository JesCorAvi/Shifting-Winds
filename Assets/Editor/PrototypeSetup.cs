using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Prepara los assets de datos del prototipo y configura la escena Prototype.unity.
    /// Es idempotente: se puede volver a ejecutar de forma segura.
    /// </summary>
    public static class PrototypeSetup
    {
        private const string ScenePath = "Assets/Scenes/Prototype.unity";
        private const string SampleScenePath = "Assets/Scenes/SampleScene.unity";
        private const string DataRoot = "Assets/Data";

        [MenuItem("Shifting Winds/Resetear o Regenerar Prototipo", priority = 100)]
        public static void SetupPrototype()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[ShiftingWinds] Sal de Play Mode antes de ejecutar el setup.");
                return;
            }

            EnsureFolders();
            GameConfig config = CreateOrLoad<GameConfig>($"{DataRoot}/GameConfig.asset");
            ShipLayout shipLayout = CreateOrLoad<ShipLayout>($"{DataRoot}/ShipLayout.asset");
            LocalizationDatabase localization = CreateOrLoad<LocalizationDatabase>($"{DataRoot}/Localization.asset");
            MergeLocalizationDefaults(localization);
            if (shipLayout.canvasSize == Vector2.zero)
                shipLayout.canvasSize = new Vector2(1920f, 1080f);
            if (shipLayout.canvasScale <= 0.0001f)
                shipLayout.canvasScale = 0.01f;
            if (shipLayout.hullWorldSize.x <= 0.01f || shipLayout.hullWorldSize.y <= 0.01f)
                shipLayout.hullWorldSize = new Vector2(22f, 11f);
            if (shipLayout.shipUiSize.x <= 1f || shipLayout.shipUiSize.y <= 1f)
                shipLayout.shipUiSize = new Vector2(1500f, 750f);
            if (shipLayout.roomUiSize.x <= 1f || shipLayout.roomUiSize.y <= 1f)
                shipLayout.roomUiSize = new Vector2(260f, 130f);
            if (shipLayout.crewTokenUiSize.x <= 1f || shipLayout.crewTokenUiSize.y <= 1f)
                shipLayout.crewTokenUiSize = new Vector2(64f, 112f);
            if (shipLayout.crewDeckPositions == null || shipLayout.crewDeckPositions.Count < 5)
            {
                shipLayout.crewDeckPositions = new List<Vector2>
                {
                    new Vector2(-196f, 145f),
                    new Vector2(-98f, 145f),
                    new Vector2(0f, 145f),
                    new Vector2(98f, 145f),
                    new Vector2(196f, 145f)
                };
            }
            if (shipLayout.panelScale <= 0f)
                shipLayout.panelScale = 1f;
            if (shipLayout.crewTokenScale <= 0f)
                shipLayout.crewTokenScale = 1f;
            EditorUtility.SetDirty(shipLayout);

            List<TraitDefinition> allTraits = CreateAllTraits(
                out TraitDefinition manitas,
                out TraitDefinition gymrat,
                out TraitDefinition optimista,
                out TraitDefinition pesimista,
                out TraitDefinition impulsivo,
                out TraitDefinition naturalista,
                out TraitDefinition introvertido,
                out TraitDefinition extrovertido);

            RoomDefinition bedsStart = CreateRoom(
                "Beds_Start", RoomType.Beds, "Camas", "C",
                "Camas y descanso. Marca el tope de tripulación.",
                new Color(0.31f, 0.26f, 0.40f), 2, 3, 0, false, false);

            RoomDefinition kitchenStart = CreateRoom(
                "Kitchen_Start", RoomType.Kitchen, "Cocina", "K",
                "Produce Comida según la Fuerza y la eficiencia de los asignados.",
                new Color(0.37f, 0.29f, 0.21f), 2, 0, 0, false, false);

            RoomDefinition workshopStart = CreateRoom(
                "Workshop_Start", RoomType.Workshop, "Taller", "W",
                "Repara el casco. Manitas mejora la reparación.",
                new Color(0.21f, 0.31f, 0.29f), 2, 0, 0, false, false);

            RoomDefinition bedsExtra = CreateRoom(
                "Beds_Extra", RoomType.Beds, "Camas", "C",
                "Añade 2 camas al barco. Sube el tope de tripulación.",
                new Color(0.31f, 0.26f, 0.40f), 2, 2, 20, true, false);

            RoomDefinition kitchen = CreateRoom(
                "Kitchen", RoomType.Kitchen, "Cocina", "K",
                "Añade puestos de cocina y producción de Comida.",
                new Color(0.37f, 0.29f, 0.21f), 2, 0, 20, true, false);

            RoomDefinition workshop = CreateRoom(
                "Workshop", RoomType.Workshop, "Taller", "W",
                "Añade puestos de reparación del casco.",
                new Color(0.21f, 0.31f, 0.29f), 2, 0, 20, true, false);

            RoomDefinition recreation = CreateRoom(
                "Recreation", RoomType.Recreation, "Recreación", "R",
                "Recupera Ánimo de los asignados y un poco del grupo.",
                new Color(0.33f, 0.24f, 0.34f), 2, 0, 15, true, false);

            RoomDefinition storage = CreateRoom(
                "Storage", RoomType.Storage, "Almacenamiento", "A",
                "Amplía la capacidad máxima de Comida y Materiales del barco.",
                new Color(0.38f, 0.32f, 0.22f), 1, 0, 15, true, false);

            RoomDefinition library = CreateRoom(
                "Library", RoomType.Library, "Biblioteca", "B",
                "Estudio continuo que aumenta permanentemente la Inteligencia.",
                new Color(0.22f, 0.32f, 0.45f), 2, 0, 20, true, false);

            RoomDefinition gym = CreateRoom(
                "Gym", RoomType.Gym, "Gimnasio", "G",
                "Entrenamiento físico que aumenta permanentemente la Fuerza.",
                new Color(0.48f, 0.22f, 0.20f), 2, 0, 20, true, false);

            RoomDefinition brig = CreateRoom(
                "Brig", RoomType.Brig, "Cárcel", "J",
                "Celda de contención para tripulantes rebeldes o disruptivos.",
                new Color(0.25f, 0.25f, 0.28f), 2, 0, 25, true, false);

            RoomDefinition cartographer = CreateRoom(
                "Cartographer", RoomType.Cartographer, "Cartógrafo", "M",
                "Reduce tiempos de viaje y predice la rotación de los vientos.",
                new Color(0.20f, 0.38f, 0.36f), 1, 0, 25, true, true);

            RoomDefinition counselor = CreateRoom(
                "Counselor", RoomType.Counselor, "Orientador", "O",
                "Atención psicológica que estabiliza crisis de Fe y Trauma severo.",
                new Color(0.42f, 0.38f, 0.25f), 1, 0, 20, true, true);

            CrewDefinition elena = CreateCrew("Elena", "Elena", "Vargas", 4, 6, 5, new Color(0.82f, 0.65f, 0.50f), manitas, optimista);
            CrewDefinition marco = CreateCrew("Marco", "Marco", "Ruiz", 7, 3, 4, new Color(0.70f, 0.52f, 0.38f), gymrat, impulsivo);
            CrewDefinition nadia = CreateCrew("Nadia", "Nadia", "Soto", 3, 7, 6, new Color(0.55f, 0.42f, 0.32f), naturalista, introvertido);
            CrewDefinition tomas = CreateCrew("Tomas", "Tomás", "Lira", 5, 5, 4, new Color(0.78f, 0.60f, 0.45f), manitas, pesimista);
            CrewDefinition lucia = CreateCrew("Lucia", "Lucía", "Ferrer", 4, 4, 8, new Color(0.85f, 0.70f, 0.58f), extrovertido, optimista);

            GameDatabase database = CreateOrLoad<GameDatabase>($"{DataRoot}/GameDatabase.asset");
            database.config = config;
            database.shipLayout = shipLayout;
            database.localization = localization;

            CharacterCustomizationLibrary charLib = CreateOrLoad<CharacterCustomizationLibrary>($"{DataRoot}/CharacterCustomizationLibrary.asset");
            if (charLib.hairStyles == null || charLib.hairStyles.Count == 0)
            {
                CharacterCustomizationLibrary defaults = CharacterCustomizationLibrary.CreateDefault();
                charLib.bodyTypes = defaults.bodyTypes;
                charLib.hairStyles = defaults.hairStyles;
                charLib.facialHairs = defaults.facialHairs;
                charLib.faceDetails = defaults.faceDetails;
                charLib.outfits = defaults.outfits;
                charLib.skinTones = defaults.skinTones;
                charLib.hairColors = defaults.hairColors;
                charLib.clothingColors = defaults.clothingColors;
                charLib.randomFirstNames = defaults.randomFirstNames;
                charLib.randomSurnames = defaults.randomSurnames;
                EditorUtility.SetDirty(charLib);
            }
            TraitCompatibilityMatrix traitMatrix = CreateOrLoad<TraitCompatibilityMatrix>($"{DataRoot}/TraitCompatibilityMatrix.asset");
            if (traitMatrix.Entries == null || traitMatrix.Entries.Count == 0)
            {
                traitMatrix.SetDefaultCompatibilities();
                EditorUtility.SetDirty(traitMatrix);
            }
            database.traitCompatibility = traitMatrix;
            database.characterLibrary = charLib;
            database.startingRooms = new List<RoomDefinition> { workshopStart, bedsStart, kitchenStart };
            database.buildableRooms = new List<RoomDefinition> { bedsExtra, kitchen, workshop, recreation, storage, library, gym, brig, cartographer, counselor };
            database.crew = new List<CrewDefinition> { elena, marco, nadia, tomas, lucia };
            database.traits = allTraits;
            database.events = CreateEventAssets();
            database.biomes = CreateBiomeAssets();
            database.mapNodes = CreateMapNodeAssets(database.biomes);
            database.windPatterns = CreateWindPatternAssets(database.mapNodes.Count);
            database.shipHullSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FlyingShip.png");
            database.shipPerspectiveHullSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipPerspectiveHull.png");
            database.shipPerspectiveMastsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipPerspectiveMasts.png");
            database.flightGroundAerialSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FlightGroundAerial.png");
            database.shipGroundShadowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipGroundShadow.png");
            database.shipBalloonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipBalloon.png");
            database.shipInteriorHullSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipInteriorHull.png");
            database.shipExteriorCoverSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipExteriorCover.png");
            Sprite beast01 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Beasts/FlyingBeast_01.png");
            Sprite beast02 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Beasts/FlyingBeast_02.png");
            Sprite rodSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Beasts/FishingRod.png");
            database.defaultFlyingBeastSprite = beast01;
            database.flyingBeastSprites = new List<Sprite> { beast01, beast02 };
            database.fishingRodSprite = rodSprite;
            database.skyDaySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Cielo/fondo_cielo_dia_2083x1000_v02.png");
            database.oceanSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Océano/oceano_v01.png");
            database.mountain1Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v01.png");
            database.mountain2Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v02.png");
            database.mountain3Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Montañas/montaña_v03.png");
            database.mistSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/Neblina/neblina_v01.png");
            database.groundPrairieSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/World/Entorno/fondo tierra lateral hierba/fondo_tierra_lateral_hierba_v02.png");
            database.cloudGroundShadowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ShipGroundShadow.png");
            EditorUtility.SetDirty(database);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AssetDatabase.ImportAsset("Assets/UI/GameUITheme.tss", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/UI/GameUI.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/UI/RoomSlot.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/UI/CrewCard.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/UI/CrewToken.uxml", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/UI/BuildRow.uxml", ImportAssetOptions.ForceUpdate);

            VisualTreeAsset mainUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/GameUI.uxml");
            VisualTreeAsset roomTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/RoomSlot.uxml");
            VisualTreeAsset cardTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/CrewCard.uxml");
            VisualTreeAsset tokenTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/CrewToken.uxml");
            VisualTreeAsset buildRowTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/BuildRow.uxml");

            if (mainUxml == null || roomTemplate == null || cardTemplate == null || tokenTemplate == null || buildRowTemplate == null)
            {
                Debug.LogError("[ShiftingWinds] No se pudieron cargar los UXML de Assets/UI. Revisa la consola de importación.");
                return;
            }

            PanelSettings panelSettings = GetOrCreatePanelSettings();

            PrepareScene(database, mainUxml, panelSettings, roomTemplate, cardTemplate, tokenTemplate, buildRowTemplate);
            Selection.activeObject = database;
            EditorGUIUtility.PingObject(database);
            Debug.Log("[ShiftingWinds] Prototipo preparado con UI Toolkit. Abre Assets/Scenes/Prototype.unity y pulsa Play.");
        }

        private static PanelSettings GetOrCreatePanelSettings()
        {
            const string panelPath = "Assets/UI/GameUIPanelSettings.asset";
            PanelSettings panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, panelPath);
            }

            ThemeStyleSheet theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/UI/GameUITheme.tss");
            if (theme != null)
                panel.themeStyleSheet = theme;
            else
                Debug.LogWarning("[ShiftingWinds] No se encontró GameUITheme.tss; la UI usará estilos propios.");

            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0.5f;
            EditorUtility.SetDirty(panel);
            return panel;
        }

        private static void PrepareScene(
            GameDatabase database,
            VisualTreeAsset mainUxml,
            PanelSettings panelSettings,
            VisualTreeAsset roomTemplate,
            VisualTreeAsset cardTemplate,
            VisualTreeAsset tokenTemplate,
            VisualTreeAsset buildRowTemplate)
        {
            if (!System.IO.File.Exists(ScenePath))
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SampleScenePath) == null)
                {
                    Debug.LogError("[ShiftingWinds] No se encuentra SampleScene.unity.");
                    return;
                }

                EditorSceneManager.SaveOpenScenes();
                AssetDatabase.CopyAsset(SampleScenePath, ScenePath);
                AssetDatabase.Refresh();
            }

            Scene active = EditorSceneManager.GetActiveScene();
            if (active.path != ScenePath)
            {
                EditorSceneManager.SaveOpenScenes();
                active = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            GameObject cameraObject = GameObject.Find("Main Camera");
            CameraController cameraController = cameraObject != null ? cameraObject.GetComponent<CameraController>() : null;
            Camera camera = cameraObject != null ? cameraObject.GetComponent<Camera>() : null;

            GameObject shipObject = GameObject.Find("FlyingShip");
            if (shipObject != null)
                Object.DestroyImmediate(shipObject);

            GameObject skyObject = GameObject.Find("SkyBackground");
            if (skyObject != null)
                Object.DestroyImmediate(skyObject);

            if (cameraController != null)
            {
                cameraController.panButton = 1;
                cameraController.minZoom = 3.5f;
                cameraController.maxZoom = 6.5f;
                cameraController.enabled = false;
                EditorUtility.SetDirty(cameraController);
            }

            if (camera != null)
            {
                camera.orthographic = true;
                camera.orthographicSize = 6f;
                cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                EditorUtility.SetDirty(camera);
            }

            GameObject root = GameObject.Find("GameRoot");
            if (root == null)
                root = new GameObject("GameRoot");

            GameBootstrap bootstrap = root.GetComponent<GameBootstrap>();
            if (bootstrap == null)
                bootstrap = root.AddComponent<GameBootstrap>();

            bootstrap.database = database;
            bootstrap.cameraController = cameraController;

            GameObject uiRoot = GameObject.Find("UIRoot");
            if (uiRoot == null)
                uiRoot = new GameObject("UIRoot");
            uiRoot.transform.SetParent(root.transform, false);

            UIDocument document = uiRoot.GetComponent<UIDocument>();
            if (document == null)
                document = uiRoot.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            document.visualTreeAsset = mainUxml;
            document.sortingOrder = 0;

            GameUIController uiController = uiRoot.GetComponent<GameUIController>();
            if (uiController == null)
                uiController = uiRoot.AddComponent<GameUIController>();
            uiController.document = document;
            uiController.roomSlotTemplate = roomTemplate;
            uiController.crewCardTemplate = cardTemplate;
            uiController.crewTokenTemplate = tokenTemplate;
            uiController.buildRowTemplate = buildRowTemplate;

            bootstrap.uiController = uiController;
            EditorUtility.SetDirty(bootstrap);
            EditorUtility.SetDirty(document);
            EditorUtility.SetDirty(uiController);

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveScene(active);

            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            if (!scenes.Any(s => s.path == ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }

        private static TraitDefinition CreateTrait(string fileName, TraitId id, string displayName, string description, Color color)
        {
            string path = $"{DataRoot}/Traits/{fileName}.asset";
            bool created = !System.IO.File.Exists(path);
            TraitDefinition trait = CreateOrLoad<TraitDefinition>(path);

            if (created)
            {
                trait.id = id;
                trait.displayName = displayName;
                trait.description = description;
                trait.color = color;
                EditorUtility.SetDirty(trait);
            }

            return trait;
        }

        private static RoomDefinition CreateRoom(
            string fileName,
            RoomType type,
            string displayName,
            string shortLabel,
            string description,
            Color color,
            int workSlots,
            int bedCapacity,
            int buildCost,
            bool buildable,
            bool unique)
        {
            string path = $"{DataRoot}/Rooms/{fileName}.asset";
            bool created = !System.IO.File.Exists(path);
            RoomDefinition room = CreateOrLoad<RoomDefinition>(path);

            if (created)
            {
                room.type = type;
                room.displayName = displayName;
                room.shortLabel = shortLabel;
                room.description = description;
                room.placeholderColor = color;
                room.workSlots = workSlots;
                room.bedCapacity = bedCapacity;
                room.buildCost = buildCost;
                room.buildable = buildable;
                room.unique = unique;
                EditorUtility.SetDirty(room);
            }

            if (room.backgroundSprite == null)
            {
                string spriteName = null;
                switch (type)
                {
                    case RoomType.Beds: spriteName = "Room_Bunks.png"; break;
                    case RoomType.Kitchen: spriteName = "Room_Kitchen.png"; break;
                    case RoomType.Workshop: spriteName = "Room_Workshop.png"; break;
                    case RoomType.Recreation: spriteName = "Room_Recreation.png"; break;
                    case RoomType.Storage: spriteName = "Room_Storage.png"; break;
                    case RoomType.Library: spriteName = "Room_Library.png"; break;
                    case RoomType.Gym: spriteName = "Room_Gym.png"; break;
                    case RoomType.Brig: spriteName = "Room_Brig.png"; break;
                    case RoomType.Cartographer: spriteName = "Room_Cartographer.png"; break;
                    case RoomType.Counselor: spriteName = "Room_Counselor.png"; break;
                }
                if (!string.IsNullOrEmpty(spriteName))
                {
                    room.backgroundSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/Rooms/{spriteName}");
                    EditorUtility.SetDirty(room);
                }
            }

            return room;
        }

        private static CrewDefinition CreateCrew(
            string fileName,
            string crewName,
            string surname,
            int strength,
            int intelligence,
            int faith,
            Color color,
            params TraitDefinition[] traits)
        {
            string path = $"{DataRoot}/Crew/{fileName}.asset";
            bool created = !System.IO.File.Exists(path);
            CrewDefinition crew = CreateOrLoad<CrewDefinition>(path);

            if (created)
            {
                crew.crewName = crewName;
                crew.surname = surname;
                crew.strength = strength;
                crew.intelligence = intelligence;
                crew.faith = faith;
                crew.maxHealth = 100;
                crew.startingTrauma = 0;
                crew.placeholderColor = color;
                crew.traits = traits.Where(t => t != null).ToList();
                EditorUtility.SetDirty(crew);
            }

            if (crew.characterSprite == null)
            {
                Sprite characterSprite = LoadCrewCharacterSprite(fileName);
                if (characterSprite != null)
                {
                    crew.characterSprite = characterSprite;
                    EditorUtility.SetDirty(crew);
                }
            }

            return crew;
        }

        private static Sprite LoadCrewCharacterSprite(string fileName)
        {
            string path = $"Assets/Resources/Crew/{fileName}.png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static T CreateOrLoad<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        [MenuItem("Shifting Winds/Sincronizar Rasgos y Eventos PDF", priority = 105)]
        public static void SyncTraitsAndPdfEvents()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[ShiftingWinds] Sal de Play Mode antes de sincronizar rasgos y eventos.");
                return;
            }

            EnsureFolders();

            string[] obsoleteEventFiles =
            {
                "storm", "crate", "signal", "fire", "nightmares", "farm", "stowaway",
                "loot_clinic", "loot_collapse", "loot_dogs", "loot_generator", "loot_survivor",
                "danger_raiders", "danger_sandstorm", "danger_storm", "ship_event_014049"
            };

            foreach (string id in obsoleteEventFiles)
            {
                string obsoletePath = $"{DataRoot}/Events/{id}.asset";
                if (System.IO.File.Exists(obsoletePath))
                    AssetDatabase.DeleteAsset(obsoletePath);
            }

            GameDatabase database = CreateOrLoad<GameDatabase>($"{DataRoot}/GameDatabase.asset");
            database.traits = CreateAllTraits(out _, out _, out _, out _, out _, out _, out _, out _);

            TraitCompatibilityMatrix traitMatrix = CreateOrLoad<TraitCompatibilityMatrix>($"{DataRoot}/TraitCompatibilityMatrix.asset");
            traitMatrix.SetDefaultCompatibilities();
            EditorUtility.SetDirty(traitMatrix);
            database.traitCompatibility = traitMatrix;

            database.events = CreateEventAssets();
            NormalizeArgumentAsset();

            LocalizationDatabase localization = CreateOrLoad<LocalizationDatabase>($"{DataRoot}/Localization.asset");
            RefreshLocalizationForTraitsAndEvents(localization);
            database.localization = localization;

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[ShiftingWinds] Sincronización completada: {database.traits.Count} rasgos y {database.events.Count} eventos activos.");
        }

        private static List<TraitDefinition> CreateAllTraits(
            out TraitDefinition manitas,
            out TraitDefinition gymrat,
            out TraitDefinition optimista,
            out TraitDefinition pesimista,
            out TraitDefinition impulsivo,
            out TraitDefinition naturalista,
            out TraitDefinition introvertido,
            out TraitDefinition extrovertido)
        {
            manitas = CreateTrait("Manitas", TraitId.Manitas, "Manitas", "Repara el casco un 50% más rápido en el Taller.", new Color(0.86f, 0.65f, 0.32f));
            gymrat = CreateTrait("Gymrat", TraitId.Gymrat, "Gymrat", "Trabaja un 20% más rápido en Cocina y Taller.", new Color(0.55f, 0.76f, 0.42f));
            optimista = CreateTrait("Optimista", TraitId.Optimista, "Optimista", "+3 de ánimo cada turno.", new Color(0.95f, 0.80f, 0.35f));
            pesimista = CreateTrait("Pesimista", TraitId.Pesimista, "Pesimista", "-3 de ánimo cada turno.", new Color(0.46f, 0.48f, 0.55f));
            impulsivo = CreateTrait("Impulsivo", TraitId.Impulsivo, "Impulsivo", "Actúa antes de pensar en los eventos.", new Color(0.87f, 0.43f, 0.30f));
            naturalista = CreateTrait("Naturalista", TraitId.Naturalista, "Naturalista", "Lee el entorno natural y aprovecha mejor bosques.", new Color(0.40f, 0.68f, 0.38f));
            introvertido = CreateTrait("Introvertido", TraitId.Introvertido, "Introvertido", "Mantiene la calma en soledad.", new Color(0.48f, 0.55f, 0.70f));
            extrovertido = CreateTrait("Extrovertido", TraitId.Extrovertido, "Extrovertido", "Crea vínculos rápido y destaca en eventos sociales.", new Color(0.82f, 0.56f, 0.72f));

            return new List<TraitDefinition>
            {
                manitas,
                gymrat,
                optimista,
                pesimista,
                impulsivo,
                naturalista,
                introvertido,
                extrovertido,
                CreateTrait("Biologo", TraitId.Biologo, "Biólogo", "Identifica flora, hongos y peligros biológicos con facilidad.", new Color(0.35f, 0.75f, 0.55f)),
                CreateTrait("Nudista", TraitId.Nudista, "Nudista", "Se siente verdaderamente libre sin ataduras ni prejuicios.", new Color(0.92f, 0.70f, 0.55f)),
                CreateTrait("Canibal", TraitId.Canibal, "Caníbal", "Ha cruzado límites oscuros para sobrevivir al fin del mundo.", new Color(0.66f, 0.18f, 0.20f)),
                CreateTrait("Autoritario", TraitId.Autoritario, "Autoritario", "Espera obediencia estricta y respeto ante su autoridad.", new Color(0.55f, 0.28f, 0.25f)),
                CreateTrait("Progresista", TraitId.Progresista, "Progresista", "Valora la cooperación, la apertura y las decisiones compartidas.", new Color(0.30f, 0.68f, 0.85f)),
                CreateTrait("Endogamo", TraitId.Endogamo, "Endógamo", "Se siente cómodo en círculos cerrados y costumbres endogámicas.", new Color(0.62f, 0.50f, 0.38f)),
                CreateTrait("Discapacitado", TraitId.Discapacitado, "Discapacitado", "Afronta limitaciones físicas con temple y despierta empatía.", new Color(0.52f, 0.64f, 0.74f)),
                CreateTrait("Perezoso", TraitId.Perezoso, "Perezoso", "Evita el esfuerzo extra y suele tomar atajos arriesgados.", new Color(0.58f, 0.56f, 0.44f)),
                CreateTrait("Creyente", TraitId.Creyente, "Creyente", "Encuentra propósito y consuelo espiritual entre las ruinas.", new Color(0.92f, 0.82f, 0.45f)),
                CreateTrait("Ateo", TraitId.Ateo, "Ateo", "Se apoya en la realidad material y la utilidad práctica.", new Color(0.45f, 0.52f, 0.58f)),
                CreateTrait("Inmaduro", TraitId.Inmaduro, "Inmaduro", "Se toma las situaciones con ligereza e impulsos infantiles.", new Color(0.88f, 0.55f, 0.75f)),
                CreateTrait("Madurito", TraitId.Madurito, "Madurito", "Juzga cada situación con la experiencia de los años.", new Color(0.56f, 0.44f, 0.62f)),
                CreateTrait("Filosofo", TraitId.Filosofo, "Filósofo", "Inspira a los demás reflexionando sobre la vida en los cielos.", new Color(0.46f, 0.60f, 0.84f)),
                CreateTrait("Cientifico", TraitId.Cientifico, "Científico", "Comprende laboratorios, equipo técnico y material médico.", new Color(0.38f, 0.80f, 0.78f))
            };
        }

        private static void NormalizeArgumentAsset()
        {
            EventDefinition arg = AssetDatabase.LoadAssetAtPath<EventDefinition>($"{DataRoot}/Events/argument.asset");
            if (arg == null)
                return;

            arg.requireInjuredCrew = false;
            arg.minLivingCrew = 2;
            arg.category = EventCategory.Ship;
            arg.navigationState = EventNavigationStateRequirement.Any;
            EditorUtility.SetDirty(arg);
        }

        private static void RefreshLocalizationForTraitsAndEvents(LocalizationDatabase localization)
        {
            if (localization == null)
                return;

            if (localization.entries == null)
                localization.entries = new List<LocalizationEntry>();

            Dictionary<string, LocalizationEntry> byKey = new Dictionary<string, LocalizationEntry>();
            foreach (LocalizationEntry entry in localization.entries)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.key))
                    byKey[entry.key] = entry;
            }

            foreach (LocalizationEntry def in Localization.GetDefaultEntries())
            {
                if (def == null || string.IsNullOrEmpty(def.key))
                    continue;

                if (byKey.TryGetValue(def.key, out LocalizationEntry current))
                {
                    if (def.key.StartsWith("trait.") || def.key.StartsWith("ui.event.") || def.key.StartsWith("event.effect."))
                    {
                        current.english = def.english;
                        current.spanish = def.spanish;
                    }
                }
                else
                {
                    localization.entries.Add(def);
                    byKey[def.key] = def;
                }
            }

            EditorUtility.SetDirty(localization);
        }

        private static List<EventDefinition> CreateEventAssets()
        {
            List<EventDefinition> assets = new List<EventDefinition>();
            List<EventDefinition> defaults = EventLibrary.CreateDefaults();

            foreach (EventDefinition source in defaults)
            {
                if (source == null)
                    continue;

                string path = source.eventId == "relationship_breakup" &&
                              System.IO.File.Exists($"{DataRoot}/Events/event_014133.asset")
                    ? $"{DataRoot}/Events/event_014133.asset"
                    : $"{DataRoot}/Events/{source.eventId}.asset";

                EventDefinition asset = AssetDatabase.LoadAssetAtPath<EventDefinition>(path);
                if (asset == null)
                {
                    AssetDatabase.CreateAsset(source, path);
                    asset = source;
                }
                else
                {
                    if (source.category == EventCategory.Loot)
                    {
                        EditorUtility.CopySerialized(source, asset);
                        EditorUtility.SetDirty(asset);
                    }
                    Object.DestroyImmediate(source);
                }

                assets.Add(asset);
            }

            return assets;
        }

        private static List<BiomeDefinition> CreateBiomeAssets()
        {
            List<BiomeDefinition> assets = new List<BiomeDefinition>();
            List<BiomeDefinition> defaults = MapLibrary.CreateDefaultBiomes();

            foreach (BiomeDefinition source in defaults)
            {
                if (source == null)
                    continue;

                string path = $"{DataRoot}/Biomes/{source.biomeId}.asset";
                bool created = !System.IO.File.Exists(path);
                BiomeDefinition asset = CreateOrLoad<BiomeDefinition>(path);

                if (created)
                {
                    EditorUtility.CopySerialized(source, asset);
                    EditorUtility.SetDirty(asset);
                }

                assets.Add(asset);
                Object.DestroyImmediate(source);
            }

            return assets;
        }

        private static List<WindPatternDefinition> CreateWindPatternAssets(int nodeCount)
        {
            List<WindPatternDefinition> assets = new List<WindPatternDefinition>();
            List<WindPatternDefinition> defaults = MapLibrary.CreateDefaultWindPatterns(nodeCount);

            foreach (WindPatternDefinition source in defaults)
            {
                if (source == null)
                    continue;

                string path = $"{DataRoot}/Winds/{source.patternId}.asset";
                bool created = !System.IO.File.Exists(path);
                WindPatternDefinition asset = CreateOrLoad<WindPatternDefinition>(path);

                if (created)
                {
                    EditorUtility.CopySerialized(source, asset);
                    EditorUtility.SetDirty(asset);
                }

                assets.Add(asset);
                Object.DestroyImmediate(source);
            }

            return assets;
        }

        private static List<MapNodeDefinition> CreateMapNodeAssets(List<BiomeDefinition> biomes)
        {
            List<MapNodeDefinition> assets = new List<MapNodeDefinition>();
            List<MapNodeDefinition> defaults = MapLibrary.CreateDefaultNodes(biomes);

            foreach (MapNodeDefinition source in defaults)
            {
                if (source == null)
                    continue;

                string path = $"{DataRoot}/Map/{source.nodeId}.asset";
                bool created = !System.IO.File.Exists(path);
                MapNodeDefinition asset = CreateOrLoad<MapNodeDefinition>(path);

                if (created)
                {
                    EditorUtility.CopySerialized(source, asset);
                    EditorUtility.SetDirty(asset);
                }

                assets.Add(asset);
                Object.DestroyImmediate(source);
            }

            return assets;
        }

        private static void MergeLocalizationDefaults(LocalizationDatabase localization)
        {
            if (localization == null)
                return;

            if (localization.entries == null)
                localization.entries = new List<LocalizationEntry>();

            // Estas claves son etiquetas de sistema que cambian con la fase;
            // se actualizan aunque el asset ya exista. El resto se conserva.
            HashSet<string> systemKeys = new HashSet<string>
            {
                "ui.phase",
                "ui.help",
                "ui.debug.title",
                "log.hint",
                "ui.room.recreation_status",
                "trait.Impulsivo.desc",
                "trait.Naturalista.desc",
                "trait.Introvertido.desc",
                "trait.Extrovertido.desc"
            };

            Dictionary<string, LocalizationEntry> existing = new Dictionary<string, LocalizationEntry>();
            foreach (LocalizationEntry entry in localization.entries)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.key))
                    existing[entry.key] = entry;
            }

            foreach (LocalizationEntry entry in Localization.GetDefaultEntries())
            {
                if (entry == null || string.IsNullOrEmpty(entry.key))
                    continue;

                if (existing.TryGetValue(entry.key, out LocalizationEntry current))
                {
                    if (!systemKeys.Contains(entry.key))
                        continue;

                    current.english = entry.english;
                    current.spanish = entry.spanish;
                }
                else
                {
                    localization.entries.Add(entry);
                    existing[entry.key] = entry;
                }
            }

            EditorUtility.SetDirty(localization);
        }

        private static void EnsureFolders()
        {
            EnsureFolder(DataRoot);
            EnsureFolder($"{DataRoot}/Traits");
            EnsureFolder($"{DataRoot}/Rooms");
            EnsureFolder($"{DataRoot}/Crew");
            EnsureFolder($"{DataRoot}/Events");
            EnsureFolder($"{DataRoot}/Biomes");
            EnsureFolder($"{DataRoot}/Winds");
            EnsureFolder($"{DataRoot}/Map");
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }

    /// <summary>
    /// Alias legacy para compatibilidad con scripts o invocaciones existentes.
    /// </summary>
    [System.Obsolete("Utiliza PrototypeSetup en su lugar.")]
    public static class Phase1Setup
    {
        public static void SetupPhase1() => PrototypeSetup.SetupPrototype();
    }
}
