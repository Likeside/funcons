using System;
using Netly;
using Netly.Core;
using TMPro;
using UnityEngine;

public class MyTcpClient : MonoBehaviour
{
    static MyTcpClient _instance;
    public static MyTcpClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MyTcpClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    Host host;
    public TcpClient client;
    [SerializeField] TMP_InputField ipInput;

    public Action<string, string> OnEvent;

    void Awake()
    {
        _instance = FindFirstObjectByType<MyTcpClient>(FindObjectsInactive.Include);
    }

    public void Init()
    {
        DontDestroyOnLoad(gameObject);
        
        host = new(ipInput.text, 8089);
        
        client = new TcpClient(framing: true);

        client.OnOpen(() =>
        {
            client.ToEvent("NewClient", "hello server!");
            client.ToEvent(NetworkManager.SetClientIdEventName, GameManager.Instance.ClientId.ToString());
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

        // open connection
        client.Open(host);

        Debug.Log($"TCP client started! {ipInput.text} {8089} {host}");
    }

    void OnDestroy()
    {
        client.Close();
    }

    public void SendEvent(string eventName, string data)
    {
        Debug.Log("Sent event from client " + eventName + " " + data);
        client.ToEvent(eventName, data);
    }
}
