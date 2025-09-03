using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    static MusicManager _instance;
    public static MusicManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MusicManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] AudioClip backgroundMusic;
    [SerializeField] AudioClip colorRushMusic;
    [SerializeField] AudioClip whoIsTheMostMusic;
    [SerializeField] AudioClip passTheBombMusic;
    [SerializeField] AudioClip bossMusic;
    [SerializeField] AudioClip victoryMusic;
    [SerializeField] AudioSource audioSource;

    int startingMusicVolume = 50;
    
    
    void Awake()
    {        
        if (_instance == null) 
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public void PlayMainMusic()
    {
        audioSource.Stop();
        audioSource.clip = backgroundMusic;
        audioSource.Play();
    }

    public void PlayColorRushMusic()
    {
        audioSource.Stop();
        audioSource.clip = colorRushMusic;
        audioSource.Play();
    }

    public void PlayWhoIsMostMusic()
    {
        audioSource.Stop();
        audioSource.clip = whoIsTheMostMusic;
        audioSource.Play();
    }

    public void PlayPassTheBombMusic()
    {
        audioSource.Stop();
        audioSource.clip = passTheBombMusic;
        audioSource.Play();
    }

    public void PlayBossMusic()
    {
        audioSource.Stop();
        audioSource.clip = bossMusic;
        audioSource.Play();
    }
    
    public void PlayVictoryMusic()
    {
        audioSource.Stop();
        audioSource.clip = victoryMusic;
        audioSource.volume *= 0.75f;
        audioSource.Play();
    }

    public void Play()
    {
        audioSource.Play();
    }

    public void Stop()
    {
        audioSource.Stop();
    }

    public void SetMusicVolume(int value100, bool startingSave)
    {
        audioSource.volume = value100 / 100f;

        if (startingSave) startingMusicVolume = value100;
    }

    public void RestoreStartingMusicVolume()
    {
        audioSource.DOFade(startingMusicVolume / 100f, 1f);
    }

    public void DimMusicVolume()
    {
        audioSource.DOFade(startingMusicVolume / 100f / 5f, 1f);
    }
}
