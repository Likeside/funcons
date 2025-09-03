using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Netly;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyManager : MonoBehaviour
{
    static DifficultyManager _instance;
    public static DifficultyManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DifficultyManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public bool difficultyChosen;
    [SerializeField] GameObject serverPanelGo;


    void Start()
    {
        //MyTcpServer.Instance.OnEvent += LocaleChosenEvent;
        serverPanelGo.SetActive(true);
    }

    void OnDestroy()
    {
        //MyTcpServer.Instance.OnEvent -= LocaleChosenEvent;
    }

    async UniTask Completed()
    {
        await UniTask.Delay(1000);

        difficultyChosen = true;
    }
}
