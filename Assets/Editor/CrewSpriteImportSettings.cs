using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Importa los sprites de cuerpo completo y partes modulares de la tripulación
    /// como Sprites individuales legibles con filtro bilinear/puntual según carpeta.
    /// </summary>
    public class CrewSpriteImportSettings : AssetPostprocessor
    {
        private const string PersonajesRoot = "Assets/Sprites/Personajes";
        private const string LegacyCrewRoot = "Assets/Resources/Crew";

        [InitializeOnLoadMethod]
        private static void EnsureCrewSpritesAreSprites()
        {
            EditorApplication.delayCall += () =>
            {
                EnsureFolderImportSettings(LegacyCrewRoot, isPersonajes: false);
                EnsureFolderImportSettings(PersonajesRoot, isPersonajes: true);
            };
        }

        public static void EnsureFolderImportSettings(string folder, bool isPersonajes)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                return;

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                    continue;

                if (isPersonajes)
                {
                    if (importer.textureType == TextureImporterType.Sprite &&
                        importer.spriteImportMode == SpriteImportMode.Single &&
                        importer.isReadable &&
                        importer.filterMode == FilterMode.Bilinear &&
                        importer.maxTextureSize == 1024 &&
                        !importer.mipmapEnabled)
                        continue;
                }
                else
                {
                    if (importer.textureType == TextureImporterType.Sprite && importer.isReadable)
                        continue;
                }

                ApplySettings(importer, isPersonajes);
                importer.SaveAndReimport();
            }
        }

        private void OnPreprocessTexture()
        {
            bool isCrew = assetPath.StartsWith(LegacyCrewRoot + "/");
            bool isPersonajes = assetPath.StartsWith(PersonajesRoot + "/");
            if (!isCrew && !isPersonajes)
                return;

            ApplySettings((TextureImporter)assetImporter, isPersonajes);
        }

        private static void ApplySettings(TextureImporter importer, bool isPersonajes = false)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePivot = new Vector2(0.5f, 0f);
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.isReadable = true;
            importer.filterMode = isPersonajes ? FilterMode.Bilinear : FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            if (isPersonajes)
                importer.maxTextureSize = 1024;
        }
    }
}
