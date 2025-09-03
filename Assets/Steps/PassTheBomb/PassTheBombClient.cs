using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassTheBombClient : MonoBehaviour
{
    static PassTheBombClient _instance;
    public static PassTheBombClient Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PassTheBombClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject clientPanel;
    [SerializeField] GameObject rulesPanel;

    [SerializeField] GameObject questionObject;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] GameObject buttonsPanel;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject bombGo;
    [SerializeField] Transform explosionT;

    [SerializeField] SerialToUi serialToUi;

    [SerializeField] Sprite normalButtonSprite;
    [SerializeField] Sprite pressedButtonSprite;
    [SerializeField] Sprite correctButtonSprite;
    [SerializeField] Sprite wrongButtonSprite;

    float timeToAnswer = 7f;
    float answerStartedTime = 0f;
    bool timerActive = false;
    int playerAnsweredId = -1;
    int correctButtonAnswerId = 0;
    int targetPlayerId;
    int correctAnswerDisplayTime = 1500;
    int currentQuestionId = 0;
    private const int correctAnswerScore = 20;
    private const int wrongAnswerScore = 10;
    private const int explosionAnswerScore = 50;

    [Header("Score display")]
    [SerializeField] GameObject scorePanel;
    [SerializeField] PlayerItem scorePlayerItem;
    

    void Awake()
    {
        Debug.Log(answerButtons[0]);
        Debug.Log(answerButtons[1]);
        answerButtons[0].Button.onClick.AddListener(() => AnswerPressed(0));
        answerButtons[1].Button.onClick.AddListener(() => AnswerPressed(1));
        answerButtons[2].Button.onClick.AddListener(() => AnswerPressed(2));
        answerButtons[3].Button.onClick.AddListener(() => AnswerPressed(3));

        MyTcpClient.Instance.OnEvent += DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent += ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent += DisplayScoresEvent;

        ToggleButtonsInteractable(false);
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent -= ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent -= DisplayScoresEvent;
    }
    
    IEnumerator Start()
    {
        LedSendManager.SendMinigame();
        rulesPanel.SetActiveFade(true, 0.25f).Forget();

        yield return new WaitForSeconds(12);
        
        rulesPanel.SetActiveFade(false, 0.25f).Forget();
        clientPanel.SetActiveFade(true, 0.25f).Forget();
    }

    public void DisplayNextQuestionEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayNextCREventName)
        {
            currentQuestionId = int.Parse(data.Split(",")[0]);
            correctButtonAnswerId = int.Parse(data.Split(",")[1]); // TODO сделать красиво
            targetPlayerId = int.Parse(data.Split(",")[2]);
            timeToAnswer = int.Parse(data.Split(",")[3]);
            DisplayNextQuestion();
        }
    }

    void DisplayNextQuestion()
    {
        explosionT.gameObject.SetActive(false);

        playerAnsweredId = -1;
        PassTheBombQuestion passTheBombQuestion = GameManager.Instance.passTheBombQuestions[currentQuestionId];
        
        questionObject.gameObject.SetActive(true);

        if (GameManager.Instance.ClientId == targetPlayerId)
        {
            buttonsPanel.SetActive(true);
            questionText.text = passTheBombQuestion.QuestionText;

            for (int i = 0; i < 4; i++)
            {
                answerButtons[i].gameObject.SetActive(true);
            }
            answerButtons[0].SetAnswerText(passTheBombQuestion.Answer1);
            answerButtons[1].SetAnswerText(passTheBombQuestion.Answer2);
            answerButtons[2].SetAnswerText(passTheBombQuestion.Answer3);
            answerButtons[3].SetAnswerText(passTheBombQuestion.Answer4);
            
            bombGo.SetActive(true);
        }
        else
        {
            buttonsPanel.SetActive(false);
            bombGo.SetActive(false);
            questionText.text = $"{LocalizationManager.Instance.Data.PlayerIsAnswering}: {targetPlayerId+1} ({GameManager.Instance.playerNames[targetPlayerId]})";
        }

        RestartTimer();

        ToggleButtonsInteractable(true);
        LedSendManager.SendWaitingForAnswer();
    }

    void AnswerPressed(int id)
    {
        LedSendManager.SendAnswerGiven();

        Debug.Log("AnswerPressed " + id);
        ToggleButtonsInteractable(false, id);
        playerAnsweredId = id;

        if (id != -1)
        {
            MyTcpClient.Instance.SendEvent($"{NetworkManager.AnswerPressedCREventName}," + GameManager.Instance.ClientId.ToString(), id.ToString());
        }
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

        Debug.Log($"Score before: {GameManager.Instance.Score}");

        if (savedPlayerAnsweredId == correctButtonAnswerId)
        {
            if (GameManager.Instance.ClientId == targetPlayerId)
            {
                GameManager.Instance.Score += correctAnswerScore;

                answerButtons[correctButtonAnswerId].AddToAnswerText($"\n+{correctAnswerScore}");

                LedSendManager.SendAnswerCorrect(); // green led
                answerButtons[correctButtonAnswerId].Button.image.sprite = correctButtonSprite;
            }

            await UniTask.Delay(correctAnswerDisplayTime);
            answerButtons[correctButtonAnswerId].Button.image.sprite = normalButtonSprite;
            LedSendManager.SendWaitingForAnswer();
        }
        else if (savedPlayerAnsweredId == -1)
        {
            if (GameManager.Instance.ClientId == targetPlayerId)
            {
                GameManager.Instance.Score -= explosionAnswerScore;
                if (GameManager.Instance.Score < 0) GameManager.Instance.Score = 0;
            
                explosionT.gameObject.SetActive(true);
                explosionT.DOPunchScale(Vector3.one * 0.5f, 0.3f);
                LedSendManager.SendAnswerWrong();
            }

            await UniTask.Delay(correctAnswerDisplayTime);
            LedSendManager.SendWaitingForAnswer();
        }
        else
        {
            if (GameManager.Instance.ClientId == targetPlayerId)
            {
                GameManager.Instance.Score -= wrongAnswerScore;
                if (GameManager.Instance.Score < 0) GameManager.Instance.Score = 0;

                answerButtons[savedPlayerAnsweredId].AddToAnswerText($"\n-{wrongAnswerScore}");

                LedSendManager.SendAnswerWrong(); // red led
                answerButtons[savedPlayerAnsweredId].Button.image.sprite = wrongButtonSprite;
            }
         
            await UniTask.Delay(correctAnswerDisplayTime);
            answerButtons[correctButtonAnswerId].Button.image.sprite = normalButtonSprite;
            LedSendManager.SendWaitingForAnswer();
        }

        Debug.Log($"Score after: {GameManager.Instance.Score}");
        currentQuestionId++;
    }

    public void DisplayScoresEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayScoresCREventName)
        {
            buttonsPanel.SetActive(false);
            questionObject.SetActive(false);
            timerText.transform.parent.gameObject.SetActive(false);
            explosionT.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (timerActive)
        {
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f0");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                //if (playerAnsweredId == -1) AnswerPressed(-1);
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
            }
            else
            {
                if (i == setButtonPressedId) answerButtons[i].GetComponent<Image>().sprite = pressedButtonSprite;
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
