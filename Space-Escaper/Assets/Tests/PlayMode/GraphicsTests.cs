using System.Collections;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// What the game draws only once or with fewer pixels, so slow phones keep up.
    /// </summary>
    public class GraphicsTests : PlayModeTest
    {
        // The camera swings behind the ship in about 4 s. The picture of the sky is as large as the screen, here
        // smaller, so the pixels compare quickly, and has grain of a few levels.
        private const float k_MinTimeOfSwing = 1f;
        private const float k_MaxTimeToSky = 5f;
        private const int k_ViewWidth = 270;
        private const int k_ViewHeight = 600;
        private const int k_GrainLevels = 4;
        private const int k_MinStarLevel = 100;

        // A phone at 30 frames per second. The resolution starts to follow a second after the scene has loaded.
        private const float k_SlowFrame = 0.03f;
        private const float k_TimeToFewerPixels = 4f;
        private const float k_TimeToAllPixels = 2f;

        // The sky stands still but for the swing at the start of a run, so the game paints it once and shows the
        // picture: in the menu and the hangar, not during the swing, then again behind the ship and through the shake
        // of the crash.
        [UnityTest]
        public IEnumerator TheSkyIsPaintedOnceAndLooksTheSame()
        {
            yield return LoadGame();

            Hangar hangar = Object.FindAnyObjectByType<Hangar>();
            SkyPicture sky = Object.FindAnyObjectByType<CameraMotor>().GetComponent<SkyPicture>();
            RenderTexture view = new RenderTexture(k_ViewWidth, k_ViewHeight, 24);
            yield return WaitForSky(sky, view);
            AssertLooksLikeTheSky(sky, view);
            GameManager.Instance.OpenHangar();
            SkyPicture hangarSky = hangar.ShopCamera.GetComponent<SkyPicture>();
            yield return WaitForSky(hangarSky, view);
            AssertLooksLikeTheSky(hangarSky, view);
            GameManager.Instance.CloseHangar();
            hangar.ShopCamera.targetTexture = null;

            yield return StartRun();
            float startTime = Time.time;
            yield return NextFrame();
            Assert.That(sky.IsShown, Is.False, "The run starts with the picture of the menu");
            while (!sky.IsShown)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToSky), "The sky is computed all along");
                yield return NextFrame();
            }

            Assert.That(Time.time - startTime, Is.GreaterThan(k_MinTimeOfSwing), "The picture shows during the swing");
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.Run), "The run was too short to see the sky");
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            while (!deathMenu.gameObject.activeSelf)
            {
                Assert.That(sky.IsShown, Is.True, "The sky is computed again");
                yield return NextFrame();
            }

            sky.GetComponent<Camera>().targetTexture = null;
            Object.Destroy(view);
        }

        // Fewer pixels of the world help a phone whose graphics chip is too slow, so it keeps them. One whose processor
        // is too slow gets them all back. The editor always draws all.
        [UnityTest]
        public IEnumerator SlowPhonesDrawFewerPixelsIfThatHelps()
        {
            yield return LoadGame();

            AdaptiveResolution resolution = Object.FindAnyObjectByType<AdaptiveResolution>();
            Assert.That(resolution.enabled, Is.False, "The editor lowers the resolution when it stutters");
            foreach (bool isGraphicsChipSlow in new[] { true, false })
            {
                AdaptiveResolution.ResetStaticState();
                resolution.enabled = true;
                yield return DrawSlowly(isGraphicsChipSlow, () => AdaptiveResolution.Scale < 1f, k_TimeToFewerPixels);
                Assert.That(AdaptiveResolution.Scale, Is.LessThan(1f), "A slow phone still draws all pixels");
                yield return DrawSlowly(isGraphicsChipSlow, () => AdaptiveResolution.Scale == 1f, k_TimeToAllPixels);
                Assert.That(AdaptiveResolution.Scale, isGraphicsChipSlow ? Is.LessThan(1f) : Is.EqualTo(1f));
                resolution.enabled = false;
                Assert.That(AdaptiveResolution.Scale, Is.EqualTo(1f), "The asset keeps the resolution of the phone");
            }
        }

        // Lets the camera draw into the view instead of the screen, until it shows the picture of the sky.
        private static IEnumerator WaitForSky(SkyPicture sky, RenderTexture view)
        {
            sky.GetComponent<Camera>().targetTexture = view;
            float startTime = Time.realtimeSinceStartup;
            do
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(k_MaxTimeToSky),
                    $"The sky of {sky.name} is computed all along");
                yield return null;
            }
            while (!sky.IsShown);
        }

        // In the same frame with the picture and without it.
        private static void AssertLooksLikeTheSky(SkyPicture sky, RenderTexture view)
        {
            Color32[] shown = Draw(sky.GetComponent<Camera>(), view);
            Assert.That(sky.IsShown, Is.True, $"{sky.name} shows no picture");
            sky.enabled = false;
            Color32[] computed = Draw(sky.GetComponent<Camera>(), view);
            sky.enabled = true;
            int brightest = 0;
            for (int i = 0; i < shown.Length; i++)
            {
                int difference = Mathf.Max(Mathf.Abs(shown[i].r - computed[i].r),
                    Mathf.Abs(shown[i].g - computed[i].g), Mathf.Abs(shown[i].b - computed[i].b));
                Assert.That(difference, Is.LessThanOrEqualTo(k_GrainLevels),
                    $"The picture of {sky.name} differs from the sky at {i % view.width}, {i / view.width}");
                brightest = Mathf.Max(brightest, shown[i].g);
            }

            Assert.That(brightest, Is.GreaterThan(k_MinStarLevel), $"{sky.name} shows nothing");
        }

        private static Color32[] Draw(Camera camera, RenderTexture view)
        {
            camera.Render();
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = view;
            Texture2D picture = new Texture2D(view.width, view.height, TextureFormat.RGBA32, false);
            picture.ReadPixels(new Rect(0f, 0f, view.width, view.height), 0, 0);
            RenderTexture.active = active;
            Color32[] pixels = picture.GetPixels32();
            Object.Destroy(picture);
            return pixels;
        }

        // Frames that take as long as on a slow phone, until something happens or the time is over. The time of a
        // graphics chip goes with the number of pixels, the square of the scale.
        private static IEnumerator DrawSlowly(bool isGraphicsChipSlow, System.Func<bool> hasHappened, float duration)
        {
            float startTime = Time.realtimeSinceStartup;
            while (!hasHappened() && Time.realtimeSinceStartup - startTime < duration)
            {
                float scale = isGraphicsChipSlow ? AdaptiveResolution.Scale : 1f;
                Thread.Sleep(Mathf.RoundToInt(1000f * k_SlowFrame * scale * scale));
                yield return null;
            }
        }
    }
}
