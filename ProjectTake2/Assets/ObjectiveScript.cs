using System.Collections;
using TMPro;
using UnityEngine;

public class ObjectiveScript : MonoBehaviour
{

    public int currentValue;
    public int goalValue;
    public string goalTitleText;
    public string goalDescriptionText;

    public TextMeshProUGUI myTitleText;
    public TextMeshProUGUI myDescriptionText;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetValues()
    {
       
        Hobby myHobby;
        //spawn an objective if there's at least one active hobby
        
            do
            {
                myHobby = ProgressStats.hobbyList[Random.Range(0, ProgressStats.hobbyList.Count)];
            } while (!myHobby.isActive);

            currentValue = 0;
            goalValue = Random.Range(1, 4);
            goalTitleText = "New Goal";
            goalDescriptionText = "Increase " + myHobby.hobbyName + " by " + goalValue; 
            myTitleText.text = goalTitleText;
            myDescriptionText.text = goalDescriptionText + " (" + currentValue + "/" + goalValue + ")";
        
    }
}
