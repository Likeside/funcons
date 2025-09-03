using System.Collections;
using System.Collections.Generic;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionSetClient : MonoBehaviour
{
    static QuestionSetClient _instance;
    public static QuestionSetClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<QuestionSetClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject clientPanelGo;
    [SerializeField] List<Button> setButtons;

    void Start()
    {
        clientPanelGo.SetActive(true); 

        setButtons[0].onClick.AddListener(() => { SetChosen(0); });
        setButtons[1].onClick.AddListener(() => { SetChosen(1); });
        setButtons[2].onClick.AddListener(() => { SetChosen(2); });
    }

    void SetChosen(int setId)
    {
        MyTcpClient.Instance.SendEvent(NetworkManager.SetVotesEventName, $"{GameManager.Instance.ClientId},{setId}");

        foreach (Button button in setButtons)
        {
            button.interactable = false;
        }
    }
}
