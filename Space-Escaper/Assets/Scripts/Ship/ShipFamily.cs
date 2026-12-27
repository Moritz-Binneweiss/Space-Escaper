namespace SpaceEscaper
{
    /// <summary>
    /// The ship families of the hangar, each with its own skins.
    /// </summary>
    /// <remarks>
    /// The order is the order in the hangar, and the shop has one group of skin
    /// buttons per family in the same order. The ships store the number of their family,
    /// so a family in between moves the ones behind it.
    /// </remarks>
    public enum ShipFamily
    {
        Aristocrat,
        Freeter,
        Vagor,
        Ftr500,
    }
}
