using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The game with the look of 2020.
    /// </summary>
    public class ClassicGameTests : PlayModeTest
    {
        // The Classic Mode has around 250 asteroids in the background, more than half of them far away.
        private const string k_FarModelEnding = "Far";
        private const int k_MinFarModels = 50;

        // Close enough for a collectible on the track from the start, and for the first flight to get there.
        private const int k_MetersToCollectible = 40;

        // The switch in the settings reloads the scene with the look of 2020. Its screens lead through the same game:
        // the hangar without the ships that came later, a run with a pause, a crash and a revive, and in the settings
        // back to today's look. The ship flies as level as it did, whatever it learned since, and finds no collectible.
        [UnityTest]
        public IEnumerator TheClassicModeShowsTheGameOf2020()
        {
            SaveSystem.Data.MetersToCollectible = k_MetersToCollectible;
            yield return LoadGame();
            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            GameManager gameManager = GameManager.Instance;
            yield return Tap(FindScreen<SettingsScreen>().ClassicModeToggle);
            yield return WaitForReload(gameManager);
            Assert.That(ClassicMode.IsOn, Is.True, "The switch does not turn the mode on");
            AssertSaveIsWritten("The mode was not saved");
            Assert.That(Object.FindAnyObjectByType<MainMenuScreen>(FindObjectsInactive.Include), Is.Null,
                "Today's main menu is still there");

            yield return Tap(FindScreen<ClassicMainMenuScreen>().HangarButton);
            yield return WaitForScreens();
            ShopScreen shop = FindScreen<ShopScreen>();
            Assert.That(shop.ShownShip.Family, Is.EqualTo(ShipFamily.Aristocrat));
            yield return Tap(shop.NextFamilyButton);
            Assert.That(shop.ShownShip.Family, Is.EqualTo(ShipFamily.Freeter),
                "The arrow does not lead to the FREETER");
            yield return Tap(shop.NextFamilyButton);
            Assert.That(shop.ShownShip.Family, Is.EqualTo(ShipFamily.Aristocrat), "The arrow leads to a later family");
            yield return Tap(shop.BackButton);
            yield return WaitForScreens();

            gameManager = GameManager.Instance;
            yield return Tap(FindScreen<ClassicMainMenuScreen>().StartButton);
            Assert.That(gameManager.State, Is.EqualTo(GameState.Run), "A tap on the main menu does not start a run");
            Coin[] coins = Object.FindObjectsByType<Coin>();
            Assert.That(coins, Is.Not.Empty, "There is no coin to look at");
            foreach (Coin coin in coins)
            {
                MeshFilter model = coin.GetComponentInChildren<MeshFilter>();
                Assert.That(ClassicMode.Look.FindTrackPiece(model.sharedMesh), Is.Null, "A coin looks like today");
            }

            Assert.That(Object.FindObjectsByType<Collectible>(), Is.Empty, "A collectible is on the track");
            AssertOnlyFarTilesAreLight();

            yield return Tap(FindScreen<ClassicGameMenuScreen>().PauseButton);
            Assert.That(gameManager.State, Is.EqualTo(GameState.Paused));
            yield return Tap(FindScreen<ClassicPauseMenuScreen>().SettingsButton);
            ClassicSettingsScreen settings = FindScreen<ClassicSettingsScreen>();
            Assert.That(settings.ClassicModeButton.gameObject.activeInHierarchy, Is.False,
                "The mode can be switched off during a run, which would end it");
            yield return Tap(settings.BackButton);
            yield return Tap(FindContinueButton());
            Assert.That(gameManager.State, Is.EqualTo(GameState.Run), "The pause does not lead back to the run");

            // Two quick swipes roll the ship of today. The one of 2020 changes lanes and stays level.
            PlayerMotor ship = Object.FindAnyObjectByType<PlayerMotor>();
            Transform body = ship.GetComponentInChildren<ShipTilt>().transform;
            Quaternion levelRotation = body.rotation;
            ship.ChangeLane(-1);
            ship.ChangeLane(-1);
            float startTime = Time.time;
            while (Time.time - startTime < k_LeanTime)
            {
                yield return NextFrame();
                float tilt = Quaternion.Angle(levelRotation, body.rotation);
                Assert.That(tilt, Is.EqualTo(0f).Within(k_AngleTolerance), "The ship leans, turns or rolls");
            }

            Assert.That(ship.transform.position.x, Is.EqualTo(-k_OuterLane).Within(k_LaneTolerance), "The wrong lane");
            AssertOnlyFarTilesAreLight();

            // The crash shook neither the view nor the phone. Until then the view may still swing behind the ship.
            Transform view = Camera.main.transform;
            Quaternion lastView = view.rotation;
            float largestTurn = 0f;
            UnityAction watch = () =>
            {
                float turn = Quaternion.Angle(lastView, view.rotation);
                largestTurn = gameManager.State == GameState.Dead ? Mathf.Max(largestTurn, turn) : 0f;
                lastView = view.rotation;
            };
            Application.onBeforeRender += watch;
            yield return FlyUntilCrash();
            Application.onBeforeRender -= watch;
            Assert.That(largestTurn, Is.LessThan(k_MinShake), "The crash shakes the view");
            Assert.That(Vibrations, Is.Empty, "The phone vibrates");
            Assert.That(SaveSystem.Data.MetersToCollectible, Is.EqualTo(k_MetersToCollectible),
                "The flight brings the next collectible closer");
            yield return Tap(FindScreen<ClassicDeathMenuScreen>().ReviveButton);
            Assert.That(gameManager.State, Is.EqualTo(GameState.Run), "The revive does not lead back to the run");
            AssertOnlyFarTilesAreLight();
            yield return FlyUntilCrash();
            ClassicDeathMenuScreen deathMenu = FindScreen<ClassicDeathMenuScreen>();
            Assert.That(deathMenu.ReviveButton.gameObject.activeInHierarchy, Is.False, "There is a second revive");
            yield return Tap(deathMenu.HomeButton);
            yield return WaitForReload(gameManager);
            Assert.That(ClassicMode.IsOn, Is.True, "The mode ends with the way back to the main menu");

            yield return Tap(FindScreen<ClassicMainMenuScreen>().SettingsButton);
            gameManager = GameManager.Instance;
            yield return Tap(FindScreen<ClassicSettingsScreen>().ClassicModeButton);
            yield return WaitForReload(gameManager);
            Assert.That(ClassicMode.IsOn, Is.False, "The button does not turn the mode off");
            AssertSaveIsWritten("The end of the mode was not saved");
            Assert.That(FindScreen<MainMenuScreen>().gameObject.activeInHierarchy, Is.True);
        }

        // The models of 2020 have far more corners than those of today, so far away lighter ones stand in for them. Up
        // close, and on asteroids larger than their model, that would show.
        private static void AssertOnlyFarTilesAreLight()
        {
            float shipZ = Object.FindAnyObjectByType<PlayerMotor>().transform.position.z;
            int farModels = 0;
            foreach (ClassicTile tile in Object.FindObjectsByType<ClassicTile>())
            {
                // The ship may have moved after the tile looked, so a frame later is in time.
                float distance = tile.transform.position.z - shipZ;
                bool isNear = distance < ClassicTile.k_NearDistance - k_MaxStepPerFrame;
                foreach (MeshFilter model in tile.GetComponentsInChildren<MeshFilter>())
                {
                    if (!model.sharedMesh.name.EndsWith(k_FarModelEnding))
                    {
                        continue;
                    }

                    farModels++;
                    Assert.That(isNear, Is.False, $"{model.sharedMesh.name} is close");
                    Assert.That(model.transform.lossyScale.x, Is.LessThanOrEqualTo(ClassicTile.k_LargestFarScale),
                        $"{model.sharedMesh.name} is too large");
                }
            }

            Assert.That(farModels, Is.GreaterThan(k_MinFarModels), "The full models are too heavy for far away");
        }
    }
}
