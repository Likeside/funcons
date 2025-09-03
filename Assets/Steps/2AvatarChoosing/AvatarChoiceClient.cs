using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvatarChoiceClient : MonoBehaviour
{
    static AvatarChoiceClient _instance;
    public static AvatarChoiceClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<AvatarChoiceClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject clientPanel;
    [SerializeField] PlayerItem playerItem;

    [SerializeField] AvatarFetcher avatarFetcher;

    [SerializeField] Button readyButton;
    [SerializeField] Sprite readySprite;

    Texture2D chosenAvatarTexture;
    public string chosenPlayerName;
    
    [SerializeField] CanvasGroup greetingsCG;
    [SerializeField] TextMeshProUGUI greetingsText;

    [SerializeField] List<GameObject> disableOnReady;

    void Awake()
    {
        LedSendManager.SendWaitingForAnswer();
        
        clientPanel.SetActive(true);
        readyButton.onClick.AddListener(() => ReadyPressed());
        readyButton.interactable = false;

        MyTcpClient.Instance.OnEvent += AvatarChosenEvent;
        MyTcpClient.Instance.OnEvent += AvatarNameEvent;
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= AvatarChosenEvent;
        MyTcpClient.Instance.OnEvent -= AvatarNameEvent;
    }

    void AvatarChosenEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.AvatarChangedEventName)
        {
            string[] dataArray = data.Split(",");
            int clientId = int.Parse(dataArray[0]);
            int avatarId = int.Parse(dataArray[1]);

            if (clientId == GameManager.Instance.ClientId)
            {
                StartCoroutine(AvatarChosenIE(avatarId));
                StartCoroutine(DifferentPlayerAvatarChosenIE(clientId, avatarId)); // TODO make prettier
            }
            else
            {
                StartCoroutine(DifferentPlayerAvatarChosenIE(clientId, avatarId));
            }
        }
    }

    void AvatarNameEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.AvatarNameEventName)
        {
            string[] dataArray = data.Split(",");
            int clientId = int.Parse(dataArray[0]);
            string playerName = dataArray[1];

            GameManager.Instance.playerNames[clientId] = playerName;
        }
    }

    IEnumerator AvatarChosenIE(int avatarId)
    {
        while (avatarFetcher.FetchingComplete == false)
        {
            yield return null;
        }

        PlayerData playerData = avatarFetcher.playerDataList[avatarId];
        playerItem.SetPlayerData(playerData.Image.texture, playerData.Name);
        
        chosenAvatarTexture = playerData.Image.texture;
        chosenPlayerName = playerData.Name;

        readyButton.interactable = true;
    }

    IEnumerator DifferentPlayerAvatarChosenIE(int clientId, int avatarId)
    {
        Debug.Log("DifferentPlayerAvatarChosenIE " + clientId + " " + avatarId);
        while (avatarFetcher.FetchingComplete == false)
        {
            yield return null;
        }

        PlayerData player = avatarFetcher.playerDataList[avatarId];
        GameManager.Instance.avatarTextures[clientId] = player.Image.texture;
        GameManager.Instance.playerNames[clientId] = player.Name;
    }

    void ReadyPressed()
    {
        foreach (GameObject gameObject in disableOnReady)
        {
            gameObject.SetActive(false);
        }
        
        playerItem.GetComponent<Image>().sprite = readySprite;
        
        GameManager.Instance.avatarTexture = chosenAvatarTexture;
        GameManager.Instance.playerName = chosenPlayerName;

        MyTcpClient.Instance.SendEvent(NetworkManager.AvatarNameEventName, $"{GameManager.Instance.ClientId},{chosenPlayerName}");
        MyTcpClient.Instance.SendEvent(NetworkManager.AvatarChosenEventName, GameManager.Instance.ClientId.ToString());
    }
}
