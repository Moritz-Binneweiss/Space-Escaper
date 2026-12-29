using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// A run from its start to the crash, and what the player can do on the death screen.
    /// </summary>
    public class RunTests : PlayModeTest
    {
        private const float k_TimeOnDeathScreen = 1f;
        private const float k_MaxTimeToFlyOn = 10f;

        // The death screen comes 0.6 s after the crash, so the explosion shows first.
        private const float k_MinTimeBeforeDeathScreen = 0.5f;
        private const float k_MaxTimeBeforeDeathScreen = 0.8f;

        // The crash shakes the view, but only a little, in degrees from one frame to the next.
        private const float k_MaxShake = 3f;

        // Unity keeps a position that a new one changes by less than about a millionth of it. A drop slows down to its
        // end, so its last step can be that small, and the popup stays as far short of its place, at -248.4 up to
        // 0.00025 units.
        private const float k_RestTolerance = 0.01f;

        // The test reads time and place after the frame of a tap, the score counts that frame
        // too. A frame of flight is a fraction of a unit, and the ship stops short of the full
        // step when it crashes.
        private const float k_DistanceTolerance = 1f;
        private const float k_TimeTolerance = 0.5f;

        // The fresh track after a revive starts at least 35 units ahead of the ship, and
        // obstacles reach at most 3 units back from the start of their tile. So a crash
        // within this distance can only come from the old track.
        private const float k_DistanceAfterRevive = 25f;

        // The streak behind the engine lasts a third of a second. With the longest frame on top the ship flies less
        // than this in that time.
        private const float k_MaxStreakLength = k_FloatingOriginDistance / 2f;

        private readonly Dictionary<Transform, float> m_places = new Dictionary<Transform, float>();
        private readonly List<TileManager> m_tileManagers = new List<TileManager>();
        private readonly List<Transform> m_groups = new List<Transform>();
        private Transform m_ship;
        private Transform m_camera;
        private bool m_hasStreakMovedBack;
        private float m_lastShipPlace;
        private float m_lastCameraPlace;

        // Start, crash and revive through the buttons of the game. The explosion shows first, with the screen of the
        // run still up but taking no more taps, and shakes the camera, which is steady again before the death screen
        // comes. The death screen shows the distance and the time flown and the beaten highscore, whose badge drops in
        // after the screen like the card of the first flight, and the score stands still there. The revive must not
        // crash the ship again: the obstacle that killed it is only destroyed at the end of the frame, and the ship
        // flies on in that same frame. All along, the world moves back to the origin every few units, and nothing on
        // screen may jump.
        [UnityTest]
        public IEnumerator ShipCrashesAndFliesOnAfterRevive()
        {
            yield return LoadGame();

            GameManager gameManager = GameManager.Instance;
            RunScore runScore = Object.FindAnyObjectByType<RunScore>();
            m_ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
            m_camera = Object.FindAnyObjectByType<CameraMotor>().transform;
            FloatingOrigin floatingOrigin = Object.FindAnyObjectByType<FloatingOrigin>();
            Assert.That(floatingOrigin, Is.Not.Null, "No FloatingOrigin in the scene");
            floatingOrigin.Distance = k_FloatingOriginDistance;
            FindTileManagersAndGroups();

            Button startButton = FindScreen<MainMenuScreen>().StartButton;
            Button pauseButton = FindScreen<GameMenuScreen>().PauseButton;
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            Button reviveButton = deathMenu.ReviveButton;
            RectTransform badge = (RectTransform)deathMenu.NewHighscoreBadge.transform;
            RectTransform card = (RectTransform)deathMenu.UnlockedCard.transform;
            Vector2 badgePlace = badge.anchoredPosition;
            Vector2 cardPlace = card.anchoredPosition;

            yield return Tap(startButton);
            Assert.That(gameManager.State, Is.EqualTo(GameState.Run), "Play did not start a run");
            Assert.That(pauseButton.gameObject.activeInHierarchy, Is.True, "No game menu during the run");

            // Straight down the middle lane until the first obstacle.
            float startTime = Time.time;
            WatchFromHere();
            float startPlace = GetPlace(m_ship);
            while (gameManager.State != GameState.Dead)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToCrash), "No crash flying straight");
                AssertNothingJumped();
                yield return NextFrame();
            }

            float crashPlace = GetPlace(m_ship);
            float flightTime = Time.time - startTime;
            TestContext.WriteLine($"Crashed at z = {crashPlace:0.0} after {flightTime:0.0} s, "
                + $"the world moved back {ShiftCount} times");
            Assert.That(deathMenu.gameObject.activeSelf, Is.False, "The death screen comes with the crash");
            Assert.That(pauseButton.gameObject.activeInHierarchy, Is.True, "The screen of the run goes with the crash");
            AssertTapMisses(pauseButton, "The screen of the run takes taps after the crash");
            float crashTime = Time.time;
            float turn = 0f;
            float largestTurn = 0f;
            while (!deathMenu.gameObject.activeSelf)
            {
                Assert.That(Time.time - crashTime, Is.LessThan(k_MaxTimeBeforeDeathScreen), "No death screen");
                Quaternion lastView = m_camera.rotation;
                yield return null;
                turn = Quaternion.Angle(lastView, m_camera.rotation);
                largestTurn = Mathf.Max(largestTurn, turn);
            }

            Assert.That(largestTurn, Is.InRange(k_MinShake, k_MaxShake),
                "The crash does not shake the camera a little");
            Assert.That(turn, Is.LessThan(k_MinShake), "The camera still shakes when the death screen comes");
            Assert.That(Time.time - crashTime, Is.GreaterThan(k_MinTimeBeforeDeathScreen),
                "The death screen comes before the explosion has shown");
            Assert.That(reviveButton.gameObject.activeInHierarchy, Is.True, "No death menu with the revive button");
            AssertDeathIsSaved();
            Assert.That(runScore.Distance, Is.EqualTo(crashPlace - startPlace).Within(k_DistanceTolerance),
                "The distance is not the way the ship flew");
            Assert.That(runScore.FlightTime, Is.EqualTo(flightTime).Within(k_TimeTolerance),
                "The time is not the time the ship flew");
            Assert.That(deathMenu.NewHighscoreBadge.activeSelf, Is.True,
                "The beaten highscore is not on the death screen");
            AssertRunIsCounted(runScore, 1);
            Assert.That(SaveSystem.Data.IsAchievementUnlocked(k_FirstFlightId), Is.True,
                "The first flight did not unlock its achievement");
            Assert.That(deathMenu.UnlockedCard.activeSelf, Is.True,
                "The death screen does not show what the run unlocked");
            Assert.That(deathMenu.UnlockedTitleText.text, Is.EqualTo(FindAchievement(k_FirstFlightId).Title),
                "The card shows another achievement than the first flight");

            // Badge and card drop in after the screen. A frame after it came, they still wait unseen.
            yield return null;
            Assert.That(badge.GetComponent<CanvasGroup>().alpha, Is.EqualTo(0f), "The badge comes with the screen");
            Assert.That(card.GetComponent<CanvasGroup>().alpha, Is.EqualTo(0f), "The card comes with the screen");

            int deathScore = runScore.Score;
            yield return new WaitForSeconds(k_TimeOnDeathScreen);
            Assert.That(runScore.Score, Is.EqualTo(deathScore), "The score counted on after the crash");
            Assert.That(badge.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f), "The badge does not drop in");
            Assert.That(Vector2.Distance(badge.anchoredPosition, badgePlace), Is.LessThan(k_RestTolerance),
                "The badge does not drop into its place");
            Assert.That(card.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f), "The card does not drop in");
            Assert.That(Vector2.Distance(card.anchoredPosition, cardPlace), Is.LessThan(k_RestTolerance),
                "The card does not drop into its place");
            int shiftsBeforeRevive = ShiftCount;
            WatchFromHere();
            yield return Tap(reviveButton);

            float reviveTime = Time.time;
            while (GetPlace(m_ship) < crashPlace + k_DistanceAfterRevive)
            {
                float distance = GetPlace(m_ship) - crashPlace;
                Assert.That(gameManager.State, Is.Not.EqualTo(GameState.Dead),
                    $"Crashed again {distance:0.0} units after the revive");
                Assert.That(Time.time - reviveTime, Is.LessThan(k_MaxTimeToFlyOn), "Did not fly on after the revive");
                AssertNothingJumped();
                yield return NextFrame();
            }

            Assert.That(pauseButton.gameObject.activeInHierarchy, Is.True, "No game menu after the revive");
            Assert.That(ShiftCount, Is.GreaterThan(shiftsBeforeRevive),
                "The world did not move back after the revive");
            Assert.That(m_hasStreakMovedBack, Is.True, "The ship had no streak when the world moved back");
        }

        // A revive while the explosion shows calls the death screen off: the run goes on with its
        // own screen, which takes taps again, and the death screen does not come late.
        [UnityTest]
        public IEnumerator AReviveBeforeTheDeathScreenCallsItOff()
        {
            yield return LoadGame();

            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            yield return StartRun();
            yield return WaitForScreens();
            GameManager.Instance.HandleDeath();
            yield return null;
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Dead));
            GameManager.Instance.RequestRevive();
            AssertAtRest(gameMenu);

            float reviveTime = Time.time;
            while (Time.time - reviveTime < k_MaxTimeBeforeDeathScreen)
            {
                Assert.That(deathMenu.gameObject.activeSelf, Is.False, "The death screen comes after the revive");
                yield return NextFrame();
            }

            AssertAtRest(gameMenu);
        }

        // The first run after the app starts shows how to change lanes, over the place where the ship flies. There it
        // would cover the explosion, so it leaves with the crash.
        [UnityTest]
        public IEnumerator TheSwipeHintLeavesWithTheCrash()
        {
            GameMenuScreen.ResetStaticState();
            yield return LoadGame();

            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            yield return StartRun();
            yield return WaitForScreens();
            Assert.That(gameMenu.SwipeHint.activeSelf, Is.True, "The first run does not show how to change lanes");
            GameManager.Instance.HandleDeath();
            yield return WaitForScreens();
            Assert.That(gameMenu.SwipeHint.activeSelf, Is.False, "The hint stays over the explosion");
        }

        // Play again and the hangar on the death screen reload the scene, like the way back to
        // the main menu, and go on from there right away.
        [UnityTest]
        public IEnumerator DeathScreenStartsANewRunOrOpensTheHangar()
        {
            yield return LoadGame();

            yield return StartRun();
            yield return FlyUntilCrash();
            GameManager crashedRun = GameManager.Instance;
            yield return Tap(FindScreen<DeathMenuScreen>().PlayAgainButton);
            yield return WaitForReload(crashedRun);
            RunScore runScore = Object.FindAnyObjectByType<RunScore>();
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Run), "Play again did not start a run");
            Assert.That(runScore.Coins, Is.EqualTo(0), "The new run started with coins");

            // The test is in the second frame of the new scene now. Both bring the time of loading it as
            // Time.deltaTime, so the run must not have counted anything yet.
            Assert.That(runScore.FlightTime, Is.Zero, "The new run counted the time of loading the scene");
            Assert.That(runScore.Distance, Is.Zero, "The new run started on the way");
            Assert.That(FindScreen<GameMenuScreen>().PauseButton.gameObject.activeInHierarchy, Is.True,
                "No game menu in the new run");

            yield return FlyUntilCrash();
            AssertRunIsCounted(Object.FindAnyObjectByType<RunScore>(), 2);
            Assert.That(FindScreen<DeathMenuScreen>().UnlockedCard.activeSelf, Is.False,
                "The second run shows what the first unlocked");
            crashedRun = GameManager.Instance;
            yield return Tap(FindScreen<DeathMenuScreen>().HangarButton);
            yield return WaitForReload(crashedRun);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Hangar), "The hangar did not open");
        }

        // A death writes coins and highscore right away, here into the test folder.
        private void AssertDeathIsSaved()
        {
            Assert.That(SaveSystem.Data.Highscore, Is.GreaterThan(0), "The death did not record the score");
            AssertSaveIsWritten("The death was not saved");
        }

        // What the achievements count after the crash of a run in the starter ship, the runs before counted too. The
        // test always flies straight into the first obstacle, so every run is about as long.
        private static void AssertRunIsCounted(RunScore runScore, int runs)
        {
            SaveData saveData = SaveSystem.Data;
            Assert.That(saveData.Flights, Is.EqualTo(runs), "The flights are not counted");
            Assert.That(saveData.FlightsInBoughtShips, Is.Zero, "The starter ship counted as bought");
            Assert.That(saveData.Crashes, Is.EqualTo(runs), "The crashes are not counted");
            Assert.That(saveData.LongestRun, Is.GreaterThanOrEqualTo(runScore.Distance),
                "The distance of the run is not counted");
            if (runs == 1)
            {
                Assert.That(saveData.LongestRun, Is.EqualTo(runScore.Distance), "The longest run is not this one");
                Assert.That(saveData.CoinsCollected, Is.EqualTo(runScore.Coins), "The coins are not counted");
            }
        }

        // The groups of the scene are the empty objects at the origin, apart from the tiles.
        private void FindTileManagersAndGroups()
        {
            m_tileManagers.Clear();
            m_groups.Clear();
            List<GameObject> tiles = new List<GameObject>();
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (GameObject root in roots)
            {
                foreach (TileManager tileManager in root.GetComponentsInChildren<TileManager>())
                {
                    m_tileManagers.Add(tileManager);
                    tiles.AddRange(tileManager.Tiles);
                }
            }

            foreach (GameObject root in roots)
            {
                if (root.GetComponentCount() == 1 && !tiles.Contains(root))
                {
                    m_groups.Add(root.transform);
                }
            }
        }

        // The next check compares with this frame.
        private void WatchFromHere()
        {
            m_lastShipPlace = GetPlace(m_ship);
            m_lastCameraPlace = GetPlace(m_camera);
        }

        // Once per frame. The ship stays near the origin, and everything else moves back
        // along with it, so nothing on screen jumps.
        private void AssertNothingJumped()
        {
            Assert.That(m_ship.position.z, Is.LessThan(k_FloatingOriginDistance + k_MaxStepPerFrame),
                "The world did not move back");

            float shipPlace = GetPlace(m_ship);
            float cameraPlace = GetPlace(m_camera);
            Assert.That(shipPlace - m_lastShipPlace, Is.InRange(0f, k_MaxStepPerFrame), "The ship jumped");
            Assert.That(Mathf.Abs(cameraPlace - m_lastCameraPlace), Is.LessThan(k_MaxStepPerFrame),
                "The camera jumped");
            m_lastShipPlace = shipPlace;
            m_lastCameraPlace = cameraPlace;

            foreach (TileManager tileManager in m_tileManagers)
            {
                AssertTilesLineUp(tileManager);
            }

            AssertWorldKeepsItsPlace();
            AssertStreakStaysBehindTheShip();
        }

        // The streak of the engine keeps points of its own in world space. Left where they were when the world moves
        // back, or moved twice, they draw a line across the whole screen.
        private void AssertStreakStaysBehindTheShip()
        {
            foreach (TrailRenderer streak in m_ship.GetComponentsInChildren<TrailRenderer>())
            {
                Vector3[] points = new Vector3[streak.positionCount];
                streak.GetPositions(points);
                foreach (Vector3 point in points)
                {
                    float length = streak.transform.position.z - point.z;
                    Assert.That(length, Is.InRange(-k_PlaceTolerance, k_MaxStreakLength), "The streak jumped");
                }

                m_hasStreakMovedBack |= ShiftCount > 0 && points.Length > 1;
            }
        }

        // A tile manager spawns its tiles end to end, the next one where the last one ends.
        // A spawn point the floating origin left behind would open a gap, and the track would
        // not be extended until the ship has flown that far.
        private static void AssertTilesLineUp(TileManager tileManager)
        {
            IReadOnlyList<GameObject> tiles = tileManager.Tiles;
            float tileLength = tiles[1].transform.position.z - tiles[0].transform.position.z;
            for (int i = 2; i < tiles.Count; i++)
            {
                float gap = tiles[i].transform.position.z - tiles[i - 1].transform.position.z;
                Assert.That(gap, Is.EqualTo(tileLength).Within(k_PlaceTolerance),
                    $"The tiles of {tileManager.name} do not line up");
            }

            float nextGap = tileManager.NextSpawnZ - tiles[tiles.Count - 1].transform.position.z;
            Assert.That(nextGap, Is.EqualTo(tileLength).Within(k_PlaceTolerance),
                $"The next tile of {tileManager.name} would not start where the last one ends");
        }

        // Everything but the ship and the camera stands still, so its place stays the same
        // however often the world moves back. The groups stay at the origin while their
        // children move: if a group moved, the ship and the camera inside would build up
        // local positions as large as the distance flown, and lose the precision again.
        private void AssertWorldKeepsItsPlace()
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out Canvas _))
                {
                    continue;
                }

                if (!m_groups.Contains(root.transform))
                {
                    AssertKeepsItsPlace(root.transform);
                    continue;
                }

                Assert.That(root.transform.position, Is.EqualTo(Vector3.zero), $"{root.name} left the origin");
                foreach (Transform child in root.transform)
                {
                    if (child != m_ship && child != m_camera)
                    {
                        AssertKeepsItsPlace(child);
                    }
                }
            }
        }

        private void AssertKeepsItsPlace(Transform target)
        {
            float place = GetPlace(target);
            if (m_places.TryGetValue(target, out float firstPlace))
            {
                Assert.That(place, Is.EqualTo(firstPlace).Within(k_PlaceTolerance), $"{GetPath(target)} moved");
            }
            else
            {
                m_places.Add(target, place);
            }
        }

        private static string GetPath(Transform transform)
        {
            string path = transform.name;
            for (Transform parent = transform.parent; parent != null; parent = parent.parent)
            {
                path = parent.name + "/" + path;
            }

            return path;
        }
    }
}
