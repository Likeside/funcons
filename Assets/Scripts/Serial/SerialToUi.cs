using System.Collections.Generic;
using System.Drawing.Imaging;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SerialToUi : MonoBehaviour
{
    static SerialToUi _instance;
    public static SerialToUi Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SerialToUi>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public List<Button> buttons = new();
    List<Color> buttonColors = new();
    public SliderForJoystick sliderForJoystick;
    public Button secondButtonFor1;
    public Button secondButtonFor2;
    public Button secondButtonFor3;
    public Button secondButtonFor4;

    public List<Button> buttonsForHolding = new(4);
    public List<Image> fillImagesForHolding = new();
    List<bool> buttonHeld = new();
    List<float> buttonHeldPercentage = new();
    float buttonHoldPerSec = 0.3f;


    [SerializeField] Color buttonPressColor = Color.yellow;

    [SerializeField] List<Button> buttonsOnLoadingScreen;


    void Start()
    {
        buttonHeld.Add(false);
        buttonHeld.Add(false);
        buttonHeld.Add(false);
        buttonHeld.Add(false);

        buttonHeldPercentage.Add(0f);
        buttonHeldPercentage.Add(0f);
        buttonHeldPercentage.Add(0f);
        buttonHeldPercentage.Add(0f);

        if (SerialManager.Instance != null)
        {
            Debug.Log("Setting actions to " + SerialManager.Instance, SerialManager.Instance);
            SerialManager.Instance.OnButtonPress += ButtonPress;
            SerialManager.Instance.OnButtonRelease += ButtonRelease;
            SerialManager.Instance.OnJoystickX += JoystickMove;
        }
        else
        {
            Debug.LogWarning("No serial manager found");
            gameObject.SetActive(false);
        }

        for (int i = 0; i < 4; i++)
        {
            if (buttons[i] != null) buttonColors.Add(buttons[i].GetComponent<Image>().color);
            else buttonColors.Add(Color.clear);
        }
    }

    void OnDestroy()
    {
        if (SerialManager.Instance == null) return;
        SerialManager.Instance.OnButtonPress -= ButtonPress;
        SerialManager.Instance.OnButtonRelease -= ButtonRelease;
        SerialManager.Instance.OnJoystickX -= JoystickMove;
    }

    void ButtonPress(int buttonId)
    {
        Debug.Log("ButtonPress " + buttonId);
        
        buttonHeld[buttonId] = true;

        if (LoadingScreen.InstanceOnScene.isDone == true)
        {
            if (buttonId == 0 && secondButtonFor1 != null)
            if (secondButtonFor1.interactable && secondButtonFor1.gameObject.activeInHierarchy && secondButtonFor1.gameObject.activeSelf) secondButtonFor1.onClick.Invoke();

            if (buttonId == 1 && secondButtonFor2 != null)
            if (secondButtonFor2.interactable && secondButtonFor2.gameObject.activeInHierarchy && secondButtonFor2.gameObject.activeSelf) secondButtonFor2.onClick.Invoke();

            if (buttonId == 2 && secondButtonFor3 != null)
            if (secondButtonFor3.interactable && secondButtonFor3.gameObject.activeInHierarchy && secondButtonFor3.gameObject.activeSelf) secondButtonFor3.onClick.Invoke();

            if (buttonId == 3 && secondButtonFor4 != null)
            if (secondButtonFor4.interactable && secondButtonFor4.gameObject.activeInHierarchy && secondButtonFor4.gameObject.activeSelf) secondButtonFor4.onClick.Invoke();

            if (buttonId > buttons.Count - 1) return;
            if (buttons[buttonId] == null) return;
            if (buttons[buttonId].interactable == false) return;
            if (buttons[buttonId].gameObject.activeSelf == false) return;
            if (buttons[buttonId].gameObject.activeInHierarchy == false) return;

            buttons[buttonId].onClick.Invoke();

            Sequence mySequence = DOTween.Sequence();
            mySequence.Append(buttons[buttonId].image.DOColor(buttonPressColor, 0.2f));
            mySequence.Append(buttons[buttonId].image.DOColor(buttonColors[buttonId], 0.5f));
            mySequence.Play();
        }
        else
        {
            if (buttonId > buttonsOnLoadingScreen.Count - 1) return;
            if (buttonsOnLoadingScreen[buttonId] == null) return;
            if (buttonsOnLoadingScreen[buttonId].interactable == false) return;
            if (buttonsOnLoadingScreen[buttonId].gameObject.activeSelf == false) return;
            if (buttonsOnLoadingScreen[buttonId].gameObject.activeInHierarchy == false) return;

            buttonsOnLoadingScreen[buttonId].onClick.Invoke();

            Sequence mySequence = DOTween.Sequence();
            mySequence.Append(buttonsOnLoadingScreen[buttonId].image.DOColor(buttonPressColor, 0.2f));
            mySequence.Append(buttonsOnLoadingScreen[buttonId].image.DOColor(buttonColors[buttonId], 0.5f));
            mySequence.Play();
        }
    }

    void ButtonRelease(int buttonId)
    {
        buttonHeld[buttonId] = false;
        buttonHeldPercentage[buttonId] = 0f;
    }

    void JoystickMove(int joyValue)
    {
        Debug.Log("JoystickMove " + joyValue);

        if (sliderForJoystick == null) return;
        if (sliderForJoystick.slider.interactable == false) return;

        sliderForJoystick.JoystickMoved(joyValue);
    }

    void Update()
    {
        for (int i = 0; i < buttonHeld.Count; i++)
        {
            if (buttonsForHolding.Count > i - 1)
            if (buttonsForHolding[i] != null)
            if (buttonHeld[i] == true && buttonsForHolding[i].interactable && buttonsForHolding[i].gameObject.activeInHierarchy && buttonsForHolding[i].gameObject.activeSelf)
            {
                buttonHeldPercentage[i] += buttonHoldPerSec * Time.deltaTime;
                fillImagesForHolding[i].fillAmount = buttonHeldPercentage[i];

                if (buttonHeldPercentage[i] > 1f)
                {
                    buttonsForHolding[i].onClick.Invoke();
                    fillImagesForHolding[i].fillAmount = 0;
                    ButtonRelease(i);

                    Sequence mySequence = DOTween.Sequence();
                    mySequence.Append(buttonsForHolding[i].image.DOColor(buttonPressColor, 0.2f));
                    mySequence.Append(buttonsForHolding[i].image.DOColor(Color.white, 0.5f));
                    mySequence.Play();
                }
            }
        }
    }
}
