using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SpaceEscaper
{
    /// <summary>
    /// Takes the fingers on the collectible of a page: one turns it, two bring it nearer or push it back. In the editor
    /// the wheel of the mouse does the same as two fingers.
    /// </summary>
    public class CollectibleTouch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IInitializePotentialDragHandler, IDragHandler, IScrollHandler
    {
        // A third one does nothing.
        private const int k_MaxFingers = 2;
        private const float k_ZoomPerWheelStep = 1.1f;

        [SerializeField] private CollectibleView m_view;

        // Where each finger is, under its ID.
        private readonly Dictionary<int, Vector2> m_fingers = new Dictionary<int, Vector2>(k_MaxFingers);

        // Another screen can come while a finger is still down.
        private void OnDisable()
        {
            m_fingers.Clear();
            m_view.LetGo();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (m_fingers.Count < k_MaxFingers)
            {
                m_fingers[eventData.pointerId] = eventData.position;
                m_view.Hold();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            m_fingers.Remove(eventData.pointerId);
            if (m_fingers.Count == 0)
            {
                m_view.LetGo();
            }
        }

        // Nothing here takes a tap, so it follows a finger from the first pixel on.
        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.useDragThreshold = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!m_fingers.TryGetValue(eventData.pointerId, out Vector2 before))
            {
                return;
            }

            m_fingers[eventData.pointerId] = eventData.position;
            if (m_fingers.Count == 1)
            {
                m_view.Drag(eventData.position - before);
                return;
            }

            foreach (KeyValuePair<int, Vector2> finger in m_fingers)
            {
                if (finger.Key != eventData.pointerId)
                {
                    m_view.Zoom(GetDistance(eventData.position, finger.Value) / GetDistance(before, finger.Value));
                }
            }
        }

        public void OnScroll(PointerEventData eventData)
        {
            m_view.Zoom(eventData.scrollDelta.y > 0f ? k_ZoomPerWheelStep : 1f / k_ZoomPerWheelStep);
        }

        // Two fingers never lie on the same spot, two touches of a test might.
        private static float GetDistance(Vector2 a, Vector2 b)
        {
            return Mathf.Max(1f, Vector2.Distance(a, b));
        }
    }
}
