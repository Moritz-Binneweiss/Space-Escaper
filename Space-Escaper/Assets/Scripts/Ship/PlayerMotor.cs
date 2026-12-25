using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Flies the ship forward, switches lanes on swipes and crashes it into obstacles.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class PlayerMotor : MonoBehaviour
    {
        private const string k_ObstacleTag = "Obstacle";

        private const float k_LaneDistance = 3.5f;
        private const int k_LeftLane = 0;
        private const int k_MiddleLane = 1;
        private const int k_RightLane = 2;

        // How quickly the ship closes in on its lane per unit flown forward. 1.25
        // gets it 95% of the way within 2.4 units, 0.18 s at start speed.
        private const float k_LaneChangeSharpness = 1.25f;

        private const float k_StartSpeed = 13f;
        private const float k_SpeedIncreaseInterval = 5f;
        private const float k_SpeedIncreaseAmount = 0.2f;

        // The last embers and pieces of the wreck are gone after 2.8 s.
        private const float k_ExplosionLifetime = 3f;

        [SerializeField] private GameObject m_explosionVfx;

        private CharacterController m_controller;
        private PlayerShip m_playerShip;
        private int m_desiredLane = k_MiddleLane;
        private float m_speed;
        private float m_timeSinceSpeedIncrease;

        /// <summary>
        /// Forward speed in units per second. Keeps its value through a crash, so a
        /// revive flies on at the same speed.
        /// </summary>
        public float Speed => m_speed;

        /// <summary>
        /// How much faster the ship flies than at the start of the run.
        /// </summary>
        public float SpeedGain => m_speed - k_StartSpeed;

#if UNITY_EDITOR || UNITY_ENABLE_CHECKS
        /// <summary>
        /// For testing: the ship flies through obstacles instead of crashing. Only in the
        /// editor and in builds with checks, never in a release. Switched in the test menu
        /// or the test panel.
        /// </summary>
        public static bool IsInvincible { get; set; }

        // The editor starts Play Mode without a domain reload, so the switch would keep its value
        // from the last one. The test menu switches it on again if it is ticked there.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            IsInvincible = false;
        }
#endif

        private void Start()
        {
            m_speed = k_StartSpeed;
            m_controller = GetComponent<CharacterController>();
            m_playerShip = GetComponent<PlayerShip>();
        }

        private void Update()
        {
            if (!GameManager.Instance.IsShipFlying)
            {
                return;
            }

            IncreaseSpeedOverTime();

            if (MobileInput.Instance.HasSwipedLeft)
            {
                ChangeLane(-1);
            }

            if (MobileInput.Instance.HasSwipedRight)
            {
                ChangeLane(1);
            }

            Move();
        }

        // One move can touch more than one obstacle. Only the first one crashes the ship.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!hit.gameObject.CompareTag(k_ObstacleTag) || GameManager.Instance.State != GameState.Run)
            {
                return;
            }

#if UNITY_EDITOR || UNITY_ENABLE_CHECKS
            if (IsInvincible)
            {
                // The obstacle has stopped the ship for this frame. From the next one
                // on, the ship flies through it.
                Physics.IgnoreCollision(m_controller, hit.collider);
                return;
            }
#endif

            Crash();
        }

        // Counts flying time only, so the menu before a run, the death screen before
        // a revive and the pause do not bring the next speed-up closer.
        private void IncreaseSpeedOverTime()
        {
            m_timeSinceSpeedIncrease += Time.deltaTime;
            if (m_timeSinceSpeedIncrease < k_SpeedIncreaseInterval)
            {
                return;
            }

            m_timeSinceSpeedIncrease -= k_SpeedIncreaseInterval;
            m_speed += k_SpeedIncreaseAmount;
        }

        // A swipe towards the edge from the outer lane changes nothing, so it makes no sound. Tests steer the ship with
        // it too.
        internal void ChangeLane(int direction)
        {
            int lane = Mathf.Clamp(m_desiredLane + direction, k_LeftLane, k_RightLane);
            if (lane == m_desiredLane)
            {
                return;
            }

            m_desiredLane = lane;
            AudioSystem.Instance.PlayLaneChange();
        }

        // Forward at full speed, sideways towards the lane. The gap to the lane
        // shrinks by the same factor per unit flown, so a lane change takes the
        // same stretch of track at any speed and the same time at any frame rate.
        private void Move()
        {
            float laneX = (m_desiredLane - k_MiddleLane) * k_LaneDistance;
            float forwardStep = m_speed * Time.deltaTime;
            float laneBlend = 1f - Mathf.Exp(-k_LaneChangeSharpness * forwardStep);
            Vector3 moveVector = new Vector3((laneX - transform.position.x) * laneBlend, 0f, forwardStep);
            m_controller.Move(moveVector);
        }

        private void Crash()
        {
            GameManager.Instance.HandleDeath();
            GameObject explosion = Instantiate(m_explosionVfx, transform.position, Quaternion.identity);
            if (explosion.TryGetComponent(out ShipWreck wreck))
            {
                wreck.ShowShip(m_playerShip.Ship);
            }

            Destroy(explosion, k_ExplosionLifetime);
            AudioSystem.Instance.PlayExplosion();
        }
    }
}
