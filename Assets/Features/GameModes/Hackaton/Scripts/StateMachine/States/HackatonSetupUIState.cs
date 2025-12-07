using System.Threading;
using Cysharp.Threading.Tasks;
using Package.StateMachine.States;
using UI;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonSetupUIState : State
    {
        [Inject] private IPanelService _panelService;
        [Inject] private IHackatonGameService _gameService;

        public override async UniTask Enter(CancellationToken cts)
        {
            if (_panelService.GetPanel(PanelName.HackatonGamePanel) == null)
            {
                await _panelService.OpenPanelWithPresenter
                    <HackatonGamePanel, HackatonGamePanelPresenter>(PanelName.HackatonGamePanel);
            }

            var presenter =
                _panelService.GetPanelPresenter<HackatonGamePanelPresenter>(PanelName.HackatonGamePanel);
            presenter.UpdateFullView();

            if (_panelService.GetPanel(PanelName.GameLoadingScreen) != null)
            {
                _panelService.HidePanelForce(PanelName.GameLoadingScreen);
            }

            if (_gameService.LevelNumber == 1)
            {
                presenter.DisableHintButton();
                StateMachine.EnterState<HackatonTutorialGameLoopState>().Forget();
            }
            else
            {
                presenter.EnableHintButton();
                StateMachine.EnterState<HackatonGameLoopState>().Forget();
            }
        }
    }
}