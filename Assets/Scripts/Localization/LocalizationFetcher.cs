using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class LocalizationFetcher
{
    public static async Task<Localization> GetLocalizationAsync(string locale = null)
    {
        Debug.Log("GetLocalisationAsync() locale=" + locale);
        if (locale == null) locale = GameManager.Instance.locale;

        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.LocalisationUrl(locale)))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching localisation data: " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;
            Debug.Log(json);
            Localizations wrapper = JsonUtility.FromJson<Localizations>(json);
            Debug.LogWarning(wrapper.data.Round6Description);
            return wrapper.data;
        }
    }
}

[System.Serializable]
public class Localizations
{
    public Localization data;
}

[System.Serializable]
public class Localization
{
    public string ConfirmButtonText;
    public string ConfirmHoldButtonText;
    public string DeleteButtonText;
    public string EnterButtonText;
    public string StartButtonText;
    public string LoadingDataText;
    public string Combo;
    public string ChooseTheRole;
    public string PlayerConnecting;
    public string Player;
    public string ChooseYourAvatar;
    public string AnswerTime;
    public string TheFastest;
    public string TheSmartest;
    public string TheSportsman;
    public string TheMostAttentive;
    public string CorrectAnswers;
    public string MiniGamesWon;
    public string WrongAnswers;
    public string AreYouReady;
    public string PlayerIsAnswering;
    public string Points;
    public string PointsAccusativeCase;
    public string Correct;
    public string NoAnswer;
    public string Wrong;
    public string UseTheJoystick;
    public string VotesAccusativeCase;
    public string MoveTheJoystickTo7;
    public string TutorialCompleted;
    public string Answer;
    public string InterestingFact;
    public string PressAllTheButtons;
    public string LookAtTheMainScreen;

    public string Round1Description;
    public string Round1Points;
    public string Round1Deduction;

    public string Round2Description;
    public string Round2Points;
    public string Round2Deduction;

    public string Round3Description;
    public string Round3Points;
    public string Round3Deduction;
    
    public string Round4Description;
    public string Round4Points;
    public string Round4Deduction;
    
    public string Round5Description;
    public string Round5Points;
    public string Round5Deduction;
    
    public string Round6Description;
    public string Round6Points;
    public string Round6Deduction;
    
    public string Round7Description;
    public string Round7Points;
    public string Round7Deduction;

    public string PassTheBombDescription;
    public string PassTheBombPoints;
    public string PassTheBombDeduction;

    public string ColorRushDescription;
}