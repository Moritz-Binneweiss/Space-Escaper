using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// The screens of 2020 for the Classic Mode. They lie in one prefab, all switched off, and take the places of
    /// today's.
    /// </summary>
    public class ClassicScreens : MonoBehaviour
    {
        [SerializeField] private GameObject m_mainMenu;
        [SerializeField] private GameObject m_gameMenu;
        [SerializeField] private GameObject m_pauseMenu;
        [SerializeField] private GameObject m_settings;
        [SerializeField] private GameObject m_shop;
        [SerializeField] private GameObject m_deathMenu;
        [Tooltip("The part of the pause that rises from below.")]
        [SerializeField] private RectTransform m_pauseSheet;

        public GameObject MainMenu => m_mainMenu;
        public GameObject GameMenu => m_gameMenu;
        public GameObject PauseMenu => m_pauseMenu;
        public GameObject Settings => m_settings;
        public GameObject Shop => m_shop;
        public GameObject DeathMenu => m_deathMenu;
        public RectTransform PauseSheet => m_pauseSheet;
    }
}
