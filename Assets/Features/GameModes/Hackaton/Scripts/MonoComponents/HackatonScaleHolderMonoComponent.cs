using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace Features.GameModes.Hackaton
{
    public class HackatonScaleHolderMonoComponent : MonoBehaviour, IDragStorage, IRequiredInitialize
    {
        [SerializeField] private Vector3 _finalScale;
        [SerializeField] private Vector3 _startScale;

        private Tween _scaleTween;
        private bool _isLocked = false;

        public void Initialize() =>
            transform.localScale = _startScale;

        public void StartDrag()
        {
            _isLocked = false;
            
            _scaleTween = transform.DOScale(_finalScale, .15f)
                .SetId("HackatonScaleHolderMonoComponent_0")
                .SetLink(gameObject);
        }

        public void EndDrag()
        {
            if (_isLocked)
                return;
            
            _scaleTween = transform.DOScale(_startScale, .15f)
                .SetId("HackatonScaleHolderMonoComponent_1")
                .SetLink(gameObject);
        }

        public void ForceSetFinalScale()
        {
            _isLocked = true;
            _scaleTween?.Kill();
            transform.localScale = _finalScale;
        }

        [Button]
        private void FillFinalScale() =>
            _finalScale = transform.localScale;

        [Button]
        private void FillStartScale() =>
            _startScale = transform.localScale;
    }
}