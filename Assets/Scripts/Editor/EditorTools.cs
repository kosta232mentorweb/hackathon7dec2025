using System.Linq;
using System.Threading;
using Core.Services;
using CustomPlugins.Package.Extensions.Editor.Addressables;
using Features.GameModes.Hackaton;

using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ReflectionExtensions = Editor.ReflectionExtensions;

namespace Core.Editor
{
    public class EditorTools
    {
        [MenuItem("Tools/Editor/SetDirtyAllScriptableObjects")]
        public static void SetDirtyAllScriptableObjects()
        {
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            var counter = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var load = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

                if (load != null)
                {
                    EditorUtility.SetDirty(load);
                    AssetDatabase.SaveAssetIfDirty(load);
                    counter++;
                }
            }

            Debug.Log("SetDirtyAllScriptableObjects " + counter);
        }

        [MenuItem("Assets/SetDirty")]
        public static void SetDirty()
        {
            var obj = Selection.activeObject;
            EditorUtility.SetDirty(obj);
            AssetDatabase.SaveAssetIfDirty(obj);
        }

        [MenuItem("Tools/Editor/ValidateAllScriptableObjects")]
        public static void ValidateAllScriptableObjects()
        {
            Debug.Log($"Start validate scriptable objects");
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            int counter = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var load = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

                if (load != null)
                {
                    try
                    {
                        ReflectionExtensions.CallMethodSafely(load, "Validate", null);
                        counter++;
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Exception inside validate:\n{e.Message}\n{load.name}");
                    }
                }
            }

            Debug.Log($"Done validate {counter} scriptable objects");
        }

        [MenuItem("Tools/Create Prefab From Selection")]
        static void CreatePrefabFromSelection()
        {
            GameObject selected = Selection.activeGameObject;

            if (selected == null)
            {
                Debug.LogError("No GameObject selected!");
                return;
            }

            // Create prefab path
            string path = "Assets/Features/GameModes/RightPosition/Prefabs/Levels/" + selected.name + ".prefab";

            // Ensure the directory exists
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            // Create prefab
            Object prefab = PrefabUtility.SaveAsPrefabAsset(selected, path);

            if (prefab != null)
            {
                Debug.Log("Prefab created: " + path);
                Selection.activeObject = prefab;
                AddToGameConfig(prefab, path);
                Object.DestroyImmediate(selected);
            }
            else
            {
                Debug.LogError("Failed to create prefab!");
            }
        }

        [MenuItem("Tools/Create Prefab From Selection", true)]
        static bool ValidateCreatePrefabFromSelection()
        {
            return Selection.activeGameObject != null;
        }

        static void AddToGameConfig(Object prefab, string path)
        {
            // Define the path to your configuration asset
            string configPath = "Assets/Features/GameModes/RightPosition/Configs/Right Position Levels Config.asset";

            // Load the asset
            var gameConfig = AssetDatabase.LoadAssetAtPath<HackatonLevelsConfig>(configPath);
            if (gameConfig.Levels.FirstOrDefault(x => x.Name == prefab.name) != null)
            {
                Debug.LogError("Prefab with that name is already exist");
            }

            if (gameConfig != null)
            {
                var name = prefab.name.Replace("Level_", string.Empty);
                var group = new HackatonLevelsConfig.LevelsGroup
                {
                    Name = name,
                    Prefab = new AddressableLoadContainerGameObject(),
                };
                var assetReference = new AssetReference(AssetDatabase.AssetPathToGUID(path));
                assetReference.SetEditorAsset(prefab);
                AddressableHelper.CreateAssetEntry(prefab);

                group.Prefab.Set(assetReference);
                gameConfig.Levels.Add(group);

                EditorUtility.SetDirty(gameConfig);
                AssetDatabase.SaveAssetIfDirty(gameConfig);
            }
            else
            {
                Debug.LogError("Failed to load GameConfig at path: " + configPath);
            }
        }
    }
}