using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class HorseMover : MonoBehaviour
{
    public bool hasLaunched;
    public bool isDying;

    public float distIntoHuman = 0.05f;
    public float waitTime = 0.1f;

    private readonly Color[] colorArr =
    {
        new Color32(209, 134, 148, 255), new Color32(176, 134, 209, 255), new Color32(209, 180, 134, 255),
        new Color32(134, 209, 141, 255)
    };

    private float coyoteTime = 2f;

    private float coyoteTimeCounter = 0;

    private Vector2 currentDirection = Vector2.down;

    private bool isConsuming;

    public AudioSource aSource;

    private Vector2 nextDirection = Vector2.down;
    private Rigidbody2D rb;

    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
        sr.color = colorArr[Random.Range(0, 4)];
    }

    // Update is called once per frame
    private void Update()
    {
        getKeyInput();
    }

    private void FixedUpdate()
    {
    }


    private IEnumerator OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<SpriteRenderer>().color == sr.color)
        {
            yield return StartCoroutine(HitStop(other));
            aSource.Play();
        }
        else
        {
            Debug.Log("Died!");
            isDying = true;
        }
    }

    public void Launch()
    {
        if (hasLaunched == false)
        {
            Debug.Log("Launched!");
            rb.AddForce(Vector2.down * 200f);
            hasLaunched = true;
        }
    }

    private IEnumerator HitStop(Collider2D obj)
    {
        currentDirection = nextDirection;
        isConsuming = true;
        //keeps eating
        yield return new WaitForSeconds(distIntoHuman);
        obj.gameObject.GetComponent<SpriteRenderer>().color = Color.grey;
        //stops eating
        rb.linearVelocity = new Vector2(0, 0);
        yield return new WaitForSeconds(waitTime);
        //keeps eating
        rb.AddForce(nextDirection * 200f);
        isConsuming = false;
        nextDirection = currentDirection;
        GameManager.Instance.Score += 100;
    }


    private void getKeyInput()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) nextDirection = Vector2.right;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) nextDirection = Vector2.left;
        if (Input.GetKeyDown(KeyCode.UpArrow)) nextDirection = Vector2.up;
        if (Input.GetKeyDown(KeyCode.DownArrow)) nextDirection = Vector2.down;
    }
}