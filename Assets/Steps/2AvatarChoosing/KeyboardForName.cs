using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardForName : MonoBehaviour
{
    static KeyboardForName _instance;
    public static KeyboardForName Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<KeyboardForName>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }
    
    [SerializeField] TextMeshProUGUI nameText;

    Vector2Int selectedButtonId;
    
    [SerializeField] List<KeyboardButton> keyboardButtons1;
    [SerializeField] List<KeyboardButton> keyboardButtons2;
    [SerializeField] List<KeyboardButton> keyboardButtons3;
    [SerializeField] List<List<KeyboardButton>> keyboardButtons = new();

    [SerializeField] Button deleteButton;
    [SerializeField] Button enterButton;
    [SerializeField] Button confirmButton;
    

    void Awake()
    {
        if (GameManager.Instance.IsServer)
        {
            gameObject.SetActive(false);
            return;
        }

        selectedButtonId = new Vector2Int(0, 0);

        keyboardButtons.Add(keyboardButtons1);
        keyboardButtons.Add(keyboardButtons2);
        keyboardButtons.Add(keyboardButtons3);

        Debug.LogWarning(keyboardButtons[selectedButtonId.y]);

        deleteButton.onClick.AddListener(() => DeletePressed());
        enterButton.onClick.AddListener(() => EnterPressed());
        
        if (SerialManager.Instance == null) return;
        SerialManager.Instance.OnJoystickX += KeyboardX;
        SerialManager.Instance.OnJoystickY += KeyboardY;
    }

    void OnDestroy()
    {
        if (SerialManager.Instance == null) return;
        SerialManager.Instance.OnJoystickX -= KeyboardX;
        SerialManager.Instance.OnJoystickY -= KeyboardY;
    }

    void Start()
    {
        UpdateHighlight();   
    }

    void Update()
    {
        confirmButton.interactable = nameText.text.Length > 0;
    }

    public void LetterPressed(string letter)
    {
        nameText.text += letter;
        AvatarChoiceClient.Instance.chosenPlayerName = nameText.text;
    }

    void EnterPressed()
    {
        keyboardButtons[selectedButtonId.y][selectedButtonId.x].Press();
    }

    public void DeletePressed()
    {
        if (nameText.text.Length > 0)
        {
            nameText.text = nameText.text[..^1];
            AvatarChoiceClient.Instance.chosenPlayerName = nameText.text;
        }
    }

    void KeyboardX(int value)
    {
        if (value != 0)
        {
            selectedButtonId.Set(selectedButtonId.x + value, selectedButtonId.y);

            if (selectedButtonId.x > keyboardButtons[selectedButtonId.y].Count) selectedButtonId.Set(0, selectedButtonId.y);
            else if (selectedButtonId.x < 0) selectedButtonId.Set(keyboardButtons[selectedButtonId.y].Count - 1, selectedButtonId.y);
            
            UpdateHighlight();
        }
    }

    void KeyboardY(int value)
    {
        if (value != 0)
        {
            selectedButtonId.Set(selectedButtonId.x, selectedButtonId.y + value);

            if (selectedButtonId.y > keyboardButtons.Count - 1) selectedButtonId.Set(selectedButtonId.x, 0);
            if (selectedButtonId.y < 0) selectedButtonId.Set(selectedButtonId.x, keyboardButtons.Count - 1);

            int newX = Mathf.Clamp(selectedButtonId.x, 0, keyboardButtons[selectedButtonId.y].Count - 1);
            selectedButtonId.Set(newX, selectedButtonId.y);

            UpdateHighlight();
        }
    }

    void UpdateHighlight()
    {
        foreach (List<KeyboardButton> keyboardButtonList in keyboardButtons)
        {
            foreach (KeyboardButton keyboardButton in keyboardButtonList)
            {
                keyboardButton.ToggleHighlight(false);
            }
        }

        Debug.Log(selectedButtonId.y);
        Debug.Log(selectedButtonId.x);
        Debug.Log(keyboardButtons[selectedButtonId.y]);
        Debug.Log(keyboardButtons[selectedButtonId.y][selectedButtonId.x]);
        
        keyboardButtons[selectedButtonId.y][selectedButtonId.x].ToggleHighlight(true);
    }
}
