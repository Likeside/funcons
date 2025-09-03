using System.Collections;
using System.Collections.Generic;
using System;
using System.Net;
using System.Net.Mail;
using UnityEngine;
using System.Text;
using System.ComponentModel;
using UnityEngine.Networking;

/// <summary> Read exception logs at http://194.67.109.152:8080/readlog. </summary>
public static class LogSender
{
    static string serverURL = "http://185.221.153.215:8080/logerror";

    public static string lastReportMessage = "";

    public static string fullLog;

    static bool isExceptionHandlingSetup;
    public static bool sendFromEditor;

    public static void SetupExceptionHandling(bool sendLogsFromEditor)
    {
        sendFromEditor = sendLogsFromEditor;

        if (!isExceptionHandlingSetup)
        {
            #if !UNITY_EDITOR
                isExceptionHandlingSetup = true;
                Application.logMessageReceived += HandleLog;
            #else
                if (sendFromEditor)
                {
                    isExceptionHandlingSetup = true;
                    Application.logMessageReceived += HandleLog;
                    InitFullLog();
                }
            #endif
        }
    }

    static void InitFullLog()
    {
        StringBuilder errorMessage = new();

        errorMessage.AppendLine("Platform: " + Application.platform);
        errorMessage.AppendLine("User: " + System.Security.Principal.WindowsIdentity.GetCurrent().Name);
        errorMessage.AppendLine("Device: " + " " + SystemInfo.deviceModel + " " + SystemInfo.deviceName + " " + SystemInfo.deviceType + " " + SystemInfo.deviceUniqueIdentifier);
        errorMessage.AppendLine("RAM: " + SystemInfo.systemMemorySize);
        errorMessage.AppendLine("CPU: " + SystemInfo.processorType + " x " + SystemInfo.processorCount);
        errorMessage.AppendLine("OS: " + SystemInfo.operatingSystem);
        errorMessage.AppendLine("Resolution: " + Screen.currentResolution.width + "x" + Screen.currentResolution.height);
        errorMessage.AppendLine("App version: " + Application.version);
        errorMessage.AppendLine("Is server: " + GameManager.Instance.IsServer);
        errorMessage.AppendLine("Is client: " + GameManager.Instance.IsClient);
        errorMessage.AppendLine("ClientId: " + GameManager.Instance.ClientId);

        fullLog = errorMessage.ToString();
    }

    static void HandleLog(string message, string stackTrace, LogType type)
    {
        fullLog += $"\n[{type}] {message}\n{stackTrace}";

        if (type == LogType.Exception)
        {
            ReportCrash(message, stackTrace);
        }
    }

    static void ReportCrash(string message, string stack)
    {
        Debug.Log("ReportCrash");
        var errorMessage = new StringBuilder();

        errorMessage.AppendLine("Platform: " + Application.platform);

        errorMessage.AppendLine();
        errorMessage.AppendLine(message);
        errorMessage.AppendLine(stack);

        errorMessage.AppendLine("#info#");
        errorMessage.AppendLine("QuizLog");
        errorMessage.AppendLine("User: " + System.Security.Principal.WindowsIdentity.GetCurrent().Name);
        errorMessage.AppendLine("Device: " + " " + SystemInfo.deviceModel + " " + SystemInfo.deviceName + " " + SystemInfo.deviceType + " " + SystemInfo.deviceUniqueIdentifier);
        errorMessage.AppendLine("RAM: " + SystemInfo.systemMemorySize);
        errorMessage.AppendLine("CPU: " + SystemInfo.processorType + " x " + SystemInfo.processorCount);
        errorMessage.AppendLine("OS: " + SystemInfo.operatingSystem);
        errorMessage.AppendLine("Resolution: " + Screen.currentResolution.width + "x" + Screen.currentResolution.height);
        errorMessage.AppendLine("App version: " + Application.version);
        errorMessage.AppendLine("Is server: " + GameManager.Instance.IsServer);
        errorMessage.AppendLine("Is client: " + GameManager.Instance.IsClient);
        errorMessage.AppendLine("ClientId: " + GameManager.Instance.ClientId);

        errorMessage.AppendLine("#info#");
        errorMessage.AppendLine(fullLog);

        SendErrorLog(message, errorMessage.ToString());
    }

    static void SendErrorLog(string message, string body)
    {
        if (message != lastReportMessage)
        {
            CoroutineHandler.Instance.StartCoroutine(SendRequest(message, body));
            lastReportMessage = message;
            Debug.LogWarning("Error log sent");
        }
    }

    static IEnumerator SendRequest(string message, string body)
    {
        WWWForm form = new WWWForm();
        form.AddField("log", message + "\n" + body + "\n");

        using (UnityWebRequest www = UnityWebRequest.Post(serverURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Error log sent successfully.");
            }
            else
            {
                Debug.LogError("Failed to send error log: " + www.error);
            }
        }
    }

    public static void SendTestLog()
    {
        HandleLog("Test", "Test", LogType.Exception);
    }
}
