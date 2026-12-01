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
                        !importer.isReadable &&
                        importer.textureCompression == TextureImporterCompression.Compressed &&
                        importer.filterMode == FilterMode.Bilinear &&
                        importer.maxTextureSize == 768 &&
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
            importer.filterMode = isPersonajes ? FilterMode.Bilinear : FilterMode.Point;
            if (isPersonajes)
            {
                // Las capas de personaje ya no se leen con GetPixels en CPU: el generador las
                // muestrea por GPU desde un RenderTexture. Mantener la resolución de 1024 px
                // pero comprimir en DXT5 reduce a ~1/4 la memoria residente en WebGL.
                importer.isReadable = false;
                importer.textureCompression = TextureImporterCompression.Compressed;
                // 768 conserva el detalle del busto (recorte ~248 px) para retratos de 256 px
                // sin llegar a los 512, que emborronarían el resultado generado.
                importer.maxTextureSize = 768;
            }
            else
            {
                importer.isReadable = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
        }
    }
}
