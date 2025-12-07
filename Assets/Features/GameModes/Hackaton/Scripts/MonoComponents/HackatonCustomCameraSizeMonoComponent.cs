using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonCustomCameraSizeMonoComponent : MonoBehaviour
    {
        [field: SerializeField] public float CustomCameraSize { get; private set; }
    }
}