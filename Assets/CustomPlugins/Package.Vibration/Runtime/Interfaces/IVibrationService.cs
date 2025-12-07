namespace Package.Vibration
{
    public interface IVibrationService
    {
        bool Enabled { get; }
        void SetEnabled(bool value);
        void VibrateLight();
        void VibrateMedium();
        void VibrateDouble();
        void Vibrate(VibrateType type);
    }
}