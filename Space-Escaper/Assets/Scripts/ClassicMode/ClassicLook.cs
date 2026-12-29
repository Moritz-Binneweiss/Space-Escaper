using System.Collections.Generic;
using UnityEngine;

namespace SpaceEscaper
{
    /// <summary>
    /// Everything the Classic Mode shows of the original of 2020, as it was in v1.2. There is one asset of it, in a
    /// Resources folder instead of in the scene, so its models and textures are in memory only while the mode is on.
    /// </summary>
    [CreateAssetMenu(fileName = "ClassicLook", menuName = "Space Escaper/Classic Look")]
    public class ClassicLook : ScriptableObject
    {
        [Header("Space")]
        [SerializeField] private Material m_sky;
        [SerializeField] private Color m_sunColor = Color.white;
        [SerializeField] private float m_sunIntensity = 1f;
        [Tooltip("None: The light of the scene was never baked in 2020, whatever the sun did not reach was black.")]
        [SerializeField] private Color m_ambientColor = Color.black;

        [Header("Places")]
        [SerializeField] private Spaceport m_spaceport;
        [SerializeField] private ClassicHangar m_hangar;

        [Header("Ships")]
        [Tooltip("The ones of 2020. The mode does without the others.")]
        [SerializeField] private List<ClassicShip> m_ships;

        [Header("Track")]
        [Tooltip("The asteroids and coins, which all tiles share with today's game.")]
        [SerializeField] private List<ClassicTrackPiece> m_trackPieces;

        [Header("Effects")]
        [SerializeField] private GameObject m_explosion;
        [Tooltip("Every particle it emits stands for a coin and sets off its puff of dust.")]
        [SerializeField] private ParticleSystem m_coinDust;

        [Header("UI")]
        [SerializeField] private ClassicScreens m_screens;
        [Tooltip("The curtain takes it while the mode is on. The chosen one stays in the save.")]
        [SerializeField] private ColorwayData m_colorway;

        public Material Sky => m_sky;
        public Color SunColor => m_sunColor;
        public float SunIntensity => m_sunIntensity;
        public Color AmbientColor => m_ambientColor;
        public Spaceport Spaceport => m_spaceport;
        public ClassicHangar Hangar => m_hangar;
        public IReadOnlyList<ClassicTrackPiece> TrackPieces => m_trackPieces;
        public GameObject Explosion => m_explosion;
        public ParticleSystem CoinDust => m_coinDust;
        public ClassicScreens Screens => m_screens;
        public ColorwayData Colorway => m_colorway;

        /// <summary>
        /// How a ship looked in 2020, or null if it came later.
        /// </summary>
        public ClassicShip FindShip(ShipData ship)
        {
            foreach (ClassicShip classicShip in m_ships)
            {
                if (classicShip.Ship == ship)
                {
                    return classicShip;
                }
            }

            return null;
        }

        /// <summary>
        /// How the asteroid or coin with this mesh looked in 2020, or null for any other mesh.
        /// </summary>
        public ClassicTrackPiece FindTrackPiece(Mesh mesh)
        {
            foreach (ClassicTrackPiece piece in m_trackPieces)
            {
                if (piece.Mesh == mesh)
                {
                    return piece;
                }
            }

            return null;
        }
    }
}
