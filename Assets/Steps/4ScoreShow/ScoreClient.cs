using System.Collections;
using System.Collections.Generic;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreClient : MonoBehaviour
{
    static ScoreClient _instance;
    public static ScoreClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ScoreClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject clientPanelGo;
    [SerializeField] PlayerItem playerItem;
    [SerializeField] Button confirmButton;

    [SerializeField] GameObject confettiParticleS;

    void Start()
    {
        confirmButton.onClick.AddListener(() => ReadyPressed());

        LedSendManager.SendScoreDisplay();
        
        clientPanelGo.SetActive(true); 
        Debug.Log(GameManager.Instance.avatarTexture);
        Debug.Log(GameManager.Instance.playerName);
        playerItem.SetPlayerData(GameManager.Instance.avatarTexture, GameManager.Instance.playerName);
        
        GameManager gameManager = GameManager.Instance;
        if (gameManager.Score < 0) gameManager.Score = 0;
        MyTcpClient.Instance.SendEvent(NetworkManager.SendScoreEventName, $"{gameManager.ClientId},{gameManager.Score},{gameManager.Stars},{gameManager.Hearts}");
        playerItem.scoreText.text = gameManager.Score.ToString();
        playerItem.starsText.text = gameManager.Stars.ToString();
        playerItem.heartsText.text = gameManager.Hearts.ToString();

        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.DisplayingScores7)
        {
            confirmButton.gameObject.SetActive(false);
            confettiParticleS.SetActive(true);
        }
    }
    
    public void DisplayFinishedGame()
    {
        
    }

    public void ReadyPressed()
    {
        confirmButton.interactable = false;
        confirmButton.gameObject.SetActive(false);
        MyTcpClient.Instance.SendEvent(NetworkManager.ScoresReadyEventName, GameManager.Instance.ClientId.ToString());
        LedSendManager.SendGreenAnswerGiven();
    }
}
