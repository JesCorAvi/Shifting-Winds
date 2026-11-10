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
                string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Crew", "Assets/Sprites/PJ" });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null)
                        continue;

                    bool isPJ = path.StartsWith("Assets/Sprites/PJ");
                    if (importer.textureType == TextureImporterType.Sprite && importer.isReadable && (isPJ ? importer.filterMode == FilterMode.Bilinear : true))
                        continue;

                    ApplySettings(importer, isPJ);
                    importer.SaveAndReimport();
                }
            };
        }

        private void OnPreprocessTexture()
        {
            bool isCrew = assetPath.StartsWith("Assets/Resources/Crew/");
            bool isPJ = assetPath.StartsWith("Assets/Sprites/PJ/");
            if (!isCrew && !isPJ)
                return;

            ApplySettings((TextureImporter)assetImporter, isPJ);
        }

        private static void ApplySettings(TextureImporter importer, bool isPJ = false)
        {
            importer.textureType = TextureImporterType.Sprite;
            if (importer.spriteImportMode != SpriteImportMode.Multiple)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePivot = new Vector2(0.5f, 0f);
            }
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.isReadable = true;
            importer.filterMode = isPJ ? FilterMode.Bilinear : FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
