using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador procedural de alta calidad para elementos atmosféricos y aeronáuticos:
    /// - Nubes volumétricas estilizadas con iluminación superior y sombreado periwinkle.
    /// - Estelas de viento aerodinámicas.
    /// - Hélice de motor con aspas de latón/madera y disco de movimiento.
    /// </summary>
    public static class CloudSpriteGenerator
    {
        private static Sprite largeCumulus;
        private static Sprite mediumCumulus;
        private static Sprite stratusDrift;
        private static Sprite wispyCirrus;
        private static Sprite windStreamer;
        private static Sprite propeller;

        public static Sprite LargeCumulus => largeCumulus ?? (largeCumulus = CreateLargeCumulus());
        public static Sprite MediumCumulus => mediumCumulus ?? (mediumCumulus = CreateMediumCumulus());
        public static Sprite StratusDrift => stratusDrift ?? (stratusDrift = CreateStratusDrift());
        public static Sprite WispyCirrus => wispyCirrus ?? (wispyCirrus = CreateWispyCirrus());
        public static Sprite WindStreamer => windStreamer ?? (windStreamer = CreateWindStreamer());
        public static Sprite Propeller => propeller ?? (propeller = CreatePropellerSprite(140));

        // Alias complementarios para código de interfaz y ambiente
        public static Sprite LargeCloud => LargeCumulus;
        public static Sprite PuffyCloud => MediumCumulus;
        public static Sprite StratusCloud => StratusDrift;
        public static Sprite WispyCloud => WispyCirrus;
        public static Sprite WindStreak => WindStreamer;

        private static Sprite CreateLargeCumulus()
        {
            Vector3[] billows = new Vector3[]
            {
                new Vector3(0.18f, 0.65f, 0.28f),
                new Vector3(0.28f, 0.55f, 0.35f),
                new Vector3(0.42f, 0.44f, 0.42f),
                new Vector3(0.58f, 0.42f, 0.45f),
                new Vector3(0.72f, 0.50f, 0.38f),
                new Vector3(0.84f, 0.62f, 0.28f),
                new Vector3(0.35f, 0.68f, 0.30f),
                new Vector3(0.50f, 0.66f, 0.32f),
                new Vector3(0.65f, 0.66f, 0.30f)
            };
            return GenerateVolumetricCloud(360, 150, billows);
        }

        private static Sprite CreateMediumCumulus()
        {
            Vector3[] billows = new Vector3[]
            {
                new Vector3(0.20f, 0.62f, 0.32f),
                new Vector3(0.38f, 0.48f, 0.40f),
                new Vector3(0.58f, 0.46f, 0.42f),
                new Vector3(0.76f, 0.52f, 0.36f),
                new Vector3(0.86f, 0.68f, 0.24f),
                new Vector3(0.48f, 0.64f, 0.30f)
            };
            return GenerateVolumetricCloud(260, 110, billows);
        }

        private static Sprite CreateStratusDrift()
        {
            Vector3[] billows = new Vector3[]
            {
                new Vector3(0.15f, 0.55f, 0.32f),
                new Vector3(0.30f, 0.48f, 0.38f),
                new Vector3(0.48f, 0.46f, 0.40f),
                new Vector3(0.68f, 0.48f, 0.38f),
                new Vector3(0.85f, 0.55f, 0.32f),
                new Vector3(0.38f, 0.58f, 0.32f),
                new Vector3(0.58f, 0.58f, 0.34f)
            };
            return GenerateVolumetricCloud(340, 80, billows);
        }

        private static Sprite CreateWispyCirrus()
        {
            Vector3[] billows = new Vector3[]
            {
                new Vector3(0.22f, 0.55f, 0.32f),
                new Vector3(0.48f, 0.48f, 0.38f),
                new Vector3(0.75f, 0.52f, 0.34f),
                new Vector3(0.38f, 0.58f, 0.28f)
            };
            return GenerateVolumetricCloud(200, 50, billows);
        }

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
            Color32 clear = new Color32(0, 0, 0, 0);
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
                float t = Mathf.Abs(y - cy) / (float)bladeLen;
                int hw = (int)(Mathf.Sin(t * Mathf.PI) * bladeW);
                for (int x = cx - hw; x <= cx + hw; x++)
                {
                    float edge = Mathf.Abs(x - cx) / (float)Mathf.Max(1, hw);
                    byte r = (byte)(225 * (1f - edge) + 160 * edge);
                    byte g = (byte)(175 * (1f - edge) + 110 * edge);
                    byte b = (byte)(35 * (1f - edge) + 20 * edge);
                    cols[y * size + x] = new Color32(r, g, b, 250);
                }
            }

            // 3. Cono / Tapa de buje central (esfera con brillo especular)
            int hubR = (int)(size * 0.14f);
            for (int y = cy - hubR; y <= cy + hubR; y++)
            {
                for (int x = cx - hubR; x <= cx + hubR; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d <= hubR)
                    {
                        float dHl = Mathf.Sqrt((x - (cx - 3)) * (x - (cx - 3)) + (y - (cy - 3)) * (y - (cy - 3))) / (hubR * 1.2f);
                        float tHl = Mathf.Clamp01(1f - dHl);
                        byte r = (byte)(200 + tHl * 55);
                        byte g = (byte)(140 + tHl * 105);
                        byte b = (byte)(20 + tHl * 180);
                        cols[y * size + x] = new Color32(r, g, b, 255);
                    }
                }
            }

            tex.SetPixels32(cols);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite GenerateVolumetricCloud(int w, int h, Vector3[] billows)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] cols = new Color32[w * h];
            float[] density = new float[w * h];
            float[] shadeMap = new float[w * h];

            for (int b = 0; b < billows.Length; b++)
            {
                int bx = (int)(w * billows[b].x);
                int by = (int)(h * billows[b].y);
                int br = (int)(h * billows[b].z);

                int yMin = Mathf.Max(0, by - br);
                int yMax = Mathf.Min(h - 1, by + br);
                int xMin = Mathf.Max(0, bx - br);
                int xMax = Mathf.Min(w - 1, bx + br);

                for (int y = yMin; y <= yMax; y++)
                {
                    int row = y * w;
                    for (int x = xMin; x <= xMax; x++)
                    {
                        float d = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
                        if (d < br)
                        {
                            float falloff = 1f - Mathf.Pow(d / br, 1.6f);
                            if (falloff > density[row + x])
                                density[row + x] = falloff;

                            float localShade = (y - (by - br * 0.35f)) / (br * 1.35f);
                            if (localShade > shadeMap[row + x])
                                shadeMap[row + x] = localShade;
                        }
                    }
                }
            }

            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    float d = density[row + x];
                    if (d > 0.05f)
                    {
                        float alpha = Mathf.Clamp01((d - 0.05f) / 0.15f);
                        float s = Mathf.Clamp01(shadeMap[row + x]);

                        byte r = (byte)(255 * (1f - s * 0.08f));
                        byte g = (byte)(255 * (1f - s * 0.14f));
                        byte b = (byte)(255 * (1f - s * 0.20f));
                        byte a = (byte)(alpha * 242f);
                        cols[row + x] = new Color32(r, g, b, a);
                    }
                    else
                    {
                        cols[row + x] = new Color32(0, 0, 0, 0);
                    }
                }
            }

            tex.SetPixels32(cols);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
        }

        public static void ClearCache()
        {
            if (largeCumulus != null) { if (largeCumulus.texture != null) Object.DestroyImmediate(largeCumulus.texture); Object.DestroyImmediate(largeCumulus); largeCumulus = null; }
            if (mediumCumulus != null) { if (mediumCumulus.texture != null) Object.DestroyImmediate(mediumCumulus.texture); Object.DestroyImmediate(mediumCumulus); mediumCumulus = null; }
            if (stratusDrift != null) { if (stratusDrift.texture != null) Object.DestroyImmediate(stratusDrift.texture); Object.DestroyImmediate(stratusDrift); stratusDrift = null; }
            if (wispyCirrus != null) { if (wispyCirrus.texture != null) Object.DestroyImmediate(wispyCirrus.texture); Object.DestroyImmediate(wispyCirrus); wispyCirrus = null; }
            if (windStreamer != null) { if (windStreamer.texture != null) Object.DestroyImmediate(windStreamer.texture); Object.DestroyImmediate(windStreamer); windStreamer = null; }
            if (propeller != null) { if (propeller.texture != null) Object.DestroyImmediate(propeller.texture); Object.DestroyImmediate(propeller); propeller = null; }
        }
    }
}
