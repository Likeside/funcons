using System.Collections;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class SecondScreenClient : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    int ClientId = 0;

    void Start()
    {
        string serverUrl = $"http://{PlayerPrefs.GetString("ServerIp")}:1337";
        ApiUrls.ServerUrl = serverUrl;

        if (PlayerPrefs.HasKey("ClientId") == false) PlayerPrefs.SetInt("ClientId", 0);

        ClientId = PlayerPrefs.GetInt("ClientId");

        DisplayScores().Forget();
    }

    public async UniTask DisplayScores()
    {
        while (true)
        {
            Score newScore = await ScoreFetcher.GetScoreAsync();
            if (ClientId == 0) scoreText.text = newScore.ScorePlayer1.ToString();
            else if (ClientId == 1) scoreText.text = newScore.ScorePlayer2.ToString();
            else if (ClientId == 2) scoreText.text = newScore.ScorePlayer3.ToString();
            else if (ClientId == 3) scoreText.text = newScore.ScorePlayer4.ToString();
            else if (ClientId == 4) scoreText.text = newScore.ScorePlayer5.ToString();
            else if (ClientId == 5) scoreText.text = newScore.ScorePlayer6.ToString();
            else if (ClientId == 6) scoreText.text = newScore.ScorePlayer7.ToString();
            else if (ClientId == 7) scoreText.text = newScore.ScorePlayer8.ToString();

            await UniTask.Delay(1500);
        }
    }
}
