using Infrastructure.SceneProvider;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonGameSceneComponentsProvider : GameSceneComponentsProvider
    {
        [field: SerializeField] public Transform LevelRoot { get; private set; }
        [field: SerializeField] public Transform EffectRoot { get; private set; }
    }
}