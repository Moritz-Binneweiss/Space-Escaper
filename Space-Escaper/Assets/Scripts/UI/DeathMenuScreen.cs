using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The death screen: score, coins, time and distance of the run, whether it set a new highscore, what it unlocked
    /// or found, the revive while the run still has it, and the ways to a new run, the hangar or the main menu.
    /// </summary>
    public class DeathMenuScreen : MonoBehaviour
    {
        private const string k_AchievementUnlockedKey = "common.achievementUnlocked";
        private const string k_AchievementsUnlockedKey = "death.achievementsUnlocked";
        private const string k_NewCollectibleKey = "common.newCollectible";
        private const string k_NewCollectiblesKey = "death.newCollectibles";

        [SerializeField] private GameManager m_gameManager;
        [SerializeField] private ScreenManager m_screens;
        [SerializeField] private RunScore m_runScore;
        [SerializeField] private AchievementTracker m_achievements;
        [Tooltip("Run ended, with the time of the run.")]
        [SerializeField] private LocalizedText m_runEndedText;
        [SerializeField] private LocalizedText m_scoreText;
        [SerializeField] private GameObject m_newHighscoreBadge;
        [SerializeField] private LocalizedText m_coinText;
        [SerializeField] private LocalizedText m_timeText;
        [SerializeField] private LocalizedText m_distanceText;
        [Tooltip("The first achievement the run has unlocked, with its reward. Hidden while it has unlocked none.")]
        [SerializeField] private GameObject m_unlockedCard;
        [SerializeField] private LocalizedText m_unlockedLabelText;
        [SerializeField] private TMP_Text m_unlockedTitleText;
        [SerializeField] private LocalizedText m_unlockedRewardText;
        [SerializeField] private CollectibleSpawner m_collectibles;
        [SerializeField] private CollectibleCatalog m_collectibleCatalog;
        [Tooltip("The first collectible the run has found, in the same place while it has unlocked no achievement.")]
        [SerializeField] private GameObject m_foundCard;
        [SerializeField] private Image m_foundIcon;
        [SerializeField] private LocalizedText m_foundLabelText;
        [SerializeField] private TMP_Text m_foundTitleText;
        [Tooltip("How many are found, out of all there are.")]
        [SerializeField] private LocalizedText m_foundCountText;
        [SerializeField] private Button m_reviveButton;
        [SerializeField] private Button m_playAgainButton;
        [SerializeField] private Button m_hangarButton;
        [SerializeField] private Button m_menuButton;

        private DropEffect m_newHighscoreBadgeDrop;
        private DropEffect m_unlockedCardDrop;
        private DropEffect m_foundCardDrop;

        // For tests, which tap them like a player.
        internal Button ReviveButton => m_reviveButton;

        internal Button PlayAgainButton => m_playAgainButton;

        internal Button HangarButton => m_hangarButton;

        internal Button MenuButton => m_menuButton;

        // For tests, which check it after beating a highscore.
        internal GameObject NewHighscoreBadge => m_newHighscoreBadge;

        // For tests, which check what the run has unlocked.
        internal GameObject UnlockedCard => m_unlockedCard;

        internal TMP_Text UnlockedLabelText => m_unlockedLabelText.Text;

        internal TMP_Text UnlockedTitleText => m_unlockedTitleText;

        // For tests, which check what the run has found.
        internal GameObject FoundCard => m_foundCard;

        internal TMP_Text FoundLabelText => m_foundLabelText.Text;

        internal TMP_Text FoundTitleText => m_foundTitleText;

        internal TMP_Text FoundCountText => m_foundCountText.Text;

        // The badge and the card drop in shortly after the screen has come.
        private void Awake()
        {
            m_newHighscoreBadgeDrop = m_newHighscoreBadge.GetComponent<DropEffect>();
            m_unlockedCardDrop = m_unlockedCard.GetComponent<DropEffect>();
            m_foundCardDrop = m_foundCard.GetComponent<DropEffect>();
        }

        // The screen comes a moment after the crash, which has counted and unlocked everything by then. Badge and card
        // drop in again each time, also after a revive.
        private void OnEnable()
        {
            m_reviveButton.onClick.AddListener(m_gameManager.RequestRevive);
            m_playAgainButton.onClick.AddListener(PlayAgainButton_Clicked);
            m_hangarButton.onClick.AddListener(HangarButton_Clicked);
            m_menuButton.onClick.AddListener(MenuButton_Clicked);
            m_newHighscoreBadge.SetActive(false);
            m_unlockedCard.SetActive(false);
            m_foundCard.SetActive(false);
            ShowUnlockedOrFound();

            int seconds = (int)m_runScore.FlightTime;
            float minutes = seconds / 60;
            float secondsOfMinute = seconds % 60;
            m_runEndedText.ShowNumbers(minutes, secondsOfMinute);
            m_timeText.ShowNumbers(minutes, secondsOfMinute);
            m_scoreText.ShowNumbers(m_runScore.Score);
            if (m_runScore.IsNewHighscore)
            {
                m_newHighscoreBadgeDrop.Play();
            }

            m_coinText.ShowNumbers(m_runScore.Coins);
            m_distanceText.ShowNumbers(m_runScore.Distance);
            m_reviveButton.gameObject.SetActive(m_gameManager.CanRevive);
        }

        private void OnDisable()
        {
            m_reviveButton.onClick.RemoveListener(m_gameManager.RequestRevive);
            m_playAgainButton.onClick.RemoveListener(PlayAgainButton_Clicked);
            m_hangarButton.onClick.RemoveListener(HangarButton_Clicked);
            m_menuButton.onClick.RemoveListener(MenuButton_Clicked);
        }

        /// <summary>
        /// Shows an achievement on the card and how many more the run has unlocked. For tests also outside a run.
        /// </summary>
        internal void ShowUnlocked(AchievementData first, int count)
        {
            if (count > 1)
            {
                m_unlockedLabelText.Show(k_AchievementsUnlockedKey, count - 1);
            }
            else
            {
                m_unlockedLabelText.Show(k_AchievementUnlockedKey);
            }

            m_unlockedTitleText.SetText(first.Title);
            m_unlockedRewardText.ShowNumbers(first.Reward);
        }

        /// <summary>
        /// Shows a collectible on the card, how many more the run has found and how many are found by now. For tests
        /// also outside a run.
        /// </summary>
        internal void ShowFound(CollectibleData first, int count, int foundCount)
        {
            if (count > 1)
            {
                m_foundLabelText.Show(k_NewCollectiblesKey, count - 1);
            }
            else
            {
                m_foundLabelText.Show(k_NewCollectibleKey);
            }

            m_foundIcon.sprite = first.Icon;
            m_foundTitleText.SetText(first.Title);
            m_foundCountText.ShowNumbers(foundCount, m_collectibleCatalog.Collectibles.Count);
        }

        // The three ways on reload the scene, behind the curtain. The revive goes on in this one.
        private void PlayAgainButton_Clicked()
        {
            m_screens.ChangeBehindCurtain(m_gameManager.PlayAgain);
        }

        private void HangarButton_Clicked()
        {
            m_screens.ChangeBehindCurtain(m_gameManager.ReturnToHangar);
        }

        private void MenuButton_Clicked()
        {
            m_screens.ChangeBehindCurtain(m_gameManager.ReturnToMenu);
        }

        // There is room for one card. A find has already popped up in the run, so it steps back for an achievement,
        // whose reward is still to claim.
        private void ShowUnlockedOrFound()
        {
            IReadOnlyList<AchievementData> unlocked = m_achievements.UnlockedThisRun;
            IReadOnlyList<CollectibleData> found = m_collectibles.FoundThisRun;
            if (unlocked.Count > 0)
            {
                ShowUnlocked(unlocked[0], unlocked.Count);
                m_unlockedCardDrop.Play();
            }
            else if (found.Count > 0)
            {
                ShowFound(found[0], found.Count, m_collectibleCatalog.CountFound(SaveSystem.Data));
                m_foundCardDrop.Play();
            }
        }
    }
}
