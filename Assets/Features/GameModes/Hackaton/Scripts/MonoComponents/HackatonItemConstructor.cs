using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonItemConstructor : MonoBehaviour
    {
#if UNITY_EDITOR
        [Button]
        public void ConstructAsSingleDrop()
        {
            gameObject.AddComponent<HackatonDropItem>();
            DestroyComponent();
        }
        
        [Button]
        public void ConstructAsDependentItem()
        {
            gameObject.AddComponent<HackatonDependentDropItem>();
            DestroyComponent();
        }

        private void DestroyComponent()
        {
            EditorUtility.SetDirty(gameObject);
            DestroyImmediate(this);
        }
#endif
    }
}