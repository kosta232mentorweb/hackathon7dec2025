using System;
using System.Threading;
using Core;
using Core.Sounds;
using CustomPlugins.Package.Extensions.UIExtension;
using Cysharp.Threading.Tasks;
using Package.Vibration;
using UI;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonDragSystemObserver : IHackatonDragSystemObserver, IDisposable
    {
        public event Action<GameObject> OnEndDrag;

        [Inject] private ICameraService _cameraService;
        [Inject] private IVibrationService _vibrationService;
        [Inject] private ISoundsService _soundsService;
        [Inject] private IPanelsProvider _panelsProvider;

        private CancellationTokenSource _cts;
        private HackatonDragObjectMechanism _hackatonDragObjectMechanism;

        public void Start()
        {
            _cts = new CancellationTokenSource();
            _hackatonDragObjectMechanism = new HackatonDragObjectMechanism(_cameraService.MainCamera);
            ObserveDrag().Forget();
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async UniTask ObserveDrag()
        {
            GameObject selectedItem = null;

            while (_cts.IsCancellationRequested == false)
            {
                await UniTask.Yield(_cts.Token);

                if (selectedItem == null)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        if (_panelsProvider.IsOpen(PanelName.HackatonDebugPanel))
                        {
                            continue;
                        }

                        selectedItem = RaycastTo2DObject(GetMouseWorldPosition());
                        if (selectedItem != null)
                        {
                            StartDragFor(selectedItem);
                            _hackatonDragObjectMechanism.Setup(selectedItem);

                            _vibrationService.VibrateLight();
                            _soundsService.PlayAudio(SoundsGroupName.Hackaton,
                                AudioClipName.HackatonClickSimple);
                        }
                        else
                        {
                            if (UIExtensions.IsPointerOverUIElement() == false)
                            {
                                _soundsService.PlayAudio(SoundsGroupName.Hackaton,
                                    AudioClipName.HackatonNeutral);
                            }
                        }
                    }
                }

                if (selectedItem != null)
                {
                    if (Input.GetMouseButton(0))
                    {
                        _hackatonDragObjectMechanism.Update();
                    }

                    if (Input.GetMouseButtonUp(0))
                    {
                        _hackatonDragObjectMechanism.Cleanup();
                        if (selectedItem != null)
                        {
                            OnEndDrag?.Invoke(selectedItem);
                            EndDragFor(selectedItem);
                            selectedItem = null;
                        }
                    }
                }
            }
        }


        private Vector3 GetMouseWorldPosition() =>
            _cameraService.MainCamera.ScreenToWorldPoint(Input.mousePosition);

        private GameObject RaycastTo2DObject(Vector3 worldPosition)
        {
            var hit = Physics2D.Raycast(worldPosition, Vector2.zero, 100, -1);

            if (hit.collider != null && hit.collider.GetComponent<DragableItem>() != null)
            {
                return hit.collider.gameObject;
            }

            return null;
        }

        private void StartDragFor(GameObject draggedObject)
        {
            var dragStorages = draggedObject.GetComponents<IDragStorage>();
            foreach (var dragStorage in dragStorages)
            {
                dragStorage.StartDrag();
            }
        }

        private void EndDragFor(GameObject draggedObject)
        {
            var dragStorages = draggedObject.GetComponents<IDragStorage>();
            foreach (var dragStorage in dragStorages)
            {
                dragStorage.EndDrag();
            }
        }

        public void Dispose() =>
            Stop();
    }
}