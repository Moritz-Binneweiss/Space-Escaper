using System;
using System.Collections.Generic;

namespace SpaceEscaper
{
    /// <summary>
    /// How far away the next collectible is and which one it will be. A plain class, so tests can check the rules
    /// without a scene.
    /// </summary>
    public class CollectibleSchedule
    {
        private readonly IReadOnlyList<CollectibleData> m_collectibles;
        private readonly int m_firstDistance;
        private readonly int m_distancePerFind;
        private readonly Random m_random;
        private readonly List<CollectibleData> m_missing = new List<CollectibleData>();

        /// <param name="collectibles">All collectibles of the game.</param>
        /// <param name="firstDistance">Meters to the first one, on average.</param>
        /// <param name="distancePerFind">Meters each find adds on the way to the next one, on average.</param>
        /// <param name="random">Not the random numbers of the track, which would then bring other sections.</param>
        public CollectibleSchedule(IReadOnlyList<CollectibleData> collectibles, int firstDistance, int distancePerFind,
            Random random)
        {
            m_collectibles = collectibles;
            m_firstDistance = firstDistance;
            m_distancePerFind = distancePerFind;
            m_random = random;
        }

        /// <summary>
        /// Meters to the next one, anything between half and one and a half times the average.
        /// </summary>
        public int DrawDistance(SaveData saveData)
        {
            FindMissing(saveData);
            int found = m_collectibles.Count - m_missing.Count;
            int average = m_firstDistance + m_distancePerFind * found;
            return m_random.Next(average / 2, average * 3 / 2);
        }

        /// <summary>
        /// One of those the save does not have yet, each as likely as the others, or null once it has them all.
        /// </summary>
        public CollectibleData DrawMissing(SaveData saveData)
        {
            FindMissing(saveData);
            return m_missing.Count > 0 ? m_missing[m_random.Next(m_missing.Count)] : null;
        }

        private void FindMissing(SaveData saveData)
        {
            m_missing.Clear();
            foreach (CollectibleData collectible in m_collectibles)
            {
                if (!saveData.IsCollectibleFound(collectible.Id))
                {
                    m_missing.Add(collectible);
                }
            }
        }
    }
}
