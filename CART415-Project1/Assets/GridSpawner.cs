using UnityEngine;

public class GridSpawner : MonoBehaviour
{
    public GameObject obj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        for (var i = 0; i < 5; i++)
        for (var j = 0; j < 5; j++)
            Instantiate(obj, new Vector2(i * 2, j * 2), transform.rotation, transform);
    }

    // Update is called once per frame
    private void Update()
    {
    }
}