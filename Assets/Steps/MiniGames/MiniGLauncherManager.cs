using System.Collections;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;
using System.Linq;

public class MiniGLauncherManager : MonoBehaviour
{
    static MiniGLauncherManager _instance;
    public static MiniGLauncherManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MiniGLauncherManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public bool miniGamePlayed = false;
    int gameLengthSeconds = 180;
    public string miniGameName;


    void Start()
    {
        StartCoroutine(MiniGameStartIE());

        MiniGameData miniGame = GameManager.Instance.miniGameDatas.FirstOrDefault(mg => 
        mg.Name != null && mg.Name.Equals(miniGameName, System.StringComparison.OrdinalIgnoreCase));

        gameLengthSeconds = miniGame.GameDurationSeconds;
        UnityEngine.Debug.Log("gameLengthSeconds" + gameLengthSeconds);
        
        LedSendManager.SendSleep();
        SoundManager.Instance.PlayPhraseAndWait(miniGame.LoadingVoiceover.audioClip).Forget();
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
