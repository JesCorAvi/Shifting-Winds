using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador auxiliar para utilidades visuales dinámicas del dirigible:
    /// - Hélice de motor con aspas de latón/madera y disco de movimiento.
    /// - Estelas cinemáticas de viento aerodinámicas.
    /// Las nubes procedurales placeholder han sido retiradas en favor de los sprites artísticos reales del Gestor Global de Assets.
    /// </summary>
    public static class CloudSpriteGenerator
    {
        private static Sprite windStreamer;
        private static Sprite propeller;

        public static Sprite WindStreamer => windStreamer ?? (windStreamer = CreateWindStreamer());
        public static Sprite Propeller => propeller ?? (propeller = CreatePropellerSprite(140));
        public static Sprite WindStreak => WindStreamer;

        private static Sprite CreateWindStreamer()
        {
            int w = 220, h = 10;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] cols = new Color32[w * h];
            float midY = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                float dy = 1f - Mathf.Abs((y - midY) / midY);
                for (int x = 0; x < w; x++)
                {
                    float tx = (float)x / w;
                    float alphaX = Mathf.Sin(tx * Mathf.PI);
                    byte a = (byte)(dy * alphaX * 215f);
                    cols[y * w + x] = new Color32(255, 255, 255, a);
                }
            }
            tex.SetPixels32(cols);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
        }

        private static Sprite CreatePropellerSprite(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] cols = new Color32[size * size];
            Color32 clear = new Color32(235, 190, 110, 0);
            for (int i = 0; i < cols.Length; i++) cols[i] = clear;

            int cx = size / 2, cy = size / 2;
            float discR = size * 0.5f - 4f;

            // 1. Disco sutil de desenfoque de giro (motion blur)
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d < discR)
                    {
                        float t = d / discR;
                        byte a = (byte)((1f - Mathf.Pow(t, 1.8f)) * 48f);
                        cols[y * size + x] = new Color32(255, 230, 175, a);
                    }
                }
            }

            // 2. Aspas de latón/madera
            int bladeLen = (int)(size * 0.44f);
            int bladeW = (int)(size * 0.12f);

            for (int y = cy - bladeLen; y <= cy + bladeLen; y++)
            {
                if (y == cy) continue;
                float normDist = Mathf.Abs((float)(y - cy) / bladeLen);
                int halfW = Mathf.Max(1, (int)(bladeW * Mathf.Sin(normDist * Mathf.PI)));

                for (int x = cx - halfW; x <= cx + halfW; x++)
                {
                    float taper = 1f - Mathf.Abs((float)(x - cx) / Mathf.Max(1, halfW));
                    byte r = (byte)(190 + taper * 55);
                    byte g = (byte)(130 + taper * 45);
                    byte b = (byte)(55 + taper * 30);
                    cols[y * size + x] = new Color32(r, g, b, 245);
                }
            }

            // 3. Eje central (buje)
            int hubR = (int)(size * 0.10f);
            for (int y = cy - hubR; y <= cy + hubR; y++)
            {
                for (int x = cx - hubR; x <= cx + hubR; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d <= hubR)
                    {
                        float normD = d / hubR;
                        byte c = (byte)(235 - normD * 75);
                        cols[y * size + x] = new Color32(c, (byte)(c * 0.85f), (byte)(c * 0.45f), 255);
                    }
                }
            }

            tex.SetPixels32(cols);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        public static void ClearCache()
        {
            if (windStreamer != null) { if (windStreamer.texture != null) Object.DestroyImmediate(windStreamer.texture); Object.DestroyImmediate(windStreamer); windStreamer = null; }
            if (propeller != null) { if (propeller.texture != null) Object.DestroyImmediate(propeller.texture); Object.DestroyImmediate(propeller); propeller = null; }
        }
    }
}
