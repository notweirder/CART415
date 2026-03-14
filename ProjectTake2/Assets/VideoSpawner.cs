using System;
using UnityEngine;

public class VideoSpawner : MonoBehaviour
{
    public GameObject myVideo;
     public void SpawnVideo(int rV, string rC)
    {
        //instantiates new video GameObject and sets its values
        GameObject newVideo = Instantiate(myVideo, this.transform);
        newVideo.transform.GetComponent<VideoStats>().UpdateValues(rV, rC);
    }
}
