using UnityEngine;
using UnityEngine.EventSystems;

namespace SpaceEscaper
{
    /// <summary>
    /// Lets a finger swipe the pause away downwards like a tablet put down, which continues the run. The sheet of the
    /// pause follows the finger and springs back into its place if it lets go too early.
    /// </summary>
    public class PauseSwipe : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        // A finger swipes the sheet away once it has dragged it a quarter of its way out, or would have within this
        // many seconds at the speed it lets go with.
        private const float k_SwipeAwayShare = 0.25f;
        private const float k_LookAhead = 0.2f;

        // A finger that rests this long before it lets go has stopped, it swipes with no speed.
        private const float k_RestTime = 0.1f;
        private const float k_SettleDuration = 0.2f;

        [SerializeField] private GameManager m_gameManager;
        [SerializeField] private ScreenManager m_screens;

        private Canvas m_canvas;
        private float m_dragSpeed;
        private float m_lastDragTime;
        private bool m_isSettling;
        private float m_settleTime;
        private float m_settleStart;

        // For tests, which wait until the sheet stands again.
        internal bool IsSettling => m_isSettling;

        private void Awake()
        {
            m_canvas = GetComponent<Canvas>().rootCanvas;
        }

        private void OnDisable()
        {
            m_isSettling = false;
        }

        // The sheet springs back, unless another screen comes meanwhile. Then it leaves from where it is.
        private void Update()
        {
            if (!m_isSettling)
            {
                return;
            }

            if (!m_screens.IsAtRest(gameObject))
            {
                m_isSettling = false;
                return;
            }

            m_settleTime += ScreenTime.Step;
            float time = Mathf.Clamp01(m_settleTime / k_SettleDuration);
            m_screens.PausePanel.Show(Mathf.Lerp(m_settleStart, 1f, Easing.EaseOut(time)));
            m_isSettling = time < 1f;
        }

        // A drag anywhere on the screen moves the sheet, also one that starts on a button, which then does not click.
        public void OnBeginDrag(PointerEventData eventData)
        {
            m_dragSpeed = 0f;
            m_lastDragTime = Time.unscaledTime;
        }

        // The sheet goes down to out of sight but not above its place. A finger also takes over one that springs back.
        public void OnDrag(PointerEventData eventData)
        {
            if (Time.unscaledDeltaTime > 0f)
            {
                m_dragSpeed = -eventData.delta.y / Time.unscaledDeltaTime;
            }

            m_lastDragTime = Time.unscaledTime;
            if (!m_screens.IsAtRest(gameObject))
            {
                return;
            }

            m_isSettling = false;
            SlidingPanel sheet = m_screens.PausePanel;
            float move = eventData.delta.y / m_canvas.scaleFactor / sheet.Way;
            sheet.Show(Mathf.Clamp01(sheet.Shown + move));
        }

        // Let go far or fast enough, the sheet goes on down and the run goes on.
        public void OnEndDrag(PointerEventData eventData)
        {
            if (!m_screens.IsAtRest(gameObject))
            {
                return;
            }

            SlidingPanel sheet = m_screens.PausePanel;
            float speed = Time.unscaledTime - m_lastDragTime < k_RestTime ? Mathf.Max(0f, m_dragSpeed) : 0f;
            float ahead = speed * k_LookAhead / m_canvas.scaleFactor / sheet.Way;
            m_settleStart = sheet.Shown;
            if (1f - m_settleStart + ahead > k_SwipeAwayShare)
            {
                m_gameManager.Continue();
                return;
            }

            m_isSettling = m_settleStart < 1f;
            m_settleTime = 0f;
        }
    }
}
