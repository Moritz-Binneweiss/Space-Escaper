using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    public class ChunkTests
    {
        private const string k_ChunkFolder = "Assets/Prefabs/Chunks";
        private const string k_AsteroidFieldFolder = "Assets/Prefabs/AsteroidFields";
        private const string k_ObstacleTag = "Obstacle";
        private const string k_CoinTag = "Coin";
        private const string k_DustField = "m_dustVfx";
        private const float k_AsteroidRadius = 2.89f;
        private const float k_RadiusTolerance = 0.3f;

        // A collectible reaches less far to its sides as it turns. The ship collects it from almost this far.
        private const float k_CollectibleRadius = 1.5f;
        private const float k_CollectDistance = 2.4f;
        private const float k_MinShareWithRoom = 0.9f;

        private static readonly float[] s_lanes = { -3.5f, 0f, 3.5f };

        // PlayerMotor crashes the ship only on colliders tagged Obstacle. Any other solid
        // collider stops the ship without a crash, and it hangs there while the score runs on.
        [Test]
        public void EverySolidColliderInAChunkIsAnObstacle()
        {
            List<string> untaggedColliders = new List<string>();
            foreach (Collider collider in GetComponentsInPrefabs<Collider>(k_ChunkFolder))
            {
                if (!collider.isTrigger && !collider.CompareTag(k_ObstacleTag))
                {
                    untaggedColliders.Add(GetPath(collider.transform));
                }
            }

            Assert.That(untaggedColliders, Is.Empty);
        }

        // The ship crashes into a ball, not into the model. When an asteroid gets a model of another size, its ball has
        // to stay as large as before, or the ship flies into the rock or crashes beside it.
        [Test]
        public void EveryAsteroidBallHasTheSameSize()
        {
            List<string> wrongBalls = new List<string>();
            foreach (SphereCollider ball in GetComponentsInPrefabs<SphereCollider>(k_ChunkFolder))
            {
                float radius = ball.radius * ball.transform.lossyScale.x;
                if (!ball.isTrigger && Mathf.Abs(radius - k_AsteroidRadius) > k_RadiusTolerance)
                {
                    wrongBalls.Add($"{GetPath(ball.transform)}: {radius}");
                }
            }

            Assert.That(wrongBalls, Is.Empty);
        }

        [Test]
        public void EveryTriggerInAChunkIsACoin()
        {
            List<string> strayTriggers = new List<string>();
            foreach (Collider collider in GetComponentsInPrefabs<Collider>(k_ChunkFolder))
            {
                bool isCoin = collider.CompareTag(k_CoinTag) && collider.GetComponent<Coin>() != null;
                if (collider.isTrigger && !isCoin)
                {
                    strayTriggers.Add(GetPath(collider.transform));
                }
            }

            Assert.That(strayTriggers, Is.Empty);
        }

        // Without its dust a coin throws an error when the ship collects it, and stays on the track.
        [Test]
        public void EveryCoinInAChunkHasItsDust()
        {
            List<string> coinsWithoutDust = new List<string>();
            foreach (Coin coin in GetComponentsInPrefabs<Coin>(k_ChunkFolder))
            {
                if (new SerializedObject(coin).FindProperty(k_DustField).objectReferenceValue == null)
                {
                    coinsWithoutDust.Add(GetPath(coin.transform));
                }
            }

            Assert.That(coinsWithoutDust, Is.Empty);
        }

        // The physics follows every collider that turns, in every frame. Asteroids and coins have balls, turning them
        // would change nothing, so only their models turn.
        [Test]
        public void NoColliderTurns()
        {
            List<string> turningColliders = new List<string>();
            foreach (Collider collider in GetComponentsInPrefabs<Collider>(k_ChunkFolder))
            {
                if (collider.GetComponentInParent<Spinner>(true) != null)
                {
                    turningColliders.Add(GetPath(collider.transform));
                }
            }

            Assert.That(turningColliders, Is.Empty);
        }

        [Test]
        public void EveryCoinTurns()
        {
            List<string> stillCoins = new List<string>();
            foreach (Coin coin in GetComponentsInPrefabs<Coin>(k_ChunkFolder))
            {
                if (coin.GetComponentInChildren<Spinner>(true) == null)
                {
                    stillCoins.Add(GetPath(coin.transform));
                }
            }

            Assert.That(stillCoins, Is.Empty);
        }

        // A collectible takes the place of a coin and is twice as large, so not every coin will do. It must not stick
        // in a rock or hide in a ring or a tunnel, as the camera looks down on the track. And a ship on the next lane
        // must not collect it in passing. How often one comes is worked out for a place in nearly every section.
        [Test]
        public void NearlyEveryChunkHasRoomForACollectible()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { k_ChunkFolder });
            List<string> badPlaces = new List<string>();
            List<Coin> places = new List<Coin>();
            int chunksWithRoom = 0;
            foreach (string guid in prefabGuids)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                GameObject chunk = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
                CollectibleSpawner.FindPlaces(chunk, places);
                chunksWithRoom += places.Count > 0 ? 1 : 0;
                List<Vector3> rocks = GetRockCorners(chunk);
                foreach (Coin place in places)
                {
                    Vector3 position = place.transform.position;
                    if (rocks.Exists(corner => Vector3.Distance(corner, position) < k_CollectibleRadius))
                    {
                        badPlaces.Add($"{GetPath(place.transform)} is in a rock");
                    }

                    if (rocks.Exists(corner => corner.y > position.y
                        && GetGroundDistance(corner, position) < k_CollectibleRadius))
                    {
                        badPlaces.Add($"{GetPath(place.transform)} is under a rock");
                    }

                    int lanes = s_lanes.Count(lane => Mathf.Abs(position.x - lane) < k_CollectDistance);
                    if (lanes != 1)
                    {
                        badPlaces.Add($"{GetPath(place.transform)} is on {lanes} lanes");
                    }
                }

                Object.DestroyImmediate(chunk);
            }

            Assert.That(badPlaces, Is.Empty);
            Assert.That(chunksWithRoom, Is.GreaterThanOrEqualTo(prefabGuids.Length * k_MinShareWithRoom));
        }

        // The asteroid fields are scenery beside the track. Without colliders they cost the
        // physics nothing.
        [Test]
        public void AsteroidFieldsHaveNoColliders()
        {
            List<string> colliders = new List<string>();
            foreach (Collider collider in GetComponentsInPrefabs<Collider>(k_AsteroidFieldFolder))
            {
                colliders.Add(GetPath(collider.transform));
            }

            Assert.That(colliders, Is.Empty);
        }

        // An animator costs time in every frame, even off screen. Asteroids and coins turn
        // with a Spinner instead, and the SpinManager turns them all in one Update.
        [Test]
        public void ChunksAndAsteroidFieldsHaveNoAnimators()
        {
            List<string> animators = new List<string>();
            foreach (string folder in new[] { k_ChunkFolder, k_AsteroidFieldFolder })
            {
                foreach (Animator animator in GetComponentsInPrefabs<Animator>(folder))
                {
                    animators.Add(GetPath(animator.transform));
                }
            }

            Assert.That(animators, Is.Empty);
        }

        // The corners of every model that is not a coin, in the world.
        private static List<Vector3> GetRockCorners(GameObject chunk)
        {
            List<Vector3> corners = new List<Vector3>();
            foreach (MeshFilter model in chunk.GetComponentsInChildren<MeshFilter>())
            {
                if (model.GetComponentInParent<Coin>() == null)
                {
                    corners.AddRange(model.sharedMesh.vertices.Select(model.transform.TransformPoint));
                }
            }

            return corners;
        }

        private static float GetGroundDistance(Vector3 a, Vector3 b)
        {
            return new Vector2(a.x - b.x, a.z - b.z).magnitude;
        }

        private static List<T> GetComponentsInPrefabs<T>(string folder) where T : Component
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { folder });
            Assert.That(prefabGuids, Is.Not.Empty, "No prefabs in " + folder);

            List<T> components = new List<T>();
            foreach (string guid in prefabGuids)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                components.AddRange(prefab.GetComponentsInChildren<T>(true));
            }

            return components;
        }

        private static string GetPath(Transform transform)
        {
            string path = transform.name;
            for (Transform parent = transform.parent; parent != null; parent = parent.parent)
            {
                path = parent.name + "/" + path;
            }

            return path;
        }
    }
}
