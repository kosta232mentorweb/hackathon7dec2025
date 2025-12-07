using System.Linq;
using System.Threading;
using AYellowpaper.SerializedCollections;
using Core.Services;
using CustomPlugins.Package.Extensions.Other;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Core
{
    [CreateAssetMenu(menuName = "Configs/Core/Effects Config")]
    public class EffectsConfig : ScriptableObject
    {
        [SerializedDictionary("Name", "Effect")]
        public SerializedDictionary<EffectName, AddressableLoadContainerEffectPlayer> Effects = new();

        public UniTask Load(CancellationToken cts) =>
            UniTask.WhenAll(Enumerable.Select(Effects.Values, effect => effect.Load(cts)).ToList());

        public void CleanUp()
        {
            foreach (var effect in Effects.Values)
                effect.CleanUp();
        }

        public void Validate()
        {
            Effects.Validate(name);
        }
    }

    public enum EffectName
    {
        SuccessPlace = 0,
        Confetti = 4,
        ConfettiOnce = 5,
    }
}