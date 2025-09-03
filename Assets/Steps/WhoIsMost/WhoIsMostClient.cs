using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WhoIsMostClient : MonoBehaviour
{
    static WhoIsMostClient _instance;
    public static WhoIsMostClient Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<WhoIsMostClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject clientPanel;

    //[SerializeField] TextMeshProUGUI questionText;
    [SerializeField] Button[] answerButtons;
    [SerializeField] Button confirmAnswerButton;
    [SerializeField] PlayerItem[] playerItems;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI answerCorrectText;

    [SerializeField] SerialToUi serialToUi;

    [SerializeField] Image chosenPlayerHighlightImage;
    int currentSelectedPlayerId = 0;

    [SerializeField] TextMeshProUGUI joystickUsageTipText;

    float timeToAnswer = 15;
    float answerStartedTime = 0f;
    bool timerActive = false;
    int playerAnsweredId = -1;
    int currentQuestionId = 0;

    int score = 0;


    void Awake()
    {
        chosenPlayerHighlightImage.gameObject.SetActive(false);
        clientPanel.SetActive(true);

        Debug.Log(answerButtons[0]);
        confirmAnswerButton.onClick.AddListener(() => ConfirmAnswerButtonPressed());

        MyTcpClient.Instance.OnEvent += DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent += ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent += DisplayScoresEvent;

        ToggleButtonsInteractable(false);
        
        joystickUsageTipText.alpha = 0f;
        joystickUsageTipText.DOFade(0.5f, 1f).SetLoops(-1, LoopType.Yoyo);
    }
    
    void Start()
    {
        if (SerialManager.Instance == null) return;

        LedSendManager.SendMinigame();
        SerialManager.Instance.OnJoystickX += OnJoystickX;

        foreach (PlayerItem playerItem in playerItems)
        {
            playerItem.scoreText.text = "";
        }
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= DisplayNextQuestionEvent;
        MyTcpClient.Instance.OnEvent -= ShowIfAnswerCorrectEvent;
        MyTcpClient.Instance.OnEvent -= DisplayScoresEvent;

        if (SerialManager.Instance == null) return;
        SerialManager.Instance.OnJoystickX -= OnJoystickX;
    }

    public void DisplayNextQuestionEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayNextWIMEventName)
        {
            answerCorrectText.gameObject.SetActive(false);

            int playerCount = int.Parse(data);
            DisplayNextQuestion(playerCount).Forget();
        }
    }

    async UniTask DisplayNextQuestion(int playerCount)
    {
        for (int i = 0; i < playerItems.Length; i++)
        {
            playerItems[i].scoreText.text = "";
        }

        playerAnsweredId = -1;

        if (GameManager.Instance.playerCount.Client1 == true)
        {
            answerButtons[0].gameObject.SetActive(true);
            playerItems[0].SetPlayerData(GameManager.Instance.avatarTextures[0], GameManager.Instance.playerNames[0]);
        }
        else
        {
            answerButtons[0].gameObject.SetActive(false);
        }

        if (GameManager.Instance.playerCount.Client2 == true)
        {
            answerButtons[1].gameObject.SetActive(true);
            playerItems[1].SetPlayerData(GameManager.Instance.avatarTextures[1], GameManager.Instance.playerNames[1]);
        }
        else
        {
            answerButtons[1].gameObject.SetActive(false);
        }
        
        if (GameManager.Instance.playerCount.Client3 == true)
        {
            answerButtons[2].gameObject.SetActive(true);
            playerItems[2].SetPlayerData(GameManager.Instance.avatarTextures[2], GameManager.Instance.playerNames[2]);
        }
        else
        {
            answerButtons[2].gameObject.SetActive(false);
        }
        
        if (GameManager.Instance.playerCount.Client4 == true)
        {
            answerButtons[3].gameObject.SetActive(true);
            playerItems[3].SetPlayerData(GameManager.Instance.avatarTextures[3], GameManager.Instance.playerNames[3]);
        }
        else
        {
            answerButtons[3].gameObject.SetActive(false);
        }

        await UniTask.NextFrame(); // for layout rebuilding
        
        RestartTimer();

        ToggleButtonsInteractable(true);
        OnJoystickX(1);
        
        LedSendManager.SendWaitingForGreenAnswer();
    }

    void AnswerPressed(int id)
    {
        LedSendManager.SendGreenAnswerGiven();

        Debug.Log("AnswerPressed " + id);
        ToggleButtonsInteractable(false);
        playerAnsweredId = id;

        if (id != -1) MyTcpClient.Instance.SendEvent($"{NetworkManager.AnswerPressedCREventName}," + GameManager.Instance.ClientId.ToString(), id.ToString());
    }

    void ShowIfAnswerCorrectEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ShowIfAnswerCorrectCREventName)
        {
            string[] dataS = data.Split("|");

            string[] winners = dataS[0].Split(",");

            int[] playersVotes = new int[4] {int.Parse(dataS[1].Split(",")[0]), int.Parse(dataS[1].Split(",")[1]), int.Parse(dataS[1].Split(",")[2]), int.Parse(dataS[1].Split(",")[3])};
            
            ShowIfAnswerCorrectAsync(winners, playersVotes).Forget();
        }
    }

    async UniTask ShowIfAnswerCorrectAsync(string[] winners, int[] playersVotes)
    {
        timerText.transform.parent.gameObject.SetActive(false);
        timerActive = false;
        ToggleButtonsInteractable(false);
        Debug.Log("ShowIfAnswerCorrectAsync() answer: " + playerAnsweredId + " Winners: " + winners);

        int savedPlayerAnsweredId = playerAnsweredId;

        answerCorrectText.gameObject.SetActive(true);

        bool isWinner = false;

        foreach(string winner in winners)
        {
            if (winner == GameManager.Instance.ClientId.ToString()) isWinner = true;
        }

        if (isWinner)
        {
            answerCorrectText.text = $"{LocalizationManager.Instance.Data.Correct}! +10 {LocalizationManager.Instance.Data.Points}";
            LedSendManager.SendAnswerCorrect();
            GameManager.Instance.Score += 10;
        }
        else if (savedPlayerAnsweredId == -1)
        {
            answerCorrectText.text = $"{LocalizationManager.Instance.Data.NoAnswer}! +0 {LocalizationManager.Instance.Data.Points}";
            LedSendManager.SendAnswerGiven();
        }
        else
        {
            answerCorrectText.text = $"{LocalizationManager.Instance.Data.Wrong}! +0 {LocalizationManager.Instance.Data.Points}";
            LedSendManager.SendAnswerWrong();
        }

        for (int i = 0; i < playersVotes.Length; i++)
        {
            playerItems[i].scoreText.text = playersVotes[i].ToString();
        }

        currentQuestionId++;
        currentSelectedPlayerId = 0;
        joystickUsageTipText.gameObject.SetActive(false);
    }

    public void DisplayScoresEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.DisplayScoresCREventName)
        {
            /*
            int topPlayerId = int.Parse(data);
            scorePanel.SetActive(true);
            scorePlayerItem.SetPlayerAvatar(GameManager.Instance.avatarTexture);
            scorePlayerItem.crownImage.gameObject.SetActive(topPlayerId == GameManager.Instance.ClientId);
            scorePlayerItem.scoreText.text = $"{GameManager.Instance.Score} (+{score})";
            */
        }
    }

    void Update()
    {
        if (timerActive)
        {
            timerText.text = (timeToAnswer - (Time.time - answerStartedTime)).ToString("f0");

            if (timeToAnswer - (Time.time - answerStartedTime) < 0f)
            {
                if (playerAnsweredId == -1) AnswerPressed(-1);
                timerActive = false;
                timerText.transform.parent.gameObject.SetActive(false);
            }
        }

        #if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.RightArrow)) OnJoystickX(1);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) OnJoystickX(-1);
        #endif
    }

    void ToggleButtonsInteractable(bool interactable)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = interactable;
        }
        
        if (interactable) confirmAnswerButton.gameObject.SetActive(true);
    }

    void RestartTimer()
    {
        answerStartedTime = Time.time;
        timerText.text = timeToAnswer.ToString("f0");
        timerActive = true;
        timerText.transform.parent.gameObject.SetActive(true);
    }

    void OnJoystickX(int value)
    {
        if (answerButtons[0].interactable == false) return;

        bool[] playersPresent = new bool[4];
        playersPresent[0] = GameManager.Instance.playerCount.Client1;
        playersPresent[1] = GameManager.Instance.playerCount.Client2;
        playersPresent[2] = GameManager.Instance.playerCount.Client3;
        playersPresent[3] = GameManager.Instance.playerCount.Client4;

        int direction = Mathf.Clamp(value, -1, 1);
        int newId = currentSelectedPlayerId;

        // Check all 4 players in the direction (wrapping around)
        for (int i = 0; i < 4; i++)
        {
            newId = (newId + direction + 4) % 4; // Ensure positive wrap-around
            if (playersPresent[newId])
            {
                currentSelectedPlayerId = newId;
                HighlightPlayer(currentSelectedPlayerId);
                return;
            }
        }
    }

    void HighlightPlayer(int targetId)
    {
        chosenPlayerHighlightImage.gameObject.SetActive(true);
        chosenPlayerHighlightImage.transform.position = answerButtons[targetId].transform.position;
        chosenPlayerHighlightImage.color = Color.gray;
    }

    void ConfirmAnswerButtonPressed()
    {
        if (confirmAnswerButton.gameObject.activeSelf == false) return;

        if (chosenPlayerHighlightImage.gameObject.activeSelf == true && answerButtons[currentSelectedPlayerId].interactable == true)
        {
            AnswerPressed(currentSelectedPlayerId);
            chosenPlayerHighlightImage.color = Color.white;
            confirmAnswerButton.gameObject.SetActive(false);
        }
    }
}
