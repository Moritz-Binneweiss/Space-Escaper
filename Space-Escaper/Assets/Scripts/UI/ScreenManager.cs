using System;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// Shows one screen of the UI at a time: the screen of the state the game is in, or the settings, the colorways,
    /// the credits, the achievements, the collectibles or the page of one of them over it. The achievements slide in
    /// over the main menu from the left and the collectibles from the right, the sides of their buttons, and the pause
    /// rises over the run from below like a tablet. Each goes back out the way it came, every other change fades. The
    /// death screen waits a moment first, so the explosion shows. The hangar, the page of a collectible and the scene
    /// change behind the curtain.
    /// </summary>
    public class ScreenManager : MonoBehaviour
    {
        private enum Motion
        {
            None,
            Fade,
            SlideIn,
            SlideOut,
        }

        private const float k_FadeDuration = 0.2f;

        // The death screen dims the world, so a crash shows its explosion this long before.
        private const float k_DeathScreenDelay = 0.6f;

        // In and out as fast as the platform in the hangar of the mockups.
        private const float k_SlideInDuration = 0.34f;
        private const float k_SlideOutDuration = 0.26f;

        [SerializeField] private GameObject m_mainMenu;
        [SerializeField] private GameObject m_gameMenu;
        [SerializeField] private GameObject m_pauseMenu;
        [SerializeField] private GameObject m_settings;
        [SerializeField] private GameObject m_colorways;
        [SerializeField] private GameObject m_credits;
        [SerializeField] private GameObject m_achievements;
        [SerializeField] private GameObject m_collectibles;
        [SerializeField] private GameObject m_collectiblePage;
        [SerializeField] private GameObject m_shop;
        [SerializeField] private GameObject m_deathMenu;
        [Tooltip("The part of the pause that rises from below, while the dim of the pause fades in over the run.")]
        [SerializeField] private RectTransform m_pauseSheet;
        [SerializeField] private Curtain m_curtain;

        private GameObject[] m_screens;
        private SlidingPanel m_achievementsPanel;
        private SlidingPanel m_collectiblesPanel;
        private SlidingPanel m_pausePanel;
        private GameObject m_shownScreen;
        private GameObject m_leavingScreen;
        private CanvasGroup m_aboveGroup;
        private CanvasGroup m_belowGroup;
        private bool m_isAboveEntering;
        private float m_aboveGround;
        private SlidingPanel m_panel;
        private Motion m_motion;
        private float m_motionTime;
        private float m_startShown;
        private float m_deathScreenWait;

        /// <summary>
        /// The sheet of the pause, which a finger can move while the pause is at rest.
        /// </summary>
        public SlidingPanel PausePanel => m_pausePanel;

        // For tests, which tap like a player, once the screen stands.
        internal bool IsChanging => m_motion != Motion.None || IsDeathScreenDue || m_curtain.gameObject.activeSelf;

        internal Curtain Curtain => m_curtain;

        internal RectTransform PauseSheet => m_pauseSheet;

        // Between the crash and the death screen.
        private bool IsDeathScreenDue => m_deathScreenWait > 0f;

        private void Awake()
        {
            m_screens = new[]
            {
                m_mainMenu, m_gameMenu, m_pauseMenu, m_settings, m_colorways, m_credits, m_achievements, m_collectibles,
                m_collectiblePage, m_shop, m_deathMenu
            };
            m_achievementsPanel = new SlidingPanel(transform, (RectTransform)m_achievements.transform,
                RectTransform.Edge.Left);
            m_collectiblesPanel = new SlidingPanel(transform, (RectTransform)m_collectibles.transform,
                RectTransform.Edge.Right);
            m_pausePanel = new SlidingPanel(transform, m_pauseSheet, RectTransform.Edge.Bottom,
                m_pauseMenu.GetComponent<Graphic>());

            // Every scene starts behind the curtain, also when the app starts. The game starts in the main menu,
            // whichever screen was left switched on while editing the scene.
            m_curtain.Open();
            Show(GameState.Menu);
        }

        private void Update()
        {
            if (m_motion != Motion.None)
            {
                m_motionTime += ScreenTime.Step;
                ShowMotion();
            }

            if (IsDeathScreenDue)
            {
                m_deathScreenWait -= ScreenTime.Step;
                if (!IsDeathScreenDue)
                {
                    Show(GetScreen(GameState.Dead));
                }
            }
        }

        /// <summary>
        /// Puts the screens of the Classic Mode in place of today's, before this component wakes. The others, like the
        /// credits, stay.
        /// </summary>
        public void ChangeScreens(ClassicScreens prefab)
        {
            ClassicScreens classic = Instantiate(prefab, transform);
            classic.Shop.GetComponent<ShopScreen>().TakeOver(m_shop.GetComponent<ShopScreen>());
            m_mainMenu = ChangeScreen(m_mainMenu, classic.MainMenu);
            m_gameMenu = ChangeScreen(m_gameMenu, classic.GameMenu);
            m_pauseMenu = ChangeScreen(m_pauseMenu, classic.PauseMenu);
            m_settings = ChangeScreen(m_settings, classic.Settings);
            m_shop = ChangeScreen(m_shop, classic.Shop);
            m_deathMenu = ChangeScreen(m_deathMenu, classic.DeathMenu);
            m_pauseSheet = classic.PauseSheet;
            Destroy(classic.gameObject);
        }

        /// <summary>
        /// Shows the screen of this state, the death screen a moment later, so the explosion shows first.
        /// </summary>
        public void Show(GameState state)
        {
            if (state == GameState.Dead)
            {
                WaitForDeathScreen();
                return;
            }

            Show(GetScreen(state));
        }

        public void ShowSettings()
        {
            Show(m_settings);
        }

        public void ShowColorways()
        {
            Show(m_colorways);
        }

        public void ShowCredits()
        {
            Show(m_credits);
        }

        public void ShowAchievements()
        {
            Show(m_achievements);
        }

        public void ShowCollectibles()
        {
            Show(m_collectibles);
        }

        public void ShowCollectiblePage()
        {
            Show(m_collectiblePage);
        }

        public void ChangeBehindCurtain(Action change)
        {
            m_curtain.ChangeBehind(change);
        }

        /// <summary>
        /// Whether this screen is shown and no change is going on.
        /// </summary>
        public bool IsAtRest(GameObject screen)
        {
            return screen == m_shownScreen && m_motion == Motion.None;
        }

        // At the same place in the UI, as the later one of two screens fades over the earlier one.
        private GameObject ChangeScreen(GameObject screen, GameObject replacement)
        {
            replacement.transform.SetParent(transform, false);
            replacement.transform.SetSiblingIndex(screen.transform.GetSiblingIndex());

            // Destroyed at the end of the frame, so it must not wake until then.
            screen.SetActive(false);
            Destroy(screen);
            return replacement;
        }

        private GameObject GetScreen(GameState state)
        {
            switch (state)
            {
                case GameState.Hangar:
                    return m_shop;

                case GameState.Run:
                    return m_gameMenu;

                case GameState.Paused:
                    return m_pauseMenu;

                case GameState.Dead:
                    return m_deathMenu;

                default:
                    return m_mainMenu;
            }
        }

        // What slides as a screen comes over the one below it and goes again: the achievements and the collectibles
        // over the main menu, from the sides of their buttons next to LAUNCH, and of the pause over the run only its
        // sheet. Null for every other pair, which fades.
        private SlidingPanel GetPanel(GameObject screen, GameObject below)
        {
            if (below == m_mainMenu && screen == m_achievements)
            {
                return m_achievementsPanel;
            }

            if (below == m_mainMenu && screen == m_collectibles)
            {
                return m_collectiblesPanel;
            }

            if (below == m_gameMenu && screen == m_pauseMenu)
            {
                return m_pausePanel;
            }

            return null;
        }

        private void Show(GameObject screen)
        {
            // A screen that comes before the death screen calls it off. The one of the run takes taps again.
            if (IsDeathScreenDue)
            {
                m_deathScreenWait = 0f;
                ShowAtRest(m_shownScreen);
            }

            if (screen == m_shownScreen)
            {
                return;
            }

            // A change in the middle of another one ends that one first.
            EndMotion();
            GameObject previous = m_shownScreen;
            m_shownScreen = screen;
            foreach (GameObject candidate in m_screens)
            {
                if (candidate != screen && candidate != previous)
                {
                    candidate.SetActive(false);
                }
            }

            screen.SetActive(true);
            if (previous == null || m_curtain.IsClosed)
            {
                if (previous != null)
                {
                    previous.SetActive(false);
                    ShowAtRest(previous);
                }

                ShowAtRest(screen);
                return;
            }

            StartMotion(previous, screen);
        }

        // Until then the screen of the run stays up, but takes no more taps.
        private void WaitForDeathScreen()
        {
            EndMotion();
            m_deathScreenWait = k_DeathScreenDelay;
            m_shownScreen.GetComponent<CanvasGroup>().blocksRaycasts = false;
        }

        // A screen with a panel slides over the one below it, which shows as much as the sliding one leaves free of it.
        // So its bright parts do not shine through the nearly opaque ground of the one above. All other screens fade,
        // the later one in the UI over the earlier one. The screen leaving takes no more taps.
        private void StartMotion(GameObject leaving, GameObject entering)
        {
            SlidingPanel enteringPanel = GetPanel(entering, leaving);
            SlidingPanel leavingPanel = GetPanel(leaving, entering);
            m_panel = enteringPanel ?? leavingPanel;
            if (m_panel == null)
            {
                m_motion = Motion.Fade;
                m_isAboveEntering = entering.transform.GetSiblingIndex() > leaving.transform.GetSiblingIndex();
            }
            else
            {
                // A finger may have moved the sheet of the pause out of its place, it leaves from there.
                m_isAboveEntering = enteringPanel != null;
                m_motion = m_isAboveEntering ? Motion.SlideIn : Motion.SlideOut;
                m_startShown = m_isAboveEntering ? 0f : m_panel.Shown;
            }

            GameObject above = m_isAboveEntering ? entering : leaving;
            m_aboveGroup = above.GetComponent<CanvasGroup>();
            m_belowGroup = (m_isAboveEntering ? leaving : entering).GetComponent<CanvasGroup>();
            m_aboveGround = GetGroundOpacity(above);
            m_leavingScreen = leaving;
            m_motionTime = 0f;
            leaving.GetComponent<CanvasGroup>().blocksRaycasts = false;
            entering.GetComponent<CanvasGroup>().blocksRaycasts = true;
            ShowMotion();
        }

        private void ShowMotion()
        {
            float duration = GetDuration();
            float time = duration > 0f ? Mathf.Clamp01(m_motionTime / duration) : 1f;
            float shown = GetShownAbove(time);
            if (m_panel == null)
            {
                m_aboveGroup.alpha = shown;
                m_belowGroup.alpha = GetAlphaBelow(shown, m_aboveGround);
            }
            else
            {
                m_panel.Show(shown);
                m_belowGroup.alpha = GetAlphaBelowSlide(shown);
            }

            if (time >= 1f)
            {
                EndMotion();
            }
        }

        // How far the screen above is in, faded or slid over the one below.
        private float GetShownAbove(float time)
        {
            switch (m_motion)
            {
                case Motion.SlideIn:
                    return Easing.EaseOut(time);

                case Motion.SlideOut:
                    // Let go by a finger, the sheet goes on at once instead of starting slowly.
                    float gone = m_startShown < 1f ? Easing.EaseOut(time) : Easing.EaseIn(time);
                    return m_startShown * (1f - gone);

                default:
                    float faded = Easing.EaseInOut(time);
                    return m_isAboveEntering ? faded : 1f - faded;
            }
        }

        // The screen below a sliding one shows as much as the sliding one leaves free of it. After a finger has moved
        // the sheet of the pause, the run below comes from nothing, as it did not show while the finger moved.
        private float GetAlphaBelowSlide(float shown)
        {
            if (m_motion == Motion.SlideOut && m_startShown > 0f)
            {
                return 1f - shown / m_startShown;
            }

            return 1f - shown;
        }

        private float GetDuration()
        {
            switch (m_motion)
            {
                case Motion.SlideIn:
                    return k_SlideInDuration;

                case Motion.SlideOut:
                    // Only the rest of the way, after a finger.
                    return k_SlideOutDuration * m_startShown;

                default:
                    return k_FadeDuration;
            }
        }

        private void EndMotion()
        {
            if (m_motion == Motion.None)
            {
                return;
            }

            m_motion = Motion.None;
            m_panel?.Show(1f);
            m_leavingScreen.SetActive(false);
            ShowAtRest(m_leavingScreen);
            ShowAtRest(m_shownScreen);
        }

        // How much of what lies behind a screen its ground covers, nothing for a screen over the world.
        private static float GetGroundOpacity(GameObject screen)
        {
            Graphic ground = screen.GetComponent<Graphic>();
            return ground != null ? ground.color.a : 0f;
        }

        // The screen below a fading one shows exactly as much as the fading one does not, also where it shows through
        // the ground of that one. Plain crossfading would let what lies behind both shine through halfway, as two
        // nearly opaque grounds at half their alpha cover only three quarters. Internal for tests.
        internal static float GetAlphaBelow(float alphaAbove, float groundAbove)
        {
            float through = 1f - groundAbove * alphaAbove;
            return through > 0f ? Mathf.Clamp01((1f - alphaAbove) / through) : 0f;
        }

        // The pause also puts its sheet back, which a finger may have left out of its place.
        private void ShowAtRest(GameObject screen)
        {
            CanvasGroup group = screen.GetComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = true;
            if (screen == m_pauseMenu)
            {
                m_pausePanel.Show(1f);
            }
        }
    }
}
