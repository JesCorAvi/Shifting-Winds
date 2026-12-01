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
    public static partial class CharacterSpriteGenerator
    {
        private const int MaxPortraitCacheEntries = 96;
        private const int MaxCharacterCacheEntries = 96;
        private const int MaxLayerCacheEntries = 128;

        private static readonly Dictionary<string, Sprite> portraitCache = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> characterCache = new Dictionary<string, Sprite>();
        private static readonly Queue<string> portraitCacheOrder = new Queue<string>();
        private static readonly Queue<string> characterCacheOrder = new Queue<string>();

        /// <summary>
        /// Limpia las texturas y sprites cacheados para evitar fugas de memoria.
        /// </summary>
        public static void ClearCache()
        {
            foreach (var kvp in portraitCache)
                DestroyCachedSprite(kvp.Value);
            portraitCache.Clear();
            portraitCacheOrder.Clear();

            foreach (var kvp in characterCache)
                DestroyCachedSprite(kvp.Value);
            characterCache.Clear();
            characterCacheOrder.Clear();

            layerBufferCache.Clear();
            layerCacheOrder.Clear();
        }

        private static void DestroyCachedSprite(Sprite sprite)
        {
            if (sprite == null)
                return;

            Texture2D texture = sprite.texture;
            if (texture != null)
                DestroyRuntimeObject(texture);
            DestroyRuntimeObject(sprite);
        }

        private static void DestroyRuntimeObject(Object obj)
        {
            if (obj == null)
                return;

            if (Application.isPlaying)
                Object.Destroy(obj);
            else
                Object.DestroyImmediate(obj);
        }

        private static void TrimPortraitCache()
        {
            while (portraitCache.Count > MaxPortraitCacheEntries && portraitCacheOrder.Count > 0)
            {
                string oldestKey = portraitCacheOrder.Dequeue();
                if (portraitCache.TryGetValue(oldestKey, out Sprite sprite))
                {
                    portraitCache.Remove(oldestKey);
                    DestroyCachedSprite(sprite);
                }
            }
        }

        private static void TrimCharacterCache()
        {
            while (characterCache.Count > MaxCharacterCacheEntries && characterCacheOrder.Count > 0)
            {
                string oldestKey = characterCacheOrder.Dequeue();
                if (characterCache.TryGetValue(oldestKey, out Sprite sprite))
                {
                    characterCache.Remove(oldestKey);
                    DestroyCachedSprite(sprite);
                }
            }
        }

        private static void TrimLayerCache()
        {
            while (layerBufferCache.Count > MaxLayerCacheEntries && layerCacheOrder.Count > 0)
                layerBufferCache.Remove(layerCacheOrder.Dequeue());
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
            if (app.hairStyleIndex >= 0 && app.hairStyleIndex < lib.hairStyles.Count && lib.hairStyles[app.hairStyleIndex].id == app.hairStyleId)
                return lib.hairStyles[app.hairStyleIndex];
            CustomizationPartOption found = lib.hairStyles.Find(h => h.id == app.hairStyleId);
            if (found != null) return found;
            return lib.hairStyles[Mathf.Clamp(app.hairStyleIndex, 0, lib.hairStyles.Count - 1)];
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
            int bodySpr = 0, eyesSpr = 0, browsSpr = 0, hairSpr = 0, topSpr = 0, botSpr = 0;
            if (lib != null)
            {
                var b = GetBodyOption(lib, app);
                if (b != null) bodySpr = isPortrait ? (b.portraitSprite != null ? b.portraitSprite.GetInstanceID() : 0) : (b.fullBodySprite != null ? b.fullBodySprite.GetInstanceID() : 0);

                var ey = GetEyesOption(lib, app);
                if (ey != null) eyesSpr = isPortrait ? (ey.portraitSprite != null ? ey.portraitSprite.GetInstanceID() : 0) : (ey.fullBodySprite != null ? ey.fullBodySprite.GetInstanceID() : 0);

                var br = GetEyebrowsOption(lib, app);
                if (br != null) browsSpr = isPortrait ? (br.portraitSprite != null ? br.portraitSprite.GetInstanceID() : 0) : (br.fullBodySprite != null ? br.fullBodySprite.GetInstanceID() : 0);

                var h = GetHairOption(lib, app);
                if (h != null) hairSpr = isPortrait ? (h.portraitSprite != null ? h.portraitSprite.GetInstanceID() : 0) : (h.fullBodySprite != null ? h.fullBodySprite.GetInstanceID() : 0);

                var tp = GetTopOption(lib, app);
                if (tp != null) topSpr = isPortrait ? (tp.portraitSprite != null ? tp.portraitSprite.GetInstanceID() : 0) : (tp.fullBodySprite != null ? tp.fullBodySprite.GetInstanceID() : 0);

                var bt = GetBottomOption(lib, app);
                if (bt != null) botSpr = isPortrait ? (bt.portraitSprite != null ? bt.portraitSprite.GetInstanceID() : 0) : (bt.fullBodySprite != null ? bt.fullBodySprite.GetInstanceID() : 0);
            }

            return $"{(isPortrait ? "P" : "C")}_{app.bodyTypeId}_{bodySpr}_{ColorUtility.ToHtmlStringRGBA(app.skinColor)}_" +
                   $"{app.eyesId}_{eyesSpr}_{app.eyebrowsId}_{browsSpr}_" +
                   $"{app.hairStyleIndex}_{app.hairStyleId}_{hairSpr}_{ColorUtility.ToHtmlStringRGBA(app.hairColor)}_" +
                   $"{app.topIndex}_{app.topId}_{topSpr}_{ColorUtility.ToHtmlStringRGBA(app.outfitPrimaryColor)}_" +
                   $"{app.bottomIndex}_{app.bottomId}_{botSpr}_{ColorUtility.ToHtmlStringRGBA(app.outfitSecondaryColor)}_" +
                   $"{app.facialHairId}_{app.faceDetailId}_{app.outfitId}_{app.bodyScale:F2}";
        }

        /// <summary>
        /// Genera o recupera de caché el retrato (busto/cabeza) para un tripulante.
        /// </summary>
        public static Sprite GeneratePortrait(CrewAppearance appearance, CharacterCustomizationLibrary library, int size = 256)
        {
            if (appearance == null)
                appearance = new CrewAppearance();

            library = ResolveLibrary(library);
            appearance.EnsureValidParts(library);
            string key = GetAppearanceKey(appearance, library, true) + $"_{size}";
            if (portraitCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            if (HasLayeredCharacterArt(library, appearance))
            {
                int layeredSize = Mathf.Max(size, LayeredPortraitSize);
                Texture2D layeredTex = new Texture2D(layeredSize, layeredSize, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                Color32[] layeredPx = new Color32[layeredSize * layeredSize];
                RenderLayeredCharacterPixels(layeredPx, layeredSize, layeredSize, appearance, library, isPortrait: true);
                layeredTex.SetPixels32(layeredPx);
                layeredTex.Apply(false, true);

                Sprite layeredSprite = Sprite.Create(layeredTex, new Rect(0, 0, layeredSize, layeredSize), new Vector2(0.5f, 0.5f), 100f);
                portraitCache[key] = layeredSprite;
                portraitCacheOrder.Enqueue(key);
                TrimPortraitCache();
                return layeredSprite;
            }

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
            tex.Apply(false, true);

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, actualSize, actualSize), new Vector2(0.5f, 0.5f), 100f);
            portraitCache[key] = sprite;
            portraitCacheOrder.Enqueue(key);
            TrimPortraitCache();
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
            appearance.EnsureValidParts(library);
            string key = GetAppearanceKey(appearance, library, false) + $"_{width}x{height}";
            if (characterCache.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            if (HasLayeredCharacterArt(library, appearance))
            {
                int layeredW = LayeredTokenWidth;
                int layeredH = LayeredTokenHeight;
                Texture2D layeredTex = new Texture2D(layeredW, layeredH, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                Color32[] layeredPx = new Color32[layeredW * layeredH];
                RenderLayeredCharacterPixels(layeredPx, layeredW, layeredH, appearance, library, isPortrait: false);
                layeredTex.SetPixels32(layeredPx);
                layeredTex.Apply(false, true);

                Sprite layeredSprite = Sprite.Create(layeredTex, new Rect(0, 0, layeredW, layeredH), new Vector2(0.5f, 0.0f), 100f);
                characterCache[key] = layeredSprite;
                characterCacheOrder.Enqueue(key);
                TrimCharacterCache();
                return layeredSprite;
            }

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
            tex.Apply(false, true);

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, actualW, actualH), new Vector2(0.5f, 0.05f), 100f);
            characterCache[key] = sprite;
            characterCacheOrder.Enqueue(key);
            TrimCharacterCache();
            return sprite;
        }
    }
}
