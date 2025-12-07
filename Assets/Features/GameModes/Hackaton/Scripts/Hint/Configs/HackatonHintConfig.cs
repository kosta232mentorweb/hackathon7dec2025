using UnityEngine;

namespace Features.GameModes.Hackaton
{
    [CreateAssetMenu(menuName = "Configs/GameModes/Hackaton/Hint Config")]
    public class HackatonHintConfig : ScriptableObject
    {
        [field: SerializeField] public Material HintMaterial { get; private set; }
        [field: SerializeField] public GameObject HintPrefab { get; private set; }
    }
}