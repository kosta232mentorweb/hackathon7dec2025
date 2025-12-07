using NaughtyAttributes;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonDependentDropItem : LevelItem
    {
        public Vector3 CurrentPosition => transform.position;
        public Vector3 FinalPosition => Dependence.transform.position - Offset;

        [field: SerializeField] public GameObject Dependence { get; private set; }
        [field: SerializeField] public Vector3 StartPosition { get; private set; }
        [field: SerializeField] public Vector3 Offset { get; private set; }
        [field: SerializeField] public float RequiredDistance { get; private set; }

        [SerializeField] private float _finalZPosition;

        public override bool OnCorrectPosition() =>
            (Vector2)transform.position == (Vector2)FinalPosition;

        public override Vector3 GetCorrectPosition() => 
            FinalPosition;

        public void SetFinalZPosition()
        {
            var pos = transform.localPosition;
            pos.z = _finalZPosition;
            transform.localPosition = pos;
        }

        [Button]
        private void SaveStartPosition() =>
            StartPosition = transform.position;

        [Button]
        private void SaveOffset() =>
            Offset = Dependence.transform.position - transform.position;

        [Button]
        public void PlaceToStartPosition() =>
            transform.position = StartPosition;

        [Button]
        public void PlaceToFinalPosition() =>
            transform.position = FinalPosition;
    }
}