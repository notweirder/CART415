using UnityEngine;

public class HumanRaycast : MonoBehaviour
{
    private RaycastHit2D hitDown;
    private RaycastHit2D hitLeft;

    private RaycastHit2D hitRight;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void FixedUpdate()
    {
        hitDown = Physics2D.Raycast(transform.position, Vector3.down, 100f);
        hitLeft = Physics2D.Raycast(transform.position + Vector3.left*0.5f, Vector3.left, 0.5f);
        hitRight = Physics2D.Raycast(transform.position + Vector3.right*0.5f , Vector3.right, 0.5f);

        Debug.DrawLine(transform.position, transform.position + Vector3.down*100f, Color.white);
        Debug.DrawLine(transform.position + Vector3.left*0.5f , transform.position + Vector3.left , Color.green);
        Debug.DrawLine(transform.position + Vector3.right*0.5f, transform.position + Vector3.right , Color.yellow);
    }

    public RaycastHit2D ShootRaycastDown()
    {
        return hitDown;
    }

    public RaycastHit2D shootRaycastRight()
    {
        return hitRight;
    }

    public RaycastHit2D shootRaycastLeft()
    {
        return hitLeft;
    }
}