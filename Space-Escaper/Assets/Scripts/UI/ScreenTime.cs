using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The time the screens change in. It runs in the pause too, and a longer frame, like the two of loading the scene,
    /// moves it on by a thirtieth of a second only. So no hitch skips a change.
    /// </summary>
    public static class ScreenTime
    {
        private const float k_MaxStep = 1f / 30f;

        public static float Step => Mathf.Min(Time.unscaledDeltaTime, k_MaxStep);
    }
}
