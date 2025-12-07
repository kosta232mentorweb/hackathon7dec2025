using Infrastructure.SceneProvider;
using Zenject;

namespace Core
{
    public class SceneService<T> : ISceneService<T> where T : GameSceneComponentsProvider
    {
        public T GameSceneComponentsProvider { get; }

        [Inject]
        public SceneService(ISceneLoader sceneLoader, string sceneName)
        {
            GameSceneComponentsProvider = sceneLoader.GetGameSceneComponentsProvider<T>(sceneName);
            GameSceneComponentsProvider.DisableScene();
        }
    }
}