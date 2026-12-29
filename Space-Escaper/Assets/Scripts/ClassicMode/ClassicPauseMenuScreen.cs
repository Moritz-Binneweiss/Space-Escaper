using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The pause of 2020: continues the run, opens the settings or goes back to the main menu.
    /// </summary>
    public class ClassicPauseMenuScreen : ClassicScreen
    {
        [SerializeField] private Button m_continueButton;
        [SerializeField] private Button m_settingsButton;
        [SerializeField] private Button m_quitButton;

        // For tests, which tap them like a player.
        internal Button ContinueButton => m_continueButton;

        internal Button SettingsButton => m_settingsButton;

        private void OnEnable()
        {
            m_continueButton.onClick.AddListener(GameManager.Continue);
            m_settingsButton.onClick.AddListener(Screens.ShowSettings);
            m_quitButton.onClick.AddListener(QuitButton_Clicked);
        }

        private void OnDisable()
        {
            m_continueButton.onClick.RemoveListener(GameManager.Continue);
            m_settingsButton.onClick.RemoveListener(Screens.ShowSettings);
            m_quitButton.onClick.RemoveListener(QuitButton_Clicked);
        }

        // The scene reloads behind the curtain.
        private void QuitButton_Clicked()
        {
            Screens.ChangeBehindCurtain(GameManager.ReturnToMenu);
        }
    }
}
