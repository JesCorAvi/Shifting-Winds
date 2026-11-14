using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Colores para las 3 paradas (stops) no lineales del degradado vertical del cielo:
    /// Zenith (superior), Mid (intermedio) y Horizon (horizonte bajo).
    /// </summary>
    public struct SkyGradientColors
    {
        public Color topColor;
        public Color midColor;
        public Color horizonColor;
    }

    /// <summary>
    /// Tintes calculados para el volumen de luz (Rim Lighting) en nubes y crestas de montañas.
    /// </summary>
    public struct RimLightingTints
    {
        public Color cloudsHighlightTint;
        public Color cloudsBaseTint;
        public Color mountainsHighlightTint;
        public Color mountainsBaseTint;
    }

    /// <summary>
    /// Sistema responsable de generar y actualizar degradados atmosféricos ricos no lineales de 3 paradas
    /// en el cielo y de calcular el volumen de luz (Edge Glow / Rim Lighting) para nubes y montañas.
    /// </summary>
    public static class AtmosphericGradientSystem
    {
        private static Texture2D cachedGradientTexture;
        private static Sprite cachedGradientSprite;
        private static float lastEvaluatedHour = -999f;
        private const int GradientTextureHeight = 128;
        private const int GradientTextureWidth = 4;

        /// <summary>
        /// Evalúa los 3 colores del degradado vertical del cielo según la hora solar y la configuración.
        /// </summary>
        public static SkyGradientColors EvaluateSkyGradient(float inGameHour, GameConfig config)
        {
            float h = (inGameHour % 24f + 24f) % 24f;

            // Paletas de 3 paradas por fase solar
            // Dawn: Violeta oscuro arriba -> Rosa/Magenta medio -> Oro/Fucsia en el horizonte
            Color dawnTop = config != null ? config.skyDawnTop : new Color(0.18f, 0.11f, 0.32f, 1f);
            Color dawnMid = config != null ? config.skyDawnMid : new Color(0.85f, 0.30f, 0.52f, 1f);
            Color dawnHor = config != null ? config.skyDawnHorizon : new Color(1.0f, 0.72f, 0.35f, 1f);

            // Day: Azul cielo intenso arriba -> Azul celeste medio -> Claro en horizonte
            Color dayTop = config != null ? config.skyDayTop : new Color(0.12f, 0.42f, 0.74f, 1f);
            Color dayMid = config != null ? config.skyDayMid : new Color(0.32f, 0.65f, 0.90f, 1f);
            Color dayHor = config != null ? config.skyDayHorizon : new Color(0.68f, 0.86f, 0.99f, 1f);

            // Dusk (image_1.png): Azul-púrpura/índigo arriba -> Fucsia/Magenta medio -> Naranja encendido/oro en horizonte
            Color duskTop = config != null ? config.skyDuskTop : new Color(0.13f, 0.11f, 0.30f, 1f);
            Color duskMid = config != null ? config.skyDuskMid : new Color(0.72f, 0.14f, 0.40f, 1f);
            Color duskHor = config != null ? config.skyDuskHorizon : new Color(1.0f, 0.44f, 0.08f, 1f);

            // Night: Negro espacial/azul marino arriba -> Azul noche medio -> Azul suave en la base
            Color nightTop = config != null ? config.skyNightTop : new Color(0.03f, 0.04f, 0.09f, 1f);
            Color nightMid = config != null ? config.skyNightMid : new Color(0.07f, 0.09f, 0.18f, 1f);
            Color nightHor = config != null ? config.skyNightHorizon : new Color(0.12f, 0.15f, 0.28f, 1f);

            SkyGradientColors result = new SkyGradientColors();

            if (h >= AtmosphericLightingSystem.NightToDawnStartHour && h < AtmosphericLightingSystem.DawnPeakHour)
            {
                // Noche -> Amanecer
                float t = Mathf.InverseLerp(AtmosphericLightingSystem.NightToDawnStartHour, AtmosphericLightingSystem.DawnPeakHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);
                result.topColor = Color.Lerp(nightTop, dawnTop, s);
                result.midColor = Color.Lerp(nightMid, dawnMid, s);
                result.horizonColor = Color.Lerp(nightHor, dawnHor, s);
            }
            else if (h >= AtmosphericLightingSystem.DawnPeakHour && h < AtmosphericLightingSystem.DawnToDayEndHour)
            {
                // Amanecer -> Día
                float t = Mathf.InverseLerp(AtmosphericLightingSystem.DawnPeakHour, AtmosphericLightingSystem.DawnToDayEndHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);
                result.topColor = Color.Lerp(dawnTop, dayTop, s);
                result.midColor = Color.Lerp(dawnMid, dayMid, s);
                result.horizonColor = Color.Lerp(dawnHor, dayHor, s);
            }
            else if (h >= AtmosphericLightingSystem.DawnToDayEndHour && h < AtmosphericLightingSystem.DayToDuskStartHour)
            {
                // Pleno día
                result.topColor = dayTop;
                result.midColor = dayMid;
                result.horizonColor = dayHor;
            }
            else if (h >= AtmosphericLightingSystem.DayToDuskStartHour && h < AtmosphericLightingSystem.DuskPeakHour)
            {
                // Día -> Atardecer (image_1.png)
                float t = Mathf.InverseLerp(AtmosphericLightingSystem.DayToDuskStartHour, AtmosphericLightingSystem.DuskPeakHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);
                result.topColor = Color.Lerp(dayTop, duskTop, s);
                result.midColor = Color.Lerp(dayMid, duskMid, s);
                result.horizonColor = Color.Lerp(dayHor, duskHor, s);
            }
            else if (h >= AtmosphericLightingSystem.DuskPeakHour && h < AtmosphericLightingSystem.DuskToNightEndHour)
            {
                // Atardecer -> Noche
                float t = Mathf.InverseLerp(AtmosphericLightingSystem.DuskPeakHour, AtmosphericLightingSystem.DuskToNightEndHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);
                result.topColor = Color.Lerp(duskTop, nightTop, s);
                result.midColor = Color.Lerp(duskMid, nightMid, s);
                result.horizonColor = Color.Lerp(duskHor, nightHor, s);
            }
            else
            {
                // Noche cerrada
                result.topColor = nightTop;
                result.midColor = nightMid;
                result.horizonColor = nightHor;
            }

            return result;
        }

        /// <summary>
        /// Genera y actualiza en memoria la textura procedural de degradado vertical (4x128)
        /// aplicando la distribución no lineal del horizonte al cenit.
        /// Retorna un Sprite listo para asignar a las baldosas de cielo.
        /// </summary>
        public static Sprite GetOrCreateSkyGradientSprite(float inGameHour, GameConfig config)
        {
            if (cachedGradientTexture == null)
            {
                cachedGradientTexture = new Texture2D(GradientTextureWidth, GradientTextureHeight, TextureFormat.RGBA32, false);
                cachedGradientTexture.filterMode = FilterMode.Bilinear;
                cachedGradientTexture.wrapMode = TextureWrapMode.Clamp;
                cachedGradientTexture.name = "Procedural_Atmospheric_Sky_Gradient";

                cachedGradientSprite = Sprite.Create(
                    cachedGradientTexture,
                    new Rect(0, 0, GradientTextureWidth, GradientTextureHeight),
                    new Vector2(0.5f, 0.5f),
                    100f
                );
                cachedGradientSprite.name = "Procedural_Atmospheric_Sky_Sprite";
            }

            // Solo recalcula si la hora solar varió significativamente (> 0.02 horas = ~1.2 minutos de juego)
            if (Mathf.Abs(inGameHour - lastEvaluatedHour) > 0.02f)
            {
                lastEvaluatedHour = inGameHour;
                SkyGradientColors grad = EvaluateSkyGradient(inGameHour, config);

                Color[] pixels = new Color[GradientTextureWidth * GradientTextureHeight];

                for (int y = 0; y < GradientTextureHeight; y++)
                {
                    // v va de 0.0f (horizonte bajo) a 1.0f (cenit superior)
                    float v = (float)y / (GradientTextureHeight - 1);
                    Color rowColor;

                    // Distribución no lineal: horizonte cálido ocupa el 38% inferior
                    if (v < 0.38f)
                    {
                        float t = v / 0.38f;
                        float s = Mathf.SmoothStep(0f, 1f, t);
                        rowColor = Color.Lerp(grad.horizonColor, grad.midColor, s);
                    }
                    else
                    {
                        float t = (v - 0.38f) / 0.62f;
                        float s = Mathf.SmoothStep(0f, 1f, t);
                        rowColor = Color.Lerp(grad.midColor, grad.topColor, s);
                    }

                    for (int x = 0; x < GradientTextureWidth; x++)
                    {
                        pixels[y * GradientTextureWidth + x] = rowColor;
                    }
                }

                cachedGradientTexture.SetPixels(pixels);
                cachedGradientTexture.Apply();
            }

            return cachedGradientSprite;
        }

        /// <summary>
        /// Evalúa el volumen de luz (Rim Lighting / Edge Glow) para nubes y montañas con transiciones
        /// continuas de 24 horas sin saltos bruscos:
        /// durante Dawn/Dusk ilumina las crestas con halos cálidos dorados/anaranjados;
        /// entre las 19:30 y las 21:30 transiciona suavemente hacia la oscuridad de la noche,
        /// y entre las 04:30 y 06:30 amanece progresivamente.
        /// </summary>
        public static RimLightingTints EvaluateRimLighting(float inGameHour, GameConfig config)
        {
            float h = (inGameHour % 24f + 24f) % 24f;
            float intensity = config != null ? config.rimLightIntensity : 1.0f;

            Color mtnDawn = config != null ? config.mountainsTintDawn : new Color(0.90f, 0.75f, 0.78f, 1f);
            Color mtnDay = config != null ? config.mountainsTintDay : Color.white;
            Color mtnDusk = config != null ? config.mountainsTintDusk : new Color(0.70f, 0.45f, 0.42f, 1f);
            Color mtnNight = config != null ? config.mountainsTintNight : new Color(0.16f, 0.18f, 0.28f, 1f);

            Color cldDawn = config != null ? config.cloudsTintDawn : new Color(1.0f, 0.82f, 0.76f, 1f);
            Color cldDay = config != null ? config.cloudsTintDay : Color.white;
            Color cldDusk = config != null ? config.cloudsTintDusk : new Color(1.0f, 0.65f, 0.45f, 1f);
            Color cldNight = config != null ? config.cloudsTintNight : new Color(0.28f, 0.32f, 0.44f, 1f);

            Color dawnGlow = new Color(1.0f, 0.78f, 0.45f, 1f);
            Color duskGlow = new Color(1.0f, 0.62f, 0.20f, 1f);
            Color duskCldBase = new Color(0.52f, 0.25f, 0.45f, 1f);
            Color duskMtnBase = new Color(0.45f, 0.22f, 0.40f, 1f);
            Color dawnBase = new Color(0.70f, 0.50f, 0.65f, 1f);

            RimLightingTints result = new RimLightingTints();

            if (h >= 4.5f && h < 6.5f)
            {
                // Noche -> Amanecer (04:30 a 06:30)
                float t = Mathf.InverseLerp(4.5f, 6.5f, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                result.mountainsBaseTint = Color.Lerp(mtnNight, dawnBase, s);
                result.mountainsHighlightTint = Color.Lerp(mtnNight * 1.15f, Color.Lerp(mtnDawn, dawnGlow, intensity * 0.70f), s);
                result.cloudsBaseTint = Color.Lerp(cldNight, dawnBase, s);
                result.cloudsHighlightTint = Color.Lerp(cldNight, Color.Lerp(cldDawn, dawnGlow, intensity * 0.85f), s);
            }
            else if (h >= 6.5f && h < 8.5f)
            {
                // Amanecer -> Día (06:30 a 08:30)
                float t = Mathf.InverseLerp(6.5f, 8.5f, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                Color mtnDawnHi = Color.Lerp(mtnDawn, dawnGlow, intensity * 0.70f);
                Color cldDawnHi = Color.Lerp(cldDawn, dawnGlow, intensity * 0.85f);

                result.mountainsBaseTint = Color.Lerp(dawnBase, mtnDay, s);
                result.mountainsHighlightTint = Color.Lerp(mtnDawnHi, mtnDay, s);
                result.cloudsBaseTint = Color.Lerp(dawnBase, cldDay, s);
                result.cloudsHighlightTint = Color.Lerp(cldDawnHi, cldDay, s);
            }
            else if (h >= 8.5f && h < 17.5f)
            {
                // Pleno día (08:30 a 17:30)
                result.mountainsBaseTint = mtnDay;
                result.mountainsHighlightTint = mtnDay;
                result.cloudsBaseTint = cldDay;
                result.cloudsHighlightTint = cldDay;
            }
            else if (h >= 17.5f && h < 19.5f)
            {
                // Día -> Atardecer (17:30 a 19:30: imagen_1.png borde encendido oro/naranja)
                float t = Mathf.InverseLerp(17.5f, 19.5f, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                Color duskHi = Color.Lerp(mtnDusk, duskGlow, intensity * 0.85f);
                Color duskCldHi = Color.Lerp(cldDusk, duskGlow, intensity * 0.95f);

                result.mountainsBaseTint = Color.Lerp(mtnDay, duskMtnBase, s);
                result.mountainsHighlightTint = Color.Lerp(mtnDay, duskHi, s);
                result.cloudsBaseTint = Color.Lerp(cldDay, duskCldBase, s);
                result.cloudsHighlightTint = Color.Lerp(cldDay, duskCldHi, s);
            }
            else if (h >= 19.5f && h < 21.5f)
            {
                // Atardecer -> Noche (19:30 a 21:30: oscurecimiento suave y gradual del terreno)
                float t = Mathf.InverseLerp(19.5f, 21.5f, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                Color duskHi = Color.Lerp(mtnDusk, duskGlow, intensity * 0.85f);
                Color duskCldHi = Color.Lerp(cldDusk, duskGlow, intensity * 0.95f);

                result.mountainsBaseTint = Color.Lerp(duskMtnBase, mtnNight, s);
                result.mountainsHighlightTint = Color.Lerp(duskHi, mtnNight * 1.15f, s);
                result.cloudsBaseTint = Color.Lerp(duskCldBase, cldNight, s);
                result.cloudsHighlightTint = Color.Lerp(duskCldHi, cldNight, s);
            }
            else
            {
                // Noche cerrada (21:30 a 04:30)
                result.mountainsBaseTint = mtnNight;
                result.mountainsHighlightTint = mtnNight * 1.15f;
                result.cloudsBaseTint = cldNight;
                result.cloudsHighlightTint = cldNight;
            }

            return result;
        }

        public static void ClearCache()
        {
            if (cachedGradientTexture != null)
            {
                Object.DestroyImmediate(cachedGradientTexture);
                cachedGradientTexture = null;
            }
            cachedGradientSprite = null;
            lastEvaluatedHour = -999f;
        }
    }
}
