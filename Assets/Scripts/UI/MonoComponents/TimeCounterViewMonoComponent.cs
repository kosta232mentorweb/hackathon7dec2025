using System;
using CustomPlugins.Package.Extensions;
using TMPro;
using UnityEngine;

namespace UI.MonoComponents
{
    public class TimeCounterViewMonoComponent : MonoBehaviour
    {
        [SerializeField] protected TMP_Text _text;

        private NotifiedProperty<int> _counter;

        public void Initialize(TimeCounter counter)
        {
            gameObject.SetActive(counter != null);
            if (counter == null)
            {
                return;
            }

            if (_counter != null)
            {
                _counter.OnValueChanged -= OnValueChanged;
            }

            _counter = counter.Time;
            _counter.OnValueChanged += OnValueChanged;
            OnValueChanged(_counter);
        }

        private void OnValueChanged(int seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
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
                _text.text = $"{time.Minutes:00}:{time.Seconds:00}";
            }
            else
            {
                _text.text = $"0:{time.Seconds:00}";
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