using System.Threading;
using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class DragAndDropDefaultSystem
    {
        [Inject] private HackatonGameConfig _gameConfig;
        [Inject] private DragAndDropMoveToEndAnimation _moveToEndAnimation;

        public async UniTask Process(HackatonDropItem dropItem, CancellationToken token,
            DragResult dragResult)
        {
            bool isDone = Vector2.Distance(dropItem.CurrentPosition, dropItem.FinalPosition) <=
                          dropItem.RequiredDistance;

            dragResult.Result.TrySetResult(isDone);
            if (isDone)
            {
                dropItem.InvokeMoveToCorrectPosition();
                dropItem.GetComponent<DragableItem>().Disable();

                await UniTask.WhenAll(MoveObjectToEnd(),
                    _moveToEndAnimation.PlayAnimation(dropItem.gameObject, token));
                dropItem.InvokeEndMoveToCorrectPosition();
            }

            return;

            async UniTask MoveObjectToEnd()
            {
                await dropItem.transform.DOMove(dropItem.FinalPosition, .25f)
                    .SetId("DragObjectLink correct")
                    .SetLink(dropItem.gameObject).ToUniTask(cancellationToken: token);
                SetDisabledSortingOrderPositionFor(dropItem);
            }
        }

        private void SetDisabledSortingOrderPositionFor(HackatonDropItem dropItem)
        {
            if (dropItem.GetComponent<DragAndDropTrueZPositionTagComponent>() != null)
            {
                dropItem.transform.SetZ(dropItem.FinalPosition.z);
                return;
            }

            if (dropItem.FinalPosition.z != _gameConfig.DefaultSortingOrder)
            {
                var difference = dropItem.FinalPosition.z - _gameConfig.DefaultSortingOrder;
                dropItem.transform.SetZ(_gameConfig.CorrectPlaceSortingOrder + difference / 10);
            }
            else
            {
                dropItem.transform.SetZ(_gameConfig.CorrectPlaceSortingOrder);
            }
        }
    }
}