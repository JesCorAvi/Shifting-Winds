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

        public static CharacterCustomizationLibrary DefaultLibrary;

        public static CharacterCustomizationLibrary ResolveLibrary(CharacterCustomizationLibrary lib)
        {
            if (lib != null) return lib;
            if (DefaultLibrary != null) return DefaultLibrary;
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<CharacterCustomizationLibrary>("Assets/Data/CharacterCustomizationLibrary.asset");
#else
            return null;
#endif
        }

        public static CustomizationPartOption GetBodyOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.bodyTypes == null || lib.bodyTypes.Count == 0 || app == null)
                return null;

            if (app.bodyTypeIndex >= 0 && app.bodyTypeIndex < lib.bodyTypes.Count && lib.bodyTypes[app.bodyTypeIndex].id == app.bodyTypeId)
                return lib.bodyTypes[app.bodyTypeIndex];

            CustomizationPartOption found = lib.bodyTypes.Find(b => b.id == app.bodyTypeId);
            if (found != null) return found;

            return lib.bodyTypes[0];
        }

        public static CustomizationPartOption GetOutfitOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.outfits == null || lib.outfits.Count == 0 || app == null)
                return null;
            if (app.outfitIndex >= 0 && app.outfitIndex < lib.outfits.Count)
                return lib.outfits[app.outfitIndex];
            return lib.outfits.Find(o => o.id == app.outfitId);
        }

        public static CustomizationPartOption GetHairOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.hairStyles == null || lib.hairStyles.Count == 0 || app == null)
                return null;
            if (app.hairStyleIndex >= 0 && app.hairStyleIndex < lib.hairStyles.Count)
                return lib.hairStyles[app.hairStyleIndex];
            return lib.hairStyles.Find(h => h.id == app.hairStyleId);
        }

        public static CustomizationPartOption GetFacialHairOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.facialHairs == null || lib.facialHairs.Count == 0 || app == null)
                return null;
            if (app.facialHairIndex >= 0 && app.facialHairIndex < lib.facialHairs.Count)
                return lib.facialHairs[app.facialHairIndex];
            return lib.facialHairs.Find(f => f.id == app.facialHairId);
        }

        public static CustomizationPartOption GetFaceDetailOption(CharacterCustomizationLibrary lib, CrewAppearance app)
        {
            if (lib == null || lib.faceDetails == null || lib.faceDetails.Count == 0 || app == null)
                return null;
            if (app.faceDetailIndex >= 0 && app.faceDetailIndex < lib.faceDetails.Count)
                return lib.faceDetails[app.faceDetailIndex];
            return lib.faceDetails.Find(f => f.id == app.faceDetailId);
        }

        public static string GetAppearanceKey(CrewAppearance app, bool isPortrait)
        {
            return GetAppearanceKey(app, null, isPortrait);
        }

        public static string GetAppearanceKey(CrewAppearance app, CharacterCustomizationLibrary lib, bool isPortrait)
        {
            if (app == null) return "default";
            lib = ResolveLibrary(lib);
            int bodySpr = 0, outfitSpr = 0, hairSpr = 0, beardSpr = 0, detailSpr = 0;
            if (lib != null)
            {
                var b = GetBodyOption(lib, app);
                if (b != null) bodySpr = isPortrait ? (b.portraitSprite != null ? b.portraitSprite.GetInstanceID() : 0) : (b.fullBodySprite != null ? b.fullBodySprite.GetInstanceID() : 0);

                var o = GetOutfitOption(lib, app);
                if (o != null) outfitSpr = isPortrait ? (o.portraitSprite != null ? o.portraitSprite.GetInstanceID() : 0) : (o.fullBodySprite != null ? o.fullBodySprite.GetInstanceID() : 0);

                var h = GetHairOption(lib, app);
                if (h != null) hairSpr = isPortrait ? (h.portraitSprite != null ? h.portraitSprite.GetInstanceID() : 0) : (h.fullBodySprite != null ? h.fullBodySprite.GetInstanceID() : 0);

                var f = GetFacialHairOption(lib, app);
                if (f != null) beardSpr = isPortrait ? (f.portraitSprite != null ? f.portraitSprite.GetInstanceID() : 0) : (f.fullBodySprite != null ? f.fullBodySprite.GetInstanceID() : 0);

                var d = GetFaceDetailOption(lib, app);
                if (d != null) detailSpr = isPortrait ? (d.portraitSprite != null ? d.portraitSprite.GetInstanceID() : 0) : (d.fullBodySprite != null ? d.fullBodySprite.GetInstanceID() : 0);
            }

            return $"{(isPortrait ? "P" : "C")}_{app.bodyTypeId}_{bodySpr}_{app.skinToneIndex}_{ColorUtility.ToHtmlStringRGBA(app.skinColor)}_" +
                   $"{app.hairStyleIndex}_{app.hairStyleId}_{hairSpr}_{ColorUtility.ToHtmlStringRGBA(app.hairColor)}_" +
                   $"{app.facialHairIndex}_{app.facialHairId}_{beardSpr}_{app.faceDetailIndex}_{app.faceDetailId}_{detailSpr}_" +
                   $"{app.outfitIndex}_{app.outfitId}_{outfitSpr}_" +
                   $"{ColorUtility.ToHtmlStringRGBA(app.outfitPrimaryColor)}_{ColorUtility.ToHtmlStringRGBA(app.outfitSecondaryColor)}_{app.bodyScale:F2}";
        }

        /// <summary>
        /// Genera o recupera de caché el retrato (busto/cabeza) para un tripulante.
        /// </summary>
        public static Sprite GeneratePortrait(CrewAppearance appearance, CharacterCustomizationLibrary library, int size = 256)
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
        }

        /// <summary>
        /// Genera o recupera de caché el sprite de cuerpo completo para la nave (64x96).
        /// </summary>
        public static Sprite GenerateCharacterToken(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = 64, int height = 76)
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
        }

        // =========================================================================
        // RETRATO DE BUSTO (128x128)
        // =========================================================================

        private static bool DrawPortraitOutfit(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            CustomizationPartOption outfitOpt = GetOutfitOption(lib, app);
            if (outfitOpt != null && outfitOpt.portraitSprite != null)
            {
                Color tint = outfitOpt.tintWithColor ? (Color)app.outfitPrimaryColor : Color.white;
                if (BlitSprite(px, s, s, outfitOpt.portraitSprite, tint, true, false))
                    return true;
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
            return false;
        }

        private static bool DrawPortraitHeadAndNeck(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            CustomizationPartOption bodyOpt = GetBodyOption(lib, app);
            if (bodyOpt != null && bodyOpt.portraitSprite != null)
            {
                Color tint = bodyOpt.tintWithColor ? (Color)app.skinColor : Color.white;
                if (BlitSprite(px, s, s, bodyOpt.portraitSprite, tint, true, false))
                    return true;
            }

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
            return false;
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
            CustomizationPartOption detailOpt = GetFaceDetailOption(lib, app);
            if (detailOpt != null && detailOpt.portraitSprite != null)
            {
                Color tint = detailOpt.tintWithColor ? (Color)app.skinColor : Color.white;
                if (BlitSprite(px, s, s, detailOpt.portraitSprite, tint, true, false))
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
            CustomizationPartOption beardOpt = GetFacialHairOption(lib, app);
            if (beardOpt != null && beardOpt.portraitSprite != null)
            {
                Color tint = beardOpt.tintWithColor ? (Color)app.hairColor : Color.white;
                if (BlitSprite(px, s, s, beardOpt.portraitSprite, tint, true, false))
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
            CustomizationPartOption hairOpt = GetHairOption(lib, app);
            if (hairOpt != null && hairOpt.portraitSprite != null)
            {
                Color tint = hairOpt.tintWithColor ? (Color)app.hairColor : Color.white;
                if (BlitSprite(px, s, s, hairOpt.portraitSprite, tint, true, false))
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
        // PERSONAJE COMPLETO EN LA NAVE (64x76) - ESTILO PIXEL ART CHIBI 16-BIT
        // =========================================================================

        private static void DrawFullBodyToken(Color32[] px, int w, int h, CrewAppearance app, CharacterCustomizationLibrary lib)
        {
            CustomizationPartOption bodyOpt = GetBodyOption(lib, app);
            CustomizationPartOption outfitOpt = GetOutfitOption(lib, app);
            CustomizationPartOption hairOpt = GetHairOption(lib, app);
            CustomizationPartOption beardOpt = GetFacialHairOption(lib, app);
            CustomizationPartOption detailOpt = GetFaceDetailOption(lib, app);

            bool hasCustomBody = bodyOpt != null && bodyOpt.fullBodySprite != null;

            if (hasCustomBody)
            {
                Color bodyTint = bodyOpt.tintWithColor ? (Color)app.skinColor : Color.white;
                BlitSprite(px, w, h, bodyOpt.fullBodySprite, bodyTint, true, true);

                if (outfitOpt != null && outfitOpt.fullBodySprite != null)
                {
                    Color outfitTint = outfitOpt.tintWithColor ? (Color)app.outfitPrimaryColor : Color.white;
                    BlitSprite(px, w, h, outfitOpt.fullBodySprite, outfitTint, true, true);
                }

                if (detailOpt != null && detailOpt.fullBodySprite != null)
                {
                    BlitSprite(px, w, h, detailOpt.fullBodySprite, Color.white, true, true);
                }

                if (beardOpt != null && beardOpt.fullBodySprite != null)
                {
                    Color beardTint = beardOpt.tintWithColor ? (Color)app.hairColor : Color.white;
                    BlitSprite(px, w, h, beardOpt.fullBodySprite, beardTint, true, true);
                }

                if (hairOpt != null && hairOpt.fullBodySprite != null)
                {
                    Color hairTint = hairOpt.tintWithColor ? (Color)app.hairColor : Color.white;
                    BlitSprite(px, w, h, hairOpt.fullBodySprite, hairTint, true, true);
                }

                return;
            }

            if (outfitOpt != null && outfitOpt.fullBodySprite != null)
            {
                Color outfitTint = outfitOpt.tintWithColor ? (Color)app.outfitPrimaryColor : Color.white;
                if (BlitSprite(px, w, h, outfitOpt.fullBodySprite, outfitTint, true, true))
                    return;
            }

            int cx = w / 2; // 32
            Color32 skin = app.skinColor;
            Color32 skinShadow = MultiplyColor(skin, 0.82f);
            Color32 hair = app.hairColor;
            Color32 hairShadow = MultiplyColor(hair, 0.72f);
            Color32 hairHigh = LerpColor(hair, new Color32(255, 255, 255, 255), 0.35f);

            Color32 clothPrimary = app.outfitPrimaryColor;
            Color32 clothSecondary = app.outfitSecondaryColor;
            Color32 clothPrimaryShadow = MultiplyColor(clothPrimary, 0.78f);
            Color32 clothSecondaryShadow = MultiplyColor(clothSecondary, 0.78f);

            Color32 bootsColor = new Color32(28, 34, 45, 255);
            Color32 bootsHighlight = new Color32(48, 58, 78, 255);
            Color32 bootsSole = new Color32(16, 20, 28, 255);
            Color32 pantsColor = new Color32(45, 52, 62, 255);
            Color32 pantsShadow = new Color32(30, 36, 44, 255);
            Color32 beltColor = new Color32(24, 24, 28, 255);
            Color32 buckleColor = new Color32(235, 185, 55, 255);
            Color32 brassColor = new Color32(235, 185, 55, 255);
            Color32 steelColor = new Color32(140, 150, 160, 255);
            Color32 whiteColor = new Color32(245, 245, 250, 255);
            Color32 darkBlack = new Color32(18, 18, 22, 255);

            // Proporciones morfológicas según Tipo de Cuerpo
            int legWidth = 6;
            int legSpacing = 3;
            int waistHalfWidth = 9;
            int shoulderHalfWidth = 12;
            int armWidth = 3;
            int headRadiusX = 9;
            int headRadiusY = 8;

            string bodyTypeId = app.bodyTypeId ?? "normal";
            if (bodyTypeId == "slender")
            {
                legWidth = 5;
                waistHalfWidth = 8;
                shoulderHalfWidth = 10;
                armWidth = 3;
                headRadiusX = 8;
            }
            else if (bodyTypeId == "muscular")
            {
                legWidth = 7;
                waistHalfWidth = 9;
                shoulderHalfWidth = 14;
                armWidth = 4;
                headRadiusX = 9;
            }
            else if (bodyTypeId == "heavy")
            {
                legWidth = 8;
                legSpacing = 2;
                waistHalfWidth = 12;
                shoulderHalfWidth = 14;
                armWidth = 4;
                headRadiusX = 10;
            }

            // 1. Botas / Pies (y: 1 a 10)
            // Bota izquierda
            SetPixelSafe(px, w, h, cx - legSpacing - legWidth - 1, 1, bootsSole);
            for (int x = cx - legSpacing - legWidth; x <= cx - legSpacing; x++) SetPixelSafe(px, w, h, x, 1, bootsSole);
            for (int y = 2; y <= 5; y++)
            {
                for (int x = cx - legSpacing - legWidth - 1; x <= cx - legSpacing; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
            }
            for (int y = 2; y <= 4; y++)
            {
                SetPixelSafe(px, w, h, cx - legSpacing - legWidth - 2, y, bootsColor);
            }
            for (int y = 6; y <= 10; y++)
            {
                for (int x = cx - legSpacing - legWidth; x <= cx - legSpacing; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
                SetPixelSafe(px, w, h, cx - legSpacing - legWidth, y, bootsHighlight);
            }

            // Bota derecha
            for (int x = cx + legSpacing; x <= cx + legSpacing + legWidth; x++) SetPixelSafe(px, w, h, x, 1, bootsSole);
            SetPixelSafe(px, w, h, cx + legSpacing + legWidth + 1, 1, bootsSole);
            for (int y = 2; y <= 5; y++)
            {
                for (int x = cx + legSpacing; x <= cx + legSpacing + legWidth + 1; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
            }
            for (int y = 2; y <= 4; y++)
            {
                SetPixelSafe(px, w, h, cx + legSpacing + legWidth + 2, y, bootsColor);
            }
            for (int y = 6; y <= 10; y++)
            {
                for (int x = cx + legSpacing; x <= cx + legSpacing + legWidth; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
                SetPixelSafe(px, w, h, cx + legSpacing + 1, y, bootsHighlight);
            }

            // 2. Piernas / Pantalones (y: 11 a 26)
            for (int y = 11; y <= 26; y++)
            {
                for (int x = cx - legSpacing - legWidth; x <= cx - legSpacing; x++)
                {
                    Color32 c = (x >= cx - legSpacing - 1) ? pantsShadow : pantsColor;
                    SetPixelSafe(px, w, h, x, y, c);
                }
                for (int x = cx + legSpacing; x <= cx + legSpacing + legWidth; x++)
                {
                    Color32 c = (x <= cx + legSpacing + 1) ? pantsShadow : pantsColor;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }
            for (int y = 24; y <= 26; y++)
            {
                for (int x = cx - legSpacing; x <= cx + legSpacing; x++) SetPixelSafe(px, w, h, x, y, pantsShadow);
            }

            string outfitId = app.outfitId ?? "pilot_tunic";

            // Faldones de abrigo o túnica nómada
            if (outfitId == "nomad_robes")
            {
                for (int y = 16; y <= 26; y++)
                {
                    for (int x = cx - waistHalfWidth - 1; x <= cx + waistHalfWidth + 1; x++)
                    {
                        Color32 c = (Mathf.Abs(x - cx) >= waistHalfWidth) ? clothSecondary : clothPrimary;
                        SetPixelSafe(px, w, h, x, y, c);
                    }
                }
            }
            else if (outfitId == "sailor_coat")
            {
                for (int y = 14; y <= 26; y++)
                {
                    for (int x = cx - waistHalfWidth - 2; x <= cx - legSpacing - 1; x++) SetPixelSafe(px, w, h, x, y, clothPrimary);
                    for (int x = cx + legSpacing + 1; x <= cx + waistHalfWidth + 2; x++) SetPixelSafe(px, w, h, x, y, clothPrimary);
                }
            }

            // 3. Cinturón y Hebilla (y: 27 a 30)
            for (int y = 27; y <= 30; y++)
            {
                for (int x = cx - waistHalfWidth; x <= cx + waistHalfWidth; x++) SetPixelSafe(px, w, h, x, y, beltColor);
                for (int x = cx - 2; x <= cx + 2; x++) SetPixelSafe(px, w, h, x, y, buckleColor);
            }
            SetPixelSafe(px, w, h, cx, 28, darkBlack);
            SetPixelSafe(px, w, h, cx, 29, darkBlack);

            // 4. Torso / Atuendo (y: 31 a 48)
            for (int y = 31; y <= 48; y++)
            {
                float t = (float)(y - 31) / 17f;
                int hw = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);

                for (int x = cx - hw; x <= cx + hw; x++)
                {
                    Color32 c = clothPrimary;
                    if (x <= cx - hw + 1 || x >= cx + hw - 1)
                        c = clothPrimaryShadow;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // Detalles según Atuendo
            if (outfitId == "pilot_tunic")
            {
                for (int y = 31; y <= 47; y++) SetPixelSafe(px, w, h, cx, y, clothPrimaryShadow);
                int[] buttonY = new int[] { 34, 38, 42, 46 };
                foreach (int by in buttonY)
                {
                    for (int bx = cx - 1; bx <= cx + 1; bx++)
                    {
                        SetPixelSafe(px, w, h, bx, by, brassColor);
                        SetPixelSafe(px, w, h, bx, by + 1, brassColor);
                    }
                }
                for (int x = cx - shoulderHalfWidth; x <= cx - shoulderHalfWidth + 2; x++)
                {
                    SetPixelSafe(px, w, h, x, 47, brassColor);
                    SetPixelSafe(px, w, h, x, 48, brassColor);
                }
                for (int x = cx + shoulderHalfWidth - 2; x <= cx + shoulderHalfWidth; x++)
                {
                    SetPixelSafe(px, w, h, x, 47, brassColor);
                    SetPixelSafe(px, w, h, x, 48, brassColor);
                }
            }
            else if (outfitId == "mechanic_overalls")
            {
                for (int y = 31; y <= 48; y++)
                {
                    for (int bx = cx - 5; bx <= cx - 3; bx++) SetPixelSafe(px, w, h, bx, y, clothSecondary);
                    for (int bx = cx + 3; bx <= cx + 5; bx++) SetPixelSafe(px, w, h, bx, y, clothSecondary);
                }
                for (int y = 40; y <= 48; y++)
                {
                    for (int bx = cx - 2; bx <= cx + 2; bx++) SetPixelSafe(px, w, h, bx, y, new Color32(160, 155, 145, 255));
                }
                for (int y = 35; y <= 38; y++)
                {
                    for (int bx = cx - 6; bx <= cx - 3; bx++) SetPixelSafe(px, w, h, bx, y, new Color32(35, 45, 55, 255));
                }
            }
            else if (outfitId == "scrap_armor")
            {
                for (int y = 38; y <= 46; y++)
                {
                    for (int bx = cx - 6; bx <= cx + 6; bx++) SetPixelSafe(px, w, h, bx, y, steelColor);
                }
                SetPixelSafe(px, w, h, cx - 4, 44, buckleColor);
                SetPixelSafe(px, w, h, cx + 4, 44, buckleColor);
                for (int y = 44; y <= 49; y++)
                {
                    for (int bx = cx - shoulderHalfWidth - armWidth - 1; bx <= cx - shoulderHalfWidth + 2; bx++)
                        SetPixelSafe(px, w, h, bx, y, steelColor);
                }
                SetPixelSafe(px, w, h, cx - shoulderHalfWidth - armWidth, 48, buckleColor);
            }
            else if (outfitId == "wanderer_vest")
            {
                for (int y = 31; y <= 48; y++)
                {
                    int bx = cx + (int)((40 - y) * 0.5f);
                    SetPixelSafe(px, w, h, bx, y, new Color32(30, 35, 45, 255));
                    SetPixelSafe(px, w, h, bx + 1, y, new Color32(30, 35, 45, 255));
                    if (y % 4 == 0) SetPixelSafe(px, w, h, bx, y, brassColor);
                }
            }
            else if (outfitId == "nomad_robes")
            {
                for (int y = 46; y <= 51; y++)
                {
                    for (int bx = cx - 8; bx <= cx + 8; bx++) SetPixelSafe(px, w, h, bx, y, clothSecondary);
                }
            }

            // 5. Brazos y Manos (y: 27 a 47)
            for (int y = 27; y <= 47; y++)
            {
                float t = (float)(Mathf.Clamp(y, 31, 48) - 31) / 17f;
                int hw = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);
                int axL = cx - hw - armWidth;
                int axR = cx + hw + 1;

                if (y < 31)
                {
                    for (int bx = axL + 1; bx <= axL + armWidth; bx++) SetPixelSafe(px, w, h, bx, y, skin);
                    for (int bx = axR; bx <= axR + armWidth - 1; bx++) SetPixelSafe(px, w, h, bx, y, skin);
                }
                else
                {
                    Color32 armCol = (outfitId == "mechanic_overalls" && y <= 38) ? skin : clothPrimary;
                    for (int bx = axL; bx <= axL + armWidth - 1; bx++) SetPixelSafe(px, w, h, bx, y, armCol);
                    for (int bx = axR; bx <= axR + armWidth - 1; bx++) SetPixelSafe(px, w, h, bx, y, armCol);
                    if (y == 31)
                    {
                        for (int bx = axL; bx <= axL + armWidth - 1; bx++) SetPixelSafe(px, w, h, bx, y, clothSecondary);
                        for (int bx = axR; bx <= axR + armWidth - 1; bx++) SetPixelSafe(px, w, h, bx, y, clothSecondary);
                    }
                }
            }

            // 6. Cuello y Cuello de camisa (y: 48 a 52)
            for (int bx = cx - 4; bx <= cx + 4; bx++)
            {
                SetPixelSafe(px, w, h, bx, 48, whiteColor);
                SetPixelSafe(px, w, h, bx, 49, whiteColor);
            }
            for (int y = 50; y <= 52; y++)
            {
                for (int bx = cx - 3; bx <= cx + 3; bx++)
                {
                    Color32 c = (Mathf.Abs(bx - cx) >= 2 || y == 50) ? skinShadow : skin;
                    SetPixelSafe(px, w, h, bx, y, c);
                }
            }

            // 7. Cabeza y Rostro (y: 53 a 68)
            int headCenterY = 60;
            for (int y = 53; y <= 68; y++)
            {
                float dy = (float)(y - headCenterY) / headRadiusY;
                if (Mathf.Abs(dy) <= 1.0f)
                {
                    int hw = (int)(Mathf.Sqrt(Mathf.Max(0f, 1.0f - dy * dy)) * headRadiusX);
                    for (int x = cx - hw; x <= cx + hw; x++)
                    {
                        Color32 c = skin;
                        if (x <= cx - hw + 1 || x >= cx + hw - 1 || dy < -0.4f)
                            c = skinShadow;
                        SetPixelSafe(px, w, h, x, y, c);
                    }
                }
            }

            // Orejas
            for (int y = 58; y <= 61; y++)
            {
                SetPixelSafe(px, w, h, cx - headRadiusX - 1, y, skinShadow);
                SetPixelSafe(px, w, h, cx - headRadiusX, y, skinShadow);
                SetPixelSafe(px, w, h, cx + headRadiusX, y, skinShadow);
                SetPixelSafe(px, w, h, cx + headRadiusX + 1, y, skinShadow);
            }

            // 8. Ojos Expresivos y Vivos Estilo Pixel Chibi (y: 58 a 61)
            string detailId = app.faceDetailId ?? "none";
            Color32 irisColor = new Color32(90, 60, 40, 255);

            if (detailId == "eyepatch")
            {
                for (int y = 58; y <= 61; y++)
                {
                    for (int x = cx - 6; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, y, darkBlack);
                }
                SetPixelSafe(px, w, h, cx - 7, 61, darkBlack);
                SetPixelSafe(px, w, h, cx - 1, 60, darkBlack);
            }
            else
            {
                for (int y = 58; y <= 61; y++)
                {
                    for (int x = cx - 6; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, y, whiteColor);
                }
                for (int y = 58; y <= 60; y++)
                {
                    SetPixelSafe(px, w, h, cx - 5, y, irisColor);
                    SetPixelSafe(px, w, h, cx - 4, y, irisColor);
                }
                SetPixelSafe(px, w, h, cx - 4, 60, whiteColor);
                for (int x = cx - 6; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, 61, darkBlack);
            }

            // Ojo derecho
            for (int y = 58; y <= 61; y++)
            {
                for (int x = cx + 2; x <= cx + 6; x++) SetPixelSafe(px, w, h, x, y, whiteColor);
            }
            for (int y = 58; y <= 60; y++)
            {
                SetPixelSafe(px, w, h, cx + 3, y, irisColor);
                SetPixelSafe(px, w, h, cx + 4, y, irisColor);
            }
            SetPixelSafe(px, w, h, cx + 4, 60, whiteColor);
            for (int x = cx + 2; x <= cx + 6; x++) SetPixelSafe(px, w, h, x, 61, darkBlack);

            // Cejas (y: 63)
            for (int x = cx - 6; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, 63, hairShadow);
            for (int x = cx + 2; x <= cx + 6; x++) SetPixelSafe(px, w, h, x, 63, hairShadow);

            // Nariz y Boca
            SetPixelSafe(px, w, h, cx, 56, skinShadow);
            SetPixelSafe(px, w, h, cx - 1, 54, new Color32(160, 125, 125, 255));
            SetPixelSafe(px, w, h, cx, 54, new Color32(160, 125, 125, 255));
            SetPixelSafe(px, w, h, cx + 1, 54, new Color32(160, 125, 125, 255));

            // Cicatrices o Pintura de Guerra
            if (detailId == "eye_scar" || detailId == "cross_scar")
            {
                Color32 scarCol = new Color32(185, 65, 65, 240);
                for (int y = 56; y <= 64; y++) SetPixelSafe(px, w, h, cx + 4, y, scarCol);
                if (detailId == "cross_scar")
                {
                    for (int x = cx + 2; x <= cx + 6; x++) SetPixelSafe(px, w, h, x, 60, scarCol);
                }
            }
            else if (detailId == "war_paint")
            {
                Color32 paintCol = new Color32(195, 45, 35, 240);
                for (int x = cx - 7; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, 57, paintCol);
                for (int x = cx + 2; x <= cx + 7; x++) SetPixelSafe(px, w, h, x, 57, paintCol);
            }

            // 9. Vello Facial / Barba (y: 52 a 57)
            string beardId = app.facialHairId ?? "none";
            if (beardId == "full_beard")
            {
                for (int y = 52; y <= 57; y++)
                {
                    for (int bx = cx - 6; bx <= cx + 6; bx++) SetPixelSafe(px, w, h, bx, y, hair);
                }
                for (int bx = cx - 4; bx <= cx + 4; bx++) SetPixelSafe(px, w, h, bx, 57, hairShadow);
            }
            else if (beardId == "stubble")
            {
                for (int y = 53; y <= 56; y++)
                {
                    for (int bx = cx - 5; bx <= cx + 5; bx++)
                    {
                        if ((bx + y) % 2 == 0) SetPixelSafe(px, w, h, bx, y, hairShadow);
                    }
                }
            }
            else if (beardId == "goatee")
            {
                for (int y = 52; y <= 55; y++)
                {
                    for (int bx = cx - 2; bx <= cx + 2; bx++) SetPixelSafe(px, w, h, bx, y, hair);
                }
            }
            else if (beardId == "handlebar")
            {
                for (int bx = cx - 4; bx <= cx + 4; bx++) SetPixelSafe(px, w, h, bx, 55, hair);
            }

            // 10. Cabello y Peinados (y: 61 a 75)
            string hairId = app.hairStyleId ?? "short_parted";
            if (hairId != "bald")
            {
                for (int y = 63; y <= 74; y++)
                {
                    float dy = (float)(y - 66) / 8.0f;
                    if (Mathf.Abs(dy) <= 1.0f)
                    {
                        int hw = (int)(Mathf.Sqrt(Mathf.Max(0f, 1.0f - dy * dy)) * (headRadiusX + 1));
                        for (int x = cx - hw; x <= cx + hw; x++) SetPixelSafe(px, w, h, x, y, hair);
                        if (y >= 68)
                        {
                            for (int x = cx - hw + 2; x <= cx - hw + 4; x++) SetPixelSafe(px, w, h, x, y, hairHigh);
                        }
                    }
                }

                if (hairId == "short_parted")
                {
                    for (int y = 61; y <= 66; y++)
                    {
                        for (int x = cx - headRadiusX - 1; x <= cx - headRadiusX + 2; x++) SetPixelSafe(px, w, h, x, y, hair);
                        for (int x = cx + headRadiusX - 2; x <= cx + headRadiusX + 1; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                    for (int x = cx - 4; x <= cx + 3; x++)
                    {
                        SetPixelSafe(px, w, h, x, 63, hair);
                        SetPixelSafe(px, w, h, x, 64, hair);
                    }
                }
                else if (hairId == "messy")
                {
                    for (int y = 64; y <= 75; y++)
                    {
                        for (int x = cx - headRadiusX - 2; x <= cx - headRadiusX + 1; x++) SetPixelSafe(px, w, h, x, y, hair);
                        for (int x = cx + headRadiusX; x <= cx + headRadiusX + 3; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                    for (int x = cx - 3; x <= cx + 2; x++)
                    {
                        SetPixelSafe(px, w, h, x, 74, hairHigh);
                        SetPixelSafe(px, w, h, x, 75, hairHigh);
                    }
                }
                else if (hairId == "ponytail")
                {
                    for (int y = 61; y <= 66; y++)
                    {
                        for (int x = cx - headRadiusX - 1; x <= cx - headRadiusX + 1; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                    for (int y = 54; y <= 68; y++)
                    {
                        for (int x = cx + headRadiusX; x <= cx + headRadiusX + 4; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                }
                else if (hairId == "braids" || hairId == "long_wavy")
                {
                    for (int y = 50; y <= 68; y++)
                    {
                        for (int x = cx - headRadiusX - 2; x <= cx - headRadiusX + 1; x++) SetPixelSafe(px, w, h, x, y, hair);
                        for (int x = cx + headRadiusX - 1; x <= cx + headRadiusX + 2; x++) SetPixelSafe(px, w, h, x, y, hair);
                    }
                }
            }

            // Gafas de aviador sobre la frente
            if (detailId == "pilot_goggles")
            {
                Color32 goggleGlass = new Color32(230, 245, 255, 255);
                for (int y = 65; y <= 67; y++)
                {
                    for (int x = cx - 7; x <= cx - 2; x++) SetPixelSafe(px, w, h, x, y, brassColor);
                    for (int x = cx + 2; x <= cx + 7; x++) SetPixelSafe(px, w, h, x, y, brassColor);
                }
                for (int x = cx - 6; x <= cx - 3; x++) SetPixelSafe(px, w, h, x, 66, goggleGlass);
                for (int x = cx + 3; x <= cx + 6; x++) SetPixelSafe(px, w, h, x, 66, goggleGlass);
                for (int x = cx - 2; x <= cx + 2; x++) SetPixelSafe(px, w, h, x, 66, darkBlack);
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
                    bool isBustCropping = !alignBottom && destW == destH && sh > sw * 1.25f;

                    float effectiveSw = sw;
                    float effectiveSh = isBustCropping ? sh * 0.52f : sh;
                    float vBase = isBustCropping ? sh * 0.48f : 0f;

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
