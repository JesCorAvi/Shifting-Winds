using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador procedimental de sprites y texturas en memoria para la caza con arpón.
    /// Crea el arpón táctico (64x16 px), los fotogramas de animación del pez aéreo (128x64 px)
    /// incluida su variante herida, y los efectos visuales de partículas (salpicaduras, anillos, destellos).
    /// Todas las texturas se almacenan en caché estática sin alocaciones por fotograma.
    /// </summary>
    public static class HarpoonSpriteGenerator
    {
        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite HarpoonSprite => GetOrCreate("harpoon_tactical", 64, 16, DrawHarpoon);
        public static Sprite FishFrame0 => GetOrCreate("sky_fish_f0", 128, 64, (tex) => DrawSkyFish(tex, 0, false));
        public static Sprite FishFrame1 => GetOrCreate("sky_fish_f1", 128, 64, (tex) => DrawSkyFish(tex, 1, false));
        public static Sprite FishFrame2 => GetOrCreate("sky_fish_f2", 128, 64, (tex) => DrawSkyFish(tex, 2, false));
        public static Sprite FishWounded => GetOrCreate("sky_fish_wounded", 128, 64, (tex) => DrawSkyFish(tex, 1, true));
        public static Sprite SplashRing => GetOrCreate("splash_ring", 32, 32, DrawSplashRing);
        public static Sprite ImpactStarburst => GetOrCreate("impact_starburst", 24, 24, DrawImpactStarburst);
        public static Sprite DropletParticle => GetOrCreate("droplet_particle", 16, 16, DrawDroplet);

        public static Sprite GetFishFrame(int frame, bool wounded)
        {
            if (wounded) return FishWounded;
            switch (frame % 3)
            {
                case 1: return FishFrame1;
                case 2: return FishFrame2;
                default: return FishFrame0;
            }
        }

        private static Sprite GetOrCreate(string key, int w, int h, System.Action<Texture2D> painter)
        {
            if (cache.TryGetValue(key, out Sprite s) && s != null)
                return s;

            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            // Fondo transparente inicial
            Color[] clear = new Color[w * h];
            for (int i = 0; i < clear.Length; i++) clear[i] = Color.clear;
            tex.SetPixels(clear);

            painter(tex);
            tex.Apply(false, true);

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            cache[key] = sprite;
            return sprite;
        }

        private static void DrawHarpoon(Texture2D tex)
        {
            int w = tex.width;
            int h = tex.height;
            int cy = h / 2;

            Color woodShaft = new Color(0.36f, 0.24f, 0.14f, 1f);
            Color woodHighlight = new Color(0.48f, 0.33f, 0.20f, 1f);
            Color steelTip = new Color(0.88f, 0.92f, 0.96f, 1f);
            Color steelDark = new Color(0.45f, 0.52f, 0.60f, 1f);
            Color brassRing = new Color(0.92f, 0.75f, 0.22f, 1f);
            Color outline = new Color(0.12f, 0.10f, 0.08f, 0.9f);

            // 1. Anilla de amarre trasera (X: 1 a 6)
            for (int x = 1; x <= 6; x++)
            {
                for (int y = cy - 4; y <= cy + 4; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(3.5f, cy));
                    if (d <= 3.8f && d >= 1.6f)
                        tex.SetPixel(x, y, brassRing);
                    else if (Mathf.Abs(d - 4f) < 0.8f)
                        tex.SetPixel(x, y, outline);
                }
            }

            // 2. Asta de madera (X: 6 a 44)
            for (int x = 6; x <= 44; x++)
            {
                for (int y = cy - 2; y <= cy + 2; y++)
                {
                    Color col = (y == cy + 1) ? woodHighlight : woodShaft;
                    if (y == cy - 2 || y == cy + 2) col = outline;
                    tex.SetPixel(x, y, col);
                }
            }

            // 3. Casquillo metálico de sujeción (X: 42 a 47)
            for (int x = 42; x <= 47; x++)
            {
                for (int y = cy - 3; y <= cy + 3; y++)
                {
                    Color col = (y == cy + 2) ? steelTip : steelDark;
                    if (y == cy - 3 || y == cy + 3) col = outline;
                    tex.SetPixel(x, y, col);
                }
            }

            // 4. Punta metálica con barbas (X: 46 a 62)
            for (int x = 46; x <= 62; x++)
            {
                float progress = (x - 46f) / 16f; // 0 en base, 1 en punta
                int halfThick = Mathf.RoundToInt(Mathf.Lerp(6f, 0f, progress));

                // Barbas retráctiles laterales en la base
                if (x >= 46 && x <= 50)
                    halfThick += (50 - x);

                for (int y = cy - halfThick; y <= cy + halfThick; y++)
                {
                    Color c = (y > cy) ? steelTip : steelDark;
                    if (Mathf.Abs(y - cy) == halfThick) c = outline;
                    tex.SetPixel(x, y, c);
                }
            }

            // Punta afilada extrema
            tex.SetPixel(63, cy, steelTip);
        }

        private static void DrawSkyFish(Texture2D tex, int frame, bool wounded)
        {
            int w = tex.width;
            int h = tex.height;
            int cx = w / 2;
            int cy = h / 2;

            Color bodyBase = wounded ? new Color(0.25f, 0.35f, 0.45f, 1f) : new Color(0.12f, 0.45f, 0.65f, 1f);
            Color bodyBelly = wounded ? new Color(0.70f, 0.60f, 0.65f, 1f) : new Color(0.72f, 0.88f, 0.94f, 1f);
            Color finColor = wounded ? new Color(0.65f, 0.30f, 0.35f, 0.85f) : new Color(0.20f, 0.75f, 0.82f, 0.85f);
            Color bloodColor = new Color(0.85f, 0.18f, 0.22f, 0.95f);
            Color eyeColor = wounded ? new Color(0.95f, 0.30f, 0.20f, 1f) : new Color(1.0f, 0.85f, 0.20f, 1f);
            Color outline = new Color(0.06f, 0.15f, 0.22f, 0.9f);

            float finOffset = (frame == 1) ? 5f : ((frame == 2) ? -5f : 0f);

            // Cuerpo fusiforme aerodinámico
            for (int x = 12; x < w - 12; x++)
            {
                float normX = (x - 12f) / (w - 24f); // 0 a 1
                float bodyHalfH = Mathf.Sin(normX * Mathf.PI) * 20f;
                float bodyCenterY = cy + Mathf.Sin(normX * Mathf.PI * 2f + (frame * 0.5f)) * 3f;

                for (int y = 0; y < h; y++)
                {
                    float distFromCenter = Mathf.Abs(y - bodyCenterY);
                    if (distFromCenter <= bodyHalfH)
                    {
                        Color c = (y < bodyCenterY) ? bodyBelly : bodyBase;

                        // Efecto de herida / sangrado en la variante herida
                        if (wounded && x >= cx - 10 && x <= cx + 8 && distFromCenter < 12f)
                        {
                            c = Color.Lerp(c, bloodColor, 0.75f);
                        }

                        if (Mathf.Abs(distFromCenter - bodyHalfH) < 1.2f)
                            c = outline;

                        tex.SetPixel(x, y, c);
                    }
                }
            }

            // Aletas pectorales y caudales
            for (int x = 20; x <= 45; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float finYTop = cy + 14f + finOffset + (x - 20) * 0.4f;
                    float finYBot = cy - 14f - finOffset - (x - 20) * 0.4f;

                    if (Mathf.Abs(y - finYTop) < 3f || Mathf.Abs(y - finYBot) < 3f)
                    {
                        if (tex.GetPixel(x, y).a < 0.1f)
                            tex.SetPixel(x, y, finColor);
                    }
                }
            }

            // Ojo luminoso (X: 104, Y: cy + 4)
            int eyeX = w - 24;
            int eyeY = cy + 4;
            for (int ex = eyeX - 2; ex <= eyeX + 2; ex++)
            {
                for (int ey = eyeY - 2; ey <= eyeY + 2; ey++)
                {
                    float ed = Vector2.Distance(new Vector2(ex, ey), new Vector2(eyeX, eyeY));
                    if (ed <= 2.2f)
                        tex.SetPixel(ex, ey, eyeColor);
                    if (ed <= 1f)
                        tex.SetPixel(ex, ey, Color.white);
                }
            }

            // Púa clavada visible si está herido
            if (wounded)
            {
                for (int i = -3; i <= 3; i++)
                {
                    tex.SetPixel(cx + i, cy + 10 + i * 2, new Color(0.85f, 0.88f, 0.92f, 1f));
                    tex.SetPixel(cx + i + 1, cy + 10 + i * 2, new Color(0.2f, 0.2f, 0.2f, 0.8f));
                }
            }
        }

        private static void DrawSplashRing(Texture2D tex)
        {
            int w = tex.width;
            int h = tex.height;
            Vector2 c = new Vector2(w * 0.5f, h * 0.5f);
            Color ringColor = new Color(0.85f, 0.94f, 1f, 0.9f);

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), c);
                    // Anillo suave entre radios 9 y 14
                    if (d >= 8f && d <= 15f)
                    {
                        float alpha = 1f - Mathf.Abs(d - 11.5f) / 3.5f;
                        tex.SetPixel(x, y, new Color(ringColor.r, ringColor.g, ringColor.b, ringColor.a * alpha));
                    }
                }
            }
        }

        private static void DrawImpactStarburst(Texture2D tex)
        {
            int w = tex.width;
            int h = tex.height;
            int cx = w / 2;
            int cy = h / 2;
            Color star = new Color(1f, 0.95f, 0.75f, 1f);
            Color spark = new Color(1f, 0.65f, 0.20f, 0.85f);

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    int dx = Mathf.Abs(x - cx);
                    int dy = Mathf.Abs(y - cy);

                    // Cruz de 4 puntas afiladas
                    if ((dx <= 1 && dy <= 10) || (dy <= 1 && dx <= 10))
                    {
                        float t = 1f - Mathf.Max(dx, dy) / 10f;
                        tex.SetPixel(x, y, Color.Lerp(spark, star, t));
                    }
                    // Destellos diagonales cortos
                    else if (Mathf.Abs(dx - dy) <= 1 && dx <= 5)
                    {
                        tex.SetPixel(x, y, spark);
                    }
                }
            }
        }

        private static void DrawDroplet(Texture2D tex)
        {
            int w = tex.width;
            int h = tex.height;
            Vector2 c = new Vector2(w * 0.5f, h * 0.5f);
            Color drop = new Color(0.80f, 0.92f, 1.0f, 0.85f);

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), c);
                    if (d <= 6f)
                    {
                        float a = 1f - (d / 6f);
                        tex.SetPixel(x, y, new Color(drop.r, drop.g, drop.b, a * drop.a));
                    }
                }
            }
        }
    }
}
