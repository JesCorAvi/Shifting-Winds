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
        public Sprite skySprite;

        [Header("Efectos de Anuncio Épico de Viento")]
        public Sprite windShiftBannerSprite;
        public AudioClip windShiftAudio;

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
    }
}
