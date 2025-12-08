using UnityEngine;
using UnityEngine.EventSystems;

public class WindowDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public RectTransform windowRect;

    private Vector2 dragStartWindowPos;
    private Vector2 dragStartPointerPos;
    private WindowController windowController;

    private void Awake()
    {
        if (windowRect != null)
        {
            windowController = windowRect.GetComponent<WindowController>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (windowRect == null) return;
        if (windowController != null && windowController.IsMaximized()) return;

        RectTransform canvasRect = windowRect.parent as RectTransform;
        if (canvasRect == null) return;

        dragStartWindowPos = windowRect.anchoredPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out dragStartPointerPos
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (windowRect == null) return;
        if (windowController != null && windowController.IsMaximized()) return;

        RectTransform canvasRect = windowRect.parent as RectTransform;
        if (canvasRect == null) return;

        Vector2 currentPointerPos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out currentPointerPos
        ))
        {
            Vector2 delta = currentPointerPos - dragStartPointerPos;
            windowRect.anchoredPosition = dragStartWindowPos + delta;
        }
    }
}
