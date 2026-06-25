using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public float currentSFXVolume = 1f;

    public AudioSource sfxSource;
    public AudioSource musicSource;

    public AudioClip moneySound;
    public AudioClip backgroundMusic;
    public AudioClip buySound;

    public AudioClip pourTeaSound;
    public AudioClip toppingSound;

    //void Awake()
    //{
    //    Instance = this;
    //}
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayMoneySound()
    {
        sfxSource.clip = moneySound;
        sfxSource.time = 0.6f;
        sfxSource.Play();
    }

    public void PlayBuySound()
    {
        sfxSource.clip = buySound;
        sfxSource.Play();
    }

    public void PlayPourTeaSound()
    {
        sfxSource.PlayOneShot(pourTeaSound, currentSFXVolume);
    }

    public void PlayToppingSound()
    {
        sfxSource.clip = toppingSound;
        sfxSource.Play();

        Invoke(nameof(StopSFX), 1f);
    }

    private void StopSFX()
    {
        sfxSource.Stop();
    }
}