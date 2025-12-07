using System.Threading;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;

namespace Features.GameModes.Hackaton
{
    public class HackatonResolveNextLevelState : State
    {
        public override UniTask Enter(CancellationToken cts)
        {
            StateMachine.EnterState<HackatonLoadLevelState>().Forget();
            return base.Enter(cts);
        }
    }
}