using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using CustomPlugins.Package.Extensions;
using CustomPlugins.Package.Extensions.Other;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    [CreateAssetMenu(menuName = "Configs/GameModes/Hackaton/LevelsConfig")]
    public class HackatonLevelsConfig : ScriptableObject
    {
        [Serializable]
        public class LevelsGroup
        {
            public string Name;
            public AddressableLoadContainerGameObject Prefab;
        }

        [field: SerializeField] public List<LevelsGroup> Levels { get; private set; }

        public LevelsGroup Get(string name) => 
            Levels.FirstOrDefault(x => x.Name == name) ?? Levels.GetRandom();

        public void Validate()
        {
            foreach (var levelsGroup in Levels)
            {
                levelsGroup.Prefab.Validate(name);
            }
        }
    }
}