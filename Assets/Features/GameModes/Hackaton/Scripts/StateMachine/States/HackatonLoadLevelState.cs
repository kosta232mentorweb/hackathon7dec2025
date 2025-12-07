using System.Threading;
using Core;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonLoadLevelState : State
    {
        [Inject] private IHackatonLevelSpawner _hackatonLevelSpawner;
        [Inject] private ISceneService<HackatonGameSceneComponentsProvider> _sceneService;
        [Inject] private IHackatonLevelsService _hackatonLevelsService;

        public override async UniTask Enter(CancellationToken cts)
        {
            await _hackatonLevelSpawner.PrepareLevel(_hackatonLevelsService.GetActiveLevelName(), cts);
            _sceneService.GameSceneComponentsProvider.EnableScene();

            StateMachine.ConfirmInitialization();
            StateMachine.EnterState<HackatonSetupUIState>().Forget();
        }
    }
}