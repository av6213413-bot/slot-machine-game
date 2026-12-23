using UnityEngine;
using SlotMachine.Utilities;
using System.Collections.Generic;

namespace SlotMachine.Systems
{
    /// <summary>
    /// Manages all audio playback in the slot machine game.
    /// Handles sound effects, music, and volume controls.
    /// Uses audio pooling for efficient sound effect management.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        
        private Dictionary<AudioClipType, AudioClip> _audioClips = new Dictionary<AudioClipType, AudioClip>();
        private List<AudioSource> _sfxPool = new List<AudioSource>();
        private const int SFX_POOL_SIZE = 10;

        private static AudioManager _instance;

        private void Awake()
        {
            // Singleton pattern for game-wide audio management
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            InitializeAudioPool();
            LoadAudioClips();
            ApplyVolumeSettings();
        }

        /// <summary>
        /// Initializes the audio source pool for efficient SFX playback.
        /// </summary>
        private void InitializeAudioPool()
        {
            for (int i = 0; i < SFX_POOL_SIZE; i++)
            {
                GameObject poolObject = new GameObject($"PooledAudioSource_{i}");
                poolObject.transform.SetParent(transform);
                AudioSource audioSource = poolObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                _sfxPool.Add(audioSource);
            }
        }

        /// <summary>
        /// Loads audio clips from Resources folder.
        /// In production, these would be loaded from your audio assets.
        /// </summary>
        private void LoadAudioClips()
        {
            // Load audio clips from Resources/Audio folder
            // This is a placeholder - actual implementation depends on your asset structure
            
            // For now, we'll set up the structure for audio loading
            // In Unity editor, you would add AudioClips to these SerializeFields

            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log("AudioManager: Audio clips loaded");
            }
        }

        /// <summary>
        /// Plays a sound effect using the pooled audio sources.
        /// </summary>
        /// <param name="clipType">Type of audio clip to play</param>
        /// <param name="volume">Volume level (0-1)</param>
        public void PlaySFX(AudioClipType clipType, float volume = 1f)
        {
            if (!_audioClips.ContainsKey(clipType))
            {
                if (Constants.DEBUG_ENABLED)
                {
                    Debug.LogWarning($"AudioClip of type {clipType} not found");
                }
                return;
            }

            AudioSource source = GetAvailableAudioSource();
            if (source != null)
            {
                source.clip = _audioClips[clipType];
                source.volume = volume * Constants.SFX_VOLUME;
                source.Play();
            }
        }

        /// <summary>
        /// Plays background music in a loop.
        /// </summary>
        /// <param name="clipType">Type of audio clip to play</param>
        /// <param name="volume">Volume level (0-1)</param>
        public void PlayMusic(AudioClipType clipType, float volume = 1f)
        {
            if (!_audioClips.ContainsKey(clipType))
            {
                Debug.LogWarning($"AudioClip of type {clipType} not found");
                return;
            }

            musicSource.clip = _audioClips[clipType];
            musicSource.volume = volume * Constants.MUSIC_VOLUME;
            musicSource.loop = true;
            musicSource.Play();
        }

        /// <summary>
        /// Stops background music.
        /// </summary>
        public void StopMusic()
        {
            if (musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        /// <summary>
        /// Gets an available audio source from the pool.
        /// </summary>
        private AudioSource GetAvailableAudioSource()
        {
            foreach (AudioSource source in _sfxPool)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }

            // If all are playing, return the oldest one (will be interrupted)
            return _sfxPool.Count > 0 ? _sfxPool[0] : null;
        }

        /// <summary>
        /// Sets the master volume level.
        /// </summary>
        /// <param name="volume">Volume level (0-1)</param>
        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// Sets the music volume level.
        /// </summary>
        /// <param name="volume">Volume level (0-1)</param>
        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
            {
                musicSource.volume = Mathf.Clamp01(volume) * Constants.MUSIC_VOLUME;
            }
        }

        /// <summary>
        /// Sets the SFX volume level.
        /// </summary>
        /// <param name="volume">Volume level (0-1)</param>
        public void SetSFXVolume(float volume)
        {
            // This would apply to all pooled audio sources
            foreach (AudioSource source in _sfxPool)
            {
                source.volume = Mathf.Clamp01(volume) * Constants.SFX_VOLUME;
            }
        }

        /// <summary>
        /// Applies default volume settings from constants.
        /// </summary>
        private void ApplyVolumeSettings()
        {
            SetMasterVolume(Constants.MASTER_VOLUME);
            SetMusicVolume(1f);
            SetSFXVolume(1f);
        }

        /// <summary>
        /// Mutes all audio.
        /// </summary>
        public void MuteAll()
        {
            AudioListener.volume = 0f;
        }

        /// <summary>
        /// Unmutes all audio.
        /// </summary>
        public void UnmuteAll()
        {
            AudioListener.volume = Constants.MASTER_VOLUME;
        }

        /// <summary>
        /// Registers an audio clip with the manager.
        /// </summary>
        /// <param name="clipType">Type of audio clip</param>
        /// <param name="clip">The audio clip to register</param>
        public void RegisterAudioClip(AudioClipType clipType, AudioClip clip)
        {
            if (clip != null)
            {
                _audioClips[clipType] = clip;
            }
        }

        /// <summary>
        /// Gets the singleton instance of AudioManager.
        /// </summary>
        public static AudioManager Instance => _instance;

        /// <summary>
        /// Checks if the audio manager is initialized and ready.
        /// </summary>
        public bool IsReady => _instance != null && _audioClips.Count > 0;
    }
}
