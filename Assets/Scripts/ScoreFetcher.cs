using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ScoreFetcher : MonoBehaviour
{
    public static async Task<Score> GetScoreAsync()
    {
        Debug.Log("GetSystemSettingsAsync " + ApiUrls.ScoreUrl);
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.ScoreUrl))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching GetSystemSettingsAsync data: " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;
            Debug.Log(json);

            Scores scores = JsonUtility.FromJson<Scores>(json);
            Score score = scores.data;

            return score;
        }
    }

    public static async UniTask SendScoreAsync(int playerNumber, int score)
    {
        string jsonBody = "{\"data\": {\"ScorePlayer" + playerNumber + "\": " + score + "}}";
    
        using (UnityWebRequest www = UnityWebRequest.Put(ApiUrls.ScoreUrl, jsonBody))
        {
            www.SetRequestHeader("Content-Type", "application/json");
            // UnityWebRequest.Put expects UploadHandler
            ((UploadHandlerRaw)www.uploadHandler).contentType = "application/json";
    
            await www.SendWebRequest();
    
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Update failed: {www.error}\n{www.downloadHandler.text}");
            }
            else
            {
                Debug.Log($"Successfully updated score: {ApiUrls.ScoreUrl} {jsonBody}");
            }
        }
    }
    
}

[System.Serializable]
public class Scores
{
    public Score data;
}

[System.Serializable]
public class Score
{
    public int ScorePlayer1;
    public int ScorePlayer2;
    public int ScorePlayer3;
    public int ScorePlayer4;
    public int ScorePlayer5;
    public int ScorePlayer6;
    public int ScorePlayer7;
    public int ScorePlayer8;
}