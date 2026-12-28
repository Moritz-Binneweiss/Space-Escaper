using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// How a ship looked in 2020. Everything else about it, like its price, comes from its <see cref="ShipData"/>.
    /// </summary>
    [Serializable]
    public class ClassicShip
    {
        [SerializeField] private ShipData m_ship;
        [Tooltip("Placed on the flown ship as it is, offset and scale included.")]
        [SerializeField] private GameObject m_model;
        [Tooltip("Scale of the model on its stand in the hangar.")]
        [SerializeField] private Vector3 m_hangarScale = Vector3.one;
        [Tooltip("Placed next to the model, burns while the ship flies. Shared by the skins of a family.")]
        [SerializeField] private GameObject m_engineFlame;

        public ShipData Ship => m_ship;
        public GameObject Model => m_model;
        public Vector3 HangarScale => m_hangarScale;
        public GameObject EngineFlame => m_engineFlame;
    }
}
