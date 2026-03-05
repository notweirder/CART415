using UnityEngine;
using Random = UnityEngine.Random;

public class MareSpawner : MonoBehaviour
{
    public GameObject mare;

    private GameObject[] mareArr;

    private float mareX, mareY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        mareArr[0] = Instantiate(mare, transform);
        mareArr[1] = Instantiate(mare, transform);
        mareArr[2] = Instantiate(mare, transform);
        mareArr[3] = Instantiate(mare, transform);

        for (var i = 0; i < 4; i++)
        {
            mareX = (i + 1) * 10 + Random.Range(0, 10);
            mareArr[i].transform.position = new Vector3(mareX, 0, 0);
        }
    }

    // Update is called once per frame
    private void Update()
    {
    }
}