using System.IO;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public static class LevelPreviewService
    {
        public static Texture2D GetTextureFor(HackatonLevelsConfig.LevelsGroup levelsGroup)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetPreview.GetAssetPreview(levelsGroup.Prefab.EditorGet());
#else
            return LoadTextureFromResources($"Previews/{levelsGroup.Name}");
#endif
        }


        // Save texture (Editor only)
        public static void SaveTexture(Texture2D texture, string name)
        {
#if UNITY_EDITOR
            byte[] bytes = texture.EncodeToPNG();
            string fullPath = Path.Combine(Application.dataPath, "Resources/Previews", name + ".png");

            // Create directory structure
            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllBytes(fullPath, bytes);
#endif
        }

        // Load texture at runtime (Works in builds)
        public static Texture2D LoadTextureFromResources(string resourcePath)
        {
            // Note: Don't include the file extension in the path
            Texture2D loadedTexture = Resources.Load<Texture2D>(resourcePath);

            if (loadedTexture == null)
            {
                Debug.LogError("Could not load texture from Resources: " + resourcePath);
            }

            return loadedTexture;
        }
    }
}