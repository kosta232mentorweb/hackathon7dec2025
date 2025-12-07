using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonLevel : MonoBehaviour, IRequiredInitialize
    {
        [field: SerializeReference] public List<LevelItem> Items { get; private set; }

        public void Initialize()
        {
            PlaceObjectsToStartPosition();
        }
        
        [Button]
        public void PlaceObjectsToStartPosition()
        {
            foreach (var levelItem in Items)
            {
                if (levelItem is HackatonDropItem dropItem)
                {
                    dropItem.PlaceToStartPosition();
                    continue;
                }

                if (levelItem is HackatonDependentDropItem dependentDropItem)
                {
                    dependentDropItem.PlaceToStartPosition();
                    continue;
                }
            }
        }

        [Button]
        public void PlaceObjectsToFinalPosition()
        {
            foreach (var levelItem in Items)
            {
                if (levelItem is HackatonDropItem dropItem)
                {
                    dropItem.PlaceToFinalPosition();
                    continue;
                }

                if (levelItem is HackatonDependentDropItem dependentDropItem)
                {
                    dependentDropItem.PlaceToFinalPosition();
                    continue;
                }
            }
        }

        [Button]
        public void Fill()
        {
            Items = GetComponentsInChildren<LevelItem>().ToList();
        }
    }
}