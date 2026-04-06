using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class DayManager : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI DateTimeText;
    DateTime Todaynow;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Todaynow = DateTime.Now;
        DateTimeText.text = Todaynow.ToString("yyyy/MM/dd");
    }

    
}
