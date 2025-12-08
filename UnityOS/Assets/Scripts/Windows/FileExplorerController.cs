using UnityEngine;

public class FileExplorerController : MonoBehaviour
{
    public void OpenImageSample()
    {
        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("ImageViewer");
        }
    }

    public void OpenTextSample()
    {
        if(WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("Notes");
        }
    }
}
