using UnityEngine;

public class AppBootstrap : MonoBehaviour
{
    private void Start()
    {

        if (WindowManager.Instance != null)
        {
            WindowManager.Instance.OpenWindow("File Explorer");
            WindowManager.Instance.OpenWindow("Settings");
        }

    }
}
