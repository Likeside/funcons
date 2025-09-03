using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using SerialPortUtility;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(SerialPortUtilityPro))]
public class SerialManagerMiniG : MonoBehaviour
{
    static SerialManagerMiniG _instance;
    public static SerialManagerMiniG Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SerialManagerMiniG>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    bool[] values = new bool[8];
    bool[] buttonVals = new bool[4];
    bool[] prevButtonVals = new bool[4];
    float joystickValueX;
    float prevJoystickValueX = 0f;
    float joystickEventInterval = 0.35f;
    float lastJoystickTimeX;
    int jostickTicksDoneX;
    int jostickTicksMaxForBoost = 10;

    float joystickValueY;
    float prevJoystickValueY = 0f;
    float lastJoystickTimeY;
    int jostickTicksDoneY;

    float lastGoodMessageTime;
    float messageTimeout = 5f;
    string lastGoodMessage;

    public Action<int> OnButtonPress;
    public Action<int> OnJoystickX;
    public Action<int> OnJoystickY;

    SerialPortUtilityPro serialPortUtilityPro;

    [SerializeField] Image joyImage;

    [SerializeField] float animDelay = 0.1f;
    
    public void Destroy()
    {
        _instance = null;
        UnityEngine.Object.Destroy(gameObject);
        StopAllCoroutines();
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        Debug.Log("Serial start()");

        if (_instance != null && _instance != this)
        {
            Debug.Log("Destroy serial manager not unique");
            Destroy(gameObject);
            return;
        }

        PythonProcessHandler.Instance.Init();
        PythonProcessHandler.Instance.OnProcessOutput += Parse;
    }

    void OnErrorDisconnect()
    {
        serialPortUtilityPro.OnErrorDisconnect -= OnErrorDisconnect;
        
        StartCoroutine(OnErrorDisconnectIE());
    }

    IEnumerator OnErrorDisconnectIE()
    {
        SerialPortUtilityPro.DeviceInfo[] deviceList = SerialPortUtilityPro.GetConnectedDeviceList(SerialPortUtilityPro.OpenSystem.USB);
        while (deviceList.Length == 0)
        {
            deviceList = SerialPortUtilityPro.GetConnectedDeviceList(SerialPortUtilityPro.OpenSystem.USB);
            Debug.LogWarning($"USB devices found: {deviceList.Length}");
            if (deviceList.Length > 0) Debug.LogWarning(deviceList[0]);
            yield return new WaitForSeconds(0.5f);
        }
        Start();
    }

    void Reconnect()
    {
        serialPortUtilityPro.Close();
        OnErrorDisconnect();
    }

    public static string RandomHexNumber(int digits)
    {
        System.Random random = new System.Random();
        byte[] buffer = new byte[digits / 2];
        random.NextBytes(buffer);
        string result = String.Concat(buffer.Select(x => x.ToString("X2")).ToArray());
        if (digits % 2 == 0)
            return result;
        return result + random.Next(16).ToString("X");
    }

    public void Parse(object data)
    {
        try
        {
            string text = data as string;

            text = text.Trim();
            if (!(text.StartsWith("<") && text.EndsWith(">"))) // проверка на цельность сообщения
            {
                Debug.LogWarning("Not a standard message (escaped): " + Regex.Escape(text));
                Debug.Log("First char: " + (int)text[0] + " (" + text[0] + ")");
                Debug.Log("Last char: " + (int)text[^1] + " (" + text[^1] + ")");
                return;
            }

            text = text.Replace("<", "").Replace(">", "");

            if (!text.Contains(","))
            {
                Debug.LogWarning("Wrong string from buttons" + text);
                return;
            }

            text = text.Trim(',');

            string[] valuesS = text.Split(",");
            if (valuesS.Length != 8)
            {
                Debug.LogWarning("Got not 8 values from buttons " + text + valuesS[valuesS.Length-1]);
                return;
            }

            lastGoodMessageTime = Time.time;
            lastGoodMessage = text;

            for (int i = 0; i < 8; i++)
            {
                values[i] = int.Parse(valuesS[i]).ToBool();
                if (i < 4) 
                {
                    buttonVals[i] = values[i];

                    if (prevButtonVals[i] == false && buttonVals[i] == true)
                    {
                        Debug.Log("Press " + i);
                        OnButtonPress?.Invoke(i);
                    }
                    prevButtonVals[i] = buttonVals[i];
                }
            }

    // X  
            if (values[4] == true) joystickValueX = 1f;
            else if (values[5] == true) joystickValueX = -1f;
            else joystickValueX = 0f;

            if (joystickValueX != 0f)
            {
                float delayMult = 1f - jostickTicksDoneX / (float)jostickTicksMaxForBoost;
                delayMult = Mathf.Clamp(delayMult, 0.015f, 1f);
                if (prevJoystickValueX == 0f || Time.time > lastJoystickTimeX + joystickEventInterval * delayMult + 0.05f)
                {
                    if (prevJoystickValueX == 0f) 
                    {
                        lastJoystickTimeX = 0f;
                    }
                    
                    OnJoystickX?.Invoke((int)joystickValueX);
                    lastJoystickTimeX = Time.time;
                    jostickTicksDoneX++;
                }
            }
            else
            {
                jostickTicksDoneX = 0;
            }

            prevJoystickValueX = joystickValueX;


    // Y
            if (values[6] == true) joystickValueY = 1f;
            else if (values[7] == true) joystickValueY = -1f;
            else joystickValueY = 0f;

            if (joystickValueY != 0f)
            {
                float delayMult = 1f - jostickTicksDoneY / (float)jostickTicksMaxForBoost;
                if (prevJoystickValueY == 0f || Time.time > lastJoystickTimeY + joystickEventInterval * delayMult + 0.05f)
                {
                    if (prevJoystickValueY == 0f) 
                    {
                        lastJoystickTimeY = 0f;
                    }
                    
                    OnJoystickY?.Invoke((int)joystickValueY);
                    lastJoystickTimeY = Time.time;
                    jostickTicksDoneY++;
                }
            }
            else
            {
                jostickTicksDoneY = 0;
            }

            prevJoystickValueY = joystickValueY;

            if (joyImage != null)
            {
                float width = (joyImage.transform.parent as RectTransform).GlobalWidth();
                float height = (joyImage.transform.parent as RectTransform).GlobalHeight();
                joyImage.transform.SetLocalPositionX(width / 2f * joystickValueX);
                joyImage.transform.SetLocalPositionY(height / 2f * joystickValueY);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    void Update()
    {
        if (Time.time > lastGoodMessageTime + messageTimeout && CheckIfSerialOpened())
        {
            lastGoodMessageTime = Time.time;
            Debug.LogWarning("Reconnecting serial because of timeout, lastGoodMessage=" + lastGoodMessage);
            Reconnect();
        }
    }

    void OnApplicationQuit()
    {
        if (serialPortUtilityPro.IsOpened()) SendLedReset();
    }

    public void Write(string data)
    {
        Debug.Log("Writing serial port " + data.ToString());
        serialPortUtilityPro.Write(data);
    }

    public void Write(byte data)
    {
        Debug.Log("Writing serial port " + data.ToString());
        serialPortUtilityPro.Write(data);
    }

    public void WriteCRLF(string data)
    {
        Debug.Log("Writing serial port " + data.ToString());
        serialPortUtilityPro.WriteCRLF(data);
    }


    bool CheckIfSerialOpened()
    {
        if (serialPortUtilityPro == null) return false;
        if (serialPortUtilityPro.IsOpened() == false) return false;
        return true;
    }

    public void SendLedReset()
    {
        Debug.Log("SendLedReset(0x00)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0x00;
        Write(data);
    }

    public void SendWaitingForAnswer()
    {
        Debug.Log("SendWaitingForAnswer(0xA0)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xA0;
        Write(data);
    }

    public void SendWaitingForGreenAnswer()
    {
        Debug.Log("SendWaitingForGreenAnswer(0xB7)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB7;
        Write(data);
    }
    
    public void SendGreenAnswerGiven()
    {
        Debug.Log("SendGreenAnswerGiven(0xB9)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB9;
        Write(data);
    }

    public void SendAnswerGiven()
    {
        Debug.Log("SendAnswerGiven(0xA1)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xA1;
        Write(data);
    }

    [ContextMenu("SendAnswerCorrect")]
    public void SendAnswerCorrect()
    {
        Debug.Log("SendAnswerCorrect(0xA2)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xA2;
        Write(data);
    }

    public void SendAnswerWrong()
    {
        Debug.Log("SendAnswerWrong(0xA3)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xA3;
        Write(data);
    }

    public void SendAnswerAlreadyGivenByOther()
    {
        Debug.Log("SendAnswerAlreadyGivenByOther(0xB8)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB8;
        Write(data);
    }

    public void SendSleep()
    {
        Debug.Log("SendSleep(0xB0)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB0;
        Write(data);
    }

    public void SendTutorialStart()
    {
        Debug.Log("SendTutorialStart(0xB1)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB1;
        Write(data);
    }

    [ContextMenu("SendRoundStart")]
    public void SendRoundStart()
    {
        Debug.Log("SendRoundStart(0xB2)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB2;
        Write(data);
    }

    public void SendScoreDisplay()
    {
        Debug.Log("SendScoreDisplay(0xB3)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB3;
        Write(data);
    }

    public void SendMinigame()
    {
        Debug.Log("SendMinigame(0xB4)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB4;
        Write(data);
    }

    public void SendBoss()
    {
        Debug.Log("SendBoss(0xB5)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB5;
        Write(data);
    }

    public void SendFant()
    {
        Debug.Log("SendFant(0xB6)");
        if (CheckIfSerialOpened() == false) return;

        byte data = 0xB6;
        Write(data);
    }
}
