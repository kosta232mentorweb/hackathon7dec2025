using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonTutorialGameLoopState : HackatonGameLoopState
    {
        [Inject] private IHackatonHintService _hintService;
        [Inject] private IHackatonRuntimeService _runtimeService;

        public override async UniTask Enter(CancellationToken cts)
        {
            await base.Enter(cts);

            await UniTask.Delay(TimeSpan.FromSeconds(.5f), cancellationToken: cts);

            _hintService.ShowTutorialHint();

            foreach (var levelItem in _runtimeService.Level.Items)
            {
                levelItem.EndMoveToCorrectPosition += OnEndMoveToCorrectPosition;
                continue;

                void OnEndMoveToCorrectPosition()
                {
                    levelItem.EndMoveToCorrectPosition -= OnEndMoveToCorrectPosition;
                    _hintService.HideAllHints();
                    _hintService.ShowTutorialHint();
                }
            }
        }
    }
}