using System.Threading;
using Cysharp.Threading.Tasks;

namespace Features.GameModes.Hackaton
{
    public interface IHackatonLevelSpawner
    {
        UniTask PrepareLevel(string name, CancellationToken cts);
        void CleanupLevel(string name);
    }
}