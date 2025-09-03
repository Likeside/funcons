using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public enum TextKey
{
    ConfirmButtonText,
    EnterButtonText,
    DeleteButtonText,
    StartButtonText,
    LoadingDataText,
    Combo,
    ChooseTheRole,
    PlayerConnecting,
    Player,
    ChooseYourAvatar,
    AnswerTime,
    TheFastest,
    TheSmartest,
    TheSportsman,
    TheMostAttentive,
    CorrectAnswers,
    MiniGamesWon,
    WrongAnswers,
    AreYouReady,
    PlayerIsAnswering,
    Points,
    PointsAccusativeCase,
    Correct,
    NoAnswer,
    Wrong,
    UseTheJoystick,
    VotesAccusativeCase,
    MoveTheJoystickTo7,
    TutorialCompleted,
    Answer,
    InterestingFact,
    PressAllTheButtons,
    LookAtTheMainScreen,
    ConfirmHoldButtonText,
    
    Round1Description,
    Round1Points,
    Round1Deduction,

    Round2Description,
    Round2Points,
    Round2Deduction,

    Round3Description,
    Round3Points,
    Round3Deduction,
    
    Round4Description,
    Round4Points,
    Round4Deduction,
    
    Round5Description,
    Round5Points,
    Round5Deduction,

    Round6Description,
    Round6Points,
    Round6Deduction,
    
    Round7Description,
    Round7Points,
    Round7Deduction,

    PassTheBombDescription,
    PassTheBombPoints,
    PassTheBombDeduction,

    ColorRushDescription
}


    [SerializeField] private TextKey key;
    private TMP_Text _textComponent;

    private void Awake() => _textComponent = GetComponent<TMP_Text>();

    private void OnEnable()
    {
        if (LocalizationManager.Instance?.Data != null)
            UpdateText();
        else
            LocalizationManager.OnLocalizationLoaded += UpdateText;
    }

    private void OnDisable()
    {
        LocalizationManager.OnLocalizationLoaded -= UpdateText;
    }

    private void UpdateText()
{
    switch (key)
    {
        case TextKey.ConfirmButtonText:
            _textComponent.text = LocalizationManager.Instance.Data.ConfirmButtonText;
            break;
        case TextKey.ConfirmHoldButtonText:
            _textComponent.text = LocalizationManager.Instance.Data.ConfirmHoldButtonText;
            break;
        case TextKey.EnterButtonText:
            _textComponent.text = LocalizationManager.Instance.Data.EnterButtonText;
            break;
        case TextKey.DeleteButtonText:
            _textComponent.text = LocalizationManager.Instance.Data.DeleteButtonText;
            break;
        case TextKey.StartButtonText:
            _textComponent.text = LocalizationManager.Instance.Data.StartButtonText;
            break;
        case TextKey.LoadingDataText:
            _textComponent.text = LocalizationManager.Instance.Data.LoadingDataText;
            break;
        case TextKey.Combo:
            _textComponent.text = LocalizationManager.Instance.Data.Combo;
            break;
        case TextKey.ChooseTheRole:
            _textComponent.text = LocalizationManager.Instance.Data.ChooseTheRole;
            break;
        case TextKey.PlayerConnecting:
            _textComponent.text = LocalizationManager.Instance.Data.PlayerConnecting;
            break;
        case TextKey.Player:
            _textComponent.text = LocalizationManager.Instance.Data.Player;
            break;
        case TextKey.ChooseYourAvatar:
            _textComponent.text = LocalizationManager.Instance.Data.ChooseYourAvatar;
            break;
        case TextKey.AnswerTime:
            _textComponent.text = LocalizationManager.Instance.Data.AnswerTime;
            break;
        case TextKey.TheFastest:
            _textComponent.text = LocalizationManager.Instance.Data.TheFastest;
            break;
        case TextKey.TheSmartest:
            _textComponent.text = LocalizationManager.Instance.Data.TheSmartest;
            break;
        case TextKey.TheSportsman:
            _textComponent.text = LocalizationManager.Instance.Data.TheSportsman;
            break;
        case TextKey.TheMostAttentive:
            _textComponent.text = LocalizationManager.Instance.Data.TheMostAttentive;
            break;
        case TextKey.CorrectAnswers:
            _textComponent.text = LocalizationManager.Instance.Data.CorrectAnswers;
            break;
        case TextKey.MiniGamesWon:
            _textComponent.text = LocalizationManager.Instance.Data.MiniGamesWon;
            break;
        case TextKey.WrongAnswers:
            _textComponent.text = LocalizationManager.Instance.Data.WrongAnswers;
            break;
        case TextKey.AreYouReady:
            _textComponent.text = LocalizationManager.Instance.Data.AreYouReady;
            break;
        case TextKey.PlayerIsAnswering:
            _textComponent.text = LocalizationManager.Instance.Data.PlayerIsAnswering;
            break;
        case TextKey.Points:
            _textComponent.text = LocalizationManager.Instance.Data.Points;
            break;
        case TextKey.PointsAccusativeCase:
            _textComponent.text = LocalizationManager.Instance.Data.PointsAccusativeCase;
            break;
        case TextKey.Correct:
            _textComponent.text = LocalizationManager.Instance.Data.Correct;
            break;
        case TextKey.NoAnswer:
            _textComponent.text = LocalizationManager.Instance.Data.NoAnswer;
            break;
        case TextKey.Wrong:
            _textComponent.text = LocalizationManager.Instance.Data.Wrong;
            break;
        case TextKey.UseTheJoystick:
            _textComponent.text = LocalizationManager.Instance.Data.UseTheJoystick;
            break;
        case TextKey.VotesAccusativeCase:
            _textComponent.text = LocalizationManager.Instance.Data.VotesAccusativeCase;
            break;
        case TextKey.MoveTheJoystickTo7:
            _textComponent.text = LocalizationManager.Instance.Data.MoveTheJoystickTo7;
            break;
        case TextKey.TutorialCompleted:
            _textComponent.text = LocalizationManager.Instance.Data.TutorialCompleted;
            break;
        case TextKey.Answer:
            _textComponent.text = LocalizationManager.Instance.Data.Answer;
            break;
        case TextKey.InterestingFact:
            _textComponent.text = LocalizationManager.Instance.Data.InterestingFact;
            break;
        case TextKey.PressAllTheButtons:
            _textComponent.text = LocalizationManager.Instance.Data.PressAllTheButtons;
            break;
        case TextKey.LookAtTheMainScreen:
            _textComponent.text = LocalizationManager.Instance.Data.LookAtTheMainScreen;
            break;

        case TextKey.Round1Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round1Description;
            break;
        case TextKey.Round1Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round1Points;
            break;
        case TextKey.Round1Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round1Deduction;
            break;

        case TextKey.Round2Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round2Description;
            break;
        case TextKey.Round2Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round2Points;
            break;
        case TextKey.Round2Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round2Deduction;
            break;

        case TextKey.Round3Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round3Description;
            break;
        case TextKey.Round3Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round3Points;
            break;
        case TextKey.Round3Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round3Deduction;
            break;

        case TextKey.Round4Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round4Description;
            break;
        case TextKey.Round4Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round4Points;
            break;
        case TextKey.Round4Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round4Deduction;
            break;

        case TextKey.Round5Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round5Description;
            break;
        case TextKey.Round5Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round5Points;
            break;
        case TextKey.Round5Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round5Deduction;
            break;

        case TextKey.Round6Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round6Description;
            break;
        case TextKey.Round6Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round6Points;
            break;
        case TextKey.Round6Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round6Deduction;
            break;

        case TextKey.Round7Description:
            _textComponent.text = LocalizationManager.Instance.Data.Round7Description;
            break;
        case TextKey.Round7Points:
            _textComponent.text = LocalizationManager.Instance.Data.Round7Points;
            break;
        case TextKey.Round7Deduction:
            _textComponent.text = LocalizationManager.Instance.Data.Round7Deduction;
            break;

        case TextKey.PassTheBombDescription:
            _textComponent.text = LocalizationManager.Instance.Data.PassTheBombDescription;
            break;
        case TextKey.PassTheBombPoints:
            _textComponent.text = LocalizationManager.Instance.Data.PassTheBombPoints;
            break;
        case TextKey.PassTheBombDeduction:
            _textComponent.text = LocalizationManager.Instance.Data.PassTheBombDeduction;
            break;
        case TextKey.ColorRushDescription:
            _textComponent.text = LocalizationManager.Instance.Data.ColorRushDescription;
            break;
    }
    Debug.Log("Updated text to " + _textComponent.text, gameObject);
}

}