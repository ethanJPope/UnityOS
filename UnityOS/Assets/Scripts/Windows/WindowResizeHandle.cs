using UnityEngine;
using UnityEngine.EventSystems;

public class WindowResizeHandle : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public RectTransform windowRect;
    public Vector2 minSize = new Vector2(400f, 250f);

    private Vector2 startSize;
    private Vector2 startPointerPos;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (windowRect == null) return;

        RectTransform parentRect = windowRect.parent as RectTransform;
        if (parentRect == null) return;

        startSize = windowRect.sizeDelta;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out startPointerPos
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (windowRect == null) return;

        RectTransform parentRect = windowRect.parent as RectTransform;
        if (parentRect == null) return;

        Vector2 currentPointerPos;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out currentPointerPos
        ))
        {
            return;
        }

        Vector2 delta = currentPointerPos - startPointerPos;

        float newWidth = startSize.x + delta.x;
        float newHeight = startSize.y + delta.y;

        newWidth = Mathf.Max(minSize.x, newWidth);
        newHeight = Mathf.Max(minSize.y, newHeight);

        windowRect.sizeDelta = new Vector2(newWidth, newHeight);
    }
}
