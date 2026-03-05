using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class HumanController : MonoBehaviour
{
    public bool isControllable;

    public GameObject mainChild;
    public GameObject secondChild;
    public Rigidbody2D rbParent, rbMainChild, rbSecondChild;
    public HumanRaycast hrcMainChild, hrcSecondChild;

    public BoxCollider2D bcParent, bcMainChild, bcSecondChild;

    public float _rotationVal;

    public AudioSource aSource;

    public Vector3 tempPos;
    
    
    public float dropForce;
    public float dropForceAfterCollision;
    private Vector2 _endPos;

    private Vector2 _startPos;

    public RaycastHit2D rayCastLeft;
    public RaycastHit2D rayCastRight;

    private bool _canMoveLeft;
    private bool _canMoveRight;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Physics2D.IgnoreCollision(bcParent,bcMainChild);
        Physics2D.IgnoreCollision(bcParent,bcSecondChild);

        isControllable = true;
        _rotationVal = 90;
        rbMainChild.simulated = false;
        rbSecondChild.simulated = false;
        StartCoroutine(waitThenLaunch());

        rbParent.MovePosition(_endPos);
    }

    private bool IsClearRight()
    {
        if ((hrcMainChild.shootRaycastRight() && hrcMainChild.shootRaycastRight().transform != this.transform)
            || (hrcSecondChild.shootRaycastRight() && hrcSecondChild.shootRaycastRight().transform != this.transform))
        {
            // Debug.Log(hrcMainChild.shootRaycastRight().transform);
            // Debug.Log(hrcSecondChild.shootRaycastRight().transform);
            return false;
        }
        else
        {
            return true;
        }    
    }
    private bool IsClearLeft()
    {
        if ((hrcMainChild.shootRaycastLeft() && hrcMainChild.shootRaycastLeft().transform != this.transform)
            || (hrcSecondChild.shootRaycastLeft() && hrcSecondChild.shootRaycastLeft().transform != this.transform))
        {
            // Debug.Log(hrcMainChild.shootRaycastLeft().transform);
            // Debug.Log(hrcSecondChild.shootRaycastLeft().transform);
            return false;
        }
        else
        {
            return true;
        }
    }
    
    private void Update()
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
            if (Input.GetKeyDown(KeyCode.DownArrow)) rbParent.MovePosition(rbParent.position + Vector2.down);

            //makes sure there are no objects left or right of the current gameobject before moving left or right

            if (Input.GetKeyDown(KeyCode.RightArrow) && _canMoveRight)
                rbParent.MovePosition(rbParent.position + Vector2.right);
            if (Input.GetKeyDown(KeyCode.LeftArrow) && _canMoveLeft)
                rbParent.MovePosition(rbParent.position + Vector2.left);
        }
    }


    private void FixedUpdate()
    {
        // Debug.Log(hrcMainChild.ShootRaycastDown().Length);
        // Debug.Log(hrcSecondChild.ShootRaycastDown().Length);
        _canMoveRight = IsClearRight();
        _canMoveLeft = IsClearLeft();

    }


    public void OnCollisionEnter2D(Collision2D other)
    {
        aSource.Play();
        Destroy(rbParent);
        Destroy(gameObject.GetComponent<BoxCollider2D>());
        //if vertical (checks to see if the object below is from the same parent)
        if (hrcMainChild.ShootRaycastDown() && hrcSecondChild.ShootRaycastDown())
        {
            rbMainChild.simulated = true;
            rbSecondChild.simulated = true;
            rbMainChild.constraints = RigidbodyConstraints2D.FreezeAll;
            rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        //if second on ledge
        else if (hrcMainChild.ShootRaycastDown() && !hrcSecondChild.ShootRaycastDown())
        {
            rbMainChild.simulated = true;
            rbSecondChild.simulated = true;
            rbMainChild.constraints = RigidbodyConstraints2D.FreezeAll;
            rbSecondChild.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            rbSecondChild.AddForce(Vector2.down * dropForceAfterCollision);
            Debug.Log("Second on Ledge");
        }
        
        //if main on ledge
        if (!hrcMainChild.ShootRaycastDown() && hrcSecondChild.ShootRaycastDown())
        {
            rbMainChild.simulated = true;
            rbSecondChild.simulated = true;
            rbSecondChild.constraints = RigidbodyConstraints2D.FreezeAll;
            rbMainChild.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            rbMainChild.AddForce(Vector2.down * dropForceAfterCollision);
            Debug.Log("Main on Ledge");
        }

            bcParent.enabled = false;
        rbMainChild.simulated = true;
        rbSecondChild.simulated = true;
        //
        // int temp1 = 0;
        // int temp2 = 0;
        // for (int i = 0; i < hrcMainChild.ShootRaycastDown().Length; i++)
        // {
        //     Debug.Log("mainChild Object " + i + ": " + hrcMainChild.ShootRaycastDown()[i].transform);
        //     if (hrcMainChild.ShootRaycastDown()[i].transform != transform)
        //     {
        //         temp1++;
        //     }  
        // }
        // for (int i = 0; i < hrcSecondChild.ShootRaycastDown().Length; i++)
        // {
        //     Debug.Log("secondChild Object " + i + ": " + hrcSecondChild.ShootRaycastDown()[i].transform);
        //     if (hrcSecondChild.ShootRaycastDown()[i].transform != transform )
        //     {
        //         temp2++;
        //     }  
        // }
        //
        // if (isControllable)
        // {
        //     Debug.Log(temp1 + " objects below");
        //     Debug.Log(temp2 + " objects below");
        // }
        isControllable = false;
        GameManager.Instance.RoundCount++;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
    }
    // Update is called once per frame

    private IEnumerator waitThenLaunch()
    {
        yield return new WaitForSeconds(0f);
        rbParent.AddForce(Vector2.down *
                          (dropForce + GameManager.Instance.RoundCount * GameManager.Instance.SpeedIncrease));
    }
}