using System;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The place of one collectible on the screen of the collectibles. It shows a lock until the collectible is found
    /// and its picture from then on, with NEW until the player has opened its page.
    /// </summary>
    public class CollectibleTile : MonoBehaviour
    {
        [SerializeField] private CollectibleData m_collectible;
        [Tooltip("Takes taps only once the collectible is found.")]
        [SerializeField] private Button m_button;
        [SerializeField] private Image m_picture;
        [SerializeField] private GameObject m_lock;
        [SerializeField] private GameObject m_newChip;

        public CollectibleData Collectible => m_collectible;

        // For tests, which tap it like a player and look at what it shows.
        internal Button Button => m_button;

        internal Image Picture => m_picture;

        internal GameObject Lock => m_lock;

        internal GameObject NewChip => m_newChip;

        public event Action<CollectibleData> Clicked;

        private void OnEnable()
        {
            m_button.onClick.AddListener(OnClicked);
        }

        private void OnDisable()
        {
            m_button.onClick.RemoveListener(OnClicked);
        }

        public void Show(bool isFound, bool isNew)
        {
            m_picture.sprite = m_collectible.Picture;
            m_picture.gameObject.SetActive(isFound);
            m_lock.SetActive(!isFound);
            m_newChip.SetActive(isNew);
            m_button.interactable = isFound;
        }

        private void OnClicked()
        {
            Clicked?.Invoke(m_collectible);
        }
    }
}
