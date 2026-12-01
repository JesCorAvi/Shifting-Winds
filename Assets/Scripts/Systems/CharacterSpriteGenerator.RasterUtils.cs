using UnityEngine;

namespace ShiftingWinds
{
    public static partial class CharacterSpriteGenerator
    {
        // =========================================================================
        // UTILIDADES DE PÍXELES Y BLITTING
        // =========================================================================

        private static void SetPixelSafe(Color32[] px, int width, int height, int x, int y, Color32 color)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                px[y * width + x] = color;
            }
        }

        private static byte GetPixelAlpha(Color32[] px, int width, int height, int x, int y)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
                return px[y * width + x].a;
            return 0;
        }

        private static void BlendPixel(Color32[] px, int width, int height, int x, int y, Color32 color)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                float srcA = color.a / 255f;
                if (srcA <= 0.001f) return;

                Color32 dest = px[y * width + x];
                float dstA = dest.a / 255f;
                float outA = srcA + dstA * (1f - srcA);
                if (outA <= 0.001f)
                {
                    px[y * width + x] = new Color32(0, 0, 0, 0);
                    return;
                }

                float r = (color.r * srcA + dest.r * dstA * (1f - srcA)) / outA;
                float g = (color.g * srcA + dest.g * dstA * (1f - srcA)) / outA;
                float b = (color.b * srcA + dest.b * dstA * (1f - srcA)) / outA;
                px[y * width + x] = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt(r), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(g), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(b), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(outA * 255f), 0, 255)
                );
            }
        }

        private static Color32 MultiplyColor(Color32 c, float factor)
        {
            return new Color32(
                (byte)Mathf.Clamp(c.r * factor, 0f, 255f),
                (byte)Mathf.Clamp(c.g * factor, 0f, 255f),
                (byte)Mathf.Clamp(c.b * factor, 0f, 255f),
                c.a
            );
        }

        private static Color32 LerpColor(Color32 a, Color32 b, float t)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.Lerp(a.r, b.r, t), 0f, 255f),
                (byte)Mathf.Clamp(Mathf.Lerp(a.g, b.g, t), 0f, 255f),
                (byte)Mathf.Clamp(Mathf.Lerp(a.b, b.b, t), 0f, 255f),
                (byte)Mathf.Clamp(Mathf.Lerp(a.a, b.a, t), 0f, 255f)
            );
        }

        private static Color[] GetSpritePixelsSafe(Sprite sprite, out int sw, out int sh)
        {
            sw = 0;
            sh = 0;
            if (sprite == null) return null;

            Texture2D tex = sprite.texture;
            if (tex == null) return null;

            Rect rect = sprite.rect;
            int sx = Mathf.Clamp((int)rect.x, 0, tex.width);
            int sy = Mathf.Clamp((int)rect.y, 0, tex.height);
            sw = Mathf.Clamp((int)rect.width, 1, tex.width - sx);
            sh = Mathf.Clamp((int)rect.height, 1, tex.height - sy);

            if (tex.isReadable)
            {
                try
                {
                    return tex.GetPixels(sx, sy, sw, sh);
                }
                catch
                {
                    // Fallback to RenderTexture si falla GetPixels
                }
            }

            RenderTexture rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
            RenderTexture prev = RenderTexture.active;
            try
            {
                Graphics.Blit(tex, rt);
                RenderTexture.active = rt;
                Texture2D readableCopy = new Texture2D(sw, sh, TextureFormat.RGBA32, false);
                readableCopy.ReadPixels(new Rect(sx, sy, sw, sh), 0, 0);
                readableCopy.Apply();
                Color[] pixels = readableCopy.GetPixels();
                Object.DestroyImmediate(readableCopy);
                return pixels;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[CharacterSpriteGenerator] No se pudieron leer píxeles de {sprite.name}: {ex.Message}");
                return null;
            }
            finally
            {
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        private static Color SampleArea(Color[] src, int sw, int sh, float u0, float v0, float u1, float v1)
        {
            int x0 = Mathf.Clamp((int)u0, 0, sw - 1);
            int x1 = Mathf.Clamp((int)Mathf.Ceil(u1), x0 + 1, sw);
            int y0 = Mathf.Clamp((int)v0, 0, sh - 1);
            int y1 = Mathf.Clamp((int)Mathf.Ceil(v1), y0 + 1, sh);

            if (x1 - x0 == 1 && y1 - y0 == 1)
            {
                return src[y0 * sw + x0];
            }

            float totalWeight = 0f;
            float r = 0f, g = 0f, b = 0f, a = 0f;

            for (int y = y0; y < y1; y++)
            {
                float wy = 1f;
                if (y < v0) wy -= (v0 - y);
                if (y + 1 > v1) wy -= (y + 1 - v1);
                wy = Mathf.Clamp01(wy);

                for (int x = x0; x < x1; x++)
                {
                    float wx = 1f;
                    if (x < u0) wx -= (u0 - x);
                    if (x + 1 > u1) wx -= (x + 1 - u1);
                    wx = Mathf.Clamp01(wx);

                    float w = wx * wy;
                    if (w <= 0.001f) continue;

                    Color c = src[y * sw + x];
                    float alpha = c.a;
                    r += c.r * alpha * w;
                    g += c.g * alpha * w;
                    b += c.b * alpha * w;
                    a += alpha * w;
                    totalWeight += w;
                }
            }

            if (totalWeight <= 0.0001f || a <= 0.0001f)
                return Color.clear;

            return new Color(r / a, g / a, b / a, a / totalWeight);
        }

        /// <summary>
        /// Variante de <see cref="SampleArea(Color[],int,int,float,float,float,float)"/> para búferes
        /// Color32 (4 bytes por píxel). Evita el Color[] de 16 bytes por píxel que en WebGL puede
        /// consumir cientos de MB en un solo frame antes de que el GC llegue a ejecutarse.
        /// </summary>
        private static Color SampleArea(Color32[] src, int sw, int sh, float u0, float v0, float u1, float v1)
        {
            int x0 = Mathf.Clamp((int)u0, 0, sw - 1);
            int x1 = Mathf.Clamp((int)Mathf.Ceil(u1), x0 + 1, sw);
            int y0 = Mathf.Clamp((int)v0, 0, sh - 1);
            int y1 = Mathf.Clamp((int)Mathf.Ceil(v1), y0 + 1, sh);

            if (x1 - x0 == 1 && y1 - y0 == 1)
            {
                Color32 single = src[y0 * sw + x0];
                return single;
            }

            float totalWeight = 0f;
            float r = 0f, g = 0f, b = 0f, a = 0f;

            for (int y = y0; y < y1; y++)
            {
                float wy = 1f;
                if (y < v0) wy -= (v0 - y);
                if (y + 1 > v1) wy -= (y + 1 - v1);
                wy = Mathf.Clamp01(wy);

                for (int x = x0; x < x1; x++)
                {
                    float wx = 1f;
                    if (x < u0) wx -= (u0 - x);
                    if (x + 1 > u1) wx -= (x + 1 - u1);
                    wx = Mathf.Clamp01(wx);

                    float w = wx * wy;
                    if (w <= 0.001f) continue;

                    Color32 raw = src[y * sw + x];
                    float alpha = raw.a / 255f;
                    r += (raw.r / 255f) * alpha * w;
                    g += (raw.g / 255f) * alpha * w;
                    b += (raw.b / 255f) * alpha * w;
                    a += alpha * w;
                    totalWeight += w;
                }
            }

            if (totalWeight <= 0.0001f || a <= 0.0001f)
                return Color.clear;

            return new Color(r / a, g / a, b / a, a / totalWeight);
        }

        private static bool BlitSprite(Color32[] dest, int destW, int destH, Sprite srcSprite, Color tint, bool preserveAspect = true, bool alignBottom = true)
        {
            if (srcSprite == null)
                return false;

            try
            {
                Color[] srcPixels = GetSpritePixelsSafe(srcSprite, out int sw, out int sh);
                if (srcPixels == null || srcPixels.Length == 0 || sw <= 0 || sh <= 0)
                    return false;

                if (!preserveAspect)
                {
                    for (int y = 0; y < destH; y++)
                    {
                        float v0 = (float)y / destH * sh;
                        float v1 = (float)(y + 1) / destH * sh;
                        for (int x = 0; x < destW; x++)
                        {
                            float u0 = (float)x / destW * sw;
                            float u1 = (float)(x + 1) / destW * sw;
                            Color c = SampleArea(srcPixels, sw, sh, u0, v0, u1, v1) * tint;
                            if (c.a > 0.005f)
                            {
                                BlendPixel(dest, destW, destH, x, y, (Color32)c);
                            }
                        }
                    }
                }
                else
                {
                    // Si el sprite es alto (cuerpo entero) y se está dibujando en un marco cuadrado (como un busto o retrato),
                    // encuadrar la cabeza y el torso superior (los primeros ~55% superiores de la altura).
                    bool isBustCropping = !alignBottom && destW == destH && sh > sw * 1.12f;

                    float effectiveSw = sw;
                    float effectiveSh = isBustCropping ? sh * 0.55f : sh;
                    float vBase = isBustCropping ? sh * 0.45f : 0f;

                    float scale = Mathf.Min((float)destW / effectiveSw, (float)destH / effectiveSh);
                    if (alignBottom)
                    {
                        // Para token en nave: escalar al 88% de la altura para alinearse con la escala de la nave
                        scale = Mathf.Min((float)destW * 0.90f / effectiveSw, (float)destH * 0.88f / effectiveSh);
                    }

                    int drawW = Mathf.Max(1, Mathf.RoundToInt(effectiveSw * scale));
                    int drawH = Mathf.Max(1, Mathf.RoundToInt(effectiveSh * scale));
                    int offsetX = (destW - drawW) / 2;
                    int offsetY = alignBottom ? Mathf.RoundToInt(destH * 0.03f) : (destH - drawH) / 2;

                    for (int dy = 0; dy < drawH; dy++)
                    {
                        int y = offsetY + dy;
                        if (y < 0 || y >= destH) continue;
                        float v0 = vBase + (float)dy / drawH * effectiveSh;
                        float v1 = vBase + (float)(dy + 1) / drawH * effectiveSh;

                        for (int dx = 0; dx < drawW; dx++)
                        {
                            int x = offsetX + dx;
                            if (x < 0 || x >= destW) continue;
                            float u0 = (float)dx / drawW * effectiveSw;
                            float u1 = (float)(dx + 1) / drawW * effectiveSw;

                            Color c = SampleArea(srcPixels, sw, sh, u0, v0, u1, v1) * tint;
                            if (c.a > 0.005f)
                            {
                                BlendPixel(dest, destW, destH, x, y, (Color32)c);
                            }
                        }
                    }
                }
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[CharacterSpriteGenerator] Error al blittear sprite {srcSprite.name}: {ex.Message}");
                return false;
            }
        }
    }
}
