using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    /// <summary>
    /// The rules for how far away the next collectible is and which one comes, with collectibles made for the test.
    /// </summary>
    public class CollectibleScheduleTests
    {
        private const int k_CollectibleCount = 3;
        private const int k_FirstDistance = 1000;
        private const int k_DistancePerFind = 200;

        // The same draws on every run. So many of them come within a few percent of what is expected.
        private const int k_RandomSeed = 4711;
        private const int k_DrawCount = 4000;
        private const float k_Tolerance = 0.05f;

        private readonly List<CollectibleData> m_collectibles = new List<CollectibleData>();
        private CollectibleSchedule m_schedule;
        private SaveData m_saveData;

        [SetUp]
        public void CreateCollectibles()
        {
            for (int i = 0; i < k_CollectibleCount; i++)
            {
                m_collectibles.Add(Create("Collectible" + i));
            }

            m_saveData = new SaveData();
            m_schedule = new CollectibleSchedule(m_collectibles, k_FirstDistance, k_DistancePerFind,
                new System.Random(k_RandomSeed));
        }

        [TearDown]
        public void DestroyCollectibles()
        {
            foreach (CollectibleData collectible in m_collectibles)
            {
                Object.DestroyImmediate(collectible);
            }

            m_collectibles.Clear();
        }

        // Moritz, 29.12.2026: more often at first, then rarer. It is a surprise every time, so the way to the next one
        // is anything between half and one and a half times the average.
        [TestCase(0, 1000)]
        [TestCase(1, 1200)]
        [TestCase(2, 1400)]
        public void EveryFindMakesTheWayToTheNextOneLonger(int findCount, float average)
        {
            for (int i = 0; i < findCount; i++)
            {
                m_saveData.FindCollectible(m_collectibles[i].Id);
            }

            float shortest = float.MaxValue;
            float longest = 0f;
            float sum = 0f;
            for (int i = 0; i < k_DrawCount; i++)
            {
                int distance = m_schedule.DrawDistance(m_saveData);
                shortest = Mathf.Min(shortest, distance);
                longest = Mathf.Max(longest, distance);
                sum += distance;
            }

            float tolerance = average * k_Tolerance;
            Assert.That(shortest, Is.InRange(average * 0.5f, average * 0.5f + tolerance));
            Assert.That(longest, Is.InRange(average * 1.5f - tolerance, average * 1.5f));
            Assert.That(sum / k_DrawCount, Is.EqualTo(average).Within(tolerance));
        }

        [Test]
        public void EveryMissingOneIsAsLikelyAndNoneComesTwice()
        {
            m_saveData.FindCollectible(m_collectibles[1].Id);

            int[] draws = new int[k_CollectibleCount];
            for (int i = 0; i < k_DrawCount; i++)
            {
                draws[m_collectibles.IndexOf(m_schedule.DrawMissing(m_saveData))]++;
            }

            Assert.That(draws[1], Is.Zero, "One that is found comes again");
            Assert.That(draws[0], Is.EqualTo(k_DrawCount / 2).Within(k_DrawCount * k_Tolerance));
        }

        [Test]
        public void NoneIsLeftOnceAllAreFound()
        {
            foreach (CollectibleData collectible in m_collectibles)
            {
                Assert.That(m_schedule.DrawMissing(m_saveData), Is.Not.Null);
                m_saveData.FindCollectible(collectible.Id);
            }

            Assert.That(m_schedule.DrawMissing(m_saveData), Is.Null);
        }

        // The save keeps what was found, also if a later version of the game no longer has it.
        [Test]
        public void AFindTheGameNoLongerHasMakesTheWayNoLonger()
        {
            for (int i = 0; i < 100; i++)
            {
                m_saveData.FindCollectible("Gone" + i);
            }

            Assert.That(m_schedule.DrawDistance(m_saveData), Is.LessThan(k_FirstDistance * 3 / 2));
        }

        // Made like an asset, through the field the Inspector shows.
        private static CollectibleData Create(string id)
        {
            CollectibleData collectible = ScriptableObject.CreateInstance<CollectibleData>();
            SerializedObject serialized = new SerializedObject(collectible);
            serialized.FindProperty("m_id").stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return collectible;
        }
    }
}
