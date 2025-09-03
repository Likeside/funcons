using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkipToStageScroll : MonoBehaviour
{
    [SerializeField] Button buttonPrefab;
    [SerializeField] Transform contentT;

    void Start()
    {
        foreach (GameManager.GameStep step in Enum.GetValues(typeof(GameManager.GameStep)))
        {
            Button button = Instantiate(buttonPrefab, contentT);
            button.GetComponentInChildren<TextMeshProUGUI>().text = step.ToString();
            MyTcpServer.Instance.SendEvent(NetworkManager.ChangeStepEventName, step.ToString());
            button.onClick.AddListener(() => GameManager.Instance.ChangeGameStep(step));
        }
    }
}
