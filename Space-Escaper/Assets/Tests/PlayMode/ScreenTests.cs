using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// How the screens change, and the pause under a finger.
    /// </summary>
    public class ScreenTests : PlayModeTest
    {
        // The curtain closes in 0.2 s and moves on by at most 1/30 s per frame, so a frame before it is closed it
        // covers at least 0.86.
        private const float k_NearlyClosed = 0.5f;

        // A finger on the sheet of the pause, a little below its top edge, where the sheet shows only its ground. Its
        // way out is some 550 units, a quarter of it swipes the sheet away. A finger that rests before it lets go has
        // no speed left.
        private const float k_GrabberDepth = 10f;
        private const int k_DragSteps = 5;
        private const float k_ShortDrag = 40f;
        private const float k_LongDrag = 200f;
        private const float k_FingerRest = 0.2f;
        private const float k_FingerTolerance = 0.5f;

        // The sheet springs back within 0.2 s.
        private const float k_MaxTimeToSettle = 5f;

        // The settings fade in over the main menu and out again. The achievements slide in from the left, the side of
        // their button, while the main menu fades out, and back out to the left while it fades in again. The screen
        // leaving takes no more taps. The scene starts behind the curtain, and the hangar opens behind it, which takes
        // the taps while it closes.
        [UnityTest]
        public IEnumerator ScreensSlideFadeAndChangeBehindTheCurtain()
        {
            yield return SceneManager.LoadSceneAsync(k_GameSceneName);
            ScreenManager screens = Object.FindAnyObjectByType<ScreenManager>();
            Assert.That(screens.Curtain.gameObject.activeSelf, Is.True, "The scene does not start behind the curtain");
            yield return WaitForScreens();
            Assert.That(screens.Curtain.gameObject.activeSelf, Is.False, "The curtain stays");

            MainMenuScreen mainMenu = FindScreen<MainMenuScreen>();
            SettingsScreen settings = FindScreen<SettingsScreen>();
            CanvasGroup settingsGroup = settings.GetComponent<CanvasGroup>();
            RectTransform settingsPlace = (RectTransform)settings.transform;
            yield return Tap(mainMenu.SettingsButton);
            Assert.That(mainMenu.gameObject.activeSelf, Is.True, "The main menu is gone before the settings are in");
            Assert.That(settingsGroup.alpha, Is.LessThan(1f), "The settings do not fade in");
            Assert.That(settingsPlace.anchoredPosition, Is.EqualTo(Vector2.zero),
                "The settings move instead of fading");
            AssertTapMisses(mainMenu.StartButton, "The main menu takes taps while it leaves");
            yield return WaitForScreens();
            Assert.That(mainMenu.gameObject.activeSelf, Is.False, "The main menu stays on under the settings");
            AssertAtRest(settings);

            yield return Tap(settings.BackButton);
            Assert.That(settingsGroup.alpha, Is.LessThan(1f), "The settings do not fade out");
            Assert.That(settingsPlace.anchoredPosition, Is.EqualTo(Vector2.zero),
                "The settings move instead of fading");
            Assert.That(mainMenu.gameObject.activeSelf, Is.True, "The main menu does not come back under the settings");
            AssertTapMisses(settings.BackButton, "The settings take taps while they leave");
            yield return WaitForScreens();
            Assert.That(settings.gameObject.activeSelf, Is.False, "The settings stay on");
            AssertAtRest(mainMenu);

            AchievementsScreen achievements = FindScreen<AchievementsScreen>();
            RectTransform achievementsPlace = (RectTransform)achievements.transform;
            yield return Tap(mainMenu.AchievementsButton);
            Assert.That(achievementsPlace.anchoredPosition.x, Is.LessThan(0f),
                "The achievements come not from the left");
            Assert.That(mainMenu.gameObject.activeSelf, Is.True,
                "The main menu is gone before the achievements are in");
            AssertTapMisses(mainMenu.StartButton, "The main menu takes taps while it leaves");
            yield return WaitForScreens();
            Assert.That(mainMenu.gameObject.activeSelf, Is.False, "The main menu stays on under the achievements");
            AssertAtRest(achievements);

            yield return Tap(achievements.BackButton);
            Assert.That(achievementsPlace.anchoredPosition.x, Is.LessThan(0f),
                "The achievements do not leave to the left");
            Assert.That(mainMenu.gameObject.activeSelf, Is.True,
                "The main menu does not come back under the achievements");
            AssertTapMisses(achievements.BackButton, "The achievements take taps while they leave");
            yield return WaitForScreens();
            Assert.That(achievements.gameObject.activeSelf, Is.False, "The achievements stay on");
            AssertAtRest(mainMenu);

            // The curtain takes taps once it has been drawn, a frame later, like a screen.
            yield return Tap(mainMenu.HangarButton);
            Assert.That(screens.Curtain.gameObject.activeSelf, Is.True, "The hangar does not open behind the curtain");
            yield return null;
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Menu), "The hangar opens before the curtain");
            AssertTapMisses(mainMenu.StartButton, "The curtain lets taps through while it closes");
            CanvasGroup curtain = screens.Curtain.GetComponent<CanvasGroup>();
            float curtainBefore = 0f;
            float startTime = Time.realtimeSinceStartup;
            while (GameManager.Instance.State != GameState.Hangar)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToChangeScreens),
                    "The hangar does not open");
                curtainBefore = curtain.alpha;
                yield return null;
            }

            // In the frame before, the curtain was nearly closed, even at a frame rate the change only moves on with.
            Assert.That(curtainBefore, Is.GreaterThan(k_NearlyClosed), "The hangar opens before the curtain closed");
            Assert.That(curtain.alpha, Is.EqualTo(1f), "The hangar opens while the curtain does not cover it");
            Assert.That(mainMenu.gameObject.activeSelf, Is.False, "The main menu is still on behind the curtain");
            yield return WaitForScreens();
            AssertAtRest(FindScreen<ShopScreen>());
        }

        // The pause rises from below like a tablet while its dim fades in over the run, and sinks back down when the
        // run goes on. The screen leaving takes no more taps.
        [UnityTest]
        public IEnumerator ThePauseRisesFromBelowLikeATablet()
        {
            yield return LoadGame();

            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            PauseMenuScreen pauseMenu = FindScreen<PauseMenuScreen>();
            RectTransform sheet = Object.FindAnyObjectByType<ScreenManager>().PauseSheet;
            Vector2 sheetPlace = sheet.anchoredPosition;
            CanvasRenderer dim = pauseMenu.GetComponent<Graphic>().canvasRenderer;
            yield return StartRun();

            yield return Tap(gameMenu.PauseButton);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Paused), "The tap does not pause the run");
            Assert.That(sheet.anchoredPosition.y, Is.LessThan(sheetPlace.y), "The pause does not rise from below");
            Assert.That(sheet.anchoredPosition.x, Is.EqualTo(sheetPlace.x), "The pause does not rise straight up");
            Assert.That(dim.GetAlpha(), Is.LessThan(1f), "The dim of the pause does not fade in");
            Assert.That(gameMenu.gameObject.activeSelf, Is.True, "The run is gone before the pause is up");
            AssertTapMisses(gameMenu.PauseButton, "The run takes taps while it leaves");
            yield return WaitForScreens();
            Assert.That(sheet.anchoredPosition, Is.EqualTo(sheetPlace), "The pause does not rise into its place");
            Assert.That(dim.GetAlpha(), Is.EqualTo(1f), "The dim of the pause does not finish fading in");
            Assert.That(gameMenu.gameObject.activeSelf, Is.False, "The run stays on under the pause");
            AssertAtRest(pauseMenu);

            yield return Tap(pauseMenu.ContinueButton);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Run), "The tap does not go on with the run");
            Assert.That(sheet.anchoredPosition.y, Is.LessThan(sheetPlace.y), "The pause does not sink back down");
            Assert.That(pauseMenu.gameObject.activeSelf, Is.True, "The pause is gone before it is down");
            AssertTapMisses(pauseMenu.ContinueButton, "The pause takes taps while it leaves");
            yield return WaitForScreens();
            Assert.That(pauseMenu.gameObject.activeSelf, Is.False, "The pause stays on");
            Assert.That(sheet.anchoredPosition, Is.EqualTo(sheetPlace), "The sheet stays out of its place");
            Assert.That(dim.GetAlpha(), Is.EqualTo(1f), "The dim stays faded for the next pause");
            AssertAtRest(gameMenu);
        }

        // A finger swipes the pause away downwards like a tablet put down. The sheet follows it but not above its
        // place. A short drag let go after a rest springs back and keeps the pause, a long one goes on down from where
        // the finger let go, and the run goes on. A drag reaches the pause also where the sheet shows only its ground.
        [UnityTest]
        public IEnumerator ThePauseCanBeSwipedAway()
        {
            yield return LoadGame();

            ScreenManager screens = Object.FindAnyObjectByType<ScreenManager>();
            RectTransform sheet = screens.PauseSheet;
            Vector2 sheetPlace = sheet.anchoredPosition;
            float scale = screens.GetComponent<Canvas>().scaleFactor;
            PauseMenuScreen pauseMenu = FindScreen<PauseMenuScreen>();
            GameObject pause = pauseMenu.gameObject;
            CanvasRenderer dim = pauseMenu.GetComponent<Graphic>().canvasRenderer;
            yield return StartRun();
            yield return Tap(FindScreen<GameMenuScreen>().PauseButton);
            yield return WaitForScreens();

            Vector3 grabber = sheet.TransformPoint(new Vector3(0f, sheet.rect.yMax - k_GrabberDepth, 0f));
            PointerEventData finger = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, grabber),
            };
            List<RaycastResult> hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(finger, hits);
            Assert.That(hits, Is.Not.Empty, "Nothing on the sheet takes a finger");
            Assert.That(ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject), Is.EqualTo(pause),
                "A drag on the sheet does not reach the pause");

            ExecuteEvents.Execute(pause, finger, ExecuteEvents.beginDragHandler);
            yield return DragFinger(pause, finger, -k_ShortDrag, scale);
            Assert.That(sheet.anchoredPosition.y, Is.EqualTo(sheetPlace.y - k_ShortDrag).Within(k_FingerTolerance),
                "The sheet does not follow the finger");
            Assert.That(dim.GetAlpha(), Is.LessThan(1f), "The dim does not fade with the sheet");
            yield return new WaitForSecondsRealtime(k_FingerRest);
            ExecuteEvents.Execute(pause, finger, ExecuteEvents.endDragHandler);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Paused), "A short drag swipes the pause away");
            PauseSwipe swipe = pause.GetComponent<PauseSwipe>();
            float startTime = Time.realtimeSinceStartup;
            while (swipe.IsSettling)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToSettle),
                    "The sheet does not stop springing back");
                yield return null;
            }

            Assert.That(sheet.anchoredPosition, Is.EqualTo(sheetPlace),
                "The sheet does not spring back into its place");
            Assert.That(dim.GetAlpha(), Is.EqualTo(1f), "The dim does not come back with the sheet");

            ExecuteEvents.Execute(pause, finger, ExecuteEvents.beginDragHandler);
            yield return DragFinger(pause, finger, k_ShortDrag, scale);
            Assert.That(sheet.anchoredPosition, Is.EqualTo(sheetPlace), "The sheet goes above its place");
            ExecuteEvents.Execute(pause, finger, ExecuteEvents.endDragHandler);

            ExecuteEvents.Execute(pause, finger, ExecuteEvents.beginDragHandler);
            yield return DragFinger(pause, finger, -k_LongDrag, scale);
            float letGo = sheet.anchoredPosition.y;
            ExecuteEvents.Execute(pause, finger, ExecuteEvents.endDragHandler);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Run),
                "A long drag does not swipe the pause away");
            yield return null;
            Assert.That(sheet.anchoredPosition.y, Is.LessThan(letGo),
                "The sheet does not go on down from where the finger let go");
            yield return WaitForScreens();
            Assert.That(pause.activeSelf, Is.False, "The pause stays on");
            Assert.That(sheet.anchoredPosition, Is.EqualTo(sheetPlace), "The sheet stays out of its place");
            AssertAtRest(FindScreen<GameMenuScreen>());
        }

        // The credits roll for longer without a touch than many phones keep their screen on.
        [UnityTest]
        public IEnumerator TheCreditsKeepTheScreenOn()
        {
            yield return LoadGame();

            // In the editor it stays on anyway.
            int sleepTimeout = Screen.sleepTimeout;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            yield return Tap(FindScreen<SettingsScreen>().CreditsButton);
            yield return WaitForScreens();
            int inCredits = Screen.sleepTimeout;
            yield return Tap(FindScreen<CreditsScreen>().BackButton);
            yield return WaitForScreens();
            int afterwards = Screen.sleepTimeout;
            Screen.sleepTimeout = sleepTimeout;
            Assert.That(inCredits, Is.EqualTo(SleepTimeout.NeverSleep), "The screen may go dark in the credits");
            Assert.That(afterwards, Is.EqualTo(SleepTimeout.SystemSetting), "It stays on after the credits");
        }

        // A finger on the pause moves by this many units, a step per frame, the way the EventSystem passes it on.
        private static IEnumerator DragFinger(GameObject target, PointerEventData finger, float units, float scale)
        {
            for (int i = 0; i < k_DragSteps; i++)
            {
                finger.delta = new Vector2(0f, units * scale / k_DragSteps);
                finger.position += finger.delta;
                ExecuteEvents.Execute(target, finger, ExecuteEvents.dragHandler);
                yield return null;
            }
        }
    }
}
