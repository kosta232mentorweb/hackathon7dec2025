using Core;
using Cysharp.Threading.Tasks;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class OpenDebugMonoComponent : MonoBehaviour
    {
        [SerializeField] private Button _button;

        [Inject] private IPanelService _panelService;

        private void Start()
        {
            _button.onClick.AddListener(OpenDebug);
            if (GameDebugService.DebugEnabled == false)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnDestroy() =>
            _button.onClick.RemoveListener(OpenDebug);

        private void OpenDebug()
        {
            _panelService.OpenPanelWithPresenter<HackatonDebugPanel, HackatonDebugPanelPresenter>(
                PanelName.HackatonDebugPanel).Forget();
        }
    }
}