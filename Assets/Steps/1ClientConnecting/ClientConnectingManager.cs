using System.Collections.Generic;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Netly.Abstract;
using UnityEngine;

public class ClientConnectingManager : MonoBehaviour
{
    static ClientConnectingManager _instance;
    public static ClientConnectingManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ClientConnectingManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] List<PlayerItem> playerItems;

    [SerializeField] GameObject clientConnectingServerPanelGO;
    [SerializeField] Texture2D checkmarkTexture;

    [SerializeField] CanvasGroup loadingOutCg;

    [SerializeField] Image[] playerIndicatorsOnTop;

    public bool everyoneReady;

    void Start()
    {
        MyTcpServer.Instance.OnNewClient += DisplayConnectedPlayers;
        clientConnectingServerPanelGO.SetActive(true);
        DisplayConnectedPlayers(-1);
        MyTcpServer.Instance.OnEvent += ClientPressedReadyEvent;
    }

    public void DisplayConnectedPlayers(int newId)
    {
        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Connecting)
        {
            MyTcpServer.Instance.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameManager.GameStep.Connecting).ToString());
        }

        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            playerItems[clientId].gameObject.SetActive(true);
            playerItems[clientId].SetPlayerName((clientId+1).ToString());
        }
    }

    void OnDestroy()
    {
        if (MyTcpServer.Instance != null) MyTcpServer.Instance.OnNewClient -= DisplayConnectedPlayers;
    }

    public void ClientPressedReadyEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ClientReadyEventName)
        {
            int clientId = int.Parse(data);
            playerItems[clientId].SetPlayerData(checkmarkTexture, (clientId+1).ToString());
            playerItems[clientId].ready = true;

            playerIndicatorsOnTop[clientId].color = Color.yellow;

            CheckIfEveryoneReady();
        }
    }

    void CheckIfEveryoneReady()
    {
        // if (playerItems[1].gameObject.activeSelf == false) return;
        
        int readyPlayerCount = 0;
        for (int i = 0; i < playerItems.Count; i++)
        {
            if (playerItems[i].ready == true) readyPlayerCount++;
        }

        Debug.Log("readyPlayerCount " + readyPlayerCount);
        if (readyPlayerCount == GameManager.Instance.targetPlayerCount)
        {
            everyoneReady = true;
        }

        Debug.Log($"Ready: {readyPlayerCount}/{GameManager.Instance.targetPlayerCount}");
    }
}
