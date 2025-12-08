using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class WindowController : MonoBehaviour, IPointerDownHandler
{
    [Header("References")]
    public RectTransform windowRect;
    public GameObject contentArea;
    public TextMeshProUGUI titleText;

    private bool isMinimized = false;

    private bool isMaximized = false;
    private Vector2 savedAnchoredPosition;
    private Vector2 savedSizeDelta;
    private Vector2 savedAnchorMin;
    private Vector2 savedAnchorMax;
    private Vector2 savedPivot;

    private void Reset()
    {
        if (windowRect == null)
            windowRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.RegisterWindow(this);
        }
    }

    public void SetTitle(string title)
    {
        if (titleText != null)
        {
            titleText.text = title;
        }
    }

    public void CloseWindow()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.UnregisterWindow(this);
        }

        Destroy(gameObject);
    }

    public void ToggleMinimize()
    {
        if (contentArea == null) return;

        isMinimized = !isMinimized;
        contentArea.SetActive(!isMinimized);
    }

    public void ToggleMaximize()
    {
        if (windowRect == null) return;

        if (!isMaximized)
        {
            savedAnchoredPosition = windowRect.anchoredPosition;
            savedSizeDelta = windowRect.sizeDelta;
            savedAnchorMin = windowRect.anchorMin;
            savedAnchorMax = windowRect.anchorMax;
            savedPivot = windowRect.pivot;

            windowRect.anchorMin = Vector2.zero;
            windowRect.anchorMax = Vector2.one;
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.anchoredPosition = Vector2.zero;
            windowRect.sizeDelta = Vector2.zero;

            isMaximized = true;
        }
        else
        {
            windowRect.anchorMin = savedAnchorMin;
            windowRect.anchorMax = savedAnchorMax;
            windowRect.pivot = savedPivot;
            windowRect.sizeDelta = savedSizeDelta;
            windowRect.anchoredPosition = savedAnchoredPosition;

            isMaximized = false;
        }
    }

    public bool IsMaximized()
    {
        return isMaximized;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.BringToFront(this);
        }
    }
}
