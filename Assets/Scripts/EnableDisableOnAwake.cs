using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableDisableOnAwake : MonoBehaviour
{
    [Header("Всё применяется последовательно по порядку")]
    [SerializeField] List<GameObject> enableOnAwake = new List<GameObject>();
    [SerializeField] List<GameObject> disableOnAwake = new List<GameObject>();

    [SerializeField] List<GameObject> enableInEditor = new List<GameObject>();
    [SerializeField] List<GameObject> disableInEditor = new List<GameObject>();

    [SerializeField] List<GameObject> enableInBuild = new List<GameObject>();
    [SerializeField] List<GameObject> disableInBuild = new List<GameObject>();

    [SerializeField] List<GameObject> enableInRound1 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound2 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound3 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound4 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound5 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound6 = new List<GameObject>();
    [SerializeField] List<GameObject> enableInRound7 = new List<GameObject>();


    void Awake()
    {        
        Application.targetFrameRate = 60;
        
        Debug.Log(Application.persistentDataPath);
        
        foreach (GameObject obj in enableOnAwake)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        foreach (GameObject obj in disableOnAwake)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(false);
        }

#if UNITY_EDITOR
        foreach (GameObject obj in enableInEditor)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }
        foreach (GameObject obj in disableInEditor)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(false);
        }
#else
        foreach (GameObject obj in enableInBuild)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }
        foreach (GameObject obj in disableInBuild)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(false);
        }
#endif

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round1)
        foreach (GameObject obj in enableInRound1)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round2 || GameManager.Instance?.CurrentGameStep == GameManager.GameStep.DisplayingScores1)
        foreach (GameObject obj in enableInRound2)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round3)
        foreach (GameObject obj in enableInRound3)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round4 || GameManager.Instance?.CurrentGameStep == GameManager.GameStep.DisplayingScores3)
        foreach (GameObject obj in enableInRound4)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round5)
        foreach (GameObject obj in enableInRound5)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round6 || GameManager.Instance?.CurrentGameStep == GameManager.GameStep.DisplayingScores5)
        foreach (GameObject obj in enableInRound6)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }

        if (GameManager.Instance?.CurrentGameStep == GameManager.GameStep.Round7)
        foreach (GameObject obj in enableInRound7)
        {
            if (obj == null)
            {
                Debug.LogError("Object does not exist!");
                continue;
            }
            obj.SetActive(true);
        }
    }

    void Update()
    {
        // Delete serial code from PlayerPrefs
        /*
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.Space))
        {
            PlayerPrefs.SetString("serialCode", "");
        }
        */
    }
}
