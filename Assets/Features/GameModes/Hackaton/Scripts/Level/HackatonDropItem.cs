using NaughtyAttributes;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonDropItem : LevelItem
    {
        public Vector3 CurrentPosition => transform.position;
        [field: SerializeField] public Vector3 StartPosition { get; private set; }
        [field: SerializeField] public Vector3 FinalPosition { get; private set; }
        [field: SerializeField] public float RequiredDistance { get; private set; } = 1.5f;
        
        public override bool OnCorrectPosition() => 
            (Vector2)transform.position == (Vector2)FinalPosition;

        public override Vector3 GetCorrectPosition() => 
            FinalPosition;

        [Button]
        private void SaveStartPosition() => 
            StartPosition = transform.position;

        [Button]
        private void SaveFinalPosition() => 
            FinalPosition = transform.position;

        [Button]
        public void PlaceToStartPosition() => 
            transform.position = StartPosition;
        [Button]
        public void PlaceToFinalPosition() => 
            transform.position = FinalPosition;
    }
}