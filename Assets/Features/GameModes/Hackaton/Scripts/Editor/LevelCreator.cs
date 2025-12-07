using CustomPlugins.Package.Extensions;
using UnityEditor;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class LevelCreator : EditorWindow
    {
        public Sprite[] _sprites;
        public Sprite[] _backgroundSprites;
        
        private string _textField;

        [MenuItem("Tools/Levels Creator")]
        public static void ShowWindow()
        {
            // Create window instance
            LevelCreator window = GetWindow<LevelCreator>();
            window.titleContent = new GUIContent("Level Creator");
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enter Name");
            _textField = GUILayout.TextField(_textField);
            GUILayout.EndHorizontal();
            ScriptableObject target = this;
            SerializedObject so = new SerializedObject(target);
            
            var stringsProperty = so.FindProperty("_sprites");
            EditorGUILayout.PropertyField(stringsProperty, true);
            
            var backgroundProperty = so.FindProperty("_backgroundSprites");
            EditorGUILayout.PropertyField(backgroundProperty, true);
            
            so.ApplyModifiedProperties();

            if (GUILayout.Button("Generate Level"))
            {
                var root = new GameObject
                {
                    name = _textField
                };

                var rightPositionLevel = root.AddComponent<HackatonLevel>();
                foreach (var backgroundSprite in _backgroundSprites)
                {
                    var dragableChild = new GameObject();
                    dragableChild.transform.SetParent(root.transform);
                    dragableChild.AddComponent<SpriteRenderer>().sprite = backgroundSprite;
                    dragableChild.name = $"Background_{backgroundSprite.name}";
                }
                
                foreach (var sprite in _sprites)
                {
                    var dragableChild = new GameObject();
                    dragableChild.transform.SetParent(root.transform);
                    dragableChild.transform.SetZ(-3);
                    dragableChild.AddComponent<SpriteRenderer>().sprite = sprite;
                    dragableChild.AddComponent<BoxCollider2D>().size = sprite.bounds.size; 
                    dragableChild.AddComponent<DragableItem>();
                    dragableChild.AddComponent<HackatonItemConstructor>();
                    dragableChild.name = $"Element_{sprite.name}";
                }
            }
        }
    }
}