using UnityEngine;
using UnityEngine.UI;

namespace SpaceEscaper
{
    /// <summary>
    /// The settings of 2020: music and sound effects, green while they are on. The one button that came later switches
    /// the Classic Mode off again.
    /// </summary>
    public class ClassicSettingsScreen : ClassicScreen
    {
        [SerializeField] private Button m_musicButton;
        [SerializeField] private Image m_musicImage;
        [SerializeField] private Sprite m_musicOnSprite;
        [SerializeField] private Sprite m_musicOffSprite;
        [SerializeField] private Button m_sfxButton;
        [SerializeField] private Image m_sfxImage;
        [SerializeField] private Sprite m_sfxOnSprite;
        [SerializeField] private Sprite m_sfxOffSprite;
        [Tooltip("Only in the main menu, as switching the mode would end a run.")]
        [SerializeField] private Button m_classicModeButton;
        [SerializeField] private Button m_backButton;

        // For tests, which tap them like a player.
        internal Button ClassicModeButton => m_classicModeButton;

        internal Button BackButton => m_backButton;

        private void OnEnable()
        {
            m_musicButton.onClick.AddListener(MusicButton_Clicked);
            m_sfxButton.onClick.AddListener(SfxButton_Clicked);
            m_classicModeButton.onClick.AddListener(ClassicModeButton_Clicked);
            m_backButton.onClick.AddListener(BackButton_Clicked);
            m_classicModeButton.gameObject.SetActive(GameManager.State == GameState.Menu);
            ShowAudioSwitches();
        }

        private void OnDisable()
        {
            m_musicButton.onClick.RemoveListener(MusicButton_Clicked);
            m_sfxButton.onClick.RemoveListener(SfxButton_Clicked);
            m_classicModeButton.onClick.RemoveListener(ClassicModeButton_Clicked);
            m_backButton.onClick.RemoveListener(BackButton_Clicked);
        }

        private void MusicButton_Clicked()
        {
            AudioSystem.Instance.ToggleMusicMuted();
            AudioSystem.Instance.PlayButtonClick();
            ShowAudioSwitches();
        }

        // The click comes after the switch, so it is heard when the sound effects come back on and not when they go
        // off.
        private void SfxButton_Clicked()
        {
            AudioSystem.Instance.ToggleSfxMuted();
            AudioSystem.Instance.PlayButtonClick();
            ShowAudioSwitches();
        }

        // Today's look and sounds come back as the scene loads, behind the curtain.
        private void ClassicModeButton_Clicked()
        {
            SaveSystem.Data.IsClassicMode = false;
            SaveSystem.Save();
            Screens.ChangeBehindCurtain(GameManager.ReturnToMenu);
        }

        // The settings leave the state of the game as it is, so going back shows its screen: the pause or the main
        // menu.
        private void BackButton_Clicked()
        {
            Screens.Show(GameManager.State);
        }

        private void ShowAudioSwitches()
        {
            m_musicImage.sprite = AudioSystem.Instance.IsMusicMuted ? m_musicOffSprite : m_musicOnSprite;
            m_sfxImage.sprite = AudioSystem.Instance.IsSfxMuted ? m_sfxOffSprite : m_sfxOnSprite;
        }
    }
}
