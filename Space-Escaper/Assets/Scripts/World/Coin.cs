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

        // Gone before its splinters fly apart. In 2020 it turned to dust, which took longer.
        private const float k_ShrinkDuration = 0.1f;
        private const float k_ClassicShrinkDuration = 0.25f;

        [Tooltip("Every particle it emits stands for a coin and sets off the splinters, dust and sparks around it.")]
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
            ThrowDust(other.GetComponent<CharacterController>().velocity.z);
            StartCoroutine(ShrinkAway());
            Vibration.VibrateForCoin();
        }

        private static void OnCollected()
        {
            Collected?.Invoke();
        }

        // The dust takes along part of the speed of the ship, how much is set in the prefab. It stays on its lane. On a
        // lane change it would otherwise fly off sideways with the ship.
        private void ThrowDust(float shipSpeed)
        {
            if (s_dust == null)
            {
                s_dust = Instantiate(ClassicMode.IsOn ? ClassicMode.Look.CoinDust : m_dustVfx);
            }

            ParticleSystem.EmitParams coin = new ParticleSystem.EmitParams
            {
                position = transform.position,
                velocity = Vector3.forward * shipSpeed,
            };
            s_dust.Emit(coin, 1);
        }

        private IEnumerator ShrinkAway()
        {
            float duration = ClassicMode.IsOn ? k_ClassicShrinkDuration : k_ShrinkDuration;
            Vector3 startScale = transform.localScale;
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                transform.localScale = startScale * (1f - time / duration);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
