using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Everything the game keeps between sessions: coins, highscore, ships, audio settings, the achievements, the
    /// collectibles, the colorway and language of the UI, whether the Classic Mode is on and whether the phone
    /// vibrates.
    /// <see cref="SaveSystem"/> stores it as one JSON file.
    /// </summary>
    /// <remarks>
    /// The field names are the keys in the file. A renamed field loses its value in
    /// existing saves, unless it gets [FormerlySerializedAs].
    /// </remarks>
    [Serializable]
    public class SaveData
    {
        // Written into every save, so the game can tell a save of another version.
        private const int k_CurrentVersion = 2;

        // No collectible can be this far away, so it stands for a distance that has not been drawn yet.
        private const int k_NoMeters = -1;

        [SerializeField] private int m_version = k_CurrentVersion;
        [SerializeField] private int m_coins;
        [SerializeField] private int m_highscore;
        [SerializeField] private string m_currentShipId = "";
        [SerializeField] private List<string> m_unlockedShipIds = new List<string>();
        [SerializeField] private bool m_isClassicMode;
        [SerializeField] private bool m_isMusicMuted;
        [SerializeField] private bool m_isSfxMuted;
        [SerializeField] private float m_musicVolume = 1f;
        [SerializeField] private float m_sfxVolume = 1f;
        [SerializeField] private int m_flights;
        [SerializeField] private int m_flightsInBoughtShips;
        [SerializeField] private int m_crashes;
        [SerializeField] private int m_longestRun;
        [SerializeField] private int m_coinsCollected;
        [SerializeField] private List<string> m_unlockedAchievementIds = new List<string>();
        [SerializeField] private List<string> m_claimedAchievementIds = new List<string>();
        [SerializeField] private List<string> m_foundCollectibleIds = new List<string>();
        [SerializeField] private List<string> m_viewedCollectibleIds = new List<string>();
        [SerializeField] private int m_metersToCollectible = k_NoMeters;
        [SerializeField] private string m_colorwayId = "";
        [SerializeField] private string m_languageId = "";
        [SerializeField] private bool m_isVibrationOn = true;

        public int Coins => m_coins;
        public int Highscore => m_highscore;
        public string CurrentShipId => m_currentShipId;

        /// <summary>
        /// Runs started, from the main menu or with Play again. A revive goes on with the run.
        /// </summary>
        public int Flights => m_flights;

        /// <summary>
        /// Runs started in a ship other than the starter ship, so in one that was bought.
        /// </summary>
        public int FlightsInBoughtShips => m_flightsInBoughtShips;

        public int Crashes => m_crashes;

        /// <summary>
        /// Meters of the longest run so far.
        /// </summary>
        public int LongestRun => m_longestRun;

        /// <summary>
        /// Coins collected in runs, without the rewards of achievements.
        /// </summary>
        public int CoinsCollected => m_coinsCollected;

        /// <summary>
        /// Meters left to the next collectible, over as many runs as it takes. At 0 the next place on the track brings
        /// one.
        /// </summary>
        public int MetersToCollectible
        {
            get => m_metersToCollectible;
            set => m_metersToCollectible = value;
        }

        /// <summary>
        /// False in a new save, until the game has drawn how far away the first collectible is.
        /// </summary>
        public bool HasMetersToCollectible => m_metersToCollectible != k_NoMeters;

        /// <summary>
        /// Whether the next scene that loads shows the original of 2020. What the game shows now is
        /// <see cref="ClassicMode.IsOn"/>.
        /// </summary>
        public bool IsClassicMode
        {
            get => m_isClassicMode;
            set => m_isClassicMode = value;
        }

        public bool IsMusicMuted
        {
            get => m_isMusicMuted;
            set => m_isMusicMuted = value;
        }

        public bool IsSfxMuted
        {
            get => m_isSfxMuted;
            set => m_isSfxMuted = value;
        }

        /// <summary>
        /// Position of the music slider from 0 to 1, not the amplitude, so the
        /// handle comes back where the player left it.
        /// </summary>
        public float MusicVolume
        {
            get => m_musicVolume;
            set => m_musicVolume = value;
        }

        /// <summary>
        /// Position of the slider for the sound effects, like <see cref="MusicVolume"/>.
        /// </summary>
        public float SfxVolume
        {
            get => m_sfxVolume;
            set => m_sfxVolume = value;
        }

        /// <summary>
        /// The ID of the chosen colorway, empty until one is chosen.
        /// </summary>
        public string ColorwayId
        {
            get => m_colorwayId;
            set => m_colorwayId = value;
        }

        /// <summary>
        /// The ID of the chosen language, empty until one is chosen. Until then the UI shows the language the phone is
        /// set to.
        /// </summary>
        public string LanguageId
        {
            get => m_languageId;
            set => m_languageId = value;
        }

        public bool IsVibrationOn
        {
            get => m_isVibrationOn;
            set => m_isVibrationOn = value;
        }

        /// <summary>
        /// Reads a save from JSON. Fields missing in the JSON keep their defaults, so
        /// null or an empty string gives the save of a new installation, and so does a
        /// save of another version.
        /// </summary>
        /// <remarks>
        /// Saves of other versions start over instead of being converted, as long as
        /// there are only test saves. From the store release on, convert them here.
        /// </remarks>
        public static SaveData FromJson(string json)
        {
            SaveData saveData = new SaveData();
            if (string.IsNullOrEmpty(json))
            {
                return saveData;
            }

            JsonUtility.FromJsonOverwrite(json, saveData);
            return saveData.m_version == k_CurrentVersion ? saveData : new SaveData();
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(this, true);
        }

        public void AddCoins(int coins)
        {
            m_coins += coins;
        }

        /// <summary>
        /// Keeps the score of a run as the new highscore if it beats the old one.
        /// </summary>
        public void RecordScore(int score)
        {
            m_highscore = Mathf.Max(m_highscore, score);
        }

        public bool IsShipUnlocked(string shipId)
        {
            return m_unlockedShipIds.Contains(shipId);
        }

        /// <summary>
        /// Buys a ship that is not owned yet, if the coins are enough. Spends the
        /// coins and unlocks the ship, both or neither.
        /// </summary>
        public bool TryBuyShip(string shipId, int price)
        {
            if (IsShipUnlocked(shipId) || m_coins < price)
            {
                return false;
            }

            m_coins -= price;
            UnlockShip(shipId);
            return true;
        }

        public void SelectShip(string shipId)
        {
            m_currentShipId = shipId;
        }

        public void RecordFlight(bool isBoughtShip)
        {
            m_flights++;
            if (isBoughtShip)
            {
                m_flightsInBoughtShips++;
            }
        }

        /// <summary>
        /// Counts a coin collected in a run, as it is collected.
        /// </summary>
        public void RecordCoin()
        {
            m_coinsCollected++;
        }

        /// <summary>
        /// Keeps the distance of the run so far if it is the longest, while the run goes on.
        /// </summary>
        public void RecordRunDistance(int runDistance)
        {
            m_longestRun = Mathf.Max(m_longestRun, runDistance);
        }

        /// <summary>
        /// Counts a crash and keeps the distance of the run if it is the longest. A revive goes on with the run, so
        /// its next crash brings the distance of the whole run.
        /// </summary>
        public void RecordCrash(int runDistance)
        {
            m_crashes++;
            RecordRunDistance(runDistance);
        }

        public bool IsAchievementUnlocked(string achievementId)
        {
            return m_unlockedAchievementIds.Contains(achievementId);
        }

        public bool IsAchievementClaimed(string achievementId)
        {
            return m_claimedAchievementIds.Contains(achievementId);
        }

        public void UnlockAchievement(string achievementId)
        {
            if (!IsAchievementUnlocked(achievementId))
            {
                m_unlockedAchievementIds.Add(achievementId);
            }
        }

        /// <summary>
        /// Pays out the reward of an unlocked achievement, once.
        /// </summary>
        public bool TryClaimAchievement(string achievementId, int reward)
        {
            if (!IsAchievementUnlocked(achievementId) || IsAchievementClaimed(achievementId))
            {
                return false;
            }

            m_claimedAchievementIds.Add(achievementId);
            m_coins += reward;
            return true;
        }

        /// <summary>
        /// Counts down the meters to the next collectible by those just flown.
        /// </summary>
        public void FlyTowardsCollectible(int meters)
        {
            if (HasMetersToCollectible)
            {
                m_metersToCollectible = Mathf.Max(0, m_metersToCollectible - meters);
            }
        }

        public bool IsCollectibleFound(string collectibleId)
        {
            return m_foundCollectibleIds.Contains(collectibleId);
        }

        public void FindCollectible(string collectibleId)
        {
            if (!IsCollectibleFound(collectibleId))
            {
                m_foundCollectibleIds.Add(collectibleId);
            }
        }

        /// <summary>
        /// Whether the player has looked at a collectible since finding it. Until then it is new.
        /// </summary>
        public bool IsCollectibleViewed(string collectibleId)
        {
            return m_viewedCollectibleIds.Contains(collectibleId);
        }

        public bool IsCollectibleNew(string collectibleId)
        {
            return IsCollectibleFound(collectibleId) && !IsCollectibleViewed(collectibleId);
        }

        public void ViewCollectible(string collectibleId)
        {
            if (!IsCollectibleViewed(collectibleId))
            {
                m_viewedCollectibleIds.Add(collectibleId);
            }
        }

        /// <summary>
        /// Puts the ships of a loaded save in order: an unknown ship falls back to
        /// the starter ship, and the starter ship and the ship being flown always
        /// count as bought. A new save gets the starter ship this way.
        /// </summary>
        /// <remarks>
        /// An unknown ship would leave the game without a ship to show, and a ship
        /// flown without being in the list would be locked again after switching to
        /// another one.
        /// </remarks>
        public void RepairShips(string starterShipId, ICollection<string> knownShipIds)
        {
            if (!knownShipIds.Contains(m_currentShipId))
            {
                m_currentShipId = starterShipId;
            }

            UnlockShip(starterShipId);
            UnlockShip(m_currentShipId);
        }

        private void UnlockShip(string shipId)
        {
            if (!IsShipUnlocked(shipId))
            {
                m_unlockedShipIds.Add(shipId);
            }
        }
    }
}
