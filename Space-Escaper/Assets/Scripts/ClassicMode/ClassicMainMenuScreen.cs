using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The main menu of 2020: highscore and coins, a tap in the middle of the screen starts a run, and the ways to the
    /// hangar and the settings.
    /// </summary>
    public class ClassicMainMenuScreen : ClassicScreen
    {
        [SerializeField] private TMP_Text m_highscoreText;
        [SerializeField] private TMP_Text m_coinText;
        [Tooltip("Nothing to see, but it takes the taps in the middle of the screen.")]
        [SerializeField] private Button m_startButton;
        [SerializeField] private Button m_hangarButton;
        [SerializeField] private Button m_settingsButton;

        // For tests, which tap them like a player.
        internal Button StartButton => m_startButton;

        internal Button HangarButton => m_hangarButton;

        internal Button SettingsButton => m_settingsButton;

        // Coins change in the hangar, the highscore with a death, and the way back from there reloads the scene.
        private void OnEnable()
        {
            m_startButton.onClick.AddListener(GameManager.Play);
            m_hangarButton.onClick.AddListener(HangarButton_Clicked);
            m_settingsButton.onClick.AddListener(Screens.ShowSettings);
            m_highscoreText.SetText(k_NumberFormat, SaveSystem.Data.Highscore);
            m_coinText.SetText(k_NumberFormat, SaveSystem.Data.Coins);
        }

        private void OnDisable()
        {
            m_startButton.onClick.RemoveListener(GameManager.Play);
            m_hangarButton.onClick.RemoveListener(HangarButton_Clicked);
            m_settingsButton.onClick.RemoveListener(Screens.ShowSettings);
        }

        // The camera cuts to the hangar, behind the curtain.
        private void HangarButton_Clicked()
        {
            Screens.ChangeBehindCurtain(GameManager.OpenHangar);
        }
    }
}
