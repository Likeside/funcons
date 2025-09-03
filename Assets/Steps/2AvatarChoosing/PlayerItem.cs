using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerItem : MonoBehaviour
{
    [SerializeField] RawImage rawImage;
    [SerializeField] Image image;
    [SerializeField] Image backgroundImage;
    public Image crownImage;
    [SerializeField] TextMeshProUGUI nameText;
    public bool ready = false;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI starsText;
    public TextMeshProUGUI heartsText;

    public GameObject pedestal;
    public GameObject crown;


    public void SetPlayerData(Texture2D avatarTexture, string nickname)
    {
        Debug.Log("SetPlayerData " + avatarTexture + " " + nickname);
        SetPlayerAvatar(avatarTexture);
        SetPlayerName(nickname);

        nameText.text = nickname;
    }

    public void SetPlayerName(string nickname)
    {
        nameText.text = nickname;
    }

    public void SetPlayerAvatar(Texture2D avatarTexture)
    {
        if (rawImage != null)
        {
            rawImage.texture = avatarTexture;
            rawImage.SizeToParent();
        }

        if (image != null)
        {
            //Debug.Log(avatarTexture.width);
            Sprite sprite = avatarTexture.ToSprite();
            image.sprite = sprite;
            Debug.Log(sprite);
            image.preserveAspect = true;
        }
    }

    public void DisplaySavedAvatarName(int playerId)
    {
        SetPlayerData(GameManager.Instance.avatarTextures[playerId], GameManager.Instance.playerNames[playerId]);
    }

    public void SetBackgroundImage(Texture2D texture2D)
    {
        Sprite sprite = texture2D.ToSprite();
        backgroundImage.sprite = sprite;
    }
}
