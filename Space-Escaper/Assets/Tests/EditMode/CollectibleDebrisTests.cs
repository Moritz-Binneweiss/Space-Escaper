using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The torn parts around a collectible, in every place one can take on the track.
    /// </summary>
    public class CollectibleDebrisTests
    {
        private const string k_TrackPrefabPath = "Assets/Prefabs/Collectibles/2026/Collectible.prefab";
        private const string k_CatalogPath = "Assets/Data/Collectibles/CollectibleCatalog.asset";
        private const string k_ShipCatalogPath = "Assets/Data/Ships/ShipCatalog.asset";
        private const string k_PlayershipPath = "Assets/Prefabs/Ships/Playership.prefab";
        private const string k_ChunkFolder = "Assets/Prefabs/Chunks";
        private const string k_GlowName = "Glow";
        private const int k_WreckCount = 3;
        private const int k_PartCount = 3;
        private const int k_RandomSeed = 4711;

        // Between rocks there is not always room for all three.
        private const float k_MinShareWithAllParts = 0.95f;

        // From where the rocks around a place can touch a part.
        private const float k_Surroundings = 5f;

        // So long the ship takes at most to get to a new section.
        private const int k_SecondsToTheShip = 8;

        private Collectible m_trackPrefab;
        private CollectibleCatalog m_catalog;

        [SetUp]
        public void LoadAssets()
        {
            m_trackPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_TrackPrefabPath).GetComponent<Collectible>();
            m_catalog = AssetDatabase.LoadAssetAtPath<CollectibleCatalog>(k_CatalogPath);
        }

        // Moritz, 31.12.2026: the ship flies past the parts. So on every lane they lie above or below it. They stick
        // neither in a rock nor in the collectible, although all of them turn.
        [Test]
        public void TheDebrisIsInNobodysWay()
        {
            float shipHeight = GetShipHeight();
            System.Random random = new System.Random(k_RandomSeed);
            List<Coin> places = new List<Coin>();
            HashSet<string> problems = new HashSet<string>();
            int findCount = 0;
            int completeCount = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { k_ChunkFolder }))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                GameObject chunk = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
                CollectibleSpawner.FindPlaces(chunk, places);
                List<Bounds> rocks = CollectibleSpawner.FindRocks(chunk);
                foreach (Vector3 place in places.Select(coin => coin.transform.position))
                {
                    List<Collider> nearRocks = MakeRocksSolid(chunk, place);
                    for (int wreck = 0; wreck < k_WreckCount; wreck++)
                    {
                        Collectible collectible = Object.Instantiate(m_trackPrefab, place,
                            m_trackPrefab.transform.rotation);
                        collectible.Show(m_catalog.Collectibles[findCount % m_catalog.Collectibles.Count]);
                        collectible.Debris.Scatter(wreck, rocks, random);

                        MeshFilter[] parts = collectible.Debris.GetComponentsInChildren<MeshFilter>();
                        completeCount += parts.Length == k_PartCount ? 1 : 0;
                        findCount++;
                        string find = $"{collectible.Data.name} at {place} in {prefab.name}";
                        foreach (MeshFilter part in parts)
                        {
                            float height = Mathf.Abs(part.transform.position.y - place.y);
                            if (height - GetReach(part) < shipHeight)
                            {
                                problems.Add($"{part.sharedMesh.name} by {find} is in the way of the ship");
                            }
                        }

                        foreach (string touch in FindTouches(collectible, chunk, nearRocks))
                        {
                            problems.Add($"{touch} by {find}");
                        }

                        Object.DestroyImmediate(collectible.gameObject);
                    }
                }

                Object.DestroyImmediate(chunk);
            }

            Assert.That(problems, Is.Empty);
            Assert.That(completeCount, Is.GreaterThanOrEqualTo(findCount * k_MinShareWithAllParts),
                $"Only {completeCount} of {findCount} finds have all their debris");
        }

        // Moritz, 31.12.2026: they look a little different each time. The next find drifts between the parts of another
        // ship, and when that one comes again its parts are other ones to look at.
        [Test]
        public void NoTwoFindsLookTheSame()
        {
            System.Random random = new System.Random(k_RandomSeed);
            HashSet<Mesh> meshes = new HashSet<Mesh>();
            for (int wreck = 0; wreck < k_WreckCount; wreck++)
            {
                MeshFilter[] parts = Scatter(wreck, random);
                Assert.That(parts, Has.Length.EqualTo(k_PartCount), $"Wreck {wreck} misses a part");
                Assert.That(parts.All(part => meshes.Add(part.sharedMesh)), Is.True,
                    $"Wreck {wreck} looks like another");
                Assert.That(parts.Select(part => part.sharedMesh.bounds.size.sqrMagnitude), Is.Ordered.Descending,
                    $"The largest part of wreck {wreck}, which needs most room, does not come first");
                Assert.That(parts.Select(part => part.GetComponent<Spinner>().DegreesPerSecond), Is.Unique,
                    $"The parts of wreck {wreck} turn alike");
                Assert.That(parts.Select(part => part.transform.position).Select(at => (at.x > 0f, at.y > 0f)),
                    Is.Unique, $"Two parts of wreck {wreck} share a corner, although there is room");
            }

            MeshFilter[] first = Scatter(0, random);
            MeshFilter[] again = Scatter(k_WreckCount, random);
            for (int i = 0; i < k_PartCount; i++)
            {
                Assert.That(again[i].sharedMesh, Is.EqualTo(first[i].sharedMesh), "It starts over with another wreck");
                Transform before = first[i].transform;
                Transform after = again[i].transform;
                Assert.That(after.position, Is.Not.EqualTo(before.position), $"Part {i} is in the same place");
                Assert.That(after.rotation, Is.Not.EqualTo(before.rotation), $"Part {i} stands the same way");
                Assert.That(after.localScale, Is.Not.EqualTo(before.localScale), $"Part {i} has the same size");
            }
        }

        // Moritz, 31.12.2026: nobody collects the parts. Without a collider the ship does not crash into them either.
        [Test]
        public void NobodyCollectsTheDebris()
        {
            foreach (MeshFilter part in Scatter(0, new System.Random(k_RandomSeed)))
            {
                Assert.That(part.GetComponentsInChildren<Collider>(true), Is.Empty, part.sharedMesh.name);
            }
        }

        [TearDown]
        public void DestroyCollectibles()
        {
            foreach (Collectible collectible in Object.FindObjectsByType<Collectible>())
            {
                Object.DestroyImmediate(collectible.gameObject);
            }
        }

        // In open space.
        private MeshFilter[] Scatter(int wreck, System.Random random)
        {
            Collectible collectible = Object.Instantiate(m_trackPrefab);
            collectible.Debris.Scatter(wreck, new Bounds[0], random);
            return collectible.Debris.GetComponentsInChildren<MeshFilter>();
        }

        // How far the ships reach up and down from their way, in the size in which they fly.
        private static float GetShipHeight()
        {
            float height = 0f;
            foreach (ShipData ship in AssetDatabase.LoadAssetAtPath<ShipCatalog>(k_ShipCatalogPath).Ships)
            {
                GameObject model = Object.Instantiate(ship.Model);
                foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>())
                {
                    height = Mathf.Max(height, renderer.bounds.max.y, -renderer.bounds.min.y);
                }

                Object.DestroyImmediate(model);
            }

            return height * AssetDatabase.LoadAssetAtPath<GameObject>(k_PlayershipPath).transform.localScale.y;
        }

        private static float GetReach(MeshFilter part)
        {
            return part.sharedMesh.vertices.Max(corner => corner.magnitude) * part.transform.lossyScale.x;
        }

        private static List<Collider> MakeRocksSolid(GameObject chunk, Vector3 place)
        {
            List<Collider> rocks = new List<Collider>();
            foreach (MeshRenderer model in chunk.GetComponentsInChildren<MeshRenderer>())
            {
                if (model.GetComponentInParent<Coin>() == null
                    && model.bounds.SqrDistance(place) < k_Surroundings * k_Surroundings)
                {
                    rocks.Add(model.TryGetComponent(out MeshCollider rock) ? rock
                        : model.gameObject.AddComponent<MeshCollider>());
                }
            }

            return rocks;
        }

        // Turns everything on second by second and lists what a part touches meanwhile.
        private static List<string> FindTouches(Collectible collectible, GameObject chunk, List<Collider> rocks)
        {
            List<Collider> others = new List<Collider>(rocks);
            List<Collider> parts = new List<Collider>();
            foreach (MeshFilter model in collectible.GetComponentsInChildren<MeshFilter>())
            {
                if (model.name != k_GlowName)
                {
                    Collider box = model.gameObject.AddComponent<BoxCollider>();
                    others.Add(box);
                    if (model.GetComponentInParent<CollectibleDebris>() != null)
                    {
                        parts.Add(box);
                    }
                }
            }

            List<string> touches = new List<string>();
            for (int second = 0; second <= k_SecondsToTheShip; second++)
            {
                foreach (Collider part in parts)
                {
                    foreach (Collider other in others)
                    {
                        if (other != part && DoTouch(part, other))
                        {
                            touches.Add($"{GetModelName(part)} touches {GetModelName(other)}");
                        }
                    }
                }

                TurnOnByASecond(collectible.gameObject);
                TurnOnByASecond(chunk);
            }

            return touches;
        }

        private static bool DoTouch(Collider a, Collider b)
        {
            return Physics.ComputePenetration(a, a.transform.position, a.transform.rotation, b, b.transform.position,
                b.transform.rotation, out _, out _);
        }

        private static string GetModelName(Collider collider) => collider.GetComponent<MeshFilter>().sharedMesh.name;

        // The spinners themselves turn only in the game.
        private static void TurnOnByASecond(GameObject root)
        {
            foreach (Spinner spinner in root.GetComponentsInChildren<Spinner>())
            {
                spinner.transform.localRotation = Quaternion.Euler(spinner.DegreesPerSecond)
                    * spinner.transform.localRotation;
            }
        }
    }
}
