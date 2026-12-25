using System;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A coin on the track, collected when the ship flies through it.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class Coin : MonoBehaviour
    {
        private const string k_PlayerTag = "Player";
        private const float k_ShrinkDuration = 0.25f;

        [Tooltip("Every particle it emits stands for a coin and sets off the dust, sparks and splinters around it.")]
        [SerializeField] private ParticleSystem m_dustVfx;

        // One effect for the coins of the whole run. The dust of one coin still flies when the ship reaches the next.
        private static ParticleSystem s_dust;

        /// <summary>
        /// Raised for every coin the ship flies through.
        /// </summary>
        public static event Action Collected;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Collected = null;
            s_dust = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(k_PlayerTag))
            {
                return;
            }

            GetComponent<CapsuleCollider>().enabled = false;
            AudioSystem.Instance.PlayCoinPickup();
            OnCollected();
            ThrowDust(other.GetComponent<CharacterController>().velocity);
            StartCoroutine(ShrinkAway());
        }

        private static void OnCollected()
        {
            Collected?.Invoke();
        }

        // The dust takes along part of the velocity of the ship. How much is set in the prefab.
        private void ThrowDust(Vector3 shipVelocity)
        {
            if (s_dust == null)
            {
                s_dust = Instantiate(m_dustVfx);
            }

            ParticleSystem.EmitParams coin = new ParticleSystem.EmitParams
            {
                position = transform.position,
                velocity = shipVelocity,
            };
            s_dust.Emit(coin, 1);
        }

        private IEnumerator ShrinkAway()
        {
            Vector3 startScale = transform.localScale;
            for (float time = 0f; time < k_ShrinkDuration; time += Time.deltaTime)
            {
                transform.localScale = startScale * (1f - time / k_ShrinkDuration);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
