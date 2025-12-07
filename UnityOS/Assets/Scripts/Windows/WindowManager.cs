using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    public static WindowManager Instance { get; private set; }

    [Header("Setup")]
    public RectTransform windowsLayer;
    public GameObject baseWindowPrefab;

    private readonly List<WindowController> openWindows = new List<WindowController>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterWindow(WindowController window)
    {
        if (!openWindows.Contains(window))
        {
            openWindows.Add(window);
        }

        BringToFront(window);
    }

    public void UnregisterWindow(WindowController window)
    {
        if (openWindows.Contains(window))
        {
            openWindows.Remove(window);
        }
    }

    public void BringToFront(WindowController window)
    {
        if (window == null) return;

        window.transform.SetAsLastSibling();
    }

    public WindowController OpenWindow(string title)
    {
        if (baseWindowPrefab == null || windowsLayer == null)
        {
            Debug.LogWarning("WindowManager is missing references.");
            return null;
        }

        GameObject windowGO = Instantiate(baseWindowPrefab, windowsLayer);
        WindowController controller = windowGO.GetComponent<WindowController>();

        if (controller != null)
        {
            controller.SetTitle(title);
        }

        return controller;
    }
}
