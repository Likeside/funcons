using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    public const string RoundIntroductionEnded = "RoundIntroductionEnded";
    public const string FadeOutLoadingScreen = "DisableLoadingScreen";
    public const string ChangeStepEventName = "ChangeStep";
    public const string SetClientIdEventName = "SetClientId";
    public const string AvatarChangedEventName = "AvatarChanged";
    public const string AvatarChosenEventName = "AvatarChosen";
    public const string AvatarNameEventName = "AvatarName";
    public const string ClientReadyEventName = "ClientReady";
    public const string LocaleChosenEventName = "LocaleChosen";
    public const string SendScoreEventName = "SendScore";
    public const string SetVotesEventName = "SetVotes";
    public const string TutorialCompleted = "TutorialCompleted";
    public const string RulesRead = "RulesRead";
    public const string DisplayNextQuestion = "DisplayNextQuestion";
    public const string SaveWrongSimpleQuestion = "SaveWrongSimpleQuestion";
    public const string AnswerPressed = "AnswerPressed";
    public const string SliderPressed = "SliderPressed";
    public const string ShowIfAnswerCorrectEvent = "ShowIfAnswerCorrectEvent";
    public const string ScoresReadyEventName = "ScoresReady";
    public const string DisplayFantEventName = "DisplayFant";
    public const string StopDisplayingCorrectAnswerEventName = "StopDisplayingCorrectAnswer";

    public const string DisplayNextCREventName = "DisplayNextColorRush";
    public const string AnswerPressedCREventName = "AnswerPressedColorRush";
    public const string ShowIfAnswerCorrectCREventName = "ShowIfAnswerCorrectEventCR";
    public const string DisplayScoresCREventName = "DisplayScoresColorRush";
    
    public const string DisplayNextWIMEventName = "DisplayNextWhoIsMost";
    
    public const string ToggleSerialEventName = "ToggleSerial";
    public const string LaunchMiniGEventName = "LaunchMiniG";
    public const string CloseMiniGEventName = "CloseMiniG";
}
