using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The hangar of 2020 with the stand where the shown ship hovers. Its platform stands still.
    /// </summary>
    public class ClassicHangar : MonoBehaviour
    {
        [SerializeField] private Transform m_stand;

        public Transform Stand => m_stand;
    }
}
