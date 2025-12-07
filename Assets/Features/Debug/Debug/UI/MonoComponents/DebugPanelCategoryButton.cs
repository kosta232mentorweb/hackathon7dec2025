using UnityEngine;
using UnityEngine.UI;

namespace Features.GameDebug
{
    public class DebugPanelCategoryButton : MonoBehaviour
    {
        [field: SerializeField] public Button Button { get; private set; }
        
        [SerializeField] private Image _selection;

        private readonly Color _defaultSelectionColor = new(0,0,0, 0.6509804f);
        private readonly Color _selectSelectionColor = new(0.3176471f, 0.5058824f, 0.145098f, 0.7509804f);

        public void SetActive(bool active) => 
            _selection.color = active ?_selectSelectionColor : _defaultSelectionColor;
    }
}