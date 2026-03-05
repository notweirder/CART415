using System.Collections.Generic;
using UnityEngine;

public class StaticHorseSpawner : MonoBehaviour
{
    public GameObject horseStatic;

    public List<GameObject> horseStaticList = new();

    public SpriteRenderer sr;

    private Color[] colorArr =
    {
        new Color32(209, 134, 148, 255), new Color32(176, 134, 209, 255), new Color32(209, 180, 134, 255),
        new Color32(134, 209, 141, 255)
    };

    public HashSet<Color> tempColorArr = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
    }
}