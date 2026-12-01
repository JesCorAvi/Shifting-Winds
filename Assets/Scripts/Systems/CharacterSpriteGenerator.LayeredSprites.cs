using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public static partial class CharacterSpriteGenerator
    {
        private struct CachedLayerBuffer
        {
            public int Width;
            public int Height;
            public Color32[] Pixels;
            public float RefLuminance;
        }

        private static readonly Dictionary<long, CachedLayerBuffer> layerBufferCache = new Dictionary<long, CachedLayerBuffer>();
        private static readonly Queue<long> layerCacheOrder = new Queue<long>();
        private static Color32[] livePortraitPixels;
        private static Color32[] liveTokenPixels;

        // Normalized crop regions for the 4960x3507 aligned canvas in Assets/Sprites/Personajes
        // Portrait (1600x1600): x=[1615..3215], y_topdown=[95..1695]
        private const float PortraitUMin = 1615f / 4960f;
        private const float PortraitUMax = 3215f / 4960f;
        private const float PortraitVMin = (3507f - 1695f) / 3507f;
        private const float PortraitVMax = (3507f - 95f) / 3507f;

        // FullBody (1420x2455, aspect ~0.578): x=[1720..3140], y_topdown=[90..2545]
        private const float FullBodyUMin = 1720f / 4960f;
        private const float FullBodyUMax = 3140f / 4960f;
        private const float FullBodyVMin = (3507f - 2545f) / 3507f;
        private const float FullBodyVMax = (3507f - 90f) / 3507f;

        public const int LayeredPortraitSize = 256;
        public const int LayeredTokenWidth = 148;
        public const int LayeredTokenHeight = 256;

        // Tope de lectura por capa. El retrato final es 256x256 y el token 148x256, por lo que
        // leer el recorte a 512 px conserva detalle de sobra (2x de supersampling) mientras evita
        // búferes de varios MB por capa en el heap de WebGL.
        private const int MaxLayerReadSize = 512;

        public static CustomizationPartOption GetEyesOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.eyes == null || lib.eyes.Count == 0 || app == null)
                return null;
            if (app.eyesIndex >= 0 && app.eyesIndex < lib.eyes.Count && lib.eyes[app.eyesIndex].id == app.eyesId)
                return lib.eyes[app.eyesIndex];
            CustomizationPartOption found = lib.eyes.Find(e => e.id == app.eyesId);
            if (found != null) return found;
            return lib.eyes[Mathf.Clamp(app.eyesIndex, 0, lib.eyes.Count - 1)];
        }

        public static CustomizationPartOption GetEyebrowsOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.eyebrows == null || lib.eyebrows.Count == 0 || app == null)
                return null;
            if (app.eyebrowsIndex >= 0 && app.eyebrowsIndex < lib.eyebrows.Count && lib.eyebrows[app.eyebrowsIndex].id == app.eyebrowsId)
                return lib.eyebrows[app.eyebrowsIndex];
            CustomizationPartOption found = lib.eyebrows.Find(e => e.id == app.eyebrowsId);
            if (found != null) return found;
            return lib.eyebrows[Mathf.Clamp(app.eyebrowsIndex, 0, lib.eyebrows.Count - 1)];
        }

        public static CustomizationPartOption GetTopOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.topOutfits == null || lib.topOutfits.Count == 0 || app == null)
                return null;
            if (app.topIndex >= 0 && app.topIndex < lib.topOutfits.Count && lib.topOutfits[app.topIndex].id == app.topId)
                return lib.topOutfits[app.topIndex];
            CustomizationPartOption found = lib.topOutfits.Find(t => t.id == app.topId);
            if (found != null) return found;
            return lib.topOutfits[Mathf.Clamp(app.topIndex, 0, lib.topOutfits.Count - 1)];
        }

        public static CustomizationPartOption GetBottomOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.bottomOutfits == null || lib.bottomOutfits.Count == 0 || app == null)
                return null;
            if (app.bottomIndex >= 0 && app.bottomIndex < lib.bottomOutfits.Count && lib.bottomOutfits[app.bottomIndex].id == app.bottomId)
                return lib.bottomOutfits[app.bottomIndex];
            CustomizationPartOption found = lib.bottomOutfits.Find(b => b.id == app.bottomId);
            if (found != null) return found;
            return lib.bottomOutfits[Mathf.Clamp(app.bottomIndex, 0, lib.bottomOutfits.Count - 1)];
        }

        public static bool HasLayeredCharacterArt(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null) return false;
            CustomizationPartOption bodyOpt = GetBodyOption(lib, app);
            if (bodyOpt != null && (bodyOpt.portraitSprite != null || bodyOpt.fullBodySprite != null))
                return true;
            if (lib.eyes != null && lib.eyes.Count > 0 && lib.eyes[0].portraitSprite != null)
                return true;
            if (lib.topOutfits != null && lib.topOutfits.Count > 0 && lib.topOutfits[0].fullBodySprite != null)
                return true;
            return false;
        }

        /// <summary>
        /// Renderiza directamente sobre un buffer RGBA32 los sprites modulares de Personajes
        /// aplicando recoloreado normalizado por luminancia dominante para escala de grises.
        /// </summary>
        private static void RenderLayeredCharacterPixels(
            Color32[] destPixels,
            int destW,
            int destH,
            CrewAppearance app,
            CharacterCustomizationLibrary lib,
            bool isPortrait)
        {
            Color32 clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < destPixels.Length; i++)
                destPixels[i] = clear;

            CustomizationPartOption bodyOpt = GetBodyOption(lib, app);
            CustomizationPartOption bottomOpt = GetBottomOption(lib, app);
            CustomizationPartOption topOpt = GetTopOption(lib, app);
            CustomizationPartOption eyesOpt = GetEyesOption(lib, app);
            CustomizationPartOption browsOpt = GetEyebrowsOption(lib, app);
            CustomizationPartOption hairOpt = GetHairOption(lib, app);

            // 1. Base corporal + Piel
            Sprite baseSp = bodyOpt != null ? (isPortrait ? (bodyOpt.portraitSprite ?? bodyOpt.fullBodySprite) : (bodyOpt.fullBodySprite ?? bodyOpt.portraitSprite)) : null;
            if (baseSp != null)
            {
                bool tint = bodyOpt.tintWithColor;
                BlitRecoloredLayer(destPixels, destW, destH, baseSp, app.skinColor, tint, preserveColoredDetails: false, isPortrait: isPortrait, isHairLayer: false);
            }

            // 2. Ropa Abajo (solo en cuerpo entero; también cubre zona de cintura si se ve)
            if (!isPortrait && bottomOpt != null)
            {
                Sprite botSp = bottomOpt.fullBodySprite ?? bottomOpt.portraitSprite;
                if (botSp != null)
                {
                    BlitRecoloredLayer(destPixels, destW, destH, botSp, app.outfitSecondaryColor, bottomOpt.tintWithColor, preserveColoredDetails: true, isPortrait: false, isHairLayer: false);
                }
            }

            // 3. Ropa Arriba
            if (topOpt != null)
            {
                Sprite topSp = isPortrait ? (topOpt.portraitSprite ?? topOpt.fullBodySprite) : (topOpt.fullBodySprite ?? topOpt.portraitSprite);
                if (topSp != null)
                {
                    BlitRecoloredLayer(destPixels, destW, destH, topSp, app.outfitPrimaryColor, topOpt.tintWithColor, preserveColoredDetails: true, isPortrait: isPortrait, isHairLayer: false);
                }
            }

            // 4. Ojos (sin teñir para conservar blanco esclerótica y líneas negras)
            if (eyesOpt != null)
            {
                Sprite eyesSp = isPortrait ? (eyesOpt.portraitSprite ?? eyesOpt.fullBodySprite) : (eyesOpt.fullBodySprite ?? eyesOpt.portraitSprite);
                if (eyesSp != null)
                {
                    BlitRecoloredLayer(destPixels, destW, destH, eyesSp, Color.white, applyRecolor: false, preserveColoredDetails: true, isPortrait: isPortrait, isHairLayer: false);
                }
            }

            // 5. Cejas
            if (browsOpt != null)
            {
                Sprite browsSp = isPortrait ? (browsOpt.portraitSprite ?? browsOpt.fullBodySprite) : (browsOpt.fullBodySprite ?? browsOpt.portraitSprite);
                if (browsSp != null)
                {
                    BlitRecoloredLayer(destPixels, destW, destH, browsSp, Color.white, applyRecolor: false, preserveColoredDetails: true, isPortrait: isPortrait, isHairLayer: false);
                }
            }

            // 6. Pelo (si no es calvo)
            if (hairOpt != null && app.hairStyleId != "bald")
            {
                Sprite hairSp = isPortrait ? (hairOpt.portraitSprite ?? hairOpt.fullBodySprite) : (hairOpt.fullBodySprite ?? hairOpt.portraitSprite);
                if (hairSp != null)
                {
                    BlitRecoloredLayer(destPixels, destW, destH, hairSp, app.hairColor, hairOpt.tintWithColor, preserveColoredDetails: false, isPortrait: isPortrait, isHairLayer: true);
                }
            }
        }

        private static CachedLayerBuffer GetOrBuildLayerBuffer(Sprite sprite, int targetW, int targetH, bool isPortrait, bool isHairLayer)
        {
            long cacheKey = ((long)sprite.GetInstanceID() << 24)
                          ^ ((long)targetW << 12)
                          ^ (long)targetH
                          ^ (isPortrait ? 0x100000L : 0L)
                          ^ (isHairLayer ? 0x200000L : 0L);

            if (layerBufferCache.TryGetValue(cacheKey, out CachedLayerBuffer cached) && cached.Pixels != null)
                return cached;

            Texture2D srcTex = sprite.texture;
            if (srcTex == null)
                return default;

            // Determinar si el sprite usa el lienzo unificado 4960x3507 (~1.414)
            float texAspect = (float)srcTex.width / srcTex.height;
            bool isAlignedA4Canvas = Mathf.Abs(texAspect - (4960f / 3507f)) < 0.06f && srcTex.width >= 512;

            float uMin, uMax, vMin, vMax;
            if (isAlignedA4Canvas)
            {
                uMin = isPortrait ? PortraitUMin : FullBodyUMin;
                uMax = isPortrait ? PortraitUMax : FullBodyUMax;
                vMin = isPortrait ? PortraitVMin : FullBodyVMin;
                vMax = isPortrait ? PortraitVMax : FullBodyVMax;
            }
            else
            {
                Rect r = sprite.rect;
                uMin = r.xMin / srcTex.width;
                uMax = r.xMax / srcTex.width;
                vMin = r.yMin / srcTex.height;
                vMax = r.yMax / srcTex.height;
            }

            // Leer SOLO el recorte necesario y con un tope de resolución. Antes se leía la
            // textura completa (Color[] de 16 bytes/píxel) por capa y por tamaño de destino;
            // en WebGL el GC solo corre al final del frame, así que esos búferes se acumulaban
            // y podían agotar el heap de 2 GB durante el zarpe.
            Color32[] srcPixels = GetSpriteRegionPixelsSafe(
                sprite, uMin, vMin, uMax, vMax, MaxLayerReadSize, out int sw, out int sh);
            if (srcPixels == null || sw <= 0 || sh <= 0)
                return default;

            // El búfer ya contiene únicamente la región recortada: se muestrea de 0 a sw/sh.
            float srcX0 = 0f;
            float srcX1 = sw;
            float srcY0 = 0f;
            float srcY1 = sh;
            float cropW = srcX1 - srcX0;
            float cropH = srcY1 - srcY0;

            Color32[] resampled = new Color32[targetW * targetH];
            int[] hist = new int[64];
            float[] histLumSum = new float[64];
            int validSampleCount = 0;

            for (int y = 0; y < targetH; y++)
            {
                // Descartar puntos accidentales aislados en la parte baja de pelos largos (zona de pies)
                if (isHairLayer && !isPortrait && (float)y / targetH < 0.22f)
                    continue;

                float v0 = srcY0 + ((float)y / targetH) * cropH;
                float v1 = srcY0 + ((float)(y + 1) / targetH) * cropH;

                for (int x = 0; x < targetW; x++)
                {
                    float u0 = srcX0 + ((float)x / targetW) * cropW;
                    float u1 = srcX0 + ((float)(x + 1) / targetW) * cropW;

                    Color c = SampleArea(srcPixels, sw, sh, u0, v0, u1, v1);
                    resampled[y * targetW + x] = (Color32)c;

                    if (c.a > 0.5f)
                    {
                        float lum = 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;
                        float sat = Mathf.Max(c.r, Mathf.Max(c.g, c.b)) - Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                        if (lum > 0.08f && sat < 0.08f)
                        {
                            int bin = Mathf.Clamp(Mathf.FloorToInt(((lum - 0.08f) / 0.92f) * 63.99f), 0, 63);
                            hist[bin]++;
                            histLumSum[bin] += lum;
                            validSampleCount++;
                        }
                    }
                }
            }

            float refLum = 1.0f;
            if (validSampleCount > 0)
            {
                int peakBin = 0;
                int peakCount = -1;
                for (int b = 0; b < 64; b++)
                {
                    if (hist[b] > peakCount)
                    {
                        peakCount = hist[b];
                        peakBin = b;
                    }
                }
                refLum = hist[peakBin] > 0
                    ? histLumSum[peakBin] / hist[peakBin]
                    : (0.08f + ((peakBin + 0.5f) / 64f) * 0.92f);
                refLum = Mathf.Clamp(refLum, 0.12f, 1.0f);
            }

            CachedLayerBuffer built = new CachedLayerBuffer
            {
                Width = targetW,
                Height = targetH,
                Pixels = resampled,
                RefLuminance = refLum
            };
            layerBufferCache[cacheKey] = built;
            layerCacheOrder.Enqueue(cacheKey);
            TrimLayerCache();
            return built;
        }

        /// <summary>
        /// Lee únicamente la región UV indicada de la textura del sprite, muestreándola por GPU
        /// (Graphics.Blit con escala/offset) a un búfer Color32 acotado a <paramref name="maxReadSize"/>.
        /// Funciona tanto con texturas legibles como comprimidas o no legibles, y evita el enorme
        /// Color[] de la textura completa que causaba picos de memoria en WebGL.
        /// </summary>
        private static Color32[] GetSpriteRegionPixelsSafe(
            Sprite sprite, float uMin, float vMin, float uMax, float vMax, int maxReadSize,
            out int sw, out int sh)
        {
            sw = 0;
            sh = 0;
            if (sprite == null || sprite.texture == null)
                return null;

            Texture2D tex = sprite.texture;
            float regionW = Mathf.Max(1f, (uMax - uMin) * tex.width);
            float regionH = Mathf.Max(1f, (vMax - vMin) * tex.height);

            float scale = Mathf.Min(1f, (float)Mathf.Max(1, maxReadSize) / Mathf.Max(regionW, regionH));
            int rw = Mathf.Max(1, Mathf.RoundToInt(regionW * scale));
            int rh = Mathf.Max(1, Mathf.RoundToInt(regionH * scale));

            RenderTexture rt = RenderTexture.GetTemporary(rw, rh, 0, RenderTextureFormat.ARGB32);
            RenderTexture prev = RenderTexture.active;
            Texture2D copy = null;
            try
            {
                // Recorta exactamente la región UV del sprite y la escala al tamaño del RT.
                Graphics.Blit(tex, rt,
                    new Vector2(uMax - uMin, vMax - vMin),
                    new Vector2(uMin, vMin));

                RenderTexture.active = rt;
                copy = new Texture2D(rw, rh, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, rw, rh), 0, 0);
                copy.Apply(false, false);
                Color32[] pixels = copy.GetPixels32();
                sw = rw;
                sh = rh;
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
                if (copy != null)
                    Object.DestroyImmediate(copy);
            }
        }

        private static void BlitRecoloredLayer(
            Color32[] dest,
            int destW,
            int destH,
            Sprite sprite,
            Color targetColor,
            bool applyRecolor,
            bool preserveColoredDetails,
            bool isPortrait,
            bool isHairLayer)
        {
            CachedLayerBuffer layer = GetOrBuildLayerBuffer(sprite, destW, destH, isPortrait, isHairLayer);
            if (layer.Pixels == null || layer.Pixels.Length != destW * destH)
                return;

            float refLum = layer.RefLuminance;
            float invRef = 1f / Mathf.Max(0.12f, refLum);
            // Solo conservar luces blancas por encima del relleno si la capa base no es ya blanca/muy clara (ej. pelo blanco 255/255)
            bool hasBrighterHighlights = refLum < 0.92f;
            float highlightStart = refLum + 0.02f;
            float invHigh = 1f / Mathf.Max(0.01f, 1f - highlightStart);

            for (int i = 0; i < layer.Pixels.Length; i++)
            {
                Color src = layer.Pixels[i];
                float srcA = src.a;
                if (srcA <= 0.004f)
                    continue;

                Color outCol;
                if (!applyRecolor)
                {
                    outCol = src;
                }
                else
                {
                    float lum = 0.299f * src.r + 0.587f * src.g + 0.114f * src.b;
                    float sat = Mathf.Max(src.r, Mathf.Max(src.g, src.b)) - Mathf.Min(src.r, Mathf.Min(src.g, src.b));

                    if (!hasBrighterHighlights || lum <= highlightStart)
                    {
                        float factor = Mathf.Clamp01(lum * invRef);
                        outCol = new Color(targetColor.r * factor, targetColor.g * factor, targetColor.b * factor, srcA);
                    }
                    else
                    {
                        float t = Mathf.Clamp01((lum - highlightStart) * invHigh) * 0.88f;
                        outCol = new Color(
                            Mathf.Lerp(targetColor.r, 1f, t),
                            Mathf.Lerp(targetColor.g, 1f, t),
                            Mathf.Lerp(targetColor.b, 1f, t),
                            srcA
                        );
                    }

                    // Conservar detalles ya coloreados (ej. luna azul de la camiseta del lobo)
                    if (preserveColoredDetails && sat > 0.06f)
                    {
                        float colorBlend = Mathf.Clamp01((sat - 0.06f) / 0.10f);
                        outCol.r = Mathf.Lerp(outCol.r, src.r, colorBlend);
                        outCol.g = Mathf.Lerp(outCol.g, src.g, colorBlend);
                        outCol.b = Mathf.Lerp(outCol.b, src.b, colorBlend);
                    }
                }

                // Porter-Duff Over alpha blending
                Color32 d = dest[i];
                float dstA = d.a / 255f;
                float outA = srcA + dstA * (1f - srcA);
                if (outA <= 0.001f)
                    continue;

                float r = (outCol.r * srcA + (d.r / 255f) * dstA * (1f - srcA)) / outA;
                float g = (outCol.g * srcA + (d.g / 255f) * dstA * (1f - srcA)) / outA;
                float b = (outCol.b * srcA + (d.b / 255f) * dstA * (1f - srcA)) / outA;

                dest[i] = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt(r * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(g * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(b * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(outA * 255f), 0, 255)
                );
            }
        }

        /// <summary>
        /// Renderiza en vivo un retrato sobre una Texture2D reutilizable sin llenar la caché global
        /// (ideal para arrastrar un Color Picker en tiempo real a 60 FPS sin fugas de memoria).
        /// </summary>
        public static Sprite RenderPortraitLive(
            ref Texture2D targetTex,
            ref Sprite targetSprite,
            CrewAppearance appearance,
            CharacterCustomizationLibrary library,
            int size = LayeredPortraitSize)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            library = ResolveLibrary(library);
            if (!HasLayeredCharacterArt(library, appearance))
                return GeneratePortrait(appearance, library, size);

            if (targetTex == null || targetTex.width != size || targetTex.height != size)
            {
                if (targetSprite != null) Object.DestroyImmediate(targetSprite);
                if (targetTex != null) Object.DestroyImmediate(targetTex);
                targetTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    name = "LivePreviewPortrait"
                };
                targetSprite = Sprite.Create(targetTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            }

            if (livePortraitPixels == null || livePortraitPixels.Length != size * size)
                livePortraitPixels = new Color32[size * size];
            RenderLayeredCharacterPixels(livePortraitPixels, size, size, appearance, library, isPortrait: true);
            targetTex.SetPixels32(livePortraitPixels);
            targetTex.Apply();
            return targetSprite;
        }

        /// <summary>
        /// Renderiza en vivo el sprite de cuerpo completo sobre una Texture2D reutilizable
        /// durante la edición con Color Picker.
        /// </summary>
        public static Sprite RenderTokenLive(
            ref Texture2D targetTex,
            ref Sprite targetSprite,
            CrewAppearance appearance,
            CharacterCustomizationLibrary library,
            int width = LayeredTokenWidth,
            int height = LayeredTokenHeight)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            library = ResolveLibrary(library);
            if (!HasLayeredCharacterArt(library, appearance))
                return GenerateCharacterToken(appearance, library);

            if (targetTex == null || targetTex.width != width || targetTex.height != height)
            {
                if (targetSprite != null) Object.DestroyImmediate(targetSprite);
                if (targetTex != null) Object.DestroyImmediate(targetTex);
                targetTex = new Texture2D(width, height, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    name = "LivePreviewToken"
                };
                targetSprite = Sprite.Create(targetTex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.0f), 100f);
            }

            if (liveTokenPixels == null || liveTokenPixels.Length != width * height)
                liveTokenPixels = new Color32[width * height];
            RenderLayeredCharacterPixels(liveTokenPixels, width, height, appearance, library, isPortrait: false);
            targetTex.SetPixels32(liveTokenPixels);
            targetTex.Apply();
            return targetSprite;
        }
    }
}
