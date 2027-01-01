using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    public class CollectibleCatalogTests
    {
        private const string k_CatalogPath = "Assets/Data/Collectibles/CollectibleCatalog.asset";
        private const string k_TrackPrefabPath = "Assets/Prefabs/Collectibles/2026/Collectible.prefab";
        private const string k_CoinPrefabPath = "Assets/Prefabs/Coin/Coin.prefab";
        private const string k_LanguageCatalogPath = "Assets/Data/Languages/LanguageCatalog.asset";
        private const int k_MinEntriesOfALogbook = 3;
        private const int k_EntriesOfACardOrPlant = 2;

        private CollectibleCatalog m_catalog;

        [SetUp]
        public void LoadCatalog()
        {
            m_catalog = AssetDatabase.LoadAssetAtPath<CollectibleCatalog>(k_CatalogPath);
        }

        [Test]
        public void CatalogListsEveryCollectibleOnce()
        {
            string[] assets = AssetDatabase.FindAssets("t:" + nameof(CollectibleData), new[] { "Assets" });
            HashSet<CollectibleData> listed = new HashSet<CollectibleData>(m_catalog.Collectibles);

            Assert.That(m_catalog.Collectibles, Has.None.Null);
            Assert.That(listed.Count, Is.EqualTo(m_catalog.Collectibles.Count), "A collectible is listed twice.");
            Assert.That(listed.Count, Is.EqualTo(assets.Length), "A collectible asset is missing in the catalog.");
        }

        [Test]
        public void CollectibleIdsAreSetAndUnique()
        {
            HashSet<string> ids = new HashSet<string>();
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                Assert.That(collectible.Id, Is.Not.Empty, $"{collectible.name} has no ID");
                Assert.That(ids.Add(collectible.Id), Is.True, $"The ID {collectible.Id} is used twice");
            }
        }

        // Moritz, 30.12.2026: five logbooks, and a card and a plant for each of the three planets.
        [TestCase(CollectibleKind.Logbook, 5)]
        [TestCase(CollectibleKind.PlanetaryDataCard, 5)]
        [TestCase(CollectibleKind.Plant, 5)]
        public void EveryKindIsComplete(CollectibleKind kind, int count)
        {
            int listed = 0;
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                listed += collectible.Kind == kind ? 1 : 0;
            }

            Assert.That(listed, Is.EqualTo(count));
        }

        // Titles are capitals, like everything else in Audiowide. The icon says what kind it is, as a title like NAKYU
        // does not.
        [Test]
        public void EveryCollectibleHasATitleAndTheIconOfItsKind()
        {
            Dictionary<CollectibleKind, Sprite> icons = new Dictionary<CollectibleKind, Sprite>();
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                Assert.That(collectible.Title, Is.Not.Empty, $"{collectible.name} has no title");
                Assert.That(collectible.Title, Is.EqualTo(collectible.Title.ToUpperInvariant()),
                    $"The title of {collectible.name} is not in capitals");
                Assert.That(collectible.Icon, Is.Not.Null, $"{collectible.name} has no icon");
                if (!icons.TryAdd(collectible.Kind, collectible.Icon))
                {
                    Assert.That(collectible.Icon, Is.EqualTo(icons[collectible.Kind]),
                        $"{collectible.name} has the icon of another kind");
                }
            }

            Assert.That(icons.Values, Is.Unique, "Two kinds have the same icon");
        }

        // The screen shows the model as well, so it is only something to look at. A collider of its own would stop the
        // ship on the track.
        [Test]
        public void EveryCollectibleHasAModelOfItsOwnToLookAt()
        {
            HashSet<GameObject> models = new HashSet<GameObject>();
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                Assert.That(collectible.Model, Is.Not.Null, $"{collectible.name} has no model");
                Assert.That(models.Add(collectible.Model), Is.True, $"{collectible.name} looks like another one");
                Assert.That(collectible.Model.GetComponentsInChildren<MeshRenderer>(), Is.Not.Empty,
                    $"The model of {collectible.name} shows nothing");
                Assert.That(collectible.Model.GetComponentsInChildren<Collider>(true), Is.Empty,
                    $"The model of {collectible.name} has a collider");
                Assert.That(collectible.Model.GetComponentsInChildren<MonoBehaviour>(true), Is.Empty,
                    $"The model of {collectible.name} has a script");
            }
        }

        // The tile on the screen shows the model itself, so each has a picture of its own.
        [Test]
        public void EveryCollectibleHasAPictureOfItsOwn()
        {
            HashSet<Sprite> pictures = new HashSet<Sprite>();
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                Assert.That(collectible.Picture, Is.Not.Null, $"{collectible.name} has no picture");
                Assert.That(pictures.Add(collectible.Picture), Is.True,
                    $"{collectible.name} has the picture of another one");
            }
        }

        // Moritz, 31.12.2026: a logbook tells of single entries without days, so each has a heading. What there is to
        // tell about a card or a plant needs none, only the assessment below it.
        [Test]
        public void EveryPageHasSomethingToTell()
        {
            LanguageCatalog languages = AssetDatabase.LoadAssetAtPath<LanguageCatalog>(k_LanguageCatalogPath);
            LanguageTexts texts = new LanguageTexts(languages.Default.Texts.text);
            List<string> problems = new List<string>();
            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                bool isLogbook = collectible.Kind == CollectibleKind.Logbook;
                int count = collectible.Entries.Count;
                if (isLogbook ? count < k_MinEntriesOfALogbook : count != k_EntriesOfACardOrPlant)
                {
                    problems.Add($"{collectible.name} has {count} entries");
                }

                for (int i = 0; i < count; i++)
                {
                    CollectibleEntry entry = collectible.Entries[i];
                    bool needsHeading = isLogbook || i > 0;
                    if (string.IsNullOrEmpty(entry.HeadingKey) == needsHeading)
                    {
                        problems.Add($"Entry {i} of {collectible.name} has the heading \"{entry.HeadingKey}\"");
                    }
                    else if (needsHeading && !texts.Contains(entry.HeadingKey))
                    {
                        problems.Add($"{collectible.name} has the key \"{entry.HeadingKey}\", which no language has");
                    }

                    if (!texts.Contains(entry.TextKey))
                    {
                        problems.Add($"{collectible.name} has the key \"{entry.TextKey}\", which no language has");
                    }
                }
            }

            Assert.That(problems, Is.Empty);
        }

        // The screen counts kind by kind and all of them, the main menu only the ones to look at.
        [Test]
        public void TheCatalogCountsWhatTheSaveHasFound()
        {
            SaveData saveData = SaveData.FromJson(null);
            Assert.That(m_catalog.CountFound(saveData), Is.Zero);
            Assert.That(m_catalog.CountNew(saveData), Is.Zero);

            foreach (CollectibleData collectible in m_catalog.Collectibles)
            {
                if (collectible.Kind == CollectibleKind.Plant)
                {
                    saveData.FindCollectible(collectible.Id);
                }
            }

            int plants = m_catalog.Count(CollectibleKind.Plant);
            Assert.That(m_catalog.CountFound(saveData), Is.EqualTo(plants));
            Assert.That(m_catalog.CountFound(CollectibleKind.Plant, saveData), Is.EqualTo(plants));
            Assert.That(m_catalog.CountFound(CollectibleKind.Logbook, saveData), Is.Zero);
            Assert.That(m_catalog.CountNew(saveData), Is.EqualTo(plants));

            saveData.ViewCollectible(m_catalog.Collectibles[m_catalog.Collectibles.Count - 1].Id);
            Assert.That(m_catalog.CountNew(saveData), Is.EqualTo(plants - 1), "One it has looked at is still new");
            Assert.That(m_catalog.CountFound(saveData), Is.EqualTo(plants));
        }

        // It takes the place of a coin, and the ship collects it as easily. Like there, only the model turns: the
        // physics follows every collider that does.
        [Test]
        public void TheShipCollectsItAsEasilyAsACoin()
        {
            GameObject collectible = AssetDatabase.LoadAssetAtPath<GameObject>(k_TrackPrefabPath);
            CapsuleCollider coin = AssetDatabase.LoadAssetAtPath<GameObject>(k_CoinPrefabPath)
                .GetComponent<CapsuleCollider>();
            SphereCollider ball = collectible.GetComponent<SphereCollider>();

            Assert.That(ball.isTrigger, Is.True, "The ship crashes into it");
            Assert.That(ball.radius, Is.EqualTo(coin.radius));
            Assert.That(collectible.GetComponentsInChildren<Collider>(true), Has.Length.EqualTo(1));
            Assert.That(collectible.GetComponentsInChildren<Spinner>(true), Has.Length.EqualTo(1), "It does not turn");
            Assert.That(ball.GetComponentInParent<Spinner>(true), Is.Null, "Its collider turns");
        }
    }
}
