using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using System;

[Serializable]
public class Level
{
    public List<Step> steps;
    public string levelName;
    public bool isSlider;
}

[Serializable]
public class Step
{
    public float timeToAnswer;
    public int targetButtonId;
    public int targetSliderValue;
    public string taskName;
}

public class GameManagerOld : MonoBehaviour
{
    static GameManager _instance;
    public static GameManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameManager>();
            }
            return _instance;
        }
    }
    

    [SerializeField] CanvasGroup secondLoadingCGroup;
    [SerializeField] TextMeshProUGUI secondLoadingText;
    [SerializeField] TextMeshProUGUI secondLoadingLevelText;

    [SerializeField] float secondLoadingFadeDuration;
    [SerializeField] float firstLoadingMoveDelay;
    [SerializeField] float popupFadeDuration = 0.5f;

    [SerializeField] TextMeshProUGUI taskText;
    [SerializeField] TextMeshProUGUI levelNumberText;
    [SerializeField] Image fillImage;

    [SerializeField] GameObject buttonPanel;
    [SerializeField] List<Button> buttons;
    [SerializeField] CanvasGroup wrongButtonPopupCGroup;
    [SerializeField] Button popupButton;
    [SerializeField] TextMeshProUGUI popupText;
    [SerializeField] Sprite greenButtonSprite;
    [SerializeField] Sprite yellowButtonSprite;
    [SerializeField] Sprite redButtonSprite;
    [SerializeField] Color highlightedButtonColor;

    [SerializeField] GameObject sliderPanel;
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI sliderTargetText;

    [SerializeField] List<Level> levels;
    int currentLevelId;
    int currentTaskId;
    float taskStartTime;
    bool countdownActive;

    public void ShowPopup(string text)
    {
        popupText.text = text;
        wrongButtonPopupCGroup.gameObject.SetActive(true);
        wrongButtonPopupCGroup.DOFade(1f, popupFadeDuration);
    }

    public void HidePopup()
    {
        wrongButtonPopupCGroup.DOFade(0f, popupFadeDuration)
                              .OnComplete(() => { 
                                wrongButtonPopupCGroup.gameObject.SetActive(false); 
                                SetButtonsInteractable(true);
                                slider.interactable = true;
                                countdownActive = true;
                                taskStartTime = Time.time; });
    }

    public void HideSecondLoading(bool withDelay = false)
    {
        secondLoadingCGroup.DOFade(0f, secondLoadingFadeDuration)
                           .SetDelay(withDelay ? firstLoadingMoveDelay : 0f)
                           .OnComplete(() => secondLoadingCGroup.gameObject.SetActive(false));
    }

    public void ShowSecondLoading()
    {
        secondLoadingCGroup.gameObject.SetActive(true);
        secondLoadingCGroup.DOFade(1f, secondLoadingFadeDuration);
    }

    public void SetButtonsInteractable(bool interactable)
    {
        foreach (Button button in buttons)
        {
            button.interactable = interactable;
        }
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        
        popupButton.onClick.AddListener(() => HidePopup());

        for (int i = 0; i < buttons.Count; i++)
        {
            int number = i;
            buttons[i].onClick.AddListener(() => ButtonPressed(number));
        }

        HideSecondLoading(true);

        SetButtonsInteractable(true);
    }

    public void ButtonPressed(int number)
    {
        StartCoroutine(ButtonPressedIE(number));
    }

    public IEnumerator ButtonPressedIE(int number)
    {
        countdownActive = false;
        SetButtonsInteractable(false);

        if (number == levels[currentLevelId].steps[currentTaskId].targetButtonId)
        {
            buttons[number].image.sprite = greenButtonSprite;
            yield return new WaitForSeconds(1f);
            buttons[number].image.sprite = yellowButtonSprite;

            NextStep();
        }
        else
        {
            buttons[number].image.sprite = redButtonSprite;
            ShowPopup("Это не та кнопка,\nпопробуйте ещё раз!");
            yield return new WaitForSeconds(1f);
            buttons[number].image.sprite = yellowButtonSprite;
        }

        yield return null;
    }

    public void SliderReleased()
    {
        if (slider.interactable)
            StartCoroutine(SliderReleasedIE((int)slider.value));
    }

    public IEnumerator SliderReleasedIE(int value)
    {
        slider.interactable = false;
        countdownActive = false;
        slider.interactable = false;

        if (value == levels[currentLevelId].steps[currentTaskId].targetSliderValue)
        {
            Color oldTextColor = sliderTargetText.color;
            sliderTargetText.color = Color.green;
            yield return new WaitForSeconds(1f);
            sliderTargetText.color = oldTextColor;

            NextStep();
        }
        else
        {
            Color oldTextColor = sliderTargetText.color;
            sliderTargetText.color = Color.red;
            ShowPopup("Это не то число,\nпопробуйте ещё раз!");
            yield return new WaitForSeconds(1f);
            sliderTargetText.color = oldTextColor;
        }

        yield return null;
    }
    
    public void NextStep()
    {
        StartCoroutine(NextStepIE());
    }

    IEnumerator NextStepIE()
    {
        SetButtonsInteractable(true);

        buttons[levels[currentLevelId].steps[currentTaskId].targetButtonId].GetComponent<Image>().color = Color.white;

        currentTaskId++;

        if (currentTaskId >= levels[currentLevelId].steps.Count)
        {
            currentTaskId = 0;
            currentLevelId++;

            if (currentLevelId >= levels.Count)
            {
                GameComplete();
                yield break;
            }

            secondLoadingLevelText.text = levels[currentLevelId].levelName;
            secondLoadingText.text = levels[currentLevelId].steps[currentTaskId].taskName;

            ShowSecondLoading();    yield return new WaitForSeconds(secondLoadingFadeDuration);

            yield return new WaitForSeconds(2);
            taskText.text = levels[currentLevelId].steps[currentTaskId].taskName;
            levelNumberText.text = levels[currentLevelId].levelName;
            fillImage.fillAmount = 0f;

            if (levels[currentLevelId].isSlider == false)
            {
                buttonPanel.SetActive(true);
                sliderPanel.SetActive(false);
            }
            else
            {
                buttonPanel.SetActive(false);
                sliderPanel.SetActive(true);
                sliderTargetText.text = levels[currentLevelId].steps[currentTaskId].targetSliderValue.ToString();
            }

            HideSecondLoading();

            yield return new WaitForSeconds(secondLoadingFadeDuration);
            taskStartTime = Time.time;
        }
        else
        {
            taskStartTime = Time.time;
        }

        countdownActive = true;
        taskText.text = levels[currentLevelId].steps[currentTaskId].taskName;
        sliderTargetText.text = levels[currentLevelId].steps[currentTaskId].targetSliderValue.ToString();
        slider.interactable = true;

        bool hasTimeToAnswer = levels[currentLevelId].steps[currentTaskId].timeToAnswer != 0;

        fillImage.gameObject.SetActive(hasTimeToAnswer);
        fillImage.fillAmount = 0f;

        if (hasTimeToAnswer)
        {
            buttons[levels[currentLevelId].steps[currentTaskId].targetButtonId].GetComponent<Image>().color = highlightedButtonColor;
        }

        yield return null;
    }

    void Update()
    {
        if (countdownActive)
        {
            float timeToAnswer = levels[currentLevelId].steps[currentTaskId].timeToAnswer;
            if (timeToAnswer != 0)
            {
                float fill = (Time.time - taskStartTime) / timeToAnswer;
                fillImage.fillAmount = fill;

                if (Time.time - taskStartTime > timeToAnswer)
                {
                    countdownActive = false;
                    ShowPopup("Попробуйте нажимать быстрее!");
                }
            }
        }
    }



    public void GameComplete()
    {
        secondLoadingLevelText.text = "";
        secondLoadingText.text = "Ты прошёл обучение, да прибудет с тобой сила.";
        ShowSecondLoading();
        Debug.Log("COMPLETE");
        enabled = false;
    }
}
