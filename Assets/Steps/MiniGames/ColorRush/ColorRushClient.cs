using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorRushClient : MonoBehaviour
{
    static ColorRushClient _instance;
    public static ColorRushClient Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ColorRushClient>(FindObjectsInactive.Include);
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

    [SerializeField] SerialToUi serialToUi;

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

    [Header("Score display")]
    [SerializeField] GameObject scorePanel;
    [SerializeField] PlayerItem scorePlayerItem;
    int score = 0;


    void Awake()
    {
        clientPanel.SetActive(true);

        Debug.Log(answerButtons[0]);
        answerButtons[0].Button.onClick.AddListener(() => AnswerPressed(0));
        answerButtons[1].Button.onClick.AddListener(() => AnswerPressed(1));
        answerButtons[2].Button.onClick.AddListener(() => AnswerPressed(2));
        answerButtons[3].Button.onClick.AddListener(() => AnswerPressed(3));

        MyTcpClient.Instance.OnEvent += DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent += ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent += DisplayScoresEvent;

        if (GameManager.Instance.locale == "en")
            buttonColorsNames = buttonColorsNamesEn;
        else if (GameManager.Instance.locale == "ru")
            buttonColorsNames = buttonColorsNamesRu;
        else if (GameManager.Instance.locale == "de")
            buttonColorsNames = buttonColorsNamesDe;

        ToggleButtonsInteractable(false);
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent -= ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent -= DisplayScoresEvent;
    }
    
    void Start()
    {
        LedSendManager.SendMinigame();
    }

    public void DisplayNextQuestionEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayNextCREventName)
        {
            string[] dataSplit = data.Split(",");
            currentQuestionId = int.Parse(dataSplit[0]);
            correctButtonAnswerId = int.Parse(dataSplit[1]);
            string questionString = dataSplit[2];
            DisplayNextQuestion(questionString);
        }
    }

    void DisplayNextQuestion(string questionString)
    {
        playerAnsweredId = -1;
        if (currentQuestionId == 0)
        {
            // tutorial
            questionText.text = LocalizationManager.Instance.Data.ColorRushDescription;
        }
        else
        {
            questionText.text = questionString;
            questionText.color = buttonColors[correctButtonAnswerId];
            questionText.transform.DOPunchScale(Vector3.one * 1.2f, 0.3f);
            
            RestartTimer();
        }

        ToggleButtonsInteractable(true);
        LedSendManager.SendWaitingForAnswer();
    }

    void AnswerPressed(int id)
    {
        if (currentQuestionId == 0 && id != 0) return;

        LedSendManager.SendAnswerGiven();

        Debug.Log("AnswerPressed " + id);
        ToggleButtonsInteractable(false, id);
        playerAnsweredId = id;

        if (id != -1) MyTcpClient.Instance.SendEvent($"{NetworkManager.AnswerPressedCREventName}," + GameManager.Instance.ClientId.ToString(), id.ToString());
    }

    void ShowIfAnswerCorrectEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ShowIfAnswerCorrectCREventName)
        {
            ShowIfAnswerCorrectAsync().Forget();
        }
    }

    async UniTask ShowIfAnswerCorrectAsync()
    {
        timerActive = false;
        ToggleButtonsInteractable(false);
        Debug.Log("ShowIfAnswerCorrectAsync() answer: " + playerAnsweredId + ", correct: " + correctButtonAnswerId);

        int savedPlayerAnsweredId = playerAnsweredId;

        if (savedPlayerAnsweredId == correctButtonAnswerId)
        {
            GameManager.Instance.Score += 10;
            score += 10;

            LedSendManager.SendAnswerCorrect(); // green led
            answerButtons[correctButtonAnswerId].Button.image.sprite = correctButtonSprite;
            await UniTask.Delay(correctAnswerDisplayTime);
            answerButtons[correctButtonAnswerId].Button.image.sprite = normalButtonSprite;
            //questionText.text = "";
            LedSendManager.SendWaitingForAnswer();
        }
        else if (savedPlayerAnsweredId == -1)
        {
            LedSendManager.SendAnswerGiven(); // blue led
            await UniTask.Delay(correctAnswerDisplayTime);
            //questionText.text = "";
            LedSendManager.SendWaitingForAnswer();
        }
        else
        {
            LedSendManager.SendAnswerWrong(); // red led
            answerButtons[savedPlayerAnsweredId].Button.image.sprite = wrongButtonSprite;
            await UniTask.Delay(correctAnswerDisplayTime);
            answerButtons[correctButtonAnswerId].Button.image.sprite = normalButtonSprite;
            //questionText.text = "";
            LedSendManager.SendWaitingForAnswer();
        }

        currentQuestionId++;
    }

    public void DisplayScoresEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayScoresCREventName)
        {
            int topPlayerId = int.Parse(data);
            scorePanel.SetActive(true);
            scorePlayerItem.SetPlayerAvatar(GameManager.Instance.avatarTexture);
            scorePlayerItem.crownImage.gameObject.SetActive(topPlayerId == GameManager.Instance.ClientId);
            scorePlayerItem.scoreText.text = $"{score}";
        }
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
