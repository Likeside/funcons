using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Networking;

public class QuestionSetFetcher : MonoBehaviour
{
    static bool checkAudio = false;

    static QuestionSetFetcher _instance;
    public static QuestionSetFetcher Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<QuestionSetFetcher>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    // QuizResponse quizResponse = await GetQuizDataAsync();

    public async Task<QuizResponse> GetQuizDataAsync()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiUrls.QuestionSetUrl(GameManager.Instance.locale)))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            
            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching quiz data: " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;

            QuizResponse quizResponse = JsonUtility.FromJson<QuizResponse>(json);
            return quizResponse;
        }
    }

    public static async Task<QuizData> GetOneQuizDataAsync(string documentId, bool asClient)
    {
        Debug.Log("GetOneQuizDataAsync");
        string url = ApiUrls.QuestionSetUrl(GameManager.Instance.locale, documentId);
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            
            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error fetching quiz data from " + url + "  " + request.error);
                return null;
            }

            string json = request.downloadHandler.text;
            Debug.Log(json);

            QuizResponseSingle quizResponse = JsonUtility.FromJson<QuizResponseSingle>(json);
            QuizData quizData = quizResponse.data;

            if (GameManager.Instance.IsServer) // donwload audio on server
            {
// Phrases
                if (quizData.GreetingsAudio.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.GreetingsAudio.url);
                    quizData.GreetingsAudio.audioClip = clip;
                }

// Rounds
                if (quizData.TutorialVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.TutorialVoiceover.url);
                    quizData.TutorialVoiceover.audioClip = clip;
                }
                
                if (quizData.Round1Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round1Voiceover.url);
                    quizData.Round1Voiceover.audioClip = clip;
                }
                
                if (quizData.Round2Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round2Voiceover.url);
                    quizData.Round2Voiceover.audioClip = clip;
                }
                
                if (quizData.Round3Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round3Voiceover.url);
                    quizData.Round3Voiceover.audioClip = clip;
                }
                
                if (quizData.Round4Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round4Voiceover.url);
                    quizData.Round4Voiceover.audioClip = clip;
                }
                
                if (quizData.Round5Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round5Voiceover.url);
                    quizData.Round5Voiceover.audioClip = clip;
                }
                
                if (quizData.Round6Voiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.Round6Voiceover.url);
                    quizData.Round6Voiceover.audioClip = clip;
                }
                
                if (quizData.RoundBossVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.RoundBossVoiceover.url);
                    quizData.RoundBossVoiceover.audioClip = clip;
                }
                
                if (quizData.AwardsVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.AwardsVoiceover.url);
                    quizData.AwardsVoiceover.audioClip = clip;
                }

// Awards
                if (quizData.SmartestAwardVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.SmartestAwardVoiceover.url);
                    quizData.SmartestAwardVoiceover.audioClip = clip;
                }

                if (quizData.FastestAwardVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.FastestAwardVoiceover.url);
                    quizData.FastestAwardVoiceover.audioClip = clip;
                }
                
                if (quizData.AttentiveAwardVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.AttentiveAwardVoiceover.url);
                    quizData.AttentiveAwardVoiceover.audioClip = clip;
                }
                
                if (quizData.SportsmanAwardVoiceover.url != null)
                {
                    AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + quizData.SportsmanAwardVoiceover.url);
                    quizData.SportsmanAwardVoiceover.audioClip = clip;
                }
            }

// Quiestions
            foreach (SimpleQuestion simpleQuestion in quizData.Simple_questions_1)
            {
                if (GameManager.Instance.IsServer)
                {
                    if (simpleQuestion.Voiceover.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.Voiceover.url);
                        simpleQuestion.Voiceover.audioClip = clip;
                        if (checkAudio)
                        {
                            Debug.Log($"Checking audio {clip} {clip.name} {clip.length}");
                            SoundManager.Instance.PlayPhrase(clip);
                        }
                    }
                    if (simpleQuestion.Image.url != null)
                    {
                        Texture2D texture2D = await CommonApiDownloaders.DownloadImage(ApiUrls.ServerUrl + simpleQuestion.Image.url);
                        simpleQuestion.Image.texture = texture2D;
                    }
                    if (simpleQuestion.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.FantVoiceover.url);
                        simpleQuestion.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (SimpleQuestion simpleQuestion in quizData.Simple_questions_2)
            {
                if (GameManager.Instance.IsServer)
                {
                    if (simpleQuestion.Voiceover.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.Voiceover.url);
                        simpleQuestion.Voiceover.audioClip = clip;
                    }
                    if (simpleQuestion.Image.url != null)
                    {
                        Texture2D texture2D = await CommonApiDownloaders.DownloadImage(ApiUrls.ServerUrl + simpleQuestion.Image.url);
                        simpleQuestion.Image.texture = texture2D;
                    }
                    if (simpleQuestion.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.FantVoiceover.url);
                        simpleQuestion.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (VideoQuestion videoQuestion in quizData.Video_questions_3)
            {
                if (GameManager.Instance.IsServer)
                {
                    string pathOnDisk = ExtensionMethods.GetUniqueFilename(Path.Join(Application.persistentDataPath, videoQuestion.Question.id + videoQuestion.Question.name));
                    pathOnDisk = await CommonApiDownloaders.DownloadVideo(ApiUrls.ServerUrl + videoQuestion.Question.url, pathOnDisk);
                    if (!string.IsNullOrEmpty(pathOnDisk)) videoQuestion.Question.pathOnDisk = pathOnDisk;
                 
                    if (videoQuestion.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + videoQuestion.FantVoiceover.url);
                        videoQuestion.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (VideoQuestion videoQuestion in quizData.Video_questions_4)
            {
                if (GameManager.Instance.IsServer)
                {
                    string pathOnDisk = ExtensionMethods.GetUniqueFilename(Path.Join(Application.persistentDataPath, videoQuestion.Question.id + videoQuestion.Question.name));
                    pathOnDisk = await CommonApiDownloaders.DownloadVideo(ApiUrls.ServerUrl + videoQuestion.Question.url, pathOnDisk);
                    if (!string.IsNullOrEmpty(pathOnDisk)) videoQuestion.Question.pathOnDisk = pathOnDisk;
             
                    if (videoQuestion.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + videoQuestion.FantVoiceover.url);
                        videoQuestion.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (SimpleQuestionWNumber simpleQuestionWNumber in quizData.Simple_questions_w_number_5)
            {
                if (GameManager.Instance.IsServer)
                {
                    if (simpleQuestionWNumber.Voiceover.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestionWNumber.Voiceover.url);
                        simpleQuestionWNumber.Voiceover.audioClip = clip;
                    }
                    if (simpleQuestionWNumber.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestionWNumber.FantVoiceover.url);
                        simpleQuestionWNumber.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (VideoQuestionWNumber videoQuestionWNumber in quizData.Video_questions_w_number_5)
            {
                if (GameManager.Instance.IsServer)
                {
                    string pathOnDisk = ExtensionMethods.GetUniqueFilename(Path.Join(Application.persistentDataPath, videoQuestionWNumber.Question.id + videoQuestionWNumber.Question.name));
                    pathOnDisk = await CommonApiDownloaders.DownloadVideo(ApiUrls.ServerUrl + videoQuestionWNumber.Question.url, pathOnDisk);
                    if (!string.IsNullOrEmpty(pathOnDisk)) videoQuestionWNumber.Question.pathOnDisk = pathOnDisk;
                    
                    if (videoQuestionWNumber.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + videoQuestionWNumber.FantVoiceover.url);
                        videoQuestionWNumber.FantVoiceover.audioClip = clip;
                    }
                }
            }

            foreach (SimpleQuestion simpleQuestion in quizData.Simple_questions_6)
            {
                if (GameManager.Instance.IsServer)
                {
                    if (simpleQuestion.Voiceover.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.Voiceover.url);
                        simpleQuestion.Voiceover.audioClip = clip;
                    }
                    if (simpleQuestion.FantVoiceover?.url != null)
                    {
                        AudioClip clip = await CommonApiDownloaders.DownloadAudio(ApiUrls.ServerUrl + simpleQuestion.FantVoiceover.url);
                        simpleQuestion.FantVoiceover.audioClip = clip;
                    }
                    if (simpleQuestion.Image.url != null)
                    {
                        Texture2D texture2D = await CommonApiDownloaders.DownloadImage(ApiUrls.ServerUrl + simpleQuestion.Image.url);
                        simpleQuestion.Image.texture = texture2D;
                    }
                }
            }

            foreach (VideoQuestion videoQuestion in quizData.Video_questions_6)
            {
                if (GameManager.Instance.IsServer)
                {
                    string pathOnDisk = ExtensionMethods.GetUniqueFilename(Path.Join(Application.persistentDataPath, videoQuestion.Question.id + videoQuestion.Question.name));
                    pathOnDisk = await CommonApiDownloaders.DownloadVideo(ApiUrls.ServerUrl + videoQuestion.Question.url, pathOnDisk);
                    if (!string.IsNullOrEmpty(pathOnDisk)) videoQuestion.Question.pathOnDisk = pathOnDisk;
                }
            }

            return quizData;
        }
    }
}