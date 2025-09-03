using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PassTheBombManager : MonoBehaviour
{
    static PassTheBombManager _instance;
    public static PassTheBombManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PassTheBombManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject serverPanel;
    [SerializeField] GameObject rulesPanel;

    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject scoresPanel;
    [SerializeField] List<PlayerItem> playerItems;
    [SerializeField] PlayerItem targetPlayerItem;
    [SerializeField] Transform explosionT;

    int currentQuestionId;
    [SerializeField] float timeToAnswerMax = 10f;
    [SerializeField] float timeToAnswerCurrent = 10f;
    [SerializeField] float timeToAnswer = 10f;
    float answerStartedTime;
    bool timerActive;
    int correctButtonAnswerId;
    int[] playersAnswers = new int[4] { -1, -1, -1, -1 };
    int[] playersScores = new int[4] { 0, 0, 0, 0 };
    [SerializeField] int correctAnswerDisplayTimeMs = 2000;
    private const int correctAnswerScore = 20;
    private const int wrongAnswerScore = 10;
    private const int explosionAnswerScore = 50;

    public bool readyToShowScores;
    public bool roundComplete;

    int targetPlayerId;

    void Awake()
    {
        MyTcpServer.Instance.OnEvent += AnswerPressedEvent;
    }

    IEnumerator Start()
    {
        UdpSender.SendUdpToLightsAsync("light=5").Forget(); // minigame

        rulesPanel.SetActiveFade(true, 0.25f).Forget();

        yield return new WaitForSeconds(12);
        
        rulesPanel.SetActiveFade(false, 0.25f).Forget();
        serverPanel.SetActiveFade(true, 0.25f).Forget();
        
        for (int i = 0; i < 4; i++)
        {
            if (MyTcpServer.Instance.clients.Keys.ToList().Contains(i))
            {
                playerItems[i].gameObject.SetActive(true);
                playerItems[i].SetPlayerData(GameManager.Instance.avatarTextures[i], GameManager.Instance.playerNames[i]);
            }
            else
            {
                playerItems[i].gameObject.SetActive(false);
            }
        }

        DisplayNextQuestion(currentQuestionId, 4000).Forget();

        MusicManager.Instance.PlayPassTheBombMusic();
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= AnswerPressedEvent;
    }

    async UniTask DisplayNextQuestion(int questionId, int delayMs = 0)
    {
        UdpSender.SendUdpToLightsAsync("light=5").Forget();
        explosionT.gameObject.SetActive(false);

        Debug.Log("DisplayNextQuestion " + questionId);
        if (delayMs > 0) await UniTask.Delay(delayMs); // TODO instead start sending only when all clients loaded the scene
        
        playersAnswers = new int[4] { -1, -1, -1, -1 };

        PassTheBombQuestion passTheBombQuestion = GameManager.Instance.passTheBombQuestions[questionId];

        questionText.text = passTheBombQuestion.QuestionText;
        correctButtonAnswerId = passTheBombQuestion.CorrectAnswerNumber-1;

        targetPlayerId = GameManager.Instance.CalculateTargetPlayerId(questionId);
        targetPlayerItem.gameObject.SetActive(true);
        targetPlayerItem.SetPlayerData(GameManager.Instance.avatarTextures[targetPlayerId], GameManager.Instance.playerNames[targetPlayerId]);

        UdpSender.SpotLightAsync(targetPlayerId + 1).Forget();
        
        MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextCREventName}", $"{questionId},{correctButtonAnswerId},{targetPlayerId},{timeToAnswer}");
        
        RestartTimer();
    }

    public void AnswerPressedEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.AnswerPressedCREventName))
        {
            int targetClientId = int.Parse(eventName.Split(",")[1]);
            playersAnswers[targetClientId] = int.Parse(data);
            if (playersAnswers[targetClientId] == correctButtonAnswerId)
            {
                playersScores[targetClientId] += correctAnswerScore;
                SoundManager.Instance.PlayApplauseSound();
            }
            else if (playersAnswers[targetClientId] == -1)
            {
                playersScores[targetClientId] -= explosionAnswerScore;
                SoundManager.Instance.PlayBombExplosion();
            }
            else
            {
                playersScores[targetClientId] -= wrongAnswerScore;
                SoundManager.Instance.PlayWrongAnswer();
            }

            ShowCorrectAnswerAsync().Forget();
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
        timeToAnswerCurrent--;
        if (timeToAnswerCurrent < 0) timeToAnswerCurrent = timeToAnswerMax;
        timeToAnswer = timeToAnswerCurrent;


        if (currentQuestionId >= GameManager.Instance.passTheBombQuestions.Count)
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
            if (!MyTcpServer.Instance.clients.Keys.Contains(i))
            {
                playerItems[i].gameObject.SetActive(false);
                continue;
            }
            playerItems[i].gameObject.SetActive(true);

            playerItems[i].SetPlayerData(GameManager.Instance.avatarTextures[i], GameManager.Instance.playerNames[i]);
            playerItems[i].scoreText.text = playersScores[i].ToString();
            if (playersScores[i] > maxScore)
            {
                maxScore = playersScores[i];
                maxScoreId = i;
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
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f0");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                timerActive = false;
                ShowCorrectAnswerAsync().Forget();
                Debug.Log("Timer runs out");

                explosionT.gameObject.SetActive(true);
                explosionT.DOPunchScale(Vector3.one * 0.5f, 0.3f);
                SoundManager.Instance.PlayBombExplosion();
                
                timeToAnswerCurrent = timeToAnswerMax;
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
        timerText.transform.parent.gameObject.SetActive(true);
        timerActive = true;
    }

    bool CheckIfEveryoneAnswered()
    {
        bool ready = true;
        for (int i = 0; i < MyTcpServer.Instance.clients.Count; i++)
        {
            if (playersAnswers[i] == -1) ready = false;
        }

        return ready;
    }
}