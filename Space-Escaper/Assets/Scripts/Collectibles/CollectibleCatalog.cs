using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// All collectibles of the game, kind by kind.
    /// </summary>
    [CreateAssetMenu(fileName = "CollectibleCatalog", menuName = "Space Escaper/Collectible Catalog")]
    public class CollectibleCatalog : ScriptableObject
    {
        [SerializeField] private List<CollectibleData> m_collectibles;

        public IReadOnlyList<CollectibleData> Collectibles => m_collectibles;

        /// <summary>
        /// How many there are of a kind.
        /// </summary>
        public int Count(CollectibleKind kind)
        {
            int count = 0;
            foreach (CollectibleData collectible in m_collectibles)
            {
                if (collectible.Kind == kind)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// How many of a kind the save has found.
        /// </summary>
        public int CountFound(CollectibleKind kind, SaveData saveData)
        {
            int count = 0;
            foreach (CollectibleData collectible in m_collectibles)
            {
                if (collectible.Kind == kind && saveData.IsCollectibleFound(collectible.Id))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// How many of all the save has found.
        /// </summary>
        public int CountFound(SaveData saveData)
        {
            int count = 0;
            foreach (CollectibleData collectible in m_collectibles)
            {
                if (saveData.IsCollectibleFound(collectible.Id))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// How many of the found ones the player has not looked at yet.
        /// </summary>
        public int CountNew(SaveData saveData)
        {
            int count = 0;
            foreach (CollectibleData collectible in m_collectibles)
            {
                if (saveData.IsCollectibleNew(collectible.Id))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
