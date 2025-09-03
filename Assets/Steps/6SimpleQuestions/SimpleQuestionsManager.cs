using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class SimpleQuestionsManager : MonoBehaviour
{
    static SimpleQuestionsManager _instance;
    public static SimpleQuestionsManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SimpleQuestionsManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject serverPanel;

    [SerializeField] GameObject questionObject;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] Image timerImage;

    [SerializeField] GameObject buttonsPanel;
    [SerializeField] GameObject imagePanel;
    [SerializeField] GameObject videoPanel;
    [SerializeField] GameObject sliderPanel;
    [SerializeField] TextMeshProUGUI sliderCorrectAnswerText;
    [SerializeField] Image questionImage;
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] GameObject bossPanel;
    [SerializeField] BossHeart[] bossHearts;
    [SerializeField] TextMeshProUGUI bossStreakText;
    [SerializeField] Image bossDeadImage;
    [SerializeField] Image bossBodyImage;
    [SerializeField] Image bossALImage;
    [SerializeField] Image bossARImage;
    [SerializeField] Image bossHRImage;
    [SerializeField] Image bossHLImage;
    [SerializeField] Image bossLLImage;
    [SerializeField] Image bossLRImage;
    [SerializeField] TextMeshProUGUI bossRoundsRemainingText;

    int currentQuestionId;
    float timeToAnswer;
    float answerStartedTime;
    bool timerActive;
    int correctButtonAnswerId;
    int correctSliderAnswerValue = -1;
    int[] playersAnswers = new int[8] { -1, -1, -1, -1, -1, -1, -1, -1 };
    int correctAnswerDisplayTime = 4000;
    int bossHealth = 10;
    int bossAnswerGiven = -1;
    [SerializeField] Animation bossBombAttackAnimation;
    [SerializeField] GameObject bossBombAttackExplosion;
    int bossCorrectStreak = 0;
    bool shouldResumeVideo = false;
    public string fant;
    AudioClip fantAudioClip;

    public bool roundComplete;

    [SerializeField] TextMeshProUGUI fantText;
    [SerializeField] GameObject fantPanel;
    [SerializeField] float fantProbabilityThreshold = 0.75f;

    SimpleQuestion simpleQuestion;

    int previousQuestionId = -1;

    bool[] playerReadRules = new bool[8];

    void Awake()
    {
        MyTcpServer.Instance.OnEvent += AnswerPressedEvent;
        MyTcpServer.Instance.OnEvent += SliderPressedEvent;
        MyTcpServer.Instance.OnEvent += PlayerReadRulesEvent;

        serverPanel.SetActiveFade(true, 0.25f).Forget();
        
        timerImage.gameObject.SetActive(false);
        questionObject.SetActive(false);
    }

    IEnumerator Start()
    {
        int readyCount = 0;
        while (readyCount != GameManager.Instance.targetPlayerCount)
        {
            readyCount = 0;
            for (int i = 0; i < playerReadRules.Length; i++)
            {
                if (playerReadRules[i] == true) readyCount++;
            }

            yield return null;
        }
        
        LoadingScreen.InstanceOnScene.FadeOut();
        MyTcpServer.Instance.SendEvent(NetworkManager.FadeOutLoadingScreen, "1");
        DisplayNextQuestion(currentQuestionId, 2500).Forget();
    }

    void OnDestroy()
    {
        if (MyTcpServer.Instance != null)
        {
            MyTcpServer.Instance.OnEvent -= AnswerPressedEvent;
            MyTcpServer.Instance.OnEvent -= SliderPressedEvent;
            MyTcpServer.Instance.OnEvent -= PlayerReadRulesEvent;
        }
    }

    public void PlayerReadRulesEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.RulesRead))
        {
            int targetClientId = int.Parse(data);
            
            playerReadRules[targetClientId] = true;

            UdpSender.FocusLightAsync(targetClientId + 1).Forget();
        }
    }

    async UniTask DisplayNextQuestion(int questionId, int delayMs = 0)
    {
        if (questionId == previousQuestionId)
        {
            Debug.LogWarning($"DisplayNextQuestion() questionId == previousQuestionId == {questionId}");
            return;
        }

        timerActive = false;

        Debug.Log("DisplayNextQuestion " + questionId);
            
        if (delayMs > 0) await UniTask.Delay(delayMs); // TODO instead start sending only when all clients loaded the scene

        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round7)
            UdpSender.SendUdpToLightsAsync("light=6").Forget();
        else
        {
            UdpSender.SendUdpToLightsAsync("light=3").Forget();
            UdpSender.SpotLightColorAllAsync(UdpSender.SpotLightColor.Yellow).Forget();
        }

        playersAnswers = new int[8] { -1, -1, -1, -1, -1, -1, -1, -1 };

        simpleQuestion = null;
        VideoQuestion videoQuestion = null;
        SimpleQuestionWNumber simpleQuestionWNumber = null;
        VideoQuestionWNumber videoQuestionWNumber = null;
        WrongAnswerSimple[] wrongAnswersSimple = null;
        string correctAnswer = null;
        bool videoThisTime = false;
        int newQuestionId = 0;
        bossAnswerGiven = -1;
        shouldResumeVideo = false;
        bool shouldShowButtonPanel = false;
        bool shouldPlayVoiceover = false;
        AudioClip voiceOverClip = null;
        int roundNum = 0;
        int inRoundQuestionId = -1;

        switch (GameManager.Instance.CurrentGameStep)
        {
            case GameManager.GameStep.Round1:
                simpleQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_1[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round1AnswerTimeSeconds;
                shouldPlayVoiceover = true;
                voiceOverClip = simpleQuestion.Voiceover.audioClip;
                questionText.text = simpleQuestion.Question;
                correctButtonAnswerId = Random.Range(0, simpleQuestion.Wrong_answer.Length + 1);
                correctAnswer = simpleQuestion.Correct_answer;
                wrongAnswersSimple = simpleQuestion.Wrong_answer;

                if (!string.IsNullOrEmpty(simpleQuestion.FantText))
                {
                    fant = simpleQuestion.FantText;
                    fantAudioClip = simpleQuestion.FantVoiceover?.audioClip;
                }

                if (simpleQuestion.Image.texture != null)
                {
                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    questionImage.sprite = simpleQuestion.Image.texture.ToSprite();
                    buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                    imagePanel.SetActiveFade(true, 0.25f).Forget();
                    await videoPanel.SetActiveFade(false, 0.25f);
                }
                else
                {
                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    shouldShowButtonPanel = true;
                    imagePanel.SetActiveFade(false, 0.25f).Forget();
                    await videoPanel.SetActiveFade(false, 0.25f);
                }
                break;

            case GameManager.GameStep.Round2:
                simpleQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_2[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round2AnswerTimeSeconds;
                shouldPlayVoiceover = true;
                voiceOverClip = simpleQuestion.Voiceover.audioClip;
                questionText.text = simpleQuestion.Question;
                correctButtonAnswerId = Random.Range(0, simpleQuestion.Wrong_answer.Length + 1);
                correctAnswer = simpleQuestion.Correct_answer;
                wrongAnswersSimple = simpleQuestion.Wrong_answer;

                if (!string.IsNullOrEmpty(simpleQuestion.FantText))
                {
                    fant = simpleQuestion.FantText;
                    fantAudioClip = simpleQuestion.FantVoiceover?.audioClip;
                }

                if (simpleQuestion.Image.texture != null)
                {
                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionImage.sprite = simpleQuestion.Image.texture.ToSprite();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                    imagePanel.SetActiveFade(true, 0.25f).Forget();
                    await videoPanel.SetActiveFade(false, 0.25f);
                }
                else
                {
                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    shouldShowButtonPanel = true;
                    imagePanel.SetActiveFade(false, 0.25f).Forget();
                    await videoPanel.SetActiveFade(false, 0.25f);
                }
                break;

            case GameManager.GameStep.Round3:
                videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_3[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round3AnswerTimeSeconds;
                questionText.text = videoQuestion.Question_name;
                correctButtonAnswerId = Random.Range(0, videoQuestion.Wrong_answer.Length + 1);
                correctAnswer = videoQuestion.Correct_answer;
                wrongAnswersSimple = videoQuestion.Wrong_answer;

                if (!string.IsNullOrEmpty(videoQuestion.FantText))
                {
                    fant = videoQuestion.FantText;
                    fantAudioClip = videoQuestion.FantVoiceover?.audioClip;
                }

                SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                questionObject.SetActiveFade(true, 0.25f).Forget();
                buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                imagePanel.SetActiveFade(false, 0.25f).Forget();

                videoPlayer.Stop();
                videoPlayer.time = 0f;
                videoPlayer.targetTexture.ClearOutRenderTexture();

                await videoPanel.SetActiveFade(true, 0.25f);

                Debug.Log("Trying to play video " + videoQuestion.Question.pathOnDisk);
                videoPlayer.url = videoQuestion.Question.pathOnDisk;
                videoPlayer.Prepare();
                while (videoPlayer.isPrepared == false) await UniTask.Yield();
                videoPlayer.Play();
                MusicManager.Instance.DimMusicVolume();
                Debug.LogWarning(videoPlayer.length);


                if (videoQuestion.Pause_at_seconds != 0f)
                {
                    shouldResumeVideo = true;
                    await UniTask.Delay((int)(1000 * (float)videoQuestion.Pause_at_seconds));
                    videoPlayer.Pause();
                }
                else
                {
                    await UniTask.Delay((int)(1000 * (float)videoPlayer.length));
                }
                MusicManager.Instance.RestoreStartingMusicVolume();

                break;

            case GameManager.GameStep.Round4:
                videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_4[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round4AnswerTimeSeconds;
                questionText.text = videoQuestion.Question_name;
                correctButtonAnswerId = Random.Range(0, videoQuestion.Wrong_answer.Length + 1);
                correctAnswer = videoQuestion.Correct_answer;
                wrongAnswersSimple = videoQuestion.Wrong_answer;

                if (!string.IsNullOrEmpty(videoQuestion.FantText))
                {
                    fant = videoQuestion.FantText;
                    fantAudioClip = videoQuestion.FantVoiceover?.audioClip;
                }

                SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                imagePanel.SetActiveFade(false, 0.25f).Forget();

                videoPlayer.Stop();
                videoPlayer.time = 0f;
                videoPlayer.targetTexture.ClearOutRenderTexture();

                await videoPanel.SetActiveFade(true, 0.25f);

                Debug.Log("Trying to play video " + videoQuestion.Question.pathOnDisk);
                videoPlayer.url = videoQuestion.Question.pathOnDisk;
                videoPlayer.Prepare();
                while (videoPlayer.isPrepared == false) await UniTask.Yield();
                MusicManager.Instance.DimMusicVolume();
                videoPlayer.Play();

                if (videoQuestion.Pause_at_seconds != 0f)
                {
                    shouldResumeVideo = true;
                    await UniTask.Delay((int)(1000 * (float)videoQuestion.Pause_at_seconds));
                    videoPlayer.Pause();
                }
                else
                {
                    await UniTask.Delay((int)(1000 * (float)videoPlayer.length));
                }
                MusicManager.Instance.RestoreStartingMusicVolume();

                questionObject.SetActiveFade(true, 0.25f).Forget();

                break;

            case GameManager.GameStep.Round5:
                int simpleQuestionCount5 = GameManager.Instance.chosenQuiestionSet.Simple_questions_w_number_5?.Length ?? 0;
                int videoQuestionCount = GameManager.Instance.chosenQuiestionSet.Video_questions_w_number_5?.Length ?? 0;

                if (questionId < simpleQuestionCount5 + videoQuestionCount)
                {
                    if (questionId < simpleQuestionCount5)
                    {
                        videoThisTime = false;
                        newQuestionId = questionId;
                    }
                    else
                    {
                        videoThisTime = true;
                        newQuestionId = questionId - simpleQuestionCount5;
                    }
                }
                Debug.Log("videoThisTime " + videoThisTime);

                if (!videoThisTime)
                {
                    simpleQuestionWNumber = GameManager.Instance.chosenQuiestionSet.Simple_questions_w_number_5[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round5AnswerTimeSeconds;
                    shouldPlayVoiceover = true;
                    voiceOverClip = simpleQuestionWNumber.Voiceover.audioClip;
                    questionText.text = simpleQuestionWNumber.Question;
                    correctSliderAnswerValue = simpleQuestionWNumber.Correct_answer;

                    if (!string.IsNullOrEmpty(simpleQuestionWNumber.FantText))
                    {
                        fant = simpleQuestionWNumber.FantText;
                        fantAudioClip = simpleQuestionWNumber.FantVoiceover?.audioClip;
                    }

                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                    imagePanel.SetActiveFade(false, 0.25f).Forget();
                    videoPanel.SetActiveFade(false, 0.25f).Forget();
                    await sliderPanel.SetActiveFade(false, 0.25f);
                }
                else
                {
                    videoQuestionWNumber = GameManager.Instance.chosenQuiestionSet.Video_questions_w_number_5[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round5AnswerTimeSeconds;
                    questionText.text = videoQuestionWNumber.Question_name;
                    correctSliderAnswerValue = videoQuestionWNumber.Correct_answer;

                    if (!string.IsNullOrEmpty(videoQuestionWNumber.FantText))
                    {
                        fant = videoQuestionWNumber.FantText;
                        fantAudioClip = videoQuestionWNumber.FantVoiceover?.audioClip;
                    }

                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                    imagePanel.SetActiveFade(false, 0.25f).Forget();
                    videoPanel.SetActiveFade(true, 0.25f).Forget();

                    videoPlayer.Stop();
                    videoPlayer.time = 0f;
                    videoPlayer.targetTexture.ClearOutRenderTexture();

                    await sliderPanel.SetActiveFade(false, 0.25f);

                    Debug.Log("Trying to play video " + videoQuestionWNumber.Question.pathOnDisk);
                    videoPlayer.url = videoQuestionWNumber.Question.pathOnDisk;
                    videoPlayer.Prepare();
                    while (videoPlayer.isPrepared == false) await UniTask.Yield();
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();

                    if (videoQuestionWNumber.Pause_at_seconds == null)
                    {
                        await UniTask.Delay((int)(1000 * (float)videoPlayer.length));
                    }
                    else if (videoQuestionWNumber.Pause_at_seconds != 0f)
                    {
                        shouldResumeVideo = true;
                        await UniTask.Delay((int)(1000 * (float)videoQuestionWNumber.Pause_at_seconds));
                        videoPlayer.Pause();
                    }
                    else
                    {
                        await UniTask.Delay((int)(1000 * (float)videoPlayer.length));
                    }
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }
                break;

            case GameManager.GameStep.Round6:
                int simpleQuestionCount6 = GameManager.Instance.chosenQuiestionSet.Simple_questions_6?.Length ?? 0;
                int videoQuestionCount6 = GameManager.Instance.chosenQuiestionSet.Video_questions_6?.Length ?? 0;

                if (questionId < simpleQuestionCount6 + videoQuestionCount6)
                {
                    if (questionId < simpleQuestionCount6)
                    {
                        videoThisTime = false;
                        newQuestionId = questionId;
                    }
                    else
                    {
                        videoThisTime = true;
                        newQuestionId = questionId - simpleQuestionCount6;
                    }
                }
                Debug.Log("videoThisTime " + videoThisTime);

                if (!videoThisTime)
                {
                    simpleQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_6[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round6AnswerTimeSeconds;
                    shouldPlayVoiceover = true;
                    voiceOverClip = simpleQuestion.Voiceover.audioClip;
                    questionText.text = simpleQuestion.Question;
                    correctButtonAnswerId = Random.Range(0, simpleQuestion.Wrong_answer.Length + 1);
                    correctAnswer = simpleQuestion.Correct_answer;
                    wrongAnswersSimple = simpleQuestion.Wrong_answer;

                    if (!string.IsNullOrEmpty(simpleQuestion.FantText))
                    {
                        fant = simpleQuestion.FantText;
                        fantAudioClip = simpleQuestion.FantVoiceover?.audioClip;
                    }

                    if (simpleQuestion.Image.texture != null)
                    {
                        Debug.Log("Question has image");
                        SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                        questionObject.SetActiveFade(true, 0.25f).Forget();
                        questionImage.sprite = simpleQuestion.Image.texture.ToSprite();
                        buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                        shouldShowButtonPanel = false;
                        imagePanel.SetActiveFade(true, 0.25f).Forget();
                        await videoPanel.SetActiveFade(false, 0.25f);
                    }
                    else
                    {
                        Debug.Log("Question has NO image");
                        SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                        questionObject.SetActiveFade(true, 0.25f).Forget();
                        buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                        shouldShowButtonPanel = true;
                        imagePanel.SetActiveFade(false, 0.25f).Forget();
                        await videoPanel.SetActiveFade(false, 0.25f);
                    }
                }
                else
                {
                    videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_6[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round6AnswerTimeSeconds;
                    questionText.text = videoQuestion.Question_name;
                    correctButtonAnswerId = Random.Range(0, videoQuestion.Wrong_answer.Length + 1);
                    correctAnswer = videoQuestion.Correct_answer;
                    wrongAnswersSimple = videoQuestion.Wrong_answer;

                    if (!string.IsNullOrEmpty(videoQuestion.FantText))
                    {
                        fant = videoQuestion.FantText;
                        fantAudioClip = videoQuestion.FantVoiceover?.audioClip;
                    }

                    SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                    questionObject.SetActiveFade(true, 0.25f).Forget();
                    buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                    imagePanel.SetActiveFade(false, 0.25f).Forget();

                    videoPlayer.Stop();
                    videoPlayer.time = 0f;
                    videoPlayer.targetTexture.ClearOutRenderTexture();

                    await videoPanel.SetActiveFade(true, 0.25f);

                    Debug.Log("Trying to play video " + videoQuestion.Question.pathOnDisk);
                    videoPlayer.url = videoQuestion.Question.pathOnDisk;
                    videoPlayer.Prepare();
                    while (videoPlayer.isPrepared == false) await UniTask.Yield();
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();

                    if (videoQuestion.Pause_at_seconds != 0f)
                    {
                        shouldResumeVideo = true;
                        await UniTask.Delay((int)(1000 * (float)videoQuestion.Pause_at_seconds));
                        videoPlayer.Pause();
                    }
                    else
                    {
                        await UniTask.Delay((int)(1000 * (float)videoPlayer.length));
                    }
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }

                shouldShowButtonPanel = false;
                break;

            case GameManager.GameStep.Round7:
                UpdateBossHealthVisuals(false, false);

                SimpleQuestion bossQuestion;
                if (questionId < GameManager.Instance.wronglyAnsweredQuestions.Count)
                {
                    roundNum = GameManager.Instance.wronglyAnsweredQuestions.ElementAt(questionId).roundNum;
                    inRoundQuestionId = GameManager.Instance.wronglyAnsweredQuestions.ElementAt(questionId).inRoundQuestionId;

                    if (roundNum == 1)
                    {
                        bossQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_1[inRoundQuestionId];
                    }
                    else if (roundNum == 2)
                    {
                        bossQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_2[inRoundQuestionId];
                    }
                    else if (roundNum == 6)
                    {
                        bossQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_6[inRoundQuestionId];
                    }
                    else
                    {
                        // fallback
                        Debug.LogWarning("if (roundNum > 0 && roundNum < 7) FAIL");
                        questionId = GameManager.Instance.wronglyAnsweredQuestions.Count;
                        bossQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_2[questionId - GameManager.Instance.wronglyAnsweredQuestions.Count];
                    }
                }
                else
                {
                    bossQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_2[questionId - GameManager.Instance.wronglyAnsweredQuestions.Count];
                }

                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Boss_time_in_seconds;
                shouldPlayVoiceover = true;
                voiceOverClip = bossQuestion.Voiceover.audioClip;
                questionText.text = bossQuestion.Question;
                correctButtonAnswerId = Random.Range(0, bossQuestion.Wrong_answer.Length + 1);
                correctAnswer = bossQuestion.Correct_answer;
                wrongAnswersSimple = bossQuestion.Wrong_answer;

                int remainingQuestionCount = Mathf.Clamp(GameManager.Instance.wronglyAnsweredQuestions.Count + GameManager.Instance.chosenQuiestionSet.Simple_questions_2.Length, 0, 20) - currentQuestionId;
                bossRoundsRemainingText.text = remainingQuestionCount.ToString();

                SetAnswerButtonTexts(wrongAnswersSimple, correctAnswer).Forget();
                questionObject.SetActiveFade(true, 0.25f).Forget();
                buttonsPanel.SetActiveFade(false, 0.25f).Forget();
                imagePanel.SetActiveFade(false, 0.25f).Forget();
                videoPanel.SetActiveFade(false, 0.25f).Forget();
                await bossPanel.SetActiveFade(true, 0.25f);

                UdpSender.FocusLightAsync(GameManager.Instance.CalculateTargetPlayerId(questionId) + 1).Forget();
                int delay = PlayerPrefs.GetInt("BossLight6DelayMs", 500);
                await UniTask.Delay(delay);
                UdpSender.SendUdpToSpotAsync("light=6").Forget();

                break;
        }

        Debug.Log("shouldPlayVoiceover = " + shouldPlayVoiceover);
        if (shouldPlayVoiceover)
        {
            Debug.Log("voiceOverClip" + voiceOverClip + " " + voiceOverClip.name + " " + voiceOverClip.length);
            if (voiceOverClip != null)
            {
                await SoundManager.Instance.PlayPhraseAndWait(voiceOverClip);
            }
            else
            {
                #if UNITY_STANDALONE_LINUX && !UNITY_EDITOR
                    if (videoPanel.activeSelf == false) 
                    {
                        string escapedText = questionText.text.Replace("\"", "\\\""); // Escape double quotes
                        // TODO возможно сделать фолбэк с автоматической генерацией речи при отсутствии файла озвучки
                        //RunCommandSilent.RunCommand($"export PYTHONIOENCODING=utf-8 && echo python3.8 -m google_speech -l ru \\\"{escapedText}\\\"");
                        await UniTask.Delay(4000);
                    }
                #endif
            }
        }

        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round7)
            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextQuestion}", $"{questionId},{correctButtonAnswerId},{roundNum},{inRoundQuestionId}");
        else
            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextQuestion}", $"{questionId},{correctButtonAnswerId}");

        if (shouldShowButtonPanel) buttonsPanel.SetActiveFade(true, 0.25f).Forget();
        
        RestartTimer();
    }

    async UniTaskVoid SetAnswerButtonTexts(WrongAnswerSimple[] wrongAnswersSimple, string correctAnswer)
    {
        // set answer button texts
        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
        {
            int wrongAnswersUsed = 0;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < wrongAnswersSimple.Length + 1)
                {
                    if (i != correctButtonAnswerId)
                    {
                        answerButtons[i].SetAnswerText(wrongAnswersSimple[wrongAnswersUsed].Text);
                        wrongAnswersUsed++;
                        if (GameManager.Instance.systemSettings.AnswersRevealedOneByOne) await UniTask.Delay(GameManager.Instance.systemSettings.AnswerRevealDelayMs);
                    }
                    else
                    {
                        answerButtons[i].SetAnswerText(correctAnswer);
                        if (GameManager.Instance.systemSettings.AnswersRevealedOneByOne) await UniTask.Delay(GameManager.Instance.systemSettings.AnswerRevealDelayMs);
                    }
                    answerButtons[i].gameObject.SetActive(true);
                }
                else
                {
                    answerButtons[i].gameObject.SetActive(false);
                }
            }
        }
    }

    public void AnswerPressedEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.AnswerPressed))
        {
            int targetClientId = int.Parse(eventName.Split(",")[1]);
            
            playersAnswers[targetClientId] = int.Parse(data);
            UdpSender.SpotLightColorAsync(targetClientId + 1, UdpSender.SpotLightColor.Off).Forget();

            if (playersAnswers[targetClientId] == correctButtonAnswerId)
            {
                if (targetClientId == 0) GameManager.Instance.correctAnswerTime1.Add(Time.time - answerStartedTime);
                else if (targetClientId == 1) GameManager.Instance.correctAnswerTime2.Add(Time.time - answerStartedTime);
                else if (targetClientId == 2) GameManager.Instance.correctAnswerTime3.Add(Time.time - answerStartedTime);
                else if (targetClientId == 3) GameManager.Instance.correctAnswerTime4.Add(Time.time - answerStartedTime);
                else if (targetClientId == 4) GameManager.Instance.correctAnswerTime5.Add(Time.time - answerStartedTime);
            }

            if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round2 ||
                GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round4)
            {
                if (playersAnswers[targetClientId] == correctButtonAnswerId)
                {
                    ShowCorrectAnswerAsync().Forget();
                }
            }
            else if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round7)
            {
                bossAnswerGiven = int.Parse(data);
                ShowCorrectAnswerAsync().Forget();
            }
        }
    }

    public void SliderPressedEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.SliderPressed))
        {
            int targetClientId = int.Parse(eventName.Split(",")[1]);
            playersAnswers[targetClientId] = int.Parse(data);
        }
    }

    async UniTask ShowCorrectAnswerAsync()
    {
        await UniTask.Delay(50);
        if (previousQuestionId == currentQuestionId)
        {
            Debug.LogWarning($"ShowCorrectAnswerAsync() previousQuestionId == currentQuestionId == {currentQuestionId}");
            return;
        }
        else
        {
            previousQuestionId = currentQuestionId;
        }

        Debug.Log("ShowCorrectAnswerAsync");
        timerActive = false;
        int closestPlayerIdToCorrectValue = -1; // round 5

        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
        {
            MyTcpServer.Instance.SendEvent($"{NetworkManager.ShowIfAnswerCorrectEvent}", correctButtonAnswerId.ToString());
        }
        else
        {
            int closestValueToCorrect;

            closestPlayerIdToCorrectValue = playersAnswers
                .Select((value, index) => new { Value = value, Index = index }) // Pair value with index
                .OrderBy(pair => System.Math.Abs(pair.Value - correctSliderAnswerValue)) // Sort by difference from target
                .First().Index;

            if (closestPlayerIdToCorrectValue == correctSliderAnswerValue)
            {
                closestPlayerIdToCorrectValue = -1;
                closestValueToCorrect = -1;
            }
            else
            {
                closestValueToCorrect = playersAnswers[closestPlayerIdToCorrectValue];
            }

            MyTcpServer.Instance.SendEvent($"{NetworkManager.ShowIfAnswerCorrectEvent}", $"{correctButtonAnswerId},{closestValueToCorrect}");
        }

        List<int> wrongAnsweredPlayerIds = new();
        List<int> correctAnsweredPlayerIds = new();

        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round7)
        {

            bool someoneWasWrong = false;
            if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round5)
            {
                if (closestPlayerIdToCorrectValue == -1)
                {
                    someoneWasWrong = false;

                    for (int i = 0; i < GameManager.Instance.maxPlayerCount; i++)
                    {
                        if (GameManager.Instance.playerCount.Clients[i] == true)
                        {
                            if ((playersAnswers[i] == correctButtonAnswerId || playersAnswers[i] == correctSliderAnswerValue)
                                && playersAnswers[i] != -1)
                            {
                                correctAnsweredPlayerIds.Add(i);
                                GameManager.Instance.correctAnswerCount[i]++;
                            }
                            else
                            {
                                wrongAnsweredPlayerIds.Add(i);
                                GameManager.Instance.wrongAnswerCount[i]++;
                                someoneWasWrong = true;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < GameManager.Instance.maxPlayerCount; i++)
                    {
                        if (GameManager.Instance.playerCount.Clients[i] != true) continue;

                        if (playersAnswers[i] == playersAnswers[closestPlayerIdToCorrectValue] && playersAnswers[i] != -1)
                            correctAnsweredPlayerIds.Add(i);
                        else
                            wrongAnsweredPlayerIds.Add(1);
                    }
                }
            }
            else
            {
                for (int i = 0; i < GameManager.Instance.maxPlayerCount; i++)
                {
                    if (playersAnswers[i] == -1) continue;

                    if (playersAnswers[i] == correctButtonAnswerId || playersAnswers[i] == correctSliderAnswerValue)
                    {
                        correctAnsweredPlayerIds.Add(i);
                        GameManager.Instance.correctAnswerCount[i]++;
                    }
                    else
                    {
                        wrongAnsweredPlayerIds.Add(i);
                        GameManager.Instance.wrongAnswerCount[i]++;
                        someoneWasWrong = true;
                    }
                }
            }

            // save questions for boss round
            if (someoneWasWrong && simpleQuestion != null && wrongAnsweredPlayerIds.Count == GameManager.Instance.targetPlayerCount)
            {
                if (simpleQuestion.Image.texture == null)
                {
                    int roundNum = 0;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round1) roundNum = 1;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round2) roundNum = 2;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round3) roundNum = 3;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round4) roundNum = 4;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round5) roundNum = 5;
                    if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round6) roundNum = 6;

                    if (roundNum != 0)
                    {
                        GameManager.Instance.wronglyAnsweredQuestions.Add(new GameManager.WronglyAnsweredQuestion(roundNum, currentQuestionId));
                    }
                }
            }

            if (correctAnsweredPlayerIds.Count == 1)
            {
                // Only one correct player
                SoundManager.Instance.PlayEffect(SoundManager.Instance.applauseSound);
                await UdpSender.FocusLightAsync(correctAnsweredPlayerIds[0] + 1);
            }
            else if (wrongAnsweredPlayerIds.Count == 1)
            {
                // Only one wrong player
                SoundManager.Instance.PlayEffect(SoundManager.Instance.wrongAnswerSound);
                await UdpSender.FocusLightAsync(wrongAnsweredPlayerIds[0] + 1);
            }
            // Else: do nothing

            Debug.Log("correctAnsweredPlayerIds.Count is " + correctAnsweredPlayerIds.Count);
            Debug.Log("wrongAnsweredPlayerIds.Count is " + wrongAnsweredPlayerIds.Count);
        }

        switch (GameManager.Instance.CurrentGameStep)
        {
            case GameManager.GameStep.Round1:
                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >= GameManager.Instance.chosenQuiestionSet.Simple_questions_1.Length) roundComplete = true;
                break;

            case GameManager.GameStep.Round2:
                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >= GameManager.Instance.chosenQuiestionSet.Simple_questions_2.Length) roundComplete = true;
                break;

            case GameManager.GameStep.Round3:
                if (shouldResumeVideo)
                {
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();
                    await UniTask.Delay((int)(videoPlayer.length * 1000 - videoPlayer.time * 1000));
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }

                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                if (!shouldResumeVideo) await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >= GameManager.Instance.chosenQuiestionSet.Video_questions_3.Length) roundComplete = true;
                break;

            case GameManager.GameStep.Round4:
                if (shouldResumeVideo)
                {
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();
                    await UniTask.Delay((int)(videoPlayer.length * 1000 - videoPlayer.time * 1000));
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }

                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                if (!shouldResumeVideo) await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >= GameManager.Instance.chosenQuiestionSet.Video_questions_4.Length) roundComplete = true;
                break;

            case GameManager.GameStep.Round5:
                if (shouldResumeVideo)
                {
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();
                    await UniTask.Delay((int)(videoPlayer.length * 1000 - videoPlayer.time * 1000));
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }

                videoPanel.SetActiveFade(false, 0.25f).Forget();
                sliderPanel.SetActiveFade(false, 0.25f).Forget();
                await sliderCorrectAnswerText.gameObject.SetActiveFade(true, 0.25f);
                sliderCorrectAnswerText.text = correctSliderAnswerValue.ToString();
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                if (!shouldResumeVideo) await UniTask.Delay(correctAnswerDisplayTime);

                sliderCorrectAnswerText.gameObject.SetActive(false);

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >=
                    GameManager.Instance.chosenQuiestionSet.Simple_questions_w_number_5.Length + GameManager.Instance.chosenQuiestionSet.Video_questions_w_number_5.Length)
                    roundComplete = true;
                break;

            case GameManager.GameStep.Round6:
                if (shouldResumeVideo)
                {
                    MusicManager.Instance.DimMusicVolume();
                    videoPlayer.Play();
                    await UniTask.Delay((int)(videoPlayer.length * 1000 - videoPlayer.time * 1000));
                    MusicManager.Instance.RestoreStartingMusicVolume();
                }

                videoPanel.SetActiveFade(false, 0.25f).Forget();
                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                await UdpSender.SpotLightColorAsync(correctAnsweredPlayerIds, UdpSender.SpotLightColor.Green);
                await UdpSender.SpotLightColorAsync(wrongAnsweredPlayerIds, UdpSender.SpotLightColor.Red);

                if (!shouldResumeVideo) await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >=
                    GameManager.Instance.chosenQuiestionSet.Simple_questions_6.Length + GameManager.Instance.chosenQuiestionSet.Video_questions_6.Length)
                    roundComplete = true;
                break;

            case GameManager.GameStep.Round7:
                bossPanel.SetActiveFade(false, 0.25f).Forget();
                await buttonsPanel.SetActiveFade(true, 0.25f);

                bool tookDamage = false;
                int currentPlayerId = GameManager.Instance.CalculateTargetPlayerId(currentQuestionId);

                string streakText = LocalizationManager.Instance.Data.Combo;
                if (bossAnswerGiven == -1)
                {
                    SoundManager.Instance.PlayWrongAnswer();
                    bossCorrectStreak = 0;
                    bossStreakText.text = streakText + " " + bossCorrectStreak.ToString();
                    bossHealth++;
                    if (bossHealth > 10) bossHealth = 10;
                    await UdpSender.SpotLightColorAsync(currentPlayerId + 1, UdpSender.SpotLightColor.Red);
                }
                else if (bossAnswerGiven != correctButtonAnswerId)
                {
                    SoundManager.Instance.PlayWrongAnswer();
                    answerButtons[bossAnswerGiven].Button.image.color = Color.red;
                    bossCorrectStreak = 0;
                    bossStreakText.text = streakText + " " + bossCorrectStreak.ToString();
                    bossHealth++;
                    if (bossHealth > 10) bossHealth = 10;
                    await UdpSender.SpotLightColorAsync(currentPlayerId + 1, UdpSender.SpotLightColor.Red);
                }
                else
                {
                    bossCorrectStreak++;
                    bossStreakText.text = streakText + " " + bossCorrectStreak.ToString();
                    bossHealth -= bossCorrectStreak;
                    if (bossHealth < 0) bossHealth = 0;
                    tookDamage = true;
                    await UdpSender.SpotLightColorAsync(currentPlayerId + 1, UdpSender.SpotLightColor.Green);
                }

                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;

                await UniTask.Delay(correctAnswerDisplayTime);

                answerButtons[correctButtonAnswerId].Button.image.color = Color.white;
                if (bossAnswerGiven != -1) answerButtons[bossAnswerGiven].Button.image.color = Color.white;
                await UdpSender.SpotLightColorAsync(currentPlayerId + 1, UdpSender.SpotLightColor.Off);

                await bossPanel.SetActiveFade(true, 0.25f);

                await UniTask.Delay(2000);

                UpdateBossHealthVisuals(tookDamage, true);
                if (bossAnswerGiven != correctButtonAnswerId)
                {
                    await SoundManager.Instance.PlayPhraseAndWait(SoundManager.Instance.bossHealingSound);
                }

                if (bossAnswerGiven == correctButtonAnswerId)
                {
                    bossBombAttackExplosion.SetActive(false);
                    bossBombAttackAnimation.gameObject.SetActive(true);
                    bossBombAttackAnimation.Play();
                    await SoundManager.Instance.PlayPhraseAndWait(SoundManager.Instance.bossGotDamageSound);
                    bossBombAttackAnimation.gameObject.SetActive(false);
                }

                await UniTask.Delay(2000);

                currentQuestionId++;

                MyTcpServer.Instance.SendEvent($"{NetworkManager.StopDisplayingCorrectAnswerEventName}", "0");

                if (currentQuestionId >= GameManager.Instance.chosenQuiestionSet.MaxBossQuestions) roundComplete = true;
                if (currentQuestionId >= GameManager.Instance.wronglyAnsweredQuestions.Count + GameManager.Instance.chosenQuiestionSet.Simple_questions_2.Length) roundComplete = true;
                if (bossHealth <= 0) roundComplete = true;
                
                if (roundComplete) await UdpSender.SpotLightColorAllAsync(UdpSender.SpotLightColor.Off);
                break;
        }

        timerImage.gameObject.SetActiveFade(false, 0.25f).Forget();
        questionObject.SetActiveFade(false, 0.25f).Forget();
        buttonsPanel.SetActiveFade(false, 0.25f).Forget();
        await videoPanel.SetActiveFade(false, 0.25f);

        if (!string.IsNullOrEmpty(fant))
        {
            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayFantEventName}", "0");

            UdpSender.SendUdpToLightsAsync("light=7").Forget();
            fantText.text = fant;
            await fantPanel.SetActiveFade(true, 0.5f);

            Debug.Log(fantAudioClip);
            if (fantAudioClip != null)
            {
                await SoundManager.Instance.PlayPhraseAndWait(fantAudioClip, 2000);
            }
            else
            {
                await UniTask.Delay(8000);
            }

            fantPanel.SetActiveFade(false, 0.5f).Forget();

            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayFantEventName}", "disable");
        }

        fant = "";
        fantAudioClip = null;

        if (roundComplete == false)
        {
            DisplayNextQuestion(currentQuestionId).Forget();
        }
    }

    void Update()
    {
        if (timerActive)
        {
            timerImage.fillAmount = (timeToAnswer - (Time.time - answerStartedTime)) / timeToAnswer;

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                timerActive = false;
                ShowCorrectAnswerAsync().Forget();
                Debug.Log("Timer runs out");
            }
        }

        if (CheckIfEveryoneAnswered() == true && answerStartedTime > -1f)
        {
            timerActive = false;
            answerStartedTime = -2f;
            ShowCorrectAnswerAsync().Forget();
        }
    }

    void RestartTimer()
    {
        answerStartedTime = Time.time;
        timerImage.fillAmount = 1;
        timerImage.gameObject.SetActiveFade(true, 0.25f).Forget();
        timerActive = true;
    }

    bool CheckIfEveryoneAnswered()
    {
        bool ready = true;
        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            if (playersAnswers[clientId] == -1) ready = false;
        }

        return ready;
    }

    void UpdateBossHealthVisuals(bool tookDamage, bool playEffect)
    {
        for (int i = 0; i < 10; i++)
        {
            if (i < bossHealth)
                bossHearts[i].SetGood();
            else
                bossHearts[i].SetBroken();
        }

        bossDeadImage.gameObject.SetActive(false);
        bossBodyImage.gameObject.SetActive(false);
        bossALImage.gameObject.SetActive(false);
        bossARImage.gameObject.SetActive(false);
        bossHRImage.gameObject.SetActive(false);
        bossHLImage.gameObject.SetActive(false);
        bossLLImage.gameObject.SetActive(false);
        bossLRImage.gameObject.SetActive(false);
        
        if (bossHealth <= 0)
        {
            bossDeadImage.gameObject.SetActive(true);
        }
        else
        {
            if (bossHealth >= 1)
            {
                bossBodyImage.gameObject.SetActive(true);
                bossLRImage.gameObject.SetActive(true);
                if (playEffect) bossBodyImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
                if (playEffect) bossLRImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
            if (bossHealth >= 2)
            {
                bossLLImage.gameObject.SetActive(true);
                if (playEffect) bossLLImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
            if (bossHealth >= 4)
            {
                bossHLImage.gameObject.SetActive(true);
                if (playEffect) bossHLImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
            if (bossHealth >= 6)
            {
                bossHRImage.gameObject.SetActive(true);
                if (playEffect) bossHRImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
            if (bossHealth >= 8)
            {
                bossALImage.gameObject.SetActive(true);
                if (playEffect) bossALImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
            if (bossHealth >= 10)
            {
                bossARImage.gameObject.SetActive(true);
                if (playEffect) bossARImage.DOColor(tookDamage ? Color.red : Color.green, 0.6f).SetDelay(tookDamage ? 1.1f : 0.1f).SetLoops(2, LoopType.Yoyo);
            }
        }
    }
}