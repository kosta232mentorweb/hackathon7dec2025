using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Core;
using CustomPlugins.Package.Extensions;
using CustomPlugins.Package.Extensions.Animations;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Features.GameModes.Hackaton
{
    public class HackatonHintService : IHackatonHintService, IDisposable
    {
        [Inject] private IHackatonRuntimeService _runtimeService;
        [Inject] private IHackatonHintFactory _hintFactory;
        [Inject] private ISceneService<HackatonGameSceneComponentsProvider> _sceneService;
        [Inject] private HackatonGameConfig _gameConfig;

        private readonly Dictionary<LevelItem, HintData> _dictionary = new();
        private readonly CancellationTokenSource _cts = new();

        private class HintData
        {
            public LevelItem ReferenceItem { get; set; }
            public GameObject HintObject { get; set; }
            public Material HintMaterial { get; set; }
            public Material CachedMaterial { get; set; }
            public CancellationTokenSource HandMovementToken { get; set; }
        }

        public void ShowHint()
        {
            var item = _runtimeService.Level.Items.FirstOrDefault(x =>
                !x.OnCorrectPosition() && !_dictionary.ContainsKey(x));
            if (item == null)
            {
                return;
            }

            var instance = new GameObject();
            var material = new Material(_hintFactory.GetHintMaterial());
            var token = new CancellationTokenSource();
            var cachedMaterial = item.GetComponent<SpriteRenderer>().material;
            var hintData = new HintData
            {
                ReferenceItem = item,
                CachedMaterial = cachedMaterial,
                HintMaterial = material,
                HandMovementToken = token,
                HintObject = instance,
            };

            instance.transform.SetParent(_sceneService.GameSceneComponentsProvider.LevelRoot);
            var instanceRender = instance.AddComponent<SpriteRenderer>();
            var render = item.GetComponent<SpriteRenderer>();
            instanceRender.sprite = render.sprite;
            instanceRender.color = new Color(0, 0, 0, 0.4f);
            instanceRender.transform.position = item.GetCorrectPosition();
            instanceRender.transform.SetZ(-9f); //temp
            item.GetComponentInChildren<SpriteRenderer>().material = material;
            instanceRender.material = material;

            _dictionary.Add(item, hintData);
            Observe(item).Forget();
            SpawnHand(item, hintData.HandMovementToken, _gameConfig.ShowHandForHintAmount).Forget();
            ObserveMaterial(instance, material).Forget();
            ObserveInputFor(hintData.HandMovementToken);
        }
        
        public void ShowTutorialHint()
        {
            var item = _runtimeService.Level.Items.FirstOrDefault(x =>
                !x.OnCorrectPosition() && !_dictionary.ContainsKey(x));
            if (item == null)
            {
                return;
            }

            var token = new CancellationTokenSource();
            var cachedMaterial = item.GetComponent<SpriteRenderer>().material;
            var hintData = new HintData
            {
                ReferenceItem = item,
                CachedMaterial = cachedMaterial,
                HandMovementToken = token,
            };
            
            _dictionary.Add(item, hintData);
            Observe(item).Forget();
            SpawnHand(item, hintData.HandMovementToken, 20).Forget();
            ObserveInputFor(hintData.HandMovementToken);
        }

        private async UniTask ObserveInputFor(CancellationTokenSource hintDataHandMovementToken)
        {
            while (!hintDataHandMovementToken.IsCancellationRequested)
            {
                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    hintDataHandMovementToken.Cancel();
                }

                await UniTask.Yield(_cts.Token);
            }
        }

        public void HideAllHints()
        {
            foreach (var pair in _dictionary.ToList())
            {
                HideHintFor(pair.Key);
            }

            _dictionary.Clear();
        }

        private async UniTask Observe(LevelItem item)
        {
            item.StartMoveToCorrectPosition += HideHint;

            void HideHint()
            {
                item.StartMoveToCorrectPosition -= HideHint;
                HideHintFor(item);
            }

            while (item != null && item.OnCorrectPosition() == false)
            {
                await UniTask.Yield(_cts.Token);
            }

            item.StartMoveToCorrectPosition -= HideHint;
        }

        private void HideHintFor(LevelItem item)
        {
            if (_dictionary.ContainsKey(item))
            {
                var hintData = _dictionary[item];
                if (hintData.HintObject != null)
                {
                    Object.Destroy(hintData.HintObject);
                }

                if (hintData.HintMaterial != null)
                {
                    Object.Destroy(hintData.HintMaterial);
                }
                hintData.ReferenceItem.GetComponent<SpriteRenderer>().material = hintData.CachedMaterial;
                hintData.HandMovementToken?.Cancel();
                _dictionary.Remove(item);
            }
        }

        private async UniTask SpawnHand(LevelItem item, CancellationTokenSource hintDataHandMovementToken, int repeatCount)
        {
            var hand = _hintFactory.SpawnHand(_sceneService.GameSceneComponentsProvider.LevelRoot);
            var handView = hand.GetComponentInChildren<SpriteRenderer>();
            var startPos = item.transform.position;
            startPos.z = hand.transform.localPosition.z;
            hintDataHandMovementToken.Token.Register(() =>
            {
                if (hand != null)
                {
                    Object.Destroy(hand);
                }
            });
            for (int i = 0; i < repeatCount; i++)
            {
                hand.transform.position = startPos;
                await handView.DOFade(1, .1f).SetLink(hand.gameObject)
                    .ToUniTask(cancellationToken: hintDataHandMovementToken.Token);
                await hand.transform.DoPump(token: hintDataHandMovementToken.Token);
                var endPos = item.GetCorrectPosition();
                endPos.z = hand.transform.localPosition.z;
                await hand.transform.DOMove(endPos, 1f)
                    .SetLink(hand.gameObject)
                    .ToUniTask(cancellationToken: hintDataHandMovementToken.Token);
                await handView.DOFade(0, .25f).SetLink(hand.gameObject)
                    .ToUniTask(cancellationToken: hintDataHandMovementToken.Token);
                await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: hintDataHandMovementToken.Token);
            }

            if (hand != null)
            {
                Object.Destroy(hand);
            }
        }

        private UniTask ObserveMaterial(GameObject instance, Material instanceRenderMaterial)
        {
            return instanceRenderMaterial.DOFloat(1, "_OutlineAlpha", 1f).From(0).SetLoops(-1, LoopType.Yoyo)
                .SetLink(instance).ToUniTask(cancellationToken: instance.GetCancellationTokenOnDestroy());
        }

        public void Dispose() =>
            _cts.Cancel();
    }
}