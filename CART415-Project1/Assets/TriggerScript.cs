using UnityEngine;

public class TriggerScript : MonoBehaviour
{
    public BoxCollider2D bc2d;

    public bool isObjectBelow;
    public GameObject tempGO;
    public Transform objectBelow;

    public bool isFalling;
    private Vector3 dist;
    private GameObject parent;


    private Rigidbody2D rbParent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        isFalling = false;
        isObjectBelow = false;
        parent = transform.parent.gameObject;
        bc2d = GetComponent<BoxCollider2D>();
        rbParent = parent.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        dist = parent.transform.position - new Vector3(0, 1, 0);
        bc2d.transform.position = dist;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        isObjectBelow = true;
        if (!isFalling) objectBelow = other.transform;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        isObjectBelow = false;
    }
}