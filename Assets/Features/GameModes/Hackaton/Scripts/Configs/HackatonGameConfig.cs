using Core.Sounds;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    [CreateAssetMenu(menuName = "Configs/GameModes/Hackaton/GameConfig")]
    public class HackatonGameConfig : ScriptableObject
    {
        [field: SerializeField] public float CorrectPlaceSortingOrder { get; private set; } = -2;
        [field: SerializeField] public float DefaultSortingOrder { get; private set; } = -3;
        [field: SerializeField] public float FreezeTimerTimeInSeconds { get; private set; } = 10;
        [field: SerializeField] public int AdditionalTimeInSeconds { get; private set; } = 30;
        [field: SerializeField] public Material BlinkMaterial { get; private set; }
        [field: SerializeField] public int ShowHandForHintAmount { get; private set; } = 3;
        [field: SerializeField] public GameObject EndLevelEffect { get; private set; }
        
        [field: SerializeField] public SoundAddressableGroup SoundAddressableGroup { get; private set; }
    }
}