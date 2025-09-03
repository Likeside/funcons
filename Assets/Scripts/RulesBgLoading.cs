using TMPro;
using UnityEngine;

public class RulesBgLoading : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI pointsText;
    [SerializeField] TextMeshProUGUI deductionText;
    [SerializeField] Animation animation1;
    [SerializeField] AnimationClip animWInstructions;
    [SerializeField] AnimationClip animDefault;

    void Awake()
    {
        if (GameManager.Instance.IsClient) LedSendManager.SendWaitingForAnswer();

        switch (GameManager.Instance.CurrentGameStep)
        {
            case GameManager.GameStep.Round1:
                descriptionText.text = LocalizationManager.Instance.Data.Round1Description;

                pointsText.text = LocalizationManager.Instance.Data.Round1Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round1Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round1Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round1Score.ToString());
                break;

            case GameManager.GameStep.Round2:
                descriptionText.text = LocalizationManager.Instance.Data.Round2Description;

                pointsText.text = LocalizationManager.Instance.Data.Round2Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round2Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round2Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round2Score.ToString());
                break;

            case GameManager.GameStep.Round3:
                descriptionText.text = LocalizationManager.Instance.Data.Round3Description;

                pointsText.text = LocalizationManager.Instance.Data.Round3Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round3Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round3Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round3Score.ToString());
                break;

            case GameManager.GameStep.Round4:
                descriptionText.text = LocalizationManager.Instance.Data.Round4Description;

                pointsText.text = LocalizationManager.Instance.Data.Round4Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round4Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round4Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round4Score.ToString());
                break;

            case GameManager.GameStep.Round5:
                descriptionText.text = LocalizationManager.Instance.Data.Round5Description;

                pointsText.text = LocalizationManager.Instance.Data.Round5Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round5Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round5Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round5Score.ToString());
                break;

            case GameManager.GameStep.Round6:
                descriptionText.text = LocalizationManager.Instance.Data.Round6Description;
                descriptionText.text = descriptionText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round6Score.ToString());

                pointsText.text = LocalizationManager.Instance.Data.Round6Points;
                pointsText.text = pointsText.text.Replace("{round_score}", GameManager.Instance.chosenQuiestionSet.Round6Score.ToString());

                deductionText.text = LocalizationManager.Instance.Data.Round6Deduction;
                deductionText.text = deductionText.text.Replace("{round_penalty}", GameManager.Instance.chosenQuiestionSet.Round6Score.ToString());
                break;

            case GameManager.GameStep.Round7:
                descriptionText.text = LocalizationManager.Instance.Data.Round7Description;

                pointsText.text = LocalizationManager.Instance.Data.Round7Points;

                deductionText.text = LocalizationManager.Instance.Data.Round7Deduction;
                break;
                
        }
    }
}
