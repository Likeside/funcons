using System.Collections;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpotCalibrationUdp : MonoBehaviour
{
    [SerializeField] Button startCalibButton;
    [SerializeField] Button nextStepButton;
    [SerializeField] Button mainMenuButton;
    [SerializeField] Button reconnectButtonsButton;
    
    [SerializeField] Button leftB;
    [SerializeField] Button rightB;
    [SerializeField] Button upB;
    [SerializeField] Button downB;


    public void StartCalibration()
    {
        UdpSender.StartCalibration();
    }
    
    public void NextCalibration()
    {
        UdpSender.NextCalibration();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }

    
    public void Up()
    {
        UdpSender.Up();
    }
    
    public void Down()
    {
        UdpSender.Down();
    }
    
    public void Left()
    {
        UdpSender.Left();
    }
    
    public void Right()
    {
        UdpSender.Right();
    }
    

    IEnumerator Start()
    {
        if (SerialManager.Instance != null)
        {
            SerialManager.Instance.OnButtonPress += OnButtonPress;
            SerialManager.Instance.OnJoystickX += OnJoystickX;
            SerialManager.Instance.OnJoystickY += OnJoystickY;

            yield return new WaitForSeconds(5);

            LedSendManager.SendMinigame();
        }
    }

    void OnDestroy()
    {
        if (SerialManager.Instance == null) return;
        
        if (SerialManager.Instance != null)
        {
            SerialManager.Instance.OnButtonPress -= OnButtonPress;
            SerialManager.Instance.OnJoystickX -= OnJoystickX;
            SerialManager.Instance.OnJoystickY -= OnJoystickY;
        }
    }

    public void OnJoystickX(int value)
    {
        if (value > 0) 
        {
            Right();
            rightB.image.DOColor(Color.blue, 0.1f);
            rightB.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
        if (value < 0)
        {
            Left();  
            leftB.image.DOColor(Color.blue, 0.1f);
            leftB.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
    }

    public void OnJoystickY(int value)
    {
        if (value > 0)
        {
            Up();
            upB.image.DOColor(Color.blue, 0.1f);
            upB.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
        if (value < 0)
        {
            Down();  
            downB.image.DOColor(Color.blue, 0.1f);
            downB.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
    }

    public void OnButtonPress(int buttonId)
    {
        if (buttonId == 0)
        {
            startCalibButton.onClick?.Invoke();
            startCalibButton.image.DOColor(Color.blue, 0.1f);
            startCalibButton.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
        else if (buttonId == 1)
        {
            nextStepButton.onClick?.Invoke();
            nextStepButton.image.DOColor(Color.blue, 0.1f);
            nextStepButton.image.DOColor(Color.white, 0.1f).SetDelay(0.15f);
        }
        else if (buttonId == 2)
        {
            GameManager.Instance.FullGameRestartHttp();
            mainMenuButton.interactable = false;
            OnDestroy(); // removing button callbacks this way
        }
        else if (buttonId == 3)
        {
            reconnectButtonsButton.onClick?.Invoke();
            LedSendManager.SendMinigame();
        }
    }
}