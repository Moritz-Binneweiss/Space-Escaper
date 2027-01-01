using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The screen during a run: score, coins and score multiplier, and the pause button. Every few hundred points it
    /// shows how far the highscore is and says when the run beats it. A collectible the ship finds and an achievement
    /// the run unlocks pop up under it for a moment. The first run after the app starts shows how to change lanes.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class GameMenuScreen : MonoBehaviour
    {
        private const float k_PopupDuration = 2.5f;
        private const float k_SwipeHintDuration = 6f;

        [SerializeField] private GameManager m_gameManager;
        [SerializeField] private RunScore m_runScore;
        [SerializeField] private LocalizedText m_scoreText;
        [SerializeField] private LocalizedText m_coinText;
        [SerializeField] private LocalizedText m_modifierText;
        [Tooltip("The coin icon, which pops for every coin collected.")]
        [SerializeField] private PopEffect m_coinIconPop;
        [SerializeField] private Button m_pauseButton;

        [Header("Highscore")]
        [Tooltip("Points between two looks at the way to the highscore.")]
        [SerializeField] private int m_highscoreBarStep = 100;
        [Tooltip("The way to the highscore, shown for a moment.")]
        [SerializeField] private GameObject m_highscoreBar;
        [SerializeField] private LocalizedText m_highscoreBarText;
        [SerializeField] private LocalizedText m_pointsToGoText;
        [Tooltip("Filled as far as the score has come, by its right anchor.")]
        [SerializeField] private RectTransform m_highscoreBarFill;
        [SerializeField] private GameObject m_newHighscoreBanner;

        [Header("Achievements")]
        [SerializeField] private AchievementTracker m_achievements;
        [Tooltip("An achievement the run has just unlocked, shown for a moment under the way to the highscore.")]
        [SerializeField] private GameObject m_achievementPopup;
        [SerializeField] private TMP_Text m_achievementTitleText;
        [SerializeField] private LocalizedText m_achievementRewardText;

        [Header("Collectibles")]
        [SerializeField] private CollectibleSpawner m_collectibles;
        [SerializeField] private CollectibleCatalog m_collectibleCatalog;
        [Tooltip("A collectible the ship has just found, shown for a moment in the place of the achievements.")]
        [SerializeField] private GameObject m_collectiblePopup;
        [SerializeField] private Image m_collectibleIcon;
        [SerializeField] private TMP_Text m_collectibleTitleText;
        [Tooltip("How many are found, out of all there are.")]
        [SerializeField] private LocalizedText m_collectibleCountText;

        [Header("First Run")]
        [SerializeField] private GameObject m_swipeHint;

        private readonly List<AchievementData> m_achievementsToShow = new List<AchievementData>();
        private readonly List<CollectibleData> m_collectiblesToShow = new List<CollectibleData>();
        private DropEffect m_highscoreBarDrop;
        private DropEffect m_newHighscoreBannerDrop;
        private DropEffect m_achievementPopupDrop;
        private DropEffect m_collectiblePopupDrop;
        private DropEffect m_swipeHintDrop;
        private int m_shownScore;
        private int m_shownCoins;
        private float m_shownModifier;
        private int m_lastHighscoreBarStep;
        private float m_highscoreBarEndTime;
        private bool m_hasShownNewHighscore;
        private float m_newHighscoreBannerEndTime;
        private float m_achievementPopupEndTime;
        private float m_collectiblePopupEndTime;
        private float m_swipeHintEndTime;

        // Once per start of the app, so a run after a reload does not show it again.
        private static bool s_hasShownSwipeHint;

        // For tests, which check that the screen is up during the run.
        internal Button PauseButton => m_pauseButton;

        // For tests, which check what pops up during the run.
        internal GameObject AchievementPopup => m_achievementPopup;

        internal TMP_Text AchievementTitleText => m_achievementTitleText;

        internal GameObject CollectiblePopup => m_collectiblePopup;

        internal TMP_Text CollectibleTitleText => m_collectibleTitleText;

        internal TMP_Text CollectibleCountText => m_collectibleCountText.Text;

        // For tests, which check that the hint leaves with the crash.
        internal GameObject SwipeHint => m_swipeHint;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one. Tests call it for a run like the first one after the app starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetStaticState()
        {
            s_hasShownSwipeHint = false;
        }

        // Each popup drops in and rises out again.
        private void Awake()
        {
            m_highscoreBarDrop = m_highscoreBar.GetComponent<DropEffect>();
            m_newHighscoreBannerDrop = m_newHighscoreBanner.GetComponent<DropEffect>();
            m_achievementPopupDrop = m_achievementPopup.GetComponent<DropEffect>();
            m_collectiblePopupDrop = m_collectiblePopup.GetComponent<DropEffect>();
            m_swipeHintDrop = m_swipeHint.GetComponent<DropEffect>();
        }

        // The screen comes on with the run and again after a pause or a revive. The popups go on where they were.
        private void OnEnable()
        {
            m_pauseButton.onClick.AddListener(m_gameManager.Pause);
            m_achievements.Unlocked += AchievementTracker_Unlocked;
            m_collectibles.Found += CollectibleSpawner_Found;
            ShowScore();
            ShowCoins();
            ShowModifier();

            if (!s_hasShownSwipeHint)
            {
                s_hasShownSwipeHint = true;
                m_swipeHintDrop.Play();
                m_swipeHintEndTime = Time.time + k_SwipeHintDuration;
            }
        }

        private void OnDisable()
        {
            m_pauseButton.onClick.RemoveListener(m_gameManager.Pause);
            m_achievements.Unlocked -= AchievementTracker_Unlocked;
            m_collectibles.Found -= CollectibleSpawner_Found;
        }

        // After every Update, so the screen shows the score of this frame. A text only changes
        // with its number, which keeps canvas rebuilds out of the other frames. Its LocalizedText
        // writes the number into a buffer of its own, in a build without a new string.
        private void LateUpdate()
        {
            if (m_runScore.Score != m_shownScore)
            {
                ShowScore();
                ShowHighscoreProgress();
            }

            if (m_runScore.Coins != m_shownCoins)
            {
                ShowCoins();
                m_coinIconPop.Play();
            }

            if (m_runScore.Modifier != m_shownModifier)
            {
                ShowModifier();
            }

            HideWhenDone(m_highscoreBarDrop, m_highscoreBarEndTime);
            HideWhenDone(m_newHighscoreBannerDrop, m_newHighscoreBannerEndTime);
            ShowFindsAndAchievements();
            HideSwipeHint();
        }

        /// <summary>
        /// Shows an achievement on the popup. For tests also outside a run.
        /// </summary>
        internal void ShowAchievement(AchievementData achievement)
        {
            m_achievementTitleText.SetText(achievement.Title);
            m_achievementRewardText.ShowNumbers(achievement.Reward);
        }

        /// <summary>
        /// Shows a collectible on its popup, and how many are found by now. For tests also outside a run.
        /// </summary>
        internal void ShowCollectible(CollectibleData collectible, int foundCount)
        {
            m_collectibleIcon.sprite = collectible.Icon;
            m_collectibleTitleText.SetText(collectible.Title);
            m_collectibleCountText.ShowNumbers(foundCount, m_collectibleCatalog.Collectibles.Count);
        }

        // Only what unlocks during the run. The screen is still up when the ship crashes, but what the crash unlocks
        // comes with the death screen, on its card.
        private void AchievementTracker_Unlocked(IReadOnlyList<AchievementData> achievements)
        {
            if (m_gameManager.State != GameState.Run)
            {
                return;
            }

            for (int i = 0; i < achievements.Count; i++)
            {
                m_achievementsToShow.Add(achievements[i]);
            }
        }

        private void CollectibleSpawner_Found(CollectibleData collectible)
        {
            m_collectiblesToShow.Add(collectible);
        }

        private void ShowScore()
        {
            m_shownScore = m_runScore.Score;
            m_scoreText.ShowNumbers(m_shownScore);
        }

        private void ShowCoins()
        {
            m_shownCoins = m_runScore.Coins;
            m_coinText.ShowNumbers(m_shownCoins);
        }

        private void ShowModifier()
        {
            m_shownModifier = m_runScore.Modifier;
            m_modifierText.ShowNumbers(m_shownModifier);
        }

        // The highscore to beat is the one the run started with. Once the run has beaten it, the banner says so once
        // and the bar is done for this run.
        private void ShowHighscoreProgress()
        {
            int highscore = m_runScore.PreviousHighscore;
            if (m_runScore.IsNewHighscore)
            {
                if (!m_hasShownNewHighscore)
                {
                    m_hasShownNewHighscore = true;
                    m_highscoreBarDrop.Leave();
                    m_newHighscoreBannerDrop.Play();
                    m_newHighscoreBannerEndTime = Time.time + k_PopupDuration;
                    AudioSystem.Instance.PlayNewHighscore();
                }

                return;
            }

            if (highscore <= 0)
            {
                return;
            }

            // A bar still up stays where it is and only stays longer, one rising out comes back.
            int step = m_shownScore / m_highscoreBarStep;
            if (step > m_lastHighscoreBarStep)
            {
                m_lastHighscoreBarStep = step;
                m_highscoreBarText.ShowNumbers(highscore);
                m_highscoreBarDrop.Play();
                m_highscoreBarEndTime = Time.time + k_PopupDuration;
            }

            if (m_highscoreBar.activeSelf)
            {
                m_pointsToGoText.ShowNumbers(highscore - m_shownScore);
                m_highscoreBarFill.anchorMax = new Vector2((float)m_shownScore / highscore, 1f);
            }
        }

        // They share one place, so they come one after another, each as long as the other popups, the next once the one
        // before has risen out. A find comes before the achievements it unlocks. It has already sounded on the track.
        private void ShowFindsAndAchievements()
        {
            HideWhenDone(m_collectiblePopupDrop, m_collectiblePopupEndTime);
            HideWhenDone(m_achievementPopupDrop, m_achievementPopupEndTime);
            if (m_collectiblePopup.activeSelf || m_achievementPopup.activeSelf)
            {
                return;
            }

            if (m_collectiblesToShow.Count > 0)
            {
                ShowCollectible(m_collectiblesToShow[0], m_collectibleCatalog.CountFound(SaveSystem.Data));
                m_collectiblesToShow.RemoveAt(0);
                m_collectiblePopupDrop.Play();
                m_collectiblePopupEndTime = Time.time + k_PopupDuration;
            }
            else if (m_achievementsToShow.Count > 0)
            {
                ShowAchievement(m_achievementsToShow[0]);
                m_achievementsToShow.RemoveAt(0);
                m_achievementPopupDrop.Play();
                m_achievementPopupEndTime = Time.time + k_PopupDuration;
                AudioSystem.Instance.PlayAchievementUnlocked();
            }
        }

        // Time.time stands still in the pause, so a popup keeps its time left.
        private static void HideWhenDone(DropEffect popup, float endTime)
        {
            if (popup.IsShown && Time.time >= endTime)
            {
                popup.Leave();
            }
        }

        // Done after the first swipe, which shows the player has found out, and after a crash, as it would lie over the
        // explosion.
        private void HideSwipeHint()
        {
            if (!m_swipeHintDrop.IsShown)
            {
                return;
            }

            MobileInput input = MobileInput.Instance;
            bool isOver = Time.time >= m_swipeHintEndTime || m_gameManager.State == GameState.Dead;
            if (isOver || input.HasSwipedLeft || input.HasSwipedRight)
            {
                m_swipeHintDrop.Leave();
            }
        }
    }
}
