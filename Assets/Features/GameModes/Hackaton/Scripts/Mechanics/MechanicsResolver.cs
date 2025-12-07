using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class MechanicsResolver
    {
        [Inject] private DragAndDropDefaultSystem _dragAndDropDefaultSystem;
        [Inject] private DragAndDropDependentSystem _dragAndDropDependentSystem;

        public UniTask Process(LevelItem levelItem, CancellationToken token, DragResult dragResult)
        {
            switch (levelItem)
            {
                case HackatonDropItem dropItem:
                    return _dragAndDropDefaultSystem.Process(dropItem, token, dragResult);
                case HackatonDependentDropItem dependentDropItem:
                    return _dragAndDropDependentSystem.Process(dependentDropItem, token, dragResult);
                default:
                    Debug.LogError("Error");
                    dragResult.Result.TrySetResult(false);
                    return UniTask.CompletedTask;
            }
        }
    }
}