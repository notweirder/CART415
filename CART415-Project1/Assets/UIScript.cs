using TMPro;
using UnityEngine;

public class UIScript : MonoBehaviour
{
    public TextMeshProUGUI points;
    public TextMeshProUGUI pointsTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        points.text = GameManager.Instance.Score.ToString();
        pointsTarget.text = "Target: " + GameManager.Instance.ScoreTarget;
    }
}