using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A part of what the page of a collectible tells: an entry of a logbook under its heading, or what there is to
    /// tell about a card or a plant.
    /// </summary>
    [Serializable]
    public struct CollectibleEntry
    {
        [Tooltip("The key of the heading in the files of the languages, empty for none.")]
        [SerializeField] private string m_headingKey;
        [Tooltip("The key of the text in the files of the languages.")]
        [SerializeField] private string m_textKey;

        public string HeadingKey => m_headingKey;

        public string TextKey => m_textKey;
    }
}
