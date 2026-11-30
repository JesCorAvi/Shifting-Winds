using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Generador procedimental de alta resolución de fondos de sala (500x256).
    /// Genera los sprites de arte base para las 6 salas nuevas:
    /// Storage, Library, Gym, Brig, Cartographer y Counselor.
    /// </summary>
    public static class RoomSpriteBuilder
    {
        private const int W = 500;
        private const int H = 256;
        private const string SpritesDir = "Assets/Sprites/Rooms";

        [MenuItem("Shifting Winds/Generar Sprites de Salas Nuevas")]
        public static void GenerateAllNewRoomSprites()
        {
            if (!Directory.Exists(SpritesDir))
                Directory.CreateDirectory(SpritesDir);

            GenerateAndSave("Room_Storage.png", DrawStorageRoom);
            GenerateAndSave("Room_Library.png", DrawLibraryRoom);
            GenerateAndSave("Room_Gym.png", DrawGymRoom);
            GenerateAndSave("Room_Brig.png", DrawBrigRoom);
            GenerateAndSave("Room_Cartographer.png", DrawCartographerRoom);
            GenerateAndSave("Room_Counselor.png", DrawCounselorRoom);

            AssetDatabase.Refresh();

            // Configurar TextureImporters y enlazar a ScriptableObjects
            ConfigureAndLinkRoomSprites();

            Debug.Log("[RoomSpriteBuilder] ¡Las 6 salas nuevas se han generado y enlazado con éxito!");
        }

        private static void GenerateAndSave(string filename, System.Action<Color32[], int, int> drawAction)
        {
            Color32[] px = new Color32[W * H];
            drawAction(px, W, H);

            Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.SetPixels32(px);
            tex.Apply();

            byte[] pngData = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            string path = Path.Combine(SpritesDir, filename);
            File.WriteAllBytes(path, pngData);
        }

        public static void ConfigureAndLinkRoomSprites()
        {
            string[] roomFiles = new string[]
            {
                "Room_Storage.png",
                "Room_Library.png",
                "Room_Gym.png",
                "Room_Brig.png",
                "Room_Cartographer.png",
                "Room_Counselor.png"
            };

            foreach (string file in roomFiles)
            {
                string path = $"{SpritesDir}/{file}";
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100f;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.isReadable = true;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.textureCompression = TextureImporterCompression.Compressed;
                    importer.SaveAndReimport();
                }
            }

            // Enlazar a RoomDefinitions
            LinkSpriteToRoom("Assets/Data/Rooms/Storage.asset", "Room_Storage.png");
            LinkSpriteToRoom("Assets/Data/Rooms/Library.asset", "Room_Library.png");
            LinkSpriteToRoom("Assets/Data/Rooms/Gym.asset", "Room_Gym.png");
            LinkSpriteToRoom("Assets/Data/Rooms/Brig.asset", "Room_Brig.png");
            LinkSpriteToRoom("Assets/Data/Rooms/Cartographer.asset", "Room_Cartographer.png");
            LinkSpriteToRoom("Assets/Data/Rooms/Counselor.asset", "Room_Counselor.png");

            AssetDatabase.SaveAssets();
        }

        private static void LinkSpriteToRoom(string assetPath, string spriteFile)
        {
            RoomDefinition room = AssetDatabase.LoadAssetAtPath<RoomDefinition>(assetPath);
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{spriteFile}");
            if (room != null && spr != null)
            {
                room.backgroundSprite = spr;
                EditorUtility.SetDirty(room);
            }
        }

        // =========================================================================
        // DIBUJADO DE CADA SALA
        // =========================================================================

        private static void DrawStorageRoom(Color32[] px, int w, int h)
        {
            // Fondo de tablas de madera cálidas
            DrawBaseRoomBackdrop(px, w, h,
                wallColorA: new Color32(82, 58, 38, 255),
                wallColorB: new Color32(66, 46, 29, 255),
                floorColor: new Color32(52, 36, 22, 255));

            // Estantería a la izquierda (x: 25 a 140)
            FillRect(px, w, h, 25, 36, 12, 170, new Color32(40, 27, 16, 255));
            FillRect(px, w, h, 135, 36, 12, 170, new Color32(40, 27, 16, 255));
            FillRect(px, w, h, 25, 90, 122, 10, new Color32(55, 38, 24, 255));
            FillRect(px, w, h, 25, 145, 122, 10, new Color32(55, 38, 24, 255));
            FillRect(px, w, h, 25, 200, 122, 10, new Color32(55, 38, 24, 255));

            // Cajas en estante inferior
            DrawCrate(px, w, h, 42, 36, 44, 48, new Color32(140, 95, 55, 255));
            DrawCrate(px, w, h, 90, 36, 40, 42, new Color32(115, 78, 44, 255));

            // Sacos de provisiones en estante medio
            FillEllipse(px, w, h, 55, 118, 16, 20, new Color32(175, 155, 120, 255));
            FillEllipse(px, w, h, 85, 115, 15, 18, new Color32(160, 140, 110, 255));
            FillEllipse(px, w, h, 115, 118, 17, 21, new Color32(180, 160, 125, 255));

            // Frascos y latas en estante superior
            FillRect(px, w, h, 45, 155, 14, 24, new Color32(90, 130, 110, 255));
            FillRect(px, w, h, 65, 155, 16, 20, new Color32(160, 100, 50, 255));
            FillRect(px, w, h, 90, 155, 15, 26, new Color32(80, 120, 140, 255));
            FillRect(px, w, h, 112, 155, 18, 18, new Color32(140, 130, 120, 255));

            // Cuerda colgada en la pared (x: 165, y: 130)
            for (int r = 16; r <= 22; r += 2)
                DrawCircleOutline(px, w, h, 170, 140, r, new Color32(170, 140, 95, 255));

            // Barriles grandes de agua/ron en el centro-derecha (x: 200 a 290)
            DrawBarrel(px, w, h, 205, 36, 48, 75, new Color32(105, 68, 38, 255));
            DrawBarrel(px, w, h, 255, 36, 44, 65, new Color32(120, 80, 45, 255));

            // Gran pila de cajas de carga (x: 320 a 460)
            DrawCrate(px, w, h, 320, 36, 68, 62, new Color32(145, 100, 58, 255));
            DrawCrate(px, w, h, 392, 36, 68, 62, new Color32(130, 88, 50, 255));
            DrawCrate(px, w, h, 350, 98, 65, 58, new Color32(155, 110, 65, 255));

            // Farol de barco colgado del techo con luz cálida
            DrawChain(px, w, h, 240, 210, 242, new Color32(70, 55, 45, 255));
            DrawLantern(px, w, h, 240, 185, 22, 30, new Color32(235, 175, 60, 255));
            AddRadialGlow(px, w, h, 240, 195, 75, new Color32(255, 200, 90, 80));
        }

        private static void DrawLibraryRoom(Color32[] px, int w, int h)
        {
            // Fondo caoba refinado
            DrawBaseRoomBackdrop(px, w, h,
                wallColorA: new Color32(50, 32, 28, 255),
                wallColorB: new Color32(38, 24, 20, 255),
                floorColor: new Color32(44, 26, 20, 255));

            // Estantería monumental de pared completa (x: 35 a 465, y: 36 a 228)
            FillRect(px, w, h, 35, 36, 430, 192, new Color32(32, 20, 16, 255));
            for (int sy = 36; sy <= 228; sy += 48)
                FillRect(px, w, h, 35, sy, 430, 8, new Color32(65, 42, 30, 255));

            // Columnas verticales de la estantería
            for (int sx = 35; sx <= 465; sx += 86)
                FillRect(px, w, h, sx, 36, 10, 192, new Color32(55, 35, 25, 255));

            // Libros en las baldas con paleta rica
            Color32[] bookColors = new Color32[]
            {
                new Color32(150, 40, 40, 255),  // Borgoña
                new Color32(45, 85, 135, 255),  // Azul real
                new Color32(40, 110, 70, 255),  // Verde esmeralda
                new Color32(180, 140, 50, 255), // Dorado/cuero
                new Color32(105, 65, 45, 255),  // Cuero marrón
                new Color32(75, 45, 90, 255),   // Púrpura oscuro
                new Color32(130, 70, 40, 255)   // Ocre
            };

            int colIdx = 0;
            for (int shelfY = 44; shelfY <= 188; shelfY += 48)
            {
                int curX = 48;
                while (curX < 455)
                {
                    if ((curX - 35) % 86 < 12) { curX += 12; continue; }
                    int bw = ((colIdx * 7 + shelfY) % 6) + 7;
                    int bh = 34 + ((colIdx * 11) % 8);
                    if (curX + bw > 455) break;

                    Color32 bColor = bookColors[colIdx % bookColors.Length];
                    FillRect(px, w, h, curX, shelfY, bw, bh, bColor);
                    // Línea dorada en el lomo
                    FillRect(px, w, h, curX + 1, shelfY + bh - 8, bw - 2, 2, new Color32(220, 190, 90, 200));

                    curX += bw + 1;
                    colIdx++;
                }
            }

            // Gran escritorio de estudio caoba en el centro (x: 180 a 330, y: 36 a 95)
            FillRect(px, w, h, 185, 36, 12, 50, new Color32(48, 30, 20, 255));
            FillRect(px, w, h, 313, 36, 12, 50, new Color32(48, 30, 20, 255));
            FillRect(px, w, h, 175, 86, 160, 14, new Color32(75, 48, 32, 255));
            FillRect(px, w, h, 173, 98, 164, 4, new Color32(95, 60, 40, 255));

            // Libro abierto sobre el escritorio (x: 215 a 275, y: 100 a 118)
            FillRect(px, w, h, 215, 100, 30, 16, new Color32(230, 220, 195, 255));
            FillRect(px, w, h, 245, 100, 30, 16, new Color32(225, 215, 190, 255));
            FillRect(px, w, h, 243, 98, 4, 19, new Color32(110, 60, 30, 255));
            for (int ly = 104; ly <= 113; ly += 3)
            {
                FillRect(px, w, h, 218, ly, 22, 1, new Color32(90, 80, 70, 200));
                FillRect(px, w, h, 248, ly, 22, 1, new Color32(90, 80, 70, 200));
            }

            // Tintero y pluma
            FillRect(px, w, h, 285, 100, 8, 8, new Color32(30, 30, 35, 255));
            DrawLine(px, w, h, 290, 105, 302, 124, new Color32(230, 230, 230, 255), 2);

            // Lámpara de banquero con luz verde/ámbar sobre el escritorio
            FillRect(px, w, h, 185, 100, 18, 4, new Color32(180, 140, 50, 255));
            FillRect(px, w, h, 192, 104, 4, 18, new Color32(180, 140, 50, 255));
            FillEllipse(px, w, h, 194, 122, 14, 7, new Color32(35, 115, 75, 255));
            AddRadialGlow(px, w, h, 194, 118, 65, new Color32(255, 225, 120, 90));

            // Esfera armilar / Globo terráqueo a la derecha (x: 390, y: 36 a 115)
            FillRect(px, w, h, 385, 36, 6, 45, new Color32(60, 40, 25, 255));
            FillRect(px, w, h, 405, 36, 6, 45, new Color32(60, 40, 25, 255));
            FillCircle(px, w, h, 398, 102, 22, new Color32(65, 120, 140, 255));
            DrawCircleOutline(px, w, h, 398, 102, 23, new Color32(200, 160, 60, 255));
            DrawCircleOutline(px, w, h, 398, 102, 28, new Color32(180, 140, 50, 255));
        }

        private static void DrawGymRoom(Color32[] px, int w, int h)
        {
            // Fondo industrial reforzado con vigas y remaches
            DrawBaseRoomBackdrop(px, w, h,
                wallColorA: new Color32(68, 52, 44, 255),
                wallColorB: new Color32(54, 40, 34, 255),
                floorColor: new Color32(42, 32, 26, 255));

            // Vigas de acero en X en la pared de fondo
            DrawLine(px, w, h, 40, 40, 240, 230, new Color32(55, 48, 45, 255), 6);
            DrawLine(px, w, h, 40, 230, 240, 40, new Color32(55, 48, 45, 255), 6);
            DrawLine(px, w, h, 260, 40, 460, 230, new Color32(55, 48, 45, 255), 6);
            DrawLine(px, w, h, 260, 230, 460, 40, new Color32(55, 48, 45, 255), 6);

            // Alfombra/estera de goma antideslizante en el centro del suelo
            FillRect(px, w, h, 140, 24, 220, 14, new Color32(32, 30, 32, 255));
            for (int mx = 145; mx < 355; mx += 15)
                DrawLine(px, w, h, mx, 25, mx + 8, 37, new Color32(45, 44, 48, 255), 2);

            // Saco de boxeo pesado colgado del techo (x: 80, y: 70 a 180)
            DrawChain(px, w, h, 75, 175, 238, new Color32(90, 85, 80, 255));
            DrawChain(px, w, h, 95, 175, 238, new Color32(90, 85, 80, 255));
            FillRect(px, w, h, 65, 75, 40, 100, new Color32(115, 45, 35, 255));
            FillEllipse(px, w, h, 85, 75, 20, 8, new Color32(95, 35, 25, 255));
            FillEllipse(px, w, h, 85, 175, 20, 8, new Color32(135, 55, 42, 255));
            // Bandas de cuero y refuerzo
            FillRect(px, w, h, 65, 105, 40, 6, new Color32(45, 35, 30, 255));
            FillRect(px, w, h, 65, 145, 40, 6, new Color32(45, 35, 30, 255));

            // Banco de press/ejercicios en el centro (x: 180 a 290, y: 36 a 72)
            FillRect(px, w, h, 190, 36, 12, 30, new Color32(45, 45, 50, 255));
            FillRect(px, w, h, 275, 36, 12, 30, new Color32(45, 45, 50, 255));
            FillRect(px, w, h, 175, 66, 125, 14, new Color32(95, 40, 35, 255));
            // Acolchado de cuero con tachuelas
            for (int bx = 185; bx <= 290; bx += 20)
                FillCircle(px, w, h, bx, 73, 2, new Color32(180, 150, 80, 255));

            // Mancuernas en rack a la derecha del banco (x: 310 a 350)
            FillRect(px, w, h, 312, 36, 8, 48, new Color32(60, 55, 55, 255));
            FillRect(px, w, h, 345, 36, 8, 48, new Color32(60, 55, 55, 255));
            DrawDumbbell(px, w, h, 330, 48, 30);
            DrawDumbbell(px, w, h, 330, 68, 26);
            DrawDumbbell(px, w, h, 330, 86, 22);

            // Barra olímpica grande con discos pesados a la derecha (x: 380 a 460)
            FillRect(px, w, h, 395, 36, 10, 65, new Color32(50, 50, 55, 255));
            FillRect(px, w, h, 445, 36, 10, 65, new Color32(50, 50, 55, 255));
            FillRect(px, w, h, 380, 95, 88, 6, new Color32(180, 185, 190, 255));
            // Discos de fundición de hierro
            FillEllipse(px, w, h, 390, 98, 6, 26, new Color32(35, 35, 40, 255));
            FillEllipse(px, w, h, 394, 98, 5, 22, new Color32(45, 45, 50, 255));
            FillEllipse(px, w, h, 450, 98, 6, 26, new Color32(35, 35, 40, 255));
            FillEllipse(px, w, h, 454, 98, 5, 22, new Color32(45, 45, 50, 255));

            // Pesa rusa / Kettlebell en el suelo (x: 155, y: 36)
            FillCircle(px, w, h, 160, 48, 10, new Color32(40, 40, 45, 255));
            DrawCircleOutline(px, w, h, 160, 60, 6, new Color32(40, 40, 45, 255));
        }

        private static void DrawBrigRoom(Color32[] px, int w, int h)
        {
            // Fondo de planchas de hierro oscuro, frío y lúgubre
            DrawBaseRoomBackdrop(px, w, h,
                wallColorA: new Color32(42, 44, 48, 255),
                wallColorB: new Color32(30, 32, 36, 255),
                floorColor: new Color32(28, 28, 32, 255));

            // Remaches y manchas de óxido en las paredes metálicas
            for (int ry = 50; ry <= 220; ry += 35)
            {
                for (int rx = 30; rx <= 470; rx += 50)
                {
                    FillCircle(px, w, h, rx, ry, 2, new Color32(65, 68, 75, 255));
                    FillPixelSafe(px, w, h, rx, ry + 1, new Color32(85, 90, 100, 255));
                }
            }

            // Ventanuco alto enrejado con haz de luz fría (x: 370 a 420, y: 170 a 215)
            FillRect(px, w, h, 370, 170, 50, 45, new Color32(70, 95, 120, 255));
            DrawRectOutline(px, w, h, 368, 168, 54, 49, new Color32(20, 20, 25, 255), 3);
            FillRect(px, w, h, 385, 170, 4, 45, new Color32(20, 20, 25, 255));
            FillRect(px, w, h, 402, 170, 4, 45, new Color32(20, 20, 25, 255));

            // Haz de luz de luna diagonal que ilumina el suelo
            for (int y = 36; y <= 170; y++)
            {
                float t = (y - 36) / 134f;
                int minX = (int)Mathf.Lerp(250, 375, t);
                int maxX = (int)Mathf.Lerp(410, 415, t);
                for (int x = minX; x <= maxX; x++)
                {
                    Color32 cur = px[y * w + x];
                    byte r = (byte)Mathf.Clamp(cur.r + 20, 0, 255);
                    byte g = (byte)Mathf.Clamp(cur.g + 30, 0, 255);
                    byte b = (byte)Mathf.Clamp(cur.b + 45, 0, 255);
                    px[y * w + x] = new Color32(r, g, b, 255);
                }
            }

            // Grilletes y cadenas colgando de la pared (x: 235 a 265, y: 100 a 160)
            FillCircle(px, w, h, 240, 155, 6, new Color32(75, 75, 80, 255));
            DrawChain(px, w, h, 240, 115, 150, new Color32(70, 70, 75, 255));
            DrawCircleOutline(px, w, h, 240, 110, 7, new Color32(65, 65, 70, 255));

            // Catrecillo de preso de hierro con manta oscura (x: 290 a 445, y: 36 a 80)
            FillRect(px, w, h, 295, 36, 8, 30, new Color32(40, 40, 45, 255));
            FillRect(px, w, h, 435, 36, 8, 30, new Color32(40, 40, 45, 255));
            FillRect(px, w, h, 290, 62, 155, 8, new Color32(50, 50, 55, 255));
            // Colchón de paja y manta basta
            FillRect(px, w, h, 292, 70, 150, 12, new Color32(110, 95, 70, 255));
            FillRect(px, w, h, 330, 70, 112, 14, new Color32(55, 58, 65, 255));

            // Cuenco de latón abollado en el suelo (x: 215, y: 36)
            FillEllipse(px, w, h, 225, 42, 14, 6, new Color32(85, 90, 95, 255));

            // BARRAS DE CALABOZO EN PRIMER TÉRMINO (x: 160 a 180)
            FillRect(px, w, h, 160, 36, 18, 205, new Color32(35, 35, 40, 255));
            // Marco de la puerta de celda
            DrawRectOutline(px, w, h, 158, 36, 22, 205, new Color32(20, 20, 22, 255), 2);
            // Barrotes verticales gruesos de hierro
            for (int barX = 45; barX < 155; barX += 24)
            {
                FillRect(px, w, h, barX, 36, 6, 205, new Color32(50, 52, 58, 255));
                FillRect(px, w, h, barX + 1, 36, 2, 205, new Color32(85, 88, 95, 255)); // Brillo metálico
            }
            // Cerrojo/candado pesado
            FillRect(px, w, h, 155, 120, 24, 28, new Color32(140, 115, 60, 255));
            DrawCircleOutline(px, w, h, 167, 148, 8, new Color32(110, 90, 45, 255));
        }

        private static void DrawCartographerRoom(Color32[] px, int w, int h)
        {
            // Fondo náutico de madera noble con molduras
            DrawBaseRoomBackdrop(px, w, h,
                wallColorA: new Color32(65, 55, 45, 255),
                wallColorB: new Color32(50, 42, 34, 255),
                floorColor: new Color32(48, 38, 28, 255));

            // Mapa de archipiélago grande colgado en la pared (x: 50 a 190, y: 110 a 210)
            FillRect(px, w, h, 50, 110, 140, 100, new Color32(220, 205, 175, 255));
            DrawRectOutline(px, w, h, 48, 108, 144, 104, new Color32(65, 45, 25, 255), 2);
            // Dibujar islas en el mapa
            FillEllipse(px, w, h, 85, 165, 20, 14, new Color32(130, 145, 105, 255));
            FillEllipse(px, w, h, 145, 140, 24, 16, new Color32(140, 150, 110, 255));
            FillEllipse(px, w, h, 125, 180, 15, 10, new Color32(125, 140, 100, 255));
            // Rosa de los vientos en el mapa
            DrawCircleOutline(px, w, h, 165, 185, 12, new Color32(150, 70, 50, 255));

            // Gran mesa de dibujo y cartografía inclinada (x: 120 a 330, y: 36 a 110)
            FillRect(px, w, h, 135, 36, 14, 55, new Color32(55, 40, 28, 255));
            FillRect(px, w, h, 305, 36, 14, 55, new Color32(55, 40, 28, 255));
            FillRect(px, w, h, 115, 85, 220, 18, new Color32(95, 68, 45, 255));
            // Tablero inclinado
            FillRect(px, w, h, 118, 98, 214, 8, new Color32(125, 88, 58, 255));

            // Mapa extendido en la mesa
            FillRect(px, w, h, 150, 95, 140, 16, new Color32(230, 215, 185, 255));
            FillEllipse(px, w, h, 185, 102, 12, 5, new Color32(120, 140, 95, 255));
            FillEllipse(px, w, h, 235, 104, 15, 6, new Color32(135, 145, 100, 255));

            // Compás náutico de latón y regla sobre la mesa
            DrawLine(px, w, h, 205, 100, 212, 118, new Color32(205, 165, 60, 255), 2);
            DrawLine(px, w, h, 212, 118, 219, 100, new Color32(205, 165, 60, 255), 2);
            FillRect(px, w, h, 260, 98, 28, 4, new Color32(190, 150, 50, 255));

            // Ojo de buey / Porthole con vista al cielo exterior a la derecha (x: 390 a 460, y: 120 a 190)
            FillCircle(px, w, h, 425, 155, 34, new Color32(95, 160, 215, 255));
            // Nubes en el ojo de buey
            FillCircle(px, w, h, 415, 150, 14, new Color32(245, 250, 255, 240));
            FillCircle(px, w, h, 432, 152, 16, new Color32(245, 250, 255, 240));
            // Marco de latón del ojo de buey con remaches
            DrawCircleOutline(px, w, h, 425, 155, 35, new Color32(180, 140, 50, 255));
            DrawCircleOutline(px, w, h, 425, 155, 39, new Color32(135, 100, 35, 255));
            for (int ang = 0; ang < 360; ang += 45)
            {
                float rad = ang * Mathf.Deg2Rad;
                int rx = 425 + (int)(Mathf.Cos(rad) * 37);
                int ry = 155 + (int)(Mathf.Sin(rad) * 37);
                FillCircle(px, w, h, rx, ry, 2, new Color32(225, 190, 80, 255));
            }

            // Telescopio de latón montado sobre trípode (x: 375 a 445, y: 36 a 135)
            DrawLine(px, w, h, 385, 36, 405, 115, new Color32(65, 45, 30, 255), 3);
            DrawLine(px, w, h, 425, 36, 405, 115, new Color32(65, 45, 30, 255), 3);
            DrawLine(px, w, h, 390, 105, 440, 138, new Color32(215, 175, 65, 255), 6);
            DrawLine(px, w, h, 435, 134, 455, 148, new Color32(235, 195, 80, 255), 4);

            // Farol de latón cardánico colgado del techo sobre la mesa
            DrawChain(px, w, h, 225, 205, 242, new Color32(75, 60, 45, 255));
            DrawLantern(px, w, h, 225, 180, 20, 26, new Color32(240, 185, 70, 255));
            AddRadialGlow(px, w, h, 225, 190, 75, new Color32(255, 215, 100, 85));
        }

        private static void DrawCounselorRoom(Color32[] px, int w, int h)
        {
            // Fondo acogedor y sereno: friso verde salvia abajo y crema cálido arriba
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (y < 36)
                        px[y * w + x] = new Color32(48, 36, 26, 255); // Suelo parquet
                    else if (y < 115)
                        px[y * w + x] = (x % 30 == 0) ? new Color32(42, 68, 62, 255) : new Color32(58, 92, 84, 255); // Friso salvia
                    else if (y == 115 || y == 116)
                        px[y * w + x] = new Color32(95, 72, 48, 255); // Moldura divisoria
                    else
                        px[y * w + x] = new Color32(88, 78, 68, 255); // Pared crema cálida
                }
            }
            DrawRoomBorders(px, w, h);

            // Elegante alfombra ovalada en el centro (x: 120 a 370, y: 24 a 42)
            FillEllipse(px, w, h, 245, 33, 120, 9, new Color32(115, 45, 55, 255));
            DrawEllipseOutline(px, w, h, 245, 33, 120, 9, new Color32(195, 155, 75, 255));

            // Sillón orejero confortable de terciopelo a la izquierda (x: 75 a 195, y: 36 a 140)
            // Patas de madera
            FillRect(px, w, h, 88, 36, 8, 24, new Color32(48, 32, 22, 255));
            FillRect(px, w, h, 172, 36, 8, 24, new Color32(48, 32, 22, 255));
            // Asiento y respaldo mullido
            FillRect(px, w, h, 80, 58, 105, 32, new Color32(135, 55, 65, 255));
            FillRect(px, w, h, 85, 90, 95, 48, new Color32(125, 48, 58, 255));
            // Botones del capitoné
            for (int ty = 96; ty <= 130; ty += 14)
            {
                for (int tx = 98; tx <= 168; tx += 20)
                    FillCircle(px, w, h, tx, ty, 2, new Color32(85, 30, 38, 255));
            }
            // Reposabrazos redondeados
            FillEllipse(px, w, h, 80, 80, 10, 16, new Color32(145, 62, 72, 255));
            FillEllipse(px, w, h, 185, 80, 10, 16, new Color32(145, 62, 72, 255));

            // Mesita baja de té de nogal en el centro (x: 225 a 305, y: 36 a 80)
            FillRect(px, w, h, 235, 36, 6, 34, new Color32(55, 36, 24, 255));
            FillRect(px, w, h, 290, 36, 6, 34, new Color32(55, 36, 24, 255));
            FillEllipse(px, w, h, 265, 72, 42, 10, new Color32(78, 52, 35, 255));

            // Tetera y taza de porcelana humeante
            FillEllipse(px, w, h, 250, 84, 10, 8, new Color32(240, 240, 245, 255));
            FillRect(px, w, h, 247, 92, 6, 3, new Color32(200, 165, 70, 255));
            FillEllipse(px, w, h, 275, 80, 6, 4, new Color32(240, 240, 245, 255));

            // Reloj de arena sobre la mesa
            FillRect(px, w, h, 288, 78, 10, 2, new Color32(180, 140, 60, 255));
            FillRect(px, w, h, 288, 92, 10, 2, new Color32(180, 140, 60, 255));
            DrawLine(px, w, h, 290, 80, 296, 90, new Color32(210, 185, 120, 255), 1);
            DrawLine(px, w, h, 296, 80, 290, 90, new Color32(210, 185, 120, 255), 1);

            // Mueblecito auxiliar con planta verde a la derecha (x: 335 a 395, y: 36 a 105)
            FillRect(px, w, h, 340, 36, 52, 65, new Color32(65, 45, 30, 255));
            DrawRectOutline(px, w, h, 340, 36, 52, 65, new Color32(45, 30, 20, 255), 2);
            // Maceta de cerámica
            FillRect(px, w, h, 354, 102, 24, 20, new Color32(190, 110, 75, 255));
            // Helecho verde frondoso
            FillEllipse(px, w, h, 366, 126, 26, 16, new Color32(55, 135, 70, 255));
            FillEllipse(px, w, h, 350, 130, 18, 14, new Color32(75, 155, 85, 255));
            FillEllipse(px, w, h, 382, 130, 18, 14, new Color32(75, 155, 85, 255));

            // Lámpara de pie de latón con pantalla cálida a la derecha (x: 415 a 455, y: 36 a 210)
            FillRect(px, w, h, 428, 36, 14, 6, new Color32(180, 145, 55, 255));
            FillRect(px, w, h, 433, 42, 4, 140, new Color32(180, 145, 55, 255));
            // Pantalla cónica
            for (int ly = 0; ly < 30; ly++)
            {
                int pw = 16 + ly;
                FillRect(px, w, h, 435 - pw / 2, 182 + (29 - ly), pw, 1, new Color32(245, 220, 150, 255));
            }
            AddRadialGlow(px, w, h, 435, 195, 75, new Color32(255, 225, 130, 90));

            // Cuadro de paisaje relajante colgado en la pared (x: 215 a 305, y: 140 a 205)
            FillRect(px, w, h, 215, 140, 90, 65, new Color32(110, 160, 180, 255)); // Cielo
            FillEllipse(px, w, h, 260, 150, 42, 16, new Color32(95, 145, 90, 255)); // Colinas
            FillCircle(px, w, h, 280, 175, 10, new Color32(245, 200, 90, 255)); // Sol suave
            DrawRectOutline(px, w, h, 213, 138, 94, 69, new Color32(165, 125, 50, 255), 3); // Marco dorado
        }

        // =========================================================================
        // UTILIDADES GRÁFICAS DE RASTERIZADO
        // =========================================================================

        private static void DrawBaseRoomBackdrop(Color32[] px, int w, int h, Color32 wallColorA, Color32 wallColorB, Color32 floorColor)
        {
            // Pared de fondo con listones horizontales alternados
            for (int y = 0; y < h; y++)
            {
                bool isPlankA = (y / 18) % 2 == 0;
                Color32 wallCol = isPlankA ? wallColorA : wallColorB;

                for (int x = 0; x < w; x++)
                {
                    if (y < 36)
                    {
                        // Suelo con tablas
                        bool isFloorLine = (y % 12 == 0);
                        px[y * w + x] = isFloorLine ? new Color32((byte)(floorColor.r * 0.7f), (byte)(floorColor.g * 0.7f), (byte)(floorColor.b * 0.7f), 255) : floorColor;
                    }
                    else
                    {
                        bool isWallLine = (y % 18 == 0);
                        px[y * w + x] = isWallLine ? new Color32((byte)(wallCol.r * 0.75f), (byte)(wallCol.g * 0.75f), (byte)(wallCol.b * 0.75f), 255) : wallCol;
                    }
                }
            }

            DrawRoomBorders(px, w, h);
        }

        private static void DrawRoomBorders(Color32[] px, int w, int h)
        {
            // Viga superior del techo (y: 238 a 255)
            FillRect(px, w, h, 0, 238, w, 18, new Color32(45, 32, 22, 255));
            FillRect(px, w, h, 0, 237, w, 2, new Color32(25, 18, 12, 255));

            // Remaches en viga superior
            for (int rx = 15; rx < w; rx += 30)
                FillCircle(px, w, h, rx, 247, 2, new Color32(170, 130, 60, 255));

            // Marco izquierdo y derecho
            FillRect(px, w, h, 0, 0, 12, h, new Color32(40, 28, 20, 255));
            FillRect(px, w, h, w - 12, 0, 12, h, new Color32(40, 28, 20, 255));

            // Rodapié sobre el suelo (y: 34 a 38)
            FillRect(px, w, h, 0, 34, w, 4, new Color32(35, 24, 16, 255));
        }

        private static void DrawCrate(Color32[] px, int w, int h, int x, int y, int width, int height, Color32 color)
        {
            FillRect(px, w, h, x, y, width, height, color);
            Color32 border = new Color32((byte)(color.r * 0.65f), (byte)(color.g * 0.65f), (byte)(color.b * 0.65f), 255);
            DrawRectOutline(px, w, h, x, y, width, height, border, 3);
            // Aspa en X
            DrawLine(px, w, h, x + 3, y + 3, x + width - 4, y + height - 4, border, 3);
            DrawLine(px, w, h, x + 3, y + height - 4, x + width - 4, y + 3, border, 3);
            // Cantoneras de hierro
            Color32 iron = new Color32(65, 60, 55, 255);
            FillRect(px, w, h, x, y, 6, 6, iron);
            FillRect(px, w, h, x + width - 6, y, 6, 6, iron);
            FillRect(px, w, h, x, y + height - 6, 6, 6, iron);
            FillRect(px, w, h, x + width - 6, y + height - 6, 6, 6, iron);
        }

        private static void DrawBarrel(Color32[] px, int w, int h, int x, int y, int width, int height, Color32 color)
        {
            FillEllipse(px, w, h, x + width / 2, y + height / 2, width / 2, height / 2, color);
            // Flejes de hierro
            Color32 iron = new Color32(50, 48, 52, 255);
            FillRect(px, w, h, x + 3, y + height / 5, width - 6, 4, iron);
            FillRect(px, w, h, x + 1, y + height / 2, width - 2, 4, iron);
            FillRect(px, w, h, x + 3, y + (height * 4) / 5, width - 6, 4, iron);
        }

        private static void DrawLantern(Color32[] px, int w, int h, int cx, int cy, int lw, int lh, Color32 glowColor)
        {
            Color32 brass = new Color32(190, 145, 55, 255);
            FillRect(px, w, h, cx - lw / 2, cy - lh / 2, lw, lh, glowColor);
            DrawRectOutline(px, w, h, cx - lw / 2, cy - lh / 2, lw, lh, brass, 2);
            FillRect(px, w, h, cx - (lw + 4) / 2, cy + lh / 2, lw + 4, 4, brass);
            FillRect(px, w, h, cx - (lw + 4) / 2, cy - lh / 2 - 4, lw + 4, 4, brass);
            FillCircle(px, w, h, cx, cy + lh / 2 + 5, 4, brass);
        }

        private static void DrawChain(Color32[] px, int w, int h, int x, int yStart, int yEnd, Color32 color)
        {
            for (int y = yStart; y <= yEnd; y += 5)
            {
                FillRect(px, w, h, x - 1, y, 3, 3, color);
                FillRect(px, w, h, x - 2, y + 2, 5, 2, color);
            }
        }

        private static void DrawDumbbell(Color32[] px, int w, int h, int cx, int cy, int len)
        {
            Color32 bar = new Color32(170, 175, 180, 255);
            Color32 plate = new Color32(40, 40, 45, 255);
            FillRect(px, w, h, cx - len / 2, cy - 2, len, 4, bar);
            FillRect(px, w, h, cx - len / 2, cy - 6, 4, 12, plate);
            FillRect(px, w, h, cx - len / 2 + 5, cy - 8, 4, 16, plate);
            FillRect(px, w, h, cx + len / 2 - 4, cy - 6, 4, 12, plate);
            FillRect(px, w, h, cx + len / 2 - 9, cy - 8, 4, 16, plate);
        }

        private static void FillRect(Color32[] px, int w, int h, int x, int y, int width, int height, Color32 color)
        {
            int minX = Mathf.Clamp(x, 0, w);
            int maxX = Mathf.Clamp(x + width, 0, w);
            int minY = Mathf.Clamp(y, 0, h);
            int maxY = Mathf.Clamp(y + height, 0, h);

            for (int py = minY; py < maxY; py++)
            {
                int row = py * w;
                for (int pxCol = minX; pxCol < maxX; pxCol++)
                {
                    px[row + pxCol] = color;
                }
            }
        }

        private static void DrawRectOutline(Color32[] px, int w, int h, int x, int y, int width, int height, Color32 color, int thickness)
        {
            FillRect(px, w, h, x, y, width, thickness, color);
            FillRect(px, w, h, x, y + height - thickness, width, thickness, color);
            FillRect(px, w, h, x, y, thickness, height, color);
            FillRect(px, w, h, x + width - thickness, y, thickness, height, color);
        }

        private static void FillCircle(Color32[] px, int w, int h, int cx, int cy, int radius, Color32 color)
        {
            int r2 = radius * radius;
            int minX = Mathf.Clamp(cx - radius, 0, w - 1);
            int maxX = Mathf.Clamp(cx + radius, 0, w - 1);
            int minY = Mathf.Clamp(cy - radius, 0, h - 1);
            int maxY = Mathf.Clamp(cy + radius, 0, h - 1);

            for (int py = minY; py <= maxY; py++)
            {
                int dy = py - cy;
                int row = py * w;
                for (int pxCol = minX; pxCol <= maxX; pxCol++)
                {
                    int dx = pxCol - cx;
                    if (dx * dx + dy * dy <= r2)
                        px[row + pxCol] = color;
                }
            }
        }

        private static void DrawCircleOutline(Color32[] px, int w, int h, int cx, int cy, int radius, Color32 color)
        {
            int rInner2 = (radius - 1) * (radius - 1);
            int rOuter2 = radius * radius;
            int minX = Mathf.Clamp(cx - radius, 0, w - 1);
            int maxX = Mathf.Clamp(cx + radius, 0, w - 1);
            int minY = Mathf.Clamp(cy - radius, 0, h - 1);
            int maxY = Mathf.Clamp(cy + radius, 0, h - 1);

            for (int py = minY; py <= maxY; py++)
            {
                int dy = py - cy;
                int row = py * w;
                for (int pxCol = minX; pxCol <= maxX; pxCol++)
                {
                    int dx = pxCol - cx;
                    int d2 = dx * dx + dy * dy;
                    if (d2 <= rOuter2 && d2 >= rInner2)
                        px[row + pxCol] = color;
                }
            }
        }

        private static void FillEllipse(Color32[] px, int w, int h, int cx, int cy, int rx, int ry, Color32 color)
        {
            if (rx <= 0 || ry <= 0) return;
            float rx2 = rx * rx;
            float ry2 = ry * ry;
            int minX = Mathf.Clamp(cx - rx, 0, w - 1);
            int maxX = Mathf.Clamp(cx + rx, 0, w - 1);
            int minY = Mathf.Clamp(cy - ry, 0, h - 1);
            int maxY = Mathf.Clamp(cy + ry, 0, h - 1);

            for (int py = minY; py <= maxY; py++)
            {
                float dy = py - cy;
                int row = py * w;
                for (int pxCol = minX; pxCol <= maxX; pxCol++)
                {
                    float dx = pxCol - cx;
                    if ((dx * dx) / rx2 + (dy * dy) / ry2 <= 1f)
                        px[row + pxCol] = color;
                }
            }
        }

        private static void DrawEllipseOutline(Color32[] px, int w, int h, int cx, int cy, int rx, int ry, Color32 color)
        {
            if (rx <= 1 || ry <= 1) return;
            float rxOuter2 = rx * rx;
            float ryOuter2 = ry * ry;
            float rxInner2 = (rx - 1.5f) * (rx - 1.5f);
            float ryInner2 = (ry - 1.5f) * (ry - 1.5f);

            int minX = Mathf.Clamp(cx - rx, 0, w - 1);
            int maxX = Mathf.Clamp(cx + rx, 0, w - 1);
            int minY = Mathf.Clamp(cy - ry, 0, h - 1);
            int maxY = Mathf.Clamp(cy + ry, 0, h - 1);

            for (int py = minY; py <= maxY; py++)
            {
                float dy = py - cy;
                int row = py * w;
                for (int pxCol = minX; pxCol <= maxX; pxCol++)
                {
                    float dx = pxCol - cx;
                    float outerVal = (dx * dx) / rxOuter2 + (dy * dy) / ryOuter2;
                    float innerVal = (dx * dx) / rxInner2 + (dy * dy) / ryInner2;
                    if (outerVal <= 1f && innerVal >= 0.85f)
                        px[row + pxCol] = color;
                }
            }
        }

        private static void DrawLine(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color32 color, int thickness)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            int curX = x0;
            int curY = y0;
            while (true)
            {
                FillRect(px, w, h, curX - thickness / 2, curY - thickness / 2, thickness, thickness, color);
                if (curX == x1 && curY == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; curX += sx; }
                if (e2 < dx) { err += dx; curY += sy; }
            }
        }

        private static void AddRadialGlow(Color32[] px, int w, int h, int cx, int cy, int radius, Color32 glowColor)
        {
            int minX = Mathf.Clamp(cx - radius, 0, w - 1);
            int maxX = Mathf.Clamp(cx + radius, 0, w - 1);
            int minY = Mathf.Clamp(cy - radius, 0, h - 1);
            int maxY = Mathf.Clamp(cy + radius, 0, h - 1);

            for (int py = minY; py <= maxY; py++)
            {
                int dy = py - cy;
                int row = py * w;
                for (int pxCol = minX; pxCol <= maxX; pxCol++)
                {
                    int dx = pxCol - cx;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist < radius)
                    {
                        float factor = (1f - dist / radius);
                        factor = factor * factor; // Atenuación cuadrática suave
                        int idx = row + pxCol;
                        if (idx >= 0 && idx < px.Length)
                        {
                            Color32 cur = px[idx];
                            byte r = (byte)Mathf.Clamp(cur.r + glowColor.r * factor * (glowColor.a / 255f), 0, 255);
                            byte g = (byte)Mathf.Clamp(cur.g + glowColor.g * factor * (glowColor.a / 255f), 0, 255);
                            byte b = (byte)Mathf.Clamp(cur.b + glowColor.b * factor * (glowColor.a / 255f), 0, 255);
                            px[idx] = new Color32(r, g, b, 255);
                        }
                    }
                }
            }
        }

        private static void FillPixelSafe(Color32[] px, int w, int h, int x, int y, Color32 color)
        {
            if (x >= 0 && x < w && y >= 0 && y < h)
                px[y * w + x] = color;
        }
    }
}
