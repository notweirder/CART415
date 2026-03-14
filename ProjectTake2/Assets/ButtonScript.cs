using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Random = UnityEngine.Random;


public class ButtonScript : MonoBehaviour
{
    
    public VideoSpawner VideoSpawner;

    public Button buttonTest;

    public string buttonCategory;

    public int minPoints, maxPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get the single VideoSpawner script in the scene
        VideoSpawner = Resources.FindObjectsOfTypeAll<VideoSpawner>()[0];
        
        buttonTest.onClick.AddListener(SpawnVideoFromButton);

    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnVideoFromButton()
    {
        //Spawns a random video with a range of 1 to 11 points
        VideoSpawner.SpawnVideo(Random.Range(minPoints,maxPoints+1),buttonCategory);
    }
    
}
