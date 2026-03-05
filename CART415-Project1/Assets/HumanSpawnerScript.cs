using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanSpawnerScript : MonoBehaviour
{
    public GameObject hContainer;

    public Transform humansParent;

    public GameObject horsey;

    public int count;

    public HorseMover hMover;

    public Transform horseContainer;
    private HumanController hController;

    private bool horseSpawned;

    private List<GameObject> humanList = new();

    private int listLength;

    private GameObject newHorse;

    private GameObject newHuman;

    public Collision2D other;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        horseSpawned = false;
        count = 0;
        listLength = 0;
        StartCoroutine(Launch());
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        //Debug.Log(GameManager.Instance.IsHumanPhase);
        if (!hController.isControllable && GameManager.Instance.IsHumanPhase) StartCoroutine(Launch());
    }


    private IEnumerator Launch()
    {
        newHuman = Instantiate(hContainer, new Vector2(0, 3), Quaternion.identity);
        newHuman.transform.SetParent(humansParent);
        newHuman.name = "Container" + count;
        hController = newHuman.GetComponent<HumanController>();
        yield return new WaitForSeconds(0f);
        count++;
    }
}