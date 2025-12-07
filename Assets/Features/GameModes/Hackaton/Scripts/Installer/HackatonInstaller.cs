using Core;
using Core.Services;
using UI;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonInstaller : MonoInstaller
    {
        [SerializeField] private HackatonLevelsConfig _hackatonLevelsConfig;
        [SerializeField] private PanelsConfig _panelsConfig;
        [SerializeField] private HackatonGameConfig _gameConfig;
        [SerializeField] private HackatonHintConfig _hintConfig;
        [SerializeField] private DynamicEffectsConfig _dynamicEffectsConfig;

        [Inject] private IGameModesService _gameModesService;

        public override void InstallBindings()
        {
            BindConfigs();

            Container.Bind<ISceneService<HackatonGameSceneComponentsProvider>>()
                .To<SceneService<HackatonGameSceneComponentsProvider>>().AsSingle()
                .WithArguments(SceneNames.Hackaton);
            Container.Bind<IHackatonFactory>().To<HackatonFactory>().AsSingle();
            Container.Bind<IHackatonRuntimeService>().To<HackatonRuntimeService>().AsSingle();
            Container.BindInterfacesTo<HackatonDragSystemObserver>().AsSingle();
            Container.Bind<IHackatonGameService>().To<HackatonGameService>().AsSingle();
            
            Container.Bind<IHackatonLevelSpawner>().To<HackatonLevelSpawner>().AsSingle();
            Container.BindInterfacesTo<HackatonLevelsService>().AsSingle();
            Container.BindInterfacesTo<HackatonInputListener>().AsSingle();

            BindMechanisms();
            BindAnimations();
            BindHint();

            Container.BindInterfacesAndSelfTo<HackatonStateMachine>().AsSingle();
            _gameModesService.HackatonStateMachine = Container.Resolve<HackatonStateMachine>();
        }

        private void BindAnimations() => 
            Container.Bind<DragAndDropMoveToEndAnimation>().AsSingle();

        private void BindMechanisms()
        {
            Container.Bind<DragAndDropDefaultSystem>().AsSingle();
            Container.Bind<DragAndDropDependentSystem>().AsSingle();
        }

        private void BindHint()
        {
            Container.Bind<HackatonHintConfig>().FromInstance(_hintConfig).AsSingle();
            Container.BindInterfacesTo<HackatonHintService>().AsSingle();
            Container.Bind<IHackatonHintFactory>().To<HackatonHintFactory>().AsSingle();
        }

        private void BindConfigs()
        {
            Container.Bind<HackatonLevelsConfig>().FromInstance(_hackatonLevelsConfig).AsSingle();
            Container.Bind<PanelsConfig>().FromInstance(_panelsConfig).AsSingle();
            Container.Bind<HackatonGameConfig>().FromInstance(_gameConfig).AsSingle();
            Container.Bind<DynamicEffectsConfig>().FromInstance(_dynamicEffectsConfig).AsSingle();
        }
    }
}