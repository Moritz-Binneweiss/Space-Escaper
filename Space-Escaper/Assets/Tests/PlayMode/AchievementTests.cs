using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// Achievements from the moment a run unlocks them to their reward.
    /// </summary>
    public class AchievementTests : PlayModeTest
    {
        private const string k_ThirdCrashId = "AnotherHappyLanding";
        private const string k_CoinsId = "MoneyMoneyMoney";

        // A popup of the run drops in from 14 units above its place in 0.5 s.
        private const float k_DropDuration = 0.5f;
        private const float k_DropHeight = 14f;

        // A save with two crashes, so the first run unlocks two achievements: the first flight as it starts and the
        // third crash as it ends. Their rewards wait on the medal in the main menu and at the top of the achievements
        // screen, and each is paid out once. What the crash unlocks shows only on the card of the death screen, not as
        // a popup of the run, whose screen is still up then.
        [UnityTest]
        public IEnumerator RewardsWaitOnTheMedalUntilTheyAreClaimed()
        {
            SaveSystem.Data.RecordCrash(0);
            SaveSystem.Data.RecordCrash(0);
            yield return LoadGame();

            MainMenuScreen mainMenu = FindScreen<MainMenuScreen>();
            Assert.That(mainMenu.RewardsBadge.activeSelf, Is.False, "A save without achievements has rewards to claim");
            yield return Tap(mainMenu.StartButton);
            yield return FlyUntilCrash();
            Assert.That(FindScreen<GameMenuScreen>().AchievementPopup.activeSelf, Is.False,
                "What the crash unlocked pops up in the run");
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            Assert.That(deathMenu.UnlockedTitleText.text, Is.EqualTo(FindAchievement(k_FirstFlightId).Title),
                "The card does not show the first achievement of the run");
            Assert.That(deathMenu.UnlockedLabelText.text, Is.EqualTo("ACHIEVEMENT UNLOCKED · +1"),
                "The card does not count the second achievement of the run");
            GameManager crashedRun = GameManager.Instance;
            yield return Tap(deathMenu.MenuButton);
            yield return WaitForReload(crashedRun);

            mainMenu = FindScreen<MainMenuScreen>();
            Assert.That(mainMenu.RewardsBadge.activeSelf, Is.True, "The medal does not show the rewards to claim");
            Assert.That(mainMenu.RewardsText.text, Is.EqualTo("2"), "The medal counts the rewards wrong");
            yield return Tap(mainMenu.AchievementsButton);

            // The screen takes taps once it has been drawn, a frame later.
            yield return null;
            AchievementsScreen achievements = FindScreen<AchievementsScreen>();
            AchievementEntry entry = achievements.Entries[0];
            Assert.That(entry.Achievement.Id, Is.EqualTo(k_FirstFlightId), "The first flight is not at the top");
            Assert.That(achievements.Entries[1].Achievement.Id, Is.EqualTo(k_ThirdCrashId),
                "The second reward to claim is not right after the first");
            int coins = SaveSystem.Data.Coins;
            yield return Tap(entry.ClaimButton);
            Assert.That(SaveSystem.Data.Coins, Is.EqualTo(coins + entry.Achievement.Reward),
                "The reward was not paid out");
            Assert.That(SaveSystem.Data.IsAchievementClaimed(k_FirstFlightId), Is.True,
                "The reward is not marked claimed");
            Assert.That(entry.ClaimButton.gameObject.activeInHierarchy, Is.False, "The reward can be claimed again");
            AssertSaveIsWritten("The claim was not saved");

            yield return Tap(achievements.BackButton);
            Assert.That(mainMenu.RewardsText.text, Is.EqualTo("1"), "The medal still counts the claimed reward");
            Assert.That(SaveSystem.Data.Coins, Is.EqualTo(coins + entry.Achievement.Reward),
                "Going back changed the coins");
        }

        // A save one coin short of the achievement for coins, and a coin put in the way of the ship, as the straight
        // way to the first obstacle has none. The first flight drops in as the run starts, the coins as soon as the
        // first flight has risen out again. What unlocks in the middle of the run is saved at once, and the longest run
        // counts while the run grows. Each achievement sounds as it pops up, and the beaten highscore once.
        [UnityTest]
        public IEnumerator AchievementsPopUpAsTheRunUnlocksThem()
        {
            yield return LoadGame();

            AchievementData coinsAchievement = FindAchievement(k_CoinsId);
            for (int i = 1; i < coinsAchievement.Target; i++)
            {
                SaveSystem.Data.RecordCoin();
            }

            GameMenuScreen gameMenu = FindScreen<GameMenuScreen>();
            RunScore runScore = Object.FindAnyObjectByType<RunScore>();
            Transform ship = Object.FindAnyObjectByType<PlayerMotor>().transform;
            ListenToEffects();
            yield return StartRun();

            // The popup comes at the end of the frame of the tap and drops in from above while it fades in.
            yield return null;
            Assert.That(gameMenu.AchievementPopup.activeSelf, Is.True, "The first flight does not pop up");
            Assert.That(gameMenu.AchievementTitleText.text, Is.EqualTo(FindAchievement(k_FirstFlightId).Title),
                "The popup shows another achievement than the first flight");
            CanvasGroup popup = gameMenu.AchievementPopup.GetComponent<CanvasGroup>();
            RectTransform popupPlace = (RectTransform)gameMenu.AchievementPopup.transform;
            float startHeight = popupPlace.anchoredPosition.y;
            Assert.That(popup.alpha, Is.LessThan(0.5f), "The popup does not fade in");
            float dropEnd = Time.time + k_DropDuration;
            while (Time.time < dropEnd)
            {
                yield return NextFrame();
            }

            Assert.That(popup.alpha, Is.EqualTo(1f), "The popup does not finish fading in");
            Assert.That(startHeight - popupPlace.anchoredPosition.y, Is.GreaterThan(k_DropHeight / 2f),
                "The popup does not drop in from above");
            float restHeight = popupPlace.anchoredPosition.y;
            string firstFlightTitle = gameMenu.AchievementTitleText.text;
            bool hasRisenOut = false;

            Coin coin = Object.FindAnyObjectByType<Coin>();
            Assert.That(coin, Is.Not.Null, "No coin on the track");
            coin.transform.position = ship.position + Vector3.forward * k_CoinDistance;

            float startTime = Time.time;
            int lastDistance = 0;
            bool isCoinChecked = false;
            bool hasCoinsPoppedUp = false;
            while (GameManager.Instance.State != GameState.Dead)
            {
                Assert.That(Time.time - startTime, Is.LessThan(k_MaxTimeToCrash), "No crash flying straight");
                Assert.That(SaveSystem.Data.LongestRun, Is.GreaterThanOrEqualTo(lastDistance),
                    "The longest run does not count while the run grows");
                if (runScore.Coins > 0 && !isCoinChecked)
                {
                    isCoinChecked = true;
                    Assert.That(SaveSystem.Data.IsAchievementUnlocked(k_CoinsId), Is.True,
                        "The coin did not unlock its achievement in the run");
                    AssertSavedFileHas(k_CoinsId, "The achievement of the coin was not saved at once");
                }

                // Its time up, the first flight rises while it fades out, before the coins drop in.
                bool isFirstFlightUp = gameMenu.AchievementPopup.activeSelf
                    && gameMenu.AchievementTitleText.text == firstFlightTitle;
                hasRisenOut |= isFirstFlightUp && popup.alpha < 1f && popupPlace.anchoredPosition.y > restHeight;
                hasCoinsPoppedUp |= gameMenu.AchievementPopup.activeSelf
                    && gameMenu.AchievementTitleText.text == coinsAchievement.Title;
                lastDistance = runScore.Distance;
                yield return NextFrame();
            }

            Assert.That(isCoinChecked, Is.True, "The ship did not collect the coin in its way");
            Assert.That(hasRisenOut, Is.True, "The first flight does not rise out of sight");
            Assert.That(hasCoinsPoppedUp, Is.True, "The coins did not pop up after the first flight");
            AudioBank bank = AudioSystem.Instance.NewSounds;
            Assert.That(PlayedEffects, Has.Exactly(2).EqualTo(bank.AchievementUnlocked),
                "Not every achievement sounds as it pops up");
            Assert.That(PlayedEffects, Has.Exactly(1).EqualTo(bank.NewHighscore),
                "The beaten highscore does not sound once");
            yield return WaitForScreens();
            DeathMenuScreen deathMenu = FindScreen<DeathMenuScreen>();
            Assert.That(deathMenu.UnlockedTitleText.text, Is.EqualTo(FindAchievement(k_FirstFlightId).Title),
                "The card does not show the first achievement of the run");
            Assert.That(deathMenu.UnlockedLabelText.text, Is.EqualTo("ACHIEVEMENT UNLOCKED · +1"),
                "The card does not count the achievement of the coin");
        }

        // The file on disk, not the save in memory, whose longest run grows with every meter of the run.
        private void AssertSavedFileHas(string achievementId, string message)
        {
            Assert.That(File.Exists(SavePath), Is.True, message);
            SaveData saved = SaveData.FromJson(File.ReadAllText(SavePath));
            Assert.That(saved.IsAchievementUnlocked(achievementId), Is.True, message);
        }
    }
}
