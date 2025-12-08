using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    public static WindowManager Instance { get; private set; }

    [Header("Setup")]
    public RectTransform windowsLayer;
    public GameObject baseWindowPrefab;

    [Header("App Prefabs")]
    public GameObject notesWindowPrefab;
    public GameObject fileExplorerWindowPrefab;
    public GameObject imageViewerWindowPrefab;
    public GameObject textPreviewWindowPrefab;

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

    public WindowController OpenWindow(string appId)
    {
        if (windowsLayer == null)
        {
            Debug.LogWarning("WindowManager is missing windowsLayer reference.");
            return null;
        }

        GameObject prefabToUse = baseWindowPrefab;
        string windowTitle = appId;

        if (appId == "Notes" && notesWindowPrefab != null)
        {
            prefabToUse = notesWindowPrefab;
            windowTitle = "Notepad";
        }
        else if (appId == "ImageViewer" && imageViewerWindowPrefab != null)
        {
            prefabToUse = imageViewerWindowPrefab;
            windowTitle = "Image Viewer";
        }
        else if (appId == "TextPreview" && textPreviewWindowPrefab != null)
        {
            prefabToUse = textPreviewWindowPrefab;
            windowTitle = "Text Preview";
        }
        else if (appId == "FileExplorer")
        {
            prefabToUse = fileExplorerWindowPrefab;
            windowTitle = "File Explorer";
        }
        else if (appId == "Settings")
        {
            windowTitle = "Settings";
        }

        if (prefabToUse == null)
        {
            Debug.LogWarning("No window prefab assigned for " + appId);
            return null;
        }

        GameObject windowGO = Instantiate(prefabToUse, windowsLayer);
        WindowController controller = windowGO.GetComponent<WindowController>();

        if (controller != null)
        {
            controller.SetTitle(windowTitle);
        }

        return controller;
    }

}
