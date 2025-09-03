using System;
using Netly;
using Netly.Core;
using TMPro;
using UnityEngine;

public class MyUdpClient : MonoBehaviour
{
    public static MyUdpClient Instance;

    const string ip = "192.168.100.110";
    const int port = 4444;
    const int myTimeout = 10000; // 10s

    Host host = new Host(ip, port);
    UdpClient client = new UdpClient(useConnection: true, timeout: myTimeout);

    public Action<string, string> OnEvent;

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
        }
    }

    void Start()
    {
        client.OnOpen(() =>
        {
            // connection opened.
            Debug.Log("Connection opened.");
    
            // send raw data to the server
            client.ToData(NE.GetBytes("Is raw data", NE.Mode.ASCII));
    
            // send event to the server
            //client.ToEvent("hello", NE.GetBytes("Is event data", NE.Mode.ASCII));
        });

        client.OnError((exception) =>
        {
            // connection opened.
            Debug.Log($"Connection error: {exception}.");
        });

        client.OnClose(() =>
        {
            // connection closed.
            Debug.Log("Connection closed.");
        });

        client.OnData((buffer) =>
        {
            // raw data received
            Debug.Log($"Raw data: {NE.GetString(buffer)}");
        });

        client.OnEvent((name, buffer) =>
        {
            // detect close message
            if (name == "goodbye")
            {
                // receive goodbye event
                Debug.Log($"Server sent goodbye -> {NE.GetString(buffer)}");
                client.Close();
            }
            else
            {
                // event received
                Debug.Log($"Event: {name} -> {NE.GetString(buffer)}");
            }
        });

        // open connection
        client.Open(host);
        
        Debug.Log("Started!!!");
    }

    public void SendData(int value)
    {
        client.ToData(NE.GetBytes("light=" + value.ToString(), NE.Mode.ASCII));
    }

    void OnDestroy()
    {
        client.Close();
    }
}

