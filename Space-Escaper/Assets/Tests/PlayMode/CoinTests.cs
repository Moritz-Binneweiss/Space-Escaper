using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// What a coin sets off as the ship collects it.
    /// </summary>
    public class CoinTests : PlayModeTest
    {
        // The first dust of a coin is at most a few units away from it. The ship, the start of the run and the place
        // the world moves back to are all further off.
        private const float k_DustDistance = k_CoinDistance / 2f;

        private Transform m_ship;
        private float m_coinPlace;

        // The dust of all coins comes from one effect and bursts where the ship collects them, also when the last one
        // was a while ago. It flies in world space, so it has to move back with the world.
        [UnityTest]
        public IEnumerator EveryCoinThrowsItsDustFromOneEffect()
        {
            yield return LoadGame();

            m_ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
            yield return StartRun();
            yield return CollectCoin();
            ParticleSystem dust = FindDust();
            while (dust.IsAlive(true))
            {
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead), "The dust does not go away");
                yield return NextFrame();
            }

            yield return CollectCoin();
            Object.FindAnyObjectByType<FloatingOrigin>().Distance = k_FloatingOriginDistance;
            yield return null;
            Assert.That(ShiftCount, Is.GreaterThan(0), "The world did not move back");
            AssertDustIsAtTheCoin();
        }

        // Moritz, 25.12.2026: crashes and coins vibrate from the start, until the switch in the settings turns it off.
        // Switched on again, it vibrates right away.
        [UnityTest]
        public IEnumerator CrashesAndCoinsVibrateUnlessSwitchedOff()
        {
            yield return LoadGame();

            yield return Tap(FindScreen<MainMenuScreen>().SettingsButton);
            yield return WaitForScreens();
            SettingsScreen settings = FindScreen<SettingsScreen>();
            Assert.That(settings.VibrationToggle.isOn, Is.True, "The switch is off in a new installation");
            yield return Tap(settings.VibrationToggle);
            Assert.That(SaveSystem.Data.IsVibrationOn, Is.False, "The switch does not turn it off");
            AssertSaveIsWritten("The switch was not saved");
            Vibration.VibrateForCoin();
            Vibration.VibrateForCollectible();
            Vibration.VibrateForCrash();
            Assert.That(Vibrations, Is.Empty, "It vibrates though it is switched off");
            yield return Tap(settings.VibrationToggle);
            Assert.That(Vibrations, Has.Count.EqualTo(1), "Switched on, it cannot be felt");
            AssertSaveIsWritten("The switch was not saved");

            yield return Tap(settings.BackButton);
            m_ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
            yield return StartRun();
            Vibrations.Clear();
            yield return CollectCoin();
            Assert.That(Vibrations, Is.EqualTo(new[] { Vibration.Effect.Coin }), "A coin does not vibrate");
            Vibrations.Clear();
            yield return FlyUntilCrash();
            Assert.That(Vibrations, Is.EqualTo(new[] { Vibration.Effect.Crash }), "The crash does not vibrate");
        }

        // Puts a coin in the way of the ship and returns when its dust flies.
        private IEnumerator CollectCoin()
        {
            RunScore runScore = Object.FindAnyObjectByType<RunScore>();
            int coinsBefore = runScore.Coins;
            Transform coin = Object.FindAnyObjectByType<Coin>().transform;
            coin.position = m_ship.position + Vector3.forward * k_CoinDistance;
            m_coinPlace = GetPlace(coin);
            while (runScore.Coins == coinsBefore)
            {
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead),
                    "The ship did not collect the coin in its way");
                yield return NextFrame();
            }

            // The particle that stands for the coin sets off the dust when the particles move on.
            yield return NextFrame();
            yield return NextFrame();
            AssertDustIsAtTheCoin();
        }

        // Effects start at the root of the scene. Before the crash the dust of the coins is the only one.
        private static ParticleSystem FindDust()
        {
            ParticleSystem dust = null;
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.TryGetComponent(out ParticleSystem effect))
                {
                    Assert.That(dust, Is.Null, "A coin brought an effect of its own");
                    dust = effect;
                }
            }

            Assert.That(dust, Is.Not.Null, "The coin threw no dust");
            return dust;
        }

        private void AssertDustIsAtTheCoin()
        {
            ParticleSystem dust = FindDust();
            foreach (ParticleSystem part in dust.GetComponentsInChildren<ParticleSystem>())
            {
                // The effect itself has one particle per coin, which nobody sees.
                if (part == dust)
                {
                    continue;
                }

                ParticleSystem.Particle[] particles = new ParticleSystem.Particle[part.particleCount];
                int count = part.GetParticles(particles);
                Assert.That(count, Is.GreaterThan(0), $"No {part.name} around the coin");
                for (int i = 0; i < count; i++)
                {
                    float place = particles[i].position.z + ShiftedDistance;
                    Assert.That(place, Is.EqualTo(m_coinPlace).Within(k_DustDistance),
                        $"{part.name} far from the coin");
                }
            }
        }
    }
}
