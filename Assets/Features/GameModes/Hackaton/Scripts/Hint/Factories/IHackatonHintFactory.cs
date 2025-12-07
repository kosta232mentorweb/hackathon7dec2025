using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public interface IHackatonHintFactory
    {
        GameObject SpawnHand(Transform root);
        Material GetHintMaterial();
    }
}