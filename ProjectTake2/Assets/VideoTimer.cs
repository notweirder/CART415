using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class VideoTimer : MonoBehaviour
{

    public UnityEvent SpawnNewButton;

    public Image progressBar;
    public float currentTime;

    public float animLength;

    

    private void Awake()
    {
     StartCoroutine(IncrementProgressBar());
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
        SpawnNewButton.Invoke();
     }
}
    