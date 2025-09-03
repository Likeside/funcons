using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BombRushClientExternal : MonoBehaviour
{
    static BombRushClientExternal _instance;
    public static BombRushClientExternal Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<BombRushClientExternal>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [Header("Game Settings")]
    [SerializeField] float initialTime = 10f;
    [SerializeField] float timePerCorrectAnswer = 2.5f;

    [Header("UI References")]
    [SerializeField] GameObject clientPanel;
    [SerializeField] GameObject rulesPanel;
    [SerializeField] GameObject questionObject;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] GameObject buttonsPanel;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject bombGo;
    [SerializeField] Transform explosionT;
    [SerializeField] GameObject scorePanel;
    [SerializeField] TextMeshProUGUI finalScoreText;
    [SerializeField] TextMeshProUGUI rulesText1;
    [SerializeField] TextMeshProUGUI rulesText2;
    [SerializeField] TextMeshProUGUI rulesText3;

    [Header("Visual Settings")]
    [SerializeField] Sprite normalButtonSprite;
    [SerializeField] Sprite pressedButtonSprite;
    [SerializeField] Sprite correctButtonSprite;
    [SerializeField] Sprite wrongButtonSprite;

    float timeRemaining;
    bool timerActive = false;
    int playerAnsweredId = -1;
    int correctButtonAnswerId = 0;
    int currentQuestionId = 0;
    int score = 0;
    bool isGameActive = true;

    const int correctAnswerScore = 20;
    const int wrongAnswerScore = 10;
    const int explosionAnswerScore = 50;
    const int feedbackDelay = 1500;

    List<PassTheBombQuestion> passTheBombQuestions;
    Localization localizationData;

    void Awake()
    {
        answerButtons[0].Button.onClick.AddListener(() => AnswerPressed(0));
        answerButtons[1].Button.onClick.AddListener(() => AnswerPressed(1));
        answerButtons[2].Button.onClick.AddListener(() => AnswerPressed(2));
        answerButtons[3].Button.onClick.AddListener(() => AnswerPressed(3));

        ToggleButtonsInteractable(false);
    }

    async void Start()
    {
        LedSendManager.SendMinigame(true);

        if (!PlayerPrefs.HasKey("serverIp")) PlayerPrefs.SetString("serverIp", "192.168.0.100");
        string serverIp = PlayerPrefs.GetString("serverIp");
        ApiUrls.ServerUrl = $"http://{serverIp}:1337";

        GameSettings gameSettings = await GameSettingFetcher.GetGameSettingsAsync();
        passTheBombQuestions = await PassTheBombFetcher.FetchPassTheBombAsync(gameSettings.data.Language);
        localizationData = await LocalizationFetcher.GetLocalizationAsync(gameSettings.data.Language);

        rulesText1.text = localizationData.PassTheBombDescription;
        rulesText2.text = localizationData.PassTheBombPoints;
        rulesText3.text = localizationData.PassTheBombDeduction;
        
        rulesPanel.SetActive(true);

        await UniTask.Delay(8000);
        
        rulesPanel.SetActive(false);
        clientPanel.SetActive(true);
        
        StartGame();
    }

    void StartGame()
    {
        score = 0;
        timeRemaining = initialTime;
        currentQuestionId = 0;
        isGameActive = true;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        if (currentQuestionId >= passTheBombQuestions.Count || timeRemaining <= 0)
        {
            EndGame();
            return;
        }

        explosionT.gameObject.SetActive(false);
        playerAnsweredId = -1;
        
        PassTheBombQuestion question = passTheBombQuestions[currentQuestionId];
        correctButtonAnswerId = question.CorrectAnswerNumber - 1;

        questionObject.SetActive(true);
        buttonsPanel.SetActive(true);
        bombGo.SetActive(true);
        
        questionText.text = question.QuestionText;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);
            answerButtons[i].SetAnswerText("");
        }
        
        answerButtons[0].SetAnswerText(question.Answer1);
        answerButtons[1].SetAnswerText(question.Answer2);
        answerButtons[2].SetAnswerText(question.Answer3);
        answerButtons[3].SetAnswerText(question.Answer4);

        StartTimer();
        ToggleButtonsInteractable(true);
    }

    void AnswerPressed(int id)
    {
        if (playerAnsweredId != -1 || !isGameActive) return;

        ToggleButtonsInteractable(false, id);
        playerAnsweredId = id;
        timerActive = false;
        
        ProcessAnswerFeedback().Forget();
    }

    async UniTask ProcessAnswerFeedback()
    {
        // Handle correct answer
        if (playerAnsweredId == correctButtonAnswerId)
        {
            score += correctAnswerScore;
            answerButtons[correctButtonAnswerId].AddToAnswerText($"\n+{correctAnswerScore}");
            LedSendManager.SendAnswerCorrect(true);
            answerButtons[correctButtonAnswerId].Button.image.sprite = correctButtonSprite;
            timeRemaining += timePerCorrectAnswer;
        }
        // Handle explosion (timeout)
        else if (playerAnsweredId == -1)
        {
            score -= explosionAnswerScore;
            if (score < 0) score = 0;

            explosionT.gameObject.SetActive(true);
            explosionT.DOPunchScale(Vector3.one * 0.5f, 0.3f);
            LedSendManager.SendAnswerWrong(true);
            timeRemaining = initialTime;
        }
        // Handle wrong answer
        else
        {
            score -= wrongAnswerScore;
            if (score < 0) score = 0;

            answerButtons[playerAnsweredId].AddToAnswerText($"\n-{wrongAnswerScore}");
            LedSendManager.SendAnswerWrong(true);
            answerButtons[playerAnsweredId].Button.image.sprite = wrongButtonSprite;
        }

        // Show feedback
        await UniTask.Delay(feedbackDelay);
        
        // Reset button visuals
        foreach (var button in answerButtons)
        {
            button.Button.image.sprite = normalButtonSprite;
        }
        LedSendManager.SendWaitingForAnswer(true);

        // Move to next question
        currentQuestionId++;
        if (isGameActive) ShowQuestion();
    }

    void Update()
    {
        if (timerActive && playerAnsweredId == -1 && isGameActive)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
            
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timerActive = false;
                AnswerPressed(-1); // Trigger explosion
            }
        }
    }

    void StartTimer()
    {
        timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
        timerActive = true;
    }

    void ToggleButtonsInteractable(bool interactable, int setButtonPressedId = -1)
    {
        if (interactable)
        {
            LedSendManager.SendWaitingForAnswer(true);
        }
        else
        {
            LedSendManager.SendAnswerGiven(true);
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].Button.interactable = interactable;
            if (interactable)
            {
                answerButtons[i].GetComponent<Image>().sprite = normalButtonSprite;
            }
            else if (i == setButtonPressedId)
            {
                answerButtons[i].GetComponent<Image>().sprite = pressedButtonSprite;
            }
        }
    }

    void EndGame()
    {
        isGameActive = false;
        timerActive = false;
        buttonsPanel.SetActive(false);
        questionObject.SetActive(false);
        bombGo.SetActive(false);
        explosionT.gameObject.SetActive(false);
        
        scorePanel.SetActive(true);
        finalScoreText.text = $"+{score}";
    }
}