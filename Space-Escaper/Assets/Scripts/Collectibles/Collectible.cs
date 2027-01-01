using System;
using System.Collections;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A collectible adrift on the track, lost from a broken ship. The ship collects it like a coin, by flying through
    /// it.
    /// </summary>
    public class Collectible : MonoBehaviour
    {
        private const string k_PlayerTag = "Player";
        private const float k_ShrinkDuration = 0.1f;

        [Tooltip("Turns the model, which comes in below it.")]
        [SerializeField] private Spinner m_spinner;
        [SerializeField] private CollectibleDebris m_debris;

        private CollectibleData m_data;

        public CollectibleData Data => m_data;
        public CollectibleDebris Debris => m_debris;

        /// <summary>
        /// Raised when the ship flies through it.
        /// </summary>
        public event Action<CollectibleData> Collected;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(k_PlayerTag))
            {
                return;
            }

            // Only the collectible goes. The ship flies past the debris, which stays on the track.
            m_debris.transform.SetParent(transform.parent);
            GetComponent<SphereCollider>().enabled = false;
            AudioSystem.Instance.PlayCollectibleFound();
            Vibration.VibrateForCollectible();
            OnCollected();
            StartCoroutine(ShrinkAway());
        }

        /// <summary>
        /// Makes it this collectible. Called once, as it is put on the track.
        /// </summary>
        public void Show(CollectibleData data)
        {
            m_data = data;
            Instantiate(data.Model, m_spinner.transform);
        }

        private void OnCollected() => Collected?.Invoke(m_data);

        private IEnumerator ShrinkAway()
        {
            for (float time = 0f; time < k_ShrinkDuration; time += Time.deltaTime)
            {
                transform.localScale = Vector3.one * (1f - time / k_ShrinkDuration);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
