using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The finds in the menu: how many are new, the screen that shows them all and the page of a single one.
    /// </summary>
    public class CollectiblesScreenTests : PlayModeTest
    {
        // Two of eleven, rounded down.
        private const string k_ShareOfTwo = "13%";

        // In game time.
        private const float k_TurnTime = 1f;
        private const float k_MaxTimeToCalmDown = 5f;

        // It turns by itself so slowly that one can read what stands on it, in degrees per second.
        private const float k_MinTurnSpeed = 3f;
        private const float k_MaxTurnSpeed = 15f;

        // How far a finger goes in the test, in shares of the height of the screen, and in how many steps.
        private const float k_SwipeLength = 0.1f;
        private const int k_SwipeSteps = 5;

        private const int k_FirstFinger = 0;
        private const int k_SecondFinger = 1;

        private GameObject m_touched;

        // From the number on the package to the page and back. Only what one has looked at is no longer new.
        [UnityTest]
        public IEnumerator ANewFindLeadsToItsPage()
        {
            yield return LoadGame();
            MainMenuScreen mainMenu = FindScreen<MainMenuScreen>();
            Assert.That(mainMenu.NewCollectiblesBadge.activeSelf, Is.False, "Something is new without a find");

            CollectibleData viewed = FindFirst(CollectibleKind.Logbook);
            CollectibleData found = FindFirst(CollectibleKind.Plant);
            SaveSystem.Data.FindCollectible(viewed.Id);
            SaveSystem.Data.ViewCollectible(viewed.Id);
            SaveSystem.Data.FindCollectible(found.Id);
            yield return LoadGame();
            mainMenu = FindScreen<MainMenuScreen>();
            Assert.That(mainMenu.NewCollectiblesBadge.activeSelf, Is.True, "The main menu does not show the find");
            Assert.That(mainMenu.NewCollectiblesText.text, Is.EqualTo("1"), "The main menu counts the new ones wrong");

            yield return Tap(mainMenu.CollectiblesButton);
            yield return WaitForScreens();
            CollectiblesScreen overview = FindScreen<CollectiblesScreen>();
            AssertAtRest(overview);
            Assert.That(overview.Ring.ShareText, Is.EqualTo(k_ShareOfTwo), "The ring shows another share");
            Assert.That(overview.PlantsText.Text.text, Is.EqualTo("1 / 5"), "The plants are counted wrong");
            foreach (CollectibleTile tile in overview.Tiles)
            {
                bool isFound = tile.Collectible == viewed || tile.Collectible == found;
                AssertShows(tile, isFound, tile.Collectible == found);
            }

            CollectibleTile foundTile = FindTile(overview, found);
            yield return Tap(foundTile.Button);
            yield return WaitForScreens();
            CollectiblePageScreen page = FindScreen<CollectiblePageScreen>();
            AssertAtRest(page);
            Assert.That(overview.gameObject.activeSelf, Is.False, "The page covers the other screen");
            Assert.That(page.TitleText.text, Is.EqualTo(found.Title), "The page of another one");
            Assert.That(page.View.Model.name, Does.StartWith(found.Model.name), "The page shows another one");
            Assert.That(page.View.gameObject.activeSelf, Is.True, "The collectible has no camera");
            Assert.That(FindMainCamera().activeSelf, Is.False, "The main camera draws the world behind the page");
            SaveData saved = SaveData.FromJson(File.ReadAllText(SavePath));
            Assert.That(saved.IsCollectibleNew(found.Id), Is.False, "It stays new after a look at it");

            yield return Tap(page.BackButton);
            yield return WaitForScreens();
            AssertAtRest(overview);
            AssertShows(foundTile, true, false);
            Assert.That(page.View.gameObject.activeSelf, Is.False, "The camera of the page still draws");
            Assert.That(FindMainCamera().activeSelf, Is.True, "The main camera stays off");

            yield return Tap(overview.BackButton);
            yield return WaitForScreens();
            AssertAtRest(mainMenu);
            Assert.That(mainMenu.NewCollectiblesBadge.activeSelf, Is.False, "The main menu still shows something new");
        }

        // A page shows the texts of its collectible: a logbook all of its entries, each under its heading, and a card
        // after it only its own.
        [UnityTest]
        public IEnumerator APageShowsAsManyEntriesAsThereAre()
        {
            yield return LoadGame();
            CollectibleData logbook = FindFirst(CollectibleKind.Logbook);
            CollectibleData card = FindFirst(CollectibleKind.PlanetaryDataCard);
            SaveSystem.Data.FindCollectible(logbook.Id);
            SaveSystem.Data.FindCollectible(card.Id);
            CollectiblePageScreen page = FindScreen<CollectiblePageScreen>();
            foreach (CollectibleData collectible in new[] { logbook, card, logbook })
            {
                yield return OpenPage(collectible);
                int shown = 0;
                foreach (CollectibleEntryText entry in page.Entries)
                {
                    shown += entry.gameObject.activeSelf ? 1 : 0;
                }

                Assert.That(shown, Is.EqualTo(collectible.Entries.Count), $"The page of {collectible.name}");
                Assert.That(page.Content.anchoredPosition, Is.EqualTo(Vector2.zero), "The page opens scrolled down");
                page.Content.anchoredPosition = Vector2.up;
                yield return Tap(page.BackButton);
            }
        }

        // Moritz, 31.12.2026: turned with a finger and brought a little nearer, by itself it only turns very slowly.
        [UnityTest]
        public IEnumerator AFingerTurnsTheCollectibleAndTwoBringItNearer()
        {
            yield return LoadGame();
            CollectibleData card = FindFirst(CollectibleKind.PlanetaryDataCard);
            SaveSystem.Data.FindCollectible(card.Id);
            yield return OpenPage(card);
            yield return WaitForScreens();
            CollectibleView view = FindScreen<CollectiblePageScreen>().View;

            Vector2 before = view.Angles;
            float startTime = Time.time;
            while (Time.time - startTime < k_TurnTime)
            {
                yield return null;
            }

            float speed = Mathf.DeltaAngle(before.x, view.Angles.x) / (Time.time - startTime);
            Assert.That(speed, Is.InRange(k_MinTurnSpeed, k_MaxTurnSpeed), "It does not turn slowly by itself");
            Assert.That(view.Angles.y, Is.EqualTo(before.y).Within(k_AngleTolerance), "It tilts by itself");

            // To the right and up: the front goes along, so it turns back and shows more of its bottom.
            Vector2 place = new Vector2(Screen.width, Screen.height) * new Vector2(0.5f, 0.6f);
            Vector2 step = Vector2.one * (Screen.height * k_SwipeLength / k_SwipeSteps);
            before = view.Angles;
            PointerEventData finger = PutDown(k_FirstFinger, place);
            for (int i = 0; i < k_SwipeSteps; i++)
            {
                Move(finger, step);
                yield return null;
            }

            Assert.That(Mathf.DeltaAngle(before.x, view.Angles.x), Is.LessThan(-k_MaxTurnSpeed), "It does not follow");
            Assert.That(view.Angles.y, Is.LessThan(before.y - k_MaxTurnSpeed), "It does not tilt with the finger");

            // A finger that rests holds it.
            yield return null;
            before = view.Angles;
            yield return null;
            Assert.That(view.Angles, Is.EqualTo(before), "It turns away under the finger");

            // Let go in the swing, it turns on and calms down.
            Move(finger, step);
            yield return null;
            before = view.Angles;
            Lift(finger);
            yield return null;
            Assert.That(Mathf.DeltaAngle(before.x, view.Angles.x), Is.LessThan(0f), "It stops as the finger lets go");
            startTime = Time.time;
            do
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToCalmDown), "It does not calm down");
                before = view.Angles;
                yield return null;
                speed = Mathf.DeltaAngle(before.x, view.Angles.x) / Time.deltaTime;
            }
            while (speed < k_MinTurnSpeed || speed > k_MaxTurnSpeed);

            // Two fingers apart and together again. It never goes further away than its place.
            PointerEventData first = PutDown(k_FirstFinger, place);
            PointerEventData second = PutDown(k_SecondFinger, place + step);
            Assert.That(view.ZoomFactor, Is.EqualTo(1f));
            Move(second, step * 0.2f);
            Assert.That(view.ZoomFactor, Is.EqualTo(1.2f).Within(0.01f), "It does not come nearer with the fingers");
            Move(second, step * k_SwipeSteps);
            float nearest = view.ZoomFactor;
            Move(second, step * k_SwipeSteps);
            Assert.That(view.ZoomFactor, Is.EqualTo(nearest), "It comes too near");
            Move(second, step * -2f * k_SwipeSteps);
            Assert.That(view.ZoomFactor, Is.EqualTo(1f), "It goes further away than its place");
            Lift(second);
            Lift(first);

            // Leaving it like this, as if the app closed, takes the camera of the page away with it.
            yield return LoadGame();
            Assert.That(FindMainCamera().activeSelf, Is.True, "The main camera stays off");
        }

        private IEnumerator OpenPage(CollectibleData collectible)
        {
            CollectiblesScreen overview = FindScreen<CollectiblesScreen>();
            if (!overview.isActiveAndEnabled)
            {
                yield return WaitForScreens();
            }

            if (!overview.isActiveAndEnabled)
            {
                yield return Tap(FindScreen<MainMenuScreen>().CollectiblesButton);
            }

            yield return Tap(FindTile(overview, collectible).Button);
            yield return WaitForScreens();
            Assert.That(FindScreen<CollectiblePageScreen>().isActiveAndEnabled, Is.True, "No page opens");
        }

        // The touch lands on whatever takes it there, as on a phone.
        private PointerEventData PutDown(int finger, Vector2 position)
        {
            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                pointerId = finger,
                position = position,
                pressPosition = position,
            };
            List<RaycastResult> hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, hits);
            Assert.That(hits, Is.Not.Empty, "Nothing takes the finger");
            m_touched = ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject);
            Assert.That(m_touched, Is.Not.Null, "The finger does not reach the collectible");
            ExecuteEvents.Execute(m_touched, eventData, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(m_touched, eventData, ExecuteEvents.initializePotentialDrag);
            Assert.That(eventData.useDragThreshold, Is.False, "It follows only after the finger has gone a way");
            return eventData;
        }

        private void Move(PointerEventData finger, Vector2 way)
        {
            finger.delta = way;
            finger.position += way;
            ExecuteEvents.Execute(m_touched, finger, ExecuteEvents.dragHandler);
        }

        private void Lift(PointerEventData finger)
        {
            ExecuteEvents.Execute(m_touched, finger, ExecuteEvents.pointerUpHandler);
        }

        private static void AssertShows(CollectibleTile tile, bool isFound, bool isNew)
        {
            Assert.That(tile.Picture.gameObject.activeSelf, Is.EqualTo(isFound), $"The picture of {tile.name}");
            Assert.That(tile.Lock.activeSelf, Is.EqualTo(!isFound), $"The lock of {tile.name}");
            Assert.That(tile.NewChip.activeSelf, Is.EqualTo(isNew), $"NEW on {tile.name}");
            Assert.That(tile.Button.interactable, Is.EqualTo(isFound), $"The button of {tile.name}");
        }

        private static CollectibleTile FindTile(CollectiblesScreen overview, CollectibleData collectible)
        {
            foreach (CollectibleTile tile in overview.GetComponentsInChildren<CollectibleTile>(true))
            {
                if (tile.Collectible == collectible)
                {
                    return tile;
                }
            }

            Assert.Fail("No tile for " + collectible.name);
            return null;
        }

        private static CollectibleData FindFirst(CollectibleKind kind)
        {
            foreach (CollectibleData collectible in FindAllCollectibles())
            {
                if (collectible.Kind == kind)
                {
                    return collectible;
                }
            }

            Assert.Fail("No collectible of the kind " + kind);
            return null;
        }

        private static GameObject FindMainCamera()
        {
            return Object.FindAnyObjectByType<CameraMotor>(FindObjectsInactive.Include).gameObject;
        }
    }
}
