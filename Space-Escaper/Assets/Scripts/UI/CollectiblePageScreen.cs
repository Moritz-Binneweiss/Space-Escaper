using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The page of one collectible, opened from its tile: above the collectible itself in front of the stars, to turn
    /// with a finger, below its name and what there is to tell about it.
    /// </summary>
    public class CollectiblePageScreen : MonoBehaviour
    {
        private const string k_LogbookKey = "collectibles.logbook";
        private const string k_PlanetaryDataCardKey = "collectibles.planetaryDataCard";
        private const string k_PlantKey = "collectibles.plant";

        [SerializeField] private ScreenManager m_screens;
        [SerializeField] private CollectibleView m_view;
        [SerializeField] private Button m_backButton;
        [SerializeField] private Image m_kindIcon;
        [SerializeField] private LocalizedText m_kindText;
        [SerializeField] private TMP_Text m_titleText;
        [Tooltip("The column of entries. It scrolls if it is longer than the page.")]
        [SerializeField] private RectTransform m_content;
        [Tooltip("As many as the longest logbook has. A page switches off those it does not need.")]
        [SerializeField] private CollectibleEntryText[] m_entries;

        // For tests, which tap it like a player and read the page.
        internal Button BackButton => m_backButton;

        internal CollectibleView View => m_view;

        internal TMP_Text TitleText => m_titleText;

        internal RectTransform Content => m_content;

        internal IReadOnlyList<CollectibleEntryText> Entries => m_entries;

        private void OnEnable()
        {
            m_backButton.onClick.AddListener(BackButton_Clicked);
            m_content.anchoredPosition = Vector2.zero;
            m_view.Open();
        }

        private void OnDisable()
        {
            m_backButton.onClick.RemoveListener(BackButton_Clicked);

            // With the scene the cameras go first.
            if (m_view != null)
            {
                m_view.Close();
            }
        }

        /// <summary>
        /// Makes it the page of this collectible, which is no longer new then.
        /// </summary>
        public void Show(CollectibleData collectible)
        {
            ShowTexts(collectible);
            m_view.Show(collectible.Model);
            SaveSystem.Data.ViewCollectible(collectible.Id);
            SaveSystem.Save();
        }

        // Internal for tests, which lay out the page of every collectible.
        internal void ShowTexts(CollectibleData collectible)
        {
            m_kindIcon.sprite = collectible.Icon;
            m_kindText.Show(GetKindKey(collectible.Kind));
            m_titleText.SetText(collectible.Title);
            IReadOnlyList<CollectibleEntry> entries = collectible.Entries;
            for (int i = 0; i < m_entries.Length; i++)
            {
                m_entries[i].gameObject.SetActive(i < entries.Count);
                if (i < entries.Count)
                {
                    m_entries[i].Show(entries[i]);
                }
            }
        }

        private void BackButton_Clicked()
        {
            m_screens.ChangeBehindCurtain(m_screens.ShowCollectibles);
        }

        private static string GetKindKey(CollectibleKind kind)
        {
            switch (kind)
            {
                case CollectibleKind.Logbook:
                    return k_LogbookKey;

                case CollectibleKind.PlanetaryDataCard:
                    return k_PlanetaryDataCardKey;

                default:
                    return k_PlantKey;
            }
        }
    }
}
