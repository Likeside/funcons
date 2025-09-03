using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class LocaleFetcher : MonoBehaviour
{
    public async Task<List<string>> FetchLocaleCodes()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.LocalesUrl))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching quiz data: " + request.error);
                return null;
            }

            string jsonResponse = "{\"locales\":" + request.downloadHandler.text + "}"; // Wrap the array

            Debug.Log("Received JSON: " + jsonResponse);

            Locales localeListWrapper = JsonUtility.FromJson<Locales>(jsonResponse);

            List<string> localeCodes = new List<string>();
            foreach (Locale locale in localeListWrapper.locales)
            {
                localeCodes.Add(locale.code);
            }

            foreach (string code in localeCodes)
            {
                Debug.Log("Locale Code: " + code);
            }

            return localeCodes;

        }
    }
}

[System.Serializable]
public class Locales
{
    public Locale[] locales;
}

[System.Serializable]
public class Locale
{
    public int id;
    public string documentId;
    public string name;
    public string code;
    public string createdAt;
    public string updatedAt;
    public string publishedAt;
    public string locale;
    public bool isDefault;
}
