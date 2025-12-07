using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.GameModes.Hackaton
{
    public class DragAndDropMoveToEndAnimation
    {
        [Inject] private HackatonGameConfig _gameConfig;

        public UniTask PlayAnimation(GameObject target, CancellationToken token)
        {
            return UniTask.WhenAll(Enumerable.Select(
                target.GetComponentsInChildren<SpriteRenderer>(),
                spriteRenderer => PlayAnimation(spriteRenderer, target, token)));
        }

        private async UniTask PlayAnimation(SpriteRenderer spriteRenderer, GameObject target, CancellationToken token)
        {
            var newMaterial = new Material(_gameConfig.BlinkMaterial);
            try
            {
                var cacheMaterial = spriteRenderer.material;
                spriteRenderer.material = newMaterial;
                await spriteRenderer.material
                    .DOFloat(.45f, "_Opacity", .13f)
                    .SetLink(target)
                    .ToUniTask(cancellationToken: token);
                await spriteRenderer.material.DOFloat(0, "_Opacity", .25f)
                    .SetLink(target)
                    .ToUniTask(cancellationToken: token);
                spriteRenderer.material = cacheMaterial;
                Object.Destroy(newMaterial);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Animation exception {e.Message}");
            }
            finally
            {
                Object.Destroy(newMaterial);
            }
        }
    }
}