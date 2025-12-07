using System.Threading;
using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;

namespace Core
{
    public interface IDynamicEffectsService
    {
        UniTask Initialize(ContentType contentType, DynamicEffectsConfig config, CancellationToken token);
        void Cleanup(ContentType contentType);
    }
}