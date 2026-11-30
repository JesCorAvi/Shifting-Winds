using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Genera texturas PNG artesanales (marcos de pergamino 9-slice, placas de madera e iconos a tinta suavizados)
    /// en Assets/Sprites/UI/ para la estética ilustrada de papel pergamino y tinta.
    /// </summary>
    public static class HandcraftedUIBuilder
    {
        private const string UIRoot = "Assets/Sprites/UI";
        private const string IconsRoot = "Assets/Sprites/UI/Icons";

        private static readonly Color InkDark = new Color(0.12f, 0.08f, 0.05f, 1f);
        private static readonly Color InkSepia = new Color(0.35f, 0.24f, 0.15f, 1f);
        private static readonly Color ParchmentLight = new Color(0.95f, 0.90f, 0.78f, 1f);
        private static readonly Color ParchmentMid = new Color(0.91f, 0.84f, 0.69f, 1f);
        private static readonly Color ParchmentWarm = new Color(0.84f, 0.74f, 0.56f, 1f);
        private static readonly Color BrassTone = new Color(0.76f, 0.56f, 0.25f, 1f);
        private static readonly Color WoodWarm = new Color(0.34f, 0.22f, 0.14f, 1f);

        [MenuItem("Shifting Winds/Regenerar Arte UI Pergamino y Tinta", priority = 110)]
        public static void BuildAll()
        {
            EnsureFolder("Assets/Sprites", "UI");
            EnsureFolder(UIRoot, "Icons");

            BuildParchmentPanel($"{UIRoot}/ParchmentPanel.png", 256, 256, 36, ParchmentLight, ParchmentWarm, doubleBorder: true, cornerRivets: true);
            BuildParchmentPanel($"{UIRoot}/ParchmentCard.png", 192, 192, 26, ParchmentMid, ParchmentWarm, doubleBorder: false, cornerRivets: false);
            BuildParchmentPanel($"{UIRoot}/ParchmentRibbon.png", 224, 96, 28, ParchmentLight, new Color(0.86f, 0.77f, 0.60f, 1f), doubleBorder: true, cornerRivets: false);
            BuildParchmentPanel($"{UIRoot}/ParchmentButton.png", 192, 72, 22, ParchmentLight, new Color(0.80f, 0.69f, 0.51f, 1f), doubleBorder: false, cornerRivets: false, bottomDropShadow: true);
            BuildParchmentPanel($"{UIRoot}/ParchmentButtonHover.png", 192, 72, 22, new Color(0.98f, 0.91f, 0.74f, 1f), new Color(0.86f, 0.72f, 0.45f, 1f), doubleBorder: false, cornerRivets: false, bottomDropShadow: true);
            BuildParchmentPanel($"{UIRoot}/InkButtonPrimary.png", 192, 72, 22, new Color(0.24f, 0.16f, 0.11f, 1f), new Color(0.16f, 0.10f, 0.07f, 1f), doubleBorder: true, cornerRivets: true, bottomDropShadow: true, innerLineOverride: BrassTone);
            BuildParchmentPanel($"{UIRoot}/DangerButton.png", 192, 72, 22, new Color(0.58f, 0.20f, 0.16f, 1f), new Color(0.42f, 0.13f, 0.11f, 1f), doubleBorder: false, cornerRivets: false, bottomDropShadow: true);
            BuildParchmentPanel($"{UIRoot}/WoodPlaque.png", 192, 64, 20, new Color(0.88f, 0.78f, 0.59f, 0.98f), new Color(0.75f, 0.63f, 0.44f, 0.98f), doubleBorder: false, cornerRivets: true, bottomDropShadow: true);
            BuildParchmentPanel($"{UIRoot}/RoomPlaque.png", 128, 42, 12, new Color(0.89f, 0.80f, 0.61f, 0.94f), new Color(0.74f, 0.61f, 0.42f, 0.94f), doubleBorder: false, cornerRivets: false, bottomDropShadow: false, cornerR: 5f, strokeWidth: 1.6f);

            BuildFoodIcon($"{IconsRoot}/icon_food.png");
            BuildMaterialsIcon($"{IconsRoot}/icon_materials.png");
            BuildCrewIcon($"{IconsRoot}/icon_crew.png");
            BuildMoraleIcon($"{IconsRoot}/icon_morale.png");
            BuildIntegrityIcon($"{IconsRoot}/icon_integrity.png");
            BuildLocationIcon($"{IconsRoot}/icon_location.png");
            BuildPressureIcon($"{IconsRoot}/icon_pressure.png");
            BuildLogIcon($"{IconsRoot}/icon_log.png");
            BuildHelpIcon($"{IconsRoot}/icon_help.png");
            BuildMenuIcon($"{IconsRoot}/icon_menu.png");
            BuildPauseIcon($"{IconsRoot}/icon_pause.png");
            BuildPlayIcon($"{IconsRoot}/icon_play1x.png", 1);
            BuildPlayIcon($"{IconsRoot}/icon_play2x.png", 2);
            BuildPlayIcon($"{IconsRoot}/icon_play3x.png", 3);
            BuildCloseIcon($"{IconsRoot}/icon_close.png");
            BuildShipEmblem($"{IconsRoot}/icon_emblem_ship.png");

            AssetDatabase.Refresh();
            Debug.Log("[ShiftingWinds] Arte artesanal UI de pergamino, tinta e iconos suavizados generado en Assets/Sprites/UI/.");
        }

        private static void BuildParchmentPanel(
            string path,
            int w,
            int h,
            int border,
            Color centerCol,
            Color edgeCol,
            bool doubleBorder,
            bool cornerRivets,
            bool bottomDropShadow = false,
            Color? innerLineOverride = null,
            float cornerR = 11f,
            float strokeWidth = 2.4f)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] px = new Color[w * h];

            float pad = bottomDropShadow ? 5f : 2.5f;
            Color innerStroke = innerLineOverride ?? InkSepia;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float v = y / (float)(h - 1);

                    float edgeWave = (Mathf.PerlinNoise(x * 0.085f + 1.3f, y * 0.085f + 4.7f) - 0.5f) * 1.4f;
                    float distRect = SignedDistRoundedRect(
                        x - (w - 1) * 0.5f,
                        y - (h - 1) * 0.5f - (bottomDropShadow ? 1.5f : 0f),
                        w * 0.5f - pad,
                        h * 0.5f - pad,
                        cornerR) + edgeWave;

                    float distShadow = bottomDropShadow
                        ? SignedDistRoundedRect(
                            x - (w - 1) * 0.5f,
                            y - (h - 1) * 0.5f + 2.5f,
                            w * 0.5f - pad,
                            h * 0.5f - pad,
                            cornerR) + edgeWave * 0.5f
                        : 99f;

                    if (distRect > 1.2f)
                    {
                        if (bottomDropShadow && distShadow <= 0.8f)
                        {
                            float sa = Mathf.Clamp01(0.8f - distShadow);
                            px[y * w + x] = new Color(InkDark.r, InkDark.g, InkDark.b, 0.34f * sa);
                        }
                        else
                        {
                            px[y * w + x] = Color.clear;
                        }
                        continue;
                    }

                    float grain = Mathf.PerlinNoise(x * 0.16f, y * 0.16f) * 0.06f
                                + Mathf.PerlinNoise(x * 0.55f + 9f, y * 0.55f + 3f) * 0.03f;
                    float edgeFactor = Mathf.Clamp01(Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f);
                    edgeFactor = Mathf.Pow(edgeFactor, 2.2f) * 0.85f;
                    Color baseCol = Color.Lerp(centerCol, edgeCol, edgeFactor);
                    baseCol.r = Mathf.Clamp01(baseCol.r - grain);
                    baseCol.g = Mathf.Clamp01(baseCol.g - grain * 1.05f);
                    baseCol.b = Mathf.Clamp01(baseCol.b - grain * 1.15f);
                    baseCol.a = centerCol.a;

                    if (distRect >= -strokeWidth)
                    {
                        float strokeAlpha = Mathf.Clamp01(1.1f - Mathf.Max(0f, distRect));
                        Color col = Color.Lerp(baseCol, InkDark, strokeAlpha);
                        col.a = Mathf.Max(baseCol.a, strokeAlpha);
                        px[y * w + x] = col;
                        continue;
                    }

                    if (doubleBorder && distRect >= -7.4f && distRect <= -5.8f)
                    {
                        float innerAlpha = 0.65f * (1f - Mathf.Abs(distRect + 6.6f) / 0.9f);
                        baseCol = Color.Lerp(baseCol, innerStroke, Mathf.Clamp01(innerAlpha));
                    }

                    px[y * w + x] = baseCol;
                }
            }

            if (cornerRivets)
            {
                float rOff = doubleBorder ? 13f : 10f;
                Color rivetFill = innerLineOverride ?? BrassTone;
                DrawCirclePx(px, w, h, rOff, rOff, 3.2f, 1.4f, rivetFill, InkDark);
                DrawCirclePx(px, w, h, w - 1 - rOff, rOff, 3.2f, 1.4f, rivetFill, InkDark);
                DrawCirclePx(px, w, h, rOff, h - 1 - rOff, 3.2f, 1.4f, rivetFill, InkDark);
                DrawCirclePx(px, w, h, w - 1 - rOff, h - 1 - rOff, 3.2f, 1.4f, rivetFill, InkDark);
            }

            tex.SetPixels(px);
            tex.Apply();
            SaveSpritePng(tex, path, new Vector4(border, border, border, border), 100f);
            Object.DestroyImmediate(tex);
        }

        private static void BuildFoodIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color crust = new Color(0.84f, 0.56f, 0.24f, 1f);
            Color crumb = new Color(0.96f, 0.84f, 0.58f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    float dx = (nx - 0.5f) / 0.34f;
                    float dy = (ny - 0.45f) / 0.22f;
                    float d = dy > 0 ? dx * dx + dy * dy * 0.95f : dx * dx + dy * dy * 2.05f;
                    if (d <= 1.18f)
                    {
                        bool border = d >= 0.86f;
                        bool slash1 = Mathf.Abs((nx - 0.38f) + (ny - 0.52f) * 0.62f) < 0.025f && ny > 0.40f && ny < 0.63f;
                        bool slash2 = Mathf.Abs((nx - 0.55f) + (ny - 0.52f) * 0.62f) < 0.025f && ny > 0.40f && ny < 0.63f;
                        px[y * s + x] = border ? InkDark : (slash1 || slash2 ? InkSepia : (ny > 0.52f ? crumb : crust));
                    }
                }
            }
            SaveIcon(px, s, path);
        }

        private static void BuildMaterialsIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color metal = new Color(0.70f, 0.67f, 0.60f, 1f);
            Color wood = new Color(0.68f, 0.45f, 0.24f, 1f);
            DrawBoxNorm(px, s, 0.50f, 0.50f, 0.60f, 0.17f, -0.7f, wood, InkDark, 0.035f);
            DrawBoxNorm(px, s, 0.50f, 0.50f, 0.58f, 0.14f, 0.72f, metal, InkDark, 0.035f);
            DrawCircleNorm(px, s, 0.69f, 0.69f, 0.135f, 0.035f, metal, InkDark);
            DrawCircleNorm(px, s, 0.69f, 0.69f, 0.055f, 0.025f, new Color(0.95f, 0.90f, 0.78f, 1f), InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildCrewIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color coat = new Color(0.35f, 0.52f, 0.58f, 1f);
            Color skin = new Color(0.93f, 0.80f, 0.65f, 1f);
            for (int y = (int)(s * 0.16f); y < (int)(s * 0.54f); y++)
            {
                for (int x = (int)(s * 0.18f); x < (int)(s * 0.82f); x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    float dx = (nx - 0.5f) / 0.29f;
                    float dy = (ny - 0.18f) / 0.30f;
                    float d = dx * dx + dy * dy;
                    if (dy >= -0.05f && d <= 1.15f)
                        px[y * s + x] = (d >= 0.84f || ny <= 0.19f) ? InkDark : coat;
                }
            }
            DrawCircleNorm(px, s, 0.50f, 0.65f, 0.165f, 0.035f, skin, InkDark);
            DrawArcNorm(px, s, 0.50f, 0.67f, 0.17f, 0.055f, 0.12f, Mathf.PI - 0.12f, BrassTone, InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildMoraleIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color heartCol = new Color(0.84f, 0.32f, 0.26f, 1f);
            Color highlight = new Color(0.95f, 0.55f, 0.42f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x / (float)s - 0.5f) / 0.28f;
                    float v = (y / (float)s - 0.46f) / 0.28f;
                    float eq = Mathf.Pow(u * u + v * v - 1f, 3f) - u * u * v * v * v;
                    if (eq <= 0.12f)
                        px[y * s + x] = eq > -0.14f ? InkDark : (u < -0.15f && v > 0.12f ? highlight : heartCol);
                }
            }
            SaveIcon(px, s, path);
        }

        private static void BuildIntegrityIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color iron = new Color(0.62f, 0.66f, 0.68f, 1f);
            for (int y = (int)(s * 0.14f); y < (int)(s * 0.86f); y++)
            {
                float ny = y / (float)s;
                float t = (ny - 0.14f) / 0.72f;
                float halfW = t < 0.55f ? Mathf.Lerp(0.03f, 0.31f, t / 0.55f) : 0.31f;
                for (int x = (int)(s * 0.14f); x < (int)(s * 0.86f); x++)
                {
                    float nx = x / (float)s;
                    float dx = Mathf.Abs(nx - 0.5f);
                    if (dx <= halfW)
                    {
                        bool border = dx >= halfW - 0.042f || ny <= 0.185f || ny >= 0.815f;
                        bool cross = Mathf.Abs(nx - 0.5f) < 0.034f || Mathf.Abs(ny - 0.53f) < 0.034f;
                        px[y * s + x] = border ? InkDark : (cross ? BrassTone : iron);
                    }
                }
            }
            SaveIcon(px, s, path);
        }

        private static void BuildLocationIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.35f, 0.04f, ParchmentLight, InkDark);
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.27f, 0.025f, ParchmentMid, InkSepia);
            for (int y = (int)(s * 0.22f); y <= (int)(s * 0.78f); y++)
            {
                float ny = y / (float)s;
                float half = (1f - Mathf.Abs(ny - 0.5f) / 0.28f) * 0.105f;
                for (int x = (int)(s * 0.36f); x <= (int)(s * 0.64f); x++)
                {
                    float nx = x / (float)s;
                    if (Mathf.Abs(nx - 0.5f) <= half)
                        px[y * s + x] = ny >= 0.5f ? new Color(0.76f, 0.22f, 0.18f, 1f) : InkDark;
                }
            }
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.055f, 0.022f, BrassTone, InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildPressureIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            Color cloud = new Color(0.80f, 0.75f, 0.69f, 1f);
            Color bolt = new Color(0.86f, 0.45f, 0.15f, 1f);
            DrawCircleNorm(px, s, 0.35f, 0.56f, 0.16f, 0.038f, cloud, InkDark);
            DrawCircleNorm(px, s, 0.52f, 0.64f, 0.19f, 0.038f, cloud, InkDark);
            DrawCircleNorm(px, s, 0.68f, 0.55f, 0.145f, 0.038f, cloud, InkDark);
            DrawBoxNorm(px, s, 0.52f, 0.52f, 0.38f, 0.15f, 0f, cloud, Color.clear, 0f);
            DrawLineNorm(px, s, 0.53f, 0.52f, 0.42f, 0.33f, 0.045f, InkDark);
            DrawLineNorm(px, s, 0.42f, 0.33f, 0.55f, 0.33f, 0.045f, InkDark);
            DrawLineNorm(px, s, 0.55f, 0.33f, 0.44f, 0.15f, 0.045f, InkDark);
            DrawLineNorm(px, s, 0.53f, 0.52f, 0.42f, 0.33f, 0.025f, bolt);
            DrawLineNorm(px, s, 0.42f, 0.33f, 0.55f, 0.33f, 0.025f, bolt);
            DrawLineNorm(px, s, 0.55f, 0.33f, 0.44f, 0.15f, 0.025f, bolt);
            SaveIcon(px, s, path);
        }

        private static void BuildLogIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            DrawBoxNorm(px, s, 0.5f, 0.5f, 0.54f, 0.68f, 0f, ParchmentLight, InkDark, 0.042f);
            DrawLineNorm(px, s, 0.31f, 0.66f, 0.68f, 0.66f, 0.03f, InkSepia);
            DrawLineNorm(px, s, 0.31f, 0.54f, 0.68f, 0.54f, 0.03f, InkSepia);
            DrawLineNorm(px, s, 0.31f, 0.42f, 0.58f, 0.42f, 0.03f, InkSepia);
            DrawLineNorm(px, s, 0.31f, 0.30f, 0.65f, 0.30f, 0.03f, InkSepia);
            SaveIcon(px, s, path);
        }

        private static void BuildHelpIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.35f, 0.04f, ParchmentLight, InkDark);
            DrawArcNorm(px, s, 0.5f, 0.60f, 0.135f, 0.052f, -0.35f, Mathf.PI + 0.25f, InkDark, InkDark);
            DrawLineNorm(px, s, 0.61f, 0.54f, 0.50f, 0.41f, 0.048f, InkDark);
            DrawCircleNorm(px, s, 0.50f, 0.27f, 0.042f, 0f, InkDark, InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildMenuIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            DrawLineNorm(px, s, 0.22f, 0.68f, 0.78f, 0.68f, 0.055f, InkDark);
            DrawLineNorm(px, s, 0.22f, 0.50f, 0.78f, 0.50f, 0.055f, InkDark);
            DrawLineNorm(px, s, 0.22f, 0.32f, 0.78f, 0.32f, 0.055f, InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildPauseIcon(string path)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            DrawBoxNorm(px, s, 0.36f, 0.50f, 0.13f, 0.54f, 0f, InkDark, InkDark, 0.02f);
            DrawBoxNorm(px, s, 0.64f, 0.50f, 0.13f, 0.54f, 0f, InkDark, InkDark, 0.02f);
            SaveIcon(px, s, path);
        }

        private static void BuildPlayIcon(string path, int arrows)
        {
            const int s = 256;
            Color[] px = CreateBlank(s);
            float spacing = arrows == 1 ? 0f : (arrows == 2 ? 0.23f : 0.20f);
            float startX = 0.5f - (arrows - 1) * spacing * 0.5f;
            float triW = arrows == 3 ? 0.17f : 0.23f;
            float triH = arrows == 3 ? 0.22f : 0.28f;

            for (int i = 0; i < arrows; i++)
            {
                float cx = startX + i * spacing;
                for (int y = (int)((0.5f - triH) * s); y <= (int)((0.5f + triH) * s); y++)
                {
                    float ny = y / (float)s;
                    float frac = 1f - Mathf.Abs(ny - 0.5f) / triH;
                    float xMin = cx - triW * 0.45f;
                    float xMax = xMin + frac * triW;
                    for (int x = (int)(xMin * s); x <= (int)(xMax * s); x++)
                    {
                        if (x >= 0 && x < s && y >= 0 && y < s)
                            px[y * s + x] = InkDark;
                    }
                }
            }
            SaveIcon(px, s, path);
        }

        private static void BuildCloseIcon(string path)
        {
            const int s = 192;
            Color[] px = CreateBlank(s);
            DrawLineNorm(px, s, 0.24f, 0.24f, 0.76f, 0.76f, 0.068f, InkDark);
            DrawLineNorm(px, s, 0.76f, 0.24f, 0.24f, 0.76f, 0.068f, InkDark);
            SaveIcon(px, s, path);
        }

        private static void BuildShipEmblem(string path)
        {
            const int s = 512;
            Color[] px = CreateBlank(s);
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.44f, 0.032f, ParchmentWarm, InkDark);
            DrawCircleNorm(px, s, 0.5f, 0.5f, 0.385f, 0.018f, ParchmentLight, InkSepia);
            DrawLineNorm(px, s, 0.5f, 0.12f, 0.5f, 0.88f, 0.015f, InkSepia);
            DrawLineNorm(px, s, 0.12f, 0.5f, 0.88f, 0.5f, 0.015f, InkSepia);

            for (int y = (int)(s * 0.40f); y < (int)(s * 0.77f); y++)
            {
                for (int x = (int)(s * 0.18f); x < (int)(s * 0.82f); x++)
                {
                    float nx = x / (float)s;
                    float ny = y / (float)s;
                    float dx = (nx - 0.5f) / 0.28f;
                    float dy = (ny - 0.58f) / 0.14f;
                    float d = dx * dx + dy * dy;
                    if (d <= 1.08f)
                        px[y * s + x] = d >= 0.82f ? InkDark : (Mathf.Abs(dy) < 0.24f ? BrassTone : WoodWarm);
                }
            }
            DrawBoxNorm(px, s, 0.50f, 0.32f, 0.30f, 0.09f, 0f, WoodWarm, InkDark, 0.02f);
            DrawLineNorm(px, s, 0.36f, 0.45f, 0.39f, 0.36f, 0.016f, InkDark);
            DrawLineNorm(px, s, 0.64f, 0.45f, 0.61f, 0.36f, 0.016f, InkDark);
            SaveIcon(px, s, path);
        }

        private static float SignedDistRoundedRect(float x, float y, float halfW, float halfH, float r)
        {
            float qx = Mathf.Abs(x) - (halfW - r);
            float qy = Mathf.Abs(y) - (halfH - r);
            float outDist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            float inDist = Mathf.Min(Mathf.Max(qx, qy), 0f);
            return outDist + inDist - r;
        }

        private static void DrawCirclePx(Color[] px, int w, int h, float cx, float cy, float r, float stroke, Color fill, Color outline)
        {
            for (int y = Mathf.Max(0, (int)(cy - r - 2)); y <= Mathf.Min(h - 1, (int)(cy + r + 2)); y++)
            {
                for (int x = Mathf.Max(0, (int)(cx - r - 2)); x <= Mathf.Min(w - 1, (int)(cx + r + 2)); x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d <= r)
                        px[y * w + x] = d >= r - stroke ? outline : fill;
                }
            }
        }

        private static void DrawCircleNorm(Color[] px, int s, float cx, float cy, float r, float stroke, Color fill, Color outline)
        {
            DrawCirclePx(px, s, s, cx * s, cy * s, r * s, stroke * s, fill, outline);
        }

        private static void DrawArcNorm(Color[] px, int s, float cx, float cy, float r, float width, float startAngle, float endAngle, Color fill, Color outline)
        {
            float cpx = cx * s, cpy = cy * s, rp = r * s, wp = width * s;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x - cpx;
                    float dy = y - cpy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    if (d <= rp && d >= rp - wp && ang >= startAngle && ang <= endAngle)
                        px[y * s + x] = d >= rp - wp * 0.55f ? outline : fill;
                }
            }
        }

        private static void DrawBoxNorm(Color[] px, int s, float cx, float cy, float bw, float bh, float rad, Color fill, Color outline, float stroke)
        {
            float cpx = cx * s, cpy = cy * s, bwp = bw * s, bhp = bh * s, sp = stroke * s;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float lx = (x - cpx) * cos + (y - cpy) * sin;
                    float ly = -(x - cpx) * sin + (y - cpy) * cos;
                    if (Mathf.Abs(lx) <= bwp * 0.5f && Mathf.Abs(ly) <= bhp * 0.5f)
                    {
                        bool isBorder = outline.a > 0f && (Mathf.Abs(lx) >= bwp * 0.5f - sp || Mathf.Abs(ly) >= bhp * 0.5f - sp);
                        px[y * s + x] = isBorder ? outline : fill;
                    }
                }
            }
        }

        private static void DrawLineNorm(Color[] px, int s, float x0, float y0, float x1, float y1, float thickness, Color col)
        {
            float px0 = x0 * s, py0 = y0 * s, px1 = x1 * s, py1 = y1 * s, tp = thickness * s;
            float len = Mathf.Sqrt((px1 - px0) * (px1 - px0) + (py1 - py0) * (py1 - py0));
            int steps = Mathf.CeilToInt(len * 2f) + 1;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = Mathf.Lerp(px0, px1, t);
                float y = Mathf.Lerp(py0, py1, t);
                for (int py = Mathf.Max(0, (int)(y - tp)); py <= Mathf.Min(s - 1, (int)(y + tp)); py++)
                {
                    for (int pxIdx = Mathf.Max(0, (int)(x - tp)); pxIdx <= Mathf.Min(s - 1, (int)(x + tp)); pxIdx++)
                    {
                        float d = Mathf.Sqrt((pxIdx - x) * (pxIdx - x) + (py - y) * (py - y));
                        if (d <= tp * 0.6f)
                            px[py * s + pxIdx] = col;
                    }
                }
            }
        }

        private static Color[] CreateBlank(int s)
        {
            Color[] px = new Color[s * s];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;
            return px;
        }

        private static void SaveIcon(Color[] px, int s, string path)
        {
            int outS = s / 2;
            Color[] outPx = new Color[outS * outS];
            for (int y = 0; y < outS; y++)
            {
                for (int x = 0; x < outS; x++)
                {
                    int sx = x * 2;
                    int sy = y * 2;
                    Color c00 = px[sy * s + sx];
                    Color c10 = px[sy * s + sx + 1];
                    Color c01 = px[(sy + 1) * s + sx];
                    Color c11 = px[(sy + 1) * s + sx + 1];

                    float aSum = c00.a + c10.a + c01.a + c11.a;
                    if (aSum <= 0.001f)
                    {
                        outPx[y * outS + x] = Color.clear;
                        continue;
                    }

                    float r = (c00.r * c00.a + c10.r * c10.a + c01.r * c01.a + c11.r * c11.a) / aSum;
                    float g = (c00.g * c00.a + c10.g * c10.a + c01.g * c01.a + c11.g * c11.a) / aSum;
                    float b = (c00.b * c00.a + c10.b * c10.a + c01.b * c01.a + c11.b * c11.a) / aSum;
                    outPx[y * outS + x] = new Color(r, g, b, aSum * 0.25f);
                }
            }

            Texture2D tex = new Texture2D(outS, outS, TextureFormat.RGBA32, false);
            tex.SetPixels(outPx);
            tex.Apply();
            SaveSpritePng(tex, path, Vector4.zero, 100f);
            Object.DestroyImmediate(tex);
        }

        private static void SaveSpritePng(Texture2D tex, string path, Vector4 border, float ppu)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.spriteBorder = border;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static void EnsureFolder(string parent, string child)
        {
            string full = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(full))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}
