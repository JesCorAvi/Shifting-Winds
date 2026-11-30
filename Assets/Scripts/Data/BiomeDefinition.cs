using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public enum BiomeCategory
    {
        Forest,
        DenseForest,
        RuinedCity,
        SmallTown,
        NomadSettlement,
        Desert,
        Ocean,
        Farm,
        ThemePark,
        AbandonedChurch,
        CentralHub,
        Bunker
    }

    /// <summary>
    /// Definición de Bioma / Tipo de punto del mapa.
    /// Diseñado para que los artistas arrastren sus sprites finales y los diseñadores
    /// ajusten botín, duración de expedición y riesgos desde el Inspector.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Biome Definition", fileName = "Biome_New")]
    public class BiomeDefinition : ScriptableObject
    {
        [Header("Identidad")]
        public string biomeId = "forest";
        public string displayName = "Bosque";
        public BiomeCategory category = BiomeCategory.Forest;
        [TextArea(2, 4)] public string description;

        [Header("Arte Sustituible (Artistas)")]
        [Tooltip("Cielo o atmósfera cuando la nave está aterrizada en este bioma.")]
        public Sprite backgroundSky;
        [Tooltip("Silueta o paisaje de suelo/horizonte donde se posa la nave.")]
        public Sprite groundLandscape;
        [Tooltip("Icono o pin que representa este bioma en el mapa de navegación.")]
        public Sprite mapPinIcon;
        [Tooltip("Splash arts cinematográficos de expedición para este bioma (Assets/Sprites/Eventos/).")]
        public List<Sprite> expeditionSplashSprites = new List<Sprite>();
        [Tooltip("Color de tinte o atmósfera (placeholder mientras no haya arte final).")]
        public Color ambientColor = new Color(0.25f, 0.45f, 0.30f, 1f);
        [Tooltip("Color del suelo u horizonte en este bioma.")]
        public Color groundColor = new Color(0.18f, 0.30f, 0.18f, 1f);

        [Header("Botín Base (Diseñadores)")]
        [Min(0)] public int defaultFood = 6;
        [Min(0)] public int defaultMaterials = 6;
        [Min(0)] public int defaultLootCharges = 1;
        [Min(0)] public int replenishTurns = 0;

        [Header("Expediciones y Peligro")]
        [Tooltip("Turnos que tardan los tripulantes en volver de una expedición de saqueo.")]
        [Range(1, 4)] public int defaultExpeditionTurns = 1;
        [Tooltip("Probabilidad de peligro en tierra tras saquear (0 a 1).")]
        [Range(0f, 1f)] public float dangerChance = 0.5f;

        [Header("Rasgos Favorecidos en Eventos")]
        public TraitId favoredTrait = TraitId.Naturalista;
    }
}
