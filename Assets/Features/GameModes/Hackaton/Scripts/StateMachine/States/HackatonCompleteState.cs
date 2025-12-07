using System.Threading;
using Core;
using Core.Sounds;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using Package.Vibration;
using UI;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonCompleteState : State
    {
        [Inject] private IHackatonLevelsService _hackatonLevelsService;
        [Inject] private IHackatonLevelSpawner _hackatonLevelSpawner;
        [Inject] private IPanelService _panelService;
        [Inject] private IEffectsService _effectsService;
        [Inject] private IHackatonGameService _gameService;
        [Inject] private IHackatonFactory _hackatonFactory;
        [Inject] private ISceneService<HackatonGameSceneComponentsProvider> _sceneService;
        [Inject] private ICameraService _cameraService;
        [Inject] private ISoundsService _soundsService;
        [Inject] private IVibrationService _vibrationService;

        private UniTaskCompletionSource _utc;

        public override async UniTask Enter(CancellationToken cts)
        {
            var activeLevelName = _hackatonLevelsService.GetActiveLevelName();

            _gameService.IncrementLevelNumber();
            _hackatonLevelsService.SetNextLevel();

            await PlayEndLevelAnimation(cts);
            _hackatonLevelSpawner.CleanupLevel(activeLevelName);

            StateMachine.EnterState<HackatonResolveNextLevelState>().Forget();
        }

        private async UniTask PlayEndLevelAnimation(CancellationToken cts)
        {
            var panel = _panelService.GetPanelPresenter<HackatonGamePanelPresenter>
                (PanelName.HackatonGamePanel);
            _effectsService.PlayConfettiOnBordersOfScreen(cts, true).Forget();
            _utc = new UniTaskCompletionSource();
            PlayEffect(_utc).Forget();
            _soundsService.PlayAudio(SoundsGroupName.Hackaton, AudioClipName.HackatonWinScreen);
            await panel.PlayCompleteLevelScenario();
            _vibrationService.VibrateMedium();
            _soundsService.PlayAudio(SoundsGroupName.Hackaton, AudioClipName.HackatonClickPositive);
            _utc.TrySetResult();
        }

        public override UniTask Exit(CancellationToken cts)
        {
            _utc?.TrySetResult();
            _utc = null;
            return base.Exit(cts);
        }

        private async UniTask PlayEffect(UniTaskCompletionSource utc)
        {
            var component =
                _hackatonFactory.SpawnEndLevelPrefab(_sceneService.GameSceneComponentsProvider.EffectRoot);
            var pos = _cameraService.MainCamera.ViewportToWorldPoint(new Vector3(0.8f, 0.7f, -30f));
            pos.z = 0;
            component.transform.position = pos;
            component.Play().Forget();

            var scale = _cameraService.MainCamera.orthographicSize;
            var defaultSize = 13;
            var finalScale = scale / defaultSize;
            component.transform.localScale = Vector3.one * finalScale;

            await utc.Task;
            Object.Destroy(component.gameObject);
        }
    }
}