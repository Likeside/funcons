using UnityEngine;
using System.Diagnostics;
using System.Threading.Tasks;


// pkill -9 "^Quiz"


public class SSHManager : MonoBehaviour
{
    static string username = "user";
    static string password = "1234";

    public async static void ExecuteCommand(string command, string hostname)
    {
        UnityEngine.Debug.Log("SSH executing: " + command);
        await SendSSHCommandAsync(hostname, username, password, command);
    }

    private async static Task SendSSHCommandAsync(string host, string user, string pass, string command)
    {
        Process process = new Process();

        // Example for Linux/macOS (requires 'sshpass' installed)
        #if UNITY_EDITOR || UNITY_STANDALONE
            if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
            {
                process.StartInfo.FileName = "plink.exe";
                process.StartInfo.Arguments = $"-ssh -pw {pass} {user}@{host} {command}";
            }
            else
            {
                // macOS/Linux Editor or Build
                process.StartInfo.FileName = "sshpass";
                process.StartInfo.Arguments = $"-p {pass} ssh -o StrictHostKeyChecking=no {user}@{host} {command}";
            }
        #endif

        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.CreateNoWindow = true;

        var output = new System.Text.StringBuilder();
        var error = new System.Text.StringBuilder();

        process.OutputDataReceived += (sender, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                output.AppendLine(e.Data);
        };
        process.ErrorDataReceived += (sender, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                error.AppendLine(e.Data);
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await Task.Run(() => process.WaitForExit());

        if (output.Length > 0)
            UnityEngine.Debug.Log($"Output: {output}");
        if (error.Length > 0)
            UnityEngine.Debug.LogError($"Error: {error}");
    }
}