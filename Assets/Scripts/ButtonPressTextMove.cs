using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ButtonPressTextMove : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Button button;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button.interactable)
            text.verticalAlignment = VerticalAlignmentOptions.Geometry;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        text.verticalAlignment = VerticalAlignmentOptions.Middle;
    }
}
