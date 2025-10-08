using System;
using System.Collections;
using UnityEngine;

public class HorseMover : MonoBehaviour
{
    private float coyoteTimeCounter = 0;
    private float coyoteTime = 2f;
    
    public float distIntoHuman = 0.05f;
        public float waitTime = 0.1f;
    private Rigidbody2D rb;

    private SpriteRenderer sr;

    public float gridSpacing;
    
    private bool isConsuming = false;

    private Vector2 currentDirection = Vector2.down;

    private Vector2 nextDirection = Vector2.down;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
        rb.AddForce(Vector2.down * 200f);
    }

    // Update is called once per frame
    void Update()
    {
        getKeyInput();

    }

    private void FixedUpdate()
    {
        
    }

    
    

    IEnumerator OnTriggerEnter2D(Collider2D other)
    {
        yield return StartCoroutine(HitStop(other));
    }
    
    

    IEnumerator HitStop(Collider2D obj)
    {
        currentDirection = nextDirection;
        isConsuming = true;
        //keeps eating
        yield return new WaitForSeconds(distIntoHuman);
        Destroy(obj.gameObject);
        //stops eating
        rb.linearVelocity = new Vector2(0, 0);
        yield return new WaitForSeconds(waitTime);
        //keeps eating
        rb.AddForce((nextDirection*200f));
        isConsuming = false;
        nextDirection = currentDirection;
    }

    private void IsInsideGrid()
    {
        float myX = transform.position.x;
        float myY = transform.position.y;
        Debug.Log(myY);
        if (true)
        {
            sr.color = Color.black;
            // return true;
        }
        else
        {
            sr.color = Color.white;
            // return false;
        }
    }
    
    private void getKeyInput()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            nextDirection = Vector2.right;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            nextDirection = Vector2.left;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            nextDirection = Vector2.up;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            nextDirection = Vector2.down;
        }
    }
  
}
