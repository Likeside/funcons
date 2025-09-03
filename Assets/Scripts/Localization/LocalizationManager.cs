using UnityEngine;
using System;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }
    public static event Action OnLocalizationLoaded;

    public Localization Data { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async void LoadLocalization()
    {
        Data = await LocalizationFetcher.GetLocalizationAsync();
        
        if (Data != null)
            OnLocalizationLoaded?.Invoke();
        else
            Debug.LogError("Failed to load localization data");
    }
}