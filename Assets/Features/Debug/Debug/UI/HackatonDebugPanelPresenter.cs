using System;
using Core.Services;
using Cysharp.Threading.Tasks;
using UI;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonDebugPanelPresenter : PanelPresenter<HackatonDebugPanel>
    {
        [Inject] private IGameModesService _gameModesService;
        [Inject] private IPanelService _panelService;

        private IHackatonLevelSpawner LevelSpawner =>
            _gameModesService.HackatonStateMachine.Resolve<IHackatonLevelSpawner>();

        private IHackatonLevelsService LevelsService =>
            _gameModesService.HackatonStateMachine.Resolve<IHackatonLevelsService>();

        private HackatonStateMachine StateMachine => _gameModesService.HackatonStateMachine;


        public override UniTask Initialize()
        {
            Panel.ClearPlayerPrefsButton.onClick.AddListener(ClearPlayerPrefs);
            Panel.RestartLevelButton.onClick.AddListener(RestartLevel);
            Panel.CloseButton.onClick.AddListener(ClosePanel);
            return UniTask.CompletedTask;
        }

        public override UniTask OnClosed()
        {
            Panel.ClearPlayerPrefsButton.onClick.RemoveListener(ClearPlayerPrefs);
            Panel.RestartLevelButton.onClick.RemoveListener(RestartLevel);
            Panel.CloseButton.onClick.RemoveListener(ClosePanel);
            return base.OnClosed();
        }

        private void ClosePanel() =>
            _panelService.HidePanelForce(PanelName.HackatonDebugPanel);

        private void RestartLevel()
        {
            LevelSpawner.CleanupLevel(LevelsService.GetActiveLevelName());
            _panelService.HidePanelForce(PanelName.HackatonDebugPanel);
            _panelService.HidePanelForce(PanelName.HackatonGamePanel);
            StateMachine.EnterState<HackatonLoadLevelState>().Forget();
        }

        private async void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();

            if (Application.isEditor)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
                return;
            }

            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
#if UNITY_ANDROID
            RestartAndroid();
#endif
        }

        private static void RestartAndroid()
        {
#if UNITY_ANDROID
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                const int kIntent_FLAG_ACTIVITY_CLEAR_TASK = 0x00008000;
                const int kIntent_FLAG_ACTIVITY_NEW_TASK = 0x10000000;

                var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                var pm = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                var intent = pm.Call<AndroidJavaObject>("getLaunchIntentForPackage", Application.identifier);

                intent.Call<AndroidJavaObject>("setFlags",
                    kIntent_FLAG_ACTIVITY_NEW_TASK | kIntent_FLAG_ACTIVITY_CLEAR_TASK);
                currentActivity.Call("startActivity", intent);
                currentActivity.Call("finish");
                var process = new AndroidJavaClass("android.os.Process");
                int pid = process.CallStatic<int>("myPid");
                process.CallStatic("killProcess", pid);
            }
#endif
        }
    }
}