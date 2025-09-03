using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ColorRushClientExternal : MonoBehaviour
{
    static ColorRushClientExternal _instance;
    public static ColorRushClientExternal Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ColorRushClientExternal>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject clientPanel;

    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] List<string> buttonColorsNames;
    [SerializeField] List<string> buttonColorsNamesEn;
    [SerializeField] List<string> buttonColorsNamesRu;
    [SerializeField] List<string> buttonColorsNamesDe;
    [SerializeField] List<Color> buttonColors;

    [SerializeField] Sprite normalButtonSprite;
    [SerializeField] Sprite pressedButtonSprite;
    [SerializeField] Sprite correctButtonSprite;
    [SerializeField] Sprite wrongButtonSprite;

    float timeToAnswer = 4;
    float answerStartedTime = 0f;
    bool timerActive = false;
    int playerAnsweredId = -1;
    int correctButtonAnswerId = 0;
    int correctAnswerDisplayTime = 2000;
    int currentQuestionId = 0;

    [SerializeField] float textShakePower = 1f;
    [SerializeField] Image backgroundImage;
    [SerializeField] Image tvImage;
    Color32 redColor = new Color32(255, 90, 100, 255);

    [Header("Score display")]
    [SerializeField] GameObject scorePanel;
    [SerializeField] PlayerItem scorePlayerItem;
    int score = 0;
    GameSettings gameSettings;
    Localization localizationData;

    async void Awake()
    {
        if (!PlayerPrefs.HasKey("serverIp")) PlayerPrefs.SetString("serverIp", "192.168.0.100");
        string serverIp = PlayerPrefs.GetString("serverIp");
        ApiUrls.ServerUrl = $"http://{serverIp}:1337";

        gameSettings = await GameSettingFetcher.GetGameSettingsAsync();
        localizationData = await LocalizationFetcher.GetLocalizationAsync(gameSettings.data.Language);

        await UniTask.Delay(2000);

        clientPanel.SetActiveFade(true, 0.7f).Forget();

        answerButtons[0].Button.onClick.AddListener(() => AnswerPressed(0));
        answerButtons[1].Button.onClick.AddListener(() => AnswerPressed(1));
        answerButtons[2].Button.onClick.AddListener(() => AnswerPressed(2));
        answerButtons[3].Button.onClick.AddListener(() => AnswerPressed(3));

        if (gameSettings.data.Language == "en")
            buttonColorsNames = buttonColorsNamesEn;
        else if (gameSettings.data.Language == "ru")
            buttonColorsNames = buttonColorsNamesRu;
        else if (gameSettings.data.Language == "de")
            buttonColorsNames = buttonColorsNamesDe;

        ToggleButtonsInteractable(false);

        // Start the game automatically
        DisplayNextQuestion(localizationData.ColorRushDescription);
        DisplayNextQuestion(localizationData.ColorRushDescription);
    }

    void GenerateNewQuestion()
    {
        // Randomly select a color name and a color
        int textColorIndex = Random.Range(0, buttonColorsNames.Count);
        int actualColorIndex = Random.Range(0, buttonColors.Count);
        
        // Make sure text and color don't always match (for challenge)
        while (actualColorIndex == textColorIndex && Random.value > 0.3f)
        {
            actualColorIndex = Random.Range(0, buttonColors.Count);
        }

        correctButtonAnswerId = actualColorIndex;
        string questionString = buttonColorsNames[textColorIndex];
        
        DisplayNextQuestion(questionString);
    }

    void DisplayNextQuestion(string questionString)
    {
        backgroundImage.DOColor(Color.white, 0.5f);
        tvImage.DOColor(Color.white, 0.5f);
        playerAnsweredId = -1;
        questionText.text = questionString;

        if (currentQuestionId == 0)
        {
            // tutorial
        }
        else
        {
            questionText.color = buttonColors[correctButtonAnswerId];
            questionText.transform.DOShakeScale(0.3f, textShakePower);
            RestartTimer();
        }

        ToggleButtonsInteractable(true);
    }

    void AnswerPressed(int id)
    {
        if (currentQuestionId == 0 && id != 0) return;

        Debug.Log("AnswerPressed " + id);
        ToggleButtonsInteractable(false, id);
        playerAnsweredId = id;

        // Process answer immediately
        ShowIfAnswerCorrectAsync().Forget();
    }

    async UniTask ShowIfAnswerCorrectAsync()
    {
        timerActive = false;
        ToggleButtonsInteractable(false);
        Debug.Log("ShowIfAnswerCorrectAsync() answer: " + playerAnsweredId + ", correct: " + correctButtonAnswerId);

        int savedPlayerAnsweredId = playerAnsweredId;

        if (savedPlayerAnsweredId == correctButtonAnswerId)
        {
            score += 10;

            answerButtons[correctButtonAnswerId].Button.image.sprite = correctButtonSprite;
            backgroundImage.DOColor(Color.green, 0.5f);
            tvImage.DOColor(Color.green, 0.5f);
            LedSendManager.SendAnswerCorrect(true);
            
            await UniTask.Delay(correctAnswerDisplayTime);
            
            backgroundImage.DOColor(Color.white, 0.5f);
            tvImage.DOColor(Color.white, 0.5f);
            LedSendManager.SendWaitingForAnswer(true);
            answerButtons[correctButtonAnswerId].Button.image.sprite = normalButtonSprite;
        }
        else if (savedPlayerAnsweredId == -1)
        {
            await UniTask.Delay(correctAnswerDisplayTime);
        }
        else
        {
            answerButtons[savedPlayerAnsweredId].Button.image.sprite = wrongButtonSprite;
            backgroundImage.DOColor(redColor, 0.5f);
            tvImage.DOColor(redColor, 0.5f);
            LedSendManager.SendAnswerWrong(true);

            await UniTask.Delay(correctAnswerDisplayTime);

            backgroundImage.DOColor(Color.white, 0.5f);
            tvImage.DOColor(Color.white, 0.5f);
            LedSendManager.SendWaitingForAnswer(true);
            answerButtons[savedPlayerAnsweredId].Button.image.sprite = normalButtonSprite;
        }

        currentQuestionId++;
        
        // Generate new question after delay
        await UniTask.Delay(1000);
        GenerateNewQuestion();
    }

    public void ShowScoreScreen()
    {
        scorePanel.SetActive(true);
        //scorePlayerItem.SetPlayerAvatar(GameManager.Instance.avatarTexture);
        scorePlayerItem.crownImage.gameObject.SetActive(true); // Player is always the winner in single player
        scorePlayerItem.scoreText.text = $"{score}";
    }

    void Update()
    {
        if (timerActive)
        {
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f1");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                if (playerAnsweredId == -1) AnswerPressed(-1);
                timerActive = false;
            }
        }
    }

    void ToggleButtonsInteractable(bool interactable, int setButtonPressedId = -1)
    {
        if (interactable)
        {
            LedSendManager.SendWaitingForAnswer(true);
        }
        else
        {
            // LedSendManager.SendAnswerGiven(true);
        }
        
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImage = answerButtons[i].GetComponent<Image>();
            answerButtons[i].Button.interactable = interactable;
            if (interactable == true)
            {
                buttonImage.sprite = normalButtonSprite;
                buttonImage.color = buttonColors[i];
            }
            else
            {
                if (i == setButtonPressedId)
                {
                    buttonImage.sprite = pressedButtonSprite;
                }
                else
                {
                    buttonImage.color = Color.gray;
                }
            }
        }
    }

    void RestartTimer()
    {
        answerStartedTime = Time.time;
        timerText.text = timeToAnswer.ToString("f0");
        timerActive = true;
    }
}