using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class FantFetcher : MonoBehaviour
{
    public static async Task<List<Fant>> FetchFantsAsync()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.FantsUrl(GameManager.Instance.locale)))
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

            FantDataWrapper fantDataWrapper = JsonUtility.FromJson<FantDataWrapper>(jsonResponse);
            
            foreach (Fant fant in fantDataWrapper.data)
            {
                if (GameManager.Instance.IsServer)
                if (fant.Fant_audio.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + fant.Fant_audio.url);
                    fant.Fant_audio.audioClip = clip;
                }
                
            }
            return fantDataWrapper.data.ToList();
        }
    }
}

[System.Serializable]
public class FantDataWrapper
{
    public Fant[] data;
}

[System.Serializable]
public class Fant
{
    public string Fant_text;
    public ApiSound Fant_audio;
}
