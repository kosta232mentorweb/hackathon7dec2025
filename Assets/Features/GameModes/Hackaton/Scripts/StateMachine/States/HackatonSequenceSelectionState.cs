using System.Threading;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonSequenceSelectionState : State
    {
        [Inject] private IHackatonLevelsService _levelsService;
        [Inject] private HackatonLevelsConfig _config;

        public override async UniTask Enter(CancellationToken cts)
        {
            _levelsService.Initialize(_config);

            StateMachine.EnterState<HackatonLoadLevelState>().Forget();
        }
    }
}