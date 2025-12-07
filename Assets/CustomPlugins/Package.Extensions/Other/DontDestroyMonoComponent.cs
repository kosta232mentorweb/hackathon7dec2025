using UnityEngine;

namespace CustomPlugins.Package.Extensions.Other
{
    public class DontDestroyMonoComponent : MonoBehaviour
    {
        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}