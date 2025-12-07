// ReSharper disable All

using UnityEngine;
using System.Runtime.InteropServices;

#pragma warning disable CS0414 // Field is assigned but its value is never used

namespace Package.Vibration
{
    public class TapticPlugin
    {
        private static TapticPlugin _instance;
        private TapticType _type;

        internal static TapticPlugin Instance => _instance ??= new TapticPlugin();

        public static void Notification(NotificationFeedbackType feedback)
        {
            TapticNotification((int)feedback);
        }

        public static void Impact(ImpactFeedbackType feedback)
        {
            TapticImpact((int)feedback);
        }

        public static void Selection()
        {
            TapticSelection();
        }

        public static bool IsSupport()
        {
            return TapticIsSupport();
        }

        // external functions

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void TapticNotification(int sound);
        [DllImport("__Internal")]
        private static extern bool TapticIsSupport();
        [DllImport("__Internal")]
        private static extern void TapticSelection();
        [DllImport("__Internal")]
        private static extern void TapticImpact(int style);
#else
        private static void TapticNotification(int sound)
        {
        }

        private static bool TapticIsSupport()
        {
            return false;
        }

        private static void TapticSelection()
        {
        }

        private static void TapticImpact(int style)
        {
        }
#endif

        public TapticPlugin()
        {
#if UNITY_EDITOR
            _type = TapticType.Unknown;
#elif UNITY_IOS
            if (SystemInfo.deviceModel == "iPhone8,1" || SystemInfo.deviceModel == "iPhone8,2")
            {
                _type = TapticType.SixS;
            }
            else
            {
                _type = TapticType.Full;
            }
#elif UNITY_ANDROID
            _type = TapticType.Android;
#endif
        }

        public void LightFeedback()
        {
            if (_type == TapticType.Android)
            {
                TapticAndroid.Vibrate(5);
            }
            else if (_type == TapticType.SixS || _type == TapticType.Full)
            {
                TapticSelection();
            }
            else
            {
            }
        }

        public void MediumFeedback()
        {
            if (_type == TapticType.Android)
            {
                TapticAndroid.Vibrate(30);
            }
            else if (_type == TapticType.SixS)
            {
                TapticNotification(1520);
            }
            else if (_type == TapticType.Full)
            {
                TapticImpact(2);
            }
            else
            {
            }
        }
    }
}