using AYellowpaper.SerializedCollections;
using Core.Services;
using CustomPlugins.Package.Extensions.Other;
using UnityEngine;

namespace Core
{
    [CreateAssetMenu(menuName = "Data/Dynamic VFX collection")]
    public class DynamicEffectsConfig : ScriptableObject
    {
        [field: SerializeField, SerializedDictionary]
        public SerializedDictionary<EffectName, AddressableLoadContainerEffectPlayer> Effects { get; private set; }

        public void Validate()
        {
            Effects.Validate(name);
        }
    }
}