using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class FlappyBirdClientManager : MonoBehaviour
{
    static FlappyBirdClientManager _instance;
    public static FlappyBirdClientManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<FlappyBirdClientManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    string pathGreen = "/home/user/Downloads/FlappyLinux/Flappy.x86_64";
    string pathRed = "/home/user/Downloads/FlappyLinuxRed/Flappy.x86_64";
    string pathBlue = "/home/user/Downloads/FlappyLinuxBlue/Flappy.x86_64";
    private Process launchedProcess;

    
    void Start()
    {
        MyTcpClient.Instance.OnEvent += ToggleSerialManager;
        MyTcpClient.Instance.OnEvent += OpenMiniGame;
        MyTcpClient.Instance.OnEvent += CloseMiniGame;
    }

    void OnDestroy()
    {
        MyTcpClient.Instance.OnEvent -= ToggleSerialManager;
        MyTcpClient.Instance.OnEvent -= OpenMiniGame;
        MyTcpClient.Instance.OnEvent -= CloseMiniGame;
    }

    void ToggleSerialManager(string eventName, string data)
    {
        if (eventName == NetworkManager.ToggleSerialEventName)
        {
            if (data == "close")
            {
                PythonProcessHandler.Instance.Disconnect();
            }

            if (data == "open")
            {
                PythonProcessHandler.Instance.Init();
            }
        }
    }

    void OpenMiniGame(string eventName, string data)
    {
        if (eventName == NetworkManager.LaunchMiniGEventName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                LaunchExecutable();
            }
        }
    }

    void CloseMiniGame(string eventName, string data)
    {
        if (eventName == NetworkManager.CloseMiniGEventName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                CloseExecutable();
            }
        }
    }

    public void LaunchExecutable()
    {
        string path = "";
        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Minigame1) path = pathGreen;
        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Minigame2) path = pathRed;
        if (GameManager.Instance.CurrentGameStep == GameManager.GameStep.Minigame3) path = pathBlue;
    
        if (File.Exists(path))
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = path;
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
    
            // Set environment variable
            startInfo.EnvironmentVariables["MESA_GL_VERSION_OVERRIDE"] = "3.2";
    
            try
            {
                launchedProcess = Process.Start(startInfo);
                UnityEngine.Debug.Log("Executable launched with MESA_GL_VERSION_OVERRIDE=3.2.");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError("Failed to launch: " + e.Message);
            }
        }
        else
        {
            UnityEngine.Debug.LogError("Executable not found at path: " + path);
        }
    }
    

    public void CloseExecutable()
    {
        if (launchedProcess != null && !launchedProcess.HasExited)
        {
            try
            {
                launchedProcess.Kill(); // Forcefully kill
                launchedProcess.WaitForExit(); // Optional: wait until it exits
                UnityEngine.Debug.Log("Executable closed.");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError("Failed to close: " + e.Message);
            }
        }
        else
        {
            UnityEngine.Debug.Log("Executable is not running or already closed.");
        }
    }
}
