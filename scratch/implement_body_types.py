with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Update DrawPortraitOutfit
old_portrait_outfit = """        private static void DrawPortraitOutfit(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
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

            int cx = s / 2;
            int shoulderTop = (int)(s * 0.36f);

            for (int y = 0; y < shoulderTop; y++)
            {
                float t = 1f - (float)y / shoulderTop;
                int halfWidth = (int)(s * 0.44f - t * t * (s * 0.15f));"""

new_portrait_outfit = """        private static void DrawPortraitOutfit(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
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

            int cx = s / 2;
            int shoulderTop = (int)(s * 0.36f);

            // Ajuste visible de hombros según el Tipo de Cuerpo
            int shoulderExtra = 0;
            if (app.bodyTypeId == "slender") shoulderExtra = -9;
            else if (app.bodyTypeId == "muscular") shoulderExtra = 9;
            else if (app.bodyTypeId == "heavy") shoulderExtra = 18;

            for (int y = 0; y < shoulderTop; y++)
            {
                float t = 1f - (float)y / shoulderTop;
                int halfWidth = (int)((s * 0.44f + shoulderExtra) - t * t * (s * 0.15f));"""

text = text.replace(old_portrait_outfit, new_portrait_outfit, 1)

# 2. Update DrawPortraitHeadAndNeck
old_head_neck = """            // Cuello
            int neckWidth = (int)(s * 0.14f);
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

            // Cabeza
            int radiusX = (int)(s * 0.24f * app.bodyScale);
            int radiusY = (int)(s * 0.28f * app.bodyScale);

            for (int y = cy - radiusY; y <= cy + radiusY; y++)
            {
                float dy = (float)(y - cy) / radiusY;
                float widthFactor = dy < 0 ? (1f + dy * 0.22f) : (1f - dy * dy * 0.15f);
                int currentRadiusX = (int)(radiusX * widthFactor);"""

new_head_neck = """            // Cuello modulado por Tipo de Cuerpo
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
                int currentRadiusX = (int)(radiusX * widthFactor);"""

text = text.replace(old_head_neck, new_head_neck, 1)

# 3. Update DrawFullBodyToken
old_body_token = """            // 1. Botas / Pies (y: 2 a 14)
            for (int y = 2; y <= 14; y++)
            {
                for (int x = cx - 12; x <= cx - 3; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
                for (int x = cx + 3; x <= cx + 12; x++) SetPixelSafe(px, w, h, x, y, bootsColor);
            }

            // 2. Piernas / Pantalones (y: 15 a 38)
            for (int y = 15; y <= 38; y++)
            {
                for (int x = cx - 11; x <= cx - 3; x++)
                {
                    Color32 c = (x == cx - 3 || x == cx - 11) ? MultiplyColor(clothSecondary, 0.8f) : clothSecondary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
                for (int x = cx + 3; x <= cx + 11; x++)
                {
                    Color32 c = (x == cx + 3 || x == cx + 11) ? MultiplyColor(clothSecondary, 0.8f) : clothSecondary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // 3. Cinturón y Hebilla (y: 39 a 43)
            for (int y = 39; y <= 43; y++)
            {
                for (int x = cx - 12; x <= cx + 12; x++)
                {
                    SetPixelSafe(px, w, h, x, y, beltColor);
                }
                for (int x = cx - 2; x <= cx + 2; x++)
                {
                    SetPixelSafe(px, w, h, x, y, buckleColor);
                }
            }

            // 4. Torso / Atuendo (y: 44 a 65)
            for (int y = 44; y <= 65; y++)
            {
                for (int x = cx - 13; x <= cx + 13; x++)
                {
                    Color32 c = (Mathf.Abs(x - cx) <= 3) ? clothSecondary : clothPrimary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // 5. Brazos y Manos (y: 42 a 63)
            for (int y = 42; y <= 63; y++)
            {
                Color32 armCol = (y <= 46) ? skin : clothPrimary;
                for (int x = cx - 17; x <= cx - 14; x++) SetPixelSafe(px, w, h, x, y, armCol);
                for (int x = cx + 14; x <= cx + 17; x++) SetPixelSafe(px, w, h, x, y, armCol);
            }

            // 6. Cuello (y: 66 a 69)
            for (int y = 66; y <= 69; y++)
            {
                for (int x = cx - 4; x <= cx + 4; x++)
                {
                    SetPixelSafe(px, w, h, x, y, skin);
                }
            }

            // 7. Cabeza y Cara (y: 70 a 86)
            int headRadiusX = (int)(9 * app.bodyScale);"""

new_body_token = """            // Parámetros morfológicos según Tipo de Cuerpo para el muñeco en la nave:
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

            // 4. Torso / Atuendo (y: 44 a 65) - Transición de cintura a hombros (V-taper o bloque)
            for (int y = 44; y <= 65; y++)
            {
                float t = (float)(y - 44) / (65 - 44);
                int currentTorsoHalfWidth = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);

                for (int x = cx - currentTorsoHalfWidth; x <= cx + currentTorsoHalfWidth; x++)
                {
                    Color32 c = (Mathf.Abs(x - cx) <= 3) ? clothSecondary : clothPrimary;
                    SetPixelSafe(px, w, h, x, y, c);
                }
            }

            // 5. Brazos y Manos (y: 42 a 63) - Posicionados exactamente en el contorno del torso
            for (int y = 42; y <= 63; y++)
            {
                float t = (float)(Mathf.Clamp(y, 44, 65) - 44) / (65 - 44);
                int currentTorsoHalfWidth = (int)Mathf.Lerp(waistHalfWidth, shoulderHalfWidth, t);
                Color32 armCol = (y <= 46) ? skin : clothPrimary;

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
            headRadiusX = (int)(headRadiusX * app.bodyScale);"""

text = text.replace(old_body_token, new_body_token, 1)

with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Applied body type visual differentiation in CharacterSpriteGenerator.cs")
