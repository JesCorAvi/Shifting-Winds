using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private Texture2D cachedContactShadowTexture;
        private Texture2D cachedTopScrimTexture;
        private Texture2D cachedBottomScrimTexture;

        private void EnsureTopScrimTexture()
        {
            if (cachedTopScrimTexture != null)
                return;

            const int w = 2;
            const int h = 48;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color32[] pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1); // 0 = bottom, 1 = top
                byte alpha = (byte)Mathf.RoundToInt(Mathf.SmoothStep(0f, 1f, ny) * 184f);
                for (int x = 0; x < w; x++)
                    pixels[y * w + x] = new Color32(10, 8, 6, alpha);
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            cachedTopScrimTexture = tex;
        }

        private void EnsureBottomScrimTexture()
        {
            if (cachedBottomScrimTexture != null)
                return;

            const int w = 64;
            const int h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color32[] pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1); // 0 = bottom, 1 = top
                float vFade = Mathf.Pow(1f - ny, 1.35f);
                float baseBottom = 0.28f * (1f - Mathf.SmoothStep(0f, 0.55f, ny));
                for (int x = 0; x < w; x++)
                {
                    float nx = x / (float)(w - 1); // 0 = left, 1 = right
                    float rightWeight = Mathf.SmoothStep(0.38f, 0.62f, nx) * 0.90f;
                    float leftCorner = (1f - Mathf.SmoothStep(0.06f, 0.24f, nx)) * 0.68f;
                    float a = Mathf.Clamp01(vFade * Mathf.Max(baseBottom, Mathf.Max(rightWeight, leftCorner)));
                    pixels[y * w + x] = new Color32(10, 8, 6, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            cachedBottomScrimTexture = tex;
        }

        private void EnsureVignetteTexture()
        {
            if (cachedVignetteTexture != null)
                return;

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x / (float)(size - 1)) * 2f - 1f;
                    float dist = Mathf.Sqrt(nx * nx * 0.72f + ny * ny * 1.15f);
                    float edge = Mathf.SmoothStep(0.32f, 1.18f, dist);
                    byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(edge) * 215f);
                    pixels[y * size + x] = new Color32(10, 7, 5, alpha);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            cachedVignetteTexture = tex;
        }

        private void EnsureContactShadowTexture()
        {
            if (cachedContactShadowTexture != null)
                return;

            const int w = 64;
            const int h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color32[] pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = (y / (float)(h - 1)) * 2f - 1f;
                for (int x = 0; x < w; x++)
                {
                    float nx = (x / (float)(w - 1)) * 2f - 1f;
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);
                    float falloff = 1f - Mathf.SmoothStep(0.18f, 1.0f, dist);
                    byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(falloff * falloff) * 185f);
                    pixels[y * w + x] = new Color32(8, 5, 3, alpha);
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            cachedContactShadowTexture = tex;
        }

        private void BuildAmbientParticles(BiomeCategory biome)
        {
            cinematicParticles.Clear();
            if (expeditionParticlesLayer == null)
                return;

            expeditionParticlesLayer.Clear();

            Color particleColor;
            float baseVx;
            float baseVy;
            float minSize;
            float maxSize;
            int count = 12;

            switch (biome)
            {
                case BiomeCategory.Forest:
                    particleColor = new Color(0.84f, 0.96f, 0.56f, 0.72f);
                    baseVx = 16f; baseVy = -10f; minSize = 4f; maxSize = 8f;
                    break;
                case BiomeCategory.DenseForest:
                    particleColor = new Color(0.68f, 0.85f, 0.76f, 0.42f);
                    baseVx = 10f; baseVy = -6f; minSize = 5f; maxSize = 10f;
                    break;
                case BiomeCategory.Desert:
                case BiomeCategory.NomadSettlement:
                    particleColor = new Color(0.95f, 0.80f, 0.52f, 0.55f);
                    baseVx = 58f; baseVy = 8f; minSize = 3f; maxSize = 6f;
                    break;
                case BiomeCategory.Ocean:
                    particleColor = new Color(0.86f, 0.96f, 1.0f, 0.62f);
                    baseVx = 42f; baseVy = -14f; minSize = 3f; maxSize = 6f;
                    break;
                case BiomeCategory.ThemePark:
                    particleColor = new Color(0.74f, 0.82f, 0.92f, 0.55f);
                    baseVx = -18f; baseVy = 180f; minSize = 2f; maxSize = 4f;
                    count = 16;
                    break;
                case BiomeCategory.RuinedCity:
                case BiomeCategory.Bunker:
                case BiomeCategory.CentralHub:
                    particleColor = new Color(0.82f, 0.78f, 0.72f, 0.48f);
                    baseVx = 20f; baseVy = -12f; minSize = 3f; maxSize = 7f;
                    break;
                default:
                    particleColor = new Color(0.96f, 0.88f, 0.68f, 0.55f);
                    baseVx = 18f; baseVy = -8f; minSize = 4f; maxSize = 7f;
                    break;
            }

            for (int i = 0; i < count; i++)
            {
                VisualElement el = new VisualElement();
                el.pickingMode = PickingMode.Ignore;
                float size = Random.Range(minSize, maxSize);
                el.style.position = Position.Absolute;
                el.style.width = size;
                el.style.height = biome == BiomeCategory.ThemePark ? size * 4.5f : size;
                el.style.borderTopLeftRadius = size;
                el.style.borderTopRightRadius = size;
                el.style.borderBottomLeftRadius = size;
                el.style.borderBottomRightRadius = size;
                el.style.backgroundColor = particleColor;

                float startX = Random.Range(0f, ReferenceWidth);
                float startY = Random.Range(0f, ReferenceHeight * 0.75f);
                el.style.left = startX;
                el.style.top = startY;
                expeditionParticlesLayer.Add(el);

                cinematicParticles.Add(new AmbientParticleVisual
                {
                    Element = el,
                    X = startX,
                    Y = startY,
                    Vx = baseVx * Random.Range(0.65f, 1.35f),
                    Vy = baseVy * Random.Range(0.65f, 1.35f),
                    Phase = Random.Range(0f, Mathf.PI * 2f),
                    BaseAlpha = particleColor.a * Random.Range(0.55f, 1f)
                });
            }
        }
    }
}
