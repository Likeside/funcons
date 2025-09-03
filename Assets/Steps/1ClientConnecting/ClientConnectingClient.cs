using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClientConnectingClient : MonoBehaviour
{
    static ClientConnectingClient _instance;
    public static ClientConnectingClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ClientConnectingClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] TextMeshProUGUI idText;
    [SerializeField] Image playerAvatarImage;

    [SerializeField] GameObject clientConnectingClientPanelGO;
    [SerializeField] Sprite checkmarkTexture;
    [SerializeField] Button readyButton;

    void Start()
    {
        clientConnectingClientPanelGO.SetActive(true);
        StartCoroutine(WaitUpdateForIdIE());
        readyButton.onClick.AddListener(() => ReadyPressed());
    }

    IEnumerator WaitUpdateForIdIE()
    {
        while (GameManager.Instance.ClientId == -1)
        {
            yield return null;
        }

        idText.text = (GameManager.Instance.ClientId+1).ToString();

        ReadyPressed();
    }

    public void ReadyPressed()
    {
        playerAvatarImage.sprite = checkmarkTexture;
        MyTcpClient.Instance.SendEvent(NetworkManager.ClientReadyEventName, GameManager.Instance.ClientId.ToString());
    }
}
