using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Sincroniza la carpeta Assets/Sprites/Personajes con CharacterCustomizationLibrary.asset,
    /// los presets de CrewDefinition y las dimensiones del token en ShipLayout.asset.
    /// </summary>
    public static class PersonajesLibrarySync
    {
        private const string PersonajesRoot = "Assets/Sprites/Personajes";
        private const string LibraryPath = "Assets/Data/CharacterCustomizationLibrary.asset";
        private const string LayoutPath = "Assets/Data/ShipLayout.asset";

        [MenuItem("Shifting Winds/Sincronizar Sprites de Personajes")]
        public static void SyncAll()
        {
            CrewSpriteImportSettings.EnsureFolderImportSettings(PersonajesRoot, isPersonajes: true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            CharacterCustomizationLibrary lib = AssetDatabase.LoadAssetAtPath<CharacterCustomizationLibrary>(LibraryPath);
            if (lib == null)
            {
                lib = CharacterCustomizationLibrary.CreateDefault();
                AssetDatabase.CreateAsset(lib, LibraryPath);
            }

            // 1. Cuerpo base
            Sprite baseSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/pj_sprite_base.png");
            lib.bodyTypes = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("standard", "custom.body.standard", 0)
                {
                    portraitSprite = baseSprite,
                    fullBodySprite = baseSprite,
                    tintWithColor = true
                }
            };

            // 2. Ojos (1..7)
            lib.eyes = new List<CustomizationPartOption>();
            for (int i = 1; i <= 7; i++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/Ojos/ojos_{i:00}_sprite.png");
                lib.eyes.Add(new CustomizationPartOption($"ojos_{i:00}", $"custom.eyes.{i:00}", i - 1)
                {
                    portraitSprite = sp,
                    fullBodySprite = sp,
                    tintWithColor = false
                });
            }

            // 3. Cejas (1..7)
            lib.eyebrows = new List<CustomizationPartOption>();
            for (int i = 1; i <= 7; i++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/Cejas/cejas_{i:00}_sprite.png");
                lib.eyebrows.Add(new CustomizationPartOption($"cejas_{i:00}", $"custom.eyebrows.{i:00}", i - 1)
                {
                    portraitSprite = sp,
                    fullBodySprite = sp,
                    tintWithColor = false
                });
            }

            // 4. Pelos (Calvo + 1..9)
            lib.hairStyles = new List<CustomizationPartOption>
            {
                new CustomizationPartOption("bald", "custom.hair.bald", 0)
                {
                    portraitSprite = null,
                    fullBodySprite = null,
                    tintWithColor = true
                }
            };
            for (int i = 1; i <= 9; i++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/Pelos/pelo_{i:00}_sprite.png");
                lib.hairStyles.Add(new CustomizationPartOption($"pelo_{i:00}", $"custom.hair.{i:00}", i)
                {
                    portraitSprite = sp,
                    fullBodySprite = sp,
                    tintWithColor = true
                });
            }

            // 5. Ropa Arriba (1..4)
            lib.topOutfits = new List<CustomizationPartOption>();
            for (int i = 1; i <= 4; i++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/Ropa Arriba/ropaarriba_{i:00}_sprite.png");
                lib.topOutfits.Add(new CustomizationPartOption($"ropaarriba_{i:00}", $"custom.top.{i:00}", i - 1)
                {
                    portraitSprite = sp,
                    fullBodySprite = sp,
                    tintWithColor = true
                });
            }

            // 6. Ropa Abajo (1..4)
            lib.bottomOutfits = new List<CustomizationPartOption>();
            for (int i = 1; i <= 4; i++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PersonajesRoot}/Ropa Abajo/ropaabajo_{i:00}_sprite.png");
                lib.bottomOutfits.Add(new CustomizationPartOption($"ropaabajo_{i:00}", $"custom.bottom.{i:00}", i - 1)
                {
                    portraitSprite = sp,
                    fullBodySprite = sp,
                    tintWithColor = true
                });
            }

            EditorUtility.SetDirty(lib);

            // 7. Limpiar referencias rotas de Assets/Sprites/PJ en Crew/*.asset y asignar apariencias curadas
            SyncStarterCrewDefinitions(lib);

            // 8. Ajustar proporción de salas (149x77 sobre barco_sprite_v3) y tokens (27x46) en ShipLayout.asset
            ShipLayout layout = AssetDatabase.LoadAssetAtPath<ShipLayout>(LayoutPath);
            if (layout != null)
            {
                layout.roomUiSize = new Vector2(149f, 77f);
                layout.crewTokenUiSize = new Vector2(27f, 46f);
                layout.slotPositions = new List<Vector2>
                {
                    new Vector2( -999.5f,  -787.2f),
                    new Vector2( -450.5f,  -774.2f),
                    new Vector2(  320.5f,  -754.2f),
                    new Vector2(  869.5f,  -738.2f),
                    new Vector2( -996.5f, -1093.1f),
                    new Vector2( -446.5f, -1079.1f),
                    new Vector2(  322.5f, -1061.1f),
                    new Vector2(-1559.5f,  -533.2f)
                };
                layout.crewDeckPositions = new List<Vector2>
                {
                    new Vector2(-556.0f, -582.0f),
                    new Vector2(-276.0f, -582.0f),
                    new Vector2(   3.0f, -582.0f),
                    new Vector2( 283.0f, -582.0f),
                    new Vector2( 562.0f, -582.0f)
                };
                EditorUtility.SetDirty(layout);
            }

            AssetDatabase.SaveAssets();
            CharacterSpriteGenerator.ClearCache();
            Debug.Log("[PersonajesLibrarySync] Librería, tripulantes base y ShipLayout actualizados correctamente.");
        }

        private static void SyncStarterCrewDefinitions(CharacterCustomizationLibrary lib)
        {
            ApplyCrewPreset("Assets/Data/Crew/Elena.asset", new CrewAppearance
            {
                bodyTypeId = "standard",
                skinToneIndex = 1,
                skinColor = new Color(0.88f, 0.74f, 0.62f, 1f),
                eyesIndex = 3, eyesId = "ojos_04",
                eyebrowsIndex = 0, eyebrowsId = "cejas_01",
                hairStyleIndex = 8, hairStyleId = "pelo_08",
                hairColor = new Color(0.28f, 0.18f, 0.12f, 1f),
                topIndex = 1, topId = "ropaarriba_02",
                bottomIndex = 1, bottomId = "ropaabajo_02",
                outfitPrimaryColor = new Color(0.24f, 0.44f, 0.56f, 1f),
                outfitSecondaryColor = new Color(0.26f, 0.28f, 0.34f, 1f)
            });

            ApplyCrewPreset("Assets/Data/Crew/Marco.asset", new CrewAppearance
            {
                bodyTypeId = "standard",
                skinToneIndex = 3,
                skinColor = new Color(0.68f, 0.50f, 0.38f, 1f),
                eyesIndex = 6, eyesId = "ojos_07",
                eyebrowsIndex = 5, eyebrowsId = "cejas_06",
                hairStyleIndex = 3, hairStyleId = "pelo_03",
                hairColor = new Color(0.14f, 0.12f, 0.11f, 1f),
                topIndex = 0, topId = "ropaarriba_01",
                bottomIndex = 0, bottomId = "ropaabajo_01",
                outfitPrimaryColor = new Color(0.64f, 0.26f, 0.22f, 1f),
                outfitSecondaryColor = new Color(0.25f, 0.32f, 0.42f, 1f)
            });

            ApplyCrewPreset("Assets/Data/Crew/Nadia.asset", new CrewAppearance
            {
                bodyTypeId = "standard",
                skinToneIndex = 4,
                skinColor = new Color(0.52f, 0.36f, 0.25f, 1f),
                eyesIndex = 0, eyesId = "ojos_01",
                eyebrowsIndex = 2, eyebrowsId = "cejas_03",
                hairStyleIndex = 5, hairStyleId = "pelo_05",
                hairColor = new Color(0.16f, 0.14f, 0.16f, 1f),
                topIndex = 2, topId = "ropaarriba_03",
                bottomIndex = 2, bottomId = "ropaabajo_03",
                outfitPrimaryColor = new Color(0.36f, 0.50f, 0.34f, 1f),
                outfitSecondaryColor = new Color(0.48f, 0.38f, 0.28f, 1f)
            });

            ApplyCrewPreset("Assets/Data/Crew/Tomas.asset", new CrewAppearance
            {
                bodyTypeId = "standard",
                skinToneIndex = 2,
                skinColor = new Color(0.82f, 0.65f, 0.52f, 1f),
                eyesIndex = 1, eyesId = "ojos_02",
                eyebrowsIndex = 1, eyebrowsId = "cejas_02",
                hairStyleIndex = 7, hairStyleId = "pelo_07",
                hairColor = new Color(0.68f, 0.34f, 0.18f, 1f),
                topIndex = 3, topId = "ropaarriba_04",
                bottomIndex = 3, bottomId = "ropaabajo_04",
                outfitPrimaryColor = new Color(0.76f, 0.52f, 0.24f, 1f),
                outfitSecondaryColor = new Color(0.30f, 0.34f, 0.38f, 1f)
            });

            ApplyCrewPreset("Assets/Data/Crew/Lucia.asset", new CrewAppearance
            {
                bodyTypeId = "standard",
                skinToneIndex = 0,
                skinColor = new Color(0.94f, 0.82f, 0.72f, 1f),
                eyesIndex = 2, eyesId = "ojos_03",
                eyebrowsIndex = 4, eyebrowsId = "cejas_05",
                hairStyleIndex = 9, hairStyleId = "pelo_09",
                hairColor = new Color(0.74f, 0.58f, 0.36f, 1f),
                topIndex = 1, topId = "ropaarriba_02",
                bottomIndex = 2, bottomId = "ropaabajo_03",
                outfitPrimaryColor = new Color(0.58f, 0.36f, 0.54f, 1f),
                outfitSecondaryColor = new Color(0.24f, 0.38f, 0.52f, 1f)
            });
        }

        private static void ApplyCrewPreset(string assetPath, CrewAppearance preset)
        {
            CrewDefinition crew = AssetDatabase.LoadAssetAtPath<CrewDefinition>(assetPath);
            if (crew == null) return;

            crew.characterSprite = null;
            crew.appearance = preset;
            EditorUtility.SetDirty(crew);
        }
    }
}