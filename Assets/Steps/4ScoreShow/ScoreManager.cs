using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Linq;
using Netly;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using DG.Tweening;
using System;
using System.Configuration;

public class ScoreManager : MonoBehaviour
{
    static ScoreManager _instance;
    public static ScoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ScoreManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    public bool scoresDisplayed;
    [SerializeField] GameObject serverPanelGo;
    [SerializeField] List<PlayerItem> playerItems;
    [SerializeField] List<GameObject> playerReadyObjs;
    [SerializeField] List<Image> playerPlaceImages;
    [SerializeField] List<Sprite> numberSprites;
    [SerializeField] List<TextMeshProUGUI> awardTextsMidMatch;

    [SerializeField] bool focusOnReady;

    [Header("Final rewards")]
    [SerializeField] GameObject confettiParticleS;
    [SerializeField] Image[] awardImages;
    [SerializeField] Sprite smartestAwardSprite;
    [SerializeField] Sprite sportsmanAwardSprite;
    [SerializeField] Sprite attentiveAwardSprite;
    [SerializeField] Sprite fastestAwardSprite;

    int receivedDataFrom = 0;

    int[] playerScores = new int[8];

    void Awake()
    {
        foreach (PlayerItem playerItem in playerItems) playerItem.gameObject.SetActive(false);
        foreach (GameObject playerReadyObj in playerReadyObjs) playerReadyObj.SetActive(false);
        foreach (GameObject playerReadyObj in playerReadyObjs) playerReadyObj.SetActive(false);
        foreach (Image playerPlaceImage in playerPlaceImages) playerPlaceImage.gameObject.SetActive(false);
        foreach (TextMeshProUGUI awardTextMidMatch in awardTextsMidMatch) awardTextMidMatch.gameObject.SetActive(false);
        foreach (Image awardImage in awardImages) awardImage.gameObject.SetActive(false);
    }

    void Start()
    {
        MyTcpServer.Instance.OnEvent += ScoresReceivedEvent;
        serverPanelGo.SetActive(true);

        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            playerItems[clientId].DisplaySavedAvatarName(clientId);
            playerItems[clientId].gameObject.SetActive(true);

            if (GameManager.Instance.targetPlayerCount == 6) playerItems[clientId].transform.localScale = new Vector3(0.85f, 0.85f, 1f);
            else if (GameManager.Instance.targetPlayerCount == 7) playerItems[clientId].transform.localScale = new Vector3(0.75f, 0.75f, 1f);
            else if (GameManager.Instance.targetPlayerCount == 8) playerItems[clientId].transform.localScale = new Vector3(0.7f, 0.7f, 1f);
        }

        MyTcpServer.Instance.OnEvent += ScoresReadyEvent;

        UdpSender.SendUdpToLightsAsync("light=4").Forget();
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= ScoresReceivedEvent;
        MyTcpServer.Instance.OnEvent -= ScoresReadyEvent;
    }

    public void ScoresReceivedEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.SendScoreEventName)
        {
            int playerId = int.Parse(data.Split(",")[0]);
            int playerScore = int.Parse(data.Split(",")[1]);
            int playerStars = int.Parse(data.Split(",")[2]);
            int playerHearts = int.Parse(data.Split(",")[3]);

            playerScores[playerId] = playerScore;

            playerItems[playerId].gameObject.SetActive(true);
            playerItems[playerId].scoreText.text = playerScore.ToString();

            receivedDataFrom++;

            if (receivedDataFrom == GameManager.Instance.targetPlayerCount)
            {
                if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.DisplayingScores7)
                {
                    // Find the maximum value
                    int maxScore = playerScores.Max();

                    // Find the indexes where the maximum value occurs
                    List<int> maxIndexes = playerScores
                        .Select((value, index) => new { Value = value, Index = index })
                        .Where(pair => pair.Value == maxScore)
                        .Select(pair => pair.Index)
                        .ToList();

                    if (maxIndexes.Count > 1) // handle same scores
                    {
                        float[] averageAnswerTimes = new float[8];
                        averageAnswerTimes[0] = GameManager.Instance.correctAnswerTime1.Count > 0 ? GameManager.Instance.correctAnswerTime1.Average() : 999f;
                        averageAnswerTimes[1] = GameManager.Instance.correctAnswerTime2.Count > 0 ? GameManager.Instance.correctAnswerTime2.Average() : 999f;
                        averageAnswerTimes[2] = GameManager.Instance.correctAnswerTime3.Count > 0 ? GameManager.Instance.correctAnswerTime3.Average() : 999f;
                        averageAnswerTimes[3] = GameManager.Instance.correctAnswerTime4.Count > 0 ? GameManager.Instance.correctAnswerTime4.Average() : 999f;
                        averageAnswerTimes[4] = GameManager.Instance.correctAnswerTime5.Count > 0 ? GameManager.Instance.correctAnswerTime5.Average() : 999f;
                        averageAnswerTimes[5] = GameManager.Instance.correctAnswerTime6.Count > 0 ? GameManager.Instance.correctAnswerTime6.Average() : 999f;
                        averageAnswerTimes[6] = GameManager.Instance.correctAnswerTime7.Count > 0 ? GameManager.Instance.correctAnswerTime7.Average() : 999f;
                        averageAnswerTimes[7] = GameManager.Instance.correctAnswerTime8.Count > 0 ? GameManager.Instance.correctAnswerTime8.Average() : 999f;

                        int bestPlayerIndex = playerScores
                            .Select((score, index) => new { Score = score, AvgTime = averageAnswerTimes[index], Index = index })
                            .Where(player => player.Score == maxScore) // Filter by max score
                            .OrderBy(player => player.AvgTime) // Sort by answer time (ascending)
                            .First() // Take the best player (lowest answer time)
                            .Index; // Get the index of the best player

                        playerItems[bestPlayerIndex].crown.SetActive(true);
                    }

                    ShowFinalScreenAsync().Forget();
                }
                else if (playerScores.Max() > 0)
                {
                    // Find the maximum value
                    int maxScore = playerScores.Max();

                    // Find the indexes where the maximum value occurs
                    List<int> maxIndexes = playerScores
                        .Select((value, index) => new { Value = value, Index = index })
                        .Where(pair => pair.Value == maxScore)
                        .Select(pair => pair.Index)
                        .ToList();

                    if (maxIndexes.Count > 1) // handle same scores
                    {
                        float[] averageAnswerTimes = new float[8];
                        averageAnswerTimes[0] = GameManager.Instance.correctAnswerTime1.Count > 0 ? GameManager.Instance.correctAnswerTime1.Average() : 999f;
                        averageAnswerTimes[1] = GameManager.Instance.correctAnswerTime2.Count > 0 ? GameManager.Instance.correctAnswerTime2.Average() : 999f;
                        averageAnswerTimes[2] = GameManager.Instance.correctAnswerTime3.Count > 0 ? GameManager.Instance.correctAnswerTime3.Average() : 999f;
                        averageAnswerTimes[3] = GameManager.Instance.correctAnswerTime4.Count > 0 ? GameManager.Instance.correctAnswerTime4.Average() : 999f;
                        averageAnswerTimes[4] = GameManager.Instance.correctAnswerTime5.Count > 0 ? GameManager.Instance.correctAnswerTime5.Average() : 999f;
                        averageAnswerTimes[5] = GameManager.Instance.correctAnswerTime6.Count > 0 ? GameManager.Instance.correctAnswerTime6.Average() : 999f;
                        averageAnswerTimes[6] = GameManager.Instance.correctAnswerTime7.Count > 0 ? GameManager.Instance.correctAnswerTime7.Average() : 999f;
                        averageAnswerTimes[7] = GameManager.Instance.correctAnswerTime8.Count > 0 ? GameManager.Instance.correctAnswerTime8.Average() : 999f;

                        int bestPlayerIndex = playerScores
                            .Select((score, index) => new { Score = score, AvgTime = averageAnswerTimes[index], Index = index })
                            .Where(player => player.Score == maxScore) // Filter by max score
                            .OrderBy(player => player.AvgTime) // Sort by answer time (ascending)
                            .First() // Take the best player (lowest answer time)
                            .Index; // Get the index of the best player

                        playerItems[bestPlayerIndex].crown.SetActive(true);

                        foreach (int maxIndex in maxIndexes)
                        {
                            UdpSender.SpotLightAsync(maxIndex + 1).Forget();
                            awardTextsMidMatch[maxIndex].text = $"{LocalizationManager.Instance.Data.AnswerTime}: {averageAnswerTimes[maxIndex].ToString("f2")}s";
                        }
                    }
                    else
                    {
                        UdpSender.FocusLightAsync(maxIndexes[0] + 1).Forget();
                        playerItems[maxIndexes[0]].crown.SetActive(true);
                    }
                }
            }
        }
    }

    public void DisplayFinishedGame()
    {

    }

    void ScoresReadyEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ScoresReadyEventName)
        {
            int id = int.Parse(data);

            playerItems[id].ready = true;
            playerReadyObjs[id].SetActive(true);
            SoundManager.Instance.PlayScoresReadyPressed();

            if (focusOnReady) UdpSender.FocusLightAsync(id + 1).Forget();

            CheckIfEveryoneReady();
        }
    }

    void CheckIfEveryoneReady()
    {
        int readyCount = 0;
        for (int i = 0; i < playerItems.Count; i++)
        {
            if (playerItems[i].ready == true) readyCount++;
        }

        if (readyCount == GameManager.Instance.targetPlayerCount) StartCoroutine(ScoresDisplayedIE());

        Debug.Log($"everyoneReady");
    }

    IEnumerator ScoresDisplayedIE()
    {
        yield return new WaitForSeconds(1);
        scoresDisplayed = true;
    }

    async UniTask ShowFinalScreenAsync()
    {
        List<int> connectedPlayerIds = MyTcpServer.Instance.clients.Keys.ToList();

        foreach (TextMeshProUGUI textMeshProUGUI in awardTextsMidMatch)
        {
            textMeshProUGUI.text = "";
        }

        confettiParticleS.SetActive(true);

        var leaderboard = playerScores
            .Select((score, index) => new { Player = index, Score = score })
            .OrderByDescending(entry => entry.Score)
            .ThenBy(entry => entry.Player)
            .ToList();

        // AWARDS
        foreach (int playerId in connectedPlayerIds)
        {
            (playerItems[playerId].pedestal.transform as RectTransform).DOAnchorPosY(-200, 1f);
        }

        // FASTEST
        if (GameManager.Instance.chosenQuiestionSet.FastestAwardVoiceover != null)
            SoundManager.Instance.PlayPhrase(GameManager.Instance.chosenQuiestionSet.FastestAwardVoiceover.audioClip, 1f);

        Dictionary<int, List<float>> playerAnswerTimes = new Dictionary<int, List<float>>();
        foreach (int playerId in connectedPlayerIds)
        {
            // Fixed: Properly map player ID to their specific answer time list
            List<float> times = playerId switch
            {
                0 => GameManager.Instance.correctAnswerTime1,
                1 => GameManager.Instance.correctAnswerTime2,
                2 => GameManager.Instance.correctAnswerTime3,
                3 => GameManager.Instance.correctAnswerTime4,
                4 => GameManager.Instance.correctAnswerTime5,
                5 => GameManager.Instance.correctAnswerTime6,
                6 => GameManager.Instance.correctAnswerTime7,
                7 => GameManager.Instance.correctAnswerTime8,
                _ => new List<float>()
            };

            // Only consider players who actually answered questions
            if (times != null && times.Count > 0)
            {
                playerAnswerTimes[playerId] = times;
            }
        }

        int fastestPlayerId = -1;
        float fastestAverage = float.MaxValue;
        // Handle case where no players have answer times
        if (playerAnswerTimes.Count == 0)
        {
            // Fallback to first connected player or implement different logic
            fastestPlayerId = connectedPlayerIds.FirstOrDefault();
        }
        else
        {
            // Find the player with fastest average answer time
            var fastestEntry = playerAnswerTimes
                .Select(kvp => new { PlayerId = kvp.Key, Average = kvp.Value.Average() })
                .OrderBy(entry => entry.Average)
                .First();

            fastestPlayerId = fastestEntry.PlayerId;
            fastestAverage = fastestEntry.Average;
        }

        // If all averages were equal (unlikely but possible), fallback to first
        if (fastestPlayerId == -1 && connectedPlayerIds.Count > 0)
        {
            fastestPlayerId = connectedPlayerIds[0];
        }

        awardImages[fastestPlayerId].sprite = fastestAwardSprite;
        awardImages[fastestPlayerId].GetComponentInChildren<TextMeshProUGUI>().text =
            $"{LocalizationManager.Instance.Data.TheFastest}!<br>{LocalizationManager.Instance.Data.AnswerTime}: {fastestAverage.ToString("f2")}с";
        awardImages[fastestPlayerId].GetComponent<CanvasGroup>().DOFade(1f, 1f);

        UdpSender.SpotLightAsync(fastestPlayerId + 1).Forget();
        await UniTask.Delay(5000);

        // SMARTEST
        if (GameManager.Instance.chosenQuiestionSet.SmartestAwardVoiceover != null)
            SoundManager.Instance.PlayPhrase(GameManager.Instance.chosenQuiestionSet.SmartestAwardVoiceover.audioClip, 1f);

        GameManager.Instance.correctAnswerCount[fastestPlayerId] = 0;

        var smartCandidates = connectedPlayerIds.Where(id => id != fastestPlayerId).ToList();
        if (smartCandidates.Count == 0) smartCandidates = connectedPlayerIds.ToList();

        int maxAnswersValue = smartCandidates.Max(id => GameManager.Instance.correctAnswerCount[id]);
        int smartestId = smartCandidates.FirstOrDefault(id => GameManager.Instance.correctAnswerCount[id] == maxAnswersValue);

        if (smartestId == fastestPlayerId)
        {
            var remaining = connectedPlayerIds.Where(id => id != fastestPlayerId).ToList();
            smartestId = remaining.Count > 0 ? remaining[0] : fastestPlayerId;
        }

        awardImages[smartestId].sprite = smartestAwardSprite;
        awardImages[smartestId].GetComponentInChildren<TextMeshProUGUI>().text =
            $"{LocalizationManager.Instance.Data.TheSmartest}!<br>{LocalizationManager.Instance.Data.CorrectAnswers}: {maxAnswersValue}";
        awardImages[smartestId].GetComponent<CanvasGroup>().DOFade(1f, 1f);

        UdpSender.SpotLightAsync(smartestId + 1).Forget();
        await UniTask.Delay(5000);

        int sportsmanId = -1;
        if (GameManager.Instance.targetPlayerCount > 2)
        {
            // ATHLETIC
            if (GameManager.Instance.chosenQuiestionSet.SportsmanAwardVoiceover != null)
                SoundManager.Instance.PlayPhrase(GameManager.Instance.chosenQuiestionSet.SportsmanAwardVoiceover.audioClip, 1f);

            GameManager.Instance.minigameWinsAmount[fastestPlayerId] = 0;
            GameManager.Instance.minigameWinsAmount[smartestId] = 0;

            var sportsCandidates = connectedPlayerIds.Where(id => id != fastestPlayerId && id != smartestId).ToList();
            if (sportsCandidates.Count == 0) sportsCandidates = connectedPlayerIds.ToList();

            int maxWinsValue = sportsCandidates.Max(id => GameManager.Instance.minigameWinsAmount[id]);
            sportsmanId = sportsCandidates.FirstOrDefault(id => GameManager.Instance.minigameWinsAmount[id] == maxWinsValue);

            awardImages[sportsmanId].sprite = sportsmanAwardSprite;
            if (maxWinsValue == 0) maxWinsValue = 1;
            awardImages[sportsmanId].GetComponentInChildren<TextMeshProUGUI>().text =
                $"{LocalizationManager.Instance.Data.TheSportsman}!<br>{LocalizationManager.Instance.Data.MiniGamesWon}: {maxWinsValue}";
            awardImages[sportsmanId].GetComponent<CanvasGroup>().DOFade(1f, 1f);

            UdpSender.SpotLightAsync(sportsmanId + 1).Forget();
            await UniTask.Delay(5000);
        }

        if (GameManager.Instance.targetPlayerCount > 3)
        {
            // ATTENTIVE
            if (GameManager.Instance.chosenQuiestionSet.AttentiveAwardVoiceover != null)
                SoundManager.Instance.PlayPhrase(GameManager.Instance.chosenQuiestionSet.AttentiveAwardVoiceover.audioClip, 1f);

            GameManager.Instance.wrongAnswerCount[fastestPlayerId] = 999;
            GameManager.Instance.wrongAnswerCount[smartestId] = 999;
            if (sportsmanId != -1) GameManager.Instance.wrongAnswerCount[sportsmanId] = 999;

            var attentiveCandidates = connectedPlayerIds.Where(id =>
                id != fastestPlayerId && id != smartestId && id != sportsmanId).ToList();
            if (attentiveCandidates.Count == 0) attentiveCandidates = connectedPlayerIds.ToList();

            int leastWrongValue = attentiveCandidates.Min(id => GameManager.Instance.wrongAnswerCount[id]);
            int leastWrongId = attentiveCandidates.FirstOrDefault(id => GameManager.Instance.wrongAnswerCount[id] == leastWrongValue);

            awardImages[leastWrongId].sprite = attentiveAwardSprite;
            awardImages[leastWrongId].GetComponentInChildren<TextMeshProUGUI>().text =
                $"{LocalizationManager.Instance.Data.TheMostAttentive}!<br>{LocalizationManager.Instance.Data.WrongAnswers}: {leastWrongValue}";
            awardImages[leastWrongId].GetComponent<CanvasGroup>().DOFade(1f, 1f);

            UdpSender.SpotLightAsync(leastWrongId + 1).Forget();
            await UniTask.Delay(8000);
        }

        // PLAYER RANKING
        int rank = 0;
        foreach (var entry in leaderboard)
        {
            int targetPlayerId = entry.Player;
            if (!connectedPlayerIds.Contains(targetPlayerId)) continue;

            playerPlaceImages[targetPlayerId].sprite = numberSprites[rank];
            playerPlaceImages[targetPlayerId].gameObject.SetActive(true);
            awardImages[targetPlayerId].GetComponent<CanvasGroup>().DOFade(0f, 0.5f);

            float newX = ExtensionMethods.Map(rank, 0, GameManager.Instance.targetPlayerCount - 1, 15, -200);
            (playerItems[targetPlayerId].pedestal.transform as RectTransform).DOAnchorPosY(newX, 1f);
            rank++;
        }

        if (leaderboard.Count > 0)
            UdpSender.FocusLightAsync(leaderboard[0].Player + 1).Forget();
    }
}
