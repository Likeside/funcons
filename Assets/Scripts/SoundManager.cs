using Cysharp.Threading.Tasks;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    static SoundManager _instance;
    public static SoundManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SoundManager>();
            }
            return _instance;
        }
    }
    
    [SerializeField] AudioSource phrasesSource;
    [SerializeField] AudioSource effectsSource;

    public AudioClip readySound;
    public AudioClip scoresReadyPressedSound;
    public AudioClip explosionSound;
    public AudioClip wrongAnswerSound;
    public AudioClip bossHealingSound;
    public AudioClip bossGotDamageSound;
    public AudioClip applauseSound;


    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetSoundVolume(int newVolume)
    {
        effectsSource.volume = newVolume / 100f;
    }

    public void SetVoiceoverVolume(int newVolume)
    {
        phrasesSource.volume = newVolume / 100f;
    }

    public void PlayPhrase(AudioClip audioClip)
    {
        Debug.Log("PlayPhrase " + audioClip.name);
        phrasesSource.Stop();
        phrasesSource.clip = audioClip;
        phrasesSource.Play();
    }

    public void PlayEffect(AudioClip audioClip)
    {
        Debug.Log("PlayEffect " + audioClip.name);
        effectsSource.Stop();
        effectsSource.clip = audioClip;
        effectsSource.Play();
    }

    public async UniTask PlayPhraseAndWait(AudioClip audioClip, int additionalWaitMs = 0)
    {
        if (audioClip == null)
        {
            Debug.LogWarning("PlayPhraseAndWait got null audioClip.");
            return;
        }

        Debug.Log($"PlayPhraseAndWait {audioClip.name} with length={audioClip.length}");
        if (phrasesSource.isPlaying) phrasesSource.Stop();
        phrasesSource.clip = audioClip;
        phrasesSource.time = 0f;
        await UniTask.DelayFrame(1);
        phrasesSource.Play();
        await UniTask.Delay((int)(audioClip.length * 1000) + additionalWaitMs);
    }

    public void PlayPhrase(AudioClip audioClip, float delay)
    {
        PlayPhraseAsync(audioClip, delay).Forget();
    }

    async UniTask PlayPhraseAsync(AudioClip audioClip, float delay)
    {
        int delayMs = (int)(delay * 1000);
        await UniTask.Delay(delayMs);
        PlayPhrase(audioClip);
    }


    public void PlayReadyPressed()
    {
        PlayEffect(readySound);
    }

    public void PlayScoresReadyPressed()
    {
        PlayEffect(scoresReadyPressedSound);
    }

    public void PlayBombExplosion()
    {
        PlayEffect(explosionSound);
    }

    public void PlayWrongAnswer()
    {
        PlayEffect(wrongAnswerSound);
    }

    public void PlayBossHealing()
    {
        PlayEffect(bossHealingSound);
    }

    public void PlayBossGotDamage()
    {
        PlayEffect(bossGotDamageSound);
    }

    public void PlayApplauseSound()
    {
        PlayEffect(applauseSound);
    }
}