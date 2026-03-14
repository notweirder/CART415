using UnityEngine;

public class ProgressBarSpawner : MonoBehaviour
{
    public GameObject ProgressBarTemplate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   public void SpawnProgressBar(int indexPos)
   {
       GameObject newProgressBar = Instantiate(ProgressBarTemplate, this.transform);
       newProgressBar.GetComponent<MeterStats>().indexPosition = indexPos;
   }

}
