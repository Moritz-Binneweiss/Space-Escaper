using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// A test that plays the game through its buttons, silently and with a save of its own.
    /// </summary>
    public abstract class PlayModeTest
    {
        private const string k_SaveFolderName = "PlayModeTests";
        private const string k_SaveFileName = "SaveData.json";

        // The same track sections on every run, so a failure can be replayed.
        private const int k_RandomSeed = 4711;

        // In real seconds. A reload through a button waits for the curtain to close first.
        private const float k_MaxTimeToReload = 5f;

        // The first run beats it on the way to its first obstacle, at about 13 points.
        private const int k_HighscoreToBeat = 5;

        protected const string k_GameSceneName = "Game";
        protected const string k_TestLanguageId = "en";
        protected const string k_FirstFlightId = "Liftoff";

        // In game time, so a pause does not count.
        protected const float k_MaxTimeToCrash = 60f;

        // In real seconds, as the screens change in time that runs in the pause too. A change takes a fraction of one.
        protected const float k_MaxTimeToChangeScreens = 5f;

        // Far enough ahead of the ship to be collected a good while before the first obstacle.
        protected const float k_CoinDistance = 15f;

        // After a lane change the ship is level again within a second.
        protected const float k_LeanTime = 1f;
        protected const float k_AngleTolerance = 0.1f;
        protected const float k_OuterLane = 3.5f;
        protected const float k_LaneTolerance = 0.1f;

        // How far the view turns from one frame to the next while a crash shakes it, in degrees, up to about one.
        // Without the shake it is less than Unity can tell from no turn at all.
        protected const float k_MinShake = 0.3f;

        // The world moves back every 20 units instead of every few thousand, if a test sets that. The ship and the
        // camera move a few units per frame at most. Whatever the floating origin misses jumps by the whole distance.
        protected const float k_FloatingOriginDistance = 20f;
        protected const float k_MaxStepPerFrame = k_FloatingOriginDistance / 2f;
        protected const float k_PlaceTolerance = 0.001f;
        protected const float k_ColorTolerance = 0.001f;

        private string m_saveDirectory;
        private float m_listenerVolume;
        private PlayerLoopSystem m_originalPlayerLoop;
        private GameObject m_pendingTap;
        private PointerEventData m_pendingTapData;

        /// <summary>
        /// Everything the game has played since ListenToEffects.
        /// </summary>
        protected List<AudioClip> PlayedEffects { get; } = new List<AudioClip>();

        private protected List<Vibration.Effect> Vibrations { get; } = new List<Vibration.Effect>();

        /// <summary>
        /// How often and how far the world has moved back in this test.
        /// </summary>
        protected int ShiftCount { get; private set; }

        protected float ShiftedDistance { get; private set; }

        protected string SavePath => Path.Combine(m_saveDirectory, k_SaveFileName);

        [SetUp]
        public void SetUp()
        {
            // The test plays for real, and a death writes coins and highscore. So the
            // save goes to a folder of its own, which starts empty like a new install.
            m_saveDirectory = Path.Combine(Application.temporaryCachePath, k_SaveFolderName);
            if (Directory.Exists(m_saveDirectory))
            {
                Directory.Delete(m_saveDirectory, true);
            }

            Directory.CreateDirectory(m_saveDirectory);
            SaveSystem.LoadFrom(m_saveDirectory);

            // Played silently with the listener turned down. Music and sounds still go through the
            // same code as in the game, which a slider all the way down would not: it pauses them.
            m_listenerVolume = AudioListener.volume;
            AudioListener.volume = 0f;

            SaveSystem.Data.RecordScore(k_HighscoreToBeat);

            // The texts it checks are English, and the editor reports the language of Windows to the game.
            SaveSystem.Data.LanguageId = k_TestLanguageId;

#if UNITY_EDITOR || UNITY_ENABLE_CHECKS
            // The ship has to crash, whatever the test menu says.
            PlayerMotor.IsInvincible = false;
#endif

            ShiftedDistance = 0f;
            ShiftCount = 0;
            FloatingOrigin.WorldShifted += FloatingOrigin_WorldShifted;
            Vibrations.Clear();
            Vibration.Vibrated += Vibration_Vibrated;

            m_originalPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
            PlayerLoop.SetPlayerLoop(AddToPreUpdate(PlayerLoop.GetCurrentPlayerLoop(), TapPendingButton));
        }

        // The save stays in the test folder: leaving Play Mode saves once more, and that
        // must not reach the real save. The next Play Mode loads the real one again.
        [TearDown]
        public void TearDown()
        {
            PlayerLoop.SetPlayerLoop(m_originalPlayerLoop);
            FloatingOrigin.WorldShifted -= FloatingOrigin_WorldShifted;
            Vibration.Vibrated -= Vibration_Vibrated;
            AudioListener.volume = m_listenerVolume;
            Time.captureFramerate = 0;
            if (AudioSystem.Instance != null)
            {
                AudioSystem.Instance.EffectPlayed -= AudioSystem_EffectPlayed;
            }
        }

        // Loads the scene like a start of the app, up to its second frame.
        protected static IEnumerator LoadGame()
        {
            Random.InitState(k_RandomSeed);
            yield return SceneManager.LoadSceneAsync(k_GameSceneName);
            yield return null;
        }

        protected IEnumerator StartRun()
        {
            yield return Tap(FindScreen<MainMenuScreen>().StartButton);
        }

        // Straight down the middle lane until the next obstacle, then until the death screen has come.
        protected IEnumerator FlyUntilCrash()
        {
            float startTime = Time.time;
            while (GameManager.Instance.State != GameState.Dead)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToCrash), "No crash flying straight");
                yield return NextFrame();
            }

            yield return WaitForScreens();
        }

        // Losing focus in the editor pauses the run, as leaving the app does on a phone.
        // The test then taps Continue like a player would, once the pause menu has been drawn:
        // a screen switched on in this frame takes no taps yet.
        protected IEnumerator NextFrame()
        {
            if (GameManager.Instance.State == GameState.Paused)
            {
                TestContext.WriteLine("Paused by a focus change, tapping Continue");
                yield return null;
                yield return Tap(FindContinueButton());
            }
            else
            {
                yield return null;
            }
        }

        // Taps the middle of the button at the start of the next frame, before any
        // Update(), as a real tap does: the EventSystem runs before the game scripts
        // (execution order -1000). A tap from the test itself would come after
        // Update(), too late to see a crash in the frame of the tap.
        protected IEnumerator Tap(Selectable target)
        {
            yield return WaitForScreens();
            PointerEventData eventData = AimAt(target);
            Assert.That(GetTapped(eventData), Is.EqualTo(target.gameObject),
                $"A tap on {target.name} does not reach it");

            m_pendingTap = target.gameObject;
            m_pendingTapData = eventData;
            yield return null;
        }

        // A player taps once the screen stands, after a screen has slid or faded in and the curtain has opened.
        protected static IEnumerator WaitForScreens()
        {
            ScreenManager screens = Object.FindAnyObjectByType<ScreenManager>();
            float startTime = Time.realtimeSinceStartup;
            while (screens.IsChanging)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToChangeScreens),
                    "The screens do not stop changing");
                yield return null;
            }
        }

        // The new scene wakes before the old one is gone, and goes on in its first frame.
        protected static IEnumerator WaitForReload(GameManager oldGameManager)
        {
            float startTime = Time.realtimeSinceStartup;
            while (GameManager.Instance == oldGameManager)
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToReload),
                    "The scene did not reload");
                yield return null;
            }

            yield return null;
        }

        // Every screen but the main menu is switched off until the game gets there.
        protected static T FindScreen<T>() where T : Object
        {
            T screen = Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
            Assert.That(screen, Is.Not.Null, $"No {typeof(T).Name} in the scene");
            return screen;
        }

        protected static Button FindContinueButton()
        {
            return ClassicMode.IsOn
                ? FindScreen<ClassicPauseMenuScreen>().ContinueButton
                : FindScreen<PauseMenuScreen>().ContinueButton;
        }

        protected static AchievementData FindAchievement(string id)
        {
            foreach (AchievementData achievement in Object.FindAnyObjectByType<AchievementTracker>().Achievements)
            {
                if (achievement.Id == id)
                {
                    return achievement;
                }
            }

            Assert.Fail("No achievement " + id);
            return null;
        }

        // The scene holds the catalog, kind by kind.
        protected static IReadOnlyList<CollectibleData> FindAllCollectibles()
        {
            return Resources.FindObjectsOfTypeAll<CollectibleCatalog>()[0].Collectibles;
        }

        // The UI is a screen space overlay, so its points need no camera.
        protected static PointerEventData AimAt(Selectable target)
        {
            RectTransform rectTransform = (RectTransform)target.transform;
            Vector3 center = rectTransform.TransformPoint(rectTransform.rect.center);
            return new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, center),
            };
        }

        // The audio system survives a reload, so it stays the same one.
        protected void ListenToEffects()
        {
            PlayedEffects.Clear();
            AudioSystem.Instance.EffectPlayed -= AudioSystem_EffectPlayed;
            AudioSystem.Instance.EffectPlayed += AudioSystem_EffectPlayed;
        }

        // The z position as if the world had never moved back.
        protected float GetPlace(Transform target)
        {
            return target.position.z + ShiftedDistance;
        }

        protected static float GetColorDifference(Color a, Color b)
        {
            return Mathf.Max(Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Abs(a.g - b.g)),
                Mathf.Max(Mathf.Abs(a.b - b.b), Mathf.Abs(a.a - b.a)));
        }

        protected static void AssertTapMisses(Selectable target, string message)
        {
            Assert.That(GetTapped(AimAt(target)), Is.Not.EqualTo(target.gameObject), message);
        }

        // Fully shown, in its place and taking taps, as the screen is saved.
        protected static void AssertAtRest(Component screen)
        {
            CanvasGroup group = screen.GetComponent<CanvasGroup>();
            Assert.That(screen.gameObject.activeSelf, Is.True, $"{screen.name} is off");
            Assert.That(group.alpha, Is.EqualTo(1f), $"{screen.name} is not fully shown");
            Assert.That(group.blocksRaycasts, Is.True, $"{screen.name} takes no taps");
            Assert.That(((RectTransform)screen.transform).anchoredPosition, Is.EqualTo(Vector2.zero),
                $"{screen.name} is out of its place");
        }

        protected void AssertSaveIsWritten(string message)
        {
            Assert.That(File.Exists(SavePath), Is.True, message);
            Assert.That(File.ReadAllText(SavePath), Is.EqualTo(SaveSystem.Data.ToJson()), message + ": out of date");
        }

        // What a tap there would click: the first thing it hits, or what that lies in.
        private static GameObject GetTapped(PointerEventData eventData)
        {
            List<RaycastResult> hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, hits);
            return hits.Count > 0 ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) : null;
        }

        private void TapPendingButton()
        {
            if (m_pendingTap == null)
            {
                return;
            }

            GameObject button = m_pendingTap;
            m_pendingTap = null;
            ExecuteEvents.Execute(button, m_pendingTapData, ExecuteEvents.pointerClickHandler);
        }

        private void AudioSystem_EffectPlayed(AudioClip clip)
        {
            PlayedEffects.Add(clip);
        }

        private void Vibration_Vibrated(Vibration.Effect effect)
        {
            Vibrations.Add(effect);
        }

        private void FloatingOrigin_WorldShifted(Vector3 offset)
        {
            ShiftedDistance -= offset.z;
            ShiftCount++;
        }

        private static PlayerLoopSystem AddToPreUpdate(PlayerLoopSystem playerLoop,
            PlayerLoopSystem.UpdateFunction update)
        {
            for (int i = 0; i < playerLoop.subSystemList.Length; i++)
            {
                if (playerLoop.subSystemList[i].type != typeof(PreUpdate))
                {
                    continue;
                }

                List<PlayerLoopSystem> systems = new List<PlayerLoopSystem>(playerLoop.subSystemList[i].subSystemList);
                systems.Add(new PlayerLoopSystem { type = typeof(PlayModeTest), updateDelegate = update });
                playerLoop.subSystemList[i].subSystemList = systems.ToArray();
            }

            return playerLoop;
        }
    }
}
