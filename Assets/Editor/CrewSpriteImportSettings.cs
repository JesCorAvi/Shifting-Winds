using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Importa los sprites de cuerpo completo de la tripulación como Sprite,
    /// con filtro puntual y sin compresión, para poder sustituirlos por arte
    /// dibujado a mano sin tocar código.
    /// </summary>
    public class CrewSpriteImportSettings : AssetPostprocessor
    {
        [InitializeOnLoadMethod]
        private static void EnsureCrewSpritesAreSprites()
        {
            EditorApplication.delayCall += () =>
            {
                string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Crew" });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null || importer.textureType == TextureImporterType.Sprite)
                        continue;

                    ApplySettings(importer);
                    importer.SaveAndReimport();
                }
            };
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Crew/"))
                return;

            ApplySettings((TextureImporter)assetImporter);
        }

        private static void ApplySettings(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
