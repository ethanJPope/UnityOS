using UnityEngine;
using TMPro;
using System;

public class ClockDisplay : MonoBehaviour
{
    public TMP_Text text;
    void Update()
    {
        text.text = DateTime.Now.ToString("h:mm tt"); 
    }
}
