using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// Plays a coin when a finger lets go of this slider, so the volume of the sound effects can be heard right after
    /// it is set. The music needs none, it plays all along.
    /// </summary>
    /// <remarks>
    /// The finger comes up on what it went down on, so this sits on the slider itself, like
    /// <see cref="ButtonClickSound"/> on its button.
    /// </remarks>
    [RequireComponent(typeof(Slider))]
    public class SliderReleaseSound : MonoBehaviour, IPointerUpHandler
    {
        public void OnPointerUp(PointerEventData eventData)
        {
            AudioSystem.Instance.PlayCoinPickup();
        }
    }
}
