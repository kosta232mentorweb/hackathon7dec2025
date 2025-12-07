using JetBrains.Annotations;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonMaskInteractionToggleMonoComponent : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [UsedImplicitly]
        public void SetVisibleInsideMask() =>
            SetMaskInteractionState(SpriteMaskInteraction.VisibleInsideMask);

        [UsedImplicitly]
        public void SetVisibleOutsideMask() =>
            SetMaskInteractionState(SpriteMaskInteraction.VisibleOutsideMask);

        [UsedImplicitly]
        public void SetMaskInteractionNone() =>
            SetMaskInteractionState(SpriteMaskInteraction.None);

        private void SetMaskInteractionState(SpriteMaskInteraction maskInteraction) =>
            _spriteRenderer.maskInteraction = maskInteraction;
    }
}