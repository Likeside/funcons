using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using System.Linq;

public class UdpSender : MonoBehaviour
{
    private const int AfterSendDelay = 100;

    [ContextMenu("SendData Test")]
    public static async void SendDataTest()
    {
        await SendUdpToLightsAsync("light=3");
    }

    public static async UniTask SendUdpCommandAsync(string message, string ipAddress, int port)
    {
#if UNITY_EDITOR
        if (GameManager.Instance.SendUdpFromEditor)
#endif
            using (UdpClient udpClient = new())
            {
                try
                {
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    IPEndPoint endpoint = new(IPAddress.Parse(ipAddress), port);
                    await udpClient.SendAsync(data, data.Length, endpoint);
                    Debug.Log($"UDP sent to {ipAddress}:{port} -> {message}");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error sending UDP ({message}) to {ipAddress}:{port} -> {ex.Message}");
                }

                await UniTask.Delay(AfterSendDelay);
            }
    }

    public static async UniTask SendCommandsToIpsAsync(string message, List<string> ipAddresses, int port)
    {
        var tasks = new UniTask[ipAddresses.Count];

        for (int i = 0; i < ipAddresses.Count; i++)
        {
            tasks[i] = SendUdpCommandAsync(message, ipAddresses[i], port);
        }

        await UniTask.WhenAll(tasks);

        Debug.Log($"UDP message ({message}) sent.");
    }

    /// <summary> Send to all the ips from the list. </summary>
    public static async UniTask SendUdpToLightsAsync(string message, bool spotAsWell = true)
    {
        Debug.Log("SendUdpToLightsAsync() " + message);
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
        {
            if (spotAsWell) await SendUdpToSpotAsync(message);
            string numberOnly = message.Replace("spot=", "");
            numberOnly = numberOnly.Replace("focus=", "");
            numberOnly = numberOnly.Replace("light=", "");
            SerialManager.Instance.WriteCRLF(numberOnly);
        }
        else
        {
            // TODO add spotAsWell
            await SendCommandsToIpsAsync(message, GameManager.Instance.lightIps, GameManager.Instance.arduinoPort);
        }
    }

    /// <summary> Send to the last ip from the list only. </summary>
    public static async UniTask SendUdpToSpotAsync(string message)
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Orange && message.Contains("focus"))
        {
            message.Replace("focus", "spot");
        }

        Debug.Log("SendUdpToSpotAsync() " + message);
        await SendUdpCommandAsync(message, GameManager.Instance.lightIps.Last(), GameManager.Instance.arduinoPort);
    }

    /// <summary> Number starts from 1. </summary>
    public static async UniTask SpotLightAsync(int playerNumber)
    {
        string command = $"spot={playerNumber}";

        if (GameManager.Instance.playerCount.ClientType == ClientType.Orange)
        {
            command.Replace("spot", "focus");
        }
        else if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
        {
            command.Replace("spot", "focus"); // TODO будет переделано при появлении спот света
        }

        Debug.Log("SpotLightAsync() " + command);
        await SendUdpCommandAsync(command, GameManager.Instance.lightIps.Last(), GameManager.Instance.arduinoPort);
    }

    /// <summary> Number starts from 1. </summary>
    public static async UniTask FocusLightAsync(int playerNumber)
    {
        string command = $"focus={playerNumber}";

        if (GameManager.Instance.playerCount.ClientType == ClientType.Orange)
        {
            command.Replace("focus", "spot");
        }

        Debug.Log("FocusLightAsync() " + command);
        await SendUdpCommandAsync(command, GameManager.Instance.lightIps.Last(), GameManager.Instance.arduinoPort);
    }

    public enum SpotLightColor { Off = 0, Red = 1, Green = 2, Yellow = 3 }
    public static async UniTask SpotLightColorAsync(int playerNumber, SpotLightColor spotLightColor)
    {
        string command = $"spot={playerNumber},{(int)spotLightColor}";
        await SendUdpCommandAsync(command, GameManager.Instance.lightIps.Last(), GameManager.Instance.arduinoPort);
    }

    public static async UniTask SpotLightColorAsync(List<int> playerIds, SpotLightColor spotLightColor)
    {
        foreach (int playerId in playerIds)
        {
            await SpotLightColorAsync(playerId + 1, spotLightColor);
        }
    }

    public static async UniTask SpotLightColorAllAsync(SpotLightColor spotLightColor)
    {
        for (int i = 0; i < GameManager.Instance.maxPlayerCount; i++)
        {
            if (GameManager.Instance.playerCount.Clients[i] == true)
            {
                await SpotLightColorAsync(i + 1, spotLightColor);
            }
        }
    }

    public static void StartCalibration()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync($"learn,{GameManager.Instance.systemSettings.SpotLightCount},{GameManager.Instance.targetPlayerCount}").Forget();
        else
            SendUdpToSpotAsync("spot=5").Forget(); // TODO в будущем Максиму нужно переписать все головы на новую систему
    }
 
    public static void NextCalibration()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync("l_next").Forget();
        else
            SendUdpToSpotAsync("spot=10").Forget();
    }
    
    public static void Up()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync("l_up").Forget();
        else
            SendUdpToSpotAsync("spot=8").Forget();
    }
    
    public static void Down()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync("l_down").Forget();
        else
            SendUdpToSpotAsync("spot=9").Forget();
    }
    
    public static void Left()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync("l_left").Forget();
        else
            SendUdpToSpotAsync("spot=7").Forget();
    }
    
    public static void Right()
    {
        if (GameManager.Instance.playerCount.ClientType == ClientType.Raspberry)
            SendUdpToSpotAsync("l_right").Forget();
        else
            SendUdpToSpotAsync("spot=6").Forget();
    }
}
