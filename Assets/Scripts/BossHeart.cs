using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BossHeart : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Sprite goodHeart;
    [SerializeField] Sprite brokenHeart;

    public void SetBroken()
    {
        if (image.sprite == brokenHeart) return;

        image.transform.DOPunchScale(Vector3.one * 1.5f, 0.25f);
        image.sprite = brokenHeart;
    }

    public void SetGood()
    {
        if (image.sprite == goodHeart) return;

        image.transform.DOPunchScale(Vector3.one * 1.5f, 0.25f);
        image.sprite = goodHeart;
    }
}
