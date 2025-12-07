using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace CustomPlugins.Package.Extensions
{
    public class TimeCounter
    {
        public event Action OnTimerCompleted;
        public NotifiedProperty<int> Time { get; }

        private CancellationTokenSource _cts;
        private bool _inPause;

        public TimeCounter(int seconds) => 
            Time = new NotifiedProperty<int> { Value = seconds };

        public void StartTimer()
        {
            _cts = new CancellationTokenSource();
            Timer().Forget();
        }

        public void StopTimer() => 
            _cts?.Cancel();

        private async UniTaskVoid Timer()
        {
            do
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: _cts.Token);
                while (_inPause)
                {
                    await UniTask.Yield();
                }
                Time.Value--;
            } while (Time > 0);

            OnTimerCompleted?.Invoke();
        }

        public void Cancel() =>
            _cts?.Cancel();

        public void Set(int time) => 
            Time.Value = time;

        public async UniTask Pause(float freezeTime)
        {
            _inPause = true;
            await UniTask.Delay(TimeSpan.FromSeconds(freezeTime));
            _inPause = false;
        }
    }
}