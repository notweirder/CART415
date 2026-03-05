using System.Collections.Generic;
using UnityEngine;

public class TutManager : MonoBehaviour
{
    public GameObject TutContainer;
    public List<TutorialItem> tutPrompts = new();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        tutPrompts.Add(new TutorialItem(0, 45, "At the top are the mares. Every placement will tick down their timer"));
        tutPrompts.Add(new TutorialItem(0, 45, "Once their timer reaches zero, they will fall"));
        tutPrompts.Add(new TutorialItem(120, -79,
            "Mares fall straight down. If they hit a matching colour, you begin controlling them"));
        tutPrompts.Add(new TutorialItem(120, -79, "Using the arrow keys, move the mare to consume matching colours"));
        tutPrompts.Add(new TutorialItem(120, -79,
            "If they ever touch a non-matching colour, they will end their combo and score points"));
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void OnMouseUp()
    {
    }

    public class TutorialItem
    {
        public string text;
        public float xPos;
        public float yPos;

        public TutorialItem(float xP, float yP, string txt)
        {
            xPos = xP;
            yPos = yP;
            text = txt;
        }
    }
}