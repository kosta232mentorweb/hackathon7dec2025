using Core;
using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;
using UI;
using Zenject;

namespace Features.GameLoadingScreen
{
    public class GameLoadingPanelPresenter : PanelPresenter<GameLoadingPanel>
    {
        [Inject] private IPanelService _panelService;
        [Inject] private IPanelsProvider _panelsProvider;

        public override UniTask Initialize()
        {
            Panel.Initialize();
            SetProgress(0, "Prepare to load", true);
            //Panel.SupportButton.onClick.AddListener(OnSupportButtonClick);

            if (GameDebugService.DebugEnabled)
            {
              //  _panelsProvider.PanelOpened + OnPanelOpened;
              //  _panelsProvider.PanelClosed + OnPanelClosed;
            }

            return UniTask.CompletedTask;
        }

        public override UniTask OnClosed()
        {
            //Panel.SupportButton.onClick.RemoveListener(OnSupportButtonClick);
            if (GameDebugService.DebugEnabled)
            {
              //  _panelsProvider.PanelOpened - OnPanelOpened;
              //  _panelsProvider.PanelClosed - OnPanelClosed;
            }

            return base.OnClosed();
        }

        public void SetProgress(float percent, string description, bool force = false)
        {
            Panel.FillBar.SetBarSizeFromNormalized(percent / 100, force ? 0 : .25f).Forget();
            if (Panel.DescriptionText)
            {
                Panel.DescriptionText.text = $"{description}";
            }
        }

        private UniTask OnPanelOpened(PanelName panelName)
        {
            if (panelName is PanelName.HackatonDebugPanel)
            {
                Panel.gameObject.SetActive(false);
            }

            return UniTask.CompletedTask;
        }

        private UniTask OnPanelClosed(PanelName panelName)
        {
            if (panelName is PanelName.HackatonDebugPanel)
            {
                Panel.gameObject.SetActive(true);
            }

            return UniTask.CompletedTask;
        }

        private void OnSupportButtonClick()
        {
            if (GameDebugService.DebugEnabled)
            {
                _panelService.OpenPanelWithPresenter<HackatonDebugPanel, HackatonDebugPanelPresenter>(
                    PanelName.HackatonDebugPanel).Forget();
            }
        }
    }
}