using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

namespace SpaceEscaper.Tests
{
    public class AchievementCatalogTests
    {
        private const string k_CatalogPath = "Assets/Data/Achievements/AchievementCatalog.asset";
        private const string k_LanguageCatalogPath = "Assets/Data/Languages/LanguageCatalog.asset";

        // These take all there are of something.
        private static readonly AchievementGoal[] s_goalsWithoutTarget =
        {
            AchievementGoal.ShipsOwned, AchievementGoal.Logbooks, AchievementGoal.PlanetaryDataCards,
            AchievementGoal.Plants, AchievementGoal.Collectibles, AchievementGoal.OtherAchievements,
        };

        private AchievementCatalog m_catalog;

        [SetUp]
        public void LoadCatalog()
        {
            m_catalog = AssetDatabase.LoadAssetAtPath<AchievementCatalog>(k_CatalogPath);
        }

        [Test]
        public void CatalogListsEveryAchievementOnce()
        {
            string[] assets = AssetDatabase.FindAssets("t:" + nameof(AchievementData), new[] { "Assets" });
            HashSet<AchievementData> listed = new HashSet<AchievementData>(m_catalog.Achievements);

            Assert.That(m_catalog.Achievements, Has.None.Null);
            Assert.That(listed.Count, Is.EqualTo(m_catalog.Achievements.Count), "An achievement is listed twice.");
            Assert.That(listed.Count, Is.EqualTo(assets.Length), "An achievement asset is missing in the catalog.");
        }

        [Test]
        public void AchievementIdsAreSetAndUnique()
        {
            HashSet<string> ids = new HashSet<string>();
            foreach (AchievementData achievement in m_catalog.Achievements)
            {
                Assert.That(achievement.Id, Is.Not.Empty, $"{achievement.name} has no ID");
                Assert.That(ids.Add(achievement.Id), Is.True, $"The ID {achievement.Id} is used twice");
            }
        }

        // Titles are capitals, like everything else in Audiowide. A description that names its target needs one, or
        // it would read like Crash 0 times.
        [Test]
        public void EveryAchievementHasTitleDescriptionIconAndReward()
        {
            LanguageData language = AssetDatabase.LoadAssetAtPath<LanguageCatalog>(k_LanguageCatalogPath).Default;
            LanguageTexts texts = new LanguageTexts(language.Texts.text);
            foreach (AchievementData achievement in m_catalog.Achievements)
            {
                Assert.That(achievement.Title, Is.Not.Empty, $"{achievement.name} has no title");
                Assert.That(achievement.Title, Is.EqualTo(achievement.Title.ToUpperInvariant()),
                    $"The title of {achievement.name} is not in capitals");
                Assert.That(texts.Contains(achievement.DescriptionKey), Is.True,
                    $"{achievement.name} has no description in {language.name}");
                Assert.That(texts.Get(achievement.DescriptionKey).Contains("{0}") && achievement.Target == 0,
                    Is.False, $"The description of {achievement.name} names a target it does not have");
                Assert.That(texts.Contains(achievement.ProgressKey), Is.True,
                    $"{achievement.name} has no text for its progress in {language.name}");
                Assert.That(achievement.Icon, Is.Not.Null, $"{achievement.name} has no icon");
                Assert.That(achievement.Reward, Is.GreaterThan(0), $"{achievement.name} pays out nothing");
            }
        }

        // Where an achievement takes all there are, nothing reads its target, which would only mislead.
        [Test]
        public void TargetIsSetWhereItCounts()
        {
            foreach (AchievementData achievement in m_catalog.Achievements)
            {
                if (System.Array.IndexOf(s_goalsWithoutTarget, achievement.Goal) >= 0)
                {
                    Assert.That(achievement.Target, Is.Zero, $"{achievement.name} takes all, its target is not read");
                }
                else
                {
                    Assert.That(achievement.Target, Is.GreaterThan(0), $"{achievement.name} has no target");
                }
            }
        }

        // Everything they count is in the game. One that comes later would hold up the one for all the others too.
        [Test]
        public void NoneComesLater()
        {
            foreach (AchievementData achievement in m_catalog.Achievements)
            {
                Assert.That(achievement.IsComingSoon, Is.False, $"{achievement.name} still comes later");
            }
        }
    }
}
