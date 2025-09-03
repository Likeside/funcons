using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class GameSettingFetcher : MonoBehaviour
{
    public static async Task<GameSettings> GetGameSettingsAsync()
    {
        Debug.Log("GetGameSettingsAsync " + ApiUrls.GameSettingUrl);
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.GameSettingUrl))
        {
            request.timeout = 0; 
            
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            
            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching quiz data: " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;
            Debug.Log(json);

            GameSettings gameSettings = JsonUtility.FromJson<GameSettings>(json);
            return gameSettings;
        }
    }
}

[System.Serializable]
public class GameSettings
{
    public GameSetting data;
}

[System.Serializable]
public class GameSetting
{
    public string Language;
    public QuizData Question_Set;
    public int MusicVolume;
    public int SoundVolume;
    public int VoiceoverVolume;
    public bool Debug;
    public bool EnableSpotLightCalibration;
    public bool EnableAnimations;
    public bool PlayMinigames;
}