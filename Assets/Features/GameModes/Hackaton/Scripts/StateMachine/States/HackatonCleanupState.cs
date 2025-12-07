using System.Threading;
using Core;
using Core.Sounds;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using UI;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonCleanupState : State
    {
        [Inject] private IPanelStorage _panelStorage;
        [Inject] private PanelsConfig _uiFactoryConfig;
        [Inject] private DiContainer _container;
        [Inject] private IDynamicEffectsService _dynamicEffectsService;
        [Inject] private DynamicEffectsConfig _dynamicEffectsConfig;
        [Inject] private IPanelService _panelService;
        [Inject] private IHackatonLevelSpawner _hackatonLevelSpawner;
        [Inject] private IHackatonLevelsService _hackatonLevelsService;
        [Inject] private ISoundsStorage _soundsStorage;
        [Inject] private HackatonGameConfig _gameConfig;

        public override UniTask Enter(CancellationToken cts)
        {
            UnLoadUI();
            InitializeEffects();
            _hackatonLevelSpawner.CleanupLevel(_hackatonLevelsService.GetActiveLevelName());
            _soundsStorage.Remove(_gameConfig.SoundAddressableGroup.SoundsGroupName);
            return base.Enter(cts);
        }

        private void UnLoadUI()
        {
            foreach (var data in _uiFactoryConfig.GamePanelsAssetReferences)
            {
                _panelService.HidePanelForce(data.PanelName);
                _panelStorage.Remove(data.PanelName);
            }
        }

        private void InitializeEffects() =>
            _dynamicEffectsService.Cleanup(ContentType.Hackaton);
    }
}