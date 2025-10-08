using System;
using System.Collections;
using UnityEditor.Animations;
using UnityEngine;


public class HumanController : MonoBehaviour
{
    public bool isControllable;

    public TriggerScript ts;
    public TriggerScript mainChildTrigger, secondChildTrigger;
    
    public GameObject mainChild;
    public GameObject secondChild;
    public Rigidbody2D rbParent, rbMainChild, rbSecondChild;
    
    public DistanceJoint2D djSecondChild;
    
    public float _rotationVal;

    public float dropForce;
    public float dropForceAfterCollision;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isControllable = true;
        _rotationVal = 90;
        rbMainChild.simulated = false;
        rbSecondChild.simulated = false;
        StartCoroutine(waitThenLaunch());
    }

    private void FixedUpdate()
    {


    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        rbMainChild.simulated = true;
        rbSecondChild.simulated = true;

        Destroy(djSecondChild);
        Destroy(rbParent);
        Destroy(gameObject.GetComponent<BoxCollider2D>());

        if (!mainChildTrigger.objectBelow)
        {
            Debug.Log("Nothing Below" + mainChild);
        }

        // if (mainChildTrigger.objectBelow.name != this.name)
        // {
        //     rbMainChild.simulated = true;
        //     rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
        // }
        // if (secondChildTrigger.objectBelow.name != this.name)
        // {
        //     Debug.Log("Nothing Below" + secondChild);
        //     rbMainChild.simulated = true;
        //     rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
        // }

        //if there's something below the trigger

        if (mainChildTrigger.objectBelow)
        {
            if (secondChildTrigger.objectBelow)
            {
                rbMainChild.constraints = RigidbodyConstraints2D.FreezeAll;
                rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else
            {
                rbMainChild.constraints = RigidbodyConstraints2D.FreezeAll;
                rbSecondChild.simulated = true;
                rbSecondChild.constraints = RigidbodyConstraints2D.FreezeRotation;
                secondChildTrigger.isFalling = true;
                secondChild.transform.GetChild(0).transform.Translate(Vector3.up, Space.World);
                secondChildTrigger.bc2d.enabled = false;
                rbSecondChild.AddForce(Vector2.down * dropForceAfterCollision);

            }

        }

        if (secondChildTrigger.objectBelow)
        {
            if (mainChildTrigger.objectBelow)
            {
                rbMainChild.constraints = RigidbodyConstraints2D.FreezeAll;
                rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else
            {
                rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
                rbMainChild.simulated = true;
                rbMainChild.constraints = RigidbodyConstraints2D.FreezeRotation;
                mainChildTrigger.isFalling = true;
                mainChildTrigger.bc2d.enabled = false;

            }

            // rbMainChild.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            // rbSecondChild.constraints = RigidbodyConstraints2D.FreezePositionX  | RigidbodyConstraints2D.FreezeRotation;
            // rbMainChild.AddForce(Vector2.down * dropForceAfterCollision);
            // rbSecondChild.AddForce(Vector2.down * dropForceAfterCollision);
            isControllable = false;


        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
    }
    // Update is called once per frame

    private IEnumerator waitThenLaunch()
    {
        yield return new WaitForSeconds(0f);
        rbParent.AddForce(Vector2.down * dropForce);
    }

    void Update()
    {
        //transform.Translate(-Vector3.right*Time.deltaTime,Space.World);

        if (isControllable)
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                transform.RotateAround(mainChild.transform.position, new Vector3(0, 0, 1), -_rotationVal);
            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                transform.RotateAround(mainChild.transform.position, new Vector3(0, 0, 1), _rotationVal);
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                transform.Translate(Vector3.left,Space.World);
            }

            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                transform.Translate(Vector3.right,Space.World);

            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                transform.Translate(Vector3.down,Space.World);
            }
        }

    }
    
    
}
