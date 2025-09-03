using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ColorRushManager : MonoBehaviour
{
    static ColorRushManager _instance;
    public static ColorRushManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ColorRushManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject serverPanel;

    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] AnswerButton[] answerButtons;
    [SerializeField] List<string> buttonColorsNames;
    [SerializeField] List<string> buttonColorsNamesEn;
    [SerializeField] List<string> buttonColorsNamesRu;
    [SerializeField] List<string> buttonColorsNamesDe;
    [SerializeField] List<Color> buttonColors;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject scoresPanel;
    [SerializeField] List<PlayerItem> playerItems;

    int currentQuestionId;
    [SerializeField] float timeToAnswer = 2f;
    float answerStartedTime;
    bool timerActive;
    int correctButtonAnswerId;
    int[] playersAnswers = new int[4] { -1, -1, -1, -1 };
    int[] playersScores = new int[4] { 0, 0, 0, 0 };
    [SerializeField] int correctAnswerDisplayTimeMs = 2000;
    [SerializeField] int roundCount = 10;

    public bool readyToShowScores;
    public bool roundComplete;

    int lastCorrectButtonAnswerId = 0;

    void Awake()
    {
        MyTcpServer.Instance.OnEvent += AnswerPressedEvent;

        serverPanel.SetActive(true);

        if (GameManager.Instance.locale == "en")
            buttonColorsNames = buttonColorsNamesEn;
        else if (GameManager.Instance.locale == "ru")
            buttonColorsNames = buttonColorsNamesRu;
        else if (GameManager.Instance.locale == "de")
            buttonColorsNames = buttonColorsNamesDe;
    }

    void Start()
    {
        UdpSender.SendUdpToLightsAsync("light=5").Forget(); // minigame

        DisplayNextQuestion(currentQuestionId, 4000).Forget();

        MusicManager.Instance.PlayColorRushMusic();
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= AnswerPressedEvent;
    }

    async UniTask DisplayNextQuestion(int questionId, int delayMs = 0)
    {
        Debug.Log("DisplayNextQuestion " + questionId);
        if (delayMs > 0) await UniTask.Delay(delayMs); // TODO instead start sending only when all clients loaded the scene

        if (currentQuestionId == 0)
        {
            // tutorial
            questionText.text = LocalizationManager.Instance.Data.ColorRushDescription;
            correctButtonAnswerId = 0;
            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextCREventName}", $"{questionId},{correctButtonAnswerId},{0}");
        }
        else
        {
            playersAnswers = new int[4] { -1, -1, -1, -1 };
            
            for (int i = 0; i < 3; i++)
            {
                correctButtonAnswerId = Random.Range(0, 4);
                if (correctButtonAnswerId != lastCorrectButtonAnswerId) break;
            }
            lastCorrectButtonAnswerId = correctButtonAnswerId;

            questionText.text = buttonColorsNames[Random.Range(0, 4)];
            questionText.color = buttonColors[correctButtonAnswerId];

            MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextCREventName}", $"{questionId},{correctButtonAnswerId},{questionText.text}");
            RestartTimer();
        }
    }

    public void AnswerPressedEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.AnswerPressedCREventName))
        {
            int targetClientId = int.Parse(eventName.Split(",")[1]);
            playersAnswers[targetClientId] = int.Parse(data);
            if (playersAnswers[targetClientId] == correctButtonAnswerId)
            {
                playersScores[targetClientId] += 10;
            }
        }
    }

    async UniTask ShowCorrectAnswerAsync()
    {
        Debug.Log("ShowCorrectAnswerAsync");
        timerActive = false;
        playersAnswers = new int[4] { -1, -1, -1, -1 };

        MyTcpServer.Instance.SendEvent($"{NetworkManager.ShowIfAnswerCorrectCREventName}", correctButtonAnswerId.ToString());

        await UniTask.Delay(correctAnswerDisplayTimeMs);

        currentQuestionId++;

        if (currentQuestionId >= roundCount)
        {
            readyToShowScores = true;
            ShowScoresAsync().Forget();
            return;
        }

        if (roundComplete == false)
        {
            DisplayNextQuestion(currentQuestionId).Forget();
        }
    }

    async UniTask ShowScoresAsync()
    {
        Debug.Log("ShowScoresAsync");
        timerActive = false;

        questionText.gameObject.SetActive(false);
        scoresPanel.SetActive(true);
        int maxScore = 0;
        int maxScoreId = 0;

        for (int i = 0; i < 4; i++)
        {
            if (MyTcpServer.Instance.clients.Keys.Contains(i))
            {
                playerItems[i].SetPlayerAvatar(GameManager.Instance.avatarTextures[i]);
                playerItems[i].scoreText.text = playersScores[i].ToString();
                if (playersScores[i] > maxScore)
                {
                    maxScore = playersScores[i];
                    maxScoreId = i;
                }
            }
            else
            {
                playerItems[i].gameObject.SetActive(false);
            }
        }
        
        playerItems[maxScoreId].crownImage.gameObject.SetActive(true);

        UdpSender.FocusLightAsync(maxScoreId + 1).Forget();

        MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayScoresCREventName}", maxScoreId.ToString());
        
        await UniTask.Delay(12000);

        roundComplete = true;
    }

    void Update()
    {
        if (timerActive)
        {
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f1");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                timerActive = false;
                ShowCorrectAnswerAsync().Forget();
                Debug.Log("Timer runs out");
            }
        }

        if (CheckIfEveryoneAnswered() == true)
        {
            timerActive = false;
            ShowCorrectAnswerAsync().Forget();
        }
    }

    void RestartTimer()
    {
        answerStartedTime = Time.time;
        timerText.text = timeToAnswer.ToString("f0");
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
}
