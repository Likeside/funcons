using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class WhoIsMostManager : MonoBehaviour
{
    static WhoIsMostManager _instance;
    public static WhoIsMostManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<WhoIsMostManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject serverPanel;
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] TextMeshProUGUI questionTextOnScores;
    [SerializeField] TextMeshProUGUI timerText;
    
    [SerializeField] GameObject scoresPanel;
    [SerializeField] List<PlayerItem> playerItemsScore;
    [SerializeField] List<TextMeshProUGUI> playerScoreVoteText;

    [SerializeField] List<string> questions;

    int currentQuestionId;
    string currentQuestion;
    [SerializeField] float timeToAnswer = 15f;
    float answerStartedTime;
    bool timerActive;
    int[] playersAnswers = new int[4] { -1, -1, -1, -1 };
    int[] playersVoted = new int[4] { 0, 0, 0, 0 };
    int[] playersScores = new int[4] { 0, 0, 0, 0 };
    [SerializeField] int correctAnswerDisplayTimeMs = 6000;
    [SerializeField] int roundCount = 10;

    public bool readyToShowScores;
    public bool roundComplete;


    void Awake()
    {
        MyTcpServer.Instance.OnEvent += AnswerPressedEvent;

        questions = GameManager.Instance.whoIsMostQuestions;

        serverPanel.SetActive(true);
    }

    void Start()
    {
        UdpSender.SendUdpToLightsAsync("light=5").Forget(); // minigame

        DisplayNextQuestion(currentQuestionId, 4000).Forget();
        
        MusicManager.Instance.PlayWhoIsMostMusic();
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= AnswerPressedEvent;
    }

    async UniTask DisplayNextQuestion(int questionId, int delayMs = 0)
    {
        Debug.Log("DisplayNextQuestion " + questionId);
        UdpSender.SendUdpToLightsAsync("light=5").Forget(); // minigame

        if (delayMs > 0) await UniTask.Delay(delayMs); // TODO instead start sending only when all clients loaded the scene

        playersAnswers = new int[4] { -1, -1, -1, -1 };
        playersVoted = new int[4] { 0, 0, 0, 0 };
        
        int questionStringId = Random.Range(0, questions.Count);
        currentQuestion = questions[questionStringId];
        questionText.text = currentQuestion;
        questionTextOnScores.text = currentQuestion;
        questions.RemoveAt(questionStringId);

        MyTcpServer.Instance.SendEvent($"{NetworkManager.DisplayNextWIMEventName}", $"{MyTcpServer.Instance.clients.Count}");
        RestartTimer();
    }

    public void AnswerPressedEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.AnswerPressedCREventName))
        {
            int targetClientId = int.Parse(eventName.Split(",")[1]);
            int voteTarget = int.Parse(data);
            playersAnswers[targetClientId] = voteTarget;
            playersVoted[voteTarget]++;
        }
    }

    async UniTask ShowCorrectAnswerAsync()
    {
        Debug.Log("ShowCorrectAnswerAsync");
        timerActive = false;
        timerText.transform.parent.gameObject.SetActive(false);

        scoresPanel.SetActive(true);
        for (int i = 0; i < 4; i++)
        {
            if (!MyTcpServer.Instance.clients.Keys.Contains(i))
            {
                playerItemsScore[i].transform.parent.gameObject.SetActive(false);
            }
            else
            {
                playerItemsScore[i].transform.parent.gameObject.SetActive(true);
                playerItemsScore[i].scoreText.text = playersVoted[i].ToString();
                playerItemsScore[i].SetPlayerData(GameManager.Instance.avatarTextures[i], GameManager.Instance.playerNames[i]);
            }
        }

        int maxVotes = playersVoted.Max();
        int minVotes = playersVoted.Min();

        var winnerIndices = playersVoted
            .Select((votes, index) => new { votes, index })
            .Where(x => x.votes == maxVotes)
            .Select(x => x.index)
            .ToList();

        for (int i = 0; i < 4; i++)
        {
            if (playersAnswers[i] >= 0 && winnerIndices.Contains(playersAnswers[i]))
                playersScores[i] += 10;
        }

        if (playersAnswers.Max() > -1)
        {
            foreach (int winIdx in winnerIndices)
            {
                UdpSender.SpotLightAsync(winIdx + 1).Forget();
            }
        }

        playersAnswers = new int[4] { -1, -1, -1, -1 }; // this should always be before any delays, it's checked in update

        // build a comma‑separated list of winners, e.g. "0,2" if player0 and player2 tied
        string winnersCsv = string.Join(",", winnerIndices);

        // build the vote counts CSV as before
        string votesCsv = string.Join(",", playersVoted);

        MyTcpServer.Instance.SendEvent(
            NetworkManager.ShowIfAnswerCorrectCREventName,
            $"{winnersCsv}|{votesCsv}"
        );

        await UniTask.Delay(correctAnswerDisplayTimeMs);

        scoresPanel.SetActive(false);
        questionText.text = "";

        currentQuestionId++;

        await UniTask.Delay(500);

// SHOW SCORES ROUND COMPLETE
        if (currentQuestionId >= roundCount || questions.Count == 0)
        {
            questionText.text = "";
            questionTextOnScores.text = "";
            scoresPanel.SetActive(true);
            scoresPanel.GetComponent<CanvasGroup>().DOFade(0f, 0.4f);
            await UniTask.Delay(400);

            readyToShowScores = true;

            //questionText.text = "Результаты!";
            
            foreach (TextMeshProUGUI textMeshProUGUI in playerScoreVoteText)
            {
                textMeshProUGUI.text = "Points";
            }

            for (int i = 0; i < 4; i++)
            {
                if (!MyTcpServer.Instance.clients.Keys.Contains(i))
                {
                    playerItemsScore[i].transform.parent.gameObject.SetActive(false);
                }
                else
                {
                    playerItemsScore[i].transform.parent.gameObject.SetActive(true);
                    playerItemsScore[i].scoreText.text = playersScores[i].ToString();
                    playerItemsScore[i].SetPlayerData(GameManager.Instance.avatarTextures[i], GameManager.Instance.playerNames[i]);
                }
            }

            int topPlayerId = playersScores.ToList().IndexOf(playersScores.ToList().Max());

            Debug.Log("playersScores.Max() = " + playersScores.Max());
            if (playersScores.Max() > -1) UdpSender.FocusLightAsync(topPlayerId + 1).Forget();

            await UniTask.Delay(400);
            scoresPanel.GetComponent<CanvasGroup>().DOFade(1f, 0.4f);

            SoundManager.Instance.PlayApplauseSound();

            await UniTask.Delay(12000);

            roundComplete = true;

            return;
        }

        if (roundComplete == false)
        {
            DisplayNextQuestion(currentQuestionId).Forget();
        }
    }

    void Update()
    {
        if (timerActive)
        {
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f0");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                timerText.transform.parent.gameObject.SetActive(false);
                timerActive = false;
                ShowCorrectAnswerAsync().Forget();
                Debug.Log("Timer runs out");
            }
        }

        if (CheckIfEveryoneAnswered() == true)
        {
            timerText.transform.parent.gameObject.SetActive(false);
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
        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            if (playersAnswers[clientId] == -1) ready = false;
        }

        return ready;
    }
}