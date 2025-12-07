using System.Collections.Generic;
using UnityEngine;

namespace CustomPlugins.Package.Extensions
{
    public static class TransformExtensions
    {
        public static void Clear(this Transform transform)
        {
            if (Application.isPlaying)
            {
                foreach (Transform child in transform)
                {
                    Object.Destroy(child.gameObject);
                }
            }
            else
            {
                while (transform.childCount > 0)
                {
                    Object.DestroyImmediate(transform.GetChild(0).gameObject);
                }
            }
        }

        public static RectTransform SetSizeDeltaX(this RectTransform rectTransform, float x)
        {
            rectTransform.sizeDelta = new Vector2(x, rectTransform.sizeDelta.y);
            return rectTransform;
        }

        public static Transform SetLossyScale(this Transform transform, float? x = null, float? y = null,
            float? z = null)
        {
            var lossyScale = transform.lossyScale.Change3(x, y, z);

            transform.localScale = Vector3.one;
            transform.localScale = new Vector3(lossyScale.x / transform.lossyScale.x,
                lossyScale.y / transform.lossyScale.y,
                lossyScale.z / transform.lossyScale.z);

            return transform;
        }
        
        public static List<GameObject> GetAllChildren(this GameObject parent)
        {
            List<GameObject> children = new List<GameObject>();
            GetAllChildrenRecursive(parent.transform, children);
            return children;
        }
    
        private static void GetAllChildrenRecursive(Transform parent, List<GameObject> children)
        {
            foreach (Transform child in parent)
            {
                children.Add(child.gameObject);
                GetAllChildrenRecursive(child, children);
            }
        }

        public static void SetZ(this Transform transform, float z)
        {
            var pos = transform.position;
            pos.z = z;
            transform.position = pos;
        }
    }
}