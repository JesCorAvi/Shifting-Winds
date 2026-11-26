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
        [Header("Tipos de Cuerpo / Base")]
        public List<CustomizationPartOption> bodyTypes = new List<CustomizationPartOption>();

        [Header("Ojos")]
        public List<CustomizationPartOption> eyes = new List<CustomizationPartOption>();

        [Header("Cejas")]
        public List<CustomizationPartOption> eyebrows = new List<CustomizationPartOption>();

        [Header("Peinados")]
        public List<CustomizationPartOption> hairStyles = new List<CustomizationPartOption>();

        [Header("Ropa Superior (Arriba)")]
        public List<CustomizationPartOption> topOutfits = new List<CustomizationPartOption>();

        [Header("Ropa Inferior (Abajo)")]
        public List<CustomizationPartOption> bottomOutfits = new List<CustomizationPartOption>();

        [Header("Vello Facial / Barbas (Legacy)")]
        public List<CustomizationPartOption> facialHairs = new List<CustomizationPartOption>();

        [Header("Detalles Faciales (Legacy)")]
        public List<CustomizationPartOption> faceDetails = new List<CustomizationPartOption>();

        [Header("Atuendos / Ropas (Legacy)")]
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

            lib.bodyTypes = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("standard", "custom.body.standard", 0) { tintWithColor = true }
            };

            lib.eyes = new List<CustomizationPartOption>();
            for (int i = 1; i <= 7; i++)
            {
                lib.eyes.Add(new CustomizationPartOption($"ojos_{i:00}", $"custom.eyes.{i:00}", i - 1) { tintWithColor = false });
            }

            lib.eyebrows = new List<CustomizationPartOption>();
            for (int i = 1; i <= 7; i++)
            {
                lib.eyebrows.Add(new CustomizationPartOption($"cejas_{i:00}", $"custom.eyebrows.{i:00}", i - 1) { tintWithColor = false });
            }

            lib.hairStyles = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("bald", "custom.hair.bald", 0) { tintWithColor = true }
            };
            for (int i = 1; i <= 9; i++)
            {
                lib.hairStyles.Add(new CustomizationPartOption($"pelo_{i:00}", $"custom.hair.{i:00}", i) { tintWithColor = true });
            }

            lib.topOutfits = new List<CustomizationPartOption>();
            for (int i = 1; i <= 4; i++)
            {
                lib.topOutfits.Add(new CustomizationPartOption($"ropaarriba_{i:00}", $"custom.top.{i:00}", i - 1) { tintWithColor = true });
            }

            lib.bottomOutfits = new List<CustomizationPartOption>();
            for (int i = 1; i <= 4; i++)
            {
                lib.bottomOutfits.Add(new CustomizationPartOption($"ropaabajo_{i:00}", $"custom.bottom.{i:00}", i - 1) { tintWithColor = true });
            }

            // Legacy lists preserved for save compatibility
            lib.facialHairs = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("none", "custom.facial.none", 0)
            };

            lib.faceDetails = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("none", "custom.detail.none", 0)
            };

            lib.outfits = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("pilot_tunic", "custom.outfit.pilot", 0),
                new CustomizationPartOption("mechanic_overalls", "custom.outfit.mechanic", 1),
                new CustomizationPartOption("nomad_robes", "custom.outfit.nomad", 2),
                new CustomizationPartOption("sailor_coat", "custom.outfit.sailor", 3)
            };

            return lib;
        }
    }
}
