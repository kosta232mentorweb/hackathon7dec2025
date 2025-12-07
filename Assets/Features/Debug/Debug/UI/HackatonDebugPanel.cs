using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Features.GameModes.Hackaton
{
    public class HackatonDebugPanel : PanelBase
    {
        [field: SerializeField] public Button ClearPlayerPrefsButton { get; private set; }
        [field: SerializeField] public Button RestartLevelButton { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }
    }
}