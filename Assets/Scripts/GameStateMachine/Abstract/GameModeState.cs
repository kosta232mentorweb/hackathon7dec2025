using Core.Services;
using Cysharp.Threading.Tasks;
using Package.StateMachine;
using Package.StateMachine.States;
using Zenject;

namespace Core
{
    public abstract class GameModeState : State
    {
        [Inject] private IScenesPreloader _scenesPreloader;
        [Inject] private IGameModesService _gameModesService;

        protected abstract string SceneName { get; }
        protected abstract StateMachine GameModeStateMachine { get; }

        protected UniTask LoadScene() =>
            _scenesPreloader.WaitForSceneLoad(SceneName);

        protected async UniTask WaitForInitializaiton()
        {
            await UniTask.WaitWhile(() => GameModeStateMachine.Initialized == false,
                cancellationToken: StateMachine.CancellationToken.Token);
            _gameModesService.OnGameSceneInitialized?.Invoke(SceneName);
        }

        protected UniTask UnloadScene() =>
            _scenesPreloader.UnloadScene(SceneName);
    }
}