using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class WhoIsMostFetcher : MonoBehaviour
{
    public static async Task<List<string>> FetchWhoIsMostAsync()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.WhoIsMostUrl(GameManager.Instance.locale)))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield(); // Wait asynchronously

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching fants data: " + request.error);
                return null;
            }
            
            string jsonResponse = request.downloadHandler.text;
            Debug.Log("Received JSON: " + jsonResponse);

            WhoIsMostDataWrapper whoIsMostData = JsonUtility.FromJson<WhoIsMostDataWrapper>(jsonResponse);
            
            return whoIsMostData.data.Select(q => q.QuestionText).ToList();
        }
    }
}

[System.Serializable]
public class WhoIsMostDataWrapper
{
    public WhoIsMostQuestion[] data;
}

[System.Serializable]
public class WhoIsMostQuestion
{
    public string QuestionText;
}
