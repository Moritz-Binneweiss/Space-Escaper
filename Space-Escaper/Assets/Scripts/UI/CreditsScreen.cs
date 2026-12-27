using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The credits, opened from the settings. Going back shows the settings again, which leave the state
    /// of the game as it is.
    /// </summary>
    public class CreditsScreen : MonoBehaviour
    {
        [SerializeField] private ScreenManager m_screens;
        [SerializeField] private Button m_backButton;

        private int m_sleepTimeout;

        // For tests, which tap it like a player.
        internal Button BackButton => m_backButton;

        private void OnEnable()
        {
            m_backButton.onClick.AddListener(m_screens.ShowSettings);

            // The credits roll for longer without a touch than many phones keep their screen on.
            m_sleepTimeout = Screen.sleepTimeout;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnDisable()
        {
            m_backButton.onClick.RemoveListener(m_screens.ShowSettings);
            Screen.sleepTimeout = m_sleepTimeout;
        }
    }
}
