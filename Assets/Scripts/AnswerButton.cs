using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerButton : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI answerText;
    [SerializeField] Button button;
    
    public Button Button { get { return button; } }
    

    public void SetAnswerText(string text)
    {
        answerText.text = text;
    }

    public void AddToAnswerText(string text)
    {
        answerText.text = answerText.text + text;
    }
}
