using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VideoTextController : MonoBehaviour
{

    public TextMeshProUGUI text;

    public List<string> textLog = new List<string>();

    public int counter;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        counter = 0;
        textLog.Add("a");
        textLog.Add("b");
        textLog.Add("c");
        text.text = textLog[0];

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool IncrementText()
    {
        counter++;
        if (counter<textLog.Count)
        {
            text.text = textLog[counter];
            return true;
        }

        return false;
    }
}
