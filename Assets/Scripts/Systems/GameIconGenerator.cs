using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Generador procedimental de iconos y placeholders visuales de fallback.
    /// Garantiza que ninguna ranura quede vacía mientras no haya arte final arrastrado en Shifting Winds Studio.
    /// </summary>
    public static class GameIconGenerator
    {
        private static readonly Dictionary<string, Sprite> cachedSprites = new Dictionary<string, Sprite>();

        public static Sprite BrokenRoomOverlay => GetOrCreate("broken_overlay", new Color(0.85f, 0.15f, 0.12f, 0.35f), "!");
        public static Sprite RepairingRoom => GetOrCreate("repairing_icon", new Color(0.95f, 0.75f, 0.18f, 1f), "W");
        public static Sprite FaithLow => GetOrCreate("faith_low", new Color(0.92f, 0.28f, 0.22f, 1f), "!");
        public static Sprite TraumaHigh => GetOrCreate("trauma_high", new Color(0.68f, 0.18f, 0.22f, 1f), "T");
        public static Sprite Imprisoned => GetOrCreate("imprisoned", new Color(0.40f, 0.40f, 0.45f, 1f), "#");
        public static Sprite Counseling => GetOrCreate("counseling", new Color(0.25f, 0.70f, 0.65f, 1f), "+");
        public static Sprite Mourning => GetOrCreate("mourning", new Color(0.20f, 0.18f, 0.25f, 1f), "v");
        public static Sprite FaithDropHunger => GetOrCreate("drop_hunger", new Color(0.85f, 0.50f, 0.15f, 1f), "F");
        public static Sprite FaithDropShipDamage => GetOrCreate("drop_ship", new Color(0.85f, 0.25f, 0.20f, 1f), "X");
        public static Sprite RivalFight => GetOrCreate("rival_fight", new Color(0.95f, 0.20f, 0.20f, 1f), "X");
        public static Sprite FriendSynergy => GetOrCreate("friend_synergy", new Color(0.20f, 0.85f, 0.40f, 1f), "*");
        public static Sprite WindPredictionArrow => GetOrCreate("wind_arrow", new Color(0.30f, 0.75f, 0.95f, 1f), ">");
        public static Sprite MaterialIcon => GetOrCreate("material_icon", new Color(0.92f, 0.72f, 0.28f, 1f), "M");
        public static Sprite WarningIcon => GetOrCreate("warning_icon", new Color(0.92f, 0.28f, 0.22f, 1f), "!");

        public static Sprite GetRoomIcon(RoomType type)
        {
            switch (type)
            {
                case RoomType.Beds: return GetOrCreate("room_beds", new Color(0.35f, 0.40f, 0.55f, 1f), "C");
                case RoomType.Kitchen: return GetOrCreate("room_kitchen", new Color(0.65f, 0.45f, 0.25f, 1f), "K");
                case RoomType.Workshop: return GetOrCreate("room_workshop", new Color(0.45f, 0.50f, 0.45f, 1f), "W");
                case RoomType.Recreation: return GetOrCreate("room_rec", new Color(0.55f, 0.35f, 0.55f, 1f), "R");
                case RoomType.Storage: return GetOrCreate("room_storage", new Color(0.50f, 0.42f, 0.30f, 1f), "S");
                case RoomType.Library: return GetOrCreate("room_library", new Color(0.25f, 0.45f, 0.65f, 1f), "B");
                case RoomType.Gym: return GetOrCreate("room_gym", new Color(0.70f, 0.30f, 0.25f, 1f), "G");
                case RoomType.Brig: return GetOrCreate("room_brig", new Color(0.35f, 0.35f, 0.40f, 1f), "J");
                case RoomType.Cartographer: return GetOrCreate("room_cartographer", new Color(0.30f, 0.60f, 0.55f, 1f), "M");
                case RoomType.Counselor: return GetOrCreate("room_counselor", new Color(0.60f, 0.55f, 0.35f, 1f), "O");
                case RoomType.ExteriorHelm: return GetOrCreate("room_ext_helm", new Color(0.70f, 0.55f, 0.30f, 1f), "T");
                case RoomType.Mast: return GetOrCreate("room_mast", new Color(0.40f, 0.55f, 0.65f, 1f), "A");
                case RoomType.CrowNest: return GetOrCreate("room_crow", new Color(0.60f, 0.65f, 0.40f, 1f), "V");
                default: return GetOrCreate("room_default", new Color(0.4f, 0.4f, 0.4f, 1f), "?");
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
                (byte)Mathf.Clamp(fillCol.r * 1.3f, 0, 255),
                (byte)Mathf.Clamp(fillCol.g * 1.3f, 0, 255),
                (byte)Mathf.Clamp(fillCol.b * 1.3f, 0, 255),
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

            tex.SetPixels32(pixels);
            tex.Apply();

            Sprite spr = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
            spr.name = $"Procedural_{key}";
            cachedSprites[key] = spr;
            return spr;
        }
    }
}
