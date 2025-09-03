using UnityEngine;

public class FullscreenToggler : MonoBehaviour
{
    void Awake()
    {
        if (PlayerPrefs.HasKey("setHalfScreen") == false) PlayerPrefs.SetInt("setHalfScreen", 0);
        
        int setHalfScreen = PlayerPrefs.GetInt("setHalfScreen", 0);

        if (setHalfScreen == 1)
        {
            Resolution resolution = Screen.currentResolution;
            Debug.Log($"Setting resolution {resolution.width / 2}, {resolution.height}");
            Screen.fullScreen = false;
            Screen.SetResolution(resolution.width / 2, resolution.height, false);
        }
    }

    public static void SetFullScreen(bool fullScreenValue)
    {
        Screen.fullScreen = fullScreenValue;
        if (!fullScreenValue)
        {
            Resolution resolution = Screen.currentResolution;
            Screen.SetResolution(resolution.width, resolution.height, fullScreenValue);
        }

    }
}
