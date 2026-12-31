using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Torn parts of the ship that lost a collectible, adrift around it. They only tell where it comes from: nobody
    /// collects them, and the ship flies past them, whatever lane it is on.
    /// </summary>
    public class CollectibleDebris : MonoBehaviour
    {
        [Serializable]
        private struct Wreck
        {
            [Tooltip("From the largest to the smallest, which finds a place most easily.")]
            [SerializeField] private Mesh[] m_parts;

            public IReadOnlyList<Mesh> Parts => m_parts;
        }

        // A ship that flies straight stays this close to the height of its way. The parts lie above and below that.
        private const float k_ShipReach = 0.7f;

        // The ball a collectible fills as it turns.
        private const float k_CollectibleReach = 1.65f;

        // Where the middle of a part may lie, in units from the collectible: to the side, ahead, and how much further
        // up or down than the ship needs.
        private const float k_MinSide = 1.3f;
        private const float k_MaxSide = 2.2f;
        private const float k_MinAhead = -1.5f;
        private const float k_MaxAhead = 2f;
        private const float k_MaxExtraHeight = 0.4f;
        private const float k_MinGap = 0.15f;

        // A part takes about five tries, between rocks more.
        private const int k_CornerCount = 4;
        private const int k_TriesPerCorner = 10;

        // The same part never looks quite the same. It rolls around the axis of the track and tumbles only slowly, so
        // its painted side still faces the camera when the ship gets there. Small parts turn faster than large ones.
        private const float k_MinSize = 0.9f;
        private const float k_MaxSize = 1.1f;
        private const float k_MaxTilt = 25f;
        private const float k_FullTurn = 360f;
        private const float k_MaxTumble = 2f;
        private const float k_MaxRoll = 16f;

        [Tooltip("A part without its mesh, which comes from the wreck.")]
        [SerializeField] private MeshFilter m_partPrefab;
        [Tooltip("Every wreck is another ship, with its own paint.")]
        [SerializeField] private Wreck[] m_wrecks;

        /// <summary>
        /// Puts the parts of a wreck around the collectible, each time in other places and turned another way. A part
        /// that finds no room between the rocks stays away.
        /// </summary>
        /// <param name="wreck">Any number, the next one brings another wreck.</param>
        /// <param name="rocks">The boxes around everything the parts could stick in.</param>
        /// <param name="random">Not the random numbers of the track, which would then bring other sections.</param>
        public void Scatter(int wreck, IReadOnlyList<Bounds> rocks, System.Random random)
        {
            Vector3 middle = transform.position;
            List<BoundingSphere> taken = new List<BoundingSphere>
            {
                new BoundingSphere(middle, k_CollectibleReach),
            };

            int firstCorner = random.Next(k_CornerCount);
            List<int> corners = new List<int> { 0, 1, 2, 3 };
            foreach (Mesh mesh in m_wrecks[wreck % m_wrecks.Length].Parts)
            {
                float size = Draw(random, k_MinSize, k_MaxSize);
                float reach = mesh.bounds.extents.magnitude * size;
                for (int i = 0; i < k_CornerCount * k_TriesPerCorner; i++)
                {
                    int corner = corners[i / k_TriesPerCorner];
                    Vector3 place = middle + DrawOffset(firstCorner + corner, reach, random);
                    if (IsFree(place, reach, taken, rocks))
                    {
                        taken.Add(new BoundingSphere(place, reach));
                        AddPart(mesh, place, size, reach, random);

                        // The next part comes here only if there is no room anywhere else.
                        corners.Remove(corner);
                        corners.Add(corner);
                        break;
                    }
                }
            }
        }

        // Counts the corners by the diagonal, so that two parts already lie on both sides of the collectible.
        private static Vector3 DrawOffset(int corner, float reach, System.Random random)
        {
            bool isAbove = corner % 2 == 0;
            bool isOnTheRight = corner % k_CornerCount == 1 || corner % k_CornerCount == 2;
            float side = Draw(random, k_MinSide, k_MaxSide);
            float height = k_ShipReach + reach + Draw(random, 0f, k_MaxExtraHeight);
            return new Vector3(isOnTheRight ? side : -side, isAbove ? height : -height,
                Draw(random, k_MinAhead, k_MaxAhead));
        }

        private static bool IsFree(Vector3 place, float reach, List<BoundingSphere> taken, IReadOnlyList<Bounds> rocks)
        {
            foreach (BoundingSphere other in taken)
            {
                if (Vector3.Distance(place, other.position) < reach + other.radius + k_MinGap)
                {
                    return false;
                }
            }

            foreach (Bounds rock in rocks)
            {
                if (rock.SqrDistance(place) < reach * reach)
                {
                    return false;
                }
            }

            return true;
        }

        private static float Draw(System.Random random, float min, float max)
        {
            return Mathf.Lerp(min, max, (float)random.NextDouble());
        }

        private void AddPart(Mesh mesh, Vector3 place, float size, float reach, System.Random random)
        {
            Quaternion rotation = Quaternion.Euler(Draw(random, -k_MaxTilt, k_MaxTilt),
                Draw(random, -k_MaxTilt, k_MaxTilt), Draw(random, 0f, k_FullTurn));
            MeshFilter part = Instantiate(m_partPrefab, place, rotation, transform);
            part.sharedMesh = mesh;
            part.transform.localScale = Vector3.one * size;
            part.GetComponent<Spinner>().DegreesPerSecond = new Vector3(Draw(random, -k_MaxTumble, k_MaxTumble),
                Draw(random, -k_MaxTumble, k_MaxTumble), Draw(random, -k_MaxRoll, k_MaxRoll)) / reach;
        }
    }
}
