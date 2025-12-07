using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core
{
    public interface ISimpleEffectsService
    {
        UniTask Warmup(CancellationToken cts);
        GameObject GetPileOfAsh(Transform root);
    }
}