using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace SpaceEscaper
{
    /// <summary>
    /// The Classic Mode shows the game as the original of 2020, with today's code, prices and controls. It wakes before
    /// the rest of the scene and puts the sky, the light, the spaceport, the hangar and the screens of then in place of
    /// today's.
    /// Whatever appears later, like a ship, asks here how it looks. The switch in the settings reloads the scene, so
    /// nothing changes in the middle of the game.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    [NoAutoStaticsCleanup]
    public class ClassicMode : MonoBehaviour
    {
        // The name of the asset in its Resources folder.
        private const string k_LookName = "ClassicLook";

        // Further away than anything in space.
        private const float k_HazeDistance = 10000f;

        [Tooltip("Of both cameras. The sky of 2020 is a picture itself, so there is nothing to paint.")]
        [SerializeField] private SkyPicture[] m_skyPictures;
        [SerializeField] private Light m_sun;
        [SerializeField] private Spaceport m_spaceport;
        [SerializeField] private Hangar m_hangar;
        [SerializeField] private ScreenManager m_screens;

        /// <summary>
        /// Everything that looks like 2020, or null while the mode is off.
        /// </summary>
        public static ClassicLook Look { get; private set; }

        public static bool IsOn => Look != null;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Look = null;
        }

        private void Awake()
        {
            Look = SaveSystem.Data.IsClassicMode ? Resources.Load<ClassicLook>(k_LookName) : null;
            if (!IsOn)
            {
                return;
            }

            ShowSpace();
            ShowSpaceport();
            m_hangar.ChangeBuilding(Look.Hangar);
            m_screens.ChangeScreens(Look.Screens);
        }

        /// <summary>
        /// Whether the game has this ship: always, except for the ones that came after 2020 while the mode is on.
        /// </summary>
        public static bool HasShip(ShipData ship)
        {
            return !IsOn || Look.FindShip(ship) != null;
        }

        public static GameObject GetModel(ShipData ship)
        {
            return IsOn ? Look.FindShip(ship).Model : ship.Model;
        }

        public static Vector3 GetHangarScale(ShipData ship)
        {
            return IsOn ? Look.FindShip(ship).HangarScale : ship.HangarScale;
        }

        public static GameObject GetEngineFlame(ShipData ship)
        {
            return IsOn ? Look.FindShip(ship).EngineFlame : ship.EngineFlame;
        }

        /// <summary>
        /// Gives the asteroids and coins of a tile that just spawned the look of 2020 while the mode is on. Their
        /// colliders stay as they are, so the ship hits the same as ever.
        /// </summary>
        public static void DressTile(GameObject tile)
        {
            if (!IsOn)
            {
                return;
            }

            foreach (MeshFilter filter in tile.GetComponentsInChildren<MeshFilter>(true))
            {
                ClassicTrackPiece piece = Look.FindTrackPiece(filter.sharedMesh);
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
            }
        }

        private void ShowSpace()
        {
            foreach (SkyPicture skyPicture in m_skyPictures)
            {
                skyPicture.enabled = false;
                skyPicture.GetComponent<Skybox>().material = Look.Sky;
            }

            m_sun.color = Look.SunColor;
            m_sun.intensity = Look.SunIntensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Look.AmbientColor;

            // The haze came with the sky of today. Its shaders read where it begins even while the fog is off, so it
            // moves out of sight instead.
            RenderSettings.fogStartDistance = k_HazeDistance;
            RenderSettings.fogEndDistance = 2f * k_HazeDistance;
        }

        private void ShowSpaceport()
        {
            Instantiate(Look.Spaceport, m_spaceport.transform.parent);

            // Destroyed at the end of the frame, so it must not wake until then.
            m_spaceport.gameObject.SetActive(false);
            Destroy(m_spaceport.gameObject);
        }
    }
}
