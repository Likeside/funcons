using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class PassTheBombFetcher : MonoBehaviour
{
    public static async Task<List<PassTheBombQuestion>> FetchPassTheBombAsync(string locale = null)
    {
        if (locale == null) locale = GameManager.Instance.locale;
        
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.PassTheBombUrl(locale)))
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
            Debug.Log("FetchPassTheBombAsync Received JSON: " + jsonResponse);

            PassTheBombDataWrapper passTheBombData = JsonUtility.FromJson<PassTheBombDataWrapper>(jsonResponse);

            return passTheBombData.data.ToList();
        }
    }
}

[System.Serializable]
public class PassTheBombDataWrapper
{
    public PassTheBombQuestion[] data;
}

[System.Serializable]
public class PassTheBombQuestion
{
    public string QuestionText;
    public string Answer1;
    public string Answer2;
    public string Answer3;
    public string Answer4;
    public int CorrectAnswerNumber;
}
