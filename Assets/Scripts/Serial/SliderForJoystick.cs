using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderForJoystick : MonoBehaviour
{
    public Slider slider;

    int stepSize;

    [SerializeField] TextMeshProUGUI minText;
    [SerializeField] TextMeshProUGUI maxText;
    [SerializeField] TextMeshProUGUI valueText;

    
    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(delegate { SliderValueChanged(); });
    }
    
    public void SetupSlider(int minValue, int maxValue, int step)
    {
        stepSize = step;

        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.value = minValue;

        minText.text = minValue.ToString();
        maxText.text = maxValue.ToString();
    }

    public void JoystickMoved(int joyValue)
    {
        int newValue = (int)slider.value + stepSize * joyValue;
        newValue = (int)Mathf.Clamp(newValue, slider.minValue, slider.maxValue);
        slider.value = newValue;
    }

    void SliderValueChanged()
    {
        valueText.text = slider.value.ToString();
    }
    
    [ContextMenu("TestSet")]
    public void TestSetSlider()
    {
        SetupSlider(1000, 2000, 5);
    }
}
