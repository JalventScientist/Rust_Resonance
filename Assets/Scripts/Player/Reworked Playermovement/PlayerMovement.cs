using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;

    //Floats
    [SerializeField] float moveSpeed = 5f; //speed of the player movement
    [SerializeField] float sprintSpeed = 7f;
    [SerializeField] float jumpForce = 5f; //force applied when the player jumps

    [SerializeField] Transform orientation;


    //bools
    bool isGrounded = true; //allows for jumping & movement based on whether the player is on the ground
    [SerializeField] bool sprinting = false;
    bool acceptingMovement = true;

    Vector3 Velocity;
    Vector3 VelocityChange;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Move()
    {
        Vector3 MoveDir = orientation.forward * Input.GetAxis("Vertical") + orientation.right * Input.GetAxis("Horizontal");
        MoveDir *= sprinting ? sprintSpeed : moveSpeed;

        Velocity = rb.linearVelocity;
        VelocityChange = MoveDir - Velocity;
        


        if (isGrounded)
        {
            VelocityChange.y = 0; // Prevent vertical movement from affecting horizontal speed
            rb.AddForce(VelocityChange, ForceMode.VelocityChange);
        } else if (!isGrounded) //using else if to add water check later
        {
            // Apply gravity or other effects when not grounded
        }
    }

    private void FixedUpdate()
    {
        if(acceptingMovement)
        {
            Move();
        }
    }
}
