using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using Cysharp.Threading.Tasks;
using System;
using System.Text;

public static class SimpleHttpRequest
{
    /// <summary>
    /// Sends an HTTP GET request and returns the response as a string.
    /// </summary>
    public static async UniTask<string> GetRequestAsync(string url, int delayMs = 0)
    {
        if (delayMs > 0) await UniTask.Delay(delayMs);
        
        Debug.Log("GetRequestAsync() " + url);
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            await webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || 
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"GET Error: {webRequest.error}");
                throw new Exception(webRequest.error);
            }

            return webRequest.downloadHandler.text;
        }
    }

    /// <summary>
    /// Sends an HTTP POST request with JSON data and returns the response as a string.
    /// </summary>
    public static async UniTask<string> PostRequestAsync(string url, string jsonData)
    {
        using (UnityWebRequest webRequest = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            webRequest.SetRequestHeader("Content-Type", "application/json");

            await webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || 
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"POST Error: {webRequest.error}");
                throw new Exception(webRequest.error);
            }

            return webRequest.downloadHandler.text;
        }
    }
}