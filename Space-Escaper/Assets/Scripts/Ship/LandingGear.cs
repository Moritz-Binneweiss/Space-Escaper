using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The legs a ship stands on, on the pad and in the hangar. They slide into the hull when the ship takes off.
    /// </summary>
    public class LandingGear : MonoBehaviour
    {
        private const float k_RetractDuration = 0.5f;

        [SerializeField] private Transform m_legs;
        [Tooltip("The dark patches on the ground below the feet.")]
        [SerializeField] private GameObject m_shadow;
        [Tooltip("Where the legs are inside the hull.")]
        [SerializeField] private Vector3 m_foldedPosition;
        [Tooltip("How large the legs are inside the hull. Pushed together they are shorter.")]
        [SerializeField] private Vector3 m_foldedScale = Vector3.one;

        private bool m_isRetracting;
        private float m_retractTime;

        // For tests.
        internal Transform Legs => m_legs;
        internal GameObject Shadow => m_shadow;

        private void Update()
        {
            if (!m_isRetracting)
            {
                return;
            }

            m_retractTime += Time.deltaTime;
            float share = Mathf.Clamp01(m_retractTime / k_RetractDuration);
            float eased = Easing.EaseInOut(share);
            m_legs.localPosition = m_foldedPosition * eased;
            m_legs.localScale = Vector3.Lerp(Vector3.one, m_foldedScale, eased);
            if (share >= 1f)
            {
                m_isRetracting = false;
                m_legs.gameObject.SetActive(false);
            }
        }

        public void Retract()
        {
            m_isRetracting = true;
            m_shadow.SetActive(false);
        }
    }
}
