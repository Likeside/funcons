using System;
using Netly;
using Netly.Core;
using TMPro;
using UnityEngine;

// TODO rename to SocketButtonsHandler

public class PythonProcessHandler : MonoBehaviour
{
    static PythonProcessHandler _instance;
    public static PythonProcessHandler Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PythonProcessHandler>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    Host host;
    public TcpClient client;

    public Action<string, string> OnEvent;
    public Action<string> OnProcessOutput;

    [SerializeField] bool isMiniGame;

    void Awake()
    {
        _instance = FindFirstObjectByType<PythonProcessHandler>(FindObjectsInactive.Include);
    }

    [ContextMenu("Init")]
    public void Init()
    {
        DontDestroyOnLoad(gameObject);

        Debug.Log("Tcp buttons init");

        host = new("127.0.0.1", 65432);

        client = new TcpClient(framing: false);

        client.OnOpen(() =>
        {
            Debug.Log("Client connected!");
        });

        client.OnError((e) =>
        {
            Debug.LogError($"Connection error: {e}");
        });

        client.OnClose(() =>
        {
            Debug.Log("Client disconnected!");
        });

        client.OnEvent((name, data) =>
        {
            Debug.Log($"Client got event ({name}) -> {NE.GetString(data)}");

            OnEvent?.Invoke(name, NE.GetString(data));
        });

        client.OnData((data) =>
        {
            if (isMiniGame == false)
            {
                if (GameManager.Instance.gameSettings.data.Debug == true)
                    Debug.Log($"Client got event () -> {NE.GetString(data)}");
            }

            OnProcessOutput?.Invoke(NE.GetString(data));
        });


        // open connection
        client.Open(host);

        Debug.Log($"TCP client started! {host}");
    }

    void OnDestroy()
    {
        if (client != null)
            if (client.IsOpened == true)
                client.Close();
    }

    public void SendByteToPython(byte data)
    {
        if (client != null)
            if (client.IsOpened == true)
                client.ToData(new byte[] { data });
    }

    public void Disconnect()
    {
        client.Close();
    }

}