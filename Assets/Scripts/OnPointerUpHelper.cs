using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 

public class OnPointerUpHelper : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    bool pressed = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (pressed == true)
        {
            //GameManager.Instance.SliderReleased();
        }

        pressed = false;
    }
}
