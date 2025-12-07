using System;
using Features.GameModes.Hackaton;

namespace Core.Services
{
    public interface IGameModesService
    {
        Action<string> OnGameSceneInitialized { get; set; }
        
        HackatonStateMachine HackatonStateMachine { get; set; }
    }
}