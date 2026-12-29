using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Follows the ship during a run. A crash shakes it for a moment, while it brakes to a stop behind the wreck.
    /// </summary>
    public class CameraMotor : MonoBehaviour
    {
        // How quickly the camera closes in on its place, per second. At 1 it has
        // settled behind the ship about 3 s after the run starts.
        private const float k_FollowSharpness = 1f;

        // What the view keeps free for the ship between its middle and its edge, in units: half of the widest one, the
        // way it leans and turns, and some air.
        private const float k_SpaceForShip = 2.2f;

        // The shake is over before the death screen comes. The view sways up and down this many times per second, and a
        // little slower to the sides and around its own axis, so the three never fall into step.
        private const float k_ShakeDuration = 0.5f;
        private const float k_ShakeFrequency = 10f;
        private const float k_ShakeSideRatio = 0.7f;
        private const float k_ShakeRollRatio = 0.85f;

        [Tooltip("The ship the camera follows.")]
        [SerializeField] private Transform m_target;
        [Tooltip("Where the camera stays relative to the ship during a run, at any speed.")]
        [SerializeField] private Vector3 m_offset;
        [Tooltip("Where the camera comes to rest relative to the wreck after a crash.")]
        [SerializeField] private Vector3 m_crashOffset;
        [Tooltip("Euler angles the camera turns towards.")]
        [SerializeField] private Vector3 m_rotation;
        [Tooltip("How far a crash shakes the view at first, in degrees. 0 switches the shake off.")]
        [SerializeField] private float m_crashShake = 1.2f;

        private PlayerMotor m_ship;
        private Camera m_camera;

        // A point that follows the ship to the side as calmly as the camera, and how much further than that the camera
        // goes, so the ship stays in view.
        private float m_followingX;
        private float m_sideStep;

        // Where the camera turns without the shake.
        private Quaternion m_steadyRotation;
        private float m_shakeTime = k_ShakeDuration;

        /// <summary>
        /// Where the view comes to rest: behind the ship once it flies, before that where the scene puts it.
        /// </summary>
        public Quaternion RestingRotation
        {
            get
            {
                GameState state = GameManager.Instance.State;
                bool isWaiting = state == GameState.Menu || state == GameState.Hangar;
                return isWaiting ? m_steadyRotation : Quaternion.Euler(m_rotation);
            }
        }

        private void Awake()
        {
            m_ship = m_target.GetComponent<PlayerMotor>();
            m_camera = GetComponent<Camera>();
            m_followingX = m_target.position.x;
            m_steadyRotation = transform.rotation;
        }

        private void OnEnable()
        {
            GameManager.ShipCrashed += GameManager_ShipCrashed;
        }

        private void OnDisable()
        {
            GameManager.ShipCrashed -= GameManager_ShipCrashed;
        }

        private void LateUpdate()
        {
            // FollowShip divides by the blend, which is zero while no time passes: in the pause
            // and in the frame that ends it.
            if (Time.deltaTime <= 0f)
            {
                return;
            }

            switch (GameManager.Instance.State)
            {
                case GameState.Run:
                    // While the scene loads for a run that Play again starts, the ship waits, and the camera with it.
                    if (GameManager.Instance.IsShipFlying)
                    {
                        FollowShip();
                    }

                    break;

                case GameState.Dead:
                    BrakeBehindWreck();
                    break;

                default:
                    // In the main menu and in the hangar, the camera stays where the scene puts it.
                    break;
            }
        }

        private void GameManager_ShipCrashed()
        {
            // In 2020 the view stayed still.
            if (!ClassicMode.IsOn)
            {
                m_shakeTime = 0f;
            }
        }

        private void FollowShip()
        {
            float blend = 1f - Mathf.Exp(-k_FollowSharpness * Time.deltaTime);

            // Each frame the ship flies on first, then the camera closes the share blend of
            // the gap. That leaves it behind its place by this lag, about one second of
            // flight. Aiming that far ahead keeps it at the offset at any speed and frame rate.
            float lag = m_ship.Speed * Time.deltaTime * (1f - blend) / blend;
            MoveTowards(m_target.position + m_offset + Vector3.forward * lag, blend);
        }

        // The wreck stands still, so there is no lag to make up. Closing the gap at the
        // ship's speed divided by the distance between the two offsets starts the camera
        // off at the speed it flew with, so it brakes smoothly instead of with a jolt.
        private void BrakeBehindWreck()
        {
            float brakingSharpness = m_ship.Speed / Mathf.Abs(m_offset.z - m_crashOffset.z);
            float blend = 1f - Mathf.Exp(-brakingSharpness * Time.deltaTime);
            MoveTowards(m_target.position + m_crashOffset, blend);
        }

        private void MoveTowards(Vector3 desiredPosition, float blend)
        {
            Vector3 calmPosition = transform.position - Vector3.right * m_sideStep;
            m_sideStep = GetSideStep(blend);
            transform.position = Vector3.Lerp(calmPosition, desiredPosition, blend) + Vector3.right * m_sideStep;
            m_steadyRotation = Quaternion.Lerp(m_steadyRotation, Quaternion.Euler(m_rotation), blend);
            transform.rotation = m_steadyRotation * GetShake();
        }

        // Followed calmly, a quick change over two lanes would carry the ship past the edge of a narrow view. The
        // further it gets ahead to the side, the more of its way the camera goes along, so it stays within the room.
        private float GetSideStep(float blend)
        {
            float shipX = m_target.position.x;
            m_followingX = Mathf.Lerp(m_followingX, shipX, blend);
            float ahead = shipX - m_followingX;
            float room = GetRoomBesideShip();
            return ahead - room * (float)Math.Tanh(ahead / room);
        }

        // Half as wide as the view is where the ship flies, without the ship itself.
        private float GetRoomBesideShip()
        {
            float distance = Vector3.Dot(-m_offset, Quaternion.Euler(m_rotation) * Vector3.forward);
            float halfHeight = distance * Mathf.Tan(0.5f * m_camera.fieldOfView * Mathf.Deg2Rad);
            return Mathf.Max(1f, halfHeight * m_camera.aspect - k_SpaceForShip);
        }

        // The blast kicks the view up, then it sways and dies away. Only the view turns: the world bends around the
        // place of the camera and would sway along with it.
        private Quaternion GetShake()
        {
            m_shakeTime += Time.deltaTime;
            if (m_shakeTime >= k_ShakeDuration)
            {
                return Quaternion.identity;
            }

            float remaining = 1f - m_shakeTime / k_ShakeDuration;
            float angle = m_crashShake * remaining * remaining;
            float phase = 2f * Mathf.PI * k_ShakeFrequency * m_shakeTime;
            return Quaternion.Euler(-angle * Mathf.Sin(phase), angle * Mathf.Sin(phase * k_ShakeSideRatio),
                angle * Mathf.Sin(phase * k_ShakeRollRatio));
        }
    }
}
