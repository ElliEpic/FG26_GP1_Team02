using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class SoundEffect
{
    public string soundName;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    [HideInInspector] public float defaultVolume;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    AudioListener listner;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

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
        musicSource.volume = PlayerPrefs.GetFloat("Main_Music_Vol", 1f);
        sfxSource.volume = PlayerPrefs.GetFloat("Main_SFX_Vol", 1f);

        // Load saved individual volumes and populate lookup dictionary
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

    // Play or switch background music
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null || musicSource.clip == clip) return;

        musicSource.clip = clip;
        musicSource.loop = loop;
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

    // Play a 3D sound at a specific world position (Usefull for the passing cars obstacle)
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
        musicSource.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("Main_Music_Vol", musicSource.volume);
        PlayerPrefs.Save();
    }

    public float GetMusicVolume() => musicSource.volume;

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

        foreach (SoundEffect sfx in sfxList)
        {
            SetIndividualSFXVolume(sfx.soundName, sfx.defaultVolume);
        }
    }
}