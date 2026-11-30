with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. New DrawPortraitOutfit
new_portrait_outfit_impl = """        private static void DrawPortraitOutfit(Color32[] px, int s, CrewAppearance app, CharacterCustomizationLibrary lib)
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
        }"""

# Replace in text
start_pos = text.find("private static void DrawPortraitOutfit")
end_pos = text.find("private static void DrawPortraitHeadAndNeck")

text = text[:start_pos] + new_portrait_outfit_impl + "\n\n        " + text[end_pos:]

# 2. Update DrawFullBodyToken outfit logic
old_fullbody_torso = """            // 4. Torso / Atuendo (y: 44 a 65) - Transición de cintura a hombros (V-taper o bloque)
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
            }"""

new_fullbody_torso = """            string tokenOutfitId = app.outfitId ?? "pilot_tunic";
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
            }"""

text = text.replace(old_fullbody_torso, new_fullbody_torso, 1)

with open('Assets/Scripts/Systems/CharacterSpriteGenerator.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated CharacterSpriteGenerator.cs with 6 unique outfit procedural renderings")
