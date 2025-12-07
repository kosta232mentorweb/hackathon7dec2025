using System.Linq;
using System.Threading.Tasks;

using UnityEditor;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public static class StaticLevelSpritesCreator
    {
        public static async Task Build()
        {
            var guids = AssetDatabase.FindAssets("t:RightPositionLevelsConfig");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var load = AssetDatabase.LoadAssetAtPath<HackatonLevelsConfig>(path);

                if (load != null)
                {
                    foreach (var group in load.Levels)
                    {
                        var asset = group.Prefab.EditorGet();
                        Texture2D preview = null;
                        while (preview == null)
                        {
                            preview = AssetPreview.GetAssetPreview(asset);
                            await Task.Yield();
                        }

                        if (preview == null)
                        {
                            Debug.LogError($"No preview for {group.Name}");
                        }
                        else
                        {
                            LevelPreviewService.SaveTexture(preview, group.Name);
                        }
                    }
                }
            }

            AssetDatabase.Refresh();
        }

        [MenuItem("Tools/Editor/GeneratePreviewTextures")]
        public static void GenerateSpritesEditor()
        {
            GenerateSprites(new[] { "WITH_DEBUG" });
        }

        public static Task GenerateSprites(string[] defines)
        {
            DeleteResourcesFolder();
            
            if (defines == null || defines.Contains("WITH_DEBUG") == false)
            {
                return Task.CompletedTask;
            }

            return Build();
        }

        private static void DeleteResourcesFolder()
        {
            string folderPath = "Assets/Resources/Previews";
            if (AssetDatabase.DeleteAsset(folderPath))
            {
                Debug.Log($"Folder '{folderPath}' deleted successfully.");
            }
            else
            {
                Debug.LogError($"Failed to delete folder '{folderPath}'. It might not exist or be in use.");
            }
        }
    }
}