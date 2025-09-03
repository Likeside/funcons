using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class DelayedFadeOut : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] float delay;
    [SerializeField] float duration;


    void Start()
    {
        image.DOFade(0f, duration).SetDelay(delay).OnComplete(() => gameObject.SetActive(false));
    }
}
