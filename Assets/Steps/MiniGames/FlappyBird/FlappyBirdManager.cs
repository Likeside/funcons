using System.Collections;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;

public class FlappyBirdManager : MonoBehaviour
{
    static FlappyBirdManager _instance;
    public static FlappyBirdManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<FlappyBirdManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public bool miniGamePlayed = false;
    public int gameLengthSeconds = 60;


    void Start()
    {
        StartCoroutine(MiniGameStartIE());
    }

    IEnumerator MiniGameStartIE()
    {
        yield return new WaitForSeconds(5);

        MyTcpServer.Instance.SendEvent($"{NetworkManager.ToggleSerialEventName}", "close");
        
        yield return new WaitForSeconds(2);

        MyTcpServer.Instance.SendEvent($"{NetworkManager.LaunchMiniGEventName}", "1");

        yield return new WaitForSeconds(gameLengthSeconds);

        MyTcpServer.Instance.SendEvent($"{NetworkManager.CloseMiniGEventName}", "1");

        yield return new WaitForSeconds(5);

        MyTcpServer.Instance.SendEvent($"{NetworkManager.ToggleSerialEventName}", "open");

        yield return new WaitForSeconds(2);

        miniGamePlayed = true;
    }
}
