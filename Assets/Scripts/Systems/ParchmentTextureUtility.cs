using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador procedural en memoria de textura y sprite de pergamino nautico antiguo
    /// para el mapa de navegacion ("rutas a papel").
    /// Genera grano de fibra organica, borde envejecido (vignette), lineas de rumbo
    /// cartograficas tenues y doble filete de tinta exterior sin dependencias externas.
    /// </summary>
    public static class ParchmentTextureUtility
    {
        private static Texture2D cachedParchmentTexture;
        private static Sprite cachedParchmentSprite;

        /// <summary>
        /// Obtiene el sprite en memoria del pergamino nautico o lo crea procedimentalmente.
        /// </summary>
        public static Sprite GetOrCreateParchmentSprite(int width = 512, int height = 320)
        {
            if (cachedParchmentSprite != null)
                return cachedParchmentSprite;

            Texture2D tex = GetOrCreateParchmentTexture(width, height);
            cachedParchmentSprite = Sprite.Create(
                tex,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f),
                100f);
            cachedParchmentSprite.name = "Parchment_Map_Sprite";
            return cachedParchmentSprite;
        }

        /// <summary>
        /// Genera o devuelve la textura procedural de pergamino en memoria.
        /// </summary>
        public static Texture2D GetOrCreateParchmentTexture(int width = 512, int height = 320)
        {
            if (cachedParchmentTexture != null)
                return cachedParchmentTexture;

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.name = "Parchment_Map_Texture";
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[width * height];

            // Paleta de pergamino envejecido
            Color centerColor = new Color(0.95f, 0.90f, 0.81f);      // Marfil calido (#f2e6cf)
            Color midColor = new Color(0.88f, 0.81f, 0.69f);         // Tono pergamino arena (#e0cfb0)
            Color edgeColor = new Color(0.76f, 0.65f, 0.49f);        // Sepia envejecido (#c2a67d)
            Color cornerColor = new Color(0.58f, 0.45f, 0.30f);      // Cuero quemado de esquinas (#94734d)

            // Tinta ferrogálica tenue para cartografía (rhumb lines y cuadrícula)
            Color faintInk = new Color(0.32f, 0.20f, 0.12f, 0.08f);
            Color gridInk = new Color(0.35f, 0.22f, 0.14f, 0.05f);

            // Centros de loxodrómicas (rosas náuticas cartográficas ficticias para trazado de rumbos)
            Vector2 rose1 = new Vector2(width * 0.28f, height * 0.52f);
            Vector2 rose2 = new Vector2(width * 0.72f, height * 0.48f);

            for (int y = 0; y < height; y++)
            {
                float v = (float)y / height;
                float dyNorm = Mathf.Abs(v - 0.5f) * 2f;

                for (int x = 0; x < width; x++)
                {
                    int idx = y * width + x;
                    float u = (float)x / width;
                    float dxNorm = Mathf.Abs(u - 0.5f) * 2f;

                    // Distancia radial normalizada al centro del mapa
                    float dist = Mathf.Sqrt(dxNorm * dxNorm * 0.7f + dyNorm * dyNorm * 0.9f);
                    float cornerFactor = Mathf.Pow(dxNorm, 3.2f) * 0.5f + Mathf.Pow(dyNorm, 3.2f) * 0.5f;

                    // Textura de fibras y manchas de humedad con Perlin Noise en varias escalas
                    float macroNoise = Mathf.PerlinNoise(u * 3.5f + 0.1f, v * 3.5f + 0.1f);
                    float mesoNoise = Mathf.PerlinNoise(u * 12.0f + 1.7f, v * 12.0f + 1.7f);
                    float fiberNoise = Mathf.PerlinNoise(u * 45.0f + 3.1f, v * 45.0f + 3.1f);

                    float paperVariation = (macroNoise - 0.5f) * 0.08f
                                         + (mesoNoise - 0.5f) * 0.05f
                                         + (fiberNoise - 0.5f) * 0.03f;

                    // Mezcla base del pergamino del centro a bordes
                    Color baseCol;
                    if (dist < 0.55f)
                    {
                        float t = dist / 0.55f;
                        baseCol = Color.Lerp(centerColor, midColor, t);
                    }
                    else
                    {
                        float t = Mathf.Clamp01((dist - 0.55f) / 0.45f);
                        baseCol = Color.Lerp(midColor, edgeColor, t);
                    }

                    // Tostado en esquinas
                    if (cornerFactor > 0.1f)
                    {
                        float tCorner = Mathf.Clamp01((cornerFactor - 0.1f) / 0.7f);
                        baseCol = Color.Lerp(baseCol, cornerColor, tCorner * 0.65f);
                    }

                    // Aplicar variaciones orgánicas de fibra
                    baseCol.r = Mathf.Clamp01(baseCol.r + paperVariation);
                    baseCol.g = Mathf.Clamp01(baseCol.g + paperVariation * 0.95f);
                    baseCol.b = Mathf.Clamp01(baseCol.b + paperVariation * 0.85f);
                    baseCol.a = 1.0f;

                    // Cuadrícula náutica muy tenue (cada 48 píxeles)
                    if (x % 48 == 0 || y % 48 == 0)
                    {
                        baseCol = Color.Lerp(baseCol, new Color(gridInk.r, gridInk.g, gridInk.b, 1f), gridInk.a);
                    }

                    // Líneas de rumbo (rhumb lines) diagonales radiales desde las 2 rosas náuticas
                    Vector2 pos = new Vector2(x, y);
                    if (IsNearRhumbLine(pos, rose1) || IsNearRhumbLine(pos, rose2))
                    {
                        baseCol = Color.Lerp(baseCol, new Color(faintInk.r, faintInk.g, faintInk.b, 1f), faintInk.a);
                    }

                    // Doble filete náutico exterior de tinta sepia (neatline frame)
                    int edgeDist = Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y));
                    if (edgeDist == 6 || edgeDist == 7 || edgeDist == 11)
                    {
                        Color borderInk = new Color(0.30f, 0.19f, 0.11f, 0.55f);
                        baseCol = Color.Lerp(baseCol, new Color(borderInk.r, borderInk.g, borderInk.b, 1f), borderInk.a);
                    }

                    pixels[idx] = baseCol;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true); // No mipmaps, legible en memoria
            cachedParchmentTexture = tex;
            return cachedParchmentTexture;
        }

        /// <summary>
        /// Comprueba si el píxel se encuentra sobre una de las 8 direcciones cardinales/intercardinales de una rosa de los vientos.
        /// </summary>
        private static bool IsNearRhumbLine(Vector2 point, Vector2 center)
        {
            Vector2 delta = point - center;
            float dist = delta.magnitude;
            if (dist < 12f || dist > 260f)
                return false;

            // 8 rayos principales (0, 45, 90, 135, 180, 225, 270, 315 grados)
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;

            float mod45 = Mathf.Repeat(angle + 22.5f, 45f) - 22.5f;
            float angularDist = Mathf.Abs(mod45) * Mathf.Deg2Rad * dist;

            return angularDist < 0.65f;
        }

        /// <summary>
        /// Libera las referencias cacheadas al reiniciar sesión o cambiar de escena si fuera necesario.
        /// </summary>
        public static void Release()
        {
            if (cachedParchmentTexture != null)
            {
                Object.Destroy(cachedParchmentTexture);
                cachedParchmentTexture = null;
            }
            if (cachedParchmentSprite != null)
            {
                Object.Destroy(cachedParchmentSprite);
                cachedParchmentSprite = null;
            }
        }
    }
}
