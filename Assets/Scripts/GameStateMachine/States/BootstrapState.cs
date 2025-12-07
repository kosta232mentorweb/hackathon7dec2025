using System.Threading;
using Core.Sounds;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using UI;
using UnityEngine;
using Zenject;

namespace Core
{
    public class BootstrapState : State
    {
        [Inject] private IGameAddressableService _gameAddressableService;
        [Inject] private ICameraService _cameraService;
        [Inject] private IPanelStorage _panelStorage;
        [Inject] private IUIFactory _uiFactory;
        [Inject] private Wallet _wallet;
        [Inject] private IEffectsService _effectsService;
        [Inject] private ISoundsService _soundsService;
        [Inject] private ISoundsStorage _soundsStorage;

        public override async UniTask Enter(CancellationToken cts)
        {
            Debug.Log("Enter Bootstrap State");

            await _gameAddressableService.InitializeAddressables();

            await _soundsStorage.InitializeAndWarmup(cts);
            await _soundsService.Initialize();
            
            await _cameraService.Initialize(cts);
            await _panelStorage.WarmUp(cts);
            await _uiFactory.Initialize(cts);
            await _effectsService.WarmUp(cts);

            await _wallet.Initialize();

            _soundsService.PlayAudio(SoundsGroupName.MainGameplay, AudioClipName.MainGamePlayAmbient, SoundType.Music);
            
            Debug.Log("Done Bootstrap State Initialization");

            StateMachine.EnterState<LoadHackatonState>().Forget();
        }
    }
}