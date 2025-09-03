using System;
using Netly.Abstract;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Linq;
using System.Collections;
using Unity.Multiplayer.Playmode;
using Netly;
using UnityEngine.UI;
using System.Runtime.ExceptionServices;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    [Header("Global settings")]
    [SerializeField] Sprite quizBgSprite;
    public int maxPlayerCount = 8;

    [Header("Values")]
    public string ServerIpInputValue;

    public bool IsServer;
    public bool IsClient;
    public int ClientId;
    public string locale;
    public int Score;
    public int Stars;
    public int Hearts;
    /// <summary> True = correct answer, False = wrong </summary>
    public List<bool> AnswerHistory;

    public PlayerCount playerCount;
    public SystemSettings systemSettings;

    [Header("Client")]
    public Texture2D avatarTexture;
    public string playerName;
    public bool inEditorStart; // this is for waiting for the button to start the client
    bool roundIntroductionEnded = false;
    bool fadeOutLoadingScreen = false;

    [Header("Server")]
    public Texture2D[] avatarTextures = new Texture2D[5];
    public string[] playerNames = new string[8];
    public int[] correctAnswerCount = new int[8];
    public int[] wrongAnswerCount = new int[8];
    public List<float> correctAnswerTime1 = new();
    public List<float> correctAnswerTime2 = new();
    public List<float> correctAnswerTime3 = new();
    public List<float> correctAnswerTime4 = new();
    public List<float> correctAnswerTime5 = new();
    public List<float> correctAnswerTime6 = new();
    public List<float> correctAnswerTime7 = new();
    public List<float> correctAnswerTime8 = new();
    public int[] minigameWinsAmount = new int[8];

    [SerializeField] MyTcpServer myTcpServer;
    [SerializeField] MyTcpClient myTcpClient;

    public enum GameStep
    {
        Idle, Connecting, AvatarChoosing,
        DisplayingScores, Tutorial,
        Round1, DisplayingScores1,
        Round2, DisplayingScores2,
        Minigame1,
        Round3, DisplayingScores3,
        Round4, DisplayingScores4,
        Minigame2,
        Round5, DisplayingScores5,
        Round6, DisplayingScores6,
        Minigame3,
        Round7, DisplayingScores7
    }
    public GameStep CurrentGameStep;
    public GameSettings gameSettings;

    public Action<int> OnIdAcquired;

    public GameObject loadingGo;

    GameSetting gameSetting;
    public List<MiniGameData> miniGameDatas;
    public List<PassTheBombQuestion> passTheBombQuestions;
    public List<string> whoIsMostQuestions;
    public QuizData chosenQuiestionSet;
    public List<Fant> fants;

    [SerializeField] GameObject fetchingProggressGo;

    [SerializeField] List<GameObject> objectsForSetup;

    [SerializeField] float loadingOutTime = 0.5f;

    [SerializeField] bool skipToStepInEditor;
    [SerializeField] GameStep stepToSkipTo;

    public int targetPlayerCount;

    public bool fetchingComplete = false;

    [SerializeField] GameObject loadingLogo;

    [SerializeField] string spotCalibSceneName;

    [SerializeField] GameObject ClientIdButtonsPanel;
    [SerializeField] Button[] ClientIdButtons;

    [SerializeField] bool serverSendHttpClientRestart = false;

    [SerializeField] CanvasGroup loadingIndicatorCG;

    public class WronglyAnsweredQuestion
    {
        public int roundNum;
        public int inRoundQuestionId;
        private int currentQuestionId;

        public WronglyAnsweredQuestion(int roundNum, int currentQuestionId)
        {
            this.roundNum = roundNum;
            this.currentQuestionId = currentQuestionId;
        }
    }
    public List<WronglyAnsweredQuestion> wronglyAnsweredQuestions = new();

    [SerializeField] bool sendLogsFromEditor;

    [Header("IP Inputs")]
    [SerializeField] TMP_InputField serverIpInput;
    [SerializeField] TMP_InputField screenIpInput;
    [SerializeField] string serverIpOverride;
    [SerializeField] string screenIpOverride;
    [SerializeField] GameObject clientConnectingClientPanelGO;

    [Header("Sound")]
    [SerializeField] AudioClip roundStartClip;
    [Header("-1 = no override")]
    [SerializeField] int serverOverrideMusicVolume;
    [SerializeField] int serverOverrideSoundVolume;
    [SerializeField] int serverOverrideVoiceoverVolume;

    [Header("Lights")]
    public List<string> lightIps;
    public int arduinoPort = 4444;
    public bool SendUdpFromEditor = false;

    [Header("MiniGames")]
    public bool EnableFlappyBird = true;

    public void SpotCalibScene()
    {
        SceneManager.LoadScene(spotCalibSceneName);
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (PlayerPrefs.HasKey("UseIpOverrides"))
        {
            if (PlayerPrefs.HasKey("serverIpOverride"))
                serverIpInput.text = PlayerPrefs.GetString("serverIpOverride");
            else
                serverIpInput.text = serverIpOverride;

            if (PlayerPrefs.HasKey("screenIpOverride"))
                screenIpInput.text = PlayerPrefs.GetString("screenIpOverride");
            else
                screenIpInput.text = screenIpOverride;
        }

        loadingIndicatorCG.alpha = 0f;
        loadingIndicatorCG.DOFade(1f, 0.5f).SetLoops(-1, LoopType.Yoyo);

        LogSender.SetupExceptionHandling(sendLogsFromEditor);
    }

    public static List<string> GetLocalIPAddress()
    {
        List<string> IPs = new();
        try
        {
            // Get the list of all network interfaces
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                // Use IPv4 addresses only and skip loopback addresses
                if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                {
                    IPs.Add(ip.ToString());
                }
            }
            return IPs;
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Failed to get local IP: " + ex.Message);
            return null;
        }
    }

    void Start()
    {
#if !UNITY_EDITOR
            StartCoroutine(StartIE());
#else
        string[] mppmTag = CurrentPlayer.ReadOnlyTags();
        if (mppmTag.Contains("Server"))
        {
            StartCoroutine(StartEditorIE(false));
        }
        else if (mppmTag.Contains("Client"))
        {
            StartCoroutine(StartEditorIE(true));
        }
#endif
    }

    IEnumerator StartIE()
    {
        yield return new WaitForSeconds(2f);

        if (PlayerPrefs.HasKey("MachineRole1"))
        {
            string role = PlayerPrefs.GetString("MachineRole1");
            Debug.Log("Has role key " + role);

            if (role == "Server") StartAsServer();

#if UNITY_EDITOR
            yield return new WaitForSeconds(15);
#endif
            if (role == "Client") StartAsClient();

            if (role != "Server" && role != "Client")
            {
                Debug.Log("Invalid role key: " + role);
                role = "Client";
                StartAsClient();
                SetClientRole();
            }
        }
        else
        {
            Debug.Log("Has no role key");
            loadingLogo.SetActive(false);
        }
    }

    IEnumerator StartEditorIE(bool asClient)
    {
        yield return new WaitForSeconds(2f);

        if (!asClient) StartAsServer();
        else
        {
            while (inEditorStart == false) yield return null; // waiting for the ui button click to start the client in editor
            StartAsClient();
        }
    }

    public void InEditorStartReady()
    {
        inEditorStart = true;
    }

    public async void StartAsServer()
    {
        Debug.Log("Starting as server");

        clientConnectingClientPanelGO.SetActive(false);
        ServerIpInputValue = serverIpInput.text;

#if UNITY_EDITOR
        //if (serverSendHttpClientRestart)
#endif

        PlayerPrefs.SetString("MachineRole1", "Server");
        ApiUrls.ServerUrl = $"http://{ServerIpInputValue}:1337";

        IsServer = true;
        myTcpServer.gameObject.SetActive(true);
        MusicManager.Instance.gameObject.SetActive(true);
        MusicManager.Instance.Play();

        playerCount = await PlayerCountFetcher.GetPlayerCountAsync();
        targetPlayerCount = playerCount.count;

        systemSettings = await SystemSettingsFetcher.GetSystemSettingsAsync();

        string baseIp = ServerIpInputValue.Substring(0, ServerIpInputValue.LastIndexOf('.') + 1);
        lightIps = systemSettings.WallLightIps.Split(',')
            .Select(value => baseIp + value.Trim()).ToList();
        lightIps.Add($"{baseIp}{systemSettings.HeadLightIp}");

        if (playerCount.ClientType == ClientType.Orange)
        {
            Destroy(SerialManager.Instance.gameObject);
        }
        else
            SerialManager.Instance.gameObject.SetActive(true);

        UdpSender.SendUdpToSpotAsync("light=0").Forget();
        UdpSender.SendUdpToLightsAsync("light=0").Forget();

        FetchSettingsAndQuestions(false).Forget();

        UdpSender.SendUdpToLightsAsync("light=1").Forget();
    }

    public void SetClientRole()
    {
        PlayerPrefs.SetString("MachineRole1", "Client");
    }

    public async void StartAsClient()
    {
        Debug.Log("Starting as client");
        clientConnectingClientPanelGO.gameObject.SetActive(false);

        ServerIpInputValue = serverIpInput.text;

        ApiUrls.ServerUrl = $"http://{ServerIpInputValue}:1337";

#if UNITY_EDITOR
        string[] mppmTag = CurrentPlayer.ReadOnlyTags();
        if (mppmTag.Contains("ID0")) ClientId = 0;
        else if (mppmTag.Contains("ID1")) ClientId = 1;
        else if (mppmTag.Contains("ID2")) ClientId = 2;
        else if (mppmTag.Contains("ID3")) ClientId = 3;
        else if (mppmTag.Contains("ID4")) ClientId = 4;
        else return;
#else
            ClientId = PlayerPrefs.GetInt("ClientId", -1);
            Debug.Log("ClientId " + ClientId);
            if (ClientId == -1)
            {
                loadingLogo.SetActive(false);
                ClientIdButtonsPanel.SetActive(true);
                ClientIdButtons[0].onClick.AddListener(() => SetClientId(0));
                ClientIdButtons[1].onClick.AddListener(() => SetClientId(1));
                ClientIdButtons[2].onClick.AddListener(() => SetClientId(2));
                ClientIdButtons[3].onClick.AddListener(() => SetClientId(3));
                ClientIdButtons[4].onClick.AddListener(() => SetClientId(4));
                return;
            }
#endif

        IsClient = true;

        playerCount = await PlayerCountFetcher.GetPlayerCountAsync();
        targetPlayerCount = playerCount.count;

        systemSettings = await SystemSettingsFetcher.GetSystemSettingsAsync();

        string baseIp = ServerIpInputValue.Substring(0, ServerIpInputValue.LastIndexOf('.') + 1);
        lightIps = systemSettings.WallLightIps.Split(',')
            .Select(value => baseIp + value.Trim()).ToList();
        lightIps.Add($"{baseIp}{systemSettings.HeadLightIp}");

        if (ClientId >= 0 && playerCount.Clients[ClientId] == false)
        {
            Debug.LogWarning("Client is not enabled in API");
            return;
        }

        myTcpClient.gameObject.SetActive(true);
        myTcpClient.Init();
        myTcpClient.OnEvent += ChangeGameStepEvent;
        myTcpClient.OnEvent += RoundIntroductionEndedEvent;
        myTcpClient.OnEvent += FadeOutLoadingScreenEvent;

        FetchSettingsAndQuestions(true).Forget();
    }

    public void SetClientId(int newId)
    {
        PlayerPrefs.SetInt("ClientId", newId);
        Destroy(gameObject);
        SceneManager.LoadScene(0);
    }

    public async UniTask FetchSettingsAndQuestions(bool asClient)
    {
        fetchingProggressGo.SetActive(true);

        while (true)
        {
            await UniTask.Delay(1000);

            if (Application.isPlaying == false) return;

            try
            {
                Debug.Log("Trying to get settings");
                gameSettings = await GameSettingFetcher.GetGameSettingsAsync();
                if (gameSettings != null)
                    break;
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }

        gameSetting = gameSettings.data;
        locale = gameSetting.Language;
        RTLLanguageManager.Instance.ToggleRTL(locale == "he"); // hebrew is RTL

        LocalizationManager.Instance.LoadLocalization();

        Debug.Log("Trying to get PassTheBombQuestions");
        passTheBombQuestions = await PassTheBombFetcher.FetchPassTheBombAsync();
        whoIsMostQuestions = await WhoIsMostFetcher.FetchWhoIsMostAsync();
        miniGameDatas = await MiniGameFetcher.FetchGamesAsync();

#if UNITY_EDITOR
        if (serverOverrideMusicVolume >= 0 && serverOverrideMusicVolume < 101) MusicManager.Instance.SetMusicVolume(serverOverrideMusicVolume, startingSave: true);
        if (serverOverrideSoundVolume >= 0 && serverOverrideSoundVolume < 101) SoundManager.Instance.SetSoundVolume(serverOverrideSoundVolume);
        if (serverOverrideVoiceoverVolume >= 0 && serverOverrideVoiceoverVolume < 101) SoundManager.Instance.SetVoiceoverVolume(serverOverrideVoiceoverVolume);
#else
            MusicManager.Instance.SetMusicVolume(gameSetting.MusicVolume, startingSave: true);
            SoundManager.Instance.SetSoundVolume(gameSetting.SoundVolume);
            SoundManager.Instance.SetVoiceoverVolume(gameSetting.VoiceoverVolume);
#endif

        if (IsClient)
        {
            SerialManager.Instance.gameObject.SetActive(true);
            SerialToUi.Instance.gameObject.SetActive(true);
        }

        if (gameSetting.EnableSpotLightCalibration == true && IsClient)
        {
            SpotCalibScene();
            return;
        }

        chosenQuiestionSet = await QuestionSetFetcher.GetOneQuizDataAsync(gameSetting.Question_Set.documentId, asClient);


        if (IsServer) fants = await FantFetcher.FetchFantsAsync();

        if (fetchingProggressGo != null) fetchingProggressGo.SetActive(false);
        fetchingComplete = true;

        if (IsServer) for (int i = 1; i < maxPlayerCount + 1; i++) ScoreFetcher.SendScoreAsync(i, 0).Forget(); // reset api scores

        loadingIndicatorCG.DOKill();
        loadingIndicatorCG.DOFade(IsServer ? 1f : 0f, 0.25f);


        if (IsServer)
        {
            ChangeGameStep(GameStep.Connecting);
            InitCurrentGameStep();

            if (playerCount.ClientType == ClientType.Orange)
            {
                SimpleHttpRequest.GetRequestAsync($"http://{ServerIpInputValue}:5000/hard_restart", 10000).Forget();
            }
            else if (playerCount.ClientType == ClientType.Raspberry)
            {
                for (int i = 0; i < playerCount.Clients.Length; i++)
                {
                    if (playerCount.Clients[i] == true)
                    {
                        DateTime now = DateTime.Now;
                        string formattedDateTime = now.ToString("yyyy-MM-dd-HH-mm-ss");
                        SSHManager.ExecuteCommand($"nohup ~/Downloads/restart.sh > /home/user/restart_log_{formattedDateTime}.txt &", playerCount.ClientIps[i]);
                    }
                }
            }

            //myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Connecting).ToString());
        }
    }

    void ChangeGameStepEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.ChangeStepEventName)
        {
            ChangeGameStep((GameStep)int.Parse(data));
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("OnSceneLoaded: " + scene.name);
        InitCurrentGameStep();
    }

    IEnumerator ChangeToConnectingClientIE()
    {
        while (fetchingComplete == false)
            yield return null;

        InitCurrentGameStep();
    }

    public void ChangeGameStep(GameStep newGameStep)
    {
        Debug.Log("ChangeGameStep " + newGameStep);
        LedSendManager.SendRoundStart();
        // Загрузка нового шага
        GameStep prevGameStep = CurrentGameStep;
        CurrentGameStep = newGameStep;

        switch (CurrentGameStep)
        {
            case GameStep.Connecting:
                if (IsClient)
                    StartCoroutine(ChangeToConnectingClientIE());
                break;
            case GameStep.AvatarChoosing:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("AvatarChoosing"));
                break;

            case GameStep.DisplayingScores:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Tutorial:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendTutorialStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("Tutorial"));
                break;

            case GameStep.Round1:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores1:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Round2:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores2:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Minigame1:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=5").Forget();
                if (IsClient) LedSendManager.SendBoss();
                LoadingOut.Instance.gameObject.SetActive(true);

                if (playerCount.ClientType == ClientType.Raspberry)
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGColorRushLauncher"));
                }
                else
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGColorRush"));
                }
                break;

            case GameStep.Round3:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores3:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Round4:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores4:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Minigame2:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=5").Forget();
                if (IsClient) LedSendManager.SendBoss();
                LoadingOut.Instance.gameObject.SetActive(true);

                if (playerCount.ClientType == ClientType.Raspberry)
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGBombRushLauncher"));
                }
                else
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGPassTheBomb"));
                }
                break;

            case GameStep.Round5:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores5:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Round6:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.Minigame3:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=5").Forget();
                LoadingOut.Instance.gameObject.SetActive(true);
                if (IsClient) LedSendManager.SendBoss();

                if (playerCount.ClientType == ClientType.Raspberry)
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGFlappyBirdLauncher"));
                }
                else
                {
                    LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("MiniGPassTheBomb"));
                }
                break;

            case GameStep.DisplayingScores6:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;

            case GameStep.Round7:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("SimpleQuestions"));
                break;

            case GameStep.DisplayingScores7:
                if (IsServer) UdpSender.SendUdpToLightsAsync("light=3").Forget();
                if (IsClient) LedSendManager.SendRoundStart();
                LoadingOut.Instance.gameObject.SetActive(true);
                LoadingOut.Instance.canvasGroup.DOFade(1f, loadingOutTime).OnComplete(() => SceneManager.LoadScene("DisplayingScores"));
                break;
        }
    }

    void RoundIntroductionEndedEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.RoundIntroductionEnded)
        {
            roundIntroductionEnded = true;
        }
    }

    void FadeOutLoadingScreenEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.FadeOutLoadingScreen)
        {
            fadeOutLoadingScreen = true;
        }
    }

    async void InitCurrentGameStep()
    {
        fadeOutLoadingScreen = false;
        roundIntroductionEnded = false;

        // Настройки нового шага
        switch (CurrentGameStep)
        {
            case GameStep.Connecting:
                if (IsServer)
                {
                    ClientConnectingManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    ClientConnectingClient.Instance.gameObject.SetActive(true);
                }
                break;

            case GameStep.AvatarChoosing:
                if (IsServer)
                {
                    AvatarChoiceManager.Instance.gameObject.SetActive(true);
                    if (chosenQuiestionSet.GreetingsAudio != null)
                        if (chosenQuiestionSet.GreetingsAudio.audioClip != null)
                            await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.GreetingsAudio.audioClip);
                    myTcpServer.SendEvent(NetworkManager.FadeOutLoadingScreen, "1");
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    AvatarChoiceClient.Instance.gameObject.SetActive(true);
                    if (chosenQuiestionSet.GreetingsAudio != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    KeyboardForName.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    UdpSender.SendUdpToLightsAsync("light=4").Forget();
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LedSendManager.SendScoreDisplay();
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Tutorial:
                if (IsServer)
                {
                    if (chosenQuiestionSet.TutorialVoiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.TutorialVoiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.FadeOutLoadingScreen, "1");
                    LoadingScreen.InstanceOnScene.FadeOut();
                    TutorialManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.TutorialVoiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                    TutorialClient.Instance.gameObject.SetActive(true);
                    LedSendManager.SendTutorialStart();
                }
                break;

            case GameStep.Round1:
                if (IsServer)
                {
                    if (chosenQuiestionSet.Round1Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round1Voiceover.audioClip);

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round1Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round1Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores1:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Round2:
                if (IsServer)
                {
                    if (chosenQuiestionSet.Round2Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round2Voiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round2Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round2Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores2:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Minigame1:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        ColorRushLauncherManager.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        ColorRushManager.Instance.gameObject.SetActive(true);
                    }
                }
                else if (IsClient)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        ColorRushLauncherClient.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        ColorRushClient.Instance.gameObject.SetActive(true);
                    }
                }
                break;

            case GameStep.Round3:
                if (IsServer)
                {
                    MusicManager.Instance.PlayMainMusic();
                    if (chosenQuiestionSet.Round3Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round3Voiceover.audioClip);

                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");
                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round3Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round3Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores3:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Round4:
                if (IsServer)
                {
                    MusicManager.Instance.PlayMainMusic();
                    if (chosenQuiestionSet.Round4Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round4Voiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round4Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round4Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores4:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Minigame2:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        MiniGLauncherManager.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassTheBombManager.Instance.gameObject.SetActive(true);
                    }
                }
                else if (IsClient)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        MiniGLauncherClient.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassTheBombClient.Instance.gameObject.SetActive(true);
                    }
                }
                break;

            case GameStep.Round5:
                if (IsServer)
                {
                    MusicManager.Instance.PlayMainMusic();
                    if (chosenQuiestionSet.Round5Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round5Voiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round5Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round5Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores5:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Round6:
                if (IsServer)
                {
                    if (chosenQuiestionSet.Round6Voiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.Round6Voiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.Round6Voiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.Round6Voiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores6:
                if (IsServer)
                {
                    ScoreManager.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                else if (IsClient)
                {
                    ScoreClient.Instance.gameObject.SetActive(true);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.Minigame3:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        FlappyBirdManager.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassTheBombManager.Instance.gameObject.SetActive(true);
                    }
                }
                else if (IsClient)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        FlappyBirdClientManager.Instance.gameObject.SetActive(true);
                    }
                    else
                    {
                        PassTheBombClient.Instance.gameObject.SetActive(true);
                    }
                }
                break;

            case GameStep.Round7:
                if (IsServer)
                {
                    MusicManager.Instance.PlayBossMusic();
                    if (chosenQuiestionSet.RoundBossVoiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.RoundBossVoiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.RoundIntroductionEnded, "1");

                    SimpleQuestionsManager.Instance.gameObject.SetActive(true);
                }
                else if (IsClient)
                {
                    if (chosenQuiestionSet.RoundBossVoiceover != null)
                        while (roundIntroductionEnded == false) await Task.Delay(100);
                    SimpleQuestionsClient.Instance.gameObject.SetActive(true);

                    if (chosenQuiestionSet.RoundBossVoiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                }
                break;

            case GameStep.DisplayingScores7:
                if (IsServer)
                {
                    LoadingScreen.InstanceOnScene.SetSprite(quizBgSprite);
                    LoadingScreen.InstanceOnScene.DoWhite();
                    if (chosenQuiestionSet.AwardsVoiceover != null)
                        await SoundManager.Instance.PlayPhraseAndWait(chosenQuiestionSet.AwardsVoiceover.audioClip);
                    myTcpServer.SendEvent(NetworkManager.FadeOutLoadingScreen, "1");
                    LoadingScreen.InstanceOnScene.FadeOut();
                    ScoreManager.Instance.gameObject.SetActive(true);
                    ScoreManager.Instance.DisplayFinishedGame();
                    MusicManager.Instance.PlayVictoryMusic();
                }
                else if (IsClient)
                {
                    LoadingScreen.InstanceOnScene.SetSprite(quizBgSprite);
                    LoadingScreen.InstanceOnScene.DoWhite();
                    if (chosenQuiestionSet.AwardsVoiceover != null)
                        while (fadeOutLoadingScreen == false) await Task.Delay(100);
                    LoadingScreen.InstanceOnScene.FadeOut();
                    ScoreClient.Instance.gameObject.SetActive(true);
                    ScoreClient.Instance.DisplayFinishedGame();
                }
                break;
        }
    }

    void Update()
    {
        // Проверяем условия перехода на следующий шаг
        switch (CurrentGameStep)
        {
            case GameStep.Connecting:
                if (IsServer)
                {
                    if (ClientConnectingManager.Instance != null)
                        if (ClientConnectingManager.Instance.everyoneReady == true && myTcpServer.clients.Count == targetPlayerCount)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.AvatarChoosing).ToString());
                            ChangeGameStep(GameStep.AvatarChoosing);
                        }
                }
                break;

            case GameStep.AvatarChoosing:
                if (IsServer)
                {
                    if (AvatarChoiceManager.Instance != null)
                        if (AvatarChoiceManager.Instance.everyoneReady == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores).ToString());
                            ChangeGameStep(GameStep.DisplayingScores);
                        }
                }
                break;

            case GameStep.DisplayingScores:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                    if (ScoreManager.Instance.scoresDisplayed == true)
                    {
#if UNITY_EDITOR
                        if (skipToStepInEditor)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)stepToSkipTo).ToString());
                            ChangeGameStep(stepToSkipTo);
                            break;
                        }
#endif

                        myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Tutorial).ToString());
                        ChangeGameStep(GameStep.Tutorial);
                    }
                }
                break;

            case GameStep.Tutorial:
                if (IsServer)
                {
                    if (TutorialManager.Instance != null)
                        if (TutorialManager.Instance.everyoneReady == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round1).ToString());
                            ChangeGameStep(GameStep.Round1);
                        }
                }
                break;

            case GameStep.Round1:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores1).ToString());
                            ChangeGameStep(GameStep.DisplayingScores1);
                        }
                }
                break;

            case GameStep.DisplayingScores1:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round2).ToString());
                            ChangeGameStep(GameStep.Round2);
                        }
                }
                break;

            case GameStep.Round2:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores2).ToString());
                            ChangeGameStep(GameStep.DisplayingScores2);
                        }
                }
                break;

            case GameStep.DisplayingScores2:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            if (gameSetting.PlayMinigames == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Minigame1).ToString());
                                ChangeGameStep(GameStep.Minigame1);
                            }
                            else
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round3).ToString());
                                ChangeGameStep(GameStep.Round3);
                            }
                        }
                }
                break;

            case GameStep.Minigame1:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        if (ColorRushLauncherManager.Instance != null)
                            if (ColorRushLauncherManager.Instance.miniGamePlayed == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round3).ToString());
                                ChangeGameStep(GameStep.Round3);
                            }
                    }
                    else
                    {
                        if (ColorRushManager.Instance != null)
                            if (ColorRushManager.Instance.roundComplete == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round3).ToString());
                                ChangeGameStep(GameStep.Round3);
                            }
                    }
                }
                break;

            case GameStep.Round3:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores3).ToString());
                            ChangeGameStep(GameStep.DisplayingScores3);
                        }
                }
                break;

            case GameStep.DisplayingScores3:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round4).ToString());
                            ChangeGameStep(GameStep.Round4);
                        }
                }
                break;

            case GameStep.Round4:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores4).ToString());
                            ChangeGameStep(GameStep.DisplayingScores4);
                        }
                }
                break;

            case GameStep.DisplayingScores4:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            if (gameSetting.PlayMinigames == true)
                            {
                                GameStep newGamestep = GameStep.Minigame2;
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)newGamestep).ToString());
                                ChangeGameStep(newGamestep);
                            }
                            else
                            {
                                GameStep newGamestep = GameStep.Round5;
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)newGamestep).ToString());
                                ChangeGameStep(newGamestep);
                            }
                        }
                }
                break;

            case GameStep.Minigame2:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        if (MiniGLauncherManager.Instance != null)
                            if (MiniGLauncherManager.Instance.miniGamePlayed == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round5).ToString());
                                ChangeGameStep(GameStep.Round5);
                            }
                    }
                    else
                    {
                        if (PassTheBombManager.Instance != null)
                            if (PassTheBombManager.Instance.roundComplete == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round5).ToString());
                                ChangeGameStep(GameStep.Round5);
                            }
                    }
                }
                break;

            case GameStep.Round5:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores5).ToString());
                            ChangeGameStep(GameStep.DisplayingScores5);
                        }
                }
                break;

            case GameStep.DisplayingScores5:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round6).ToString());
                            ChangeGameStep(GameStep.Round6);
                        }
                }
                break;

            case GameStep.Round6:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores6).ToString());
                            ChangeGameStep(GameStep.DisplayingScores6);
                        }
                }
                break;

            case GameStep.DisplayingScores6:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                    {
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round7).ToString());
                            ChangeGameStep(GameStep.Round7);
                        }
                    }
                }
                break;

            case GameStep.Minigame3:
                if (IsServer)
                {
                    if (playerCount.ClientType == ClientType.Raspberry)
                    {
                        if (FlappyBirdManager.Instance != null)
                            if (FlappyBirdManager.Instance.miniGamePlayed == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round7).ToString());
                                ChangeGameStep(GameStep.Round7);
                            }
                    }
                    else
                    {
                        if (PassTheBombManager.Instance != null)
                            if (PassTheBombManager.Instance.roundComplete == true)
                            {
                                myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Round7).ToString());
                                ChangeGameStep(GameStep.Round7);
                            }
                    }
                }
                break;

            case GameStep.Round7:
                if (IsServer)
                {
                    if (SimpleQuestionsManager.Instance != null)
                        if (SimpleQuestionsManager.Instance.roundComplete == true && string.IsNullOrEmpty(SimpleQuestionsManager.Instance.fant))
                        {
                            myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.DisplayingScores7).ToString());
                            ChangeGameStep(GameStep.DisplayingScores7);
                        }
                }
                break;

            case GameStep.DisplayingScores7:
                if (IsServer)
                {
                    if (ScoreManager.Instance != null)
                        if (ScoreManager.Instance.scoresDisplayed == true)
                        {
                            //myTcpServer.SendEvent(NetworkManager.ChangeStepEventName, ((int)GameStep.Tutorial).ToString());
                            //ChangeGameStep(GameStep.Tutorial);
                        }
                }
                break;
        }
    }

    public void FullGameRestartHttp()
    {
        if (playerCount.ClientType == ClientType.Orange)
        {
            SimpleHttpRequest.GetRequestAsync($"http://{ServerIpInputValue}:5000/full_game_restart").Forget();
        }
        else if (playerCount.ClientType == ClientType.Raspberry)
        {
            for (int i = 0; i < playerCount.Clients.Length; i++)
            {
                if (playerCount.Clients[i] == true)
                {
                    DateTime now = DateTime.Now;
                    string formattedDateTime = now.ToString("yyyy-MM-dd-HH-mm-ss");
                    SSHManager.ExecuteCommand($"nohup ~/Downloads/restart.sh > /home/user/restart_log_{formattedDateTime}.txt &", playerCount.ClientIps[i]);
                }
            }
        }
    }

    public void ResetId()
    {
        Debug.Log("ResetId");
        PlayerPrefs.SetInt("ClientId", -1);
    }

    [ContextMenu("SendTestLog")]
    public void SendTestLog()
    {
        LogSender.SendTestLog();
    }

    public int CalculateTargetPlayerId(int questionId)
    {
        Debug.Log("CalculateTargetPlayerId(" + questionId + ")");
        if (playerCount.count == 0)
        {
            Debug.LogError("No players are present!");
            return -1;
        }

        // Map questionId to the index of present players
        int mappedIndex = questionId % playerCount.count;
        Debug.Log("mappedIndex " + mappedIndex);

        // Find the corresponding playerId in the playersPresent array
        int currentPlayerIndex = -1;
        for (int i = 0; i < maxPlayerCount; i++)
        {
            Debug.Log(playerCount.Clients[i]);
            if (playerCount.Clients[i] == true)
            {
                currentPlayerIndex++;
                if (currentPlayerIndex == mappedIndex)
                {
                    Debug.Log("return " + i);
                    return i;
                }
                else
                {
                    Debug.Log(currentPlayerIndex + " != " + mappedIndex);
                }
            }
        }

        Debug.Log("return 0;");
        return 0;
    }
}
