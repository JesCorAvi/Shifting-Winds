using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador procedimental de iconos, sprites y badges temáticos sin emoticonos Unicode.
    /// Garantiza que ningún elemento de interfaz dependa de emojis móviles o fuentes de sistema.
    /// </summary>
    public static class GameIconGenerator
    {
        private static readonly Dictionary<string, Sprite> cachedSprites = new Dictionary<string, Sprite>();

        public static Sprite BrokenRoomOverlay => GetOrCreate("broken_overlay", new Color(0.85f, 0.15f, 0.12f, 0.35f), "warning");
        public static Sprite RepairingRoom => GetOrCreate("repairing_icon", new Color(0.95f, 0.75f, 0.18f, 1f), "wrench");
        public static Sprite FaithLow => GetOrCreate("faith_low", new Color(0.92f, 0.28f, 0.22f, 1f), "spark");
        public static Sprite TraumaHigh => GetOrCreate("trauma_high", new Color(0.68f, 0.18f, 0.22f, 1f), "warning");
        public static Sprite Imprisoned => GetOrCreate("imprisoned", new Color(0.40f, 0.40f, 0.45f, 1f), "lock");
        public static Sprite Counseling => GetOrCreate("counseling", new Color(0.25f, 0.70f, 0.65f, 1f), "dove");
        public static Sprite Mourning => GetOrCreate("mourning", new Color(0.20f, 0.18f, 0.25f, 1f), "heart");
        public static Sprite FaithDropHunger => GetOrCreate("drop_hunger", new Color(0.85f, 0.50f, 0.15f, 1f), "bowl");
        public static Sprite FaithDropShipDamage => GetOrCreate("drop_ship", new Color(0.85f, 0.25f, 0.20f, 1f), "warning");
        public static Sprite RivalFight => GetOrCreate("rival_fight", new Color(0.95f, 0.20f, 0.20f, 1f), "swords");
        public static Sprite FriendSynergy => GetOrCreate("friend_synergy", new Color(0.20f, 0.85f, 0.40f, 1f), "star");
        public static Sprite WindPredictionArrow => GetOrCreate("wind_arrow", new Color(0.30f, 0.75f, 0.95f, 1f), ">");
        public static Sprite MaterialIcon => GetOrCreate("material_icon", new Color(0.92f, 0.72f, 0.28f, 1f), "wrench");
        public static Sprite WarningIcon => GetOrCreate("warning_icon", new Color(0.92f, 0.28f, 0.22f, 1f), "warning");

        // Iconos de estado para personajes
        public static Sprite SleepIcon => GetOrCreate("status_sleep", new Color(0.22f, 0.32f, 0.58f, 1f), "moon", 24, 24);
        public static Sprite EatIcon => GetOrCreate("status_eat", new Color(0.72f, 0.44f, 0.18f, 1f), "bowl", 24, 24);
        public static Sprite ObjectiveIcon => GetOrCreate("objective_icon", new Color(0.25f, 0.70f, 0.85f, 1f), "target", 24, 24);

        // Iconos dedicados para Expedición, Reporte y Modal de Saqueo
        public static Sprite CheckIcon => GetOrCreate("ui_check_icon", new Color(0.22f, 0.58f, 0.32f, 1f), "check", 24, 24);
        public static Sprite LockIcon => GetOrCreate("ui_lock_icon", new Color(0.55f, 0.22f, 0.18f, 1f), "lock", 24, 24);
        public static Sprite FallenIcon => GetOrCreate("ui_fallen_icon", new Color(0.62f, 0.16f, 0.14f, 1f), "skull", 28, 28);
        public static Sprite HeartIcon => GetOrCreate("ui_heart_icon", new Color(0.72f, 0.22f, 0.22f, 1f), "heart", 24, 24);
        public static Sprite MoraleIcon => GetOrCreate("ui_morale_icon", new Color(0.26f, 0.58f, 0.44f, 1f), "star", 24, 24);
        public static Sprite FoodBadgeIcon => GetOrCreate("ui_food_badge", new Color(0.68f, 0.46f, 0.18f, 1f), "bowl", 24, 24);

        public static Sprite GetJobIcon(CrewJobType job)
        {
            switch (job)
            {
                case CrewJobType.Helm: return GetOrCreate("job_helm", new Color(0.75f, 0.58f, 0.28f, 1f), "helm", 24, 24);
                case CrewJobType.Repair: return GetOrCreate("job_repair", new Color(0.55f, 0.60f, 0.55f, 1f), "wrench", 24, 24);
                case CrewJobType.Cook: return GetOrCreate("job_cook", new Color(0.78f, 0.48f, 0.22f, 1f), "bowl", 24, 24);
                case CrewJobType.Sail: return GetOrCreate("job_sail", new Color(0.35f, 0.60f, 0.80f, 1f), "sail", 24, 24);
                case CrewJobType.Scout: return GetOrCreate("job_scout", new Color(0.70f, 0.72f, 0.38f, 1f), "scout", 24, 24);
                case CrewJobType.Recreation: return GetOrCreate("job_rec", new Color(0.68f, 0.38f, 0.68f, 1f), "rec", 24, 24);
                case CrewJobType.Storage: return GetOrCreate("job_storage", new Color(0.60f, 0.48f, 0.32f, 1f), "box", 24, 24);
                case CrewJobType.Study: return GetOrCreate("job_study", new Color(0.30f, 0.50f, 0.75f, 1f), "book", 24, 24);
                case CrewJobType.Train: return GetOrCreate("job_train", new Color(0.80f, 0.32f, 0.28f, 1f), "gym", 24, 24);
                case CrewJobType.Counsel: return GetOrCreate("job_counsel", new Color(0.40f, 0.75f, 0.68f, 1f), "dove", 24, 24);
                case CrewJobType.Cartography: return GetOrCreate("job_cartography", new Color(0.35f, 0.68f, 0.62f, 1f), "map", 24, 24);
                default: return GetOrCreate("job_default", new Color(0.50f, 0.50f, 0.50f, 1f), "gear", 24, 24);
            }
        }

        public static Sprite GetRoomIcon(RoomType type)
        {
            switch (type)
            {
                case RoomType.Beds: return GetOrCreate("room_beds", new Color(0.35f, 0.40f, 0.55f, 1f), "moon", 24, 24);
                case RoomType.Kitchen: return GetOrCreate("room_kitchen", new Color(0.65f, 0.45f, 0.25f, 1f), "bowl", 24, 24);
                case RoomType.Workshop: return GetOrCreate("room_workshop", new Color(0.45f, 0.50f, 0.45f, 1f), "wrench", 24, 24);
                case RoomType.Recreation: return GetOrCreate("room_rec", new Color(0.55f, 0.35f, 0.55f, 1f), "rec", 24, 24);
                case RoomType.Storage: return GetOrCreate("room_storage", new Color(0.50f, 0.42f, 0.30f, 1f), "box", 24, 24);
                case RoomType.Library: return GetOrCreate("room_library", new Color(0.25f, 0.45f, 0.65f, 1f), "book", 24, 24);
                case RoomType.Gym: return GetOrCreate("room_gym", new Color(0.70f, 0.30f, 0.25f, 1f), "gym", 24, 24);
                case RoomType.Brig: return GetOrCreate("room_brig", new Color(0.35f, 0.35f, 0.40f, 1f), "lock", 24, 24);
                case RoomType.Cartographer: return GetOrCreate("room_cartographer", new Color(0.30f, 0.60f, 0.55f, 1f), "map", 24, 24);
                case RoomType.Counselor: return GetOrCreate("room_counselor", new Color(0.60f, 0.55f, 0.35f, 1f), "dove", 24, 24);
                case RoomType.ExteriorHelm: return GetOrCreate("room_ext_helm", new Color(0.70f, 0.55f, 0.30f, 1f), "helm", 24, 24);
                case RoomType.Mast: return GetOrCreate("room_mast", new Color(0.40f, 0.55f, 0.65f, 1f), "sail", 24, 24);
                case RoomType.CrowNest: return GetOrCreate("room_crow", new Color(0.60f, 0.65f, 0.40f, 1f), "scout", 24, 24);
                default: return GetOrCreate("room_default", new Color(0.4f, 0.4f, 0.4f, 1f), "gear", 24, 24);
            }
        }

        public static Sprite GetRoomBackground(RoomType type)
        {
            Color bg;
            switch (type)
            {
                case RoomType.Beds: bg = new Color(0.18f, 0.20f, 0.26f, 0.95f); break;
                case RoomType.Kitchen: bg = new Color(0.26f, 0.20f, 0.14f, 0.95f); break;
                case RoomType.Workshop: bg = new Color(0.18f, 0.22f, 0.20f, 0.95f); break;
                case RoomType.Recreation: bg = new Color(0.24f, 0.16f, 0.24f, 0.95f); break;
                case RoomType.Storage: bg = new Color(0.22f, 0.19f, 0.15f, 0.95f); break;
                case RoomType.Library: bg = new Color(0.14f, 0.20f, 0.28f, 0.95f); break;
                case RoomType.Gym: bg = new Color(0.28f, 0.16f, 0.15f, 0.95f); break;
                case RoomType.Brig: bg = new Color(0.16f, 0.16f, 0.18f, 0.95f); break;
                case RoomType.Cartographer: bg = new Color(0.14f, 0.25f, 0.24f, 0.95f); break;
                case RoomType.Counselor: bg = new Color(0.25f, 0.23f, 0.16f, 0.95f); break;
                default: bg = new Color(0.18f, 0.18f, 0.20f, 0.95f); break;
            }
            return GetOrCreate($"bg_{type}", bg, "", 64, 48);
        }

        private static Sprite GetOrCreate(string key, Color color, string symbol, int w = 32, int h = 32)
        {
            if (cachedSprites.TryGetValue(key, out Sprite existing) && existing != null)
                return existing;

            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color32 fillCol = color;
            Color32 borderCol = new Color32(
                (byte)Mathf.Clamp(fillCol.r * 1.35f, 0, 255),
                (byte)Mathf.Clamp(fillCol.g * 1.35f, 0, 255),
                (byte)Mathf.Clamp(fillCol.b * 1.35f, 0, 255),
                255);

            Color32[] pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isBorder = (x == 0 || x == w - 1 || y == 0 || y == h - 1);
                    pixels[y * w + x] = isBorder ? borderCol : fillCol;
                }
            }

            // Dibujar silueta temática en el interior
            if (!string.IsNullOrEmpty(symbol))
            {
                Color32 iconCol = new Color32(250, 245, 230, 255);
                DrawGlyph(pixels, w, h, symbol, iconCol);
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite spr = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
            spr.name = $"Procedural_{key}";
            cachedSprites[key] = spr;
            return spr;
        }

        private static void DrawGlyph(Color32[] pixels, int w, int h, string glyph, Color32 col)
        {
            if (string.IsNullOrEmpty(glyph)) return;
            float cx = w * 0.5f;
            float cy = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    bool hit = false;

                    switch (glyph)
                    {
                        case "moon":
                            float d1 = Mathf.Sqrt(dx * dx + dy * dy);
                            float d2 = Mathf.Sqrt((dx - 2.8f) * (dx - 2.8f) + (dy - 1.2f) * (dy - 1.2f));
                            hit = (d1 <= 6f && d2 > 5.2f);
                            break;

                        case "bowl":
                            if (dy <= 1 && dy >= -4 && Mathf.Abs(dx) <= 5.5f - (1 - dy) * 0.35f) hit = true;
                            if (dy > 2 && dy <= 5 && (Mathf.Abs(dx) == 3 || Mathf.Abs(dx) == 0)) hit = true;
                            break;

                        case "target":
                            float td = Mathf.Sqrt(dx * dx + dy * dy);
                            hit = (Mathf.Abs(td - 6f) <= 1.1f) || (td <= 2f) || (Mathf.Abs(dx) <= 0.8f && Mathf.Abs(dy) <= 8f) || (Mathf.Abs(dy) <= 0.8f && Mathf.Abs(dx) <= 8f);
                            break;

                        case "lock":
                            if (dx >= -4 && dx <= 4 && dy >= -5 && dy <= 0) hit = true;
                            if (dy > 0 && dy <= 5 && Mathf.Abs(Mathf.Abs(dx) - 2.5f) <= 0.9f) hit = true;
                            break;

                        case "swords":
                            hit = Mathf.Abs(dx - dy) <= 0.9f || Mathf.Abs(dx + dy) <= 0.9f;
                            break;

                        case "spark":
                            hit = (Mathf.Abs(dx + dy * 0.4f) <= 1.1f && dy >= -4 && dy <= 5) || (Mathf.Abs(dx) <= 2.2f && dy == 0);
                            break;

                        case "star":
                            hit = (Mathf.Abs(dx) <= 1.0f && Mathf.Abs(dy) <= 6f) || (Mathf.Abs(dy) <= 1.0f && Mathf.Abs(dx) <= 6f);
                            break;

                        case "dove":
                            hit = (dy >= -2 && dy <= 2 && Mathf.Abs(dx) <= 6 - Mathf.Abs(dy) * 1.5f) || (Mathf.Abs(dx) <= 1.5f && dy >= -5 && dy <= 4);
                            break;

                        case "heart":
                            float hx = dx / 4.5f;
                            float hy = (dy - 0.5f) / 4.5f;
                            hit = (hx * hx + hy * hy - 1f) * (hx * hx + hy * hy - 1f) * (hx * hx + hy * hy - 1f) - hx * hx * hy * hy * hy <= 0f;
                            break;

                        case "wrench":
                            hit = (Mathf.Abs(dx - dy) <= 1.1f && Mathf.Abs(dx) <= 5) || (dx >= 2 && dy >= 2 && Mathf.Sqrt(dx * dx + dy * dy) <= 5.5f && Mathf.Sqrt((dx - 3) * (dx - 3) + (dy - 3) * (dy - 3)) > 1.8f);
                            break;

                        case "warning":
                            hit = (dy >= -5 && dy <= 4 && Mathf.Abs(dx) <= (4 - dy) * 0.75f && (dy == -5 || Mathf.Abs(Mathf.Abs(dx) - (4 - dy) * 0.75f) <= 1.1f || (Mathf.Abs(dx) <= 0.8f && dy >= -3 && dy <= 1)));
                            break;

                        case "helm":
                            float hd = Mathf.Sqrt(dx * dx + dy * dy);
                            hit = (Mathf.Abs(hd - 4.5f) <= 1.0f) || (hd <= 1.8f) || (Mathf.Abs(dx) <= 0.8f && Mathf.Abs(dy) <= 7f) || (Mathf.Abs(dy) <= 0.8f && Mathf.Abs(dx) <= 7f) || (Mathf.Abs(dx - dy) <= 0.8f && Mathf.Abs(dx) <= 5f) || (Mathf.Abs(dx + dy) <= 0.8f && Mathf.Abs(dx) <= 5f);
                            break;

                        case "sail":
                            hit = (dx >= -4 && dx <= -3 && dy >= -6 && dy <= 6) || (dx > -3 && dx <= 5 && dy >= -5 && dy <= 5 && dy <= 5 - (dx + 3) * 0.8f);
                            break;

                        case "scout":
                            hit = (Mathf.Abs(dx - dy * 0.7f) <= 1.2f && Mathf.Abs(dy) <= 5) || (Mathf.Sqrt((dx - 3) * (dx - 3) + (dy - 4) * (dy - 4)) <= 2.2f);
                            break;

                        case "book":
                            hit = (Mathf.Abs(dy) <= 4.5f && Mathf.Abs(dx) >= 1 && Mathf.Abs(dx) <= 6) && (Mathf.Abs(dx) != 1 || dy >= -3);
                            break;

                        case "gym":
                            hit = (Mathf.Abs(dy) <= 1.0f && Mathf.Abs(dx) <= 6) || (Mathf.Abs(dx) >= 4 && Mathf.Abs(dx) <= 6 && Mathf.Abs(dy) <= 4);
                            break;

                        case "map":
                            hit = (Mathf.Abs(dx) <= 5 && Mathf.Abs(dy) <= 5 && (Mathf.Abs(dx) == 5 || Mathf.Abs(dy) == 5 || dx == -1 || dx == 2));
                            break;

                        case "rec":
                            hit = (dx == -2 && dy >= -3 && dy <= 4) || (dx == 3 && dy >= -1 && dy <= 4) || (dy == 4 && dx >= -2 && dx <= 3) || (Mathf.Sqrt((dx + 3) * (dx + 3) + (dy + 3) * (dy + 3)) <= 1.8f) || (Mathf.Sqrt((dx - 2) * (dx - 2) + (dy + 1) * (dy + 1)) <= 1.8f);
                            break;

                        case "box":
                            hit = (Mathf.Abs(dx) <= 5 && Mathf.Abs(dy) <= 5) && (Mathf.Abs(dx) == 5 || Mathf.Abs(dy) == 5 || dx == 0 || dy == 0);
                            break;

                        case "gear":
                            float gd = Mathf.Sqrt(dx * dx + dy * dy);
                            hit = (Mathf.Abs(gd - 4.5f) <= 1.1f) || (gd <= 2f) || (Mathf.Abs(dx) <= 1.2f && Mathf.Abs(dy) <= 7f) || (Mathf.Abs(dy) <= 1.2f && Mathf.Abs(dx) <= 7f);
                            break;

                        case "check":
                            hit = (dx >= -5f && dx <= -1f && Mathf.Abs(dy - (-dx - 3f)) <= 1.25f)
                                || (dx > -1f && dx <= 6f && Mathf.Abs(dy - (dx - 1f)) <= 1.25f);
                            break;

                        case "skull":
                            float cranium = Mathf.Sqrt(dx * dx + (dy - 1.5f) * (dy - 1.5f));
                            bool jaw = Mathf.Abs(dx) <= 3.2f && dy >= -6f && dy <= -1f;
                            bool eyeLeft = Mathf.Sqrt((dx + 2.2f) * (dx + 2.2f) + (dy - 1.2f) * (dy - 1.2f)) <= 1.4f;
                            bool eyeRight = Mathf.Sqrt((dx - 2.2f) * (dx - 2.2f) + (dy - 1.2f) * (dy - 1.2f)) <= 1.4f;
                            bool toothGap = dy <= -3.5f && (Mathf.Abs(dx + 1.5f) < 0.6f || Mathf.Abs(dx - 1.5f) < 0.6f);
                            hit = ((cranium <= 5.5f) || jaw) && !eyeLeft && !eyeRight && !toothGap;
                            break;
                    }

                    if (hit)
                    {
                        pixels[y * w + x] = col;
                    }
                }
            }
        }

        /// <summary>
        /// Genera un sprite de bandera nítido (96x64) para el selector de idioma inicial.
        /// </summary>
        public static Sprite GetFlagSprite(GameLanguage language)
        {
            string key = language == GameLanguage.Spanish ? "flag_es_96x64" : "flag_en_96x64";
            if (cachedSprites.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            const int w = 96;
            const int h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[w * h];
            Color inkBorder = new Color(0.18f, 0.12f, 0.08f, 1f);

            if (language == GameLanguage.Spanish)
            {
                Color red = new Color(0.76f, 0.13f, 0.14f, 1f);
                Color gold = new Color(0.95f, 0.76f, 0.14f, 1f);
                Color crestGold = new Color(0.84f, 0.60f, 0.12f, 1f);

                for (int y = 0; y < h; y++)
                {
                    bool isGoldBand = y >= h / 4 && y < (h * 3) / 4;
                    Color band = isGoldBand ? gold : red;
                    for (int x = 0; x < w; x++)
                    {
                        Color c = band;
                        // Escudo heráldico estilizado a la izquierda del centro
                        float dx = (x - 30f) / 8f;
                        float dy = (y - h * 0.5f) / 11f;
                        if (dx * dx + dy * dy <= 1f)
                        {
                            c = (dx * dx + dy * dy >= 0.65f) ? inkBorder : crestGold;
                        }
                        if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2)
                            c = inkBorder;
                        pixels[y * w + x] = c;
                    }
                }
            }
            else
            {
                Color navy = new Color(0.06f, 0.16f, 0.42f, 1f);
                Color white = new Color(0.97f, 0.96f, 0.94f, 1f);
                Color red = new Color(0.78f, 0.12f, 0.16f, 1f);

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        Color c = navy;
                        float nx = (x + 0.5f) / w;
                        float ny = (y + 0.5f) / h;

                        float d1 = Mathf.Abs(nx - ny);
                        float d2 = Mathf.Abs(nx + ny - 1f);
                        if (d1 < 0.11f || d2 < 0.11f) c = white;
                        if (d1 < 0.055f || d2 < 0.055f) c = red;

                        if (Mathf.Abs(nx - 0.5f) < 0.12f || Mathf.Abs(ny - 0.5f) < 0.16f) c = white;
                        if (Mathf.Abs(nx - 0.5f) < 0.07f || Mathf.Abs(ny - 0.5f) < 0.09f) c = red;

                        if (x < 2 || x >= w - 2 || y < 2 || y >= h - 2)
                            c = inkBorder;
                        pixels[y * w + x] = c;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            cachedSprites[key] = sprite;
            return sprite;
        }
    }
}
