using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador y compositor modular de sprites de personajes 2D.
    /// Si un artista ha asignado sprites reales en CharacterCustomizationLibrary, los superpone
    /// y tiñe con precisión. Si no hay arte real disponible, dibuja capas procedurales
    /// nítidas y estilizadas (piel, ojos, cicatrices/parches, pelo, barba y atuendo)
    /// garantizando que el personaje tenga una identidad visual única inmediatamente.
    /// </summary>
    public static class CharacterSpriteGenerator
    {
        private static readonly Dictionary<string, Sprite> portraitCache = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> characterCache = new Dictionary<string, Sprite>();

        /// <summary>
        /// Limpia las texturas y sprites cacheados para evitar fugas de memoria.
        /// </summary>
        public static void ClearCache()
        {
            foreach (var kvp in portraitCache)
            {
                if (kvp.Value != null)
                {
                    if (kvp.Value.texture != null)
                        Object.DestroyImmediate(kvp.Value.texture);
                    Object.DestroyImmediate(kvp.Value);
                }
            }
            portraitCache.Clear();

            foreach (var kvp in characterCache)
            {
                if (kvp.Value != null)
                {
                    if (kvp.Value.texture != null)
                        Object.DestroyImmediate(kvp.Value.texture);
                    Object.DestroyImmediate(kvp.Value);
                }
            }
            characterCache.Clear();
        }

        public static string GetAppearanceKey(CrewAppearance app, bool isPortrait)
        {
            if (app == null) return "default";
            return $"{(isPortrait ? "P" : "C")}_{app.bodyTypeId}_{app.skinToneIndex}_{ColorUtility.ToHtmlStringRGBA(app.skinColor)}_" +
                   $"{app.hairStyleIndex}_{app.hairStyleId}_{ColorUtility.ToHtmlStringRGBA(app.hairColor)}_" +
                   $"{app.facialHairIndex}_{app.facialHairId}_{app.faceDetailIndex}_{app.faceDetailId}_{app.outfitIndex}_{app.outfitId}_" +
                   $"{ColorUtility.ToHtmlStringRGBA(app.outfitPrimaryColor)}_{ColorUtility.ToHtmlStringRGBA(app.outfitSecondaryColor)}_{app.bodyScale:F2}";
        }

        /// <summary>
        /// Genera o recupera de caché el retrato (busto/cabeza) para un tripulante.
        /// </summary>
        public static Sprite GeneratePortrait(CrewAppearance appearance, CharacterCustomizationLibrary library, int size = 128)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            string key = GetAppearanceKey(appearance, true);
            if (portraitCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32[] pixels = new Color32[size * size];

            Color32 clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            // 1. Dibujar Atuendo / Cuello / Hombros
            DrawPortraitOutfit(pixels, size, appearance, library);

            // 2. Dibujar Cabeza y Cuello (Piel)
            DrawPortraitHeadAndNeck(pixels, size, appearance, library);

            // 3. Dibujar Ojos y Rostro
            DrawPortraitFace(pixels, size, appearance);

            // 4. Dibujar Detalles Faciales (Cicatrices, Parches, Gafas)
            DrawPortraitFaceDetails(pixels, size, appearance, library);

            // 5. Dibujar Barba / Vello Facial
            DrawPortraitFacialHair(pixels, size, appearance, library);

            // 6. Dibujar Cabello
            DrawPortraitHair(pixels, size, appearance, library);

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            portraitCache[key] = sprite;
            return sprite;
        }

        /// <summary>
        /// Genera o recupera de caché el sprite de cuerpo completo para la nave (64x96).
        /// </summary>
        public static Sprite GenerateCharacterToken(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = 64, int height = 96)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            string key = GetAppearanceKey(appearance, false);
            if (characterCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32[] pixels = new Color32[width * height];

            Color32 clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            DrawFullBodyToken(pixels, width, height, appearance, library);

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.05f), 100f);
            characterCache[key] = sprite;
            return sprite;
        }

        // =========================================================================
        // RETRATO DE BUSTO (128x128)
        // =========================================================================

                private static void DrawPortraitOutfit(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            if (lib != null && app.outfitIndex >= 0 && app.outfitIndex < lib.outfits.Count)
            {
                Sprite customSprite = lib.outfits[app.outfitIndex].portraitSprite;
                if (customSprite != null && BlitSprite(px, s, s, customSprite, app.outfitPrimaryColor))
                    return;
            }

            Color32 mainCloth = app.outfitPrimaryColor;
            Color32 trimCloth = app.outfitSecondaryColor;
            Color32 shadowCloth = MultiplyColor(mainCloth, 0.75f);
            Color32 brassColor = new Color32(230, 185, 60, 255);
            Color32 steelColor = new Color32(115, 122, 132, 255);
            Color32 steelHighlight = new Color32(165, 172, 184, 255);
            Color32 rivetColor = new Color32(225, 230, 240, 255);
            Color32 leatherDark = new Color32(40, 32, 24, 255);

            int cx = s / 2;
            int shoulderTop = (int)(s * 0.36f);

            // Ajuste visible de hombros según el Tipo de Cuerpo
            int shoulderExtra = 0;
            if (app.bodyTypeId == "slender") shoulderExtra = -9;
            else if (app.bodyTypeId == "muscular") shoulderExtra = 9;
            else if (app.bodyTypeId == "heavy") shoulderExtra = 18;

            string outfitId = app.outfitId ?? "pilot_tunic";

            // Capa base de hombros y torso
            for (int y = 0; y < shoulderTop; y++)
            {
                float t = 1f - (float)y / shoulderTop;
                int halfWidth = (int)((s * 0.44f + shoulderExtra) - t * t * (s * 0.15f));

                for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
                {
                    if (x < 0 || x >= s) continue;
                    Color32 c = (y < shoulderTop * 0.25f || Mathf.Abs(x - cx) > halfWidth - 4) ? shadowCloth : mainCloth;
                    SetPixelSafe(px, s, s, x, y, c);
                }
            }

            // Capa de detalles únicos según el Atuendo seleccionado:
            if (outfitId == "pilot_tunic")
            {
                // Túnica de Piloto: Solapa militar cruzada con botones dorados y pin alado
                int flapX = cx + (int)(s * 0.08f);
                for (int y = 0; y < shoulderTop; y++)
                {
                    SetPixelSafe(px, s, s, flapX, y, trimCloth);
                    SetPixelSafe(px, s, s, flapX - 1, y, trimCloth);
                }
                // Botones dorados en columna
                int[] buttonY = { (int)(s * 0.08f), (int)(s * 0.16f), (int)(s * 0.24f), (int)(s * 0.31f) };
                foreach (int by in buttonY)
                {
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            SetPixelSafe(px, s, s, flapX + 4 + dx, by + dy, brassColor);
                }
                // Pin / Insignia de alas de piloto
                int pinX = cx - (int)(s * 0.16f);
                int pinY = (int)(s * 0.22f);
                for (int x = pinX - 5; x <= pinX + 5; x++)
                    SetPixelSafe(px, s, s, x, pinY, brassColor);
                SetPixelSafe(px, s, s, pinX, pinY + 1, brassColor);
                SetPixelSafe(px, s, s, pinX, pinY - 1, brassColor);
            }
            else if (outfitId == "mechanic_overalls")
            {
                // Mono de Mecánico: Tirantes reforzados con hebillas, camiseta interior y bolsillo con llave
                // Camiseta interior en cuello abierto
                for (int y = (int)(s * 0.18f); y < shoulderTop; y++)
                {
                    for (int x = cx - 9; x <= cx + 9; x++)
                        SetPixelSafe(px, s, s, x, y, new Color32(45, 50, 58, 255));
                }
                // Tirantes verticales en color secundario
                for (int side = -1; side <= 1; side += 2)
                {
                    int strapCenter = cx + side * (int)(s * 0.15f);
                    for (int y = 0; y < shoulderTop; y++)
                    {
                        for (int x = strapCenter - 3; x <= strapCenter + 3; x++)
                            SetPixelSafe(px, s, s, x, y, trimCloth);
                    }
                    // Hebillas metálicas
                    int buckleY = (int)(s * 0.18f);
                    for (int y = buckleY - 2; y <= buckleY + 2; y++)
                        for (int x = strapCenter - 4; x <= strapCenter + 4; x++)
                            SetPixelSafe(px, s, s, x, y, new Color32(195, 200, 210, 255));
                }
                // Bolsillo de herramientas en el pecho izquierdo
                int pX = cx - (int)(s * 0.25f);
                int pY = (int)(s * 0.08f);
                for (int y = pY; y <= pY + 12; y++)
                    for (int x = pX; x <= pX + 10; x++)
                        SetPixelSafe(px, s, s, x, y, MultiplyColor(mainCloth, 0.85f));
                // Mango de herramienta plateada
                for (int y = pY + 10; y <= pY + 18; y++)
                    SetPixelSafe(px, s, s, pX + 5, y, new Color32(200, 205, 215, 255));
            }
            else if (outfitId == "nomad_robes")
            {
                // Ropajes Nómadas: Gran bufanda / chal envolvente alrededor del cuello y pecho
                Color32 cowlDark = MultiplyColor(trimCloth, 0.82f);
                int cowlBottom = (int)(s * 0.16f);
                int cowlTop = shoulderTop + 4;

                for (int y = cowlBottom; y <= cowlTop; y++)
                {
                    float factor = 1f - (float)(y - cowlBottom) / (cowlTop - cowlBottom);
                    int halfCowl = (int)(s * 0.28f + factor * 8);

                    for (int x = cx - halfCowl; x <= cx + halfCowl; x++)
                    {
                        Color32 c = ((x + y) % 6 == 0) ? cowlDark : trimCloth;
                        SetPixelSafe(px, s, s, x, y, c);
                    }
                }
                // Pliegues y borde deshilachado diagonal
                for (int y = 0; y < cowlBottom; y++)
                {
                    int sashX = cx + (int)((cowlBottom - y) * 0.5f);
                    for (int x = sashX - 4; x <= sashX + 4; x++)
                        SetPixelSafe(px, s, s, x, y, trimCloth);
                }
            }
            else if (outfitId == "sailor_coat")
            {
                // Capote Marinero: Grandes solapas abiertas triangulares y doble hilera de botones
                // Pechera interior en V
                for (int y = (int)(s * 0.15f); y < shoulderTop; y++)
                {
                    float vFactor = (float)(y - (int)(s * 0.15f)) / (shoulderTop - (int)(s * 0.15f));
                    int vWidth = (int)(vFactor * 14);
                    for (int x = cx - vWidth; x <= cx + vWidth; x++)
                        SetPixelSafe(px, s, s, x, y, MultiplyColor(trimCloth, 0.70f));
                }
                // Solapas exteriores prominentes
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int y = (int)(s * 0.10f); y < shoulderTop; y++)
                    {
                        int lapelStart = cx + side * (int)(s * 0.05f);
                        int lapelEnd = cx + side * (int)(s * 0.24f);
                        int minX = Mathf.Min(lapelStart, lapelEnd);
                        int maxX = Mathf.Max(lapelStart, lapelEnd);
                        for (int x = minX; x <= maxX; x++)
                            SetPixelSafe(px, s, s, x, y, trimCloth);
                    }
                }
                // Doble hilera de botones dorados
                int[] coatButtonY = { (int)(s * 0.06f), (int)(s * 0.14f), (int)(s * 0.22f) };
                foreach (int by in coatButtonY)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            SetPixelSafe(px, s, s, cx - 12 + dx, by + dy, brassColor);
                            SetPixelSafe(px, s, s, cx + 12 + dx, by + dy, brassColor);
                        }
                    }
                }
            }
            else if (outfitId == "scrap_armor")
            {
                // Armadura de Chatarra: Hombrera metálica izquierda remachada y peto blindado
                int pauldronX = cx - (int)(s * 0.32f);
                int pauldronY = (int)(s * 0.15f);
                int pW = (int)(s * 0.18f);
                int pH = (int)(s * 0.18f);

                for (int y = pauldronY; y <= pauldronY + pH; y++)
                {
                    for (int x = pauldronX; x <= pauldronX + pW; x++)
                    {
                        Color32 c = (y > pauldronY + pH - 3 || x < pauldronX + 3) ? steelHighlight : steelColor;
                        SetPixelSafe(px, s, s, x, y, c);
                    }
                }
                // Remaches brillantes en las 4 esquinas de la hombrera
                int[] rx = { pauldronX + 2, pauldronX + pW - 2 };
                int[] ry = { pauldronY + 2, pauldronY + pH - 2 };
                foreach (int x in rx)
                    foreach (int y in ry)
                        SetPixelSafe(px, s, s, x, y, rivetColor);

                // Placa metálica reforzada sobre el pecho
                int chestY = (int)(s * 0.10f);
                for (int y = chestY; y <= chestY + 10; y++)
                {
                    for (int x = cx - 12; x <= cx + 12; x++)
                    {
                        Color32 c = (y == chestY + 10) ? steelHighlight : steelColor;
                        SetPixelSafe(px, s, s, x, y, c);
                    }
                }
                SetPixelSafe(px, s, s, cx - 10, chestY + 5, rivetColor);
                SetPixelSafe(px, s, s, cx + 10, chestY + 5, rivetColor);

                // Correas de cuero que sujetan las placas
                for (int x = cx - (int)(s * 0.22f); x <= cx + (int)(s * 0.22f); x++)
                {
                    SetPixelSafe(px, s, s, x, chestY - 2, leatherDark);
                    SetPixelSafe(px, s, s, x, chestY - 3, leatherDark);
                }
            }
            else if (outfitId == "wanderer_vest")
            {
                // Chaleco de Vagabundo: Chaleco de cuero abierto con camisa acordonada y bandolera diagonal
                // Camisa interior central con cordones
                for (int y = 0; y < shoulderTop; y++)
                {
                    for (int x = cx - 10; x <= cx + 10; x++)
                        SetPixelSafe(px, s, s, x, y, trimCloth);
                }
                // Cordones cruzados en X
                int laceTop = (int)(s * 0.28f);
                for (int y = (int)(s * 0.08f); y <= laceTop; y += 6)
                {
                    for (int d = -4; d <= 4; d++)
                    {
                        SetPixelSafe(px, s, s, cx + d, y + d / 2, leatherDark);
                        SetPixelSafe(px, s, s, cx + d, y - d / 2, leatherDark);
                    }
                }
                // Bandolera diagonal de munición / suministros
                for (int t = 0; t < s; t++)
                {
                    int bx = cx - (int)(s * 0.25f) + t;
                    int by = (int)(t * 0.55f);
                    if (by >= 0 && by < shoulderTop)
                    {
                        SetPixelSafe(px, s, s, bx, by, leatherDark);
                        SetPixelSafe(px, s, s, bx + 1, by, leatherDark);
                        SetPixelSafe(px, s, s, bx, by + 1, leatherDark);
                        // Cartuchos dorados a intervalos
                        if (t % 10 == 0)
                            SetPixelSafe(px, s, s, bx, by, brassColor);
                    }
                }
            }
        }

        private static void DrawPortraitHeadAndNeck(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            Color32 skin = app.skinColor;
            Color32 skinShadow = MultiplyColor(skin, 0.82f);
            Color32 skinHighlight = MultiplyColor(skin, 1.12f);

            int cx = s / 2;
            int cy = (int)(s * 0.58f);

            // Cuello modulado por Tipo de Cuerpo
            int neckWidth = (int)(s * 0.14f);
            if (app.bodyTypeId == "slender") neckWidth -= 4;
            else if (app.bodyTypeId == "muscular") neckWidth += 4;
            else if (app.bodyTypeId == "heavy") neckWidth += 8;

            int neckBottom = (int)(s * 0.28f);
            int neckTop = cy - (int)(s * 0.18f);

            for (int y = neckBottom; y <= neckTop; y++)
            {
                for (int x = cx - neckWidth; x <= cx + neckWidth; x++)
                {
                    Color32 c = (Mathf.Abs(x - cx) > neckWidth - 3 || y < neckBottom + 4) ? skinShadow : skin;
                    SetPixelSafe(px, s, s, x, y, c);
                }
            }

            // Modulación de cabeza y mandíbula según Tipo de Cuerpo
            float headScaleX = 1.0f;
            float jawModifier = 1.0f;

            if (app.bodyTypeId == "slender")
            {
                headScaleX = 0.88f;  // Cabeza más alargada y estilizada
                jawModifier = 0.75f; // Mandíbula más estrecha / barbilla fina
            }
            else if (app.bodyTypeId == "muscular")
            {
                headScaleX = 1.04f;  // Mandíbula cuadrada y definida
                jawModifier = 1.15f;
            }
            else if (app.bodyTypeId == "heavy")
            {
                headScaleX = 1.16f;  // Cara ancha, pómulos y cuello robustos
                jawModifier = 1.30f;
            }

            int radiusX = (int)(s * 0.24f * app.bodyScale * headScaleX);
            int radiusY = (int)(s * 0.28f * app.bodyScale);

            for (int y = cy - radiusY; y <= cy + radiusY; y++)
            {
                float dy = (float)(y - cy) / radiusY;
                float widthFactor = dy < 0 ? (1f + dy * 0.22f * (2f - jawModifier)) : (1f - dy * dy * 0.15f);
                int currentRadiusX = (int)(radiusX * widthFactor);

                for (int x = cx - currentRadiusX; x <= cx + currentRadiusX; x++)
                {
                    float dx = (float)(x - cx) / (currentRadiusX + 0.001f);
                    float distSq = dx * dx + dy * dy;

                    if (distSq <= 1.0f)
                    {
                        Color32 c = skin;
                        if (distSq > 0.82f || dy < -0.6f)
                            c = skinShadow;
                        else if (dy > 0.2f && dx > -0.3f && dx < 0.3f && distSq < 0.4f)
                            c = skinHighlight;

                        SetPixelSafe(px, s, s, x, y, c);
                    }
                }
            }

            // Orejas
            int earY = cy - (int)(s * 0.02f);
            int earH = (int)(s * 0.08f);
            int earW = (int)(s * 0.05f);
            for (int side = -1; side <= 1; side += 2)
            {
                int ex = cx + side * (radiusX + 1);
                for (int y = earY - earH; y <= earY + earH; y++)
                {
                    for (int x = ex - (side > 0 ? 0 : earW); x <= ex + (side > 0 ? earW : 0); x++)
                    {
                        SetPixelSafe(px, s, s, x, y, skinShadow);
                    }
                }
            }
        }

        private static void DrawPortraitFace(Color32[] px, int s, CrewAppearance app)
        {
            int cx = s / 2;
            int cy = (int)(s * 0.58f);

            Color32 eyeWhite = new Color32(235, 235, 240, 255);
            Color32 eyePupil = new Color32(35, 30, 30, 255);
            Color32 browColor = MultiplyColor(app.hairColor, 0.8f);
            Color32 mouthColor = MultiplyColor(app.skinColor, 0.70f);

            int eyeSpacing = (int)(s * 0.11f);
            int eyeY = cy + (int)(s * 0.02f);
            int eyeW = (int)(s * 0.045f);
            int eyeH = (int)(s * 0.03f);

            for (int side = -1; side <= 1; side += 2)
            {
                int eyeCenterX = cx + side * eyeSpacing;
                for (int y = eyeY - eyeH; y <= eyeY + eyeH; y++)
                {
                    for (int x = eyeCenterX - eyeW; x <= eyeCenterX + eyeW; x++)
                    {
                        SetPixelSafe(px, s, s, x, y, eyeWhite);
                    }
                }

                for (int y = eyeY - 1; y <= eyeY + 1; y++)
                {
                    for (int x = eyeCenterX - 1; x <= eyeCenterX + 1; x++)
                    {
                        SetPixelSafe(px, s, s, x, y, eyePupil);
                    }
                }

                int browY = eyeY + eyeH + 3;
                for (int x = eyeCenterX - eyeW - 1; x <= eyeCenterX + eyeW + 2; x++)
                {
                    SetPixelSafe(px, s, s, x, browY, browColor);
                    SetPixelSafe(px, s, s, x, browY + 1, browColor);
                }
            }

            int noseY = cy - (int)(s * 0.06f);
            Color32 noseShadow = MultiplyColor(app.skinColor, 0.78f);
            SetPixelSafe(px, s, s, cx, noseY, noseShadow);
            SetPixelSafe(px, s, s, cx + 1, noseY, noseShadow);
            SetPixelSafe(px, s, s, cx - 1, noseY - 1, noseShadow);
            SetPixelSafe(px, s, s, cx, noseY - 1, noseShadow);
            SetPixelSafe(px, s, s, cx + 1, noseY - 1, noseShadow);
            SetPixelSafe(px, s, s, cx + 2, noseY - 1, noseShadow);

            int mouthY = cy - (int)(s * 0.15f);
            int mouthW = (int)(s * 0.07f);
            for (int x = cx - mouthW; x <= cx + mouthW; x++)
            {
                SetPixelSafe(px, s, s, x, mouthY, mouthColor);
            }
        }

        private static void DrawPortraitFaceDetails(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            if (lib != null && app.faceDetailIndex >= 0 && app.faceDetailIndex < lib.faceDetails.Count)
            {
                Sprite customSprite = lib.faceDetails[app.faceDetailIndex].portraitSprite;
                if (customSprite != null && BlitSprite(px, s, s, customSprite, Color.white))
                    return;
            }

            int cx = s / 2;
            int cy = (int)(s * 0.58f);
            int eyeSpacing = (int)(s * 0.11f);
            int eyeY = cy + (int)(s * 0.02f);

            string detailId = app.faceDetailId ?? "none";

            if (detailId == "eyepatch")
            {
                int pxLeft = cx - eyeSpacing;
                Color32 patchColor = new Color32(25, 25, 30, 255);
                Color32 strapColor = new Color32(40, 35, 30, 255);

                int pw = (int)(s * 0.075f);
                for (int y = eyeY - pw; y <= eyeY + pw; y++)
                {
                    for (int x = pxLeft - pw; x <= pxLeft + pw; x++)
                    {
                        if ((x - pxLeft) * (x - pxLeft) + (y - eyeY) * (y - eyeY) <= pw * pw)
                            SetPixelSafe(px, s, s, x, y, patchColor);
                    }
                }

                for (int x = 0; x < s; x++)
                {
                    int sy = (int)(eyeY + (x - pxLeft) * 0.45f);
                    SetPixelSafe(px, s, s, x, sy, strapColor);
                    SetPixelSafe(px, s, s, x, sy + 1, strapColor);
                }
            }
            else if (detailId == "eye_scar" || detailId == "cross_scar")
            {
                int scarX = cx + eyeSpacing;
                Color32 scarColor = new Color32(180, 80, 80, 240);
                for (int y = eyeY - (int)(s * 0.10f); y <= eyeY + (int)(s * 0.10f); y++)
                {
                    SetPixelSafe(px, s, s, scarX + (y % 3 == 0 ? 1 : 0), y, scarColor);
                }

                if (detailId == "cross_scar")
                {
                    for (int x = scarX - (int)(s * 0.05f); x <= scarX + (int)(s * 0.05f); x++)
                    {
                        SetPixelSafe(px, s, s, x, eyeY + 2, scarColor);
                    }
                }
            }
            else if (detailId == "pilot_goggles")
            {
                int goggleY = cy + (int)(s * 0.20f);
                Color32 goggleBrass = new Color32(195, 150, 60, 255);
                Color32 goggleGlass = new Color32(90, 175, 215, 255);
                Color32 strapColor = new Color32(50, 35, 25, 255);

                for (int x = (int)(s * 0.2f); x <= (int)(s * 0.8f); x++)
                {
                    SetPixelSafe(px, s, s, x, goggleY, strapColor);
                    SetPixelSafe(px, s, s, x, goggleY + 1, strapColor);
                }

                for (int side = -1; side <= 1; side += 2)
                {
                    int gx = cx + side * (int)(s * 0.10f);
                    int gr = (int)(s * 0.065f);
                    for (int y = goggleY - gr; y <= goggleY + gr; y++)
                    {
                        for (int x = gx - gr; x <= gx + gr; x++)
                        {
                            int d2 = (x - gx) * (x - gx) + (y - goggleY) * (y - goggleY);
                            if (d2 <= gr * gr)
                            {
                                SetPixelSafe(px, s, s, x, y, d2 > (gr - 2) * (gr - 2) ? goggleBrass : goggleGlass);
                            }
                        }
                    }
                }
            }
            else if (detailId == "war_paint")
            {
                Color32 paintColor = new Color32(190, 45, 35, 210);
                for (int x = cx - (int)(s * 0.20f); x <= cx + (int)(s * 0.20f); x++)
                {
                    if (Mathf.Abs(x - cx) > s * 0.06f)
                    {
                        SetPixelSafe(px, s, s, x, eyeY - (int)(s * 0.05f), paintColor);
                        SetPixelSafe(px, s, s, x, eyeY - (int)(s * 0.05f) + 1, paintColor);
                    }
                }
            }
        }

        private static void DrawPortraitFacialHair(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            if (lib != null && app.facialHairIndex >= 0 && app.facialHairIndex < lib.facialHairs.Count)
            {
                Sprite customSprite = lib.facialHairs[app.facialHairIndex].portraitSprite;
                if (customSprite != null && BlitSprite(px, s, s, customSprite, app.hairColor))
                    return;
            }

            string beardId = app.facialHairId ?? "none";
            if (beardId == "none") return;

            int cx = s / 2;
            int cy = (int)(s * 0.58f);
            Color32 beardCol = app.hairColor;
            Color32 stubbleCol = MultiplyColor(app.hairColor, 0.65f);
            stubbleCol.a = 160;

            int chinY = cy - (int)(s * 0.24f);

            if (beardId == "stubble")
            {
                for (int y = chinY - 4; y <= cy - (int)(s * 0.10f); y++)
                {
                    for (int x = cx - (int)(s * 0.18f); x <= cx + (int)(s * 0.18f); x++)
                    {
                        if ((x + y) % 2 == 0 && GetPixelAlpha(px, s, s, x, y) > 100)
                            BlendPixel(px, s, s, x, y, stubbleCol);
                    }
                }
            }
            else if (beardId == "goatee")
            {
                for (int y = chinY - 6; y <= cy - (int)(s * 0.12f); y++)
                {
                    int bw = (int)(s * 0.07f);
                    for (int x = cx - bw; x <= cx + bw; x++)
                    {
                        if (GetPixelAlpha(px, s, s, x, y) > 100)
                            SetPixelSafe(px, s, s, x, y, beardCol);
                    }
                }
            }
            else if (beardId == "mustache")
            {
                int mouthY = cy - (int)(s * 0.15f);
                for (int y = mouthY + 2; y <= mouthY + 6; y++)
                {
                    for (int x = cx - (int)(s * 0.11f); x <= cx + (int)(s * 0.11f); x++)
                    {
                        SetPixelSafe(px, s, s, x, y, beardCol);
                    }
                }
            }
            else if (beardId == "full_beard" || beardId == "braided_beard")
            {
                int beardTop = cy - (int)(s * 0.11f);
                int beardBottom = chinY - (beardId == "braided_beard" ? 14 : 8);

                for (int y = beardBottom; y <= beardTop; y++)
                {
                    float factor = 1f - (float)(y - beardBottom) / (beardTop - beardBottom);
                    int halfWidth = (int)(s * 0.18f - factor * (s * 0.06f));

                    for (int x = cx - halfWidth; x <= cx + halfWidth; x++)
                    {
                        if (y > cy - (int)(s * 0.16f) && Mathf.Abs(x - cx) < s * 0.04f)
                            continue;

                        SetPixelSafe(px, s, s, x, y, beardCol);
                    }
                }
            }
        }

        private static void DrawPortraitHair(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            if (lib != null && app.hairStyleIndex >= 0 && app.hairStyleIndex < lib.hairStyles.Count)
            {
                Sprite customSprite = lib.hairStyles[app.hairStyleIndex].portraitSprite;
                if (customSprite != null && BlitSprite(px, s, s, customSprite, app.hairColor))
                    return;
            }

            string hairId = app.hairStyleId ?? "short_01";
            if (hairId == "bald") return;

            int cx = s / 2;
            int cy = (int)(s * 0.58f);
            Color32 hair = app.hairColor;
            Color32 hairHighlight = MultiplyColor(hair, 1.25f);

            int headTop = cy + (int)(s * 0.28f * app.bodyScale);
            int headW = (int)(s * 0.24f * app.bodyScale);

            int hairCapTop = headTop + 6;
            for (int y = cy + (int)(s * 0.10f); y <= hairCapTop; y++)
            {
                float dy = (float)(y - cy) / (hairCapTop - cy);
                int hw = (int)(headW * (1.08f - dy * dy * 0.2f));

                for (int x = cx - hw; x <= cx + hw; x++)
                {
                    Color32 c = (y > hairCapTop - 4) ? hairHighlight : hair;
                    SetPixelSafe(px, s, s, x, y, c);
                }
            }

            if (hairId == "short_01" || hairId == "messy")
            {
                int bangY = cy + (int)(s * 0.16f);
                for (int x = cx - headW + 4; x <= cx + headW - 4; x++)
                {
                    int drop = (hairId == "messy" ? (x * 7) % 9 : (x % 4));
                    for (int y = bangY - drop; y <= bangY + 4; y++)
                    {
                        SetPixelSafe(px, s, s, x, y, hair);
                    }
                }
            }
            else if (hairId == "ponytail" || hairId == "topknot")
            {
                int knotX = cx + (hairId == "ponytail" ? (int)(s * 0.14f) : 0);
                int knotY = hairCapTop + (hairId == "topknot" ? 8 : 2);
                int kr = (int)(s * 0.08f);

                for (int y = knotY - kr; y <= knotY + kr; y++)
                {
                    for (int x = knotX - kr; x <= knotX + kr; x++)
                    {
                        if ((x - knotX) * (x - knotX) + (y - knotY) * (y - knotY) <= kr * kr)
                            SetPixelSafe(px, s, s, x, y, hair);
                    }
                }
            }
            else if (hairId == "mohawk")
            {
                int crestW = (int)(s * 0.05f);
                int crestTop = hairCapTop + 14;
                for (int y = cy + (int)(s * 0.05f); y <= crestTop; y++)
                {
                    for (int x = cx - crestW; x <= cx + crestW; x++)
                    {
                        SetPixelSafe(px, s, s, x, y, hairHighlight);
                    }
                }
            }
            else if (hairId == "braids" || hairId == "dreadlocks" || hairId == "long_wild")
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    int bx = cx + side * (headW - 2);
                    for (int y = (int)(s * 0.20f); y <= headTop; y++)
                    {
                        for (int x = bx - 6; x <= bx + 6; x++)
                        {
                            SetPixelSafe(px, s, s, x, y, hair);
                        }
                    }
                }
            }
        }

        // =========================================================================
        // PERSONAJE COMPLETO EN LA NAVE (64x96)
        // =========================================================================

        private static void DrawFullBodyToken(Color32[] px, int w, int h, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            if (lib != null && app.outfitIndex >= 0 && app.outfitIndex < lib.outfits.Count)
            {
                Sprite customFull = lib.outfits[app.outfitIndex].fullBodySprite;
                if (customFull != null && BlitSprite(px, w, h, customFull, app.outfitPrimaryColor))
                    return;
            }

            int cx = w / 2; // 32
            Color32 skin = app.skinColor;
            Color32 skinShadow = MultiplyColor(skin, 0.82f);
            Color32 clothPrimary = app.outfitPrimaryColor;
            Color32 clothSecondary = app.outfitSecondaryColor;
            Color32 bootsColor = new Color32(32, 26, 22, 255);
            Color32 beltColor = new Color32(45, 36, 28, 255);
            Color32 buckleColor = new Color32(200, 160, 50, 255);
            Color32 hair = app.hairColor;
            Color32 eyeColor = new Color32(30, 25, 25, 255);

            // Parámetros morfológicos según Tipo de Cuerpo para el muñeco en la nave:
            int legInnerSpacing = 4;
            int legWidth = 8;
            int waistHalfWidth = 12;
            int shoulderHalfWidth = 13;
            int armWidth = 4;
            int neckHalfWidth = 4;
            int headRadiusX = 9;

            if (app.bodyTypeId == "slender")
            {
                legInnerSpacing = 4;
                legWidth = 6;              // Piernas más delgadas
                waistHalfWidth = 9;         // Torso estrecho
                shoulderHalfWidth = 11;
                armWidth = 3;              // Brazos delgados
                neckHalfWidth = 3;
                headRadiusX = 8;           // Cabeza más fina
            }
            else if (app.bodyTypeId == "muscular")
            {
                legInnerSpacing = 4;
                legWidth = 8;
                waistHalfWidth = 11;        // Cintura ceñida
                shoulderHalfWidth = 17;    // Hombros anchos en V pronunciada
                armWidth = 5;              // Brazos fuertes y definidos
                neckHalfWidth = 5;
                headRadiusX = 9;
            }
            else if (app.bodyTypeId == "heavy")
            {
                legInnerSpacing = 3;
                legWidth = 11;             // Piernas gruesas
                waistHalfWidth = 16;        // Torso y cintura macizos y anchos
                shoulderHalfWidth = 17;
                armWidth = 5;
                neckHalfWidth = 7;
                headRadiusX = 11;          // Cabeza más ancha
            }

            // 1. Botas / Pies (y: 2 a 14)
            for (int y = 2; y <= 14; y++)
            {
                for (int x = cx - legInnerSpacing - legWidth - 1; x <= cx - legInnerSpacing; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
                for (int x = cx + legInnerSpacing; x <= cx + legInnerSpacing + legWidth + 1; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
            }

            // 2. Piernas / Pantalones (y: 15 a 38)
            for (int y = 15; y <= 38; y++)
            {
                for (int x = cx - legInnerSpacing - legWidth; x <= cx - legInnerSpacing; x++)
                {
                    Color32 c = (x == cx - legInnerSpacing || x == cx - legInnerSpacing - legWidth) ? MultiplyColor(clothSecondary, 0.8f) : clothSecondary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
                for (int x = cx + legInnerSpacing; x <= cx + legInnerSpacing + legWidth; x++)
                {
                    Color32 c = (x == cx + legInnerSpacing || x == cx + legInnerSpacing + legWidth) ? MultiplyColor(clothSecondary, 0.8f) : clothSecondary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // 3. Cinturón y Hebilla (y: 39 a 43)
            for (int y = 39; y <= 43; y++)
            {
                for (int x = cx - waistHalfWidth; x <= cx + waistHalfWidth; x++)
                {
                    SetPixelSafe(px, w, h, x, y, beltColor);
                }
                for (int x = cx - 2; x <= cx + 2; x++)
                {
                    SetPixelSafe(px, w, h, x, y, buckleColor);
                }
            }

            string tokenOutfitId = app.outfitId ?? "pilot_tunic";
            Color32 brassToken = new Color32(230, 185, 60, 255);
            Color32 steelToken = new Color32(115, 122, 132, 255);
            Color32 rivetToken = new Color32(230, 235, 245, 255);

            // Extensiones inferiores específicas de ciertos atuendos (Faldas nómadas / Faldones de abrigo):
            if (tokenOutfitId == "nomad_robes")
            {
                // Ropajes Nómadas: Falda/túnica larga que baja cubriendo los muslos hasta y = 26
                for (int y = 26; y <= 43; y++)
                {
                    for (int x = cx - waistHalfWidth - 1; x <= cx + waistHalfWidth + 1; x++)
                    {
                        Color32 c = (y == 26 || Mathf.Abs(x - cx) > waistHalfWidth) ? MultiplyColor(clothPrimary, 0.82f) : clothPrimary;
                        SetPixelSafe(px, w, h, x, y, c);
                    }
                }
            }
            else if (tokenOutfitId == "sailor_coat")
            {
                // Capote Marinero: Faldones laterales largos del abrigo que caen hasta las rodillas (y = 20)
                for (int y = 20; y <= 43; y++)
                {
                    for (int x = cx - waistHalfWidth - 2; x <= cx - legInnerSpacing - 3; x++)
                        SetPixelSafe(px, w, h, x, y, clothPrimary);
                    for (int x = cx + legInnerSpacing + 3; x <= cx + waistHalfWidth + 2; x++)
                        SetPixelSafe(px, w, h, x, y, clothPrimary);
                }
            }

            // 4. Torso / Atuendo (y: 44 a 65)
            for (int y = 44; y <= 65; y++)
            {
                float t = (float)(y - 44) / (65 - 44);
                int currentTorsoHalfWidth = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);

                for (int x = cx - currentTorsoHalfWidth; x <= cx + currentTorsoHalfWidth; x++)
                {
                    Color32 c = clothPrimary;

                    if (tokenOutfitId == "mechanic_overalls")
                    {
                        // Tirantes verticales sobre camiseta
                        bool isStrap = Mathf.Abs(Mathf.Abs(x - cx) - 6) <= 1;
                        c = isStrap ? clothSecondary : new Color32(45, 50, 58, 255);
                    }
                    else if (tokenOutfitId == "wanderer_vest")
                    {
                        // Chaleco abierto: centro en color secundario, laterales en color principal
                        c = (Mathf.Abs(x - cx) <= 4) ? clothSecondary : clothPrimary;
                    }
                    else
                    {
                        // Solapa central estándar
                        if (Mathf.Abs(x - cx) <= 2) c = clothSecondary;
                    }

                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // Detalles superpuestos en el torso del muñeco:
            if (tokenOutfitId == "pilot_tunic")
            {
                // Hombreras / Galones en hombros y botones dorados
                for (int x = cx - shoulderHalfWidth; x <= cx - shoulderHalfWidth + 4; x++)
                    SetPixelSafe(px, w, h, x, 65, clothSecondary);
                for (int x = cx + shoulderHalfWidth - 4; x <= cx + shoulderHalfWidth; x++)
                    SetPixelSafe(px, w, h, x, 65, clothSecondary);

                SetPixelSafe(px, w, h, cx + 2, 50, brassToken);
                SetPixelSafe(px, w, h, cx + 2, 56, brassToken);
                SetPixelSafe(px, w, h, cx + 2, 62, brassToken);
            }
            else if (tokenOutfitId == "nomad_robes")
            {
                // Bufanda envolvente alrededor del cuello y pecho
                for (int y = 63; y <= 70; y++)
                {
                    for (int x = cx - 11; x <= cx + 11; x++)
                        SetPixelSafe(px, w, h, x, y, clothSecondary);
                }
            }
            else if (tokenOutfitId == "scrap_armor")
            {
                // Hombrera metálica masiva en hombro izquierdo
                for (int y = 57; y <= 66; y++)
                {
                    for (int x = cx - shoulderHalfWidth - armWidth - 2; x <= cx - shoulderHalfWidth + 2; x++)
                        SetPixelSafe(px, w, h, x, y, steelToken);
                }
                SetPixelSafe(px, w, h, cx - shoulderHalfWidth - armWidth - 1, 65, rivetToken);
                SetPixelSafe(px, w, h, cx - shoulderHalfWidth + 1, 65, rivetToken);

                // Peto de chatarra en el pecho
                for (int y = 49; y <= 60; y++)
                {
                    for (int x = cx - 7; x <= cx + 7; x++)
                        SetPixelSafe(px, w, h, x, y, steelToken);
                }
                SetPixelSafe(px, w, h, cx - 5, 58, rivetToken);
                SetPixelSafe(px, w, h, cx + 5, 58, rivetToken);
            }
            else if (tokenOutfitId == "wanderer_vest")
            {
                // Bandolera diagonal cruzada en el pecho
                for (int y = 44; y <= 65; y++)
                {
                    int bx = cx + (int)((55 - y) * 0.7f);
                    SetPixelSafe(px, w, h, bx, y, new Color32(40, 32, 24, 255));
                    SetPixelSafe(px, w, h, bx + 1, y, new Color32(40, 32, 24, 255));
                    if (y % 4 == 0) SetPixelSafe(px, w, h, bx, y, brassToken);
                }
            }

            // 5. Brazos y Manos (y: 42 a 63)
            for (int y = 42; y <= 63; y++)
            {
                float t = (float)(Mathf.Clamp(y, 44, 65) - 44) / (65 - 44);
                int currentTorsoHalfWidth = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);

                // Mecánicos y vagabundos tienen mangas arremangadas (piel visible en antebrazos)
                Color32 armCol = clothPrimary;
                if (y <= 46) armCol = skin;
                else if ((tokenOutfitId == "mechanic_overalls" || tokenOutfitId == "wanderer_vest") && y <= 54)
                    armCol = skin;

                for (int x = cx - currentTorsoHalfWidth - armWidth; x <= cx - currentTorsoHalfWidth - 1; x++)
                    SetPixelSafe(px, w, h, x, y, armCol);
                for (int x = cx + currentTorsoHalfWidth + 1; x <= cx + currentTorsoHalfWidth + armWidth; x++)
                    SetPixelSafe(px, w, h, x, y, armCol);
            }

            // 6. Cuello (y: 66 a 69)
            for (int y = 66; y <= 69; y++)
            {
                for (int x = cx - neckHalfWidth; x <= cx + neckHalfWidth; x++)
                {
                    SetPixelSafe(px, w, h, x, y, skin);
                }
            }

            // 7. Cabeza y Cara (y: 70 a 86)
            headRadiusX = (int)(headRadiusX * app.bodyScale);
            int headRadiusY = (int)(8 * app.bodyScale);
            int headCenterY = 78;

            for (int y = headCenterY - headRadiusY; y <= headCenterY + headRadiusY; y++)
            {
                for (int x = cx - headRadiusX; x <= cx + headRadiusX; x++)
                {
                    float dx = (float)(x - cx) / headRadiusX;
                    float dy = (float)(y - headCenterY) / headRadiusY;
                    if (dx * dx + dy * dy <= 1.0f)
                    {
                        Color32 c = (Mathf.Abs(dx) > 0.85f || dy < -0.7f) ? skinShadow : skin;
                        SetPixelSafe(px, w, h, x, y, c);
                    }
                }
            }

            // 8. Ojos (y: 77 a 78)
            SetPixelSafe(px, w, h, cx - 4, 78, eyeColor);
            SetPixelSafe(px, w, h, cx - 4, 77, eyeColor);
            SetPixelSafe(px, w, h, cx + 4, 78, eyeColor);
            SetPixelSafe(px, w, h, cx + 4, 77, eyeColor);

            // 9. Vello Facial / Barba en Token (y: 70 a 75)
            string beardId = app.facialHairId ?? "none";
            if (beardId != "none")
            {
                for (int y = 70; y <= 74; y++)
                {
                    int bw = (beardId == "goatee") ? 3 : 7;
                    for (int x = cx - bw; x <= cx + bw; x++)
                    {
                        if (x != cx || y < 73)
                            SetPixelSafe(px, w, h, x, y, hair);
                    }
                }
            }

            // 10. Detalles Faciales en Token (Cicatrices, Parches, Gafas)
            string detailId = app.faceDetailId ?? "none";
            if (detailId == "eyepatch")
            {
                // Parche negro en ojo izquierdo
                for (int y = 76; y <= 79; y++)
                {
                    for (int x = cx - 6; x <= cx - 3; x++)
                    {
                        SetPixelSafe(px, w, h, x, y, new Color32(20, 20, 25, 255));
                    }
                }
            }
            else if (detailId == "eye_scar" || detailId == "cross_scar")
            {
                Color32 scarCol = new Color32(190, 70, 70, 240);
                for (int y = 74; y <= 82; y++)
                {
                    SetPixelSafe(px, w, h, cx + 4, y, scarCol);
                }
            }
            else if (detailId == "pilot_goggles")
            {
                // Gafas levantadas sobre la frente
                Color32 goggleBrass = new Color32(200, 160, 50, 255);
                Color32 goggleGlass = new Color32(80, 180, 220, 255);
                for (int x = cx - 8; x <= cx + 8; x++) SetPixelSafe(px, w, h, x, 84, goggleBrass);
                SetPixelSafe(px, w, h, cx - 4, 84, goggleGlass);
                SetPixelSafe(px, w, h, cx - 3, 84, goggleGlass);
                SetPixelSafe(px, w, h, cx + 3, 84, goggleGlass);
                SetPixelSafe(px, w, h, cx + 4, 84, goggleGlass);
            }
            else if (detailId == "war_paint")
            {
                Color32 paintCol = new Color32(180, 40, 30, 220);
                for (int x = cx - 7; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, 75, paintCol);
                for (int x = cx + 2; x <= cx + 7; x++) SetPixelSafe(px, w, h, x, 75, paintCol);
            }

            // 11. Cabello en Token (y: 80 a 92)
            string hairId = app.hairStyleId ?? "short_01";
            if (hairId != "bald")
            {
                int hairTop = 88;
                if (hairId == "mohawk" || hairId == "topknot") hairTop = 93;

                // Casquete superior de pelo
                for (int y = 80; y <= hairTop; y++)
                {
                    int hw = (hairId == "mohawk") ? 3 : 9;
                    if (y >= 86) hw -= (y - 85);
                    if (hw < 2) hw = 2;

                    for (int x = cx - hw; x <= cx + hw; x++)
                    {
                        SetPixelSafe(px, w, h, x, y, hair);
                    }
                }

                // Flequillo o lados
                if (hairId == "short_01" || hairId == "messy")
                {
                    for (int x = cx - 8; x <= cx + 8; x++)
                    {
                        SetPixelSafe(px, w, h, x, 81, hair);
                    }
                }
                else if (hairId == "ponytail")
                {
                    // Coleta cayendo por el lado derecho
                    for (int y = 72; y <= 84; y++)
                    {
                        for (int x = cx + 8; x <= cx + 11; x++)
                        {
                            SetPixelSafe(px, w, h, x, y, hair);
                        }
                    }
                }
                else if (hairId == "braids" || hairId == "dreadlocks" || hairId == "long_wild")
                {
                    // Pelo largo / rastas bajando hacia los hombros
                    for (int y = 68; y <= 82; y++)
                    {
                        for (int x = cx - 11; x <= cx - 8; x++) SetPixelSafe(px, w, h, x, y, hair);
                        for (int x = cx + 8; x <= cx + 11; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                }
            }
        }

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
                Color32 dest = px[y * width + x];
                float alpha = color.a / 255f;
                byte r = (byte)(dest.r * (1f - alpha) + color.r * alpha);
                byte g = (byte)(dest.g * (1f - alpha) + color.g * alpha);
                byte b = (byte)(dest.b * (1f - alpha) + color.b * alpha);
                px[y * width + x] = new Color32(r, g, b, 255);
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

        private static bool BlitSprite(Color32[] dest, int destW, int destH, Sprite srcSprite, Color tint)
        {
            if (srcSprite == null || srcSprite.texture == null)
                return false;

            try
            {
                Texture2D srcTex = srcSprite.texture;
                if (!srcTex.isReadable)
                    return false;

                Rect rect = srcSprite.rect;
                int sx = (int)rect.x;
                int sy = (int)rect.y;
                int sw = (int)rect.width;
                int sh = (int)rect.height;

                Color[] srcPixels = srcTex.GetPixels(sx, sy, sw, sh);

                for (int y = 0; y < destH; y++)
                {
                    int srcY = (int)((float)y / destH * sh);
                    for (int x = 0; x < destW; x++)
                    {
                        int srcX = (int)((float)x / destW * sw);
                        Color c = srcPixels[srcY * sw + srcX] * tint;
                        if (c.a > 0.05f)
                        {
                            BlendPixel(dest, destW, destH, x, y, (Color32)c);
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
