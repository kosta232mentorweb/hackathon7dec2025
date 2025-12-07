using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonHintFactory : IHackatonHintFactory
    {
        [Inject] private HackatonHintConfig _hintConfig;
        [Inject] private DiContainer _container;

        public GameObject SpawnHand(Transform root) =>
            _container.InstantiatePrefab(_hintConfig.HintPrefab, root);

        public Material GetHintMaterial() =>
            _hintConfig.HintMaterial;
    }
}