using System;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Leans the ship into a lane change and turns its nose there a little, as if it steered, and straightens it out
    /// again, all out of its movement to the side. Rolls it once all the way around on request. Sits on the object that
    /// holds model and flame, so the collider of the ship stays as it is.
    /// </summary>
    public class ShipTilt : MonoBehaviour
    {
        // The ship leans by how far it has got ahead of a point that follows it to the side. How quickly the point
        // catches up, per second, is how quickly the ship straightens out again.
        private const float k_LevelSharpness = 7f;

        // How quickly the ship takes on its angles, per second.
        private const float k_LeanSharpness = 22f;

        // At this gap, in units, it aims for three quarters of its largest angles. A lane change goes well beyond it at
        // any speed, so the ship always leans about as far.
        private const float k_TypicalGap = 0.8f;

        // In a roll the ship follows a point that is ahead of it on the way around, so it starts fast and ends softly.
        // How quickly both close in on the end, per duration of the roll: less than 2% of it is left by then.
        private const float k_RollSettling = 6f;

        private const float k_FullTurn = 360f;

        [Tooltip("How far the ship leans to the side, in degrees. A lane change comes close to it, none goes beyond.")]
        [SerializeField] private float m_maxLeanAngle = 20f;

        [Tooltip("How far the nose turns to the side along with it, in degrees.")]
        [SerializeField] private float m_maxTurnAngle = 10f;

        [Tooltip("How long a roll takes, in seconds.")]
        [Min(0.1f)] [SerializeField] private float m_rollDuration = 0.6f;

        private float m_followingX;

        // From -1, all the way to the left, to 1, all the way to the right.
        private float m_lean;

        // What is left of a roll, in degrees, for the ship and for the point ahead of it.
        private float m_rollLeft;
        private float m_rollLeftAhead;

        private void Start()
        {
            m_followingX = transform.position.x;

            // The ship of 2020 flew level, whatever it did.
            enabled = !ClassicMode.IsOn;
        }

        // The ship has moved in Update.
        private void LateUpdate()
        {
            float x = transform.position.x;
            m_followingX = Mathf.Lerp(m_followingX, x, GetShare(k_LevelSharpness));
            float desiredLean = (float)Math.Tanh((x - m_followingX) / k_TypicalGap);
            m_lean = Mathf.Lerp(m_lean, desiredLean, GetShare(k_LeanSharpness));

            float rollShare = GetShare(k_RollSettling / m_rollDuration);
            m_rollLeftAhead = Mathf.Lerp(m_rollLeftAhead, 0f, rollShare);
            m_rollLeft = Mathf.Lerp(m_rollLeft, m_rollLeftAhead, rollShare);

            // The ship faces backwards in its own space, so this lowers the wing on the side it moves to. Leaning alone
            // it would seem to point away from there, as the camera looks down on it from behind.
            float lean = m_maxLeanAngle * m_lean - m_rollLeft;
            transform.localRotation = Quaternion.Euler(0f, m_maxTurnAngle * m_lean, lean);
        }

        /// <summary>
        /// Rolls the ship once all the way around, to the right for 1 and to the left for -1. A roll on top of another
        /// one adds to it.
        /// </summary>
        public void Roll(int direction)
        {
            // The ship looks the same with a full turn to go as with none, so nothing jumps.
            m_rollLeft += k_FullTurn * direction;
            m_rollLeftAhead += k_FullTurn * direction;
        }

        // The share of a gap that closes in this frame, the same per second at any frame rate.
        private static float GetShare(float sharpness)
        {
            return 1f - Mathf.Exp(-sharpness * Time.deltaTime);
        }
    }
}
