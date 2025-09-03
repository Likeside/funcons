using System.Collections;
using System.Collections.Generic;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LanguageClient : MonoBehaviour
{
    static LanguageClient _instance;
    public static LanguageClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LanguageClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject clientPanelGo;
    
    [SerializeField] LocaleFetcher localeFetcher;
    [SerializeField] Button localeButtonPrefab;
    [SerializeField] Transform localeButtonsParent;
    [SerializeField] GameObject captainIsChoosingNoticeGO;

    async void Start()
    {
        MyTcpClient.Instance.OnEvent += LocaleChosenEvent;
        clientPanelGo.SetActive(true);

        if (GameManager.Instance.ClientId != 0)
        {
            captainIsChoosingNoticeGO.SetActive(true);
        }
        else
        {
            List<string> locales = await localeFetcher.FetchLocaleCodes();
            foreach (string locale in locales)
            {
                Button button = Instantiate(localeButtonPrefab, localeButtonsParent);
                button.GetComponentInChildren<TextMeshProUGUI>().text = locale;
                button.onClick.AddListener(() => LocaleChosen(locale));
            }
        }
    }

    public void LocaleChosen(string locale)
    {
        MyTcpClient.Instance.SendEvent(NetworkManager.LocaleChosenEventName, locale);
    }

    public void LocaleChosenEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.LocaleChosenEventName)
        {
            GameManager.Instance.locale = data;
            Debug.Log("Client got " + GameManager.Instance.locale);
        }
    }
}
