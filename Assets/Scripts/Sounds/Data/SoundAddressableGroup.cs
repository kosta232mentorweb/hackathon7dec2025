using System;
using CustomPlugins.Package.Extensions.Other;

namespace Core.Sounds
{
    [Serializable]
    public struct SoundAddressableGroup
    {
        public SoundsGroupName SoundsGroupName;
        public AddressableLoadContainerScriptableObject Config;

        public void Validate(string name)
        {
            Config.Validate(name);
        }
    }
}