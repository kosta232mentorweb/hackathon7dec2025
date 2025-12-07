using System.Threading;
using Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonLevelSpawner : IHackatonLevelSpawner
    {
        [Inject] private HackatonLevelsConfig _hackatonLevelsConfig;
        [Inject] private IHackatonFactory _hackatonFactory;
        [Inject] private IHackatonRuntimeService _runtimeService;
        [Inject] private ISceneService<HackatonGameSceneComponentsProvider> _sceneService;
        [Inject] private ICameraService _cameraService;
        [Inject] private IHackatonHintService _hintService;

        public async UniTask PrepareLevel(string name, CancellationToken cts)
        {
            Debug.Log($"Prepare Level {name}");
            await _hackatonLevelsConfig.Get(name).Prefab.Load(cts);
            var prefab = _hackatonLevelsConfig.Get(name).Prefab;
            var root = _sceneService.GameSceneComponentsProvider.LevelRoot;
            _runtimeService.Level = _hackatonFactory.SpawnLevel(prefab.Get(), root);
            InitializeLevelViews();
            CameraResize.SetCameraSizeFor(_runtimeService.Level, _cameraService.MainCamera);
        }

        public void CleanupLevel(string name)
        {
            if (_runtimeService.Level.gameObject != null)
            {
                _hintService.HideAllHints();
                Object.Destroy(_runtimeService.Level.gameObject);
                _hackatonLevelsConfig.Get(name).Prefab.CleanUp();
            }
        }

        private void InitializeLevelViews()
        {
            var initializable = _runtimeService.Level.GetComponentsInChildren<IRequiredInitialize>();
            foreach (var requiredInitialize in initializable)
            {
                requiredInitialize.Initialize();
            }
        }
    }
}