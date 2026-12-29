using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A tile whose asteroids and coins look like 2020. The models of then have far more corners than anyone sees from
    /// afar, so lighter ones stand in until the ship comes closer. Colliders, places and spinners are those of today.
    /// </summary>
    public class ClassicTile : MonoBehaviour
    {
        // From the ship to the start of the tile. From here on a switch changes less than the flight does in one frame.
        internal const float k_NearDistance = 90f;

        // Some asteroids in the background are several times as large as their model, which shows from any distance.
        internal const float k_LargestFarScale = 1.25f;

        private readonly List<MeshFilter> m_farFilters = new List<MeshFilter>();
        private readonly List<Mesh> m_fullMeshes = new List<Mesh>();
        private Transform m_ship;

        // Also in the frame of a revive, when new tiles begin right in front of the ship.
        private void Update()
        {
            if (transform.position.z - m_ship.position.z > k_NearDistance)
            {
                return;
            }

            for (int i = 0; i < m_farFilters.Count; i++)
            {
                m_farFilters[i].sharedMesh = m_fullMeshes[i];
            }

            enabled = false;
        }

        public void Dress(ClassicLook look, Transform ship)
        {
            m_ship = ship;
            foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true))
            {
                ClassicTrackPiece piece = look.FindTrackPiece(filter.sharedMesh);
                if (piece == null)
                {
                    continue;
                }

                if (piece.ClassicMesh == null)
                {
                    filter.gameObject.SetActive(false);
                    continue;
                }

                filter.sharedMesh = piece.ClassicMesh;
                filter.GetComponent<MeshRenderer>().sharedMaterial = piece.ClassicMaterial;
                if (piece.FarMesh != null && filter.transform.lossyScale.x <= k_LargestFarScale)
                {
                    filter.sharedMesh = piece.FarMesh;
                    m_farFilters.Add(filter);
                    m_fullMeshes.Add(piece.ClassicMesh);
                }
            }
        }
    }
}
