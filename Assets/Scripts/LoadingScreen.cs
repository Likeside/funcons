using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen InstanceOnScene
    {
        get { return FindFirstObjectByType<LoadingScreen>(FindObjectsInactive.Include); }
    }
    
    float fadeTime = 0.5f;
    public bool isDone = false;

    [SerializeField] bool firstMakeWhite = false;

    [SerializeField] bool fadeOutOnStart = true;


    void Start()
    {
        if (fadeOutOnStart == false) return;

        FadeOut();
    }

    public void SetSprite(Sprite newSprite)
    {
        GetComponent<Image>().sprite = newSprite;
    } 

    public void FadeOut()
    {
        if (firstMakeWhite)
        {
            GetComponent<Image>().DOColor(Color.white, fadeTime);
            GetComponent<CanvasGroup>().DOFade(0f, fadeTime).SetDelay(1f + fadeTime).OnComplete(() => { gameObject.SetActive(false); isDone = true; });
        }
        else
        {
            GetComponent<CanvasGroup>().DOFade(0f, fadeTime).SetDelay(1f).OnComplete(() => { gameObject.SetActive(false); isDone = true; });
        }
    }

    public void DoWhite()
    {
        GetComponent<Image>().DOColor(Color.white, fadeTime);
    }
}
