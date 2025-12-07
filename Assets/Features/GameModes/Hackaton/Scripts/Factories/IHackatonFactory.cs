using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public interface IHackatonFactory
    {
        HackatonLevel SpawnLevel(GameObject reference, Transform root);
        HackatonCheckmarkAnimationMonoComponent SpawnEndLevelPrefab(Transform root);
    }
}