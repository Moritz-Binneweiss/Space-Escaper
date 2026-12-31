using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The ring next to the title of a screen: filled clockwise from the top as far as the share it shows, which stands
    /// in its middle.
    /// </summary>
    public class ProgressRing : MonoBehaviour
    {
        // Where the round end of the fill sits, the middle of its stroke, as in the mockup.
        private const float k_Radius = 25f;

        [Tooltip("The green part of the ring, filled clockwise from the top.")]
        [SerializeField] private Image m_fill;
        [Tooltip("The round end of the fill at the top.")]
        [SerializeField] private GameObject m_start;
        [Tooltip("The round end of the fill where it stops.")]
        [SerializeField] private RectTransform m_end;
        [SerializeField] private LocalizedText m_shareText;

        // For tests.
        internal string ShareText => m_shareText.Text.text;

        /// <summary>
        /// Shows a share from 0 to 1.
        /// </summary>
        public void Show(float share)
        {
            m_fill.fillAmount = share;
            m_start.SetActive(share > 0f);
            m_end.gameObject.SetActive(share > 0f);
            float angle = share * 2f * Mathf.PI;
            m_end.anchoredPosition = new Vector2(k_Radius * Mathf.Sin(angle), k_Radius * Mathf.Cos(angle));

            // Rounded down, so 100 % means all of them.
            m_shareText.ShowNumbers(Mathf.Floor(share * 100f));
        }
    }
}
