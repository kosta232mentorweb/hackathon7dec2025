using System;
using CustomPlugins.Package.Extensions;
using TMPro;
using UnityEngine;

namespace Core.UI
{
    public class DateTimeCounterViewTextMonoComponent : MonoBehaviour
    {
        [SerializeField] protected TMP_Text _text;

        private NotifiedProperty<TimeSpan> _counter;

        public void Initialize(DateTimeCounter counter)
        {
            if (_counter != null)
            {
                _counter.OnValueChanged -= OnValueChanged;
            }
            _counter = counter.Time;
            _counter.OnValueChanged += OnValueChanged;
            OnValueChanged(_counter);
        }

        private void OnValueChanged(TimeSpan time)
        {
            if (time.TotalSeconds > 86400)
            {
                _text.text = $"{time.Days:#0}d {time.Hours:#0}h";
            }
            else if (time.TotalSeconds > 3600)
            {
                _text.text = $"{time.Hours:#0}h {time.Minutes:#0}m";
            }
            else if (time.TotalSeconds > 60)
            {
                _text.text = $"{time.Minutes:#0}m {time.Seconds:#0}s";
            }
            else
            {
                _text.text = $"{time.Seconds:#0}s";
            }
        }

        private void OnDestroy()
        {
            if (_counter != null)
            {
                _counter.OnValueChanged -= OnValueChanged;
            }
        }
    }
}