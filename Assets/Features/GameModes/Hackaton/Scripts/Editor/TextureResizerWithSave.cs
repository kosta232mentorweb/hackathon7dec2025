using UnityEngine;
using UnityEditor;
using System.IO;

namespace Editor
{
    public static class TextureResizerWithSave
    {
        [MenuItem("Tools/Editor/TextureResize")]
        public static void Test()
        {
            var textures = Selection.objects;
            foreach (var texture in textures)
            {
                ResizeTextureWithOffsetAndSavePreserveSettings(texture as Texture2D);
            }
        }

        // Enhanced method with texture settings preservation
        public static void ResizeTextureWithOffsetAndSavePreserveSettings(Texture2D originalTexture)
        {
            if (originalTexture == null)
            {
                Debug.LogError("Original texture is not assigned!");
                return;
            }

            // Check if texture is readable and set it if not
            if (!IsTextureReadable(originalTexture))
            {
                Debug.Log("Texture is not readable. Setting to readable...");
                SetTextureReadable(originalTexture, true);
            }

            var additionalSize = 100;
            var newHeight = originalTexture.height + additionalSize;
            var newWidth = originalTexture.width + additionalSize;
            var offsetX = additionalSize / 2;
            var offsetY = additionalSize / 2;

            string assetPath = AssetDatabase.GetAssetPath(originalTexture);
            if (string.IsNullOrEmpty(assetPath))
            {
                Debug.LogError("Cannot get asset path for the texture!");
                return;
            }

            // Get original importer settings
            TextureImporter originalImporter = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (originalImporter == null)
            {
                Debug.LogError("Cannot get texture importer!");
                return;
            }

            // Backup original settings
            var wasReadable = originalImporter.isReadable;
            var filterMode = originalImporter.filterMode;
            var wrapMode = originalImporter.wrapMode;
            var anisoLevel = originalImporter.anisoLevel;
            var maxSize = originalImporter.maxTextureSize;
            var compression = originalImporter.textureCompression;
            var spriteImportMode = originalImporter.spriteImportMode;
            var spritePixelsPerUnit = originalImporter.spritePixelsPerUnit;

            // Create resized texture
            Texture2D resizedTexture =
                CreateResizedTextureWithOffset(originalTexture, newWidth, newHeight, offsetX, offsetY);

            if (resizedTexture != null)
            {
                // Temporarily set to readable for saving
                originalImporter.isReadable = true;
                AssetDatabase.ImportAsset(assetPath);

                // Save the resized texture
                byte[] pngData = resizedTexture.EncodeToPNG();
                File.WriteAllBytes(assetPath, pngData);

                // Destroy temporary texture
                Object.DestroyImmediate(resizedTexture);

                // Reimport with original settings
                AssetDatabase.ImportAsset(assetPath);

                // Restore original settings
                TextureImporter newImporter = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (newImporter != null)
                {
                    newImporter.spriteImportMode = SpriteImportMode.Single;
                    newImporter.isReadable = wasReadable;
                    newImporter.filterMode = filterMode;
                    newImporter.wrapMode = wrapMode;
                    newImporter.anisoLevel = anisoLevel;
                    newImporter.maxTextureSize = Mathf.Max(maxSize, Mathf.Max(newWidth, newHeight));
                    newImporter.textureCompression = compression;
                    newImporter.isReadable = false;

                    // Preserve sprite settings if it was a sprite
                    if (spriteImportMode != SpriteImportMode.None)
                    {
                        newImporter.spriteImportMode = spriteImportMode;
                        newImporter.spritePixelsPerUnit = spritePixelsPerUnit;
                    }

                    AssetDatabase.ImportAsset(assetPath);
                }

                Debug.Log($"Texture resized and saved with preserved settings: {assetPath}");
            }
        }

        // Create resized texture with offset (same as before but enhanced)
        public static Texture2D CreateResizedTextureWithOffset(Texture2D sourceTexture, int width, int height,
            int offsetX = 0,
            int offsetY = 0)
        {
            if (sourceTexture == null)
            {
                Debug.LogError("Source texture is null!");
                return null;
            }

            // Make sure the source texture is readable
            if (!IsTextureReadable(sourceTexture))
            {
                Debug.LogError("Source texture is not readable! Check import settings.");
                return null;
            }

            Texture2D resizedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);

            // Initialize with transparent pixels
            Color[] clearColors = new Color[width * height];
            for (int i = 0; i < clearColors.Length; i++)
            {
                clearColors[i] = Color.clear;
            }

            resizedTexture.SetPixels(clearColors);

            // Copy original pixels with offset
            Color[] sourcePixels = sourceTexture.GetPixels();
            int sourceWidth = sourceTexture.width;
            int sourceHeight = sourceTexture.height;

            for (int y = 0; y < sourceHeight; y++)
            {
                for (int x = 0; x < sourceWidth; x++)
                {
                    int newX = x + offsetX;
                    int newY = y + offsetY;

                    if (newX >= 0 && newX < width && newY >= 0 && newY < height)
                    {
                        resizedTexture.SetPixel(newX, newY, sourcePixels[y * sourceWidth + x]);
                    }
                }
            }

            resizedTexture.Apply();
            return resizedTexture;
        }

        // Check if texture is readable
        private static bool IsTextureReadable(Texture2D texture)
        {
            string path = AssetDatabase.GetAssetPath(texture);
            if (!string.IsNullOrEmpty(path))
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                return importer != null && importer.isReadable;
            }

            return false;
        }

        public static void SetTextureReadable(Texture2D texture, bool readable = true)
        {
            if (texture == null)
            {
                Debug.LogError("Texture is null!");
                return;
            }

            string assetPath = AssetDatabase.GetAssetPath(texture);
            if (string.IsNullOrEmpty(assetPath))
            {
                Debug.LogError("Cannot get asset path for texture!");
                return;
            }

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                if (importer.isReadable != readable)
                {
                    importer.isReadable = readable;
                    AssetDatabase.ImportAsset(assetPath);
                    Debug.Log($"Texture '{texture.name}' readable set to: {readable}");
                }
                else
                {
                    Debug.Log($"Texture '{texture.name}' already has readable set to: {readable}");
                }
            }
        }
    }
}