using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The collectibles, opened from the main menu: a tile for each, kind by kind, with how many of the kind are found,
    /// and the share of them all in the ring next to the title. A tap on a found one opens its page.
    /// </summary>
    public class CollectiblesScreen : MonoBehaviour
    {
        [SerializeField] private GameManager m_gameManager;
        [SerializeField] private ScreenManager m_screens;
        [SerializeField] private CollectiblePageScreen m_page;
        [SerializeField] private CollectibleCatalog m_catalog;
        [SerializeField] private Button m_backButton;
        [SerializeField] private ProgressRing m_ring;
        [Tooltip("The kinds one below the other, with a tile for each collectible.")]
        [SerializeField] private RectTransform m_sections;
        [SerializeField] private LocalizedText m_logbooksText;
        [SerializeField] private LocalizedText m_planetaryDataCardsText;
        [SerializeField] private LocalizedText m_plantsText;

        private CollectibleTile[] m_tiles;

        // For tests, which tap them like a player and read what the screen counts.
        internal CollectibleTile[] Tiles => m_tiles;

        internal Button BackButton => m_backButton;

        internal ProgressRing Ring => m_ring;

        internal LocalizedText PlantsText => m_plantsText;

        private void Awake()
        {
            m_tiles = m_sections.GetComponentsInChildren<CollectibleTile>(true);
        }

        private void OnEnable()
        {
            m_backButton.onClick.AddListener(BackButton_Clicked);
            SaveData saveData = SaveSystem.Data;
            foreach (CollectibleTile tile in m_tiles)
            {
                tile.Clicked += Tile_Clicked;
                string id = tile.Collectible.Id;
                tile.Show(saveData.IsCollectibleFound(id), saveData.IsCollectibleNew(id));
            }

            ShowCount(m_logbooksText, CollectibleKind.Logbook);
            ShowCount(m_planetaryDataCardsText, CollectibleKind.PlanetaryDataCard);
            ShowCount(m_plantsText, CollectibleKind.Plant);
            m_ring.Show((float)m_catalog.CountFound(saveData) / m_catalog.Collectibles.Count);
        }

        private void OnDisable()
        {
            m_backButton.onClick.RemoveListener(BackButton_Clicked);
            foreach (CollectibleTile tile in m_tiles)
            {
                tile.Clicked -= Tile_Clicked;
            }
        }

        // The collectibles leave the state of the game as it is, so going back shows the screen of the
        // state, the main menu.
        private void BackButton_Clicked()
        {
            m_screens.Show(m_gameManager.State);
        }

        // The camera cuts to the collectible, behind the curtain.
        private void Tile_Clicked(CollectibleData collectible)
        {
            m_screens.ChangeBehindCurtain(() =>
            {
                m_page.Show(collectible);
                m_screens.ShowCollectiblePage();
            });
        }

        private void ShowCount(LocalizedText text, CollectibleKind kind)
        {
            text.ShowNumbers(m_catalog.CountFound(kind, SaveSystem.Data), m_catalog.Count(kind));
        }
    }
}
