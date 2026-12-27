using System;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace SpaceEscaper
{
    /// <summary>
    /// Sets the frame rate the game renders at, once at startup.
    /// </summary>
    public static class FrameRate
    {
        // Android renders at 30 fps unless a target is set, and ignores vSync.
        private const int k_Goal = 60;

        // Android shows a frame for one refresh of the display or for several, and rounds a target down to a rate that
        // works out. On a display with 90 Hz a target of 60 would end up at 45. This one never ends up below 60: a
        // display with 60 or 120 Hz shows 60, one with 90 Hz shows 90 and one with 144 Hz shows 72.
        private const int k_TargetForUnevenRates = 90;

        // A display with 60 Hz may say 59.94.
        private const float k_Tolerance = 0.02f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyTargetFrameRate()
        {
            // First, so the game never stays at 30 fps, even if a phone does not say what its display can do.
            Application.targetFrameRate = k_Goal;
            float[] displayRates = GetDisplayRates();
            Application.targetFrameRate = GetTarget(displayRates);
            float wish = GetWish(displayRates);
            if (wish > 0f)
            {
                AskDisplayFor(wish);
            }
        }

        // What the game aims for on a display that can refresh at these rates. Internal for tests.
        internal static int GetTarget(float[] displayRates)
        {
            return HasUnevenRate(displayRates) ? k_TargetForUnevenRates : k_Goal;
        }

        // The rate to ask the display for so that it shows 60 frames per second evenly, 0 if it does so anyway or
        // cannot. Before Android 14 it has to be one of its own. Internal for tests.
        internal static float GetWish(float[] displayRates)
        {
            float wish = 0f;
            if (!HasUnevenRate(displayRates))
            {
                return wish;
            }

            foreach (float rate in displayRates)
            {
                if (rate > k_Goal * (1f - k_Tolerance) && IsEven(rate) && (wish == 0f || rate < wish))
                {
                    wish = rate;
                }
            }

            return wish;
        }

        private static bool HasUnevenRate(float[] displayRates)
        {
            return Array.Exists(displayRates, rate => rate > k_Goal && !IsEven(rate));
        }

        // Whether each of 60 frames per second can stay for the same number of refreshes.
        private static bool IsEven(float displayRate)
        {
            float refreshes = displayRate / k_Goal;
            return Mathf.Abs(refreshes - Mathf.Round(refreshes)) < k_Tolerance;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static float[] GetDisplayRates()
        {
            using AndroidJavaObject manager =
                AndroidApplication.currentActivity.Call<AndroidJavaObject>("getWindowManager");
            using AndroidJavaObject display = manager.Call<AndroidJavaObject>("getDefaultDisplay");
            return display.Call<float[]>("getSupportedRefreshRates");
        }

        // Only a wish, Android may keep the display at its rate. It holds for as long as the window of the game does.
        private static void AskDisplayFor(float rate)
        {
            AndroidApplication.InvokeOnUIThread(() =>
            {
                using AndroidJavaObject window =
                    AndroidApplication.currentActivity.Call<AndroidJavaObject>("getWindow");
                using AndroidJavaObject attributes = window.Call<AndroidJavaObject>("getAttributes");
                attributes.Set("preferredRefreshRate", rate);
                window.Call("setAttributes", attributes);
            });
        }
#else
        private static float[] GetDisplayRates() => Array.Empty<float>();

        private static void AskDisplayFor(float rate)
        {
        }
#endif
    }
}
