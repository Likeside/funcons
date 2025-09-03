using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class AvatarFetcher : MonoBehaviour
{
    public List<PlayerData> playerDataList;

    [SerializeField] List<GameObject> enableWhenFetched;

    public Action OnAvatarsFetched;
    public bool FetchingComplete;

    async void Start()
    {
        await FetchPlayers();

        if (GameManager.Instance.IsServer)
        {
            foreach (int clientId in MyTcpServer.Instance.clients.Keys)
            {
                enableWhenFetched[clientId].SetActive(true); // TODO убрать это отсюда
            }
        }
    }

    public async Task<List<PlayerData>> FetchPlayers()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.AvatarNamesUrl(GameManager.Instance.locale)))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield(); // Wait asynchronously

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching player data: " + request.error);
                return null;
            }
            
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Received JSON: " + jsonResponse);

            PlayerDataWrapper playerDataWrapper = JsonUtility.FromJson<PlayerDataWrapper>(jsonResponse);
            playerDataList = new List<PlayerData>();

            // Download avatars and populate player data list
            foreach (PlayerData player in playerDataWrapper.data)
            {
                if (!string.IsNullOrEmpty(player.Image.url))
                {
                    Texture2D avatarTexture = await DownloadAvatar(ApiUrls.ServerUrl + player.Image.url);
                    if (avatarTexture != null)
                    {
                        player.Image.texture = avatarTexture;
                    }
                }
                playerDataList.Add(player);
            }

            FetchingComplete = true;
            OnAvatarsFetched?.Invoke();
            
            return playerDataList;
        }
    }

    private async Task<Texture2D> DownloadAvatar(string url)
    {
        using (UnityWebRequest avatarRequest = UnityWebRequestTexture.GetTexture(url))
        {
            UnityWebRequestAsyncOperation operation = avatarRequest.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield(); // Wait asynchronously

            if (avatarRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error downloading avatar: " + avatarRequest.error);
                return null;
            }

            Texture2D avatarTexture = DownloadHandlerTexture.GetContent(avatarRequest);
            return avatarTexture;
        }
    }
}


[System.Serializable]
public class PlayerDataWrapper
{
    public PlayerData[] data;
}

[System.Serializable]
public class PlayerData
{
    public string Name;
    public ApiImage Image;
}
