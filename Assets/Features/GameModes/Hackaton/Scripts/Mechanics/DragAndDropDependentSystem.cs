using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class DragAndDropDependentSystem
    {
        [Inject] private HackatonGameConfig _gameConfig;
        [Inject] private DragAndDropMoveToEndAnimation _moveToEndAnimation;

        public async UniTask Process(HackatonDependentDropItem dropItem, CancellationToken token,
            DragResult dragResult)
        {
            bool isDone = Vector2.Distance(dropItem.CurrentPosition, dropItem.FinalPosition) <=
                          dropItem.RequiredDistance;
            
            dragResult.Result.TrySetResult(isDone);
            if (isDone)
            {
                dropItem.InvokeMoveToCorrectPosition();
                dropItem.GetComponent<DragableItem>().Disable();
                dropItem.transform.SetParent(dropItem.Dependence.transform);
                await UniTask.WhenAll(MoveObjectToEnd(),
                    _moveToEndAnimation.PlayAnimation(dropItem.gameObject, token));
                dropItem.InvokeEndMoveToCorrectPosition();
            }

            return;

            async UniTask MoveObjectToEnd()
            {
                await dropItem.transform.DOMove(dropItem.FinalPosition, .25f)
                    .SetId("Dependent object correct")
                    .SetLink(dropItem.gameObject).ToUniTask(cancellationToken: token);
                dropItem.SetFinalZPosition();
            }
        }
    }
}