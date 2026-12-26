using System.Collections.Generic;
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
