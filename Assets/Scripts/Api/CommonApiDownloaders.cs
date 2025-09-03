using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

public class CommonApiDownloaders : MonoBehaviour
{    
    public static async Task<Texture2D> DownloadImage(string url)
    {
        using (UnityWebRequest imageRequest = UnityWebRequestTexture.GetTexture(url))
        {
            UnityWebRequestAsyncOperation operation = imageRequest.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (imageRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error downloading image from url: (" + url + ") " + imageRequest.error);
                return null;
            }

            Texture2D avatarTexture = DownloadHandlerTexture.GetContent(imageRequest);
            return avatarTexture;
        }
    }

    public static async Task<AudioClip> DownloadAudio(string url, string outputPath = null)
    {
        Debug.Log("Downloading audio " + url);
        if (outputPath == null)
        {
            outputPath = ExtensionMethods.GetUniqueFilename(Path.Join(Application.persistentDataPath, Path.GetFileName(url)));
        }
        string tempPath = outputPath + ".tmp";

        if (File.Exists(tempPath))
            File.Delete(tempPath);

        // Download the raw audio file first
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to download audio: " + request.error);
                return null;
            }

            File.WriteAllBytes(tempPath, request.downloadHandler.data);
            Debug.Log($"Raw audio downloaded to {tempPath}");
        }

        // Fix or convert using ffmpeg
        RunCommandSilent.RunFFmpegFixAudio(tempPath, outputPath);

        // Clean up temp file
        if (File.Exists(tempPath)) File.Delete(tempPath);

        // Load the fixed audio
        using (UnityWebRequest audioRequest = UnityWebRequestMultimedia.GetAudioClip("file://" + outputPath, AudioType.MPEG))
        {
            UnityWebRequestAsyncOperation operation = audioRequest.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (audioRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to load fixed audio: " + audioRequest.error);
                return null;
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(audioRequest);
            Debug.Log($"Fixed AudioClip loaded from {outputPath}");

            // Clean up audio
            // if (File.Exists(outputPath)) File.Delete(outputPath);

            return clip;
        }
    }
    
    public static async Task<string> DownloadVideo(string url, string videoPath)
    {
        if (File.Exists(videoPath))
        {
            Debug.Log($"Video {videoPath} already exists, not downloading");
        }
        else
        {
            UnityWebRequest request = UnityWebRequest.Get(url);
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
            await Task.Yield();
            
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to download video: " + request.error);
                return null;
            }

            File.WriteAllBytes(videoPath, request.downloadHandler.data);
            Debug.Log($"Video downloaded and saved to {videoPath}");
        }

        if (Path.GetExtension(videoPath) != ".webm")
        {
            #if UNITY_STANDALONE_LINUX && !UNITY_EDITOR
                string convertedVideoPath = Path.ChangeExtension(videoPath, ".webm");
                if (!File.Exists(convertedVideoPath))
                {
                    string command = $"ffmpeg -i $'{videoPath}' -c:v libvpx -b:v 1500k -c:a libvorbis -y $'{convertedVideoPath}'";
                    RunCommandSilent.RunCommand(command);
                }
                else
                {
                    Debug.Log($"Video is already converted, skippng: {convertedVideoPath}");
                }
                videoPath = convertedVideoPath;
            #endif
        }

        return videoPath;
    }
}