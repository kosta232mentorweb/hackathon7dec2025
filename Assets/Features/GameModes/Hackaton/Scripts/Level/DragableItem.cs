using UnityEngine;

namespace Features.GameModes.Hackaton
{
    [RequireComponent(typeof(Collider2D))]
    public class DragableItem : MonoBehaviour
    {
        [SerializeField] private Collider2D _collider2D;

        public void Disable() =>
            _collider2D.enabled = false;

        public void Enable() =>
            _collider2D.enabled = true;

        private void OnValidate() =>
            _collider2D ??= GetComponent<Collider2D>();
    }
}