using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;

namespace CustomPlugins.Package.Extensions
{
    public static class StateExtensions 
    {
        public static async UniTask<bool> Delay(this State state, float delay, CancellationToken token) =>
            await UniTask
                .Delay(TimeSpan.FromSeconds(delay), cancellationToken: token)
                .SuppressCancellationThrow();
    }
}