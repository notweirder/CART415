using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveSpawner : MonoBehaviour
{
    public GameObject Objective;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnObjectives());
    }
    
    private IEnumerator SpawnObjectives()
    {
        //check to see if there's at least one active hobby
        bool isAtLeastOneHobbyActive = false;
        foreach (var entry in ProgressStats.hobbyList)
        {
            if (entry.isActive)
            {
                isAtLeastOneHobbyActive = true;
            }
        }

        if (isAtLeastOneHobbyActive)
        {
            GameObject newObjective = Instantiate(Objective, this.transform);
            newObjective.GetComponent<ObjectiveScript>().SetValues();
        }
        yield return new WaitForSeconds(4f);
        StartCoroutine(SpawnObjectives());
    }
}
