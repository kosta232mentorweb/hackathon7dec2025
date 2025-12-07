using System.Threading;
using Core.Services;
using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;
using Package.StateMachine;
using Zenject;

namespace Core
{
    public class LoadHackatonState : GameModeState
    {
        protected override string SceneName => "HackatonScene";
        protected override StateMachine GameModeStateMachine => _gameModesService.HackatonStateMachine;

        [Inject] private IGameModesService _gameModesService;
        [Inject] private ISceneLoader _sceneLoader;

        public override async UniTask Enter(CancellationToken cts)
        {
            await LoadScene();
            
            GameModeStateMachine.SetupNewToken();
            GameModeStateMachine.EnterState<HackatonBootstrapState>();
            
            await WaitForInitializaiton();
            _sceneLoader.UnloadBootstrapScene();
        }

        public override async UniTask Exit(CancellationToken cts)
        {
            await GameModeStateMachine.EnterState<HackatonCleanupState>();
            await UnloadScene();
        }
    }
}