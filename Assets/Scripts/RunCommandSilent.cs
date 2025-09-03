using System.Diagnostics;
using UnityEngine;
using System.Runtime.InteropServices;

public static class RunCommandSilent
{
    /// <summary>
    /// Executes a shell command silently (without console output).
    /// Works for Linux/macOS (/bin/bash) and Windows (cmd.exe).
    /// </summary>
    /// <param name="command">The command to execute.</param>
    public static void RunCommand(string command)
    {
        try
        {
            Process process = new Process();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                process.StartInfo.FileName = "cmd.exe";
                process.StartInfo.Arguments = $"/c \"{command}\"";
            }
            else
            {
                process.StartInfo.FileName = "/bin/bash";
                process.StartInfo.Arguments = $"-c \"{command}\"";
            }

            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            UnityEngine.Debug.Log($"RunCommand \"{command}\" completed.\nOutput: {output}");

            if (!string.IsNullOrWhiteSpace(error))
            {
                if (process.ExitCode != 0)
                    UnityEngine.Debug.LogError($"FFmpeg error (exit code {process.ExitCode}): {error}");
                else
                    UnityEngine.Debug.Log($"FFmpeg stderr: {error}");
            }
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError($"Exception occurred: {e.Message}");
        }
    }

    public static void RunFFmpegFixAudio(string tempPath, string outputPath)
    {
        string ffmpegPath = "/usr/bin/ffmpeg";
        
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            ffmpegPath = "ffmpeg";
        }

        string arguments = $"-y -fflags +genpts -i \"{tempPath}\" -c:a libmp3lame -b:a 192k -write_xing 0 \"{outputPath}\"";

        var startInfo = new ProcessStartInfo
        {
            FileName = ffmpegPath,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using (var process = new Process())
            {
                process.StartInfo = startInfo;

                process.OutputDataReceived += (sender, args) => { /*if (args.Data != null) UnityEngine.Debug.Log("[FFmpeg Out] " + args.Data);*/ };
                process.ErrorDataReceived += (sender, args) => { /*if (args.Data != null) UnityEngine.Debug.LogError("[FFmpeg Error] " + args.Data);*/ };

                // UnityEngine.Debug.Log("[FFmpeg] Starting process...");
                bool started = process.Start();
                if (!started)
                {
                    UnityEngine.Debug.LogError("[FFmpeg] Process failed to start.");
                    return;
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();
                UnityEngine.Debug.Log($"[FFmpeg] Exit code: {process.ExitCode}");
            }
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            UnityEngine.Debug.LogError($"[FFmpeg Exception] {ex.Message}");
            UnityEngine.Debug.LogError($"Native Error Code: {ex.NativeErrorCode}");
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError($"[FFmpeg Exception] {ex}");
        }
    }
}
