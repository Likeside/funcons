using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Netly;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class OldQuestionSetManager : MonoBehaviour
{
    static OldQuestionSetManager _instance;
    public static OldQuestionSetManager Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<OldQuestionSetManager>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    public bool questionSetChosen;
    [SerializeField] GameObject serverPanelGo;
    [SerializeField] List<QuestionSetItem> questionSetItems;

    int[] votes = Enumerable.Repeat(-1, 4).ToArray();


    [SerializeField] GameObject choicePanelGo;
    [SerializeField] GameObject detailsPanelGo;
    [SerializeField] TextMeshProUGUI chosenSetNameText;
    [SerializeField] TextMeshProUGUI chosenSetDetailsText;

    QuizResponse quizResponse;

    async void Start()
    {
        MyTcpServer.Instance.OnEvent += VotesReceivedEvent;
        serverPanelGo.SetActive(true);

        quizResponse = await QuestionSetFetcher.Instance.GetQuizDataAsync();

        questionSetItems[0].SetData(quizResponse.data[0].Name, quizResponse.data[0].Description);
        questionSetItems[1].SetData(quizResponse.data[1].Name, quizResponse.data[1].Description);
        questionSetItems[2].SetData(quizResponse.data[2].Name, quizResponse.data[2].Description);
    }

    void OnDestroy()
    {
        MyTcpServer.Instance.OnEvent -= VotesReceivedEvent;
    }

    public void VotesReceivedEvent(string eventName, string data)
    {
        if (eventName == NetworkManager.SetVotesEventName)
        {
            int clientId = int.Parse(data.Split(",")[0]);
            int votedFor = int.Parse(data.Split(",")[1]);

            votes[clientId] = votedFor;

            bool allReady = true;
            for (int i = 0; i < MyTcpServer.Instance.clients.Count; i++)
            {
                if (votes[i] == -1)
                    allReady = false;
            }

            if (allReady)
                Completed().Forget();
        }
    }

    async UniTask Completed()
    {
        int[] votedFor = new int[3];

        for (int i = 0; i < MyTcpServer.Instance.clients.Count; i++)
        {
            Debug.LogWarning(votes[i]);
            votedFor[votes[i]]++;
        }

        for (int i = 0; i < questionSetItems.Count; i++)
        {
            float fill = (float)votedFor[i] / (float)MyTcpServer.Instance.clients.Count;
            questionSetItems[i].SetFill(fill);
        }

        await UniTask.Delay(5000);

        int maxValue = votedFor.Max();
        int maxIndex = Array.IndexOf(votedFor, maxValue);

        chosenSetNameText.text = quizResponse.data[maxIndex].Name;
        chosenSetDetailsText.text = $"{quizResponse.data[maxIndex].Round_1_name}\n{quizResponse.data[maxIndex].Round_2_name}\n{quizResponse.data[maxIndex].Round_3_name}\n{quizResponse.data[maxIndex].Round_4_name}\n{quizResponse.data[maxIndex].Round_5_name}\n{quizResponse.data[maxIndex].Round_6_name}\n{quizResponse.data[maxIndex].Round_7_name}\n";

        choicePanelGo.SetActive(false);
        detailsPanelGo.SetActive(true);

        await UniTask.Delay(5000);


        questionSetChosen = true;
    }
}
