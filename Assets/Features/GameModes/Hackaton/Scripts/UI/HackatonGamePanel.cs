using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Features.GameModes.Hackaton
{
    public class HackatonGamePanel : PanelBase
    {
        [field: SerializeField] public Button HintButton { get; private set; }
        [field: SerializeField] public Image FillBarImage { get; private set; }
        [field: SerializeField] public TMP_Text LevelNumberText { get; private set; }
        [field: SerializeField] public TMP_Text PartsCounterText { get; private set; }
        [field: SerializeField] public Button DebugWinLevel { get; private set; }
        [field: SerializeField] public Button CompleteLevelButton { get; private set; }
    }
}