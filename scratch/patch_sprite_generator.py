import re

path = r"Assets/Scripts/Systems/CharacterSpriteGenerator.cs"
with open(path, "r", encoding="utf-8") as f:
    content = f.read()

# 1. Update GeneratePortrait
old_portrait_pattern = r"public static Sprite GeneratePortrait\(CrewAppearance appearance, CharacterCustomizationLibrary library, int size = \d+\)[\s\S]*?portraitCache\[key\] = sprite;\s*return sprite;\s*}"

new_portrait = """public static Sprite GeneratePortrait(CrewAppearance appearance, CharacterCustomizationLibrary library, int size = 256)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            library = ResolveLibrary(library);
            string key = GetAppearanceKey(appearance, library, true) + $"_{size}";
            if (portraitCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            CustomizationPartOption bodyOpt = GetBodyOption(library, appearance);
            CustomizationPartOption outfitOpt = GetOutfitOption(library, appearance);
            CustomizationPartOption hairOpt = GetHairOption(library, appearance);
            CustomizationPartOption beardOpt = GetFacialHairOption(library, appearance);
            CustomizationPartOption detailOpt = GetFaceDetailOption(library, appearance);

            bool hasCustomBody = bodyOpt != null && bodyOpt.portraitSprite != null;
            bool hasAnyCustom = hasCustomBody || (outfitOpt != null && outfitOpt.portraitSprite != null) ||
                                (hairOpt != null && hairOpt.portraitSprite != null);

            int actualSize = hasAnyCustom ? Mathf.Max(size, 256) : size;

            Texture2D tex = new Texture2D(actualSize, actualSize, TextureFormat.RGBA32, false);
            tex.filterMode = hasAnyCustom ? FilterMode.Bilinear : FilterMode.Point;
            Color32[] pixels = new Color32[actualSize * actualSize];

            Color32 clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            // 1. Dibujar Atuendo / Ropa
            if (!hasCustomBody)
            {
                DrawPortraitOutfit(pixels, actualSize, appearance, library);
            }
            else if (outfitOpt != null && outfitOpt.portraitSprite != null)
            {
                Color outfitTint = outfitOpt.tintWithColor ? (Color)appearance.outfitPrimaryColor : Color.white;
                BlitSprite(pixels, actualSize, actualSize, outfitOpt.portraitSprite, outfitTint, true, false);
            }

            // 2. Dibujar Cabeza y Cuello (Piel o sprite de cuerpo)
            bool customBodyDrawn = DrawPortraitHeadAndNeck(pixels, actualSize, appearance, library);

            // 3. Dibujar Ojos y Rostro (solo si es cuerpo procedural)
            if (!customBodyDrawn)
            {
                DrawPortraitFace(pixels, actualSize, appearance);
            }

            // 4. Dibujar Detalles Faciales (Cicatrices, Parches, Gafas)
            if (!customBodyDrawn || (detailOpt != null && detailOpt.portraitSprite != null))
            {
                DrawPortraitFaceDetails(pixels, actualSize, appearance, library);
            }

            // 5. Dibujar Barba / Vello Facial
            if (!customBodyDrawn || (beardOpt != null && beardOpt.portraitSprite != null))
            {
                DrawPortraitFacialHair(pixels, actualSize, appearance, library);
            }

            // 6. Cabello
            if (!customBodyDrawn || (hairOpt != null && hairOpt.portraitSprite != null))
            {
                DrawPortraitHair(pixels, actualSize, appearance, library);
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, actualSize, actualSize), new Vector2(0.5f, 0.5f), 100f);
            portraitCache[key] = sprite;
            return sprite;
        }"""

content = re.sub(old_portrait_pattern, new_portrait, content, count=1)

# 2. Update GenerateCharacterToken
old_token_pattern = r"public static Sprite GenerateCharacterToken\(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = \d+, int height = \d+\)[\s\S]*?characterCache\[key\] = sprite;\s*return sprite;\s*}"

new_token = """public static Sprite GenerateCharacterToken(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = 64, int height = 76)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            library = ResolveLibrary(library);
            string key = GetAppearanceKey(appearance, library, false) + $"_{width}x{height}";
            if (characterCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            CustomizationPartOption bodyOpt = GetBodyOption(library, appearance);
            CustomizationPartOption outfitOpt = GetOutfitOption(library, appearance);
            CustomizationPartOption hairOpt = GetHairOption(library, appearance);
            CustomizationPartOption beardOpt = GetFacialHairOption(library, appearance);
            CustomizationPartOption detailOpt = GetFaceDetailOption(library, appearance);

            bool hasCustomBody = bodyOpt != null && bodyOpt.fullBodySprite != null;
            bool hasAnyCustom = hasCustomBody || (outfitOpt != null && outfitOpt.fullBodySprite != null) ||
                                (hairOpt != null && hairOpt.fullBodySprite != null);

            int actualW = hasAnyCustom ? Mathf.Max(width * 4, 256) : width;
            int actualH = hasAnyCustom ? Mathf.Max(height * 4, 304) : height;

            Texture2D tex = new Texture2D(actualW, actualH, TextureFormat.RGBA32, false);
            tex.filterMode = hasAnyCustom ? FilterMode.Bilinear : FilterMode.Point;
            Color32[] pixels = new Color32[actualW * actualH];

            Color32 clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            DrawFullBodyToken(pixels, actualW, actualH, appearance, library);

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, actualW, actualH), new Vector2(0.5f, 0.05f), 100f);
            characterCache[key] = sprite;
            return sprite;
        }"""

content = re.sub(old_token_pattern, new_token, content, count=1)

# 3. Add SampleArea and update BlitSprite
sample_area_code = """        private static Color SampleArea(Color[] src, int sw, int sh, float u0, float v0, float u1, float v1)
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
                    float scale = Mathf.Min((float)destW / sw, (float)destH / sh);
                    int drawW = Mathf.Max(1, Mathf.RoundToInt(sw * scale));
                    int drawH = Mathf.Max(1, Mathf.RoundToInt(sh * scale));
                    int offsetX = (destW - drawW) / 2;
                    int offsetY = alignBottom ? 0 : (destH - drawH) / 2;

                    for (int dy = 0; dy < drawH; dy++)
                    {
                        int y = offsetY + dy;
                        if (y < 0 || y >= destH) continue;
                        float v0 = (float)dy / drawH * sh;
                        float v1 = (float)(dy + 1) / drawH * sh;

                        for (int dx = 0; dx < drawW; dx++)
                        {
                            int x = offsetX + dx;
                            if (x < 0 || x >= destW) continue;
                            float u0 = (float)dx / drawW * sw;
                            float u1 = (float)(dx + 1) / drawW * sw;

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
        }"""

old_blit_pattern = r"private static bool BlitSprite\(Color32\[\] dest, int destW, int destH, Sprite srcSprite, Color tint, bool preserveAspect = true, bool alignBottom = true\)[\s\S]*?return false;\s*}\s*}"

content = re.sub(old_blit_pattern, sample_area_code, content, count=1)

with open(path, "w", encoding="utf-8") as f:
    f.write(content)

print("Patch applied successfully.")
