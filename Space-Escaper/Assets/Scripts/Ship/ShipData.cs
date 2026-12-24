using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// What the game knows about one ship. One asset per ship, all of them listed
    /// in the <see cref="ShipCatalog"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "ShipData", menuName = "Space Escaper/Ship Data")]
    public class ShipData : ScriptableObject
    {
        [Tooltip("The save stores the ship under this ID. Changing it loses the ship in existing saves.")]
        [SerializeField] private string m_id;
        [SerializeField] private ShipFamily m_family;
        [Tooltip("Coins it costs in the hangar. 0 for the starter ship.")]
        [SerializeField] private int m_price;
        [Tooltip("Placed on the flown ship as it is, offset and scale included.")]
        [SerializeField] private GameObject m_model;
        [Tooltip("Scale of the model on its stand in the hangar.")]
        [SerializeField] private Vector3 m_hangarScale = Vector3.one;
        [Tooltip("Placed next to the model, burns while the ship flies. Shared by the skins of a family.")]
        [SerializeField] private GameObject m_engineFlame;
        [Tooltip("Paint of the hull on the wreck after a crash.")]
        [SerializeField] private Color m_hullColor = Color.white;
        [Tooltip("Paint of the stripes on the wreck.")]
        [SerializeField] private Color m_stripeColor = Color.gray;
        [Tooltip("Both wings on the wreck look like this. Shared by the skins of a family.")]
        [SerializeField] private Mesh m_tornWing;

        public string Id => m_id;
        public ShipFamily Family => m_family;
        public int Price => m_price;
        public GameObject Model => m_model;
        public Vector3 HangarScale => m_hangarScale;
        public GameObject EngineFlame => m_engineFlame;
        public Color HullColor => m_hullColor;
        public Color StripeColor => m_stripeColor;
        public Mesh TornWing => m_tornWing;
    }
}
