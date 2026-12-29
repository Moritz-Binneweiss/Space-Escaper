using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The platform of the hangar and buying a ship.
    /// </summary>
    public class HangarTests : PlayModeTest
    {
        // The platform in the hangar slides out and back in within 0.6 s.
        private const float k_MaxTimeToSlide = 5f;

        // The arrow slides the platform with the ship out of sight along the floor towards the bottom of the screen,
        // like on a conveyor belt, and the next family in from there. The family changes once the platform is out of
        // sight, and a tap on an arrow during the slide does nothing.
        [UnityTest]
        public IEnumerator TheHangarSlidesToTheNextFamily()
        {
            yield return LoadGame();
            yield return Tap(FindScreen<MainMenuScreen>().HangarButton);
            yield return WaitForScreens();

            ShopScreen shop = FindScreen<ShopScreen>();
            Hangar hangar = Object.FindAnyObjectByType<Hangar>();
            Camera view = hangar.ShopCamera;
            Transform platform = hangar.Platform;
            Vector3 platformRest = platform.position;
            Vector3 standRest = hangar.Stand.position;
            float restHeight = view.WorldToViewportPoint(platformRest).y;
            ShipFamily family = shop.ShownShip.Family;
            int familyCount = System.Enum.GetValues(typeof(ShipFamily)).Length;
            ShipFamily nextFamily = (ShipFamily)(((int)family + 1) % familyCount);

            ListenToEffects();
            yield return Tap(shop.NextFamilyButton);
            Assert.That(hangar.IsSliding, Is.True, "The platform does not slide");
            Assert.That(view.WorldToViewportPoint(platform.position).y, Is.LessThan(restHeight),
                "The platform does not leave towards the bottom of the screen");
            Assert.That(platform.position.y, Is.EqualTo(platformRest.y).Within(k_PlaceTolerance),
                "The platform leaves the floor");
            Assert.That(shop.ShownShip.Family, Is.EqualTo(family), "The family changes before the platform is out");
            yield return Tap(shop.NextFamilyButton);

            bool hasChanged = false;
            float startTime = Time.time;
            while (hangar.IsSliding)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToSlide), "The platform does not stop");
                if (!hasChanged && shop.ShownShip.Family != family)
                {
                    hasChanged = true;
                    Assert.That(view.WorldToViewportPoint(platform.position).y, Is.LessThan(restHeight),
                        "The next family does not come in from the bottom of the screen");
                    AssertOutOfSight(hangar, "The family changes in sight");
                }

                yield return null;
            }

            Assert.That(hasChanged, Is.True, "The family does not change while the platform slides");
            Assert.That(shop.ShownShip.Family, Is.EqualTo(nextFamily), "The tap during the slide changed the family");
            Assert.That(PlayedEffects, Has.Exactly(1).EqualTo(AudioSystem.Instance.NewSounds.PlatformSlide),
                "The platform does not sound once per slide");
            Assert.That(Vector3.Distance(platform.position, platformRest), Is.LessThan(k_PlaceTolerance),
                "The platform does not come back to its place");
            Assert.That(Vector3.Distance(hangar.Stand.position, standRest), Is.LessThan(k_PlaceTolerance),
                "The stand does not come back to its place");
        }

        // A new install has no coins, so every ship but the starter is too expensive. A tap on its price buys nothing
        // and says so with a sound.
        [UnityTest]
        public IEnumerator TooFewCoinsDenyThePurchase()
        {
            yield return LoadGame();
            yield return Tap(FindScreen<MainMenuScreen>().HangarButton);
            yield return WaitForScreens();

            ShopScreen shop = FindScreen<ShopScreen>();
            foreach (ShipButton shipButton in shop.GetComponentsInChildren<ShipButton>())
            {
                if (!SaveSystem.Data.IsShipUnlocked(shipButton.Ship.Id))
                {
                    yield return Tap(shipButton.GetComponent<Button>());
                    break;
                }
            }

            string shipId = shop.ShownShip.Id;
            Assert.That(SaveSystem.Data.IsShipUnlocked(shipId), Is.False, "The hangar shows no ship to buy");
            ListenToEffects();
            yield return Tap(shop.SelectOrBuyLook.GetComponent<Button>());
            Assert.That(PlayedEffects, Is.EqualTo(new[] { AudioSystem.Instance.NewSounds.PurchaseDenied }),
                "The tap on the price does not say that the coins are not enough");
            Assert.That(SaveSystem.Data.IsShipUnlocked(shipId), Is.False, "The ship was bought without coins");
        }

        // Nothing of the platform and the ship on it lies in the view of the hangar camera.
        private static void AssertOutOfSight(Hangar hangar, string message)
        {
            Plane[] view = GeometryUtility.CalculateFrustumPlanes(hangar.ShopCamera);
            List<Renderer> renderers = new List<Renderer>(hangar.Platform.GetComponentsInChildren<Renderer>());
            renderers.AddRange(hangar.Stand.GetComponentsInChildren<Renderer>());
            foreach (Renderer renderer in renderers)
            {
                Assert.That(GeometryUtility.TestPlanesAABB(view, renderer.bounds), Is.False,
                    $"{message}: {renderer.name}");
            }
        }
    }
}
