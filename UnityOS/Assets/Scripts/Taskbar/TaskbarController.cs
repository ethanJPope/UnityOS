using UnityEngine;

public class TaskbarController : MonoBehaviour
{
    public void OnFileExploerClicked()
    {
        if(WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("FileExplorer");
        }
    }

    public void OnSettingsClicked()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("Settings");
        }
    }

    public void OnNotesClicked()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("Notes");
        }
    }

}
