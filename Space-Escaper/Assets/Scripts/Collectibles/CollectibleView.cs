using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Shows a collectible large in front of the stars while its page is open, through this camera instead of the main
    /// camera. It turns very slowly by itself. A finger turns and tilts it, two fingers bring it nearer.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CollectibleView : MonoBehaviour
    {
        // The room for it on the page, in units: a little wider than the widest one gets while it turns, and a little
        // higher than they are.
        private const float k_RoomWidth = 2.75f;
        private const float k_RoomHeight = 3.1f;

        // Half as wide as they are, so the front goes along with the finger that turns it.
        private const float k_Radius = 1f;

        // Nearly from above and from below, beyond that it would stand on its head.
        private const float k_MaxTilt = 80f;
        private const float k_MaxZoom = 1.6f;

        // How it stands as its page opens, in degrees: seen a little from above, and its front turns past first.
        private const float k_FirstTurn = -20f;
        private const float k_FirstTilt = 8f;

        // How quickly its speed follows the finger, which moves in steps, and how quickly it calms down once the finger
        // has let go, per second.
        private const float k_SpeedSharpness = 20f;
        private const float k_CalmingSharpness = 3f;

        [SerializeField] private GameObject m_mainCamera;
        [Tooltip("The model of the collectible is created here.")]
        [SerializeField] private Transform m_stand;
        [Tooltip("The part of the screen that the page leaves free for the collectible.")]
        [SerializeField] private RectTransform m_frame;
        [Tooltip("How fast it turns by itself, in degrees per second.")]
        [SerializeField] private float m_turnSpeed = 8f;

        private readonly Vector3[] m_corners = new Vector3[4];
        private Camera m_camera;
        private GameObject m_model;
        private float m_zoom = 1f;
        private float m_pixelsPerUnit = 1f;
        private bool m_isHeld;

        // Each to the side and up, in degrees: how it is turned and tilted, how far a finger has moved it since the
        // last frame, and how fast it goes.
        private Vector2 m_angles;
        private Vector2 m_dragged;
        private Vector2 m_speed;

        // For tests, which turn it like a player and look at what the page shows.
        internal GameObject Model => m_model;

        internal Vector2 Angles => m_angles;

        internal float ZoomFactor => m_zoom;

        private void Awake()
        {
            m_camera = GetComponent<Camera>();
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f)
            {
                return;
            }

            if (m_isHeld)
            {
                float blend = 1f - Mathf.Exp(-k_SpeedSharpness * Time.deltaTime);
                m_speed = Vector2.Lerp(m_speed, m_dragged / Time.deltaTime, blend);
                m_dragged = Vector2.zero;
                return;
            }

            float remaining = Mathf.Exp(-k_CalmingSharpness * Time.deltaTime);
            m_speed = Vector2.Lerp(new Vector2(m_turnSpeed, 0f), m_speed, remaining);
            Turn(m_speed * Time.deltaTime);
        }

        // The page can change its size at any time, when a foldable phone opens.
        private void LateUpdate()
        {
            PlaceInFrame();
        }

        /// <summary>
        /// Puts this model in place of the old one, as it stands when a page opens.
        /// </summary>
        public void Show(GameObject model)
        {
            if (m_model != null)
            {
                Destroy(m_model);
            }

            m_model = Instantiate(model, m_stand);
            m_angles = new Vector2(k_FirstTurn, k_FirstTilt);
            m_speed = new Vector2(m_turnSpeed, 0f);
            m_zoom = 1f;
        }

        public void Open()
        {
            m_mainCamera.SetActive(false);
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            m_mainCamera.SetActive(true);
        }

        /// <summary>
        /// Stops it for as long as a finger is on it.
        /// </summary>
        public void Hold()
        {
            m_isHeld = true;
            m_dragged = Vector2.zero;
            m_speed = Vector2.zero;
        }

        /// <summary>
        /// Lets it turn on at the speed the finger had, until it has calmed down.
        /// </summary>
        public void LetGo()
        {
            m_isHeld = false;
        }

        /// <summary>
        /// Moves its front along with a finger, by this many pixels.
        /// </summary>
        public void Drag(Vector2 pixels)
        {
            // To the right it turns against the way it turns by itself, and up it shows more of its bottom.
            Vector2 degrees = -pixels / (m_pixelsPerUnit * k_Radius) * Mathf.Rad2Deg;
            m_dragged += degrees;
            Turn(degrees);
        }

        /// <summary>
        /// Brings it nearer by a factor above 1 and pushes it back by one below, at most back to its place.
        /// </summary>
        public void Zoom(float factor)
        {
            m_zoom = Mathf.Clamp(m_zoom * factor, 1f, k_MaxZoom);
        }

        private void Turn(Vector2 degrees)
        {
            m_angles.x = Mathf.Repeat(m_angles.x + degrees.x, 360f);
            m_angles.y = Mathf.Clamp(m_angles.y + degrees.y, -k_MaxTilt, k_MaxTilt);
        }

        // The stand lies in the space of the camera, behind the middle of the frame and as far away as the room for the
        // collectible needs to fill it. The canvas of the screens lies on the screen, so the corners of the frame are
        // pixels.
        private void PlaceInFrame()
        {
            m_frame.GetWorldCorners(m_corners);
            Vector2 size = m_corners[2] - m_corners[0];
            Vector2 middle = (m_corners[0] + m_corners[2]) * 0.5f;
            float fittingPixelsPerUnit = Mathf.Min(size.x / k_RoomWidth, size.y / k_RoomHeight);
            m_pixelsPerUnit = fittingPixelsPerUnit * m_zoom;

            // How far the view reaches up from its middle at a distance of 1, and how large a pixel is there.
            float top = Mathf.Tan(0.5f * m_camera.fieldOfView * Mathf.Deg2Rad);
            float pixel = 2f * top / m_camera.pixelHeight;
            float distance = 1f / (pixel * m_pixelsPerUnit);
            Vector2 offset = (middle - new Vector2(m_camera.pixelWidth, m_camera.pixelHeight) * 0.5f) * pixel;
            Vector3 place = new Vector3(offset.x, offset.y, 1f) * distance;

            // Turned towards the camera first, so it looks the same wherever on the screen the frame is.
            m_stand.localPosition = place;
            m_stand.localRotation = Quaternion.LookRotation(place) * Quaternion.Euler(-m_angles.y, 0f, 0f)
                * Quaternion.Euler(0f, m_angles.x, 0f);
        }
    }
}
