using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialClient : MonoBehaviour
{
    static TutorialClient _instance;
    public static TutorialClient Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<TutorialClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    [SerializeField] GameObject clientPanel;

    [SerializeField] TextMeshProUGUI buttonStageText;
    [SerializeField] TextMeshProUGUI joystickStageText;
    [SerializeField] TextMeshProUGUI teamColorsStageText;
    [SerializeField] CanvasGroup tutorialCompletedCg;

    [SerializeField] GameObject buttonPanel;
    [SerializeField] GameObject joystickPanel;
    [SerializeField] GameObject colorsPanel;

    [SerializeField] Button nextStepButton;
    [SerializeField] Button[] answerButtons;
    [SerializeField] Slider answerSlider;
    [SerializeField] TextMeshProUGUI teamColorsStageDescription;

    [SerializeField] SerialToUi serialToUi;

    int stage = 0;
    bool button0Pressed;
    bool button1Pressed;
    bool button2Pressed;
    bool button3Pressed;

    void Awake()
    {
        nextStepButton.interactable = false;

        clientPanel.SetActive(true);

        nextStepButton.onClick.AddListener(() =>
        {
            stage++;
            nextStepButton.interactable = false;
            SetStage(stage);
        });

        stage++;
        SetStage(stage);
    }

    void SetStage(int stage)
    {
        switch (stage)
        {
            case 1:
                buttonStageText.gameObject.SetActive(true);

                buttonPanel.SetActive(true);

                answerButtons[0].onClick.AddListener(() => { button0Pressed = true; answerButtons[0].interactable = false; });
                answerButtons[1].onClick.AddListener(() => { button1Pressed = true; answerButtons[1].interactable = false; });
                answerButtons[2].onClick.AddListener(() => { button2Pressed = true; answerButtons[2].interactable = false; });
                answerButtons[3].onClick.AddListener(() => { button3Pressed = true; answerButtons[3].interactable = false; });

                LedSendManager.SendTutorialStart();
                
                break;

            case 2:
                buttonStageText.gameObject.SetActive(false);
                joystickStageText.gameObject.SetActive(true);

                LedSendManager.SendWaitingForGreenAnswer();

                buttonPanel.SetActive(false);
                joystickPanel.SetActive(true);
                //serialToUi.buttons.Clear();
                serialToUi.buttons[3] = nextStepButton;
                Debug.Log(answerSlider);
                if (answerSlider == null) answerSlider = FindFirstObjectByType<SliderForJoystick>().GetComponent<Slider>(); // (переделать красиво) здесь тупо сам слетает референс
                Debug.Log(answerSlider);
                answerSlider.GetComponent<SliderForJoystick>().SetupSlider(0, 10, 1);

                break;
            
            case 3:
                LedSendManager.SendGreenAnswerGiven();
                joystickStageText.gameObject.SetActive(false); // TODO засунуть в соответствующую панель
                teamColorsStageText.gameObject.SetActive(true);
                teamColorsStageDescription.gameObject.SetActive(true);

                joystickPanel.SetActive(false);
                colorsPanel.SetActive(true);

                stage++;
                SetStage(stage); // TODO пока пропускаем описание цветов команд

                break;
            
            case 4:
                teamColorsStageText.gameObject.SetActive(false);
                tutorialCompletedCg.gameObject.SetActive(true);
                tutorialCompletedCg.DOFade(1f, 1f);

                colorsPanel.SetActive(false);
                teamColorsStageDescription.gameObject.SetActive(false);

                SendTutorialCompletedEvent();
                LedSendManager.SendGreenAnswerGiven();

                break;
        }
    }

    void Update()
    {
        switch (stage)
        {
            case 1:
                if (button0Pressed && button1Pressed && button2Pressed && button3Pressed)
                {
                    nextStepButton.interactable = true;
                    stage++;
                    nextStepButton.interactable = false;
                    SetStage(stage);
                }
                break;

            case 2:
                    nextStepButton.interactable = answerSlider.value == 7;
                break;

            case 3:
                nextStepButton.interactable = true;
                break;
        }
    }

    void SendTutorialCompletedEvent()
    {
        MyTcpClient.Instance.SendEvent($"{NetworkManager.TutorialCompleted}", GameManager.Instance.ClientId.ToString());
    }
}
