using Features.GameLoadingScreen;
using UI;
using UnityEngine;
using Zenject;

namespace Core
{
    public class EntryPoint : MonoBehaviour
    {
        [SerializeField] private SceneContext _sceneContext;
        [SerializeField] private GameObject _inGameDebugConsole;
        [SerializeField] private GameLoadingPanel _gameLoadingPanel;

        [Inject] private GameStateMachine _gameStateMachine;
        [Inject] private IPanelService _panelService;
        
        private void Start()
        {
            _sceneContext.Run();
            InitializeGameLoadingPanel();
            _gameStateMachine.EnterState<BootstrapState>();
        }

        private void InitializeGameLoadingPanel()
        {
            var gameLoadingPanelPresenter =
                _panelService.GetPanelPresenter<GameLoadingPanelPresenter>(PanelName.GameLoadingScreen);
            gameLoadingPanelPresenter.Construct(_gameLoadingPanel);
            _panelService.AddOpenedPanel(_gameLoadingPanel);

            gameLoadingPanelPresenter.Initialize();
        }
    }
}