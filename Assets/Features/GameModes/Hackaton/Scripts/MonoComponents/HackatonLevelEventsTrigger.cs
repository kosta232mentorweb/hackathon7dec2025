using UnityEngine;
using UnityEngine.Events;

namespace Features.GameModes.Hackaton
{
    public class HackatonLevelEventsTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent _onStartMoveToCorrectPosition = new();
        [SerializeField] private LevelItem _levelItem;

        private void OnValidate() => 
            _levelItem ??= GetComponent<LevelItem>();

        private void Start() => 
            _levelItem.StartMoveToCorrectPosition += Process;

        private void OnDestroy() => 
            _levelItem.StartMoveToCorrectPosition -= Process;

        private void Process() => 
            _onStartMoveToCorrectPosition?.Invoke();
    }
}