using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;


public class Sounds : MonoBehaviour
{
    private Dictionary<string, AudioClip> soundDictionary;
    public static Sounds Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Music Audio Source")]
    [SerializeField] private AudioSource musicSource;

    [Header("Ambience Audio Source")]
    [SerializeField] private AudioSource ambienceSource;

    [Header("SFX Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    public AudioClip MainTheme;
    public AudioClip Lobby;
    public AudioClip Rooftop;
    public AudioClip HotelRoom;
    public AudioClip StaffRoom;
    public AudioClip Pub;
    public AudioClip Chapel;

    [Header("Ambience")]
    public AudioClip Outdoor;
    public AudioClip Voices;

    [Header("Sound Effects")]
    public AudioClip PlayerMove;
    public AudioClip ButtonClick;
    public AudioClip DoorOpen;
    public AudioClip BoundaryError;
    public AudioClip PageTurn;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        InitializeSoundDictionary();
        CheckSounds();
        SetupAudioOutputs();
    }

    void OnEnable()
    {
        // Subscribe to the sceneLoaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Add to your Sounds.cs script
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene loaded: " + scene.name);

        // Small delay to ensure everything is initialized
        StartCoroutine(PlaySceneAudioWithDelay(scene.name, 0.1f));
    }

    private System.Collections.IEnumerator PlaySceneAudioWithDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);

        try
        {
            switch (sceneName)
            {
                case "MainMenu":
                    //PlayMusic("MainTheme");
                    StopAmbience();
                    Debug.Log("Playing MainTheme for MainMenu");
                    break;

                case "Lobby1":
                    PlayAmbience("Voices");
                    PlayMusic("Lobby");
                    Debug.Log("Playing Outdoor ambience and Lobby music for lobby 1");
                    break;

                case "Lobby2":
                    PlayAmbience("Voices");
                    PlayMusic("Lobby");
                    Debug.Log("Playing voices ambience and Lobby music for lobby 2");
                    break;

                case "Chapel":
                    StopAmbience();
                    PlayMusic("Chapel");
                    Debug.Log("Playing Voices ambience and HotelRoom music for HotelScene");
                    break;

                case "Passage":
                    StopAmbience();
                    StopMusic();
                    Debug.Log("Stopping Music and ambience");
                    break;

                case "Pub":
                    StopAmbience();
                    PlayMusic("Pub");
                    Debug.Log("Playing Voices for Pub");
                    break;

                case "Rooftop":
                    PlayAmbience("Outdoor");
                    StopMusic();
                    Debug.Log("Playing Outdoor for Rooftop");
                    break;


                default:
                    // For scenes without specific audio, you might want to stop audio
                    // or play default ambience
                    if (!sceneName.Contains("Init") && !sceneName.Contains("Loader"))
                    {
                        //PlayAmbience("Outdoor"); // Default ambience
                        StopAmbience();
                        StopMusic();
                    }
                    break;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Error playing audio for scene {sceneName}: {e.Message}");
        }
    }

    private void SetupAudioOutputs()
    {
        // Set the output for each audio source to the appropriate mixer group
        if (musicSource != null)
        {
            musicSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("Music")[0];
        }

        if (ambienceSource != null)
        {
            ambienceSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("Ambience")[0];
        }

        if (sfxSource != null)
        {
            sfxSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SFX")[0];
        }
    }

    private void CheckSounds()
    {
        List<string> missingSounds = new List<string>();

        // Check Music
        if (MainTheme == null) missingSounds.Add("MainTheme");
        if (Lobby == null) missingSounds.Add("Lobby");
        if (Rooftop == null) missingSounds.Add("Rooftop");
        if (HotelRoom == null) missingSounds.Add("HotelRoom");
        if (StaffRoom == null) missingSounds.Add("StaffRoom");
        if (Pub == null) missingSounds.Add("Pub");
        if (Chapel == null) missingSounds.Add("Chapel");

        // Check Ambience
        if (Outdoor == null) missingSounds.Add("Outdoor");
        if (Voices == null) missingSounds.Add("Voices");

        // Check SFX
        if (PlayerMove == null) missingSounds.Add("PlayerMove");
        if (ButtonClick == null) missingSounds.Add("ButtonClick");
        if (DoorOpen == null) missingSounds.Add("DoorOpen");
        if (BoundaryError == null) missingSounds.Add("BoundaryError");
        if (PageTurn == null) missingSounds.Add("PageTurn");

        if (missingSounds.Count > 0)
        {
            Debug.LogWarning($"Missing sounds in {gameObject.name}: {string.Join(", ", missingSounds)}");
        }
    }

    private void InitializeSoundDictionary()
    {
        soundDictionary = new Dictionary<string, AudioClip>
        {
            // Music
            { "MainTheme", MainTheme },
            { "Lobby", Lobby },
            { "Rooftop", Rooftop },
            { "HotelRoom", HotelRoom },
            { "StaffRoom", StaffRoom },
            { "Pub", Pub },
            { "Chapel", Chapel },
            
            // Ambience
            { "Outdoor", Outdoor },
            { "Voices", Voices },
            
            // SFX
            { "PlayerMove", PlayerMove },
            { "ButtonClick", ButtonClick },
            { "DoorOpen", DoorOpen },
            { "BoundaryError", BoundaryError },
            { "PageTurn", PageTurn }
        };
    }

    // Music Methods
    public void PlayMusic(string musicName)
    {
        if (soundDictionary.TryGetValue(musicName, out AudioClip clip) && clip != null)
        {
            if (musicSource != null)
            {
                musicSource.clip = clip;
                musicSource.Play();
            }
            else
            {
                Debug.LogWarning("Music source is not assigned.");
            }
        }
        else
        {
            Debug.LogWarning($"Music '{musicName}' not found or is null.");
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    // Ambience Methods
    public void PlayAmbience(string ambienceName, bool loop = true)
    {
        if (soundDictionary.TryGetValue(ambienceName, out AudioClip clip) && clip != null)
        {
            if (ambienceSource != null)
            {
                ambienceSource.clip = clip;
                ambienceSource.loop = loop;
                ambienceSource.Play();
            }
            else
            {
                Debug.LogWarning("Ambience source is not assigned.");
            }
        }
        else
        {
            Debug.LogWarning($"Ambience '{ambienceName}' not found or is null.");
        }
    }

    public void StopAmbience()
    {
        if (ambienceSource != null && ambienceSource.isPlaying)
        {
            ambienceSource.Stop();
        }
    }

    // SFX Methods
    public void PlaySFX(string sfxName)
    {
        if (soundDictionary.TryGetValue(sfxName, out AudioClip clip) && clip != null)
        {
            if (sfxSource != null)
            {
                sfxSource.PlayOneShot(clip);
            }
            else
            {
                Debug.LogWarning("SFX source is not assigned.");
            }
        }
        else
        {
            Debug.LogWarning($"SFX '{sfxName}' not found or is null.");
        }
    }

    public void StopSFX()
    {
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    // Volume Control Methods
    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
    }

    public void SetAmbienceVolume(float volume)
    {
        audioMixer.SetFloat("AmbienceVolume", Mathf.Log10(volume) * 20);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
    }

    public void SetSFXPitch(float pitch)
    {
        if (sfxSource != null)
        {
            sfxSource.pitch = pitch;
        }
    }

    public void ResetSFXPitch()
    {
        if (sfxSource != null)
        {
            sfxSource.pitch = 1f;
        }
    }
}