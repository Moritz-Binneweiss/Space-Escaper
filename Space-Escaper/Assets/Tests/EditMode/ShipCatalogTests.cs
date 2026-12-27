using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    public class ShipCatalogTests
    {
        private const string k_CatalogPath = "Assets/Data/Ships/ShipCatalog.asset";

        // Between hull and stripes, in the channel where they differ most.
        private const float k_MinPaintDifference = 0.2f;

        // Under the middle of a ship. There lies the pad, and the stand of the hangar holds the ships over its platform
        // at just this height.
        private const float k_GroundHeight = -0.394f;
        private const float k_GroundTolerance = 0.005f;

        private ShipCatalog m_catalog;

        [SetUp]
        public void LoadCatalog()
        {
            m_catalog = AssetDatabase.LoadAssetAtPath<ShipCatalog>(k_CatalogPath);
        }

        [Test]
        public void CatalogListsEveryShipOnce()
        {
            string[] shipAssets = AssetDatabase.FindAssets("t:" + nameof(ShipData), new[] { "Assets" });
            HashSet<ShipData> listedShips = new HashSet<ShipData>(m_catalog.Ships);

            Assert.That(m_catalog.Ships, Has.None.Null);
            Assert.That(listedShips.Count, Is.EqualTo(m_catalog.Ships.Count), "A ship is listed twice.");
            Assert.That(listedShips.Count, Is.EqualTo(shipAssets.Length), "A ship asset is missing in the catalog.");
        }

        [Test]
        public void StarterShipIsListedAndFree()
        {
            Assert.That(m_catalog.Ships, Has.Member(m_catalog.StarterShip));
            Assert.That(m_catalog.StarterShip.Price, Is.EqualTo(0));
        }

        [Test]
        public void EveryOtherShipHasAPrice()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                if (ship == m_catalog.StarterShip)
                {
                    continue;
                }

                Assert.That(ship.Price, Is.GreaterThan(0), ship.name);
            }
        }

        // The save stores ships by ID, so an empty or doubled ID loses ships.
        [Test]
        public void ShipIdsAreSetAndUnique()
        {
            List<string> ids = m_catalog.GetShipIds();

            Assert.That(ids, Has.None.Null.And.None.Empty);
            Assert.That(ids, Is.Unique);
        }

        [Test]
        public void FindShipFindsEveryShipById()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                Assert.That(m_catalog.FindShip(ship.Id), Is.SameAs(ship), ship.name);
            }

            Assert.That(m_catalog.FindShip("NoSuchShip"), Is.Null);
        }

        [Test]
        public void EveryShipHasModelAndHangarScale()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                Vector3 hangarScale = ship.HangarScale;

                Assert.That(ship.Model, Is.Not.Null, ship.name);
                Assert.That(ship.Model.GetComponentInChildren<Renderer>(), Is.Not.Null, ship.name);
                Assert.That(hangarScale.x * hangarScale.y * hangarScale.z, Is.GreaterThan(0f), ship.name);
            }
        }

        // One flame per nozzle, each with its fire. The main ones leave a streak, the bar of the ARISTOCRAT does not.
        [Test]
        public void EveryShipHasEngineFlame()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                Assert.That(ship.EngineFlame, Is.Not.Null, ship.name);
                EngineFlame[] flames = ship.EngineFlame.GetComponentsInChildren<EngineFlame>();
                Assert.That(flames, Has.Some.Matches<EngineFlame>(flame => flame.Streak != null), ship.name);
                foreach (EngineFlame flame in flames)
                {
                    Assert.That(flame.Fire, Is.Not.Null, ship.name);
                }
            }
        }

        // Every ship stands on the same ground, so it fits both the pad and the platform of the hangar.
        [Test]
        public void EveryShipStandsOnTheGround()
        {
            foreach (ShipData ship in m_catalog.Ships)
            {
                LandingGear landingGear = ship.Model.GetComponent<LandingGear>();
                Assert.That(landingGear, Is.Not.Null, ship.name + " has no legs.");

                Transform legs = landingGear.Legs;
                float ground = legs.GetComponent<MeshFilter>().sharedMesh.bounds.min.y;

                Assert.That(legs.gameObject.activeSelf, Is.True, ship.name + " has its legs in.");
                Assert.That(legs.localPosition, Is.EqualTo(Vector3.zero), ship.name + " has its legs in.");
                Assert.That(landingGear.Shadow.activeSelf, Is.True, ship.name + " casts no shadow.");
                Assert.That(ground, Is.EqualTo(k_GroundHeight).Within(k_GroundTolerance),
                    ship.name + " does not stand on the ground.");
            }
        }

        // The wreck after a crash has the paint of the ship. Stripes like the hull would not show on it, and two ships
        // with the same paint are most likely a copy that kept its colors.
        [Test]
        public void EveryShipHasPaintOfItsOwn()
        {
            HashSet<(Color, Color)> paints = new HashSet<(Color, Color)>();
            foreach (ShipData ship in m_catalog.Ships)
            {
                Color difference = ship.HullColor - ship.StripeColor;
                float largest = Mathf.Max(Mathf.Abs(difference.r), Mathf.Abs(difference.g), Mathf.Abs(difference.b));

                Assert.That(ship.HullColor.a, Is.EqualTo(1f), ship.name);
                Assert.That(ship.StripeColor.a, Is.EqualTo(1f), ship.name);
                Assert.That(largest, Is.GreaterThan(k_MinPaintDifference), ship.name + " hides its stripes.");
                Assert.That(paints.Add((ship.HullColor, ship.StripeColor)), Is.True,
                    ship.name + " has the paint of another ship.");
            }
        }

        [Test]
        public void EveryFamilyHasATornWingOfItsOwn()
        {
            HashSet<Mesh> wings = new HashSet<Mesh>();
            foreach (ShipFamily family in System.Enum.GetValues(typeof(ShipFamily)))
            {
                Mesh wing = m_catalog.GetFirstShipOfFamily(family).TornWing;

                Assert.That(wing, Is.Not.Null, family.ToString());
                Assert.That(wings.Add(wing), Is.True, family + " has the wing of another family.");
            }

            foreach (ShipData ship in m_catalog.Ships)
            {
                ShipData firstShip = m_catalog.GetFirstShipOfFamily(ship.Family);
                Assert.That(ship.TornWing, Is.SameAs(firstShip.TornWing), ship.name);
            }
        }

        [Test]
        public void EveryFamilyHasShips()
        {
            foreach (ShipFamily family in System.Enum.GetValues(typeof(ShipFamily)))
            {
                ShipData firstShip = m_catalog.GetFirstShipOfFamily(family);

                Assert.That(firstShip, Is.Not.Null, family.ToString());
                Assert.That(firstShip.Family, Is.EqualTo(family));
            }
        }

        // The sign in the hangar. The save and the files know the ships under other names, so only this shows a typo.
        [TestCase(ShipFamily.Aristocrat, "ARISTOCRAT")]
        [TestCase(ShipFamily.Freeter, "FREETER")]
        [TestCase(ShipFamily.Vagor, "VAGOR")]
        [TestCase(ShipFamily.Ftr500, "FTR 500")]
        public void EveryFamilyHasItsNameInTheHangar(ShipFamily family, string displayName)
        {
            Assert.That(family.GetDisplayName(), Is.EqualTo(displayName));
        }
    }
}
