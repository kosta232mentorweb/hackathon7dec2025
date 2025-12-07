using UnityEngine;

namespace Package.Vibration
{
    public class TapticAndroid
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        public static AndroidJavaClass UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        public static AndroidJavaObject CurrentActivity = UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        public static AndroidJavaObject _vibrator = CurrentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
#else
        public static AndroidJavaClass UnityPlayer;
        public static AndroidJavaObject CurrentActivity;
        private static AndroidJavaObject _vibrator;
#endif

        public static void Vibrate()
        {
            if (IsAndroid())
            {
                _vibrator.Call("vibrate");
            }
            else
            {
                Handheld.Vibrate();
            }
        }

        public static void Vibrate(long milliseconds)
        {
            if (IsAndroid())
            {
                _vibrator.Call("vibrate", milliseconds);
            }
            else
            {
                Handheld.Vibrate();
            }
        }

        public static void Vibrate(long[] pattern, int repeat)
        {
            if (IsAndroid())
            {
                _vibrator.Call("vibrate", pattern, repeat);
            }
            else

            {
                Handheld.Vibrate();
            }
        }

        public static bool HasVibrator()
        {
            return IsAndroid();
        }

        public static void Cancel()
        {
            if (IsAndroid())
            {
                _vibrator.Call("cancel");
            }
        }

        private static bool IsAndroid()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }
    }
}