using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleQuestionsClient : MonoBehaviour
{
    static SimpleQuestionsClient _instance;
    public static SimpleQuestionsClient Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SimpleQuestionsClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject clientPanel;
    [SerializeField] Button readRulesButton;

    [SerializeField] GameObject questionObject;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] Image timerImage;
    [SerializeField] Sprite normalButtonSprite;
    [SerializeField] Sprite pressedButtonSprite;

    [SerializeField] GameObject buttonsPanel;
    [SerializeField] GameObject sliderPanel;
    [SerializeField] GameObject betPanel;
    [SerializeField] Button[] betButtons;
    [SerializeField] SliderForJoystick slider;
    [SerializeField] Button sliderConfirmButton;
    [SerializeField] TextMeshProUGUI sliderCorrectAnswerText;

    [SerializeField] SerialToUi serialToUi;

    [SerializeField] Image answerHighlightImage;
    [SerializeField] CanvasGroup answerHighlightCG;
    [SerializeField] GameObject correctAnswerParticleParent;
    [SerializeField] ParticleSystem[] correctAnswerParticleSystems;
    [SerializeField] GameObject wrongAnswerParticleParent;
    [SerializeField] ParticleSystem[] wrongAnswerParticleSystems;
    [SerializeField] GameObject slowAnswerParticleParent;
    [SerializeField] ParticleSystem[] slowAnswerParticleSystems;

    [Header("Scores")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI heartsText;
    [SerializeField] TextMeshProUGUI starsText;
    [SerializeField] Image starsBar;
    [SerializeField] Image heartsBar;
    [SerializeField] Sprite[] barStages03;

    float timeToAnswer;
    float answerStartedTime;
    bool timerActive;
    int playerAnsweredId;
    int playerAnsweredValue;
    int correctButtonAnswerId;
    int correctSliderAnswerValue = -1;
    int scoreMultiplier = 1;

    public Action OnCorrectAnswer;
    public Action OnWrongAnswer;
    public Action OnNeutralAnswer;

    SimpleQuestion simpleQuestion;


    void Awake()
    {
        clientPanel.SetActive(true);
        readRulesButton.onClick.AddListener(() => ReadRules());
        readRulesButton.gameObject.SetActive(true);

        Debug.Log(answerButtons[0]);
        answerButtons[0].Button.onClick.AddListener(() => AnswerPressed(0));
        answerButtons[1].Button.onClick.AddListener(() => AnswerPressed(1));
        answerButtons[2].Button.onClick.AddListener(() => AnswerPressed(2));
        answerButtons[3].Button.onClick.AddListener(() => AnswerPressed(3));

        sliderConfirmButton.onClick.AddListener(() => SliderPressed(slider.slider.value));

        betButtons[0].onClick.AddListener(() => MultiplierChosen(1).Forget());
        betButtons[1].onClick.AddListener(() => MultiplierChosen(3).Forget());
        betButtons[2].onClick.AddListener(() => MultiplierChosen(5).Forget());

        MyTcpClient.Instance.OnEvent += DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent += ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent += DisplayFantEvent;
        MyTcpClient.Instance.OnEvent += StopDisplayingCorrectAnswerEvent;

        timerImage.gameObject.SetActive(false);
        buttonsPanel.SetActive(false);
        questionObject.SetActive(false);

        OnCorrectAnswer += SaveCorrectAnswer;
        OnWrongAnswer += SaveWrongAnswer;
        OnNeutralAnswer += SaveNeutralAnswer;
    }

    void Start()
    {
        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round7)
            LedSendManager.SendBoss();
        else
            LedSendManager.SendRoundStart();

        scoreText.text = GameManager.Instance.Score.ToString();
        starsText.text = GameManager.Instance.Stars.ToString();
        heartsText.text = GameManager.Instance.Hearts.ToString();
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent -= ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent -= DisplayFantEvent;
        MyTcpClient.Instance.OnEvent -= StopDisplayingCorrectAnswerEvent;

        OnCorrectAnswer -= SaveCorrectAnswer;
        OnWrongAnswer -= SaveWrongAnswer;
        OnNeutralAnswer -= SaveNeutralAnswer;
    }

    void ReadRules()
    {
        MyTcpClient.Instance.SendEvent($"{NetworkManager.RulesRead}", GameManager.Instance.ClientId.ToString());
        readRulesButton.gameObject.SetActive(false);
        LedSendManager.SendAnswerCorrect();
    }

    public void DisplayNextQuestionEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayNextQuestion)
        {
            var dataArray = data.Split(",");
            correctButtonAnswerId = int.Parse(dataArray[1]);
            if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round7)
            {
                int roundNum = int.Parse(dataArray[2]);
                int inRoundQuestionId = int.Parse(dataArray[3]);
                DisplayNextQuestion(int.Parse(dataArray[0]), roundNum, inRoundQuestionId);
            }
            else
            {
                DisplayNextQuestion(int.Parse(dataArray[0]));
            }
        }
    }

    public void DisplayFantEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayFantEventName)
        {
            if (data == "disable")
            {
                if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
                    LedSendManager.SendWaitingForAnswer();
                else
                    LedSendManager.SendWaitingForGreenAnswer();
                questionObject.SetActiveFade(false, 0.25f).Forget();
            }
            else
            {
                LedSendManager.SendFant();
                questionText.text = LocalizationManager.Instance.Data.LookAtTheMainScreen;
                questionObject.SetActiveFade(true, 0.25f).Forget();
            }
        }
    }

    async void DisplayNextQuestion(int questionId, int roundNum = -1, int inRoundQuestionId = -1)
    {
        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
            LedSendManager.SendWaitingForAnswer();
        else
            LedSendManager.SendWaitingForGreenAnswer();

        questionText.text = "";
        answerButtons[0].gameObject.SetActive(false);
        answerButtons[1].gameObject.SetActive(false);
        answerButtons[2].gameObject.SetActive(false);
        answerButtons[3].gameObject.SetActive(false);

        playerAnsweredId = -1;
        playerAnsweredValue = -1;
        simpleQuestion = null;
        VideoQuestion videoQuestion = null;
        SimpleQuestionWNumber simpleQuestionWNumber = null;
        VideoQuestionWNumber videoQuestionWNumber = null;
        WrongAnswerSimple[] wrongAnswersSimple = null;
        string correctAnswer = null;
        bool videoThisTime = false;
        int newQuestionId = 0;

        switch (GameManager.Instance.CurrentGameStep)
        {
            case GameManager.GameStep.Round1:
                await buttonsPanel.SetActiveFade(true, 0.25f);
                await sliderPanel.SetActiveFade(false, 0.25f);

                simpleQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_1[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round1AnswerTimeSeconds;
                questionText.text = simpleQuestion.Question;
                correctAnswer = simpleQuestion.Correct_answer;
                wrongAnswersSimple = simpleQuestion.Wrong_answer;
                break;

            case GameManager.GameStep.Round2:
                await buttonsPanel.SetActiveFade(true, 0.25f);
                await sliderPanel.SetActiveFade(false, 0.25f);

                simpleQuestion = GameManager.Instance.chosenQuiestionSet.Simple_questions_2[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round2AnswerTimeSeconds;
                questionText.text = simpleQuestion.Question;
                correctAnswer = simpleQuestion.Correct_answer;
                wrongAnswersSimple = simpleQuestion.Wrong_answer;
                break;

            case GameManager.GameStep.Round3:
                await buttonsPanel.SetActiveFade(true, 0.25f);
                await sliderPanel.SetActiveFade(false, 0.25f);

                videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_3[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round3AnswerTimeSeconds;
                questionText.text = videoQuestion.Question_name;
                correctAnswer = videoQuestion.Correct_answer;
                wrongAnswersSimple = videoQuestion.Wrong_answer;
                break;

            case GameManager.GameStep.Round4:
                await buttonsPanel.SetActiveFade(true, 0.25f);
                await sliderPanel.SetActiveFade(false, 0.25f);

                videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_4[questionId];
                timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round4AnswerTimeSeconds;
                questionText.text = videoQuestion.Question_name;
                correctAnswer = videoQuestion.Correct_answer;
                wrongAnswersSimple = videoQuestion.Wrong_answer;
                break;

            case GameManager.GameStep.Round5:
                await buttonsPanel.SetActiveFade(false, 0.25f);
                await sliderPanel.SetActiveFade(true, 0.25f);

                int simpleQuestionCount5 = GameManager.Instance.chosenQuiestionSet.Simple_questions_w_number_5?.Length ?? 0;
                int videoQuestionCount5 = GameManager.Instance.chosenQuiestionSet.Video_questions_w_number_5?.Length ?? 0;
                
                if (questionId < simpleQuestionCount5 + videoQuestionCount5)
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
                    questionText.text = simpleQuestionWNumber.Question;
                    correctSliderAnswerValue = simpleQuestionWNumber.Correct_answer;
                    slider.SetupSlider(simpleQuestionWNumber.MinValue, simpleQuestionWNumber.MaxValue, simpleQuestionWNumber.Step);
                }
                else
                {
                    videoQuestionWNumber = GameManager.Instance.chosenQuiestionSet.Video_questions_w_number_5[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round5AnswerTimeSeconds;
                    questionText.text = videoQuestionWNumber.Question_name;
                    correctSliderAnswerValue = videoQuestionWNumber.Correct_answer;
                    slider.SetupSlider(videoQuestionWNumber.MinValue, videoQuestionWNumber.MaxValue, videoQuestionWNumber.Step);
                }
                break;

            case GameManager.GameStep.Round6:
                await buttonsPanel.SetActiveFade(true, 0.25f);
                await sliderPanel.SetActiveFade(false, 0.25f);

                await OpenBetPanel();
            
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
                    questionText.text = simpleQuestion.Question;
                    correctAnswer = simpleQuestion.Correct_answer;
                    wrongAnswersSimple = simpleQuestion.Wrong_answer;
                }
                else
                {
                    videoQuestion = GameManager.Instance.chosenQuiestionSet.Video_questions_6[newQuestionId];
                    timeToAnswer = GameManager.Instance.chosenQuiestionSet.Round6AnswerTimeSeconds;
                    questionText.text = videoQuestion.Question_name;
                    correctAnswer = videoQuestion.Correct_answer;
                    wrongAnswersSimple = videoQuestion.Wrong_answer;
                }
                break;

            case GameManager.GameStep.Round7:
                SimpleQuestion bossQuestion;
                if (questionId < GameManager.Instance.wronglyAnsweredQuestions.Count)
                {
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
                correctAnswer = bossQuestion.Correct_answer;
                wrongAnswersSimple = bossQuestion.Wrong_answer;
                
                int targetPlayerId = GameManager.Instance.CalculateTargetPlayerId(questionId);
                if (GameManager.Instance.ClientId == targetPlayerId)
                {
                    await buttonsPanel.SetActiveFade(true, 0.25f);
                    questionText.text = bossQuestion.Question;
                }
                else
                {
                    await buttonsPanel.SetActiveFade(false, 0.25f);
                    
                    questionText.text = $"{LocalizationManager.Instance.Data.PlayerIsAnswering}: {targetPlayerId+1} ({GameManager.Instance.playerNames[targetPlayerId]})";
                }
                break;
        }

        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
        {
            int wrongAnswersUsed = 0;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < wrongAnswersSimple.Length + 1)
                {
                    if (i != correctButtonAnswerId)
                    {
                        Debug.Log(wrongAnswersUsed + " " + correctButtonAnswerId + " " + wrongAnswersSimple.Length);
                        answerButtons[i].SetAnswerText(wrongAnswersSimple[wrongAnswersUsed].Text);
                        wrongAnswersUsed++;
                        //if (GameManager.Instance.systemSettings.AnswersRevealedOneByOne) await UniTask.Delay(GameManager.Instance.systemSettings.AnswerRevealDelayMs);
                    }
                    else
                    {
                        answerButtons[i].SetAnswerText(correctAnswer);
                        //if (GameManager.Instance.systemSettings.AnswersRevealedOneByOne) await UniTask.Delay(GameManager.Instance.systemSettings.AnswerRevealDelayMs);
                    }
                    answerButtons[i].gameObject.SetActive(true);
                }
                else
                {
                    answerButtons[i].gameObject.SetActive(false);
                }
            }
        }

        questionObject.gameObject.SetActiveFade(true, 0.25f).Forget();
        ToggleButtonsInteractable(true);
        ToggleSliderInteractable(true);
        RestartTimer();
    }

    void AnswerPressed(int id)
    {
        if (buttonsPanel.activeSelf == false) return;
        LedSendManager.SendAnswerGiven();

        Debug.Log("AnswerPressed " + id);
        ToggleButtonsInteractable(false, id);
        playerAnsweredId = id;

        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round2 || GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round4)
        {
            if (id != correctButtonAnswerId)
            {
                answerButtons[id].Button.image.color = Color.red;
                LedSendManager.SendAnswerWrong();
            }
        }
       
        if (id != -1) MyTcpClient.Instance.SendEvent($"{NetworkManager.AnswerPressed}," + GameManager.Instance.ClientId.ToString(), id.ToString());
    }

    void SliderPressed(float value)
    {
        if (sliderPanel.activeSelf == false) return;
        LedSendManager.SendAnswerGiven();

        Debug.Log("SliderPressed " + value);
        ToggleSliderInteractable(false);
        playerAnsweredValue = (int)value;
        if (value != -1f) MyTcpClient.Instance.SendEvent($"{NetworkManager.SliderPressed}," + GameManager.Instance.ClientId.ToString(), value.ToString());
    }

    void ShowIfAnswerCorrectEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ShowIfAnswerCorrectEvent)
        {
            ShowIfAnswerCorrectAsync(data).Forget();
        }
    }

    async UniTask ShowIfAnswerCorrectAsync(string eventData)
    {
        betPanel.SetActive(false);
        timerActive = false;
        ToggleButtonsInteractable(false);
        ToggleSliderInteractable(false);
        Debug.Log("ShowIfAnswerCorrectAsync() answer: " + playerAnsweredId + ", correct: " + correctButtonAnswerId);

        int savedPlayerAnsweredId = playerAnsweredId;
        if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
        {
            if (savedPlayerAnsweredId == correctButtonAnswerId)
            {
                OnCorrectAnswer?.Invoke();

                correctAnswerParticleParent.SetActive(true);
                foreach (ParticleSystem particleSystem in correctAnswerParticleSystems)
                {
                    particleSystem.Clear();
                    particleSystem.Play();
                }

                switch (GameManager.Instance.CurrentGameStep)
                {
                    case GameManager.GameStep.Round1:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round1Score;
                        break;
                    case GameManager.GameStep.Round2:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round2Score;
                        break;
                    case GameManager.GameStep.Round3:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round3Score;
                        break;
                    case GameManager.GameStep.Round4:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round4Score;
                        break;
                    case GameManager.GameStep.Round6:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round6Score * scoreMultiplier;
                        break;
                    case GameManager.GameStep.Round7:
                        GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round6Score; // TODO change to boss score
                        break;
                }

                ScoreFetcher.SendScoreAsync(GameManager.Instance.ClientId + 1, GameManager.Instance.Score).Forget();

                LedSendManager.SendAnswerCorrect(); // green led
                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
            }
            else if (savedPlayerAnsweredId == -1)
            {
                OnNeutralAnswer?.Invoke();

                if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round7)
                {
                    slowAnswerParticleParent.SetActive(true);
                    foreach (ParticleSystem particleSystem in slowAnswerParticleSystems)
                    {
                        particleSystem.Clear();
                        particleSystem.Play();
                    }
                }

                if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round2 && GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round4)
                    LedSendManager.SendAnswerGiven();
                else
                    LedSendManager.SendAnswerAlreadyGivenByOther();

                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
            }
            else
            {
                OnWrongAnswer?.Invoke();

                wrongAnswerParticleParent.SetActive(true);
                foreach (ParticleSystem particleSystem in wrongAnswerParticleSystems)
                {
                    particleSystem.Clear();
                    particleSystem.Play();
                }

                LedSendManager.SendAnswerWrong(); // red led
                answerButtons[correctButtonAnswerId].Button.image.color = Color.green;
                answerButtons[savedPlayerAnsweredId].Button.image.color = Color.red;

                // for now only round 6 reduces points
                if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Round6)
                    GameManager.Instance.Score -= GameManager.Instance.chosenQuiestionSet.Round6Score * scoreMultiplier;
                ScoreFetcher.SendScoreAsync(GameManager.Instance.ClientId, GameManager.Instance.Score).Forget();
            }
        }
        else
        {
            int closestValueToTarget = int.Parse(eventData.Split(",")[1]);
            if (playerAnsweredValue != -1 && (playerAnsweredValue == correctSliderAnswerValue || playerAnsweredValue == closestValueToTarget))
            {
                OnCorrectAnswer?.Invoke();

                correctAnswerParticleParent.SetActive(true);
                foreach (ParticleSystem particleSystem in correctAnswerParticleSystems)
                {
                    particleSystem.Clear();
                    particleSystem.Play();
                }

                GameManager.Instance.Score += GameManager.Instance.chosenQuiestionSet.Round5Score;

                ScoreFetcher.SendScoreAsync(GameManager.Instance.ClientId, GameManager.Instance.Score).Forget();

                LedSendManager.SendAnswerCorrect();
                sliderCorrectAnswerText.color = Color.green;
                sliderCorrectAnswerText.gameObject.SetActive(true);
                sliderCorrectAnswerText.text = correctSliderAnswerValue.ToString();
                if (playerAnsweredValue == closestValueToTarget)
                {
                    sliderCorrectAnswerText.text = "~" + sliderCorrectAnswerText.text;
                }
            }
            else
            {
                OnWrongAnswer?.Invoke();

                wrongAnswerParticleParent.SetActive(true);
                foreach (ParticleSystem particleSystem in wrongAnswerParticleSystems)
                {
                    particleSystem.Clear();
                    particleSystem.Play();
                }

                LedSendManager.SendAnswerWrong();
                sliderCorrectAnswerText.color = Color.red;
                sliderCorrectAnswerText.gameObject.SetActive(true);
                sliderCorrectAnswerText.text = correctSliderAnswerValue.ToString();
            }
        }
        
        if (GameManager.Instance.Score < 0) GameManager.Instance.Score = 0;
        if (GameManager.Instance.Stars < 0) GameManager.Instance.Stars = 0;
        if (GameManager.Instance.Hearts < 0) GameManager.Instance.Hearts = 0;

        ScoreFetcher.SendScoreAsync(GameManager.Instance.ClientId, GameManager.Instance.Score).Forget();

        scoreText.text = GameManager.Instance.Score.ToString();
        starsText.text = GameManager.Instance.Stars.ToString();
        heartsText.text = GameManager.Instance.Hearts.ToString();

        bool lastOneTrue = false;
        bool lastTwoTrue = false;
        bool lastThreeTrue = false;


        if (GameManager.Instance.AnswerHistory.Count >= 1)
            lastOneTrue = GameManager.Instance.AnswerHistory.Count >= 1 && GameManager.Instance.AnswerHistory.TakeLast(1).All(b => b);
        
        if (GameManager.Instance.AnswerHistory.Count >= 2)
            lastTwoTrue = GameManager.Instance.AnswerHistory.Count >= 2 && GameManager.Instance.AnswerHistory.TakeLast(2).All(b => b);
            
        if (GameManager.Instance.AnswerHistory.Count >= 3)
            lastThreeTrue = GameManager.Instance.AnswerHistory.Count >= 3 && GameManager.Instance.AnswerHistory.TakeLast(3).All(b => b);
            
        if (lastThreeTrue)
        {
            GameManager.Instance.Stars++;
            starsBar.sprite = barStages03[3];
        }
        else if (lastTwoTrue)
        {
            starsBar.sprite = barStages03[2];
        }
        else if (lastOneTrue)
        {
            starsBar.sprite = barStages03[1];
        }
        else
        {
            starsBar.sprite = barStages03[0];
        }

        
        if (GameManager.Instance.AnswerHistory.Count == 0)
        {
            heartsBar.sprite = barStages03[0];
        }
        else
        {
            // Check the last three answers
            int count = GameManager.Instance.AnswerHistory.Count;
            bool lastAnswer = count >= 1 ? GameManager.Instance.AnswerHistory[count - 1] : false;
            bool secondLastAnswer = count >= 2 ? GameManager.Instance.AnswerHistory[count - 2] : false;
            bool thirdLastAnswer = count >= 3 ? GameManager.Instance.AnswerHistory[count - 3] : false;

            // Determine the fill amount based on the pattern
            if (count >= 3 && !thirdLastAnswer && !secondLastAnswer && lastAnswer)
            {
                heartsBar.sprite = barStages03[3];
                GameManager.Instance.Hearts++;
            }
            else if (count >= 2 && !secondLastAnswer && lastAnswer)
            {
                heartsBar.sprite = barStages03[2];
            }
            else if (count >= 1 && lastAnswer)
            {
                heartsBar.sprite = barStages03[1];
            }
            else
            {
                heartsBar.sprite = barStages03[0];
            }
        }
    }
    
    void StopDisplayingCorrectAnswerEvent(string eventName, string data)
    {
        Debug.Log("StopDisplayingCorrectAnswerEvent");

        if (eventName == NetworkManager.StopDisplayingCorrectAnswerEventName)
        {
            int savedPlayerAnsweredId = playerAnsweredId;
            if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
            {
                if (savedPlayerAnsweredId == correctButtonAnswerId)
                {
                    for (int i = 0; answerButtons.Length < 4; i++)
                    {
                        answerButtons[i].Button.image.color = Color.white;
                    }
                    
                    if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
                        LedSendManager.SendWaitingForAnswer();
                    else
                        LedSendManager.SendWaitingForGreenAnswer();
                }
                else if (savedPlayerAnsweredId == -1)
                {
                    for (int i = 0; answerButtons.Length < 4; i++)
                    {
                        answerButtons[i].Button.image.color = Color.white;
                    }

                    if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
                        LedSendManager.SendWaitingForAnswer();
                    else
                        LedSendManager.SendWaitingForGreenAnswer();
                }
                else
                {
                    for (int i = 0; answerButtons.Length < 4; i++)
                    {
                        answerButtons[i].Button.image.color = Color.white;
                    }

                    if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
                        LedSendManager.SendWaitingForAnswer();
                    else
                        LedSendManager.SendWaitingForGreenAnswer();
                }
            }
            else
            {
                sliderCorrectAnswerText.gameObject.SetActive(false);
                sliderCorrectAnswerText.color = Color.white;
                    
                if (GameManager.Instance.CurrentGameStep != GameManager.GameStep.Round5)
                    LedSendManager.SendWaitingForAnswer();
                else
                    LedSendManager.SendWaitingForGreenAnswer();
            }

            buttonsPanel.SetActiveFade(false, 0.25f).Forget();
            sliderPanel.SetActiveFade(false, 0.25f).Forget();
            questionText.text = "";
            questionObject.SetActiveFade(false, 0.25f).Forget();
            answerHighlightCG.DOKill();
            answerHighlightCG.DOFade(0f, 0.3f);
            timerImage.gameObject.SetActiveFade(false, 0.25f).Forget();

            correctAnswerParticleParent.SetActive(false);
            wrongAnswerParticleParent.SetActive(false);
            slowAnswerParticleParent.SetActive(false);
        }
    }


    void Update()
    {
        if (timerActive)
        {
            timerImage.fillAmount = (timeToAnswer - 1 - (Time.time - answerStartedTime)) / timeToAnswer;

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                // if (playerAnsweredId == -1 && buttonsPanel.activeSelf) AnswerPressed(-1);
                timerActive = false;
            }
        }
    }

    void ToggleButtonsInteractable(bool interactable, int setButtonPressedId = -1)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].Button.interactable = interactable;
            if (interactable == true)
            {
                answerButtons[i].GetComponent<Image>().sprite = normalButtonSprite;
                answerButtons[i].Button.image.color = Color.white;
            }
            else
            {
                if (i == setButtonPressedId) answerButtons[i].GetComponent<Image>().sprite = pressedButtonSprite;
            }
        }
    }

    void ToggleSliderInteractable(bool interactable)
    {
        if (slider != null)
        {
            if (slider.slider != null)
            {
                slider.slider.interactable = interactable;
            }
        }
        else
        {
            Debug.LogError("slider == null");
        }

        if (sliderConfirmButton != null)
        {
            sliderConfirmButton.interactable = interactable;
        }
        else
        {
            Debug.LogError("sliderConfirmButton == null");
        }
    }

    void RestartTimer()
    {
        answerStartedTime = Time.time;
        timerImage.fillAmount = 1;
        timerImage.gameObject.SetActiveFade(true, 0.25f).Forget();
        timerActive = true;
    }

    async UniTask OpenBetPanel()
    {
        await buttonsPanel.SetActiveFade(false, 0.3f);
        await betPanel.SetActiveFade(true, 0.3f);
        serialToUi.buttons.Clear();
        serialToUi.buttons.Add(betButtons[0]);
        serialToUi.buttons.Add(betButtons[1]);
        serialToUi.buttons.Add(betButtons[2]);
    }

    async UniTask MultiplierChosen(int multiplier)
    {
        scoreMultiplier = multiplier;
        await betPanel.SetActiveFade(false, 0.3f);
        buttonsPanel.SetActiveFade(true, 0.3f).Forget();

        serialToUi.buttons.Clear();
        serialToUi.buttons.Add(answerButtons[0].Button);
        serialToUi.buttons.Add(answerButtons[1].Button);
        serialToUi.buttons.Add(answerButtons[2].Button);
        serialToUi.buttons.Add(answerButtons[3].Button);
    }

    void SaveCorrectAnswer()
    {
        GameManager.Instance.AnswerHistory.Add(true);
    }

    void SaveWrongAnswer()
    {
        GameManager.Instance.AnswerHistory.Add(false);
    }

    void SaveNeutralAnswer()
    {
        GameManager.Instance.AnswerHistory.Add(false);
    }
}
