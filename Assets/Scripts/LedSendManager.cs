using UnityEngine;

public static class LedSendManager
{
    static void SendToLed(byte data, bool toPython = false)
    {
        if (toPython) PythonProcessHandler.Instance.SendByteToPython(data);
        else
        {
            if (GameManager.Instance.playerCount.ClientType == ClientType.Orange && SerialManager.Instance != null)
            {
                SerialManager.Instance.Write(data);
            }
            else if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry && PythonProcessHandler.Instance != null)
            {
                PythonProcessHandler.Instance.SendByteToPython(data);
            }
            else Debug.LogWarning("SendToLed fail");
        }
    }

    public static void SendLedReset()
    {
        Debug.Log("SendLedReset(0x00)");
        byte data = 0x00;
        SendToLed(data);
    }

    public static void SendWaitingForAnswer(bool toPython = false)
    {
        Debug.Log("SendWaitingForAnswer(0xA0)");
        byte data = 0xA0;
        SendToLed(data, toPython);
    }

    public static void SendWaitingForGreenAnswer()
    {
        Debug.Log("SendWaitingForGreenAnswer(0xB7)");
        byte data = 0xB7;
        SendToLed(data);
    }
    
    public static void SendGreenAnswerGiven()
    {
        Debug.Log("SendGreenAnswerGiven(0xB9)");
        byte data = 0xB9;
        SendToLed(data);
    }

    public static void SendAnswerGiven(bool toPython = false)
    {
        Debug.Log("SendAnswerGiven(0xA1)");
        byte data = 0xA1;
        SendToLed(data, toPython);
    }

    public static void SendAnswerCorrect(bool toPython = false)
    {
        Debug.Log("SendAnswerCorrect(0xA2)");
        byte data = 0xA2;
        SendToLed(data, toPython);
    }

    public static void SendAnswerWrong(bool toPython = false)
    {
        Debug.Log("SendAnswerWrong(0xA3)");
        byte data = 0xA3;
        SendToLed(data, toPython);
    }

    public static void SendAnswerAlreadyGivenByOther()
    {
        Debug.Log("SendAnswerAlreadyGivenByOther(0xB8)");
        byte data = 0xB8;
        SendToLed(data);
    }

    public static void SendSleep()
    {
        Debug.Log("SendSleep(0xB0)");
        byte data = 0xB0;
        SendToLed(data);
    }

    public static void SendTutorialStart()
    {
        Debug.Log("SendTutorialStart(0xB1)");
        byte data = 0xB1;
        SendToLed(data);
    }

    public static void SendRoundStart()
    {
        Debug.Log("SendRoundStart(0xB2)");
        byte data = 0xB2;
        SendToLed(data);
    }

    public static void SendScoreDisplay()
    {
        Debug.Log("SendScoreDisplay(0xB3)");
        byte data = 0xB3;
        SendToLed(data);
    }

    public static void SendMinigame(bool toPython = false)
    {
        Debug.Log("SendMinigame(0xB4)");
        byte data = 0xB4;
        SendToLed(data, toPython);
    }

    public static void SendBoss()
    {
        Debug.Log("SendBoss(0xB5)");
        byte data = 0xB5;
        SendToLed(data);
    }

    public static void SendFant()
    {
        Debug.Log("SendFant(0xB6)");
        byte data = 0xB6;
        SendToLed(data);
    }
}
