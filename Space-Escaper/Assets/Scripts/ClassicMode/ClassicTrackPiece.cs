using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// How an asteroid or a coin on the track looked in 2020. Where it is, how it turns and what the ship hits come
    /// from the piece of today.
    /// </summary>
    [Serializable]
    public class ClassicTrackPiece
    {
        [Tooltip("The mesh of today, which tells the piece.")]
        [SerializeField] private Mesh m_mesh;
        [Tooltip("As large as the one of today. None for what 2020 did not have, like the glow of the coins.")]
        [SerializeField] private Mesh m_classicMesh;
        [Tooltip("The same with fewer corners, for as long as it is far away. None for the five large asteroids.")]
        [SerializeField] private Mesh m_farMesh;
        [SerializeField] private Material m_classicMaterial;

        public Mesh Mesh => m_mesh;
        public Mesh ClassicMesh => m_classicMesh;
        public Mesh FarMesh => m_farMesh;
        public Material ClassicMaterial => m_classicMaterial;
    }
}
