using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardButton : MonoBehaviour
{
    [SerializeField] KeyboardForName keyboardForName;
    [SerializeField] TextMeshProUGUI text;

    Color baseColor;
    [SerializeField] Color highlightColor;
    Image image;

    public void Press()
    {
        keyboardForName.LetterPressed(text.text);
    }

    void Awake()
    {
        image = GetComponent<Image>();
        baseColor = image.color;
    }

    public void ToggleHighlight(bool state)
    {
        if (state == false)
            image.color = baseColor;
        else
            image.color = highlightColor;
    }
}
