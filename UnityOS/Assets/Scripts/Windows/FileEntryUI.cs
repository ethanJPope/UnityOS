using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileEntryUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Image iconImage;

    private FileItem item;
    private FileExplorerWindowController owner;

    public void Setup(FileItem data, FileExplorerWindowController controller)
    {
        item = data;
        owner = controller;

        if (nameText != null)
        {
            nameText.text = data.name;
        }

        if (iconImage != null)
        {
            switch (data.type)
            {
                case FileItemType.Folder:
                    iconImage.color = new Color(1f, 0.9f, 0.5f); // folder tint
                    break;
                case FileItemType.Image:
                    iconImage.color = new Color(0.7f, 0.9f, 1f);
                    break;
                case FileItemType.Text:
                    iconImage.color = new Color(0.8f, 0.8f, 0.8f);
                    break;
                default:
                    iconImage.color = Color.white;
                    break;
            }
        }
    }

    public void OnClicked()
    {
        if (owner != null && item != null)
        {
            owner.OnFileClicked(item);
        }
    }
}
