using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;
using Package.StateMachine;

namespace Core.Services
{
    public class GameModesService : IGameModesService
    {
        public Action<string> OnGameSceneInitialized { get; set; }
        
        public HackatonStateMachine HackatonStateMachine { get; set; }

        public static async UniTask WaitForInitializationOf(Func<StateMachine> stateMachine, CancellationToken token)
        {
            await UniTask.WaitWhile(() => stateMachine?.Invoke() == null, cancellationToken: token);
            await UniTask.WaitWhile(() => stateMachine?.Invoke().Initialized == false, cancellationToken: token);
        }
    }
}