using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonDragBordersZone : MonoBehaviour
    {
        [field:SerializeField] public Collider2D Zone { get; private set; }
    }
}