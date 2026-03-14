using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContinueButtonSpawner : MonoBehaviour
{
    public GameObject button;

    public GameObject spawnedButton;
    
    public VideoTextController parentText;

    public VideoTimer VideoTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    public void SpawnButton()
    { 
        spawnedButton = Instantiate(button,transform);
      // spawnedButton.GetComponent<Button>().onClick.AddListener(() =>
      // {
      //     if (!parentText.IncrementText())
      //     {
      //         Destroy(this.transform.parent.gameObject);
      //     }
      // });
      //
      // spawnedButton.GetComponent<Button>().onClick.AddListener(() =>
      // {
      //     VideoTimer.StartCoroutine(VideoTimer.IncrementProgressBar());});
      // spawnedButton.GetComponent<Button>().onClick.AddListener(()=>{Destroy(spawnedButton);});
      
    }
    
    

}
