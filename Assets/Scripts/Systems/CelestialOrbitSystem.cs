using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema que gestiona las trayectorias orbitales 2D continuas del Sol y la Luna en arco sobre el horizonte,
    /// la visibilidad del fondo estrellado nocturno y la generación procedimental en memoria de los astros
    /// si no se asignan sprites personalizados en Shifting Winds Studio.
    /// </summary>
    public static class CelestialOrbitSystem
    {
        private static Sprite cachedSunSprite;
        private static Sprite cachedMoonSprite;
        private static Sprite cachedStarfieldSprite;
        private static Sprite cachedGodRaysSprite;

        // =========================================================================
        // 1. CÁLCULO DE ÓRBITAS Y TRAYECTORIAS 2D (ARCO PARABÓLICO CONTINUO)
        // =========================================================================

        /// <summary>
        /// Calcula la posición en arco (X, Y) y la opacidad visible del Sol según DayTimeNormalized (0.0 a 1.0).
        /// Se eleva por la izquierda al amanecer (~0.20), alcanza el cenit al mediodía (0.50),
        /// desciende por la derecha en el atardecer (~0.80) para ocultarse tras las montañas, y se oculta de noche.
        /// </summary>
        public static void CalculateSunOrbit(
            float dayTimeNormalized,
            float screenWidth,
            float horizonY,
            float zenithY,
            out Vector2 position,
            out float visibility)
        {
            // Ventana solar diurna: 0.20 (04:48) a 0.80 (19:12)
            const float sunRise = 0.20f;
            const float sunSet = 0.80f;

            if (dayTimeNormalized >= sunRise && dayTimeNormalized <= sunSet)
            {
                float t = Mathf.InverseLerp(sunRise, sunSet, dayTimeNormalized);
                float x = Mathf.Lerp(-40f, screenWidth + 40f, t);

                // Arco parabólico: 0 en horizontes, 1 en el cenit del mediodía
                float arc = 4f * t * (1f - t);
                float y = Mathf.Lerp(horizonY, zenithY, arc);

                position = new Vector2(x, y);

                // Desvanecimiento suave en los extremos al sumergirse tras el horizonte
                visibility = Mathf.Clamp01(Mathf.Sin(t * Mathf.PI) * 2.8f);
            }
            else
            {
                // Oculto bajo el horizonte durante la noche
                position = new Vector2(screenWidth * 0.5f, horizonY + 250f);
                visibility = 0f;
            }
        }

        /// <summary>
        /// Calcula la posición en arco (X, Y) y la opacidad visible de la Luna según DayTimeNormalized.
        /// Desfasada 12 horas (0.50) respecto al Sol: se eleva al atardecer, brilla en la noche
        /// y se oculta tras las montañas al amanecer.
        /// </summary>
        public static void CalculateMoonOrbit(
            float dayTimeNormalized,
            float screenWidth,
            float horizonY,
            float zenithY,
            out Vector2 position,
            out float visibility)
        {
            // Desfase de 12 horas en ciclo normalizado
            float shiftedTime = (dayTimeNormalized + 0.50f) % 1.0f;
            const float moonRise = 0.20f;
            const float moonSet = 0.80f;

            if (shiftedTime >= moonRise && shiftedTime <= moonSet)
            {
                float t = Mathf.InverseLerp(moonRise, moonSet, shiftedTime);
                float x = Mathf.Lerp(-40f, screenWidth + 40f, t);

                // Arco de la luna ligeramente más bajo que el del sol para dar variedad estética
                float arc = 4f * t * (1f - t);
                float y = Mathf.Lerp(horizonY + 30f, zenithY + 45f, arc);

                position = new Vector2(x, y);
                visibility = Mathf.Clamp01(Mathf.Sin(t * Mathf.PI) * 2.8f);
            }
            else
            {
                // Oculta bajo el horizonte durante el pleno día
                position = new Vector2(screenWidth * 0.5f, horizonY + 250f);
                visibility = 0f;
            }
        }

        /// <summary>
        /// Calcula la opacidad continua del fondo de estrellas según la hora solar.
        /// Comienza a aparecer en el atardecer (Dusk), brilla con opacidad completa en la noche (Night)
        /// con un suave parpadeo sutil, y se desvanece al amanecer (Dawn).
        /// </summary>
        public static float CalculateStarfieldVisibility(float dayTimeNormalized)
        {
            // Horas solares correspondientes a dayTimeNormalized * 24f:
            // Dusk tarde: 20:00 (0.833) -> Night completa: 22:00 (0.916)
            // Dawn temprano: 05:00 (0.208) -> Dawn pleno: 06:30 (0.270)
            float h = (dayTimeNormalized * 24f) % 24f;

            float baseAlpha = 0f;
            if (h >= 21.5f || h < 4.8f)
            {
                baseAlpha = 1.0f;
            }
            else if (h >= 19.5f && h < 21.5f)
            {
                baseAlpha = Mathf.InverseLerp(19.5f, 21.5f, h);
            }
            else if (h >= 4.8f && h < 6.8f)
            {
                baseAlpha = 1.0f - Mathf.InverseLerp(4.8f, 6.8f, h);
            }

            if (baseAlpha <= 0.01f) return 0f;

            // Micro-pulsación orgánica para simular parpadeo atmosférico de las estrellas
            float twinkle = 0.94f + 0.06f * Mathf.Sin(Time.time * 2.2f);
            return Mathf.Clamp01(baseAlpha * twinkle);
        }

        // =========================================================================
        // 2. GENERACIÓN PROCEDIMENTAL DE TEXTURAS EN RUNTIME (SIN ASSETS EXTERNOS)
        // =========================================================================

        /// <summary>
        /// Obtiene el sprite personalizado del Sol o genera en memoria un disco blanco-cálido
        /// continuo sin anillos concéntricos ni saltos de escalón, con halo suave degradado.
        /// </summary>
        public static Sprite GetOrCreateSunSprite(Sprite customSprite, int size = 256)
        {
            if (customSprite != null) return customSprite;
            if (cachedSunSprite != null) return cachedSunSprite;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float maxRadius = size * 0.5f;

            // Blanco cálido (#FFFDF2)
            Color whiteWarm = new Color(1.0f, 0.992f, 0.949f, 1.0f);
            // Amarillo cálido para el inicio del halo continuo
            Color haloInnerYellow = new Color(1.0f, 0.88f, 0.35f, 1.0f);
            // Naranja suave para el final del halo
            Color haloOuterOrange = new Color(1.0f, 0.55f, 0.12f, 1.0f);

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int idx = y * size + x;
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float rNorm = dist / maxRadius;

                    if (rNorm >= 0.95f)
                    {
                        pixels[idx] = Color.clear;
                        continue;
                    }

                    // 1. Halo continuo desde 0.25f hacia afuera (0.95f)
                    // Opacidad que decae con curva continua (1 - t)^2.2 sin saltos de escalón
                    float tHalo = Mathf.Clamp01(Mathf.InverseLerp(0.25f, 0.95f, rNorm));
                    Color haloCol = Color.Lerp(haloInnerYellow, haloOuterOrange, tHalo);
                    float haloAlpha = Mathf.Pow(1.0f - tHalo, 2.2f);
                    Color haloPixel = new Color(haloCol.r, haloCol.g, haloCol.b, haloAlpha);

                    // 2. Disco solar central suave (0.0f a 0.25f) en blanco cálido (#FFFDF2),
                    // suavizando el borde entre 0.22f y 0.28f con SmoothStep
                    if (rNorm <= 0.22f)
                    {
                        pixels[idx] = whiteWarm;
                    }
                    else if (rNorm < 0.28f)
                    {
                        float coreBlend = Mathf.SmoothStep(1.0f, 0.0f, Mathf.InverseLerp(0.22f, 0.28f, rNorm));
                        pixels[idx] = Color.Lerp(haloPixel, whiteWarm, coreBlend);
                    }
                    else
                    {
                        pixels[idx] = haloPixel;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.name = "Procedural_Sun_Texture";

            cachedSunSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            cachedSunSprite.name = "Procedural_Sun_Sprite";
            return cachedSunSprite;
        }

        /// <summary>
        /// Obtiene el sprite personalizado de la Luna o genera en memoria una silueta creciente plateada
        /// con suave resplandor exterior.
        /// </summary>
        public static Sprite GetOrCreateMoonSprite(Sprite customSprite, int size = 128)
        {
            if (customSprite != null) return customSprite;
            if (cachedMoonSprite != null) return cachedMoonSprite;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float moonRadius = size * 0.32f;
            Vector2 cutoutCenter = center + new Vector2(size * 0.12f, size * 0.05f);
            float cutoutRadius = size * 0.29f;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int idx = y * size + x;
                    Vector2 pt = new Vector2(x, y);
                    float dOuter = Vector2.Distance(pt, center);
                    float dInner = Vector2.Distance(pt, cutoutCenter);

                    // Forma creciente: dentro del círculo principal pero fuera del recorte
                    if (dOuter <= moonRadius && dInner > cutoutRadius)
                    {
                        // Suave anti-aliasing en bordes
                        float edgeOuter = Mathf.Clamp01((moonRadius - dOuter) * 1.5f);
                        float edgeInner = Mathf.Clamp01((dInner - cutoutRadius) * 1.5f);
                        float alpha = Mathf.Min(edgeOuter, edgeInner);
                        pixels[idx] = new Color(0.96f, 0.97f, 1.0f, alpha);
                    }
                    else if (dOuter > moonRadius && dOuter <= moonRadius + 8f)
                    {
                        // Halo exterior tenue plateado
                        float glowT = Mathf.InverseLerp(moonRadius + 8f, moonRadius, dOuter);
                        pixels[idx] = new Color(0.85f, 0.90f, 1.0f, glowT * 0.25f);
                    }
                    else
                    {
                        pixels[idx] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.name = "Procedural_Moon_Texture";

            cachedMoonSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            cachedMoonSprite.name = "Procedural_Moon_Sprite";
            return cachedMoonSprite;
        }

        /// <summary>
        /// Obtiene el sprite personalizado del campo estelar o genera en memoria una bóveda celeste
        /// con estrellas dispersas de brillo y color variable en las zonas altas.
        /// </summary>
        public static Sprite GetOrCreateStarfieldSprite(Sprite customSprite, int width = 512, int height = 256)
        {
            if (customSprite != null) return customSprite;
            if (cachedStarfieldSprite != null) return cachedStarfieldSprite;

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Repeat;

            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.clear;

            // Generador pseudo-aleatorio determinista (semilla fija para estabilidad visual)
            var prevSeed = Random.state;
            Random.InitState(424242);

            int starCount = 130;
            for (int s = 0; s < starCount; s++)
            {
                // Mayor concentración en la mitad superior de la bóveda celeste
                int sx = Random.Range(4, width - 4);
                float yBias = Mathf.Pow(Random.value, 0.7f); // Concentrar arriba
                int sy = Mathf.Clamp((int)(height * yBias), 10, height - 10);

                float brightness = Random.Range(0.40f, 1.0f);
                Color starCol = (Random.value > 0.4f)
                    ? new Color(0.92f, 0.95f, 1.0f, brightness) // Estrella blanca-azulada
                    : new Color(1.0f, 0.90f, 0.75f, brightness); // Estrella cálida

                int centerIdx = sy * width + sx;
                pixels[centerIdx] = starCol;

                // Estrellas más brillantes tienen halo suave de 1 píxel
                if (brightness > 0.75f)
                {
                    Color halo = starCol * 0.45f;
                    if (sx > 0) pixels[sy * width + sx - 1] = Color.Lerp(pixels[sy * width + sx - 1], halo, 0.5f);
                    if (sx < width - 1) pixels[sy * width + sx + 1] = Color.Lerp(pixels[sy * width + sx + 1], halo, 0.5f);
                    if (sy > 0) pixels[(sy - 1) * width + sx] = Color.Lerp(pixels[(sy - 1) * width + sx], halo, 0.5f);
                    if (sy < height - 1) pixels[(sy + 1) * width + sx] = Color.Lerp(pixels[(sy + 1) * width + sx], halo, 0.5f);
                }
            }

            Random.state = prevSeed;

            tex.SetPixels(pixels);
            tex.Apply();
            tex.name = "Procedural_Starfield_Texture";

            cachedStarfieldSprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            cachedStarfieldSprite.name = "Procedural_Starfield_Sprite";
            return cachedStarfieldSprite;
        }

        /// <summary>
        /// Genera en memoria un abanico traslúcido de rayos solares crepusculares (God-Rays) para Dawn y Dusk
        /// con máscara radial suave que decae a alpha = 0.0f exacto antes de radio 0.88f.
        /// </summary>
        public static Sprite GetOrCreateGodRaysSprite(int size = 256)
        {
            if (cachedGodRaysSprite != null) return cachedGodRaysSprite;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float maxRadius = size * 0.5f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int idx = y * size + x;
                    Vector2 dir = new Vector2(x, y) - center;
                    float dist = dir.magnitude;
                    float rNorm = dist / maxRadius;

                    // Todo el margen a partir de 0.88f es 100% transparente (alpha = 0.0f exacto)
                    if (rNorm >= 0.88f)
                    {
                        pixels[idx] = Color.clear;
                        continue;
                    }

                    // Máscara de atenuación radial suave que decae a 0.0f exacto antes de rNorm = 0.88f
                    float radialMask = Mathf.SmoothStep(1.0f, 0.0f, rNorm / 0.88f);

                    float angle = Mathf.Atan2(dir.y, dir.x);

                    // Ondulación angular de rayos suaves
                    float rayPattern = Mathf.Sin(angle * 10f) * 0.5f + 0.5f;
                    rayPattern = Mathf.Pow(rayPattern, 2.2f);

                    float alpha = rayPattern * radialMask * 0.35f;

                    // Tinte cálido crepuscular
                    pixels[idx] = new Color(1.0f, 0.88f, 0.55f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.name = "Procedural_GodRays_Texture";

            cachedGodRaysSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            cachedGodRaysSprite.name = "Procedural_GodRays_Sprite";
            return cachedGodRaysSprite;
        }

        public static void ClearCache()
        {
            if (cachedSunSprite != null && cachedSunSprite.texture != null)
                Object.DestroyImmediate(cachedSunSprite.texture);
            if (cachedMoonSprite != null && cachedMoonSprite.texture != null)
                Object.DestroyImmediate(cachedMoonSprite.texture);
            if (cachedStarfieldSprite != null && cachedStarfieldSprite.texture != null)
                Object.DestroyImmediate(cachedStarfieldSprite.texture);
            if (cachedGodRaysSprite != null && cachedGodRaysSprite.texture != null)
                Object.DestroyImmediate(cachedGodRaysSprite.texture);

            cachedSunSprite = null;
            cachedMoonSprite = null;
            cachedStarfieldSprite = null;
            cachedGodRaysSprite = null;
        }
    }
}
