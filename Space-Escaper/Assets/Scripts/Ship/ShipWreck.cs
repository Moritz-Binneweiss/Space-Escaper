using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Makes the wreck in an explosion the one of the ship that crashed: with its paint on the torn pieces and with the
    /// wings of its family. The fire is the same for every ship.
    /// </summary>
    public class ShipWreck : MonoBehaviour
    {
        private const string k_HullColorProperty = "_HullColor";
        private const string k_StripeColorProperty = "_StripeColor";

        [Tooltip("Everything with paint on it, the wings too.")]
        [SerializeField] private ParticleSystemRenderer[] m_paintedPieces;
        [SerializeField] private ParticleSystemRenderer m_wings;

        public void ShowShip(ShipData ship)
        {
            // Without a property block every crash would leave its own copies of the material behind.
            MaterialPropertyBlock paint = new MaterialPropertyBlock();
            paint.SetColor(k_HullColorProperty, ship.HullColor);
            paint.SetColor(k_StripeColorProperty, ship.StripeColor);
            foreach (ParticleSystemRenderer piece in m_paintedPieces)
            {
                piece.SetPropertyBlock(paint);
            }

            m_wings.mesh = ship.TornWing;
        }
    }
}
