using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The look of the button that buys or flies the ship shown in the hangar, today's or the one of the Classic Mode.
    /// </summary>
    public abstract class SelectOrBuyLook : MonoBehaviour
    {
        /// <summary>
        /// A ship to buy.
        /// </summary>
        public abstract void ShowPrice(int price, bool canAfford);

        /// <summary>
        /// A ship that is owned.
        /// </summary>
        public abstract void ShowSelect();

        /// <summary>
        /// The ship being flown.
        /// </summary>
        public abstract void ShowSelected();
    }
}
