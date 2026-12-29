using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The ship being flown: which one it is, and its model and engine flame. Its legs fold in as it takes off, and the
    /// flame burns while it flies. Model and flame go out with the crash and come back with a revive.
    /// </summary>
    public class PlayerShip : MonoBehaviour
    {
        [SerializeField] private ShipCatalog m_shipCatalog;
        [Tooltip("Holds model and flame, so they lean into a lane change without the collider.")]
        [SerializeField] private Transform m_body;

        private ShipData m_ship;
        private GameObject m_model;
        private LandingGear m_landingGear;
        private GameObject m_engineFlame;

        public ShipData Ship => m_ship;

        private void Awake()
        {
            SaveData saveData = SaveSystem.Data;
            saveData.RepairShips(m_shipCatalog.StarterShip.Id, m_shipCatalog.GetShipIds());

            // The starter ship stands in for one the Classic Mode does not have, which stays in the save.
            ShipData ship = m_shipCatalog.FindShip(saveData.CurrentShipId);
            ChangeShip(ClassicMode.HasShip(ship) ? ship : m_shipCatalog.StarterShip);
        }

        private void OnEnable()
        {
            GameManager.RunStarted += GameManager_RunStarted;
            GameManager.ShipCrashed += GameManager_ShipCrashed;
            GameManager.ShipRevived += GameManager_ShipRevived;
        }

        private void OnDisable()
        {
            GameManager.RunStarted -= GameManager_RunStarted;
            GameManager.ShipCrashed -= GameManager_ShipCrashed;
            GameManager.ShipRevived -= GameManager_ShipRevived;
        }

        /// <summary>
        /// Puts the model and the engine flame of this ship on in place of the old ones. The flame stays off until the
        /// run starts.
        /// </summary>
        public void ChangeShip(ShipData ship)
        {
            if (m_model != null)
            {
                Destroy(m_model);
                Destroy(m_engineFlame);
            }

            m_ship = ship;
            m_model = Instantiate(ClassicMode.GetModel(ship), m_body);
            m_landingGear = m_model.GetComponent<LandingGear>();
            m_engineFlame = Instantiate(ClassicMode.GetEngineFlame(ship), m_body);
            m_engineFlame.SetActive(false);
        }

        private void GameManager_RunStarted()
        {
            m_engineFlame.SetActive(true);

            // The ships from 2020 have no legs.
            if (m_landingGear != null)
            {
                m_landingGear.Retract();
            }
        }

        private void GameManager_ShipCrashed()
        {
            m_model.SetActive(false);
            m_engineFlame.SetActive(false);
        }

        private void GameManager_ShipRevived()
        {
            m_model.SetActive(true);
            m_engineFlame.SetActive(true);
        }
    }
}
