using System.Collections;
using System.Collections.Generic;
using Netly.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyClient : MonoBehaviour
{
    static DifficultyClient _instance;
    public static DifficultyClient Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DifficultyClient>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] GameObject clientPanelGo;
    

    void Start()
    {
        clientPanelGo.SetActive(true);
    }
}
