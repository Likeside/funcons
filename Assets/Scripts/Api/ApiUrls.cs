public static class ApiUrls
{
    public static string ServerUrl;
    public static string ApiUrl => ServerUrl + "/api";

    public static string LocalesUrl => ApiUrl + "/i18n/locales";
    public static string GameSettingUrl => ApiUrl + $"/game-setting?pLevel";
    public static string PlayerCountUrl => ApiUrl + $"/player-count";
    public static string SystemSettingUrl => ApiUrl + $"/system-setting";
    public static string ScoreUrl => ApiUrl + "/score";
    public static string LocalisationUrl(string localeCode) => ApiUrl + $"/localization?locale={localeCode}";
    public static string QuestionSetUrl(string localeCode) => ApiUrl + $"/question-sets?locale={localeCode}&pLevel";
    public static string QuestionSetUrl(string localeCode, string documentId) => ApiUrl + $"/question-sets/{documentId}?locale={localeCode}&pLevel";
    public static string AvatarNamesUrl(string localeCode) => ApiUrl + $"/avatar-names?locale={localeCode}&pLevel";
    public static string ScoresUrl => ApiUrl + "/score?pLevel"; // TODO: remove this?
    public static string FantsUrl(string localeCode) => ApiUrl + $"/fants?locale={localeCode}&pLevel";
    public static string WhoIsMostUrl(string localeCode) => ApiUrl + $"/who-is-most-questions?locale={localeCode}&pLevel";
    public static string PassTheBombUrl(string localeCode) => ApiUrl + $"/pass-the-bomb-questions?locale={localeCode}&pLevel";
    public static string MiniGamesUrl(string localeCode) => ApiUrl + $"/mini-games?locale={localeCode}&pLevel";
}
