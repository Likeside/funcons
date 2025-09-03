using System.Collections.Generic;
using System.Drawing.Imaging;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SerialToUiMiniG : MonoBehaviour
{
    public List<Button> buttons = new();
    List<Color> buttonColors = new();
    public SliderForJoystick sliderForJoystick;
    public Button secondButtonFor1;
    public Button secondButtonFor2;
    public Button secondButtonFor3;
    public Button secondButtonFor4;

    [SerializeField] Color buttonPressColor = Color.yellow;


    void Start()
    {
        if (SerialManagerMiniG.Instance != null)
        {
            Debug.Log("Setting actions to " + SerialManagerMiniG.Instance, SerialManagerMiniG.Instance);
            SerialManagerMiniG.Instance.OnButtonPress += ButtonPress;
            SerialManagerMiniG.Instance.OnJoystickX += JoystickMove;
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
        if (SerialManagerMiniG.Instance == null) return;
        SerialManagerMiniG.Instance.OnButtonPress -= ButtonPress;
        SerialManagerMiniG.Instance.OnJoystickX -= JoystickMove;
    }

    void ButtonPress(int buttonId)
    {
        if (LoadingScreen.InstanceOnScene.isDone == false) return;
        
        Debug.Log("ButtonPress " + buttonId);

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

    void JoystickMove(int joyValue)
    {
        Debug.Log("JoystickMove " + joyValue);

        if (sliderForJoystick == null) return;
        if (sliderForJoystick.slider.interactable == false) return;

        sliderForJoystick.JoystickMoved(joyValue);
    }
}
