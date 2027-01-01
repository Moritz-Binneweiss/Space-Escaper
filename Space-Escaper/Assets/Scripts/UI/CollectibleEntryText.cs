using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Shows one entry on the page of a collectible: its text, under a heading if it has one.
    /// </summary>
    public class CollectibleEntryText : MonoBehaviour
    {
        [SerializeField] private LocalizedText m_headingText;
        [SerializeField] private LocalizedText m_text;

        public void Show(CollectibleEntry entry)
        {
            m_headingText.gameObject.SetActive(!string.IsNullOrEmpty(entry.HeadingKey));
            m_headingText.Show(entry.HeadingKey);
            m_text.Show(entry.TextKey);
        }
    }
}
