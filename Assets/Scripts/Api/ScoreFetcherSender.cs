using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ScoreFetcherSender : MonoBehaviour
{
    private string apiUrl = ApiUrls.ScoresUrl;

    void Start()
    {
        StartCoroutine(FetchScores());
    }

    IEnumerator FetchScores()
    {
        UnityWebRequest request = UnityWebRequest.Get(apiUrl);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error fetching score data: " + request.error);
        }
        else
        {
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Received JSON: " + jsonResponse);

            ScoreWrapper rootData = JsonUtility.FromJson<ScoreWrapper>(jsonResponse);

            foreach (var score in rootData.data.Scores)
            {
                Debug.Log("Player ID: " + score.PlayerId + ", Score: " + score.Score + ", Stars: " + score.Stars + ", Hearts: " + score.Hearts);
            }
        }
    }

    IEnumerator UpdateScore(PlayerScore score)
    {
        string jsonData = JsonUtility.ToJson(score);
        Debug.Log("Sending JSON: " + jsonData);

        UnityWebRequest request = new UnityWebRequest($"{apiUrl}/{score.id}", "PUT");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error updating score data: " + request.error);
        }
        else
        {
            Debug.Log("Score updated successfully: " + request.downloadHandler.text);
        }
    }
}

[System.Serializable]
public class ScoreWrapper
{
    public ScoreData data;
}

[System.Serializable]
public class ScoreData
{
    public int id;
    public string documentId;
    public string locale;
    public List<PlayerScore> Scores;
}

[System.Serializable]
public class PlayerScore
{
    public int id;
    public int PlayerId;
    public int Score;
    public int Stars;
    public int Hearts;
}

