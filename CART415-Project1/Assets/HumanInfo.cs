using UnityEngine;
using Random = UnityEngine.Random;

public class HumanInfo : MonoBehaviour
{
    public SpriteRenderer sr;

    private readonly Color[] colorArr =
    {
        new Color32(209, 134, 148, 255), new Color32(176, 134, 209, 255), new Color32(209, 180, 134, 255),
        new Color32(134, 209, 141, 255)
    };

    private Color green = new Color32(134, 209, 141, 255);
    private Color purple = new Color32(176, 134, 209, 255);
    private Color red = new Color32(209, 134, 148, 255);

    private Color yellow = new Color32(209, 180, 134, 255);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        sr.color = colorArr[Random.Range(0, 4)];
    }


    // Update is called once per frame
    private void Update()
    {
    }
}