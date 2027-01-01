using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace SpaceEscaper
{
    /// <summary>
    /// Vibrates the phone: a tick for a coin, a firmer click for a collectible, a thump that dies away for a crash. The
    /// settings switch it off, the Classic Mode goes without, as 2020 did, and anywhere but on Android it does nothing.
    /// </summary>
    /// <remarks>
    /// Talks to the vibrator of Android itself, because Handheld.Vibrate has no short impulse. The permission it needs
    /// comes with Plugins/Android/Vibration.androidlib.
    /// </remarks>
    [NoAutoStaticsCleanup]
    public static class Vibration
    {
        internal enum Effect
        {
            Coin,
            Collectible,
            Crash,
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private const int k_Android10 = 29;
        private const int k_Android13 = 33;

        // The tick for a coin on phones before Android 10, which bring none of their own: about as long as the click of
        // a key, in milliseconds, and faint, out of 255.
        private const long k_TickDuration = 15;
        private const int k_TickStrength = 90;

        // The click for a collectible on these phones, about twice of both.
        private const long k_ClickDuration = 30;
        private const int k_ClickStrength = 190;

        private const int k_NoRepeat = -1;

        // The crash hits at full strength and dies away in about a quarter of a second. It ends at zero, which stops
        // the motor instead of letting it ring on.
        private static readonly long[] s_thumpDurations = { 80, 60, 60, 60, 10 };
        private static readonly int[] s_thumpStrengths = { 255, 150, 75, 30, 0 };

        // Set last, once everything else is ready.
        private static AndroidJavaObject s_vibrator;
        private static IntPtr s_vibrateMethod;
        private static AndroidJavaObject s_tick;
        private static AndroidJavaObject s_click;
        private static AndroidJavaObject s_thump;

        // Missing before Android 13.
        private static AndroidJavaObject s_attributes;
#endif

        // For tests, which cannot feel it.
        internal static event Action<Effect> Vibrated;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Vibrated = null;
        }

        public static void VibrateForCoin() => Vibrate(Effect.Coin);

        public static void VibrateForCollectible() => Vibrate(Effect.Collectible);

        public static void VibrateForCrash() => Vibrate(Effect.Crash);

        private static void Vibrate(Effect effect)
        {
            if (!SaveSystem.Data.IsVibrationOn || ClassicMode.IsOn)
            {
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            // Preparing the effects failed at startup, so this phone goes without.
            if (s_vibrator == null)
            {
                return;
            }

            AndroidJavaObject vibration = GetVibration(effect);
            if (s_attributes != null)
            {
                s_vibrator.Call(s_vibrateMethod, vibration, s_attributes);
            }
            else
            {
                s_vibrator.Call(s_vibrateMethod, vibration);
            }
#endif
            OnVibrated(effect);
        }

        private static void OnVibrated(Effect effect) => Vibrated?.Invoke(effect);

#if UNITY_ANDROID && !UNITY_EDITOR
        // Everything is made once at startup, so a coin costs no more than the call.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void PrepareEffects()
        {
            using AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION");
            int apiLevel = version.GetStatic<int>("SDK_INT");

            using AndroidJavaClass effects = new AndroidJavaClass("android.os.VibrationEffect");
            bool hasOwnEffects = apiLevel >= k_Android10;
            s_tick = hasOwnEffects
                ? effects.CallStatic<AndroidJavaObject>("createPredefined", effects.GetStatic<int>("EFFECT_TICK"))
                : effects.CallStatic<AndroidJavaObject>("createOneShot", k_TickDuration, k_TickStrength);
            s_click = hasOwnEffects
                ? effects.CallStatic<AndroidJavaObject>("createPredefined",
                    effects.GetStatic<int>("EFFECT_HEAVY_CLICK"))
                : effects.CallStatic<AndroidJavaObject>("createOneShot", k_ClickDuration, k_ClickStrength);
            s_thump = effects.CallStatic<AndroidJavaObject>("createWaveform", s_thumpDurations, s_thumpStrengths,
                k_NoRepeat);

            // Since Android 13 a vibration says what it is for, and the one for media is meant for games as well.
            string signature = "(Landroid/os/VibrationEffect;)V";
            if (apiLevel >= k_Android13)
            {
                using AndroidJavaClass attributes = new AndroidJavaClass("android.os.VibrationAttributes");
                s_attributes = attributes.CallStatic<AndroidJavaObject>("createForUsage",
                    attributes.GetStatic<int>("USAGE_MEDIA"));
                signature = "(Landroid/os/VibrationEffect;Landroid/os/VibrationAttributes;)V";
            }

            AndroidJavaObject vibrator = AndroidApplication.currentContext.Call<AndroidJavaObject>("getSystemService",
                "vibrator");
            s_vibrateMethod = AndroidJNIHelper.GetMethodID(vibrator.GetRawClass(), "vibrate", signature);
            s_vibrator = vibrator;
        }

        private static AndroidJavaObject GetVibration(Effect effect)
        {
            switch (effect)
            {
                case Effect.Coin:
                    return s_tick;

                case Effect.Collectible:
                    return s_click;

                default:
                    return s_thump;
            }
        }
#endif
    }
}
