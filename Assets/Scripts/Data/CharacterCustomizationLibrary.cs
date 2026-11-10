using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    [Serializable]
    public class CustomizationPartOption
    {
        public string id = "default";
        public string displayNameKey = "custom.part.default";
        [Tooltip("Arte real para el retrato (cabeza/busto). Si está vacío, se genera arte procedural.")]
        public Sprite portraitSprite;
        [Tooltip("Arte real para el personaje en la nave (cuerpo entero). Si está vacío, se genera arte procedural.")]
        public Sprite fullBodySprite;
        [Tooltip("Icono miniatura para el selector de la UI.")]
        public Sprite icon;
        public int proceduralVariant = 0;
        [Tooltip("Si está activo, multiplica el sprite por el color de piel/atuendo/pelo. Si está inactivo (recomendado para arte final), preserva los colores exactos del artista.")]
        public bool tintWithColor = false;

        public CustomizationPartOption() { }

        public CustomizationPartOption(string id, string displayNameKey, int variant = 0)
        {
            this.id = id;
            this.displayNameKey = displayNameKey;
            this.proceduralVariant = variant;
        }
    }

    /// <summary>
    /// Catálogo central de partes de personajes para el editor modular.
    /// Diseñado para que los artistas puedan sustituir cualquier parte procedural por arte 2D real
    /// directamente arrastrando sprites desde el Inspector de Unity.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Character Customization Library", fileName = "CharacterCustomizationLibrary")]
    public class CharacterCustomizationLibrary : ScriptableObject
    {
        [Header("Tipos de Cuerpo")]
        public List<CustomizationPartOption> bodyTypes = new List<CustomizationPartOption>();

        [Header("Peinados")]
        public List<CustomizationPartOption> hairStyles = new List<CustomizationPartOption>();

        [Header("Vello Facial / Barbas")]
        public List<CustomizationPartOption> facialHairs = new List<CustomizationPartOption>();

        [Header("Detalles Faciales (Cicatrices, Parches, Gafas)")]
        public List<CustomizationPartOption> faceDetails = new List<CustomizationPartOption>();

        [Header("Atuendos / Ropas")]
        public List<CustomizationPartOption> outfits = new List<CustomizationPartOption>();

        [Header("Paletas de Color")]
        public Color[] skinTones = CrewAppearance.DefaultSkinTones;
        public Color[] hairColors = CrewAppearance.DefaultHairColors;
        public Color[] clothingColors = new Color[]
        {
            new Color(0.24f, 0.38f, 0.48f, 1f), // Azul navegación
            new Color(0.55f, 0.28f, 0.22f, 1f), // Rojo óxido
            new Color(0.35f, 0.45f, 0.30f, 1f), // Verde oliva militar
            new Color(0.70f, 0.55f, 0.35f, 1f), // Cuero / Arena
            new Color(0.30f, 0.30f, 0.32f, 1f), // Ceniza oscuro
            new Color(0.58f, 0.48f, 0.62f, 1f), // Púrpura desgastado
            new Color(0.78f, 0.68f, 0.52f, 1f), // Lona clara
            new Color(0.20f, 0.20f, 0.22f, 1f)  // Carbón
        };

        [Header("Generador de Nombres")]
        public string[] randomFirstNames = new string[]
        {
            "Elena", "Marco", "Sara", "Mateo", "Iris", "Nico", "Valeria", "Gael",
            "Clara", "Hugo", "Alba", "Darío", "Maya", "Lucas", "Cora", "Bruno",
            "Juno", "Silas", "Rowan", "Kael", "Vesper", "Orion", "Tessa", "Fenn"
        };

        public string[] randomSurnames = new string[]
        {
            "Navarro", "Vega", "Ríos", "Soto", "Ferrer", "Mendoza", "Solís", "Garrido",
            "Viento", "Cumbres", "Halcón", "Niebla", "Marea", "Herrero", "Velas", "Brújula",
            "Gale", "Storm", "Drift", "Rust", "Keel", "Skye", "Frost", "Ash"
        };

        public string GetRandomFullName()
        {
            string f = randomFirstNames != null && randomFirstNames.Length > 0
                ? randomFirstNames[UnityEngine.Random.Range(0, randomFirstNames.Length)]
                : "Tripulante";
            string s = randomSurnames != null && randomSurnames.Length > 0
                ? randomSurnames[UnityEngine.Random.Range(0, randomSurnames.Length)]
                : "del Viento";
            return $"{f} {s}";
        }

        public (string firstName, string surname) GenerateRandomName()
        {
            string f = randomFirstNames != null && randomFirstNames.Length > 0
                ? randomFirstNames[UnityEngine.Random.Range(0, randomFirstNames.Length)]
                : "Tripulante";
            string s = randomSurnames != null && randomSurnames.Length > 0
                ? randomSurnames[UnityEngine.Random.Range(0, randomSurnames.Length)]
                : "del Viento";
            return (f, s);
        }

        /// <summary>
        /// Crea una instancia con todas las opciones por defecto configuradas.
        /// </summary>
        public static CharacterCustomizationLibrary CreateDefault()
        {
            CharacterCustomizationLibrary lib = ScriptableObject.CreateInstance<CharacterCustomizationLibrary>();

            // Tipos de cuerpo
            lib.bodyTypes = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("standard", "custom.body.standard", 0),
                new CustomizationPartOption("slender", "custom.body.slender", 1),
                new CustomizationPartOption("muscular", "custom.body.muscular", 2),
                new CustomizationPartOption("heavy", "custom.body.heavy", 3)
            };

            // Peinados (10 opciones variadas)
            lib.hairStyles = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("bald", "custom.hair.bald", 0),
                new CustomizationPartOption("short_01", "custom.hair.short", 1),
                new CustomizationPartOption("messy", "custom.hair.messy", 2),
                new CustomizationPartOption("ponytail", "custom.hair.ponytail", 3),
                new CustomizationPartOption("shaved_sides", "custom.hair.shaved", 4),
                new CustomizationPartOption("braids", "custom.hair.braids", 5),
                new CustomizationPartOption("long_wild", "custom.hair.long", 6),
                new CustomizationPartOption("mohawk", "custom.hair.mohawk", 7),
                new CustomizationPartOption("topknot", "custom.hair.topknot", 8),
                new CustomizationPartOption("dreadlocks", "custom.hair.dreads", 9)
            };

            // Barbas / Vello Facial
            lib.facialHairs = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("none", "custom.facial.none", 0),
                new CustomizationPartOption("stubble", "custom.facial.stubble", 1),
                new CustomizationPartOption("full_beard", "custom.facial.full_beard", 2),
                new CustomizationPartOption("goatee", "custom.facial.goatee", 3),
                new CustomizationPartOption("mustache", "custom.facial.mustache", 4),
                new CustomizationPartOption("braided_beard", "custom.facial.braided", 5)
            };

            // Detalles Faciales (temática post-apocalíptica)
            lib.faceDetails = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("none", "custom.detail.none", 0),
                new CustomizationPartOption("eyepatch", "custom.detail.eyepatch", 1),
                new CustomizationPartOption("eye_scar", "custom.detail.eye_scar", 2),
                new CustomizationPartOption("cross_scar", "custom.detail.cross_scar", 3),
                new CustomizationPartOption("pilot_goggles", "custom.detail.goggles", 4),
                new CustomizationPartOption("war_paint", "custom.detail.war_paint", 5),
                new CustomizationPartOption("dust_mask", "custom.detail.dust_mask", 6)
            };

            // Atuendos
            lib.outfits = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("pilot_tunic", "custom.outfit.pilot", 0),
                new CustomizationPartOption("mechanic_overalls", "custom.outfit.mechanic", 1),
                new CustomizationPartOption("nomad_robes", "custom.outfit.nomad", 2),
                new CustomizationPartOption("sailor_coat", "custom.outfit.sailor", 3),
                new CustomizationPartOption("scrap_armor", "custom.outfit.scrap", 4),
                new CustomizationPartOption("wanderer_vest", "custom.outfit.wanderer", 5)
            };

            return lib;
        }
    }
}
