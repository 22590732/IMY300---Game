using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer; // Assign your MasterMixer here

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider ambienceSlider;
    [SerializeField] private Slider sfxSlider;


    void Start()
    {
        // Initialize sliders with current values
        InitializeSliders();
        gameObject.SetActive(false);
    }

    private void InitializeSliders()
    {
        // Load saved settings or set defaults
        masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 0.8f);
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        ambienceSlider.value = PlayerPrefs.GetFloat("AmbienceVolume", 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.8f);

        // Apply initial settings
        SetMasterVolume(masterVolumeSlider.value);
        SetMusicVolume(musicSlider.value);
        SetAmbienceVolume(ambienceSlider.value);
        SetSFXVolume(sfxSlider.value);
    }

    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetAmbienceVolume(float volume)
    {
        audioMixer.SetFloat("AmbienceVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("AmbienceVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void ApplySettings()
    {
        PlayerPrefs.Save();
        Sounds.Instance.PlaySFX("ButtonClick");
        Debug.Log("Settings applied and saved!");
    }

    public void Back()
    {
        Sounds.Instance.PlaySFX("ButtonClick");
        gameObject.SetActive(false);
        // This will be handled by the respective menu managers
    }
}