using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvatarChoiceManager : MonoBehaviour
{
    static AvatarChoiceManager _instance;
    public static AvatarChoiceManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<AvatarChoiceManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject serverPanel;
    [SerializeField] List<PlayerItem> playerItems;

    [SerializeField] AvatarFetcher avatarFetcher;
    [SerializeField] Texture2D readyTexture;

    [SerializeField] CanvasGroup greetingsCG;
    [SerializeField] TextMeshProUGUI greetingsText;

    public bool everyoneReady = false;
    

    void Start()
    {
        serverPanel.SetActive(true);
        MyTcpServer.Instance.OnEvent += AvatarChosenEvent;
        MyTcpServer.Instance.OnEvent += AvatarNameEvent;

        StartCoroutine(ChooseRandomAvatarsIE());
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= AvatarChosenEvent;
        MyTcpServer.Instance.OnEvent -= AvatarNameEvent;
    }

    IEnumerator ChooseRandomAvatarsIE()
    {
        while (avatarFetcher.FetchingComplete == false)
        {
            yield return null;
        }

        List<int> usedAvatars = new();

        foreach (int clientId in MyTcpServer.Instance.clients.Keys)
        {
            int avatarId;
            do {
                avatarId = Random.Range(0, avatarFetcher.playerDataList.Count);
                Debug.Log(avatarId + " " + usedAvatars);
                yield return null;
            }
            while (usedAvatars.Contains(avatarId));
            usedAvatars.Add(avatarId);
            
            MyTcpServer.Instance.SendEvent($"{NetworkManager.AvatarChangedEventName}", $"{clientId},{avatarId}");

            PlayerData player = avatarFetcher.playerDataList[avatarId];
            playerItems[clientId].SetPlayerData(player.Image.texture, player.Name);
            GameManager.Instance.avatarTextures[clientId] = player.Image.texture;
            GameManager.Instance.playerNames[clientId] = player.Name;
        }
    }

    void AvatarChosenEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.AvatarChosenEventName)
        {
            SoundManager.Instance.PlayReadyPressed();
            
            int id = int.Parse(data);

            playerItems[id].SetBackgroundImage(readyTexture);
            playerItems[id].ready = true;

            CheckIfEveryoneReady();
        }
    }
    
    void AvatarNameEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.AvatarNameEventName)
        {
            int id = int.Parse(data.Split(",")[0]);
            string playerName = data.Split(",")[1];
            GameManager.Instance.playerNames[id] = playerName;
            playerItems[id].SetPlayerName(playerName);

            MyTcpServer.Instance.SendEvent(NetworkManager.AvatarNameEventName, $"{id},{playerName}");
        }
    }

    void CheckIfEveryoneReady()
    {
        int readyCount = 0;
        for (int i = 0; i < playerItems.Count; i++)
        {
            if (playerItems[i].ready == true) readyCount++;
        }

        if (readyCount == GameManager.Instance.targetPlayerCount) StartCoroutine(CheckIfEveryoneReadyIE());

        Debug.Log($"everyoneReady");
    }

    IEnumerator CheckIfEveryoneReadyIE()
    {
        yield return new WaitForSeconds(1);
        everyoneReady = true;
    }
}
