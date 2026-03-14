using UnityEngine;

public class VideoStats : MonoBehaviour
{
    public int rewardValue;

    public string rewardCategory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void UpdateValues(int rV, string rC)
    {
        rewardValue = rV;
        rewardCategory = rC;
    }
    
}
