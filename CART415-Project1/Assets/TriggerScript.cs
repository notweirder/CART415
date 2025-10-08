using System;
using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public class TriggerScript : MonoBehaviour
{
    private Vector3 dist;
    public BoxCollider2D bc2d;

    public bool isObjectBelow;
    private GameObject parent;
    public GameObject tempGO;
    public Transform objectBelow;

    public bool isFalling;


    private Rigidbody2D rbParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isFalling = false;
        isObjectBelow = false;
        parent = transform.parent.gameObject;
        bc2d = GetComponent<BoxCollider2D>();
        rbParent = parent.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        dist = parent.transform.position - new Vector3(0, 1, 0);
        bc2d.transform.position = dist;
        
    }

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        isObjectBelow = true;
        objectBelow = other.transform;
        //Debug.Log(other.gameObject.transform.parent);

        //&& other.transform.parent.name != transform.parent.parent.name
        
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        isObjectBelow = false;
    }
}

