using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI
{
    public class FillBarHorizontal
    {
        private readonly Image _barImage;
        private Vector2 _fillBarSize;

        public FillBarHorizontal(Image barImage)
        {
            _barImage = barImage;
        }

        public void Initialize() =>
            _fillBarSize = _barImage.rectTransform.sizeDelta;

        public UniTask SetBarSizeFromNormalized(float normalizedProgress, float duration = .15f, float delay = 0f, 
            bool isMovementBySpeed = false)
        {
            var sizeX = MathExtensions.GetClampedValueFromZeroToOne(normalizedProgress,
                0, 1,
                0, _fillBarSize.x);
            var newSize = new Vector2(sizeX, _fillBarSize.y);

            if (_barImage == null)
                return UniTask.CompletedTask;
            if (duration == 0)
            {
                _barImage.rectTransform.sizeDelta = newSize;
            }
            else
            {
                return _barImage.rectTransform.DOSizeDelta(newSize, duration).SetSpeedBased(isMovementBySpeed)
                    .SetEase(Ease.Linear)
                    .SetLink(_barImage.gameObject)
                    .SetId($"FillBarHorizontal {_barImage.name}")
                    .SetDelay(delay)
                    .ToUniTask();
            }

            return UniTask.CompletedTask;
        }

        public void SetBarSize(float normalizedProgress, float maxSize, float duration = .15f, float delay = 0f)
        {
            var sizeX = MathExtensions.GetClampedValueFromZeroToOne(normalizedProgress,
                0, 1,
                0, maxSize);
            var newSize = new Vector2(sizeX, _fillBarSize.y);
            if (duration == 0)
            {
                _barImage.rectTransform.sizeDelta = newSize;
            }
            else
            {
                _barImage.rectTransform.DOSizeDelta(newSize, duration)
                    .SetLink(_barImage.gameObject)
                    .SetId($"FillBarHorizontal {_barImage.name}")
                    .SetDelay(delay);
            }
        }

        public void SetBarSize(float size, float duration = .15f, float delay = 0f)
        {
            var newSize = new Vector2(size, _fillBarSize.y);
            if (duration == 0)
            {
                _barImage.rectTransform.sizeDelta = newSize;
            }
            else
            {
                _barImage.rectTransform.DOSizeDelta(newSize, duration)
                    .SetLink(_barImage.gameObject)
                    .SetId($"FillBarHorizontal {_barImage.name}")
                    .SetDelay(delay);
            }
        }

        public void SetBarSizeForce(float size)
        {
            _barImage.rectTransform.sizeDelta = new Vector2(size, _fillBarSize.y);
        }
    }
}