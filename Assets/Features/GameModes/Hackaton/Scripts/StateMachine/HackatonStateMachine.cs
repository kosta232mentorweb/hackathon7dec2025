using Package.StateMachine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonStateMachine : ZenjectStateMachine
    {
        protected HackatonStateMachine(DiContainer container) : base(container)
        {
            Add<HackatonBootstrapState>();
            Add<HackatonLoadLevelState>();
            Add<HackatonSequenceSelectionState>();
            Add<HackatonSetupUIState>();
            Add<HackatonResolveNextLevelState>();
            
            Add<HackatonGameLoopState>();
            Add<HackatonTutorialGameLoopState>();
            Add<HackatonCompleteState>();
            
            Add<HackatonCleanupState>();
        }
    }
}