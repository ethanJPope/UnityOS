using UnityEngine;

public class StartMenuController : MonoBehaviour
{
    [Header("References")]
    public GameObject startMenuPanel;

    private bool isOpen = false;

    private void Start()
    {
        SetStartMenu(false);
    }

    public void ToggleStartMenu()
    {
        SetStartMenu(!isOpen);
    }

    private void SetStartMenu(bool open)
    {
        isOpen = open;

        if (startMenuPanel != null)
        {
            startMenuPanel.SetActive(open);
        }
    }

    public void OpenFileExplorer()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("FileExplorer");
        }
        SetStartMenu(false);
    }

    public void OpenSettings()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("Settings");
        }
        SetStartMenu(false);
    }

    public void OpenNotes()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("Notes");
        }
        SetStartMenu(false);
    }

    public void OnPowerButton()
    {
        Debug.Log("Power menu clicked, you could show a popup here.");
    }
}
