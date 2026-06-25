using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        SetMusic(musicSlider.value);
        SetSFX(sfxSlider.value);

        musicSlider.onValueChanged.AddListener(SetMusic);
        sfxSlider.onValueChanged.AddListener(SetSFX);
    }

    void SetMusic(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.musicSource.volume = value;
        }

        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    void SetSFX(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.sfxSource.volume = value;
            AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

            foreach (AudioSource a in allAudio)
            {
                if (a != SoundManager.Instance.musicSource)
                {
                    a.volume = value;
                }
            }
        }

        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}