using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class WindowDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public RectTransform windowRect;

    private Vector2 dragStartWindowPos;
    private Vector2 dragStartPointerPos;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if(windowRect == null) return;

        RectTransform canvasRect = windowRect.parent as RectTransform;

        dragStartWindowPos = windowRect.anchoredPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, eventData.pressEventCamera, out dragStartPointerPos);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(windowRect == null) return;
        RectTransform canvasRect = windowRect.parent as RectTransform;

        Vector2 currentPointerPos;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, eventData.pressEventCamera, out currentPointerPos))
        {
            Vector2 pointerDelta = currentPointerPos - dragStartPointerPos;
            windowRect.anchoredPosition = dragStartWindowPos + pointerDelta;
        }
    }
}
