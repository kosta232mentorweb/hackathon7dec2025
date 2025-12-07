using System;
using CustomPlugins.Package.Extensions;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Scripting;

namespace Package.Vibration
{
    [Preserve]
    public class VibrationService : IVibrationService
    {
        public bool Enabled { get; private set; } = true;
        private bool Busy { get; set; }
        
        private const string VibrationKey = "Vibration";

        private readonly TapticPlugin _plugin;
        
        private VibrationService()
        {
            _plugin = new TapticPlugin();
            if(Data.Exist(VibrationKey))
            {
                Enabled = Data.Get<bool>(VibrationKey);
            }
            else
            {
                SetEnabled(true);
            }
        }

        public void SetEnabled(bool value)
        {
            Enabled = value;
            Data.Save(value, VibrationKey);
        }

        public void VibrateLight()
        {
            if (!Enabled || Busy)
            {
                return;
            }

            DoBusy();

            _plugin.LightFeedback();
        }

        public void VibrateMedium()
        {
            if (!Enabled || Busy)
            {
                return;
            }

            DoBusy();

            _plugin.MediumFeedback();
        }

        public async void VibrateDouble()
        {
            if (!Enabled || Busy)
            {
                return;
            }

            DoBusy();

            _plugin.LightFeedback();

            await UniTask.Delay(50);

            _plugin.MediumFeedback();
        }
        
        public void Vibrate(VibrateType type)
        {
            switch (type)
            {
                case VibrateType.None:
                    break;
                case VibrateType.Light:
                    VibrateLight();
                    break;
                case VibrateType.Medium:
                    VibrateMedium();
                    break;
                case VibrateType.Hard:
                    Debug.LogError("Not implemented hard vibration");
                    break;
                case VibrateType.Double:
                    VibrateDouble();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        private async void DoBusy()
        {
            Busy = true;
            await UniTask.NextFrame();
            Busy = false;
        }
    }
}