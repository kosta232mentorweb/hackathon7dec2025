using Core.Services;
using Core.Sounds;
using Infrastructure.SaveSystem;
using Package.Vibration;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace Core.Installer
{
    public class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private SoundsConfig _soundsConfig;
        [SerializeField] private EffectsConfig _effectsConfig;
        
        public override void InstallBindings()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
            Input.multiTouchEnabled = false;
            SetupHDR();
            
            Container.Install<AddressableInstaller>();
            
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle().NonLazy();
            
            Container.Bind<IScenesPreloader>().To<ScenesPreloader>().AsSingle();
            Container.Bind<ISceneLoader>().To<SceneLoader>().AsSingle();
            Container.Bind<IGameModesService>().To<GameModesService>().AsSingle();
            
            BindSounds();
            BindVibrations();
            Container.Bind<IPlayerSaveLoadService>().To<PlayerSaveLoadService>().AsSingle();
            
            Container.Bind<IEffectsService>().To<EffectsService>().AsSingle().WithArguments(_effectsConfig);
            Container.Bind<IDynamicEffectsService>().To<DynamicEffectsService>().AsSingle();

            Container.Bind<Wallet>().AsSingle();
        }

        private void BindVibrations() => 
            Container.Bind<IVibrationService>().To<VibrationService>().AsSingle();

        private void BindSounds()
        {
            Container.Bind<SoundsConfig>().FromInstance(_soundsConfig).AsSingle();
            Container.Bind<ISoundsStorage>().To<SoundsStorage>().AsSingle();
            Container.Bind<ISoundsService>().To<SoundsService>().AsSingle();
        }

        private void SetupHDR() =>
            (GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset)!.supportsHDR =
            SystemInfo.supportsComputeShaders;
    }
}