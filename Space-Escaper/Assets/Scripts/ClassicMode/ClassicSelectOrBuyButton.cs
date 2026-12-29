using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The button over the ship in the hangar of 2020: a picture each for a ship to buy, Select and Selected. Only the
    /// price is a text, as today's differ from the ones of then.
    /// </summary>
    public class ClassicSelectOrBuyButton : SelectOrBuyLook
    {
        private const string k_NumberFormat = "{0}";

        [SerializeField] private Image m_image;
        [SerializeField] private Sprite m_priceSprite;
        [SerializeField] private Sprite m_selectSprite;
        [SerializeField] private Sprite m_selectedSprite;
        [Tooltip("The number and the coin next to it.")]
        [SerializeField] private GameObject m_price;
        [SerializeField] private TMP_Text m_priceText;

        public override void ShowPrice(int price, bool canAfford)
        {
            m_priceText.SetText(k_NumberFormat, price);
            Show(m_priceSprite, true);
        }

        public override void ShowSelect()
        {
            Show(m_selectSprite, false);
        }

        public override void ShowSelected()
        {
            Show(m_selectedSprite, false);
        }

        private void Show(Sprite sprite, bool hasPrice)
        {
            m_image.sprite = sprite;
            m_price.SetActive(hasPrice);
        }
    }
}
