using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;
using UI;
using UnityEngine;
using Zenject;

namespace Core.Services
{
    public class HackatonInputListener : ITickable
    {
        [Inject] private IPanelService _panelService;

        public void Tick()
        {
            if (Input.GetKeyDown(KeyCode.D) && _panelService.GetPanel(PanelName.HackatonDebugPanel) == false)
            {
                var panel = _panelService.GetPanel(PanelName.HackatonDebugPanel);
                if (panel == null)
                {
                    _panelService
                        .OpenPanelWithPresenter<HackatonDebugPanel, HackatonDebugPanelPresenter>(
                            PanelName.HackatonDebugPanel).Forget();
                }
                else
                {
                    _panelService.HidePanelForce(PanelName.HackatonDebugPanel);
                }
            }

        }
    }
}