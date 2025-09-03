using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class MiniGameFetcher
{
    public static List<MiniGameData> gameDataList;

    public static Action OnGameDataFetched;
    public static bool FetchingComplete;


    public static async Task<List<MiniGameData>> FetchGamesAsync()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.MiniGamesUrl(GameManager.Instance.locale)))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield(); // Wait asynchronously

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching game data: " + request.error);
                return null;
            }
            
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Received JSON: " + jsonResponse);

            MiniGameDataWrapper gameDataWrapper = JsonUtility.FromJson<MiniGameDataWrapper>(jsonResponse);
            gameDataList = new List<MiniGameData>();

            // Download assets and populate game data list
            foreach (MiniGameData game in gameDataWrapper.data)
            {
                if (game.MainBackground != null && !string.IsNullOrEmpty(game.MainBackground.url))
                {
                    Texture2D backgroundTexture = await CommonApiDownloaders.DownloadImage(ApiUrls.ServerUrl + game.MainBackground.url);
                    if (backgroundTexture != null)
                    {
                        game.MainBackground.texture = backgroundTexture;
                    }
                }

                if (game.LoadingVoiceover != null && !string.IsNullOrEmpty(game.LoadingVoiceover.url))
                {
                    AudioClip voiceoverClip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + game.LoadingVoiceover.url);
                    if (voiceoverClip != null)
                    {
                        game.LoadingVoiceover.audioClip = voiceoverClip;
                    }
                }

                gameDataList.Add(game);
            }

            FetchingComplete = true;
            OnGameDataFetched?.Invoke();
            
            return gameDataList;
        }
    }
}

[System.Serializable]
public class MiniGameDataWrapper
{
    public MiniGameData[] data;
}

[System.Serializable]
public class MiniGameData
{
    public int id;
    public string documentId;
    public string Name;
    public string locale;
    public int GameDurationSeconds;
    public int Version;
    public ApiFile ZipFile;
    public ApiImage MainBackground;
    public ApiSound LoadingVoiceover;
}
