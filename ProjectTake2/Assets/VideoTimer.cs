using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class VideoTimer : MonoBehaviour
{

    public GameObject video;
    public Image progressBar;
    public float currentTime;

    public float animLength;

    public bool isContinue;
    
    public TextMeshProUGUI ContinueText;
    public VideoTextController VideoTextController;

    public VideoStats VideoStats;
    public ProgressStats ProgressStats;
    public ProgressBarSpawner ProgressBarSpawner;
    
    private void Awake()
    {
        ProgressStats = Resources.FindObjectsOfTypeAll<ProgressStats>()[0]; 
        ProgressBarSpawner = Resources.FindObjectsOfTypeAll<ProgressBarSpawner>()[0]; 
        StartCoroutine(IncrementProgressBar());
    }

    private void Update()
    {
        //if the timer is done and the space bar is pressed
        if (Input.GetKey(KeyCode.Space) && isContinue)
        {
            //if the video is not done
            if (VideoTextController.IncrementText())
            {
                isContinue = false;
                ContinueText.enabled = false;
                StartCoroutine(IncrementProgressBar());
            }
            //if the video is done
            else
            {
                ProgressStats.UpdateHobbyEntryValues(VideoStats.rewardValue,VideoStats.rewardCategory);
                for (int i = 0; i < ProgressStats.hobbyList.Count; i++)
                {
                    if (VideoStats.rewardCategory == ProgressStats.hobbyList[i].hobbyName && ProgressStats.hobbyList[i].isActive == false)
                    {
                        ProgressBarSpawner.SpawnProgressBar(i);
                        ProgressStats.hobbyList[i].isActive = true;
                    }
                }
                ProgressStats.UpdateHobbyCharts();
                Destroy(video);
            }
        }
    }
    
    

    public IEnumerator IncrementProgressBar()
     { 
         currentTime = 0;
         progressBar.fillAmount = 0;
        while (progressBar.fillAmount < 1)
        {
            currentTime += Time.deltaTime;
            progressBar.fillAmount = Mathf.Lerp(0f, 1f, currentTime/animLength);
            yield return null;
        }

        isContinue = true;
        ContinueText.enabled = true;
     }
    
    
}
    