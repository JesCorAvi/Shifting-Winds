using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Punto único de carga de datos del prototipo. Las listas y sprites son
    /// referencias de editor, por lo que se pueden sustituir por arte final.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Game Database", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public GameConfig config;

        [Header("Salas")]
        [Tooltip("Orden inicial de los huecos: 0 = Timón, 1 = Camarotes, 2 = Cocina, 3 = Taller.")]
        public List<RoomDefinition> startingRooms = new List<RoomDefinition>();
        [Tooltip("Salas disponibles en el menú de construcción.")]
        public List<RoomDefinition> buildableRooms = new List<RoomDefinition>();

        [Header("Personas")]
        public List<CrewDefinition> crew = new List<CrewDefinition>();
        public List<TraitDefinition> traits = new List<TraitDefinition>();
        [Header("Afinidad y Compatibilidad de Rasgos")]
        public TraitCompatibilityMatrix traitCompatibility;
        [Header("Personalización Modular de Personajes ")]
        public CharacterCustomizationLibrary characterLibrary;

        [Header("Eventos (Fase 2)")]
        public List<EventDefinition> events = new List<EventDefinition>();

        [Header("Biomas (Artistas y Diseñadores)")]
        public List<BiomeDefinition> biomes = new List<BiomeDefinition>();

        [Header("Mapa de Nodos")]
        public List<MapNodeDefinition> mapNodes = new List<MapNodeDefinition>();

        [Header("Patrones de Viento (Frente Climático)")]
        public List<WindPatternDefinition> windPatterns = new List<WindPatternDefinition>();

        [Header("Disposición física del interior (editable)")]
        public ShipLayout shipLayout;

        [Header("Localización (inglés por defecto)")]
        public LocalizationDatabase localization;

        [Header("Arte de fondo y casco (sustituible)")]
        public Sprite shipHullSprite;
        [Header("Velas del Barco")]
        [Tooltip("Vela 1 (Proa / Delantera)")]
        public Sprite shipSail1Sprite;
        [Tooltip("Vela 2 (Central / Mayor)")]
        public Sprite shipSail2Sprite;
        [Tooltip("Vela 3 (Popa / Trasera)")]
        public Sprite shipSail3Sprite;
        [Tooltip("Cubierta exterior del casco que cubre las salas al alejarse del todo (vista de navegación exterior).")]
        public Sprite shipExteriorCoverSprite;
        [Tooltip("Sprite del casco exterior cerrado visto en ligera perspectiva con la cubierta superior ovalada visible (según boceto).")]
        public Sprite shipPerspectiveHullSprite;
        [Tooltip("Sprite de los soportes/mástiles en perspectiva que conectan la cubierta superior ovalada con el globo superior.")]
        public Sprite shipPerspectiveMastsSprite;
        [Tooltip("Capa de terreno vista desde gran altitud en vuelo exterior (scrolling horizontal continuo).")]
        public Sprite flightGroundAerialSprite;
        [Tooltip("Sombra difusa del dirigible proyectada sobre el suelo.")]
        public Sprite shipGroundShadowSprite;
        [Tooltip("Sprite del globo superior del dirigible (permite ajuste de perspectiva independiente).")]
        public Sprite shipBalloonSprite;
        [Tooltip("Sprite del corte interior del casco.")]
        public Sprite shipInteriorHullSprite;
        [Tooltip("Sprite del barco posado en tierra (tren de aterrizaje, anclas desplegadas).")]
        public Sprite shipLandedSprite;
        [Tooltip("Sprite del fondo lejano (fondo_fondo) para la atmósfera general.")]
        public Sprite skySprite;
        [Tooltip("Sprite del fondo intermedio/frente (fondo_frente) para el efecto parallax.")]
        public Sprite skyForeSprite;

        [Header("Atmósfera y Mundo (Cielo, Terrenos y Nubes Vivas)")]
        [Tooltip("Capa de cielo superior/lejana (fondo_cielo_dia_2083x1000_v02).")]
        public Sprite skyDaySprite;
        [Tooltip("Capa de terreno profundo / horizonte lejano.")]
        public Sprite terrainDeepSprite;
        [Tooltip("Capa de terreno frontal / relieve cercano con parallax a destiempo.")]
        public Sprite terrainForeSprite;
        [Tooltip("Sprite opcional del Sol (si es nulo, se genera procedimentalmente con halo en runtime).")]
        public Sprite sunSprite;
        [Tooltip("Sprite opcional de la Luna (si es nulo, se genera procedimentalmente como creciente plateada en runtime).")]
        public Sprite moonSprite;
        [Tooltip("Sprite opcional de fondo estrellado (si es nulo, se genera procedimentalmente en runtime).")]
        public Sprite starfieldSprite;

        [Header("Capas de Entorno y Paisaje (Assets/Sprites/World/Entorno)")]
        [Tooltip("Franja de océano en el horizonte lejano (oceano_v01).")]
        public Sprite oceanSprite;
        [Tooltip("Montaña 1 - derecha (montaña_v01).")]
        public Sprite mountain1Sprite;
        [Tooltip("Montaña 2 - centro (montaña_v02).")]
        public Sprite mountain2Sprite;
        [Tooltip("Montaña 3 - izquierda (montaña_v03).")]
        public Sprite mountain3Sprite;
        [Tooltip("Capa de neblina suave en la base de las montañas (neblina_v01).")]
        public Sprite mistSprite;
        [Tooltip("Capa frontal de tierra con hierba y arbustos (fondo_tierra_lateral_hierba_v02).")]
        public Sprite groundPrairieSprite;
        [Tooltip("Capa intermedia de hierba detrás de las montañas (fondo_tierra_lateral_hierba_v03).")]
        public Sprite groundMidPrairieSprite;
        [Tooltip("Sprite para la sombra proyectada de las nubes en el suelo.")]
        public Sprite cloudGroundShadowSprite;

        [Header("Fauna Voladora y Pesca de Cubierta (Sustituible)")]
        [Tooltip("Sprite principal provisional o final de la bestia voladora que el cocinero pesca.")]
        public Sprite defaultFlyingBeastSprite;
        [Tooltip("Lista de variantes de bestias voladoras y aves celestes sustituibles en el gestor de assets.")]
        public List<Sprite> flyingBeastSprites = new List<Sprite>();
        [Tooltip("Sprite de la caña de pescar del cocinero.")]
        public Sprite fishingRodSprite;
        [Tooltip("Sprite opcional para el cebo, anzuelo o flotador de pesca.")]
        public Sprite fishingBaitSprite;

        [Header("Sistema de Nubes Vivas y Tasas de Spawneo")]
        [Tooltip("Número máximo de nubes en la atmósfera general.")]
        public int maxActiveClouds = 14;
        [Tooltip("Número de nubes bajas en profundidad durante Exterior Flight Mode.")]
        public int maxActiveLowClouds = 6;
        [Tooltip("Categorías de nubes configuradas (Grandes, Medianas, Pequeñas, Débiles) con sus sprites y parámetros de spawn.")]
        public List<CloudCategory> cloudCategories = new List<CloudCategory>();

        public Sprite SkyDay => skyDaySprite;
        public Sprite Ocean => oceanSprite;
        public Sprite Mountain1 => mountain1Sprite;
        public Sprite Mountain2 => mountain2Sprite;
        public Sprite Mountain3 => mountain3Sprite;
        public Sprite Mist => mistSprite;
        public Sprite FishingBait => fishingBaitSprite;
        public Sprite GroundPrairie => (groundPrairieSprite != null) ? groundPrairieSprite : terrainForeSprite;
        public Sprite GroundMidPrairie => groundMidPrairieSprite;
        public Sprite CloudGroundShadow => (cloudGroundShadowSprite != null) ? cloudGroundShadowSprite : shipGroundShadowSprite;
        public Sprite TerrainDeep => (terrainDeepSprite != null) ? terrainDeepSprite : skySprite;
        public Sprite TerrainFore => (groundPrairieSprite != null) ? groundPrairieSprite : ((terrainForeSprite != null) ? terrainForeSprite : skyForeSprite);
        public Sprite Sun => sunSprite;
        public Sprite Moon => moonSprite;
        public Sprite Starfield => starfieldSprite;
        public Sprite ShipSail1 => shipSail1Sprite;
        public Sprite ShipSail2 => shipSail2Sprite;
        public Sprite ShipSail3 => shipSail3Sprite;

        public CloudCategory GetRandomCloudCategory(bool lowLayerOnly = false)
        {
            if (cloudCategories == null || cloudCategories.Count == 0) return null;

            List<CloudCategory> candidates = new List<CloudCategory>();
            float totalWeight = 0f;

            for (int i = 0; i < cloudCategories.Count; i++)
            {
                var cat = cloudCategories[i];
                if (cat == null || cat.sprites == null || cat.sprites.Count == 0) continue;
                if (lowLayerOnly && !cat.allowInLowLayer) continue;

                candidates.Add(cat);
                totalWeight += Mathf.Max(0.01f, cat.spawnWeight);
            }

            if (candidates.Count == 0) return null;

            float r = UnityEngine.Random.Range(0f, totalWeight);
            float accum = 0f;
            for (int i = 0; i < candidates.Count; i++)
            {
                accum += Mathf.Max(0.01f, candidates[i].spawnWeight);
                if (r <= accum)
                    return candidates[i];
            }
            return candidates[candidates.Count - 1];
        }

        public Sprite GetRandomCloudSprite(out CloudCategory outCategory, bool lowLayerOnly = false)
        {
            outCategory = GetRandomCloudCategory(lowLayerOnly);
            if (outCategory == null || outCategory.sprites == null || outCategory.sprites.Count == 0)
                return null;

            int idx = UnityEngine.Random.Range(0, outCategory.sprites.Count);
            return outCategory.sprites[idx];
        }

        public Sprite GetRandomFlyingBeastSprite()
        {
            if (flyingBeastSprites != null && flyingBeastSprites.Count > 0)
            {
                List<Sprite> valid = new List<Sprite>();
                for (int i = 0; i < flyingBeastSprites.Count; i++)
                {
                    if (flyingBeastSprites[i] != null) valid.Add(flyingBeastSprites[i]);
                }
                if (valid.Count > 0)
                {
                    return valid[UnityEngine.Random.Range(0, valid.Count)];
                }
            }
            return defaultFlyingBeastSprite;
        }

        [Header("Efectos de Anuncio Épico de Viento")]
        public Sprite windShiftBannerSprite;
        public AudioClip windShiftAudio;

        [Header("Iconos y Overlays de Estado y Averías (Sustituibles)")]
        [Tooltip("Overlay o icono visual para sala averiada.")]
        public Sprite brokenRoomOverlaySprite;
        [Tooltip("Indicador visual de sala siendo reparada.")]
        public Sprite repairingRoomIconSprite;

        [Header("Iconos de Estado de Tripulante (Sustituibles)")]
        [Tooltip("Icono de Fe baja o crítica (Rebeldía).")]
        public Sprite faithLowIconSprite;
        [Tooltip("Icono de Trauma alto o severo (Bloqueo en cama).")]
        public Sprite traumaHighIconSprite;
        [Tooltip("Icono de tripulante encarcelado en la Cárcel.")]
        public Sprite imprisonedIconSprite;
        [Tooltip("Icono de tripulante en sesión de Orientación.")]
        public Sprite counselingIconSprite;
        [Tooltip("Icono de tripulante en duelo por pérdida de un allegado.")]
        public Sprite mourningIconSprite;
        [Tooltip("Icono indicador de caída de Fe por hambre.")]
        public Sprite faithDropHungerIconSprite;
        [Tooltip("Icono indicador de caída de Fe por barco dañado.")]
        public Sprite faithDropShipDamageIconSprite;

        [Header("Iconos de Relaciones y Navegación (Sustituibles)")]
        [Tooltip("Icono de pelea activa entre rivales.")]
        public Sprite rivalFightIconSprite;
        [Tooltip("Icono de sinergia positiva entre amigos.")]
        public Sprite friendSynergyIconSprite;
        [Tooltip("Flecha o indicador de predicción meteorológica del Cartógrafo.")]
        public Sprite windPredictionArrowSprite;

        [Header("Splash Arts de Expedición (Assets/Sprites/Eventos)")]
        [Tooltip("Mapeo por bioma de los splash arts usados durante la cinemática de expedición.")]
        public List<ExpeditionSplashEntry> expeditionSplashEntries = new List<ExpeditionSplashEntry>();
        [Tooltip("Splash art dedicado para el evento/bioma del Búnker.")]
        public Sprite bunkerSplashSprite;

        public Sprite BrokenRoomOverlay => brokenRoomOverlaySprite != null ? brokenRoomOverlaySprite : GameIconGenerator.BrokenRoomOverlay;
        public Sprite RepairingRoomIcon => repairingRoomIconSprite != null ? repairingRoomIconSprite : GameIconGenerator.RepairingRoom;
        public Sprite FaithLowIcon => faithLowIconSprite != null ? faithLowIconSprite : GameIconGenerator.FaithLow;
        public Sprite TraumaHighIcon => traumaHighIconSprite != null ? traumaHighIconSprite : GameIconGenerator.TraumaHigh;
        public Sprite ImprisonedIcon => imprisonedIconSprite != null ? imprisonedIconSprite : GameIconGenerator.Imprisoned;
        public Sprite CounselingIcon => counselingIconSprite != null ? counselingIconSprite : GameIconGenerator.Counseling;
        public Sprite MourningIcon => mourningIconSprite != null ? mourningIconSprite : GameIconGenerator.Mourning;
        public Sprite FaithDropHungerIcon => faithDropHungerIconSprite != null ? faithDropHungerIconSprite : GameIconGenerator.FaithDropHunger;
        public Sprite FaithDropShipDamageIcon => faithDropShipDamageIconSprite != null ? faithDropShipDamageIconSprite : GameIconGenerator.FaithDropShipDamage;
        public Sprite RivalFightIcon => rivalFightIconSprite != null ? rivalFightIconSprite : GameIconGenerator.RivalFight;
        public Sprite FriendSynergyIcon => friendSynergyIconSprite != null ? friendSynergyIconSprite : GameIconGenerator.FriendSynergy;
        public Sprite WindPredictionArrow => windPredictionArrowSprite != null ? windPredictionArrowSprite : GameIconGenerator.WindPredictionArrow;

        public RoomDefinition GetStartingRoomAt(int startingIndex)
        {
            if (startingRooms == null || startingIndex < 0 || startingIndex >= startingRooms.Count)
                return null;

            return startingRooms[startingIndex];
        }

        public CrewDefinition GetCrewDefinition(int index)
        {
            if (crew == null || index < 0 || index >= crew.Count)
                return null;

            return crew[index];
        }

        public BiomeDefinition GetBiome(string id)
        {
            if (biomes == null) return null;
            for (int i = 0; i < biomes.Count; i++)
            {
                if (biomes[i] != null && biomes[i].biomeId == id)
                    return biomes[i];
            }
            return null;
        }

        public WindPatternDefinition GetWindPattern(int index)
        {
            if (windPatterns == null || windPatterns.Count == 0) return null;
            int safeIndex = ((index % windPatterns.Count) + windPatterns.Count) % windPatterns.Count;
            return windPatterns[safeIndex];
        }

        /// <summary>
        /// Resuelve el splash art cinematográfico de una expedición priorizando:
        /// evento específico (ej. Búnker), artwork único del nodo, lista del bioma y mapa global.
        /// </summary>
        public Sprite ResolveExpeditionSplash(EventDefinition evt, MapNodeDefinition node)
        {
            if (evt != null && evt.splashArtOverride != null)
                return evt.splashArtOverride;

            bool isBunkerEvent = evt != null && !string.IsNullOrEmpty(evt.eventId) && evt.eventId.Contains("bunker");
            if (isBunkerEvent)
            {
                if (bunkerSplashSprite != null)
                    return bunkerSplashSprite;
                Sprite bunkerMapped = PickSplashForBiome(BiomeCategory.Bunker);
                if (bunkerMapped != null)
                    return bunkerMapped;
            }

            if (node != null && node.uniqueArtworkOverride != null)
                return node.uniqueArtworkOverride;

            if (node != null && node.biome != null && node.biome.expeditionSplashSprites != null)
            {
                Sprite biomeSplash = PickRandomValidSprite(node.biome.expeditionSplashSprites);
                if (biomeSplash != null)
                    return biomeSplash;
            }

            BiomeCategory targetBiome = node != null && node.biome != null
                ? node.biome.category
                : (evt != null && evt.requireSpecificBiome ? evt.requiredBiome : BiomeCategory.Forest);

            Sprite mapped = PickSplashForBiome(targetBiome);
            if (mapped != null)
                return mapped;

#if UNITY_EDITOR
            return LoadEditorFallbackSplash(isBunkerEvent ? BiomeCategory.Bunker : targetBiome);
#else
            return bunkerSplashSprite;
#endif
        }

        private Sprite PickSplashForBiome(BiomeCategory biome)
        {
            if (expeditionSplashEntries == null)
                return null;

            for (int i = 0; i < expeditionSplashEntries.Count; i++)
            {
                ExpeditionSplashEntry entry = expeditionSplashEntries[i];
                if (entry != null && entry.biome == biome)
                {
                    Sprite picked = PickRandomValidSprite(entry.sprites);
                    if (picked != null)
                        return picked;
                }
            }

            return null;
        }

        private static Sprite PickRandomValidSprite(List<Sprite> list)
        {
            if (list == null || list.Count == 0)
                return null;

            int validCount = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                    validCount++;
            }

            if (validCount == 0)
                return null;

            int target = Random.Range(0, validCount);
            int current = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null)
                    continue;
                if (current == target)
                    return list[i];
                current++;
            }

            return null;
        }

#if UNITY_EDITOR
        private static Sprite LoadEditorFallbackSplash(BiomeCategory biome)
        {
            string[] paths;
            switch (biome)
            {
                case BiomeCategory.Forest:
                    paths = new[] { "Assets/Sprites/Eventos/evento_bosque_v01.png", "Assets/Sprites/Eventos/evento_bosque_v02.png" };
                    break;
                case BiomeCategory.DenseForest:
                    paths = new[] { "Assets/Sprites/Eventos/evento_bosque_denso_v01.png", "Assets/Sprites/Eventos/evento_bosque_v02.png" };
                    break;
                case BiomeCategory.RuinedCity:
                    paths = new[] { "Assets/Sprites/Eventos/evento_ciudad_v01.png" };
                    break;
                case BiomeCategory.SmallTown:
                    paths = new[] { "Assets/Sprites/Eventos/evento_pueblo_v01.png", "Assets/Sprites/Eventos/evento_ciudad_v01.png" };
                    break;
                case BiomeCategory.NomadSettlement:
                    paths = new[] { "Assets/Sprites/Eventos/evento_asentamiento_nomada_v01.png" };
                    break;
                case BiomeCategory.Desert:
                    paths = new[] { "Assets/Sprites/Eventos/evento_desierto_v01.png" };
                    break;
                case BiomeCategory.Ocean:
                    paths = new[] { "Assets/Sprites/Eventos/evento_oceano_v01.png", "Assets/Sprites/Eventos/evento_oceano_v02.png" };
                    break;
                case BiomeCategory.Farm:
                    paths = new[] { "Assets/Sprites/Eventos/evento_granja_v01.png" };
                    break;
                case BiomeCategory.ThemePark:
                    paths = new[] { "Assets/Sprites/Eventos/evento_parquedeatracciones_v01.png" };
                    break;
                case BiomeCategory.AbandonedChurch:
                    paths = new[] { "Assets/Sprites/Eventos/evento_iglesia_v01.png" };
                    break;
                case BiomeCategory.Bunker:
                case BiomeCategory.CentralHub:
                    paths = new[] { "Assets/Sprites/Eventos/evento_bunker_v01.png" };
                    break;
                default:
                    paths = new[] { "Assets/Sprites/Eventos/evento_bosque_v01.png" };
                    break;
            }

            string path = paths[Random.Range(0, paths.Length)];
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
#endif
    }

    [System.Serializable]
    public class ExpeditionSplashEntry
    {
        public BiomeCategory biome;
        public List<Sprite> sprites = new List<Sprite>();
    }

    [System.Serializable]
    public class CloudCategory
    {
        public string categoryId = "mediana";
        public string displayName = "Nubes Medianas";
        public List<Sprite> sprites = new List<Sprite>();

        [Range(0.01f, 1f)]
        public float spawnWeight = 0.25f; // Probabilidad relativa de spawneo

        public float minSpeed = 35f;
        public float maxSpeed = 65f;
        public float minScale = 0.85f;
        public float maxScale = 1.20f;
        public float minAltitude = 80f;
        public float maxAltitude = 600f;
        public float minOpacity = 0.65f;
        public float maxOpacity = 0.90f;
        public float parallaxMult = 0.25f;
        public bool isForeground = false;
        public bool allowInLowLayer = false;
    }
}
