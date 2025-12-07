using System.Linq;
using Core;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Features.GameModes.Hackaton.Scripts.Editor
{
    public static class HackatonLevelsConfigFill
    {
        [MenuItem("Tools/Editor/Refill Levels Config")]
        public static void RefillLevelsConfig()
        {
            var config = AssetDatabase.FindAssets("t:RightPositionLevelsConfig").First();
            var configPath = AssetDatabase.GUIDToAssetPath(config);
            var configInstance = AssetDatabase.LoadAssetAtPath<HackatonLevelsConfig>(configPath);
            configInstance.Levels.Clear();

            var guids = AssetDatabase.FindAssets("t:Prefab");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var load = AssetDatabase.LoadAssetAtPath<HackatonLevel>(path);

                if (load != null)
                {
                    var name = load.name;
                    name = name.Replace("Level_", string.Empty);
                    name = name.Replace("Levels_", string.Empty);
                    //name = name.Replace("RightPosition_", string.Empty);
                    var levelsGroup = new HackatonLevelsConfig.LevelsGroup
                    {
                        Name = name,
                        Prefab = new AddressableLoadContainerGameObject(),
                    };
                    levelsGroup.Prefab.Set(GetAssetReferenceFromGameObject(load.gameObject));
                    configInstance.Levels.Add(levelsGroup);
                }
            }

            EditorUtility.SetDirty(configInstance);
            AssetDatabase.SaveAssetIfDirty(configInstance);
        }

        public static AssetReference GetAssetReferenceFromGameObject(GameObject gameObject)
        {
            string assetPath = AssetDatabase.GetAssetPath(gameObject);
            var settings = AddressableAssetSettingsDefaultObject.Settings;

            if (settings != null)
            {
                var entry = settings.FindAssetEntry(AssetDatabase.AssetPathToGUID(assetPath), true);
                if (entry != null)
                {
                    return new AssetReference(entry.guid);
                }
                else
                {
                    Debug.LogError($"Cant get addressable entry for {gameObject} with {assetPath}");
                }
            }
            else
            {
                Debug.LogError("Cant get addressable settings");
            }

            Debug.LogError("Cant get AssetReference from game object");
            return null;
        }
    }
}