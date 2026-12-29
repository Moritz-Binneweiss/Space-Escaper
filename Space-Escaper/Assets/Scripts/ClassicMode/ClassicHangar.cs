using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The hangar of 2020 with the stand where the shown ship hovers and the place its camera had. Its platform stands
    /// still.
    /// </summary>
    public class ClassicHangar : MonoBehaviour
    {
        [SerializeField] private Transform m_stand;
        [Tooltip("Where the hangar camera stands and looks.")]
        [SerializeField] private Transform m_cameraPlace;
        [SerializeField] private float m_fieldOfView = 60f;

        public Transform Stand => m_stand;
        public Transform CameraPlace => m_cameraPlace;
        public float FieldOfView => m_fieldOfView;
    }
}
