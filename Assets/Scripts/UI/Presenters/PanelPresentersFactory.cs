using System;
using Features.GameLoadingScreen;
using Features.GameModes.Hackaton;
using Zenject;

namespace UI
{
    public class PanelPresentersFactory : IPanelPresentersFactory
    {
        public IPanelPresenterLogic Create(PanelName panelName, DiContainer container) => 
            (IPanelPresenterLogic)container.Instantiate(ResolveTypeByPanelName(panelName));

        private Type ResolveTypeByPanelName(PanelName panelName)
        {
            switch (panelName)
            {
                case PanelName.HackatonGamePanel:
                    return typeof(HackatonGamePanelPresenter);
                case PanelName.HackatonDebugPanel:
                    return typeof(HackatonDebugPanelPresenter);
                case PanelName.GameLoadingScreen:
                    return typeof(GameLoadingPanelPresenter);
                default:
                    throw new ArgumentOutOfRangeException(nameof(panelName), panelName, null);
            }
        }
    }
}