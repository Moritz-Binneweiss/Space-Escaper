using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// A part of the UI that slides out of sight over one edge of the screen and back into its place. A dim behind it
    /// fades with it. It takes its place from where it lies when this is made.
    /// </summary>
    public class SlidingPanel
    {
        private readonly Vector3[] m_corners = new Vector3[4];
        private readonly RectTransform m_ui;
        private readonly RectTransform m_panel;
        private readonly RectTransform.Edge m_edge;
        private readonly CanvasRenderer m_dim;
        private readonly Vector2 m_place;

        public SlidingPanel(Transform ui, RectTransform panel, RectTransform.Edge edge, Graphic dim = null)
        {
            m_ui = (RectTransform)ui;
            m_panel = panel;
            m_edge = edge;
            m_dim = dim != null ? dim.canvasRenderer : null;
            m_place = panel.anchoredPosition;
        }

        /// <summary>
        /// How much of it is in: 1 in its place, 0 out of sight.
        /// </summary>
        public float Shown
        {
            get
            {
                Vector2 wayOut = GetWayOut();
                return 1f - Vector2.Dot(m_panel.anchoredPosition - m_place, wayOut) / wayOut.sqrMagnitude;
            }
        }

        /// <summary>
        /// How far it is from its place to just out of sight, in units of the UI.
        /// </summary>
        public float Way => GetWayOut().magnitude;

        public void Show(float shown)
        {
            m_panel.anchoredPosition = m_place + GetWayOut() * (1f - shown);
            if (m_dim != null)
            {
                m_dim.SetAlpha(shown);
            }
        }

        // As far as its edge on the other side lies from the edge of the UI it leaves over, wherever it is right now.
        private Vector2 GetWayOut()
        {
            m_panel.GetWorldCorners(m_corners);
            Vector2 min = m_ui.InverseTransformPoint(m_corners[0]);
            Vector2 max = m_ui.InverseTransformPoint(m_corners[2]);
            Vector2 moved = m_panel.anchoredPosition - m_place;
            Rect bounds = m_ui.rect;
            switch (m_edge)
            {
                case RectTransform.Edge.Left:
                    return new Vector2(bounds.xMin - max.x + moved.x, 0f);

                case RectTransform.Edge.Right:
                    return new Vector2(bounds.xMax - min.x + moved.x, 0f);

                default:
                    return new Vector2(0f, bounds.yMin - max.y + moved.y);
            }
        }
    }
}
