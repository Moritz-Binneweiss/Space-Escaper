using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The collectibles on the track: when one comes, what becomes of it and what a find brings.
    /// </summary>
    public class CollectibleTests : PlayModeTest
    {
        // Flying straight, the ship crashes after about 57 m, right in front of the first section with coins. All of
        // them hang closer than this, so a collectible in the place of one would come too early.
        private const int k_MetersBeyondTheCrash = 110;

        // The next one is on average more than a kilometer away, and never closer than half of that.
        private const int k_MinMetersToNext = 500;

        // In game time.
        private const float k_MaxTimeToShrink = 0.5f;

        // So close that what pops up after the find still comes before the crash.
        private const float k_CloseDistance = 7f;

        private const string k_PlantsId = "Forager";
        private const string k_CollectiblesId = "Collector";

        private Transform m_ship;

        // A collectible that is due lies on the track from the start, in the place of a coin. The ship collects it like
        // one, and it is found from then on, whatever becomes of the run.
        [UnityTest]
        public IEnumerator TheShipFindsACollectibleThatIsDue()
        {
            yield return LoadGameWithCollectible(0);
            Collectible collectible = FindOnlyCollectible();
            foreach (Coin coin in Object.FindObjectsByType<Coin>())
            {
                Assert.That(coin.transform.position, Is.Not.EqualTo(collectible.transform.position),
                    "The coin is still in its place");
            }

            string id = collectible.Data.Id;
            yield return FlyInto(collectible, k_CoinDistance);
            SaveData saved = SaveData.FromJson(File.ReadAllText(SavePath));
            Assert.That(saved.IsCollectibleFound(id), Is.True, "The find is not on disk");
            Assert.That(saved.IsCollectibleViewed(id), Is.False, "It is not new");
            Assert.That(saved.MetersToCollectible, Is.GreaterThanOrEqualTo(k_MinMetersToNext),
                "The next one is due right away");

            float startTime = Time.time;
            while (collectible != null)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToShrink), "It stays on the track");
                yield return NextFrame();
            }
        }

        // Moritz, 30.12.2026: a find shows in the run and on the death screen, if nothing else stands there, and has a
        // sound of its own. The first flight is unlocked before, so the run brings no achievement.
        [UnityTest]
        public IEnumerator AFindShowsInTheRunAndOnTheDeathScreen()
        {
            SaveSystem.Data.UnlockAchievement(k_FirstFlightId);
            yield return LoadGameWithCollectible(0);
            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            Collectible collectible = FindOnlyCollectible();
            CollectibleData data = collectible.Data;
            ListenToEffects();
            yield return FlyInto(collectible, k_CoinDistance);
            AudioBank bank = AudioSystem.Instance.NewSounds;
            Assert.That(PlayedEffects, Has.Exactly(1).EqualTo(bank.CollectibleFound), "The find does not sound once");
            Assert.That(PlayedEffects, Has.None.EqualTo(bank.CoinPickup), "The find sounds like a coin");
            Assert.That(Vibrations, Is.EqualTo(new[] { Vibration.Effect.Collectible }), "The find does not vibrate");

            // The popup comes at the end of the frame of the find.
            yield return null;
            Assert.That(gameMenu.CollectiblePopup.activeSelf, Is.True, "The find does not pop up");
            Assert.That(gameMenu.CollectibleTitleText.text, Is.EqualTo(data.Title), "The popup shows another find");
            Assert.That(gameMenu.CollectibleCountText.text, Is.EqualTo("1 / 11"), "The popup counts the finds wrong");

            yield return FlyUntilCrash();
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            Assert.That(deathMenu.UnlockedCard.activeSelf, Is.False, "The run unlocked an achievement");
            Assert.That(deathMenu.FoundCard.activeSelf, Is.True, "The death screen does not show the find");
            Assert.That(deathMenu.FoundTitleText.text, Is.EqualTo(data.Title), "The card shows another find");
            Assert.That(deathMenu.FoundLabelText.text, Is.EqualTo("NEW COLLECTIBLE"),
                "The card counts more than the one find");
            Assert.That(deathMenu.FoundCountText.text, Is.EqualTo("1 / 11"), "The card counts the finds wrong");
        }

        // The last plant is the last collectible too, so two achievements unlock. Find and achievements share one place
        // in the run, so the find goes before the first of them comes, and on the death screen the achievements have
        // the place.
        [UnityTest]
        public IEnumerator TheLastFindUnlocksItsAchievements()
        {
            SaveSystem.Data.UnlockAchievement(k_FirstFlightId);
            CollectibleData last = null;
            yield return LoadGame();
            foreach (CollectibleData collectible in FindAllCollectibles())
            {
                if (last == null && collectible.Kind == CollectibleKind.Plant)
                {
                    last = collectible;
                }
                else
                {
                    SaveSystem.Data.FindCollectible(collectible.Id);
                }
            }

            yield return LoadGameWithCollectible(0);
            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            Collectible onTrack = FindOnlyCollectible();
            Assert.That(onTrack.Data, Is.EqualTo(last), "The one on the track is not the missing one");
            yield return FlyInto(onTrack, k_CloseDistance);
            SaveData saved = SaveData.FromJson(File.ReadAllText(SavePath));
            Assert.That(saved.IsAchievementUnlocked(k_PlantsId), Is.True, "Finding every plant unlocks nothing");
            Assert.That(saved.IsAchievementUnlocked(k_CollectiblesId), Is.True, "Finding them all unlocks nothing");

            yield return null;
            Assert.That(gameMenu.CollectiblePopup.activeSelf, Is.True, "The find does not pop up");
            Assert.That(gameMenu.CollectibleCountText.text, Is.EqualTo("11 / 11"), "The popup counts the finds wrong");
            while (gameMenu.CollectiblePopup.activeSelf)
            {
                Assert.That(gameMenu.AchievementPopup.activeSelf, Is.False, "The achievement covers the find");
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead), "The find stays up");
                yield return NextFrame();
            }

            yield return null;
            Assert.That(gameMenu.AchievementPopup.activeSelf, Is.True, "The achievement does not follow the find");
            string firstTitle = FindAchievement(k_PlantsId).Title;
            Assert.That(gameMenu.AchievementTitleText.text, Is.EqualTo(firstTitle),
                "Another achievement pops up first");

            yield return FlyUntilCrash();
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            Assert.That(deathMenu.FoundCard.activeSelf, Is.False, "The find covers the achievements");
            Assert.That(deathMenu.UnlockedTitleText.text, Is.EqualTo(firstTitle), "The card shows no achievement");
            Assert.That(deathMenu.UnlockedLabelText.text, Is.EqualTo("ACHIEVEMENT UNLOCKED · +1"),
                "The card does not count the second achievement");
        }

        // Moritz, 31.12.2026: around it drift parts of the ship that lost it. Nobody collects those, the ship flies
        // past them. They stay on the track when the collectible is gone.
        [UnityTest]
        public IEnumerator TheShipFliesPastTheDebris()
        {
            yield return LoadGameWithCollectible(0);
            Collectible collectible = FindOnlyCollectible();
            Transform track = collectible.transform.parent;
            Transform debris = collectible.Debris.transform;
            Transform[] parts = debris.Cast<Transform>().ToArray();
            Assert.That(parts, Is.Not.Empty, "It drifts alone");

            yield return FlyInto(collectible, k_CoinDistance);
            while (collectible != null)
            {
                yield return NextFrame();
            }

            Assert.That(parts.All(part => part != null), Is.True, "The debris went with the collectible");
            Assert.That(debris.parent, Is.EqualTo(track), "The debris does not belong to the track");
            Assert.That(debris.lossyScale.x, Is.EqualTo(1f).Within(k_PlaceTolerance), "The debris shrinks as well");
            while (parts.Any(part => part.position.z > m_ship.position.z))
            {
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead), "The debris is in the way");
                yield return NextFrame();
            }

            Assert.That(parts.All(part => part != null), Is.True, "The ship took a part with it");
        }

        // Moritz, 31.12.2026: the debris is not always the same.
        [UnityTest]
        public IEnumerator TheNextOneDriftsBetweenAnotherWreck()
        {
            yield return LoadGameWithCollectible(0);
            Mesh[] first = GetDebris(FindOnlyCollectible());
            Object.FindAnyObjectByType<CollectibleSpawner>().SpawnAhead();
            yield return null;
            Mesh[] next = GetDebris(FindOnlyCollectible());
            Assert.That(first, Is.Not.Empty, "The first one drifts alone");
            Assert.That(next, Is.Not.Empty, "The next one drifts alone");
            Assert.That(next.Intersect(first), Is.Empty, "Both come from the same wreck");
        }

        // It counts as missed only behind the ship, and comes again another time.
        [UnityTest]
        public IEnumerator TheShipCanMissACollectible()
        {
            yield return LoadGameWithCollectible(0);
            Collectible collectible = FindOnlyCollectible();
            string id = collectible.Data.Id;
            collectible.transform.position = m_ship.position + new Vector3(k_OuterLane, 0f, k_CoinDistance);
            yield return StartRun();
            while (SaveSystem.Data.MetersToCollectible == 0)
            {
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead),
                    "The one the ship flew past still counts as ahead");
                yield return NextFrame();
            }

            Assert.That(collectible.transform.position.z, Is.LessThan(m_ship.position.z), "It was still ahead");
            Assert.That(SaveSystem.Data.IsCollectibleFound(id), Is.False, "The ship flew past it and found it");
            Assert.That(SaveSystem.Data.MetersToCollectible, Is.GreaterThanOrEqualTo(k_MinMetersToNext),
                "The next one is due right away");
        }

        // A crash on the way there takes nothing away: the meters flown count, and the track of the revive has the
        // collectible again, no closer than before.
        [UnityTest]
        public IEnumerator ACrashDoesNotLoseTheCollectibleAhead()
        {
            yield return LoadGameWithCollectible(k_MetersBeyondTheCrash);
            Collectible collectible = FindOnlyCollectible();
            Assert.That(collectible.transform.position.z - m_ship.position.z,
                Is.GreaterThanOrEqualTo(k_MetersBeyondTheCrash), "It comes before it is due");

            yield return StartRun();
            yield return FlyUntilCrash();
            int flown = Object.FindAnyObjectByType<RunScore>().Distance;
            Assert.That(flown, Is.GreaterThan(0));
            Assert.That(SaveSystem.Data.MetersToCollectible, Is.EqualTo(k_MetersBeyondTheCrash - flown),
                "The meters flown do not count");

            yield return Tap(FindScreen<DeathMenuScreen>().ReviveButton);
            Collectible next = FindOnlyCollectible();
            Assert.That(next, Is.Not.SameAs(collectible), "The one on the old track is still there");
            Assert.That(next.transform.position.z - m_ship.position.z,
                Is.GreaterThanOrEqualTo(SaveSystem.Data.MetersToCollectible), "It comes before it is due");
        }

        // The test menu can still put one ahead of the ship then, and only one at a time.
        [UnityTest]
        public IEnumerator NoneComesOnceAllAreFound()
        {
            yield return LoadGame();
            foreach (CollectibleData collectible in FindAllCollectibles())
            {
                SaveSystem.Data.FindCollectible(collectible.Id);
            }

            yield return LoadGameWithCollectible(0);
            Assert.That(Object.FindObjectsByType<Collectible>(), Is.Empty, "One comes twice");

            CollectibleSpawner spawner = Object.FindAnyObjectByType<CollectibleSpawner>();
            Assert.That(spawner.SpawnAhead(), Is.Not.Null, "The test menu finds none");
            CollectibleData last = spawner.SpawnAhead();
            yield return null;
            Assert.That(FindOnlyCollectible().Data, Is.EqualTo(last));
        }

        private IEnumerator LoadGameWithCollectible(int metersAhead)
        {
            SaveSystem.Data.MetersToCollectible = metersAhead;
            yield return LoadGame();
            m_ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
        }

        // Starts the run with the collectible that far ahead of the ship, up to the frame of the find.
        private IEnumerator FlyInto(Collectible collectible, float distance)
        {
            string id = collectible.Data.Id;
            collectible.transform.position = m_ship.position + Vector3.forward * distance;
            yield return StartRun();
            while (!SaveSystem.Data.IsCollectibleFound(id))
            {
                Assert.That(GameManager.Instance.State, Is.Not.EqualTo(GameState.Dead),
                    "The ship did not collect the collectible in its way");
                yield return NextFrame();
            }
        }

        private static Mesh[] GetDebris(Collectible collectible)
        {
            return collectible.Debris.GetComponentsInChildren<MeshFilter>().Select(part => part.sharedMesh).ToArray();
        }

        private static Collectible FindOnlyCollectible()
        {
            Collectible[] collectibles = Object.FindObjectsByType<Collectible>();
            Assert.That(collectibles, Has.Length.EqualTo(1), "There should be one collectible on the track");
            return collectibles[0];
        }
    }
}
