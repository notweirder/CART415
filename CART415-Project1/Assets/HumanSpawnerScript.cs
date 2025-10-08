using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanSpawnerScript : MonoBehaviour
{
    private HumanController hController;

    public GameObject hContainer;

    private GameObject newHuman;

    private List<GameObject> humanList = new List<GameObject>();

    private int listLength;

    public Collision2D other;

    private int count;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = 0;
        listLength = 0;
       StartCoroutine(Launch());
    }

    // Update is called once per frame
    void Update()
    {
        if (!hController.isControllable)
        {
            StartCoroutine(Launch());
        }
    }
    
    

    private IEnumerator Launch()
    {
        newHuman = Instantiate(hContainer, new Vector2(0, 3), Quaternion.identity);
        newHuman.name = "Container" + count;
        hController = newHuman.GetComponent<HumanController>();
        yield return new WaitForSeconds(0f);
        count++;
    }
}
