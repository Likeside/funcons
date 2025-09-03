using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class SystemSettingsFetcher : MonoBehaviour
{
    public static async Task<SystemSettings> GetSystemSettingsAsync()
    {
        Debug.Log("GetSystemSettingsAsync " + ApiUrls.SystemSettingUrl);
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.SystemSettingUrl))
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

            SystemSettingss SystemSettingss = JsonUtility.FromJson<SystemSettingss>(json);
            SystemSettings SystemSettings = SystemSettingss.data;

            return SystemSettings;
        }
    }
}

[System.Serializable]
public class SystemSettingss
{
    public SystemSettings data;
}

[System.Serializable]
public class SystemSettings
{
    public int SpotLightCount;
    public string WallLightIps;
    public int HeadLightIp;
    public bool AnswersRevealedOneByOne;
    public int AnswerRevealDelayMs;
}