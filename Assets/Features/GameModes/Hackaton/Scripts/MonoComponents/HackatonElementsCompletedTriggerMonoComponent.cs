using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Features.GameModes.Hackaton
{
    public class HackatonElementsCompletedTriggerMonoComponent : MonoBehaviour
    {
        [SerializeField] private List<LevelItem> _levelItems;
        [SerializeField] private UnityEvent _event;

        private int _currentCount;

        private void Start()
        {
            foreach (var levelItem in _levelItems)
            {
                levelItem.EndMoveToCorrectPosition += OnItemCompleted;
            }
        }

        private void OnDestroy()
        {
            foreach (var levelItem in _levelItems)
            {
                levelItem.EndMoveToCorrectPosition -= OnItemCompleted;
            }
        }

        private void OnItemCompleted()
        {
            _currentCount++;
            if (_currentCount == _levelItems.Count)
            {
                _event?.Invoke();
            }
        }
    }
}