using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Shows one entry on the page of a collectible: its text, in a logbook under its day.
    /// </summary>
    public class CollectibleEntryText : MonoBehaviour
    {
        [SerializeField] private LocalizedText m_dayText;
        [SerializeField] private LocalizedText m_text;

        public void Show(CollectibleEntry entry)
        {
            m_dayText.gameObject.SetActive(entry.Day > 0);
            m_dayText.ShowNumbers(entry.Day);
            m_text.Show(entry.TextKey);
        }
    }
}
