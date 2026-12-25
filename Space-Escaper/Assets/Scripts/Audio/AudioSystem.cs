using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace SpaceEscaper
{
    /// <summary>
    /// Central audio controller. Survives scene reloads via DontDestroyOnLoad and
    /// plays everything through three sources: one-shot SFX, the looping engine,
    /// and music. Music and engine follow the state of the game by themselves,
    /// single sounds come from whatever causes them.
    /// </summary>
    /// <remarks>
    /// Individual clips are not referenced here - they come from an
    /// <see cref="AudioBank"/> per style, so switching between the classic 2020
    /// sounds and the new ones is simply a matter of reading from the other bank.
    /// Adding a sound to the game means adding one slot to AudioBank, not two
    /// fields here.
    /// </remarks>
    [NoAutoStaticsCleanup]
    public class AudioSystem : MonoBehaviour
    {
        // Which track the game currently wants to hear. Remembered so a style
        // switch or an unmute can restart the right one.
        private enum Track
        {
            None,
            Menu,
            Game,
        }

        // How much quieter the very bottom of the slider is than the top. 40 dB
        // means every quarter of the travel roughly halves the perceived loudness.
        // Raise it for a slider that reaches "almost silent" sooner.
        private const float k_VolumeRangeDb = 40f;

        // The lowest volume of the mixer.
        private const float k_SilentDb = -80f;

        // Volumes of the groups, exposed in GameAudio.mixer.
        private const string k_MusicVolumeParameter = "MusicVolume";
        private const string k_SfxVolumeParameter = "SfxVolume";

        // Keeps a style switch from seeking to the very end of a shorter track.
        private const float k_TrackEndMargin = 0.05f;

        // The engine fades in under the sound of the launch, which makes room for it in the same time.
        private const float k_LaunchFadeDuration = 1.2f;

        // At any other time it comes and goes just slowly enough not to click.
        private const float k_EngineFadeDuration = 0.1f;

        [Header("Sound Banks")]
        [SerializeField] private AudioBank m_classicBank;
        [SerializeField] private AudioBank m_newBank;

        [Header("Mixer Routing")]
        [Tooltip("Its volume follows the music slider in the settings.")]
        [SerializeField] private AudioMixerGroup m_musicGroup;
        [Tooltip("Its volume follows the slider for the sound effects in the settings.")]
        [SerializeField] private AudioMixerGroup m_sfxGroup;

        private AudioSource m_sfxSource;
        private AudioSource m_engineSource;
        private AudioSource m_musicSource;

        // Stand-in used when a bank slot is empty, so clip lookups never need a
        // null check.
        private AudioBank m_emptyBank;

        private bool m_useNewSounds = true;
        private bool m_isMusicMuted;
        private bool m_isSfxMuted;
        private float m_musicVolume = 1f;
        private float m_sfxVolume = 1f;
        private Track m_currentTrack;

        // Set while the death screen is up. The track is paused rather than
        // stopped, so a revive picks it up exactly where it was.
        private bool m_isMusicOnHold;

        // Where the volume of the engine is heading, how long the whole way takes and when it went its last step.
        private bool m_isEngineOn;
        private float m_engineFadeDuration = k_EngineFadeDuration;
        private float m_engineFadeTime;

        private int m_laneChangeTurn;

        public static AudioSystem Instance { get; private set; }

        public bool UseNewSounds => m_useNewSounds;

        public bool IsMusicMuted => m_isMusicMuted;

        public bool IsSfxMuted => m_isSfxMuted;

        /// <summary>
        /// Position of the music slider from 0 to 1.
        /// </summary>
        public float MusicVolume => m_musicVolume;

        /// <summary>
        /// Position of the slider for the sound effects from 0 to 1.
        /// </summary>
        public float SfxVolume => m_sfxVolume;

        // Muted or turned all the way down. Either way nothing is played, which is cheaper
        // than playing it at volume 0: a paused track stops decoding.
        private bool IsMusicSilent => m_isMusicMuted || m_musicVolume <= 0f;

        private bool IsSfxSilent => m_isSfxMuted || m_sfxVolume <= 0f;

        private AudioBank EmptyBank
        {
            get
            {
                if (m_emptyBank == null)
                {
                    m_emptyBank = ScriptableObject.CreateInstance<AudioBank>();
                }

                return m_emptyBank;
            }
        }

        // For tests too, which compare what plays with its slots.
        internal AudioBank NewSounds => m_newBank != null ? m_newBank : EmptyBank;

        private AudioBank ClassicSounds => m_classicBank != null ? m_classicBank : EmptyBank;

        // For tests, which listen to what plays when.
        internal event Action<AudioClip> EffectPlayed;

        // The editor starts Play Mode without a domain reload, so static fields would keep their
        // values from the last one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // A reloaded scene brings its own copy of this object along. The
                // first one lives on with everything set up, so the copy goes.
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            CreateSources();
            LoadPreferences();

            m_engineSource.mute = IsSfxSilent;
        }

        private void OnEnable()
        {
            // The copy is already on its way out, see Awake.
            if (Instance != this)
            {
                return;
            }

            SceneManager.sceneLoaded += SceneManager_SceneLoaded;
            GameManager.RunStarted += GameManager_RunStarted;
            GameManager.RunPaused += GameManager_RunPaused;
            GameManager.RunResumed += GameManager_RunResumed;
            GameManager.ShipCrashed += GameManager_ShipCrashed;
            GameManager.ShipRevived += GameManager_ShipRevived;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= SceneManager_SceneLoaded;
            GameManager.RunStarted -= GameManager_RunStarted;
            GameManager.RunPaused -= GameManager_RunPaused;
            GameManager.RunResumed -= GameManager_RunResumed;
            GameManager.ShipCrashed -= GameManager_ShipCrashed;
            GameManager.ShipRevived -= GameManager_ShipRevived;
        }

        // The volumes go to the mixer here rather than in Awake, where it may not take them yet.
        private void Start()
        {
            ApplyVolume(m_musicGroup, k_MusicVolumeParameter, m_musicVolume);
            ApplyVolume(m_sfxGroup, k_SfxVolumeParameter, m_sfxVolume);
            PlayMenuMusic();
        }

        private void Update()
        {
            FadeEngine();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnApplicationPause(bool isPaused)
        {
            // The copy is already on its way out, see Awake.
            if (!isPaused || Instance != this)
            {
                return;
            }

            SaveSystem.Save();

            // No frame may follow to fade the engine out, and it would still be heard for a moment on the way back.
            m_engineSource.volume = 0f;
        }

        private void OnApplicationQuit()
        {
            SaveSystem.Save();
        }

        /// <summary>
        /// Volume of the music, on top of its mute switch. All the way down, the track
        /// pauses as if the music were muted.
        /// </summary>
        /// <remarks>
        /// The mixer group covers any source routed into it, not only the one owned
        /// by this class.
        ///
        /// The slider position is NOT used as the amplitude directly. Hearing is
        /// logarithmic, so on a linear scale the bottom few percent swallow most of
        /// the audible change (0.1 -> 0.2 is 6 dB) while the top third is barely
        /// distinguishable (0.7 -> 1.0 is only 3 dB). Mapping the travel onto a
        /// fixed decibel range instead makes every step of the slider sound equally
        /// big. Note that squaring the value does NOT fix this - a power curve
        /// stretches the whole dB range evenly and leaves the imbalance intact.
        /// </remarks>
        public void SetMusicVolume(float sliderPosition)
        {
            bool wasSilent = IsMusicSilent;
            m_musicVolume = Mathf.Clamp01(sliderPosition);
            ApplyVolume(m_musicGroup, k_MusicVolumeParameter, m_musicVolume);

            // Deliberately no SaveSystem.Save() here - a slider fires this on every
            // frame while being dragged. Saved in OnApplicationPause/Quit instead.
            SaveSystem.Data.MusicVolume = m_musicVolume;

            if (IsMusicSilent != wasSilent)
            {
                PauseOrPlayMusic();
            }
        }

        /// <summary>
        /// Volume of the sound effects and the engine, like <see cref="SetMusicVolume"/>.
        /// All the way down, nothing is played.
        /// </summary>
        public void SetSfxVolume(float sliderPosition)
        {
            m_sfxVolume = Mathf.Clamp01(sliderPosition);
            ApplyVolume(m_sfxGroup, k_SfxVolumeParameter, m_sfxVolume);
            SaveSystem.Data.SfxVolume = m_sfxVolume;
            m_engineSource.mute = IsSfxSilent;
        }

        public void PlayButtonClick() => PlaySfx(PickClip(NewSounds.ButtonClick, ClassicSounds.ButtonClick));

        public void PlayCoinPickup() => PlaySfx(PickClip(NewSounds.CoinPickup, ClassicSounds.CoinPickup));

        public void PlayExplosion() => PlaySfx(PickClip(NewSounds.Explosion, ClassicSounds.Explosion));

        public void PlayNewHighscore() => PlaySfx(PickClip(NewSounds.NewHighscore, ClassicSounds.NewHighscore));

        public void PlayShipSelect() => PlaySfx(PickClip(NewSounds.ShipSelect, ClassicSounds.ShipSelect));

        public void PlayShipPurchase() => PlaySfx(PickClip(NewSounds.ShipPurchase, ClassicSounds.ShipPurchase));

        public void PlayPurchaseDenied() => PlaySfx(PickClip(NewSounds.PurchaseDenied, ClassicSounds.PurchaseDenied));

        public void PlayPlatformSlide() => PlaySfx(PickClip(NewSounds.PlatformSlide, ClassicSounds.PlatformSlide));

        public void PlayAchievementUnlocked()
        {
            PlaySfx(PickClip(NewSounds.AchievementUnlocked, ClassicSounds.AchievementUnlocked));
        }

        /// <summary>
        /// The variants take turns, as one and the same sound every second would grate.
        /// </summary>
        public void PlayLaneChange()
        {
            IReadOnlyList<AudioClip> variants = PickVariants(NewSounds.LaneChanges, ClassicSounds.LaneChanges);
            if (variants.Count == 0)
            {
                return;
            }

            PlaySfx(variants[m_laneChangeTurn % variants.Count]);
            m_laneChangeTurn++;
        }

        /// <summary>
        /// Switches between the classic and the new sound set. Public so the style
        /// can also be changed from somewhere other than the toggle.
        /// </summary>
        public void SetUseNewSounds(bool useNewSounds)
        {
            if (m_useNewSounds == useNewSounds)
            {
                return;
            }

            m_useNewSounds = useNewSounds;
            SaveSystem.Data.UseNewSounds = useNewSounds;
            SaveSystem.Save();

            SwapRunningMusicToCurrentStyle();
            SwapRunningEngineToCurrentStyle();
        }

        public void ToggleSfxMuted()
        {
            m_isSfxMuted = !m_isSfxMuted;
            SaveSystem.Data.IsSfxMuted = m_isSfxMuted;
            SaveSystem.Save();

            m_engineSource.mute = IsSfxSilent;
        }

        public void ToggleMusicMuted()
        {
            m_isMusicMuted = !m_isMusicMuted;
            SaveSystem.Data.IsMusicMuted = m_isMusicMuted;
            SaveSystem.Save();
            PauseOrPlayMusic();
        }

        private void GameManager_RunStarted()
        {
            PlayGameMusic();
            PlaySfx(PickClip(NewSounds.Launch, ClassicSounds.Launch));
            StartEngine(k_LaunchFadeDuration);
        }

        // The music plays on in the pause, so the volume slider in the settings can be heard.
        private void GameManager_RunPaused()
        {
            StopEngine();
        }

        private void GameManager_RunResumed()
        {
            StartEngine(k_EngineFadeDuration);
        }

        // Paused, not stopped, so a revive continues the track where it was.
        // Going back to the menu reloads the scene, which starts the menu music.
        private void GameManager_ShipCrashed()
        {
            PauseMusic();
            StopEngine();
        }

        private void GameManager_ShipRevived()
        {
            ResumeMusic();
            StartEngine(k_EngineFadeDuration);
        }

        // The game only ever reloads back into the main menu, so reset to that state.
        private void SceneManager_SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StopEngine();
            PlayMenuMusic();
        }

        private void StartEngine(float fadeDuration)
        {
            AudioClip clip = PickClip(NewSounds.Engine, ClassicSounds.Engine);
            if (clip == null)
            {
                return;
            }

            if (m_engineSource.clip != clip)
            {
                m_engineSource.Stop();
                m_engineSource.clip = clip;
            }

            m_engineSource.mute = IsSfxSilent;
            m_isEngineOn = true;
            m_engineFadeDuration = fadeDuration;
            m_engineFadeTime = Time.realtimeSinceStartup;
            if (!m_engineSource.isPlaying)
            {
                m_engineSource.volume = 0f;
                m_engineSource.Play();
            }
        }

        private void StopEngine()
        {
            m_isEngineOn = false;
            m_engineFadeDuration = k_EngineFadeDuration;
        }

        // In real time. The launch plays on through the long frames of a scene that just loaded, and the pause stops
        // the time of the game while the engine still fades out.
        private void FadeEngine()
        {
            if (!m_engineSource.isPlaying)
            {
                return;
            }

            float step = (Time.realtimeSinceStartup - m_engineFadeTime) / m_engineFadeDuration;
            m_engineFadeTime = Time.realtimeSinceStartup;
            m_engineSource.volume = Mathf.MoveTowards(m_engineSource.volume, m_isEngineOn ? 1f : 0f, step);
            if (!m_isEngineOn && m_engineSource.volume <= 0f)
            {
                m_engineSource.Stop();
            }
        }

        private void PlayMenuMusic()
        {
            m_isMusicOnHold = false;
            PlayTrack(Track.Menu);
        }

        private void PlayGameMusic()
        {
            m_isMusicOnHold = false;
            PlayTrack(Track.Game);
        }

        // Holds the current track. The position is kept, and unmuting does not end the
        // hold - only ResumeMusic or starting another track does.
        private void PauseMusic()
        {
            m_isMusicOnHold = true;
            m_musicSource.Pause();
        }

        // Pausing genuinely stops decoding, unlike volume 0, which keeps
        // burning CPU and battery on a phone while you hear nothing.
        private void PauseOrPlayMusic()
        {
            if (IsMusicSilent)
            {
                m_musicSource.Pause();
            }
            else
            {
                PlayTrack(m_currentTrack);
            }
        }

        private void ResumeMusic()
        {
            m_isMusicOnHold = false;
            PlayTrack(m_currentTrack);
        }

        private void CreateSources()
        {
            m_sfxSource = gameObject.AddComponent<AudioSource>();
            m_sfxSource.playOnAwake = false;
            m_sfxSource.outputAudioMixerGroup = m_sfxGroup;

            m_engineSource = gameObject.AddComponent<AudioSource>();
            m_engineSource.playOnAwake = false;
            m_engineSource.loop = true;
            m_engineSource.outputAudioMixerGroup = m_sfxGroup;

            m_musicSource = gameObject.AddComponent<AudioSource>();
            m_musicSource.playOnAwake = false;
            m_musicSource.loop = true;
            m_musicSource.outputAudioMixerGroup = m_musicGroup;
        }

        private void LoadPreferences()
        {
            SaveData saveData = SaveSystem.Data;
            m_useNewSounds = saveData.UseNewSounds;
            m_isMusicMuted = saveData.IsMusicMuted;
            m_isSfxMuted = saveData.IsSfxMuted;
            m_musicVolume = Mathf.Clamp01(saveData.MusicVolume);
            m_sfxVolume = Mathf.Clamp01(saveData.SfxVolume);
        }

        // Prefers the active style, but falls back to the other bank so a sound
        // that exists in only one style is still heard rather than silently missing.
        private AudioClip PickClip(AudioClip fromNew, AudioClip fromClassic)
        {
            if (m_useNewSounds)
            {
                return fromNew != null ? fromNew : fromClassic;
            }

            return fromClassic != null ? fromClassic : fromNew;
        }

        private IReadOnlyList<AudioClip> PickVariants(
            IReadOnlyList<AudioClip> fromNew, IReadOnlyList<AudioClip> fromClassic)
        {
            if (m_useNewSounds)
            {
                return fromNew.Count > 0 ? fromNew : fromClassic;
            }

            return fromClassic.Count > 0 ? fromClassic : fromNew;
        }

        private void PlaySfx(AudioClip clip)
        {
            // Muted SFX are not played at all - cheaper than playing them at zero volume.
            if (IsSfxSilent || clip == null)
            {
                return;
            }

            m_sfxSource.PlayOneShot(clip);
            OnEffectPlayed(clip);
        }

        private void OnEffectPlayed(AudioClip clip) => EffectPlayed?.Invoke(clip);

        private void PlayTrack(Track track)
        {
            m_currentTrack = track;

            AudioClip clip = GetTrackClip(track);
            if (clip == null)
            {
                m_musicSource.Stop();
                return;
            }

            if (m_musicSource.clip != clip)
            {
                m_musicSource.Stop();
                m_musicSource.clip = clip;
            }

            // Stay silent while muted, turned down or on hold; ToggleMusicMuted,
            // SetMusicVolume and ResumeMusic continue from the paused position.
            if (IsMusicSilent || m_isMusicOnHold)
            {
                return;
            }

            if (!m_musicSource.isPlaying)
            {
                m_musicSource.Play();
            }
        }

        private AudioClip GetTrackClip(Track track)
        {
            switch (track)
            {
                case Track.Menu:
                    return PickClip(NewSounds.MenuMusic, ClassicSounds.MenuMusic);

                case Track.Game:
                    return PickClip(NewSounds.GameMusic, ClassicSounds.GameMusic);

                default:
                    return null;
            }
        }

        // Keeps the playback position when the track changes, so switching style
        // mid-song is not jarring.
        private void SwapRunningMusicToCurrentStyle()
        {
            AudioClip clip = GetTrackClip(m_currentTrack);
            if (clip == null || m_musicSource.clip == clip)
            {
                return;
            }

            float position = m_musicSource.time;
            bool wasPlaying = m_musicSource.isPlaying;

            m_musicSource.Stop();
            m_musicSource.clip = clip;
            m_musicSource.time = Mathf.Clamp(position, 0f, Mathf.Max(0f, clip.length - k_TrackEndMargin));

            if (wasPlaying && !IsMusicSilent)
            {
                m_musicSource.Play();
            }
        }

        private void SwapRunningEngineToCurrentStyle()
        {
            if (!m_engineSource.isPlaying)
            {
                return;
            }

            AudioClip clip = PickClip(NewSounds.Engine, ClassicSounds.Engine);
            if (clip == null || m_engineSource.clip == clip)
            {
                return;
            }

            m_engineSource.clip = clip;
            m_engineSource.Play();
        }

        private static void ApplyVolume(AudioMixerGroup group, string parameter, float sliderPosition)
        {
            if (group != null)
            {
                group.audioMixer.SetFloat(parameter, ConvertSliderToDb(sliderPosition));
            }
        }

        private static float ConvertSliderToDb(float sliderPosition)
        {
            if (sliderPosition <= 0f)
            {
                return k_SilentDb;
            }

            return (sliderPosition - 1f) * k_VolumeRangeDb;
        }
    }
}
