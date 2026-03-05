using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null) Debug.LogError("ERROR");
            return _instance;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int Score { get; set; }
    public int ScoreTarget { get; set; }

    public int RoundCount { get; set; }
    public bool IsHumanPhase { get; set; }
    public int RoundLength { get; set; }
    public int SpeedIncrease { get; set; }

    private void Awake()
    {
        _instance = this;
        RoundCount = 0;
        IsHumanPhase = true;
        RoundLength = 2;
        SpeedIncrease = 5;
    }


    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        if (RoundCount > 0 && RoundCount % RoundLength == 0) IsHumanPhase = false;

        if (RoundCount == 0 || RoundCount % RoundLength != 0) IsHumanPhase = true;
    }
}