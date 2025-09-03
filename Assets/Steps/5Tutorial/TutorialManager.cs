using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    static TutorialManager _instance;
    public static TutorialManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<TutorialManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject serverPanel;

    bool[] playersReady = new bool[8];

    public bool everyoneReady = false;
    

    void Start()
    {
        serverPanel.SetActive(true);
        MyTcpServer.Instance.OnEvent += PlayerCompletedTutorialEvent;

        UdpSender.SendUdpToSpotAsync("light=0").Forget();
        UdpSender.SendUdpToLightsAsync("light=2").Forget();
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= PlayerCompletedTutorialEvent;
    }

    void PlayerCompletedTutorialEvent(string eventName, string data)
    {
        if (eventName.StartsWith(NetworkManager.TutorialCompleted))
        {
            SoundManager.Instance.PlayReadyPressed();

            Debug.Log("PlayerCompletedTutorialEvent " + data);
            int id = int.Parse(data);
            playersReady[id] = true;
            CheckIfEveryoneReady();
        }
    }

    void CheckIfEveryoneReady()
    {
        int readyCount = 0;
        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            if (playersReady[clientId] == true) readyCount++;
        }

        if (readyCount == GameManager.Instance.targetPlayerCount) StartCoroutine(DelayedReadyIE());

        Debug.Log("readyCount " + readyCount);
    }

    IEnumerator DelayedReadyIE()
    {
        yield return new WaitForSeconds(3f);
        everyoneReady = true;
    }
}
