using CustomPlugins.Package.Extensions.Animations;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using NaughtyAttributes;
using Package.Vibration;
using UnityEngine;
using Zenject;

namespace Features.GameModes.Hackaton
{
    public class HackatonCheckmarkAnimationMonoComponent : AnimationMonoComponent
    {
        [SerializeField] private AnimationClip _clip;

        [Inject] private IVibrationService _vibrationService;
        
        [Button]
        public UniTask Play() => 
            PlayAnimation(_clip, this.GetCancellationTokenOnDestroy());

        [UsedImplicitly]
        public void Vibrate() => 
            _vibrationService.VibrateMedium();
    }
}