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
        Debug.Log("Maximize is not implemented yet.");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.BringToFront(this);
        }
    }
}
