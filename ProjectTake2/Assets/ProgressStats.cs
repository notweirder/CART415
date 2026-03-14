using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UI;

public class Hobby
{
    public string hobbyName;
    public int hobbyValue;
    public bool isActive;
    public Color32 hobbyColor;
    
        public Hobby(string hN, Color32 hC)
        {
            hobbyName = hN;
            hobbyValue = 0;
            isActive = false;
            hobbyColor = hC;
        }
}


public class ProgressStats : MonoBehaviour
{

    public static List<Hobby> hobbyList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        hobbyList = new List<Hobby>();
        hobbyList.Add(new Hobby("comics",new Color32(98, 227, 186, 255)));
        hobbyList.Add(new Hobby("movies",new Color32(165, 227, 98, 255)));
        hobbyList.Add(new Hobby("games",new Color32(227, 199, 98, 255)));
        hobbyList.Add(new Hobby("books",new Color32(227, 98, 165, 255)));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHobbyEntryValues(int hV, string hN)
    {
        for (int i = 0; i < hobbyList.Count; i++)
        {
            if (hobbyList[i].hobbyName == hN)
            {
                hobbyList[i].hobbyValue += hV;
            }
        }
    }

    public void UpdateHobbyCharts()
    {
        MeterStats[] meterStatsArray = transform.GetComponentsInChildren<MeterStats>();
        foreach (var entry in meterStatsArray)
        {
            entry.UpdateVal();
        }
        
    }
}
