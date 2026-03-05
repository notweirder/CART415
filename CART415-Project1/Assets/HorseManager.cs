using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class HorseManager : MonoBehaviour
{
    public GameObject horse;

    public List<GameObject> childrenList = new();
    public List<HorseMover> hMList = new();
    public List<GameObject> horseStaticList = new();
    public GameObject horseStatic;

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
        createFourHorses();
    }

    // Update is called once per frame
    private void Update()
    {
        if (!GameManager.Instance.IsHumanPhase)
        {
            // Debug.Log("--IN HORSE PHASE--");
            // Debug.Log("Passed Round Count");
            // Debug.Log("hMList Length: " + hMList.Count);
            // Debug.Log(hMList[0].hasLaunched);
            if (hMList.Count < 1)
            {
                //IF SCORE COUNT IS GREATER THAN SCORE GOAL, KEEP PLAYING
                if (GameManager.Instance.Score >= GameManager.Instance.ScoreTarget)
                    GameManager.Instance.RoundCount++;
                // ELSE, GAME OVER
                else
                    GameManager.Instance.Score = -100;
                createFourHorses();
                Debug.Log("Back to Human Phase!");
                GameManager.Instance.RoundCount++;
                GameManager.Instance.IsHumanPhase = true;
                return;
            }

            hMList[0].enabled = true;
            if (!hMList[0].hasLaunched) hMList[0].Launch();
            if (hMList[0].isDying)
            {
                Debug.Log("Object Died, deleting");
                Destroy(hMList[0].gameObject);
                childrenList.RemoveAt(0);
                hMList.RemoveAt(0);
                horseStaticList.Clear();
                foreach (var gO in childrenList) Debug.Log(gO);
                //Debug.Log("Newest Child: " + childrenList[0]);
                hMList[0].isDying = false;
            }
        }
    }

    private void createFourHorses()
    {
        while (tempColorArr.Count < 4) tempColorArr.Add(colorArr[Random.Range(0, 4)]);

        colorArr = tempColorArr.ToArray();
        for (var i = 0; i < 4; i++)
        {
            horseStaticList.Add(Instantiate(horseStatic, new Vector3(i * 3 - 5, 5, 0), quaternion.identity, transform));
            horseStaticList[i].name = "horse #" + i;
            sr = horseStaticList[i].GetComponent<SpriteRenderer>();
            sr.color = colorArr[i];
        }

        for (var i = 0; i < 4; i++)
        {
            Debug.Log(transform.GetChild(i).gameObject);
            childrenList.Add(transform.GetChild(i).gameObject);
            hMList.Add(childrenList[i].GetComponent<HorseMover>());
            hMList[i].enabled = false;
        }
    }

    private void SwapStaticForDynamic(GameObject horsey)
    {
        horsey.AddComponent<HorseMover>();
    }
}