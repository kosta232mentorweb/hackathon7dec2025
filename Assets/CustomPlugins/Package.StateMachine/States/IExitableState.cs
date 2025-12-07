using System.Threading;
using Cysharp.Threading.Tasks;

namespace Package.StateMachine.States
{
    public interface IExitableState
    {
        public UniTask Exit(CancellationToken cts = default);
    }
}