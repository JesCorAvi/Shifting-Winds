using System;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Configuración visual modular de un personaje.
    /// Define las capas de apariencia (cuerpo base, piel, ojos, cejas, pelo, ropa superior,
    /// ropa inferior y sus colores personalizados) preservando compatibilidad con guardados previos.
    /// </summary>
    [Serializable]
    public class CrewAppearance
    {
        public string bodyTypeId = "standard";
        public int bodyTypeIndex = 0;
        public int skinToneIndex = 0;
        public Color skinColor = new Color(0.86f, 0.72f, 0.58f, 1f);

        public int hairStyleIndex = 1;
        public string hairStyleId = "pelo_01";
        public Color hairColor = new Color(0.22f, 0.16f, 0.12f, 1f);

        public int eyebrowsIndex = 0;
        public string eyebrowsId = "cejas_01";

        public int eyesIndex = 0;
        public string eyesId = "ojos_01";

        public int topIndex = 0;
        public string topId = "ropaarriba_01";

        public int bottomIndex = 0;
        public string bottomId = "ropaabajo_01";

        public int facialHairIndex = 0;
        public string facialHairId = "none";

        public int faceDetailIndex = 0;
        public string faceDetailId = "none";

        public int outfitIndex = 0;
        public string outfitId = "pilot_tunic";
        public Color outfitPrimaryColor = new Color(0.24f, 0.38f, 0.48f, 1f);
        public Color outfitSecondaryColor = new Color(0.32f, 0.38f, 0.48f, 1f);

        [Range(0.85f, 1.15f)]
        public float bodyScale = 1.0f;

        public CrewAppearance Clone()
        {
            return new CrewAppearance
            {
                bodyTypeId = this.bodyTypeId,
                bodyTypeIndex = this.bodyTypeIndex,
                skinToneIndex = this.skinToneIndex,
                skinColor = this.skinColor,
                hairStyleIndex = this.hairStyleIndex,
                hairStyleId = this.hairStyleId,
                hairColor = this.hairColor,
                eyebrowsIndex = this.eyebrowsIndex,
                eyebrowsId = this.eyebrowsId,
                eyesIndex = this.eyesIndex,
                eyesId = this.eyesId,
                topIndex = this.topIndex,
                topId = this.topId,
                bottomIndex = this.bottomIndex,
                bottomId = this.bottomId,
                facialHairIndex = this.facialHairIndex,
                facialHairId = this.facialHairId,
                faceDetailIndex = this.faceDetailIndex,
                faceDetailId = this.faceDetailId,
                outfitIndex = this.outfitIndex,
                outfitId = this.outfitId,
                outfitPrimaryColor = this.outfitPrimaryColor,
                outfitSecondaryColor = this.outfitSecondaryColor,
                bodyScale = this.bodyScale
            };
        }

        public void CopyFrom(CrewAppearance other)
        {
            if (other == null) return;
            bodyTypeId = other.bodyTypeId;
            bodyTypeIndex = other.bodyTypeIndex;
            skinToneIndex = other.skinToneIndex;
            skinColor = other.skinColor;
            hairStyleIndex = other.hairStyleIndex;
            hairStyleId = other.hairStyleId;
            hairColor = other.hairColor;
            eyebrowsIndex = other.eyebrowsIndex;
            eyebrowsId = other.eyebrowsId;
            eyesIndex = other.eyesIndex;
            eyesId = other.eyesId;
            topIndex = other.topIndex;
            topId = other.topId;
            bottomIndex = other.bottomIndex;
            bottomId = other.bottomId;
            facialHairIndex = other.facialHairIndex;
            facialHairId = other.facialHairId;
            faceDetailIndex = other.faceDetailIndex;
            faceDetailId = other.faceDetailId;
            outfitIndex = other.outfitIndex;
            outfitId = other.outfitId;
            outfitPrimaryColor = other.outfitPrimaryColor;
            outfitSecondaryColor = other.outfitSecondaryColor;
            bodyScale = other.bodyScale;
        }

        /// <summary>
        /// Garantiza que los campos de partes modulares nuevas (ojos, cejas, ropa arriba/abajo)
        /// tengan identificadores válidos al migrar definiciones o partidas antiguas.
        /// </summary>
        public void EnsureValidParts(CharacterCustomizationLibrary library = null)
        {
            if (string.IsNullOrEmpty(bodyTypeId))
                bodyTypeId = "standard";

            if (library != null)
            {
                if (library.eyebrows != null && library.eyebrows.Count > 0 && string.IsNullOrEmpty(eyebrowsId))
                {
                    eyebrowsIndex = Mathf.Clamp(eyebrowsIndex, 0, library.eyebrows.Count - 1);
                    eyebrowsId = library.eyebrows[eyebrowsIndex].id;
                }
                if (library.eyes != null && library.eyes.Count > 0 && string.IsNullOrEmpty(eyesId))
                {
                    eyesIndex = Mathf.Clamp(eyesIndex, 0, library.eyes.Count - 1);
                    eyesId = library.eyes[eyesIndex].id;
                }
                if (library.topOutfits != null && library.topOutfits.Count > 0 && string.IsNullOrEmpty(topId))
                {
                    topIndex = Mathf.Clamp(topIndex, 0, library.topOutfits.Count - 1);
                    topId = library.topOutfits[topIndex].id;
                }
                if (library.bottomOutfits != null && library.bottomOutfits.Count > 0 && string.IsNullOrEmpty(bottomId))
                {
                    bottomIndex = Mathf.Clamp(bottomIndex, 0, library.bottomOutfits.Count - 1);
                    bottomId = library.bottomOutfits[bottomIndex].id;
                }
                if (library.hairStyles != null && library.hairStyles.Count > 0)
                {
                    bool foundHair = library.hairStyles.Exists(h => h != null && h.id == hairStyleId);
                    if (!foundHair)
                    {
                        hairStyleIndex = Mathf.Clamp(hairStyleIndex, 0, library.hairStyles.Count - 1);
                        hairStyleId = library.hairStyles[hairStyleIndex].id;
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(eyebrowsId)) eyebrowsId = "cejas_01";
                if (string.IsNullOrEmpty(eyesId)) eyesId = "ojos_01";
                if (string.IsNullOrEmpty(topId)) topId = "ropaarriba_01";
                if (string.IsNullOrEmpty(bottomId)) bottomId = "ropaabajo_01";
                if (string.IsNullOrEmpty(hairStyleId)) hairStyleId = "pelo_01";
            }

            if (skinColor.a < 0.1f) skinColor = DefaultSkinTones[0];
            if (hairColor.a < 0.1f) hairColor = DefaultHairColors[0];
            if (outfitPrimaryColor.a < 0.1f) outfitPrimaryColor = new Color(0.24f, 0.38f, 0.48f, 1f);
            if (outfitSecondaryColor.a < 0.1f) outfitSecondaryColor = new Color(0.32f, 0.38f, 0.48f, 1f);
        }

        /// <summary>
        /// Genera una apariencia aleatoria coherente utilizando una librería de personalización.
        /// </summary>
        public static CrewAppearance CreateRandom(CharacterCustomizationLibrary library = null)
        {
            CrewAppearance app = new CrewAppearance();
            app.Randomize(library);
            return app;
        }

        public void Randomize(CharacterCustomizationLibrary library = null)
        {
            Color[] skinPool = library != null && library.skinTones != null && library.skinTones.Length > 0
                ? library.skinTones
                : DefaultSkinTones;
            skinToneIndex = UnityEngine.Random.Range(0, skinPool.Length);
            skinColor = skinPool[skinToneIndex];

            Color[] hairPool = library != null && library.hairColors != null && library.hairColors.Length > 0
                ? library.hairColors
                : DefaultHairColors;
            hairColor = hairPool[UnityEngine.Random.Range(0, hairPool.Length)];

            if (library != null && library.clothingColors != null && library.clothingColors.Length > 0)
            {
                outfitPrimaryColor = library.clothingColors[UnityEngine.Random.Range(0, library.clothingColors.Length)];
                outfitSecondaryColor = library.clothingColors[UnityEngine.Random.Range(0, library.clothingColors.Length)];
            }
            else
            {
                outfitPrimaryColor = Color.HSVToRGB(UnityEngine.Random.value, UnityEngine.Random.Range(0.35f, 0.78f), UnityEngine.Random.Range(0.45f, 0.85f));
                outfitSecondaryColor = Color.HSVToRGB(UnityEngine.Random.value, UnityEngine.Random.Range(0.25f, 0.70f), UnityEngine.Random.Range(0.30f, 0.70f));
            }

            if (library != null && library.bodyTypes != null && library.bodyTypes.Count > 0)
            {
                bodyTypeIndex = 0;
                bodyTypeId = library.bodyTypes[0].id;
            }

            if (library != null && library.hairStyles != null && library.hairStyles.Count > 0)
            {
                // Ligera preferencia por tener pelo (90%) frente a calvo si existe opción calvo
                int startIdx = (library.hairStyles.Count > 1 && library.hairStyles[0].id == "bald" && UnityEngine.Random.value > 0.1f) ? 1 : 0;
                hairStyleIndex = UnityEngine.Random.Range(startIdx, library.hairStyles.Count);
                hairStyleId = library.hairStyles[hairStyleIndex].id;
            }

            if (library != null && library.eyebrows != null && library.eyebrows.Count > 0)
            {
                eyebrowsIndex = UnityEngine.Random.Range(0, library.eyebrows.Count);
                eyebrowsId = library.eyebrows[eyebrowsIndex].id;
            }
            else
            {
                int idx = UnityEngine.Random.Range(0, 7);
                eyebrowsIndex = idx;
                eyebrowsId = $"cejas_{idx + 1:00}";
            }

            if (library != null && library.eyes != null && library.eyes.Count > 0)
            {
                eyesIndex = UnityEngine.Random.Range(0, library.eyes.Count);
                eyesId = library.eyes[eyesIndex].id;
            }
            else
            {
                int idx = UnityEngine.Random.Range(0, 7);
                eyesIndex = idx;
                eyesId = $"ojos_{idx + 1:00}";
            }

            if (library != null && library.topOutfits != null && library.topOutfits.Count > 0)
            {
                topIndex = UnityEngine.Random.Range(0, library.topOutfits.Count);
                topId = library.topOutfits[topIndex].id;
            }
            else
            {
                int idx = UnityEngine.Random.Range(0, 4);
                topIndex = idx;
                topId = $"ropaarriba_{idx + 1:00}";
            }

            if (library != null && library.bottomOutfits != null && library.bottomOutfits.Count > 0)
            {
                bottomIndex = UnityEngine.Random.Range(0, library.bottomOutfits.Count);
                bottomId = library.bottomOutfits[bottomIndex].id;
            }
            else
            {
                int idx = UnityEngine.Random.Range(0, 4);
                bottomIndex = idx;
                bottomId = $"ropaabajo_{idx + 1:00}";
            }

            if (library != null && library.outfits != null && library.outfits.Count > 0)
            {
                outfitIndex = Mathf.Clamp(topIndex, 0, library.outfits.Count - 1);
                outfitId = library.outfits[outfitIndex].id;
            }

            bodyScale = UnityEngine.Random.Range(0.95f, 1.05f);
        }

        public static readonly Color[] DefaultSkinTones = new Color[]
        {
            new Color(0.94f, 0.82f, 0.72f, 1f), // Tono claro cálido
            new Color(0.88f, 0.74f, 0.62f, 1f), // Tono medio claro
            new Color(0.82f, 0.65f, 0.52f, 1f), // Tono tostado / bronce
            new Color(0.68f, 0.50f, 0.38f, 1f), // Tono moreno medio
            new Color(0.52f, 0.36f, 0.25f, 1f), // Tono oscuro cálido
            new Color(0.38f, 0.25f, 0.18f, 1f), // Tono muy oscuro
            new Color(0.78f, 0.72f, 0.68f, 1f)  // Tono ceniza / superviviente
        };

        public static readonly Color[] DefaultHairColors = new Color[]
        {
            new Color(0.12f, 0.10f, 0.08f, 1f), // Negro cuervo
            new Color(0.28f, 0.18f, 0.12f, 1f), // Castaño oscuro
            new Color(0.48f, 0.32f, 0.20f, 1f), // Castaño medio
            new Color(0.74f, 0.58f, 0.36f, 1f), // Rubio arena
            new Color(0.66f, 0.30f, 0.16f, 1f), // Pelirrojo / Cobrizo
            new Color(0.65f, 0.65f, 0.68f, 1f), // Gris plateado
            new Color(0.88f, 0.88f, 0.90f, 1f), // Blanco canoso
            new Color(0.35f, 0.50f, 0.55f, 1f)  // Tinte desértico
        };
    }
}
