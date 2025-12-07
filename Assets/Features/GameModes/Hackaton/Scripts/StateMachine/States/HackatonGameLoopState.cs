using System.Linq;
using System.Threading;
using Core;
using Core.Sounds;
using Cysharp.Threading.Tasks;
using Package.Vibration;
using UI;
using UnityEngine;
using Zenject;
using State = Package.StateMachine.States.State;

namespace Features.GameModes.Hackaton
{
    public class HackatonGameLoopState : State
    {
        [Inject] private IHackatonDragSystemObserver _hackatonDragSystemObserver;
        [Inject] private IHackatonRuntimeService _hackatonRuntimeService;
        [Inject] private IHackatonLevelsService _hackatonLevelsService;
        [Inject] private IPanelService _panelService;
        [Inject] private IHackatonGameService _gameService;
        [Inject] private ISoundsService _soundsService;
        [Inject] private IVibrationService _vibrationService;

        private MechanicsResolver _mechanicsResolver;
        private CancellationToken _cts;
        private HackatonGamePanelPresenter _gamePanelPresenter;

        [Inject]
        private void Construct(DiContainer container)
        {
            _mechanicsResolver = container.Instantiate<MechanicsResolver>();
        }

        public override UniTask Enter(CancellationToken cts)
        {
            _cts = cts;
            
            _hackatonDragSystemObserver.Start();
            _hackatonDragSystemObserver.OnEndDrag += OnEndHackatonDrag;

            _gamePanelPresenter =
                _panelService.GetPanelPresenter<HackatonGamePanelPresenter>(PanelName.HackatonGamePanel);
            _gamePanelPresenter.Panel.DebugWinLevel.onClick.AddListener(DebugEndLevel);
            return base.Enter(cts);
        }

        public override UniTask Exit(CancellationToken cts)
        {
            _hackatonDragSystemObserver.OnEndDrag -= OnEndHackatonDrag;
            _hackatonDragSystemObserver.Stop();
            _cts = CancellationToken.None;

            _panelService.GetPanelPresenter<HackatonGamePanelPresenter>(PanelName.HackatonGamePanel).Panel?
                .DebugWinLevel.onClick.RemoveListener(DebugEndLevel);
            return base.Exit(cts);
        }

        private void OnEndHackatonDrag(GameObject gameObject)
        {
            var levelItem = gameObject.GetComponent<LevelItem>();
            ProcessDragResult(levelItem).Forget();
        }

        private async UniTask ProcessDragResult(LevelItem levelItem)
        {
            DragResult dragResult = new DragResult();
            ObserveResult(dragResult).Forget();
            await _mechanicsResolver.Process(levelItem, _cts, dragResult);

            _gamePanelPresenter.UpdatePartsCounterText();

            if (LevelIsCompleted())
            {
                StateMachine.EnterState<HackatonCompleteState>().Forget();
            }
        }

        private async UniTask ObserveResult(DragResult dragResult)
        {
            var result = await dragResult.Result.Task.AttachExternalCancellation(_cts);
            if (result)
            {
                _soundsService.PlayAudio(SoundsGroupName.Hackaton, AudioClipName.HackatonClickPositive);
                _vibrationService.VibrateMedium();
            }

            dragResult.Result = null;
        }

        private bool LevelIsCompleted() =>
            _hackatonRuntimeService.Level.Items.All(x => x.OnCorrectPosition());

        private void DebugEndLevel()
        {
            if (GameDebugService.DebugEnabled)
            {
                StateMachine.EnterState<HackatonCompleteState>().Forget();
            }
        }
    }
}