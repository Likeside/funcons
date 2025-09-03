using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Netly;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LanugageManager : MonoBehaviour
{
    static LanugageManager _instance;
    public static LanugageManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LanugageManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public bool localeChosen;
    [SerializeField] GameObject serverPanelGo;


    void Start()
    {
        MyTcpServer.Instance.OnEvent += LocaleChosenEvent;
        serverPanelGo.SetActive(true);
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= LocaleChosenEvent;
    }

    public void LocaleChosenEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.LocaleChosenEventName)
        {
            GameManager.Instance.locale = data;
            MyTcpServer.Instance.SendEvent(NetworkManager.LocaleChosenEventName, data);

            Completed().Forget();
        }
    }

    async UniTask Completed()
    {
        await UniTask.Delay(1000);

        localeChosen = true;
    }
}
