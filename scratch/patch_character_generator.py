import re

with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    content = f.read()

# 1. Update default size in GenerateCharacterToken
old_sig = 'public static Sprite GenerateCharacterToken(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = 64, int height = 96)'
new_sig = 'public static Sprite GenerateCharacterToken(CrewAppearance appearance, CharacterCustomizationLibrary library, int width = 64, int height = 76)'
assert old_sig in content, 'GenerateCharacterToken signature not found!'
content = content.replace(old_sig, new_sig)

# 2. Add LerpColor after MultiplyColor if not present
if 'LerpColor' not in content:
    multiply_method = """        private static Color32 MultiplyColor(Color32 c, float factor)
        {
            return new Color32(
                (byte)Mathf.Clamp(c.r * factor, 0f, 255f),
                (byte)Mathf.Clamp(c.g * factor, 0f, 255f),
                (byte)Mathf.Clamp(c.b * factor, 0f, 255f),
                c.a
            );
        }"""

    lerp_method = """        private static Color32 MultiplyColor(Color32 c, float factor)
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
        }"""

    assert multiply_method in content, 'MultiplyColor not found!'
    content = content.replace(multiply_method, lerp_method)

# 3. Replace DrawFullBodyToken
start_marker = '        // PERSONAJE COMPLETO EN LA NAVE (64x96)\n        // =========================================================================\n\n        private static void DrawFullBodyToken(Color32[] px, int w, int h, CrewAppearance app, CharacterCustomizationLibrary lib)'
end_marker = '        // =========================================================================\n        // UTILIDADES DE PÍXELES Y BLITTING'

idx1 = content.find(start_marker)
idx2 = content.find(end_marker)
assert idx1 != -1, 'start_marker not found'
assert idx2 != -1, 'end_marker not found'

new_body = """        // PERSONAJE COMPLETO EN LA NAVE (64x76) - ESTILO PIXEL ART CHIBI 16-BIT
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
"""

content = content[:idx1] + new_body + content[idx2:]

with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'w', encoding='utf-8') as f:
    f.write(content)

print('Patch applied successfully!')
