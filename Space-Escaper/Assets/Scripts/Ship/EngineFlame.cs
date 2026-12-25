using System.Collections;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The fire of one engine and the streak of light the ship leaves behind it. The fire grows out of the nozzle when
    /// the flame is switched on, at the start of a run and after a revive.
    /// </summary>
    public class EngineFlame : MonoBehaviour
    {
        // As long as the engine takes to reach its full power in the launch sound.
        private const float k_GrowDuration = 0.35f;

        // How fast the corners of the streak round off, per second.
        private const float k_StreakSmoothing = 30f;

        [SerializeField] private Transform m_fire;
        [SerializeField] private TrailRenderer m_streak;

        // For tests.
        internal Transform Fire => m_fire;
        internal TrailRenderer Streak => m_streak;

        private void OnEnable()
        {
            // A streak keeps its points while it is switched off, and the world may have moved back since the crash.
            m_streak.Clear();
            StartCoroutine(Grow());
        }

        private void LateUpdate()
        {
            SmoothStreak();
        }

        private IEnumerator Grow()
        {
            for (float time = 0f; time < k_GrowDuration; time += Time.deltaTime)
            {
                m_fire.localScale = Vector3.one * Easing.EaseOut(time / k_GrowDuration);
                yield return null;
            }

            m_fire.localScale = Vector3.one;
        }

        // The ship starts a lane change at full speed, which leaves a sharp corner in the streak. Every point moves
        // towards the middle of its neighbors, so the corner turns into a curve.
        private void SmoothStreak()
        {
            float share = 1f - Mathf.Exp(-k_StreakSmoothing * Time.deltaTime);
            for (int i = 1; i < m_streak.positionCount - 1; i++)
            {
                Vector3 middle = (m_streak.GetPosition(i - 1) + m_streak.GetPosition(i + 1)) / 2f;
                m_streak.SetPosition(i, Vector3.Lerp(m_streak.GetPosition(i), middle, share));
            }
        }
    }
}
