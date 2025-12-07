using System.Threading;
using Cysharp.Threading.Tasks;

namespace Package.StateMachine.States
{
    public interface IState : IExitableState
    {
        public UniTask Enter(CancellationToken cts = default);
    }
}