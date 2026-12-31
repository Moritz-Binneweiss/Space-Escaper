using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Puts a collectible on the track every now and then, in the place of a coin. The save counts down the meters to
    /// the next one over as many runs as it takes, and keeps what the ship has found.
    /// </summary>
    public class CollectibleSpawner : MonoBehaviour
    {
        // From here on the ship has flown past it, whatever lane it is on.
        private const float k_MissedDistance = 5f;

        // Some coins hang between two lanes to lead from one to the other.
        private const float k_LaneTolerance = 0.1f;

        // About three seconds at the start of a run.
        private const float k_TestDistance = 40f;

        [SerializeField] private CollectibleCatalog m_catalog;
        [SerializeField] private Collectible m_collectiblePrefab;
        [Tooltip("Meters to the first collectible, on average.")]
        [SerializeField] private int m_firstDistance = 1000;
        [Tooltip("Meters that each find adds on the way to the next one, on average.")]
        [SerializeField] private int m_distancePerFind = 200;
        [Tooltip("The one of the track, not of the asteroid fields.")]
        [SerializeField] private TileManager m_track;
        [SerializeField] private Transform m_ship;
        [Tooltip("Brings the distance of the run.")]
        [SerializeField] private RunScore m_runScore;

        private readonly System.Random m_random = new System.Random();
        private readonly List<Coin> m_places = new List<Coin>();
        private readonly List<CollectibleData> m_foundThisRun = new List<CollectibleData>();
        private CollectibleSchedule m_schedule;
        private Collectible m_collectible;
        private int m_countedDistance;

        // Goes on with every find, so the next one never drifts between parts of the same wreck.
        private int m_nextWreck;

        /// <summary>
        /// What the run has found so far, in the order it came, also before a revive.
        /// </summary>
        public IReadOnlyList<CollectibleData> FoundThisRun => m_foundThisRun;

        // There is never more than one. A revive switches the old tiles off with all that lies on them, and destroys
        // them only at the end of the frame.
        private bool IsOneOnTheTrack => m_collectible != null && m_collectible.gameObject.activeInHierarchy;

        /// <summary>
        /// Raised when the ship finds a collectible. The save already holds it and goes to disk right after, with
        /// whatever else the find brings.
        /// </summary>
        public event Action<CollectibleData> Found;

        private void Awake()
        {
            // There were none in 2020.
            if (ClassicMode.IsOn)
            {
                enabled = false;
                return;
            }

            m_schedule = new CollectibleSchedule(m_catalog.Collectibles, m_firstDistance, m_distancePerFind, m_random);
            m_nextWreck = m_catalog.CountFound(SaveSystem.Data);
            if (!SaveSystem.Data.HasMetersToCollectible)
            {
                DrawNextDistance();
            }
        }

        private void OnEnable()
        {
            m_track.TileSpawned += Track_TileSpawned;
        }

        private void OnDisable()
        {
            m_track.TileSpawned -= Track_TileSpawned;
        }

        // Counted while the ship flies and not at the crash, so a run that ends with Exit counts as well.
        private void LateUpdate()
        {
            int distance = m_runScore.Distance;
            SaveSystem.Data.FlyTowardsCollectible(distance - m_countedDistance);
            m_countedDistance = distance;

            if (IsOneOnTheTrack && m_collectible.transform.position.z < m_ship.position.z - k_MissedDistance)
            {
                m_collectible = null;
                DrawNextDistance();
            }
        }

        /// <summary>
        /// Finds the coins of a tile whose place has room for a collectible, which is twice as large. They are on a
        /// lane, as between two the ship would collect it in passing, and not inside a ring, a gate or a tunnel, whose
        /// rock would hide half of it.
        /// </summary>
        internal static void FindPlaces(GameObject tile, List<Coin> places)
        {
            List<Bounds> rocks = FindRocks(tile);
            tile.GetComponentsInChildren(places);
            places.RemoveAll(place => !IsOnLane(place.transform.position)
                || rocks.Exists(rock => rock.Contains(place.transform.position)));
        }

        /// <summary>
        /// The boxes around everything on a tile but its coins.
        /// </summary>
        internal static List<Bounds> FindRocks(GameObject tile)
        {
            List<Bounds> rocks = new List<Bounds>();
            foreach (MeshRenderer model in tile.GetComponentsInChildren<MeshRenderer>())
            {
                if (model.GetComponentInParent<Coin>() == null)
                {
                    rocks.Add(model.bounds);
                }
            }

            return rocks;
        }

        /// <summary>
        /// For the test menu: puts a collectible a few seconds ahead of the ship, instead of the one on the track. Once
        /// all are found it brings any of them again.
        /// </summary>
        /// <returns>The collectible, or null if there is no place for it ahead.</returns>
        internal CollectibleData SpawnAhead()
        {
            foreach (GameObject tile in m_track.Tiles)
            {
                FindPlaces(tile, m_places);
                Coin place = m_places.Find(coin => coin.transform.position.z > m_ship.position.z + k_TestDistance);
                if (place == null)
                {
                    continue;
                }

                if (IsOneOnTheTrack)
                {
                    Destroy(m_collectible.gameObject);
                }

                IReadOnlyList<CollectibleData> all = m_catalog.Collectibles;
                CollectibleData data = m_schedule.DrawMissing(SaveSystem.Data) ?? all[m_random.Next(all.Count)];
                PutOnTrack(data, place, tile);
                return data;
            }

            return null;
        }

        private static bool IsOnLane(Vector3 position)
        {
            float lane = Mathf.Round(position.x / PlayerMotor.k_LaneDistance) * PlayerMotor.k_LaneDistance;
            return Mathf.Abs(position.x - lane) < k_LaneTolerance;
        }

        // The ship gets there once the meters have run out. If a crash ends the run before, the rest of them stays in
        // the save for the next run.
        private void Track_TileSpawned(GameObject tile)
        {
            float dueZ = m_ship.position.z + SaveSystem.Data.MetersToCollectible;
            if (IsOneOnTheTrack || dueZ >= m_track.NextSpawnZ)
            {
                return;
            }

            CollectibleData data = m_schedule.DrawMissing(SaveSystem.Data);
            if (data == null)
            {
                return;
            }

            FindPlaces(tile, m_places);
            m_places.RemoveAll(place => place.transform.position.z < dueZ);
            if (m_places.Count > 0)
            {
                PutOnTrack(data, m_places[m_random.Next(m_places.Count)], tile);
            }
        }

        private void PutOnTrack(CollectibleData data, Coin place, GameObject tile)
        {
            List<Bounds> rocks = FindRocks(tile);
            m_collectible = Instantiate(m_collectiblePrefab, place.transform.position,
                m_collectiblePrefab.transform.rotation, place.transform.parent);
            m_collectible.Show(data);
            m_collectible.Debris.Scatter(m_nextWreck, rocks, m_random);
            m_nextWreck++;
            m_collectible.Collected += Collectible_Collected;
            Destroy(place.gameObject);
        }

        // A find counts right away, whatever becomes of the run, so it is written to disk like a purchase.
        private void Collectible_Collected(CollectibleData data)
        {
            m_collectible = null;
            m_foundThisRun.Add(data);
            SaveSystem.Data.FindCollectible(data.Id);
            DrawNextDistance();
            OnFound(data);
            SaveSystem.Save();
        }

        private void OnFound(CollectibleData data) => Found?.Invoke(data);

        private void DrawNextDistance()
        {
            SaveSystem.Data.MetersToCollectible = m_schedule.DrawDistance(SaveSystem.Data);
        }
    }
}
