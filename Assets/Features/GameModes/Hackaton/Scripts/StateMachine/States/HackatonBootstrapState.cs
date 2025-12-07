using System.Linq;
using System.Threading;
using Core;
using Core.Sounds;
using Cysharp.Threading.Tasks;
using UI;
using Zenject;
using State = Package.StateMachine.States.State;

namespace Features.GameModes.Hackaton
{
    public class HackatonBootstrapState : State
    {
        [Inject] private IPanelStorage _panelStorage;
        [Inject] private PanelsConfig _uiFactoryConfig;
        [Inject] private DiContainer _container;
        [Inject] private IDynamicEffectsService _dynamicEffectsService;
        [Inject] private DynamicEffectsConfig _dynamicEffectsConfig;
        [Inject] private HackatonGameConfig _gameConfig;
        [Inject] private ISoundsStorage _soundsStorage;

        public override async UniTask Enter(CancellationToken cts)
        {
            await UniTask.WhenAll(
                LoadUI(cts),
                InitializeEffects(cts),
                LoadSounds(cts));
            
            InitializeSounds();
            
            StateMachine.EnterState<HackatonSequenceSelectionState>().Forget();
        }

        private UniTask LoadSounds(CancellationToken cts) => 
            _gameConfig.SoundAddressableGroup.Config.Load(cts);

        private void InitializeSounds() => 
            _soundsStorage.Add(_gameConfig.SoundAddressableGroup);

        private UniTask LoadUI(CancellationToken cts) =>
            UniTask.WhenAll(Enumerable.Select(_uiFactoryConfig.GamePanelsAssetReferences,
                panelData => _panelStorage.Add(panelData, _container, cts)));

        private UniTask InitializeEffects(CancellationToken cts) =>
            _dynamicEffectsService.Initialize(ContentType.Hackaton, _dynamicEffectsConfig, cts);
    }
}