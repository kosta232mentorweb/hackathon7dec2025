using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonFactory : IHackatonFactory
    {
        [Inject] private DiContainer _container;
        [Inject] private HackatonGameConfig _gameConfig;

        public HackatonLevel SpawnLevel(GameObject reference, Transform root) =>
            _container.InstantiatePrefab(reference, root).GetComponent<HackatonLevel>();

        public HackatonCheckmarkAnimationMonoComponent SpawnEndLevelPrefab(Transform root) =>
            _container.InstantiatePrefab(_gameConfig.EndLevelEffect, root)
                .GetComponent<HackatonCheckmarkAnimationMonoComponent>();
    }
}