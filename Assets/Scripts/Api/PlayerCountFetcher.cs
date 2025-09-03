using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerCountFetcher : MonoBehaviour
{
    public static async Task<PlayerCount> GetPlayerCountAsync()
    {
        Debug.Log("GetPlayerCountAsync " + ApiUrls.PlayerCountUrl);
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.PlayerCountUrl))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            
            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching player count data: " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;
            Debug.Log(json);

            PlayerCounts playerCounts = JsonUtility.FromJson<PlayerCounts>(json);
            PlayerCount playerCount = playerCounts.data;

            playerCount.Clients = new bool[8];
            playerCount.Clients[0] = playerCount.Client1;
            playerCount.Clients[1] = playerCount.Client2;
            playerCount.Clients[2] = playerCount.Client3;
            playerCount.Clients[3] = playerCount.Client4;
            playerCount.Clients[4] = playerCount.Client5;
            playerCount.Clients[5] = playerCount.Client6;
            playerCount.Clients[6] = playerCount.Client7;
            playerCount.Clients[7] = playerCount.Client8;

            playerCount.count = playerCount.Clients.Count(p => p == true);

            playerCount.ClientIps = new string[8];
            playerCount.ClientIps[0] = playerCount.Client1Ip;
            playerCount.ClientIps[1] = playerCount.Client2Ip;
            playerCount.ClientIps[2] = playerCount.Client3Ip;
            playerCount.ClientIps[3] = playerCount.Client4Ip;
            playerCount.ClientIps[4] = playerCount.Client5Ip;
            playerCount.ClientIps[5] = playerCount.Client6Ip;
            playerCount.ClientIps[6] = playerCount.Client7Ip;
            playerCount.ClientIps[7] = playerCount.Client8Ip;

            return playerCount;
        }
    }
}

[System.Serializable]
public class PlayerCounts
{
    public PlayerCount data;
}

[System.Serializable]
public class PlayerCount
{
    public int count;

    public bool Client1;
    public bool Client2;
    public bool Client3;
    public bool Client4;
    public bool Client5;
    public bool Client6;
    public bool Client7;
    public bool Client8;

    public bool[] Clients;

    public string ClientType; // Orange or Raspberry

    public string Client1Ip;
    public string Client2Ip;
    public string Client3Ip;
    public string Client4Ip;
    public string Client5Ip;
    public string Client6Ip;
    public string Client7Ip;
    public string Client8Ip;

    public string[] ClientIps;
}

public static class ClientType
{
    public const string Orange = "Orange";
    public const string Raspberry = "Raspberry";
}