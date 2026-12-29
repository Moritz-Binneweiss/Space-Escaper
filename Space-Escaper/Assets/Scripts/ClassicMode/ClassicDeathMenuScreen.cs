using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The death screen of 2020: score and coins of the run, the revive while the run still has it, and the way back to
    /// the main menu.
    /// </summary>
    public class ClassicDeathMenuScreen : ClassicScreen
    {
        [SerializeField] private TMP_Text m_scoreText;
        [SerializeField] private TMP_Text m_coinText;
        [SerializeField] private Button m_reviveButton;
        [SerializeField] private Button m_homeButton;

        // For tests, which tap them like a player.
        internal Button ReviveButton => m_reviveButton;

        internal Button HomeButton => m_homeButton;

        private void OnEnable()
        {
            m_reviveButton.onClick.AddListener(GameManager.RequestRevive);
            m_homeButton.onClick.AddListener(HomeButton_Clicked);
            m_scoreText.SetText(k_NumberFormat, RunScore.Score);
            m_coinText.SetText(k_NumberFormat, RunScore.Coins);

            // Without it the way home moves to the middle, both lie in a layout group.
            m_reviveButton.gameObject.SetActive(GameManager.CanRevive);
        }

        private void OnDisable()
        {
            m_reviveButton.onClick.RemoveListener(GameManager.RequestRevive);
            m_homeButton.onClick.RemoveListener(HomeButton_Clicked);
        }

        // The scene reloads behind the curtain.
        private void HomeButton_Clicked()
        {
            Screens.ChangeBehindCurtain(GameManager.ReturnToMenu);
        }
    }
}
