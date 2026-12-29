using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// What the ship does on its flight: launch, lane changes, roll and wreck.
    /// </summary>
    public class ShipTests : PlayModeTest
    {
        // The engine fades in under the launch for 1.2 s, and in and out around a pause within 0.1 s.
        private const float k_MinTimeOfLaunch = 1f;
        private const float k_MaxTimeToFade = 5f;
        private const float k_MaxTimeToFold = 2f;

        // Not the starter ship, as the explosion has the wings of its family by itself.
        private const string k_OtherShipId = "VagorSkin2";
        private const string k_HullColorProperty = "_HullColor";

        // The ship crashes into an obstacle this far ahead about a second after the start.
        private const string k_ObstacleTag = "Obstacle";
        private const float k_ObstacleDistance = 15f;

        // A lane change leans the ship by about 18.5 degrees, never by more than 20, and turns its nose there by about
        // 9, only a little. After a second it is straight again.
        private const float k_MinLean = 15f;
        private const float k_MaxLean = 20f;
        private const float k_MinTurn = 4f;
        private const float k_MaxTurn = 12f;
        private const float k_LevelTolerance = 1f;

        // Two swipes to the same side within 0.35 s make the ship roll. The frames of that test all take the same time,
        // as in a long one the ship could get more than half the way around.
        private const float k_QuickSwipes = 0.2f;
        private const float k_SlowSwipes = 0.6f;
        private const float k_FullTurn = 360f;
        private const int k_RollFrameRate = 60;

        // Input that comes after one frame arrives in the next.
        private const int k_FramesToArrive = 3;

        // A phone of 9:20, and how long the camera takes from the menu to its place behind the ship, in seconds.
        private const float k_NarrowAspect = 0.45f;
        private const float k_SwingTime = 7f;

        private float m_rolledAngle;

        // The wreck in the explosion has the paint and the wings of the ship that crashed. An obstacle in the way of
        // the ship saves the flight to the first one on the track.
        [UnityTest]
        public IEnumerator TheWreckIsTheOneOfTheFlownShip()
        {
            SaveSystem.Data.SelectShip(k_OtherShipId);
            yield return LoadGame();

            PlayerShip playerShip = Object.FindAnyObjectByType<PlayerShip>();
            Assert.That(playerShip.Ship.Id, Is.EqualTo(k_OtherShipId), "The ship of the save does not fly");
            yield return StartRun();
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obstacle.tag = k_ObstacleTag;
            obstacle.transform.position = playerShip.transform.position + Vector3.forward * k_ObstacleDistance;
            yield return FlyUntilCrash();

            ShipWreck wreck = Object.FindAnyObjectByType<ShipWreck>();
            Assert.That(wreck, Is.Not.Null, "The crash left no wreck");
            ParticleSystemRenderer wings = null;
            foreach (ParticleSystemRenderer piece in wreck.GetComponentsInChildren<ParticleSystemRenderer>())
            {
                if (piece.mesh == playerShip.Ship.TornWing)
                {
                    wings = piece;
                }
            }

            Assert.That(wings, Is.Not.Null, "The wreck has the wings of another ship");
            MaterialPropertyBlock paint = new MaterialPropertyBlock();
            wings.GetPropertyBlock(paint);
            Assert.That(GetColorDifference(paint.GetColor(k_HullColorProperty), playerShip.Ship.HullColor),
                Is.LessThan(k_ColorTolerance), "The wreck has the paint of another ship");
        }

        // The launch sounds as the run starts, and the engine fades in under it instead of being there at once, while
        // its flame grows out of the nozzle. In the pause it fades out, and it comes back when the run goes on.
        [UnityTest]
        public IEnumerator TheLaunchFadesIntoTheEngine()
        {
            yield return LoadGame();

            ListenToEffects();
            AudioBank bank = AudioSystem.Instance.NewSounds;
            yield return StartRun();
            Assert.That(PlayedEffects, Has.Exactly(1).EqualTo(bank.Launch), "The run starts without its sound");
            AudioSource engine = FindEngine();
            Assert.That(engine.isPlaying, Is.True, "No engine under the launch");
            Assert.That(engine.volume, Is.LessThan(1f), "The engine is there at once");
            EngineFlame flame = Object.FindAnyObjectByType<EngineFlame>();
            Assert.That(flame, Is.Not.Null, "The ship launches without a flame");
            Assert.That(flame.Fire.localScale.x, Is.LessThan(1f), "The flame is there at once");

            // After a pause the engine comes up faster, so a focus change in the editor would spoil the time.
            float startTime = Time.realtimeSinceStartup;
            bool wasPaused = false;
            while (engine.volume < 1f)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToFade),
                    "The engine does not come up");
                wasPaused |= GameManager.Instance.State == GameState.Paused;
                yield return NextFrame();
            }

            Assert.That(wasPaused || Time.realtimeSinceStartup - startTime > k_MinTimeOfLaunch, Is.True,
                "The engine covers the launch");
            while (flame.Fire.localScale != Vector3.one)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToFade),
                    "The flame does not grow to its full size");
                yield return NextFrame();
            }

            yield return Tap(FindScreen<GameMenuScreen>().PauseButton);
            yield return WaitForScreens();
            Assert.That(engine.isPlaying, Is.False, "The engine goes on in the pause");
            yield return Tap(FindContinueButton());
            yield return WaitForScreens();
            Assert.That(engine.isPlaying, Is.True, "The engine does not come back with the run");
            Assert.That(engine.volume, Is.EqualTo(1f), "The engine comes back faint");
            Assert.That(PlayedEffects, Has.Exactly(1).EqualTo(bank.Launch),
                "The ship launches again after the pause");
        }

        // On the pad and in the hangar the ship stands on its legs. They fold into the hull as it takes off, not all at
        // once, but the shadow of its feet does not fly along.
        [UnityTest]
        public IEnumerator TheShipFoldsItsLegsAsItTakesOff()
        {
            yield return LoadGame();

            yield return Tap(FindScreen<MainMenuScreen>().HangarButton);
            yield return WaitForScreens();
            LandingGear shownGear = Object.FindAnyObjectByType<Hangar>().Stand.GetComponentInChildren<LandingGear>();
            Assert.That(shownGear.Legs.gameObject.activeInHierarchy, Is.True, "No legs in the hangar");
            Assert.That(shownGear.Shadow.activeInHierarchy, Is.True, "No shadow in the hangar");
            yield return Tap(FindScreen<ShopScreen>().BackButton);
            yield return WaitForScreens();

            LandingGear landingGear = Object.FindAnyObjectByType<PlayerShip>().GetComponentInChildren<LandingGear>();
            Transform legs = landingGear.Legs;
            Assert.That(legs.gameObject.activeInHierarchy, Is.True, "No legs on the pad");
            Assert.That(landingGear.Shadow.activeInHierarchy, Is.True, "No shadow on the pad");

            yield return StartRun();
            Assert.That(landingGear.Shadow.activeInHierarchy, Is.False, "The shadow flies along");
            Assert.That(legs.gameObject.activeInHierarchy, Is.True, "The legs are gone at once");
            float startTime = Time.time;
            float height = legs.localPosition.y;
            while (legs.gameObject.activeInHierarchy)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToFold), "The legs stay out");
                yield return NextFrame();
                Assert.That(legs.localPosition.y, Is.GreaterThanOrEqualTo(height), "The legs do not fold up");
                height = legs.localPosition.y;
            }

            Assert.That(height, Is.GreaterThan(0f), "The legs vanish where they stood");
        }

        // The ship acts on a swipe in the frame the game reads it, or every lane change would start a frame late. An
        // arrow key counts as a swipe. It has to arrive with the editor in the background too, where it often is while
        // the tests run.
        [UnityTest]
        public IEnumerator ASwipeMovesTheShipInTheSameFrame()
        {
            yield return LoadGame();
            yield return StartRun();

            InputSettings settings = InputSystem.settings;
            InputSettings.EditorInputBehaviorInPlayMode editorBehavior = settings.editorInputBehaviorInPlayMode;
            InputSettings.BackgroundBehavior backgroundBehavior = settings.backgroundBehavior;
            settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();

            Transform ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
            float lane = ship.position.x;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.RightArrow));
            for (int i = 0; i < k_FramesToArrive && !MobileInput.Instance.HasSwipedRight; i++)
            {
                yield return NextFrame();
            }

            bool hasSwiped = MobileInput.Instance.HasSwipedRight;
            float move = ship.position.x - lane;
            InputSystem.RemoveDevice(keyboard);
            settings.editorInputBehaviorInPlayMode = editorBehavior;
            settings.backgroundBehavior = backgroundBehavior;
            Assert.That(hasSwiped, Is.True, "The arrow key does not count as a swipe");
            Assert.That(move, Is.GreaterThan(0f), "The lane change starts a frame late");
        }

        // Every lane change sounds, with another variant than the one before. From the outer lane a swipe towards the
        // edge changes nothing, so it stays silent. The second of two quick ones makes the ship roll on the spot, which
        // sounds as well.
        [UnityTest]
        public IEnumerator LaneChangesTakeTurnsWithTheirSounds()
        {
            yield return LoadGame();
            yield return StartRun();

            PlayerMotor ship = Object.FindAnyObjectByType<PlayerMotor>();
            ship.ChangeLane(1);
            float startTime = Time.time;
            while (Time.time - startTime < k_SlowSwipes)
            {
                yield return NextFrame();
            }

            ListenToEffects();
            ship.ChangeLane(1);
            Assert.That(PlayedEffects, Is.Empty, "A swipe at the edge sounds like a lane change");
            ship.ChangeLane(1);
            Assert.That(PlayedEffects, Has.Count.EqualTo(1), "A roll on the spot has no sound");
            ship.ChangeLane(-1);
            ship.ChangeLane(-1);
            Assert.That(PlayedEffects, Has.Count.EqualTo(3), "A lane change has no sound");
            for (int i = 0; i < PlayedEffects.Count; i++)
            {
                Assert.That(AudioSystem.Instance.NewSounds.LaneChanges, Has.Member(PlayedEffects[i]),
                    "A lane change has the sound of something else");
                if (i > 0)
                {
                    Assert.That(PlayedEffects[i], Is.Not.EqualTo(PlayedEffects[i - 1]),
                        "A lane change sounds like the one before");
                }
            }
        }

        // Moritz, 25.12.2026: the ship leans into a lane change, by 20 degrees at most, its nose turns there a little,
        // as if it really steered, and it straightens out again. Model and flame move as one, the ship itself with its
        // collider does not turn.
        [UnityTest]
        public IEnumerator TheShipLeansIntoALaneChange()
        {
            yield return LoadGame();
            yield return StartRun();

            PlayerMotor ship = Object.FindAnyObjectByType<PlayerMotor>();
            Quaternion shipRotation = ship.transform.rotation;
            Dictionary<Transform, Quaternion> straightParts = GetStraightParts(ship);
            foreach (int direction in new[] { 1, -1 })
            {
                string side = direction > 0 ? "right" : "left";
                ship.ChangeLane(direction);
                float startTime = Time.time;
                float lean = 0f;
                float turn = 0f;
                float largestLean = 0f;
                float largestTurn = 0f;
                while (Time.time - startTime < k_LeanTime)
                {
                    yield return NextFrame();
                    (lean, turn) = GetAngles(straightParts);
                    largestLean = Mathf.Max(largestLean, lean * direction);
                    largestTurn = Mathf.Max(largestTurn, turn * direction);
                    Assert.That(ship.transform.rotation, Is.EqualTo(shipRotation), "The collider turns with the ship");
                }

                Assert.That(largestLean, Is.InRange(k_MinLean, k_MaxLean), $"A wrong lean on the way to the {side}");
                Assert.That(largestTurn, Is.InRange(k_MinTurn, k_MaxTurn), $"The nose does not steer to the {side}");
                Assert.That(lean, Is.EqualTo(0f).Within(k_LevelTolerance), $"The ship stays tilted to the {side}");
                Assert.That(turn, Is.EqualTo(0f).Within(k_LevelTolerance), $"The nose stays turned to the {side}");
            }
        }

        // Moritz, 25.12.2026: two quick swipes to the same side roll the ship once all the way around, on its way over
        // two lanes as well as on the spot at the edge. Slow ones and ones to both sides only change lanes.
        [UnityTest]
        public IEnumerator TwoQuickSwipesRollTheShip()
        {
            yield return LoadGame();
            yield return StartRun();

            Time.captureFramerate = k_RollFrameRate;
#if UNITY_EDITOR || UNITY_ENABLE_CHECKS
            // It flies further than to the first obstacle.
            PlayerMotor.IsInvincible = true;
#endif
            PlayerMotor ship = Object.FindAnyObjectByType<PlayerMotor>();
            Dictionary<Transform, Quaternion> straightParts = GetStraightParts(ship);

            // From the middle, so the second one already hits the edge.
            yield return Swipe(ship, straightParts, k_QuickSwipes, -1, -1);
            AssertRolled(ship, -k_FullTurn, -k_OuterLane, "Two quick swipes do not roll the ship to the left");

            // A third one does not roll it again, that takes another pair.
            yield return Swipe(ship, straightParts, k_QuickSwipes, 1, 1, 1);
            AssertRolled(ship, k_FullTurn, k_OuterLane, "The ship does not roll once on its way over two lanes");

            yield return Swipe(ship, straightParts, k_QuickSwipes, 1, 1);
            AssertRolled(ship, k_FullTurn, k_OuterLane, "The ship does not roll on the spot");

            yield return Swipe(ship, straightParts, k_SlowSwipes, -1, -1);
            AssertRolled(ship, 0f, -k_OuterLane, "Two slow swipes roll the ship");

            yield return Swipe(ship, straightParts, k_QuickSwipes, 1, -1);
            AssertRolled(ship, 0f, -k_OuterLane, "Two swipes to different sides roll the ship");
        }

        // On a narrow phone, a quick change over two lanes used to carry a wing past the edge of the view.
        [UnityTest]
        public IEnumerator TheShipStaysInViewAcrossTwoLanes()
        {
            yield return LoadGame();
            yield return StartRun();

            Time.captureFramerate = k_RollFrameRate;
#if UNITY_EDITOR || UNITY_ENABLE_CHECKS
            PlayerMotor.IsInvincible = true;
#endif
            PlayerMotor ship = Object.FindAnyObjectByType<PlayerMotor>();
            Renderer model = ship.GetComponentInChildren<LandingGear>().GetComponent<Renderer>();
            Camera view = Camera.main;
            view.aspect = k_NarrowAspect;
            ship.ChangeLane(-1);
            yield return Fly(k_SwingTime);

            // Where the frame shows them, after ship and camera have both moved.
            float reach = 0f;
            UnityAction measure = () => reach = Mathf.Max(reach, GetReach(model, view));
            Application.onBeforeRender += measure;
            ship.ChangeLane(1);
            ship.ChangeLane(1);
            yield return Fly(k_LeanTime);
            Application.onBeforeRender -= measure;

            Assert.That(ship.transform.position.x, Is.EqualTo(k_OuterLane).Within(k_LaneTolerance), "The wrong lane");
            Assert.That(reach, Is.InRange(0.5f, 0.95f), "The ship leaves the view, or the camera sticks to it");
        }

        // Swipes to these sides, each this long after the one before, and lets the ship get level again. How far it
        // turns around itself in that time adds up in m_rolledAngle, in degrees to the right.
        private IEnumerator Swipe(PlayerMotor ship, Dictionary<Transform, Quaternion> straightParts, float pause,
            params int[] directions)
        {
            Quaternion shipRotation = ship.transform.rotation;
            float lean = GetAngles(straightParts).Lean;
            m_rolledAngle = 0f;
            for (int i = 0; i < directions.Length; i++)
            {
                ship.ChangeLane(directions[i]);
                float flightTime = i < directions.Length - 1 ? pause : k_LeanTime;
                float startTime = Time.time;
                while (Time.time - startTime < flightTime)
                {
                    yield return NextFrame();
                    float lastLean = lean;
                    lean = GetAngles(straightParts).Lean;
                    m_rolledAngle += Mathf.DeltaAngle(lastLean, lean);
                    Assert.That(ship.transform.rotation, Is.EqualTo(shipRotation), "The collider rolls with the ship");
                }
            }
        }

        private IEnumerator Fly(float seconds)
        {
            float startTime = Time.time;
            while (Time.time - startTime < seconds)
            {
                yield return NextFrame();
            }
        }

        // How far the wings of the ship reach from the middle of the view to the side, 1 is the edge.
        private static float GetReach(Renderer model, Camera view)
        {
            Bounds bounds = model.localBounds;
            Vector3 wing = Vector3.right * bounds.extents.x;
            float left = view.WorldToViewportPoint(model.transform.TransformPoint(bounds.center - wing)).x;
            float right = view.WorldToViewportPoint(model.transform.TransformPoint(bounds.center + wing)).x;
            return Mathf.Max(Mathf.Abs(2f * left - 1f), Mathf.Abs(2f * right - 1f));
        }

        private void AssertRolled(PlayerMotor ship, float angle, float laneX, string message)
        {
            Assert.That(m_rolledAngle, Is.EqualTo(angle).Within(k_LevelTolerance), message);
            Assert.That(ship.transform.position.x, Is.EqualTo(laneX).Within(k_LaneTolerance), "The wrong lane");
        }

        // Model and flame of the ship and how they are turned while it flies straight.
        private static Dictionary<Transform, Quaternion> GetStraightParts(PlayerMotor ship)
        {
            Dictionary<Transform, Quaternion> straightParts = new Dictionary<Transform, Quaternion>();
            foreach (MeshRenderer part in ship.GetComponentsInChildren<MeshRenderer>())
            {
                straightParts.Add(part.transform, part.transform.rotation);
            }

            Assert.That(straightParts, Has.Count.GreaterThan(1), "The ship flies without its model or its flame");
            return straightParts;
        }

        // How far the ship leans to the right, up to all the way around, and how far its nose turns there, in degrees.
        // All its parts have to agree.
        private static (float Lean, float Turn) GetAngles(Dictionary<Transform, Quaternion> straightParts)
        {
            (float Lean, float Turn)? angles = null;
            foreach ((Transform part, Quaternion straight) in straightParts)
            {
                Quaternion rotation = part.rotation * Quaternion.Inverse(straight);
                Vector3 wing = rotation * Vector3.right;
                Vector3 roof = rotation * Vector3.up;
                Vector3 nose = rotation * Vector3.forward;
                float lean = Mathf.Atan2(-wing.y, roof.y) * Mathf.Rad2Deg;
                float turn = Mathf.Atan2(nose.x, nose.z) * Mathf.Rad2Deg;
                angles ??= (lean, turn);
                float difference = Mathf.DeltaAngle(angles.Value.Lean, lean);
                Assert.That(difference, Is.EqualTo(0f).Within(k_AngleTolerance), $"{part.name} leans alone");
                Assert.That(turn, Is.EqualTo(angles.Value.Turn).Within(k_AngleTolerance), $"{part.name} turns alone");
            }

            return angles ?? default;
        }

        private static AudioSource FindEngine()
        {
            foreach (AudioSource source in AudioSystem.Instance.GetComponents<AudioSource>())
            {
                if (source.clip == AudioSystem.Instance.NewSounds.Engine)
                {
                    return source;
                }
            }

            Assert.Fail("No source holds the engine");
            return null;
        }
    }
}
