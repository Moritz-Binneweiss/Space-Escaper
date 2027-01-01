using NUnit.Framework;

namespace SpaceEscaper.Tests
{
    public class SaveDataTests
    {
        private const string k_StarterShip = "AristocratSkin1";
        private const string k_CheapShip = "AristocratSkin2";
        private const string k_ExpensiveShip = "FreeterSkin1";
        private const string k_LastShip = "VagorSkin3";

        private static readonly string[] s_knownShips = { k_StarterShip, k_CheapShip, k_ExpensiveShip, k_LastShip };

        [TestCase(null)]
        [TestCase("")]
        [TestCase("{}")]
        public void NewInstallationStartsWithDefaults(string json)
        {
            SaveData saveData = SaveData.FromJson(json);

            saveData.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(saveData.Coins, Is.EqualTo(0));
            Assert.That(saveData.Highscore, Is.EqualTo(0));
            Assert.That(saveData.CurrentShipId, Is.EqualTo(k_StarterShip));
            Assert.That(saveData.IsShipUnlocked(k_StarterShip), Is.True);
            Assert.That(saveData.IsShipUnlocked(k_CheapShip), Is.False);
            Assert.That(saveData.IsClassicMode, Is.False);
            Assert.That(saveData.IsMusicMuted, Is.False);
            Assert.That(saveData.IsSfxMuted, Is.False);
            Assert.That(saveData.MusicVolume, Is.EqualTo(1f));
            Assert.That(saveData.SfxVolume, Is.EqualTo(1f));
        }

        [Test]
        public void SaveCarriesVersionNumber()
        {
            string json = SaveData.FromJson(null).ToJson();

            StringAssert.Contains("\"m_version\": 2", json);
        }

        // A save of version 1, which stored ships as numbers.
        [Test]
        public void OlderSaveStartsOver()
        {
            SaveData saveData = SaveData.FromJson("{\"m_version\": 1, \"m_coins\": 264, \"m_highscore\": 3890, "
                + "\"m_currentShip\": 4, \"m_unlockedShips\": [1, 4]}");

            saveData.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(saveData.Coins, Is.EqualTo(0));
            Assert.That(saveData.Highscore, Is.EqualTo(0));
            Assert.That(saveData.CurrentShipId, Is.EqualTo(k_StarterShip));
        }

        [TestCase("")]
        [TestCase("NoSuchShip")]
        [TestCase("aristocratskin2")]
        public void UnknownShipFallsBackToStarterShip(string shipId)
        {
            SaveData saveData = SaveData.FromJson("{\"m_currentShipId\": \"" + shipId + "\"}");

            saveData.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(saveData.CurrentShipId, Is.EqualTo(k_StarterShip));
            Assert.That(saveData.IsShipUnlocked(k_StarterShip), Is.True);
        }

        [Test]
        public void StarterShipAndFlownShipCountAsBought()
        {
            SaveData saveData = SaveData.FromJson(
                "{\"m_currentShipId\": \"" + k_LastShip + "\", \"m_unlockedShipIds\": []}");

            saveData.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(saveData.CurrentShipId, Is.EqualTo(k_LastShip));
            Assert.That(saveData.IsShipUnlocked(k_LastShip), Is.True);
            Assert.That(saveData.IsShipUnlocked(k_StarterShip), Is.True);
        }

        [TestCase(1000, 250)]
        [TestCase(750, 0)]
        public void PurchaseSpendsCoinsAndUnlocksShip(int coins, int coinsLeft)
        {
            SaveData saveData = CreateSaveWithCoins(coins);

            bool isBought = saveData.TryBuyShip(k_ExpensiveShip, 750);

            Assert.That(isBought, Is.True);
            Assert.That(saveData.Coins, Is.EqualTo(coinsLeft));
            Assert.That(saveData.IsShipUnlocked(k_ExpensiveShip), Is.True);
        }

        [Test]
        public void PurchaseWithoutEnoughCoinsChangesNothing()
        {
            SaveData saveData = CreateSaveWithCoins(749);

            bool isBought = saveData.TryBuyShip(k_ExpensiveShip, 750);

            Assert.That(isBought, Is.False);
            Assert.That(saveData.Coins, Is.EqualTo(749));
            Assert.That(saveData.IsShipUnlocked(k_ExpensiveShip), Is.False);
        }

        [Test]
        public void OwnedShipIsNotBoughtAgain()
        {
            SaveData saveData = CreateSaveWithCoins(1000);
            saveData.TryBuyShip(k_ExpensiveShip, 750);

            bool isBought = saveData.TryBuyShip(k_ExpensiveShip, 750);

            Assert.That(isBought, Is.False);
            Assert.That(saveData.Coins, Is.EqualTo(250));
        }

        [Test]
        public void PurchaseSurvivesSaveAndLoad()
        {
            SaveData saveData = CreateSaveWithCoins(300);
            saveData.TryBuyShip(k_CheapShip, 250);
            saveData.SelectShip(k_CheapShip);

            SaveData loaded = SaveData.FromJson(saveData.ToJson());
            loaded.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(loaded.Coins, Is.EqualTo(50));
            Assert.That(loaded.CurrentShipId, Is.EqualTo(k_CheapShip));
            Assert.That(loaded.IsShipUnlocked(k_CheapShip), Is.True);
        }

        [Test]
        public void HighscoreOnlyGoesUp()
        {
            SaveData saveData = SaveData.FromJson(null);

            saveData.RecordScore(500);
            saveData.RecordScore(300);

            Assert.That(saveData.Highscore, Is.EqualTo(500));
        }

        [Test]
        public void AudioSettingsSurviveSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.IsMusicMuted = true;
            saveData.IsSfxMuted = true;
            saveData.MusicVolume = 0.25f;
            saveData.SfxVolume = 0.75f;

            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.IsMusicMuted, Is.True);
            Assert.That(loaded.IsSfxMuted, Is.True);
            Assert.That(loaded.MusicVolume, Is.EqualTo(0.25f));
            Assert.That(loaded.SfxVolume, Is.EqualTo(0.75f));
        }

        [Test]
        public void AchievementsSurviveSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.RecordFlight(true);
            saveData.RecordFlight(false);
            saveData.RecordCoin();
            saveData.RecordCrash(812);
            saveData.UnlockAchievement("Liftoff");
            saveData.UnlockAchievement("ItsWorking");
            saveData.TryClaimAchievement("Liftoff", 11);

            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.Flights, Is.EqualTo(2));
            Assert.That(loaded.FlightsInBoughtShips, Is.EqualTo(1));
            Assert.That(loaded.CoinsCollected, Is.EqualTo(1));
            Assert.That(loaded.Crashes, Is.EqualTo(1));
            Assert.That(loaded.LongestRun, Is.EqualTo(812));
            Assert.That(loaded.IsAchievementUnlocked("ItsWorking"), Is.True);
            Assert.That(loaded.IsAchievementClaimed("ItsWorking"), Is.False);
            Assert.That(loaded.IsAchievementClaimed("Liftoff"), Is.True);
            Assert.That(loaded.Coins, Is.EqualTo(11));
        }

        [Test]
        public void CollectiblesSurviveSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.FindCollectible("Logbook1");
            saveData.FindCollectible("Yucao");
            saveData.ViewCollectible("Yucao");
            saveData.MetersToCollectible = 900;
            saveData.FlyTowardsCollectible(250);

            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.IsCollectibleFound("Logbook1"), Is.True);
            Assert.That(loaded.IsCollectibleViewed("Logbook1"), Is.False);
            Assert.That(loaded.IsCollectibleFound("Yucao"), Is.True);
            Assert.That(loaded.IsCollectibleViewed("Yucao"), Is.True);
            Assert.That(loaded.IsCollectibleFound("Ampuloris"), Is.False);
            Assert.That(loaded.MetersToCollectible, Is.EqualTo(650));
        }

        // New means found and not looked at yet, so one that is not found cannot be.
        [Test]
        public void ACollectibleIsNewFromTheFindUntilItsPageOpens()
        {
            SaveData saveData = SaveData.FromJson(null);
            Assert.That(saveData.IsCollectibleNew("Yucao"), Is.False);

            saveData.FindCollectible("Yucao");
            Assert.That(saveData.IsCollectibleNew("Yucao"), Is.True);

            saveData.ViewCollectible("Yucao");
            Assert.That(saveData.IsCollectibleNew("Yucao"), Is.False);
            Assert.That(saveData.IsCollectibleFound("Yucao"), Is.True);
        }

        // Before the game has drawn how far the first one is, no flight brings it closer. It would be due right away.
        [Test]
        public void TheWayToTheNextCollectibleEndsAtZero()
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.FlyTowardsCollectible(100);
            Assert.That(saveData.HasMetersToCollectible, Is.False);

            saveData.MetersToCollectible = 60;
            saveData.FlyTowardsCollectible(100);
            Assert.That(saveData.HasMetersToCollectible, Is.True);
            Assert.That(saveData.MetersToCollectible, Is.Zero);
        }

        // Achievements and collectibles came with new fields and without a new version, so a save from before them
        // loads as it is, with nothing counted or found yet.
        [Test]
        public void SaveFromBeforeTheAchievementsKeepsWhatItHas()
        {
            SaveData saveData = SaveData.FromJson("{\"m_version\": 2, \"m_coins\": 264, \"m_highscore\": 3890, "
                + "\"m_currentShipId\": \"" + k_CheapShip + "\", \"m_unlockedShipIds\": [\"" + k_CheapShip + "\"]}");

            saveData.RepairShips(k_StarterShip, s_knownShips);

            Assert.That(saveData.Coins, Is.EqualTo(264));
            Assert.That(saveData.Highscore, Is.EqualTo(3890));
            Assert.That(saveData.IsShipUnlocked(k_CheapShip), Is.True);
            Assert.That(saveData.Flights, Is.Zero);
            Assert.That(saveData.Crashes, Is.Zero);
            Assert.That(saveData.CoinsCollected, Is.Zero);
            Assert.That(saveData.IsAchievementUnlocked("Liftoff"), Is.False);
            Assert.That(saveData.IsCollectibleFound("Logbook1"), Is.False);
            Assert.That(saveData.HasMetersToCollectible, Is.False);
            Assert.That(saveData.ColorwayId, Is.Empty);
            Assert.That(saveData.LanguageId, Is.Empty);
            Assert.That(saveData.IsVibrationOn, Is.True);
        }

        [Test]
        public void ClassicModeSurvivesSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.IsClassicMode = true;

            Assert.That(SaveData.FromJson(saveData.ToJson()).IsClassicMode, Is.True);
        }

        [Test]
        public void ColorwaySurvivesSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            Assert.That(saveData.ColorwayId, Is.Empty, "A new installation has chosen a colorway");

            saveData.ColorwayId = "Nebula";
            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.ColorwayId, Is.EqualTo("Nebula"));
        }

        // Until a language is chosen, the UI shows the one the phone is set to.
        [Test]
        public void LanguageSurvivesSaveAndLoad()
        {
            SaveData saveData = SaveData.FromJson(null);
            Assert.That(saveData.LanguageId, Is.Empty, "A new installation has chosen a language");

            saveData.LanguageId = "de";
            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.LanguageId, Is.EqualTo("de"));
        }

        // Moritz, 25.12.2026: crashes and coins vibrate from the start, the settings switch it off.
        [Test]
        public void VibrationIsOnUntilSwitchedOff()
        {
            SaveData saveData = SaveData.FromJson(null);
            Assert.That(saveData.IsVibrationOn, Is.True, "A new installation does not vibrate");

            saveData.IsVibrationOn = false;
            SaveData loaded = SaveData.FromJson(saveData.ToJson());

            Assert.That(loaded.IsVibrationOn, Is.False);
        }

        private static SaveData CreateSaveWithCoins(int coins)
        {
            SaveData saveData = SaveData.FromJson(null);
            saveData.AddCoins(coins);
            return saveData;
        }
    }
}
