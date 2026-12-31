using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A part of what the page of a collectible tells: an entry of a logbook under its day, or all there is to tell
    /// about a card or a plant.
    /// </summary>
    [Serializable]
    public struct CollectibleEntry
    {
        [Tooltip("The day of an entry in a logbook, 0 for none.")]
        [SerializeField] private int m_day;
        [Tooltip("The key of the text in the files of the languages.")]
        [SerializeField] private string m_textKey;

        public int Day => m_day;

        public string TextKey => m_textKey;
    }
}
