using System;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Configuración visual modular de un personaje modular.
    /// Define las capas de apariencia (cuerpo, piel, pelo, barba, detalles faciales, atuendo y colores)
    /// permitiendo que el arte procedural sea reemplazado por sprites reales de artistas.
    /// </summary>
    [Serializable]
    public class CrewAppearance
    {
        public string bodyTypeId = "standard";
        public int bodyTypeIndex = 0;
        public int skinToneIndex = 0;
        public Color skinColor = new Color(0.86f, 0.72f, 0.58f, 1f);

        public int hairStyleIndex = 1;
        public string hairStyleId = "short_01";
        public Color hairColor = new Color(0.22f, 0.16f, 0.12f, 1f);

        public int facialHairIndex = 0;
        public string facialHairId = "none";

        public int faceDetailIndex = 0;
        public string faceDetailId = "none";

        public int outfitIndex = 0;
        public string outfitId = "pilot_tunic";
        public Color outfitPrimaryColor = new Color(0.24f, 0.38f, 0.48f, 1f);
        public Color outfitSecondaryColor = new Color(0.72f, 0.54f, 0.32f, 1f);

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
            if (library != null && library.skinTones != null && library.skinTones.Length > 0)
            {
                skinToneIndex = UnityEngine.Random.Range(0, library.skinTones.Length);
                skinColor = library.skinTones[skinToneIndex];
            }
            else
            {
                Color[] fallbackTones = DefaultSkinTones;
                skinToneIndex = UnityEngine.Random.Range(0, fallbackTones.Length);
                skinColor = fallbackTones[skinToneIndex];
            }

            if (library != null && library.hairColors != null && library.hairColors.Length > 0)
            {
                hairColor = library.hairColors[UnityEngine.Random.Range(0, library.hairColors.Length)];
            }
            else
            {
                Color[] fallbackHair = DefaultHairColors;
                hairColor = fallbackHair[UnityEngine.Random.Range(0, fallbackHair.Length)];
            }

            if (library != null && library.clothingColors != null && library.clothingColors.Length > 0)
            {
                outfitPrimaryColor = library.clothingColors[UnityEngine.Random.Range(0, library.clothingColors.Length)];
                outfitSecondaryColor = library.clothingColors[UnityEngine.Random.Range(0, library.clothingColors.Length)];
            }

            if (library != null && library.bodyTypes != null && library.bodyTypes.Count > 0)
            {
                int idx = UnityEngine.Random.Range(0, library.bodyTypes.Count);
                bodyTypeIndex = idx;
                bodyTypeId = library.bodyTypes[idx].id;
            }

            if (library != null && library.hairStyles != null && library.hairStyles.Count > 0)
            {
                hairStyleIndex = UnityEngine.Random.Range(0, library.hairStyles.Count);
                hairStyleId = library.hairStyles[hairStyleIndex].id;
            }

            if (library != null && library.facialHairs != null && library.facialHairs.Count > 0)
            {
                // 50% probabilidad de no tener barba
                facialHairIndex = UnityEngine.Random.value < 0.5f ? 0 : UnityEngine.Random.Range(0, library.facialHairs.Count);
                facialHairId = library.facialHairs[facialHairIndex].id;
            }

            if (library != null && library.faceDetails != null && library.faceDetails.Count > 0)
            {
                // 65% probabilidad de rostro limpio sin cicatrices/gafas
                faceDetailIndex = UnityEngine.Random.value < 0.65f ? 0 : UnityEngine.Random.Range(0, library.faceDetails.Count);
                faceDetailId = library.faceDetails[faceDetailIndex].id;
            }

            if (library != null && library.outfits != null && library.outfits.Count > 0)
            {
                outfitIndex = UnityEngine.Random.Range(0, library.outfits.Count);
                outfitId = library.outfits[outfitIndex].id;
            }

            bodyScale = UnityEngine.Random.Range(0.92f, 1.08f);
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
