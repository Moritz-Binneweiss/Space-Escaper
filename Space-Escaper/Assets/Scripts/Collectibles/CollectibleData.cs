using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// What the game knows about one collectible. One asset per collectible, all of them listed in the
    /// <see cref="CollectibleCatalog"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "CollectibleData", menuName = "Space Escaper/Collectible Data")]
    public class CollectibleData : ScriptableObject
    {
        [Tooltip("The save stores the collectible under this ID. Changing it loses it in existing saves.")]
        [SerializeField] private string m_id;
        [Tooltip("Its name in capitals, the same in every language. Cards and logbooks have it on their model too.")]
        [SerializeField] private string m_title;
        [SerializeField] private CollectibleKind m_kind;
        [Tooltip("Stands next to its name, the same for all of its kind.")]
        [SerializeField] private Sprite m_icon;
        [Tooltip("Only what one sees of it. What lets the ship collect it comes with the track.")]
        [SerializeField] private GameObject m_model;
        [Tooltip("Its model on its tile on the screen of the collectibles.")]
        [SerializeField] private Sprite m_picture;
        [Tooltip("What its page tells, from top to bottom. A logbook has several entries, each under its day.")]
        [SerializeField] private CollectibleEntry[] m_entries;

        public string Id => m_id;
        public string Title => m_title;
        public CollectibleKind Kind => m_kind;
        public Sprite Icon => m_icon;
        public GameObject Model => m_model;
        public Sprite Picture => m_picture;
        public IReadOnlyList<CollectibleEntry> Entries => m_entries;
    }
}
