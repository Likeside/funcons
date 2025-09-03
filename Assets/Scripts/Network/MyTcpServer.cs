using System;
using System.Collections.Generic;
using Netly;
using Netly.Core;
using TMPro;
using UnityEngine;

public class MyTcpServer : MonoBehaviour
{
    Host host;
    static MyTcpServer _instance;
    public static MyTcpServer Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MyTcpServer>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] TMP_InputField ipInput;

    public TcpServer server;

    public Dictionary<int, TcpClient> clients = new();
    public Action<string, string> OnEvent;

    public Action<int> OnNewClient;
    public Action<int> OnClientReconnect;


    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        
        host = new(ipInput.text, 8089);

        _instance = FindFirstObjectByType<MyTcpServer>(FindObjectsInactive.Include);
    }

    void Start()
    {
        server = new TcpServer(framing: true);

        server.OnOpen(() =>
        {
            Debug.Log("Server connected!");
        });

        server.OnError((e) =>
        {
            Debug.LogError($"Connection error: {e}");
        });

        server.OnClose(() =>
        {
            Debug.Log("Server disconnected!");
        });

        server.OnEvent((client, name, data) =>
        {
            client.ToEvent(name, data);
            string dataString = NE.GetString(data);
            Debug.Log($"Server got event ({name}) -> {dataString}");

            if (name == NetworkManager.SetClientIdEventName)
            {
                int newId = int.Parse(dataString);
                Debug.Log("SetClientIdEvent " + newId);

                if (!clients.ContainsKey(newId))
                {
                    clients.Add(newId, client);
                    OnNewClient?.Invoke(newId);
                }
                else
                {
                    Debug.LogWarning("Reconnected the client " + newId);
                    clients[newId] = client;
                    client.ToEvent(NetworkManager.ChangeStepEventName, ((int)GameManager.Instance.CurrentGameStep).ToString());
                }
            }
            else
            {
                OnEvent?.Invoke(name, dataString);
            }
        });


        // open connection
        const int backlog = 10;
        server.Open(host, backlog);

        Debug.Log($"TCP server started! {ipInput.text} {8089} {host}");
    }

    void OnDestroy()
    {
        server.Close();
    }

    public void SendEvent(string eventName, string data)
    {
        Debug.Log("Server called SendEvent " + eventName + " " + data);
        server.ToEvent(eventName, data);
    }
}
