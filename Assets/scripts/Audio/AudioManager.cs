using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Added for scene loading events

[Serializable]
public class SoundEffect
{
    public string soundName;
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume = 1f;
    [HideInInspector]
    public float defaultVolume;
}

[Serializable]
public class MusicTrack
{
    public string musicName;
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume = 1f;
    [HideInInspector]
    public float defaultVolume;
}

// Map a Scene Name to a Music Track Name in the Inspector
[Serializable]
public class SceneMusic
{
    public string sceneName;
    public string musicName;
    public bool loop = true;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    AudioListener listner;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Library")]
    public List<MusicTrack> musicList = new List<MusicTrack>();
    private Dictionary<string, MusicTrack> musicDictionary = new Dictionary<string, MusicTrack>();
    private MusicTrack currentMusicTrack;
    private float mainMusicVolume = 1f;

    [Header("Scene Music Mapping")]
    public List<SceneMusic> sceneMusicList = new List<SceneMusic>();

    [Header("SFX Library")]
    public List<SoundEffect> sfxList = new List<SoundEffect>();
    private Dictionary<string, SoundEffect> sfxDictionary = new Dictionary<string, SoundEffect>();

    private void Awake()
    {
        // Ensure only one instance exists across scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved main volumes
        mainMusicVolume = PlayerPrefs.GetFloat("Main_Music_Vol", 1f);
        musicSource.volume = mainMusicVolume;
        sfxSource.volume = PlayerPrefs.GetFloat("Main_SFX_Vol", 1f);

        // Load saved individual music volumes and populate lookup dictionary
        foreach (MusicTrack track in musicList)
        {
            track.defaultVolume = track.volume;
            track.volume = PlayerPrefs.GetFloat("Music_Vol_" + track.musicName, track.volume);
            if (!musicDictionary.ContainsKey(track.musicName))
            {
                musicDictionary.Add(track.musicName, track);
            }
        }

        // Load saved individual SFX volumes and populate lookup dictionary
        foreach (SoundEffect sfx in sfxList)
        {
            sfx.defaultVolume = sfx.volume;
            sfx.volume = PlayerPrefs.GetFloat("SFX_Vol_" + sfx.soundName, sfx.volume);
            if (!sfxDictionary.ContainsKey(sfx.soundName))
            {
                sfxDictionary.Add(sfx.soundName, sfx);
            }
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Automatically called every time a scene finishes loading
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (SceneMusic mapping in sceneMusicList)
        {
            if (mapping.sceneName == scene.name)
            {
                PlayMusic(mapping.musicName, mapping.loop);
                return;
            }
        }
    }

    // Play or switch background music by name from the Music List
    public void PlayMusic(string musicName, bool loop = true)
    {
        if (musicDictionary.TryGetValue(musicName, out MusicTrack track) && track.clip != null)
        {
            if (musicSource.clip == track.clip && musicSource.isPlaying) return;

            currentMusicTrack = track;
            musicSource.clip = track.clip;
            musicSource.loop = loop;
            musicSource.volume = mainMusicVolume * track.volume;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning("Music not found: " + musicName);
        }
    }

    // Overload: Keep support for playing an AudioClip directly if needed
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null || musicSource.clip == clip) return;

        currentMusicTrack = null;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = mainMusicVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
        sfxSource.Stop();
    }

    public void MuteAllSound()
    {
        AudioListener.volume = 0;
    }

    public void UnMuteAllSound()
    {
        AudioListener.volume = 1;
    }

    // Play 2D sound effect by name from the SFX List
    public void PlaySFX(string soundName)
    {
        if (sfxDictionary.TryGetValue(soundName, out SoundEffect sfx) && sfx.clip != null)
        {
            sfxSource.PlayOneShot(sfx.clip, sfx.volume);
        }
        else
        {
            Debug.LogWarning("Sound not found: " + soundName);
        }
    }

    // Play sound effect with slight pitch variation (Sound Variations)
    public void PlayRandomPitchSFX(string soundName, float minPitch = 0.75f, float maxPitch = 1.25f)
    {
        if (sfxDictionary.TryGetValue(soundName, out SoundEffect sfx) && sfx.clip != null)
        {
            float randomPitch = UnityEngine.Random.Range(minPitch, maxPitch);
            sfxSource.pitch = randomPitch;
            sfxSource.PlayOneShot(sfx.clip, sfx.volume);

            StopAllCoroutines();
            StartCoroutine(ResetPitchAfterDelay(sfx.clip.length / randomPitch));
        }
        else
        {
            Debug.LogWarning("Sound not found: " + soundName);
        }
    }

    private System.Collections.IEnumerator ResetPitchAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        sfxSource.pitch = 1f;
    }

    // Play a 3D sound at a specific world position (Useful for the passing cars obstacle)
    public void PlaySFX3D(string soundName, Vector3 position)
    {
        if (sfxDictionary.TryGetValue(soundName, out SoundEffect sfx) && sfx.clip != null)
        {
            AudioSource.PlayClipAtPoint(sfx.clip, position, sfx.volume * sfxSource.volume);
        }
        else
        {
            Debug.LogWarning("Sound not found: " + soundName);
        }
    }

    // Volume controls (0.0 to 1.0) with automatic saving
    public void SetMusicVolume(float volume)
    {
        mainMusicVolume = Mathf.Clamp01(volume);

        // Multiply main music volume with the currently playing track's individual volume
        float trackVol = currentMusicTrack != null ? currentMusicTrack.volume : 1f;
        musicSource.volume = mainMusicVolume * trackVol;

        PlayerPrefs.SetFloat("Main_Music_Vol", mainMusicVolume);
        PlayerPrefs.Save();
    }

    public float GetMusicVolume() => mainMusicVolume;

    public void SetIndividualMusicVolume(string musicName, float volume)
    {
        if (musicDictionary.TryGetValue(musicName, out MusicTrack track))
        {
            track.volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat("Music_Vol_" + musicName, track.volume);
            PlayerPrefs.Save();

            // Update live volume if this track is currently playing
            if (currentMusicTrack == track)
            {
                musicSource.volume = mainMusicVolume * track.volume;
            }
        }
    }

    public float GetIndividualMusicVolume(string musicName)
    {
        if (musicDictionary.TryGetValue(musicName, out MusicTrack track))
        {
            return track.volume;
        }
        return 1f;
    }

    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("Main_SFX_Vol", sfxSource.volume);
        PlayerPrefs.Save();
    }

    public float GetSFXVolume() => sfxSource.volume;

    public void SetIndividualSFXVolume(string soundName, float volume)
    {
        if (sfxDictionary.TryGetValue(soundName, out SoundEffect sfx))
        {
            sfx.volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat("SFX_Vol_" + soundName, sfx.volume);
            PlayerPrefs.Save();
        }
    }

    public float GetIndividualSFXVolume(string soundName)
    {
        if (sfxDictionary.TryGetValue(soundName, out SoundEffect sfx))
        {
            return sfx.volume;
        }
        return 1f;
    }

    public void ResetAllVolumes()
    {
        SetMusicVolume(1f);
        SetSFXVolume(1f);

        foreach (MusicTrack track in musicList)
        {
            SetIndividualMusicVolume(track.musicName, track.defaultVolume);
        }

        foreach (SoundEffect sfx in sfxList)
        {
            SetIndividualSFXVolume(sfx.soundName, sfx.defaultVolume);
        }
    }
}