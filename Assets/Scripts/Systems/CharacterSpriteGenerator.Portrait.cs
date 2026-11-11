using UnityEngine;

namespace ShiftingWinds
{
    public static partial class CharacterSpriteGenerator
    {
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
    }
}
