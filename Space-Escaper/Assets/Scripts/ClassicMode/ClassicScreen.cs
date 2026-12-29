using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// A screen of the Classic Mode. It lies in a prefab, which cannot refer to the scene, so it finds the game as it
    /// wakes.
    /// </summary>
    public abstract class ClassicScreen : MonoBehaviour
    {
        // The numbers of 2020 had no separators.
        protected const string k_NumberFormat = "{0}";

        protected GameManager GameManager { get; private set; }

        protected ScreenManager Screens { get; private set; }

        protected RunScore RunScore { get; private set; }

        protected virtual void Awake()
        {
            GameManager = FindAnyObjectByType<GameManager>();
            Screens = FindAnyObjectByType<ScreenManager>();
            RunScore = FindAnyObjectByType<RunScore>();
        }
    }
}
