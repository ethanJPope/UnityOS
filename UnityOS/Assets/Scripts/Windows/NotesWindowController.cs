using TMPro;
using UnityEngine;

public class NotesWindowController : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField notesInputField;

    private const string PlayerPrefsKey = "UnityOS_DefaultNote";

    private void Start()
    {
        if (notesInputField == null)
        {
            Debug.LogWarning("NotesWindowController has no input field reference.");
            return;
        }

        if (PlayerPrefs.HasKey(PlayerPrefsKey))
        {
            notesInputField.text = PlayerPrefs.GetString(PlayerPrefsKey);
        }
        else
        {
            notesInputField.text = string.Empty;
        }
    }

    public void SaveNote()
    {
        if (notesInputField == null) return;

        PlayerPrefs.SetString(PlayerPrefsKey, notesInputField.text);
        PlayerPrefs.Save();
        Debug.Log("Note saved.");
    }

    private void OnDestroy()
    {
        if (notesInputField == null) return;

        PlayerPrefs.SetString(PlayerPrefsKey, notesInputField.text);
        PlayerPrefs.Save();
    }
}
