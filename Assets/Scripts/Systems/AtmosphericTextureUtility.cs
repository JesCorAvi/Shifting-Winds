using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Utilidad para convertir texturas de entorno en base neutra/luminancia normalizada en memoria.
    /// Permite aplicar tintes puros mediante unity-background-image-tint-color sin ensuciar
    /// los colores por multiplicación de canales (ej. tinte naranja sobre cielo azul original).
    /// </summary>
    public static class AtmosphericTextureUtility
    {
        private static Sprite cachedSourceSprite;
        private static Sprite cachedNeutralSky;

        /// <summary>
        /// Genera en memoria y almacena en caché una versión en base blanca/escala de luminancia
        /// normalizada del cielo a partir de la textura original de mediodía.
        /// Preserva el degradado vertical y matices de luz del dibujo original pero elimina la
        /// saturación azul llevándola a una gama blanca/gris muy clara (luminancia entre 0.80f y 1.0f).
        /// Es completamente seguro frente a texturas con isReadable = false gracias a RenderTexture y Graphics.Blit.
        /// </summary>
        public static Sprite GetOrCreateNeutralSky(Sprite sourceSprite)
        {
            if (sourceSprite == null)
                return null;

            if (cachedNeutralSky != null && cachedSourceSprite == sourceSprite)
                return cachedNeutralSky;

            Texture2D sourceTex = sourceSprite.texture;
            if (sourceTex == null)
                return sourceSprite;

            try
            {
                int width = sourceTex.width;
                int height = sourceTex.height;

                // Lectura segura mediante RenderTexture temporal y Blit (evita excepciones por isReadable = false)
                RenderTexture rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(sourceTex, rt);

                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = rt;

                Texture2D readableTex = new Texture2D(width, height, TextureFormat.RGBA32, false);
                readableTex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                readableTex.Apply();

                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);

                Color[] pixels = readableTex.GetPixels();
                float minLum = 1f;
                float maxLum = 0f;

                // Pase 1: Calcular límites de luminancia percibida
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color p = pixels[i];
                    float lum = 0.299f * p.r + 0.587f * p.g + 0.114f * p.b;
                    if (lum < minLum) minLum = lum;
                    if (lum > maxLum) maxLum = lum;
                }

                float lumRange = maxLum - minLum;
                bool hasRange = lumRange > 0.02f;

                // Pase 2: Mapear luminancia a base neutra de alta claridad [0.80f, 1.0f]
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color p = pixels[i];
                    float lum = 0.299f * p.r + 0.587f * p.g + 0.114f * p.b;
                    float normalized = hasRange ? Mathf.InverseLerp(minLum, maxLum, lum) : lum;
                    float finalLum = Mathf.Lerp(0.80f, 1.0f, normalized);
                    pixels[i] = new Color(finalLum, finalLum, finalLum, p.a);
                }

                readableTex.SetPixels(pixels);
                readableTex.Apply();
                readableTex.name = sourceTex.name + "_NeutralBase";

                Sprite neutralSprite = Sprite.Create(
                    readableTex,
                    new Rect(0, 0, width, height),
                    new Vector2(0.5f, 0.5f),
                    sourceSprite.pixelsPerUnit > 0 ? sourceSprite.pixelsPerUnit : 100f
                );
                neutralSprite.name = sourceSprite.name + "_NeutralSky";

                cachedSourceSprite = sourceSprite;
                cachedNeutralSky = neutralSprite;
                return cachedNeutralSky;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[AtmosphericTextureUtility] No se pudo neutralizar textura en memoria ({ex.Message}). Usando sprite original.");
                return sourceSprite;
            }
        }

        public static void ClearCache()
        {
            if (cachedNeutralSky != null && cachedNeutralSky.texture != null)
            {
                if (Application.isPlaying)
                    Object.Destroy(cachedNeutralSky.texture);
                else
                    Object.DestroyImmediate(cachedNeutralSky.texture);
            }
            cachedNeutralSky = null;
            cachedSourceSprite = null;
        }
    }
}
