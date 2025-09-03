using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RTLLanguageManager : MonoBehaviour
{
    public static RTLLanguageManager Instance;

    [Header("Enable RTL Text")]
    public bool isRTLEnabled;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Subscribe to scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyRTLToAllText();
    }

    private void ApplyRTLToAllText()
    {
        TextMeshProUGUI[] allTexts = FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var text in allTexts)
        {
            text.isRightToLeftText = isRTLEnabled;
            // Optional: Force update if you see visual issues
            text.SetText(text.text); 
        }
    }

    // Optional method to toggle RTL at runtime
    public void ToggleRTL(bool enabled)
    {
        isRTLEnabled = enabled;
        ApplyRTLToAllText();
    }
}
