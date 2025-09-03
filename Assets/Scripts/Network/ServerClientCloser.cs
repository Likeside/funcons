using UnityEngine;

public class ServerClientCloser : MonoBehaviour
{
    [SerializeField] MyTcpServer myTcpServer;
    [SerializeField] MyTcpClient myTcpClient;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    [ContextMenu("close server and client")]
    void OnDisable()
    {
        Debug.Log("Trying to close server and client");
        myTcpServer?.server?.Close();
        myTcpClient?.client?.Close();
    }

    void OnApplicationQuit()
    {
        Debug.Log("Trying to close server and client");
        myTcpServer?.server?.Close();
        myTcpClient?.client?.Close();
    }
}
