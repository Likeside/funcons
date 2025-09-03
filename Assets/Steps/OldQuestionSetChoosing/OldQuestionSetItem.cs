using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class OldQuestionSetItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descText;
    [SerializeField] Image fillImage;

    public void SetData(string setName, string setDesc)
    {
        nameText.text = setName;
        descText.text = setDesc;
    }

    public void SetFill(float fillAmount)
    {
        fillImage.DOFillAmount(fillAmount, 1f);
    }
}
