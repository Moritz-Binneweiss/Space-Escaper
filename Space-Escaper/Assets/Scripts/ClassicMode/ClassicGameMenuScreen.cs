using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The screen of 2020 during a run: score, coins and the pause button.
    /// </summary>
    public class ClassicGameMenuScreen : ClassicScreen
    {
        [SerializeField] private TMP_Text m_scoreText;
        [SerializeField] private TMP_Text m_coinText;
        [Tooltip("The coin icon, which pops for every coin collected.")]
        [SerializeField] private PopEffect m_coinIconPop;
        [SerializeField] private Button m_pauseButton;

        private int m_shownScore;
        private int m_shownCoins;

        // For tests, which tap it like a player.
        internal Button PauseButton => m_pauseButton;

        private void OnEnable()
        {
            m_pauseButton.onClick.AddListener(GameManager.Pause);
            ShowScore();
            ShowCoins();
        }

        private void OnDisable()
        {
            m_pauseButton.onClick.RemoveListener(GameManager.Pause);
        }

        // After every Update, so the screen shows the score of this frame. A text only changes with its number, which
        // keeps canvas rebuilds out of the other frames.
        private void LateUpdate()
        {
            if (RunScore.Score != m_shownScore)
            {
                ShowScore();
            }

            if (RunScore.Coins != m_shownCoins)
            {
                ShowCoins();
                m_coinIconPop.Play();
            }
        }

        private void ShowScore()
        {
            m_shownScore = RunScore.Score;
            m_scoreText.SetText(k_NumberFormat, m_shownScore);
        }

        private void ShowCoins()
        {
            m_shownCoins = RunScore.Coins;
            m_coinText.SetText(k_NumberFormat, m_shownCoins);
        }
    }
}
