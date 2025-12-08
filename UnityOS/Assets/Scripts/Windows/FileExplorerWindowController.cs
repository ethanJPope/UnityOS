using System;
using System.Collections.Generic;
using UnityEngine;

public class FileExplorerWindowController : MonoBehaviour
{
    [Header("UI")]
    public Transform fileArea;               // Parent of file entries (FileArea)
    public FileEntryUI fileEntryPrefab;      // Prefab for entries

    [Header("Folder contents")]
    public FileItem[] rootItems;
    public FileItem[] documentsItems;
    public FileItem[] picturesItems;

    private string currentFolderKey = "Root";

    private void Start()
    {
        ShowFolder("Root");
    }

    public void OnDocumentsClicked()
    {
        ShowFolder("Documents");
    }

    public void OnPicturesClicked()
    {
        ShowFolder("Pictures");
    }

    public void OnRootClicked()
    {
        ShowFolder("Root");
    }

    public void OnFileClicked(FileItem item)
    {
        if (WindowManager.Instance == null) return;

        switch (item.type)
        {
            case FileItemType.Image:
                WindowManager.Instance.OpenWindow("ImageViewer");
                break;

            case FileItemType.Text:
                WindowManager.Instance.OpenWindow("Notes");
                break;

            case FileItemType.Folder:
                ShowFolder(item.payload);
                break;

            case FileItemType.About:
                WindowManager.Instance.OpenWindow("AboutUnityOS");
                break;
        }
    }

    private void ShowFolder(string folderKey)
    {
        currentFolderKey = folderKey;

        for (int i = fileArea.childCount - 1; i >= 0; i--)
        {
            Destroy(fileArea.GetChild(i).gameObject);
        }

        FileItem[] itemsToShow = GetItemsForFolder(folderKey);

        if (itemsToShow == null) return;

        foreach (var item in itemsToShow)
        {
            var entry = Instantiate(fileEntryPrefab, fileArea);
            entry.Setup(item, this);
        }
    }

    private FileItem[] GetItemsForFolder(string folderKey)
    {
        switch (folderKey)
        {
            case "Root":
                return rootItems;
            case "Documents":
                return documentsItems;
            case "Pictures":
                return picturesItems;
            default:
                return null;
        }
    }
}

[Serializable]
public class FileItem
{
    public string name;
    public FileItemType type;
    public string payload;
}

public enum FileItemType
{
    Folder,
    Image,
    Text,
    About
}
