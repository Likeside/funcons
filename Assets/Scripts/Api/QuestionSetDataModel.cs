[System.Serializable]
public class QuizResponse
{
    public QuizData[] data;
}

[System.Serializable]
public class QuizResponseSingle
{
    public QuizData data;
}

[System.Serializable]
public class QuizData
{
    public int id;
    public string documentId;
    public string Name;
    public string Description;
    public string Round_1_name;
    public string Round_2_name;
    public string Round_3_name;
    public string Round_4_name;
    public string Round_5_name;
    public string Round_6_name;
    public string Round_7_name;
    public int Round1AnswerTimeSeconds;
    public int Round2AnswerTimeSeconds;
    public int Round3AnswerTimeSeconds;
    public int Round4AnswerTimeSeconds;
    public int Round5AnswerTimeSeconds;
    public int Round6AnswerTimeSeconds;
    public int Boss_time_in_seconds;
    public int Round1Score;
    public int Round2Score;
    public int Round3Score;
    public int Round4Score;
    public int Round5Score;
    public int Round6Score;
    public SimpleQuestion[] Simple_questions_1;
    public SimpleQuestion[] Simple_questions_2;
    public VideoQuestion[] Video_questions_3;
    public VideoQuestion[] Video_questions_4;
    public SimpleQuestionWNumber[] Simple_questions_w_number_5;
    public VideoQuestionWNumber[] Video_questions_w_number_5;
    public SimpleQuestion[] Simple_questions_6;
    public VideoQuestion[] Video_questions_6;
    public BossQuestion[] Boss_questions_7;
    public MiniGame Mini_game_1;
    public MiniGame Mini_game_2;
    public MiniGame Mini_game_3;
    public ApiSound GreetingsAudio;
    public ApiSound SmartestAwardVoiceover;
    public ApiSound FastestAwardVoiceover;
    public ApiSound SportsmanAwardVoiceover;
    public ApiSound AttentiveAwardVoiceover;
    public ApiSound TutorialVoiceover;
    public ApiSound Round1Voiceover;
    public ApiSound Round2Voiceover;
    public ApiSound Round3Voiceover;
    public ApiSound Round4Voiceover;
    public ApiSound Round5Voiceover;
    public ApiSound Round6Voiceover;
    public ApiSound RoundBossVoiceover;
    public ApiSound AwardsVoiceover;
    public int MaxBossQuestions;
}

[System.Serializable]
public class SimpleQuestion
{
    public int id;
    public string documentId;
    public string Question;
    public string Correct_answer;
    public WrongAnswerSimple[] Wrong_answer;
    public ApiSound Voiceover;
    public ApiImage Image;
    public string FantText;
    public ApiSound FantVoiceover;
}

[System.Serializable]
public class WrongAnswerSimple
{
    public string Text;
}

[System.Serializable]
public class SimpleQuestionWNumber
{
    public int id;
    public string documentId;
    public string Question;
    public int Correct_answer;
    public int MinValue;
    public int MaxValue;
    public int Step;
    public ApiSound Voiceover;
    public string FantText;
    public ApiSound FantVoiceover;
}

[System.Serializable]
public class VideoQuestion
{
    public int id;
    public string documentId;
    public string Question_name;
    public string Correct_answer;
    public ApiVideo Question;
    public float Pause_at_seconds;
    public WrongAnswerSimple[] Wrong_answer;
    public string FantText;
    public ApiSound FantVoiceover;
}

[System.Serializable]
public class VideoQuestionWNumber
{
    public int id;
    public string documentId;
    public string Question_name;
    public int Correct_answer;
    public int MinValue;
    public int MaxValue;
    public int Step;
    public float? Pause_at_seconds;
    public ApiVideo Question;
    public string FantText;
    public ApiSound FantVoiceover;
}

[System.Serializable]
public class BossQuestion
{
    public int id;
    public string documentId;
    public string Question;
    public string Correct_answer;
    public WrongAnswerSimple[] Wrong_answer;
    public ApiSound Voiceover;
}

[System.Serializable]
public class MiniGame
{
    public int id;
    public string documentId;
    public string Name;
    public ApkFile Apk_file;
}
