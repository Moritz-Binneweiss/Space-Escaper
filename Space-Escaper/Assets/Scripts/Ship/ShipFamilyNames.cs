namespace SpaceEscaper
{
    /// <summary>
    /// What the ship families are called in the hangar, in every language.
    /// </summary>
    public static class ShipFamilyNames
    {
        private const string k_Ftr500 = "FTR 500";

        /// <summary>
        /// The name above the skin buttons. A family can only have a space here, not in the code.
        /// </summary>
        public static string GetDisplayName(this ShipFamily family)
        {
            return family == ShipFamily.Ftr500 ? k_Ftr500 : family.ToString().ToUpperInvariant();
        }
    }
}
