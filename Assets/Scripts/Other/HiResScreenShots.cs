using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Core.Services;
using Cysharp.Threading.Tasks;
using Features.GameModes.Hackaton;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace Extensions
{
    public class HiResScreenShots : MonoBehaviour
    {
#if UNITY_EDITOR

        private List<Vector2Int> _resolutions = new()
        {
            new Vector2Int(1242, 2208), new Vector2Int(1242, 2688), new Vector2Int(2048, 2732),
        };

        [Button]
        private void Test()
        {
            var service = ProjectContext.Instance.Container.Resolve<IGameModesService>().HackatonStateMachine
                .Resolve<IHackatonRuntimeService>();

            CameraResize.SetCameraSizeFor(service.Level, Camera.main);
        }

        [Button]
        private async void TakeScreenshot()
        {
            var service = ProjectContext.Instance.Container.Resolve<IGameModesService>().HackatonStateMachine
                .Resolve<IHackatonRuntimeService>();
            for (int i = 0; i < _resolutions.Count; i++)
            {
                SetSize(20 + i);
                await UniTask.DelayFrame(1);
                CameraResize.SetCameraSizeFor(service.Level, Camera.main);
                await UniTask.DelayFrame(1);
                var resolution = _resolutions[i];
                SaveScreenshotToFile(ScreenShotName(resolution.x, resolution.y, service.Level.gameObject.name));
            }
        }

        public static string ScreenShotName(int width, int height, string levelName)
        {
            var screenshotsPath = Path.Combine(Application.dataPath, "References", "Screenshots");

            if (!Directory.Exists(screenshotsPath))
            {
                Directory.CreateDirectory(screenshotsPath);
            }

            return
                $"{screenshotsPath}/{levelName}_screen_{width}x{height}_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        }

        private static Texture2D Screenshot()
        {
            int resWidth = Camera.main.pixelWidth;
            int resHeight = Camera.main.pixelHeight;
            Camera camera = Camera.main;
            RenderTexture rt = new RenderTexture(resWidth, resHeight, 32);
            camera.targetTexture = rt;
            Texture2D screenShot = new Texture2D(resWidth, resHeight, TextureFormat.ARGB32, false);
            camera.Render();
            RenderTexture.active = rt;
            screenShot.ReadPixels(new Rect(0, 0, resWidth, resHeight), 0, 0);
            screenShot.Apply();
            camera.targetTexture = null;
            RenderTexture.active = null;
            Destroy(rt);
            return screenShot;
        }

        private static void SaveScreenshotToFile(string fileName)
        {
            Texture2D screenShot = Screenshot();
            byte[] bytes = screenShot.EncodeToPNG();
            File.WriteAllBytes(fileName, bytes);
        }

        public static void SetSize(int index)
        {
            var gvWndType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            var selectedSizeIndexProp = gvWndType.GetProperty("selectedSizeIndex",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var gvWnd = EditorWindow.GetWindow(gvWndType);
            selectedSizeIndexProp.SetValue(gvWnd, index, null);
        }
#endif
    }
}