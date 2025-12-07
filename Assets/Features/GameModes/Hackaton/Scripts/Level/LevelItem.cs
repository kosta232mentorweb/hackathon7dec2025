using System;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public abstract class LevelItem : MonoBehaviour
    {
        public event Action StartMoveToCorrectPosition;
        public event Action EndMoveToCorrectPosition;

        public abstract bool OnCorrectPosition();
        public abstract Vector3 GetCorrectPosition();

        public void InvokeMoveToCorrectPosition() =>
            StartMoveToCorrectPosition?.Invoke();

        public void InvokeEndMoveToCorrectPosition() =>
            EndMoveToCorrectPosition?.Invoke();
    }
}