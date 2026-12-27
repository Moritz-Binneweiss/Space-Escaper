using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Decides how much of the screen's resolution the world is drawn in, from how long the frames take. A phone that
    /// is too slow for 60 frames per second gets fewer pixels, but only if that makes it faster. It gets them back once
    /// it has kept up for a while.
    /// </summary>
    public class ResolutionControl
    {
        private const float k_GoalDuration = 1f / 60f;

        // The average of half a second counts. Above the first limit, 57 frames per second, the phone is too slow if
        // the next half second is no better, above the second, 45, right away.
        private const float k_WindowDuration = 0.5f;
        private const float k_SlowDuration = 1f / 57f;
        private const float k_VerySlowDuration = 1f / 45f;

        // The first frames after a change still show the old resolution, or take longer to make room for the new one.
        private const float k_SettleDuration = 0.2f;

        // A frame this long is no slow one, the app was loading or in the background.
        private const float k_BreakDuration = 0.25f;

        // Fewer pixels have to save at least this share of a frame. If not, the processor is what holds the phone up.
        private const float k_MinSaving = 0.1f;

        // Until it tries more pixels again, and until it tries fewer again after they did not help. Each wait is twice
        // as long as the one before, so the picture does not keep changing.
        private const float k_FirstWait = 5f;
        private const float k_LongestWait = 300f;

        // Each step draws about a fifth fewer pixels than the one before.
        private static readonly float[] s_scales = { 1f, 0.9f, 0.8f, 0.7f };

        private int m_step;
        private float m_settleTime;

        private float m_windowTime;
        private float m_longestFrame;
        private int m_frameCount;
        private bool m_wasSlow;

        // The average before the last step down, until the next one shows whether it helped, else 0.
        private float m_durationBefore;
        private int m_stepBefore;

        private bool m_isTryingMore;
        private float m_smoothTime;
        private float m_waitForMore = k_FirstWait;
        private float m_nextWaitForMore = k_FirstWait;

        private float m_timeUntilFewer;
        private float m_nextWaitForFewer = k_FirstWait;

        /// <summary>
        /// The share of the screen's width and height to draw the world in.
        /// </summary>
        public float Scale => s_scales[m_step];

        /// <summary>
        /// Leaves out the frames of the next seconds, for when the scene loads.
        /// </summary>
        public void Skip(float duration)
        {
            m_settleTime = duration;
            StartWindow();
        }

        /// <summary>
        /// Takes how long the last frame took, in seconds, and may change the scale.
        /// </summary>
        public void AddFrame(float duration)
        {
            if (duration > k_BreakDuration)
            {
                Skip(k_SettleDuration);
                return;
            }

            if (m_settleTime > 0f)
            {
                m_settleTime -= duration;
                return;
            }

            m_windowTime += duration;
            m_longestFrame = Mathf.Max(m_longestFrame, duration);
            m_frameCount++;
            if (m_windowTime < k_WindowDuration)
            {
                return;
            }

            // Without the longest frame: a single one that stutters does not make a slow phone.
            float average = (m_windowTime - m_longestFrame) / (m_frameCount - 1);
            float windowTime = m_windowTime;
            StartWindow();
            Judge(average, windowTime);
        }

        private void StartWindow()
        {
            m_windowTime = 0f;
            m_longestFrame = 0f;
            m_frameCount = 0;
        }

        private void Judge(float average, float windowTime)
        {
            m_timeUntilFewer -= windowTime;
            bool isSlow = average > k_SlowDuration;
            if (m_durationBefore > 0f)
            {
                CheckFewer(average, isSlow);
            }
            else if (isSlow)
            {
                if (average > k_VerySlowDuration || m_wasSlow)
                {
                    TryFewer(average);
                }
            }
            else
            {
                m_isTryingMore = false;
                TryMore(windowTime);
            }

            m_wasSlow = isSlow;
        }

        private void TryFewer(float average)
        {
            m_smoothTime = 0f;
            if (m_step == s_scales.Length - 1 || m_timeUntilFewer > 0f)
            {
                return;
            }

            m_waitForMore = m_nextWaitForMore;
            m_nextWaitForMore = Mathf.Min(2f * m_nextWaitForMore, k_LongestWait);

            // The step it came from kept up a moment ago.
            if (m_isTryingMore)
            {
                m_isTryingMore = false;
                ChangeStep(m_step + 1);
                return;
            }

            // The time of a frame goes with the number of its pixels, the square of the scale.
            float scale = Scale * Mathf.Sqrt(k_GoalDuration / average);
            int step = m_step + 1;
            while (step < s_scales.Length - 1 && s_scales[step] > scale)
            {
                step++;
            }

            m_durationBefore = average;
            m_stepBefore = m_step;
            ChangeStep(step);
        }

        private void CheckFewer(float average, bool isSlow)
        {
            float durationBefore = m_durationBefore;
            m_durationBefore = 0f;
            if (!isSlow)
            {
                return;
            }

            if (average > durationBefore * (1f - k_MinSaving))
            {
                m_timeUntilFewer = m_nextWaitForFewer;
                m_nextWaitForFewer = Mathf.Min(2f * m_nextWaitForFewer, k_LongestWait);
                ChangeStep(m_stepBefore);
            }
            else if (m_step < s_scales.Length - 1)
            {
                m_durationBefore = average;
                m_stepBefore = m_step;
                ChangeStep(m_step + 1);
            }
        }

        private void TryMore(float windowTime)
        {
            if (m_step == 0)
            {
                return;
            }

            m_smoothTime += windowTime;
            if (m_smoothTime >= m_waitForMore)
            {
                m_smoothTime = 0f;
                m_isTryingMore = true;
                ChangeStep(m_step - 1);
            }
        }

        private void ChangeStep(int step)
        {
            m_step = step;
            Skip(k_SettleDuration);
        }
    }
}
