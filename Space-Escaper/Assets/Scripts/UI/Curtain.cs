using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Covers the screen in the ground of the colorway while the hangar opens or closes and while the scene loads. That
    /// hides the cut of the camera and the loading. It is switched off once it has opened.
    /// </summary>
    public class Curtain : MonoBehaviour
    {
        private const float k_CloseDuration = 0.2f;
        private const float k_OpenDuration = 0.3f;

        private CanvasGroup m_group;
        private Action m_change;
        private bool m_isClosing;
        private float m_time;
        private float m_startAlpha;

        /// <summary>
        /// Whether nothing shows behind it, so a screen can change there without a motion.
        /// </summary>
        public bool IsClosed => gameObject.activeSelf && m_group.alpha >= 1f;

        private void Awake()
        {
            m_group = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            m_time += ScreenTime.Step;
            Show();
        }

        /// <summary>
        /// Opens it from closed. It takes no taps, so the screen behind it does as soon as it shows.
        /// </summary>
        public void Open()
        {
            gameObject.SetActive(true);
            m_isClosing = false;
            m_time = 0f;
            m_group.alpha = 1f;
            m_group.blocksRaycasts = false;
        }

        /// <summary>
        /// Closes it, makes the change behind it and opens it again. Closing, it takes the taps, so a second change
        /// cannot come meanwhile. One that does is dropped.
        /// </summary>
        public void ChangeBehind(Action change)
        {
            if (m_isClosing)
            {
                return;
            }

            m_startAlpha = gameObject.activeSelf ? m_group.alpha : 0f;
            m_change = change;
            m_isClosing = true;
            m_time = 0f;
            m_group.blocksRaycasts = true;
            gameObject.SetActive(true);
            Show();
        }

        // The change finds it closed, so a screen it shows comes at once.
        private void Show()
        {
            if (m_isClosing)
            {
                float closeTime = Mathf.Clamp01(m_time / k_CloseDuration);
                m_group.alpha = Mathf.Lerp(m_startAlpha, 1f, Easing.EaseIn(closeTime));
                if (closeTime >= 1f)
                {
                    Action change = m_change;
                    m_change = null;
                    Open();
                    change();
                }

                return;
            }

            float openTime = Mathf.Clamp01(m_time / k_OpenDuration);
            m_group.alpha = 1f - Easing.EaseOut(openTime);
            if (openTime >= 1f)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
